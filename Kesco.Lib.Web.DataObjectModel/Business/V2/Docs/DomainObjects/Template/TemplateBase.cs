using System;
using System.Data;
using System.Globalization;
using System.Threading;
using System.Xml;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Log;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DomainObjects
{
	/// <summary>
	/// Описание обязательных для переопределения методов классов шаблонов
	/// </summary>
	public class TemplateBase : ITemplate
	{
		#region Свойства шаблона

		/// <summary>
		/// Документ, по ЭФ которого строится печатная форма
		/// </summary>
		private Doc doc;


		/// <summary>
		/// Аксессор к документам типа Инвойс, Инвойс-проформа
		/// </summary>
		private InvoiceBase invoice
		{
			get{ return doc as InvoiceBase; }
		}


		/// <summary>
		/// список из TemplatePrintColumnInvoice, определяющий столбцы для вывода и их свойства
		/// </summary>
		private ArrayList columns;

		/// <summary>
		/// настройки для столбца Всего
		/// </summary>
		private TemplatePrintColumnInvoice tpciAmount = new TemplatePrintColumnInvoice( "" );

		/// <summary>
		/// Наличие колонки "Единица измерения" в табличной части
		/// </summary>
		private bool hasUnitColumn = false;

		/// <summary>
		/// Варианты языков печатной формы
		/// </summary>
		private enum PrintLang
		{
			English = 0,
			Russian = 1,
			/// <summary>
			/// двуязычный шаблон: русский+ английский
			/// </summary>
			Multi = 2
		}

		/// <summary>
		/// Признак русской печатной формы (актуально для табличной части)
		/// </summary>
		private PrintLang language = PrintLang.English;

		/// <summary>
		/// Признак вывода надписей-подписей в табличной чати
		/// </summary>
		private string footerKey = "";


		/// <summary>
		/// Заголовок строчки ИТОГО
		/// </summary>
		private string fldTotalLabel = "TOTAL";

		/// <summary>
		/// Заголовок строчки "Уже оплачено"
		/// </summary>
		private string fldAlreadyPaidLabel = "Already paid :";

		/// <summary>
		/// Заголовок строчки "Необходимо оплатить"
		/// </summary>
		private string fldToBePaidLabel = "To be paid :";

		/// <summary>
		/// Коллекция идентификаторов колонок табличной части, выводимых на ПФ
		/// </summary>
		private StringCollection ColumnIds = new StringCollection();

		#endregion

		#region Статические методы работы с шаблонами печатных форм

		/// <summary>
		/// Запрос на получение HTML текста шаблона
		/// </summary>
		private static string QUERY_ID = @"
SELECT ТекстШаблона
FROM vwШаблоныПечатныхФорм
WHERE КодШаблонаПечатнойФормы = {0}";


		/// <summary>
		/// Получение HTML текста шаблона
		/// </summary>
		/// <param name="TemplateId">код шаблона ПФ</param>
		/// <returns>HTML разметка шаблона</returns>
		public static string GetTemplateHTML( string TemplateId )
		{
			DataTable dt = new DataTable();

			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(
				String.Format( QUERY_ID, TemplateId ),
				dt );

			if( dt.Rows.Count == 1 )
				return dt.Rows[0]["ТекстШаблона"].ToString();
			else
				return "";
		}

		#endregion

		#region Переопределенные методы

		public virtual void Render( TextWriter w ){}


		public void UpdateHTMLFieldsValue( bool clearBlueFields )
		{
			string html = doc._HTMLText.Replace("\r\n"," ").Replace("\t","");

			// обновление полей в документе
			foreach( Match m0 in Regex.Matches( html, "<span [^>]*id=\"(.*?)\"[^>]*>(.*?)</span>", RegexOptions.IgnoreCase ) )
			{
				// Пропускаем span-ы табличной части
				if( m0.Groups[ 1 ].Value.StartsWith( "clmn" ) ) continue;
				if( m0.Groups[ 1 ].Value.StartsWith( "fld" ) )
				{
					if( m0.Groups[ 1 ].Value == "fldTotalLabel" )
						fldTotalLabel = m0.Groups[ 2 ].Value;
					if( m0.Groups[ 1 ].Value == "fldAlreadyPaidLabel" )
						fldAlreadyPaidLabel = m0.Groups[ 2 ].Value;
					if( m0.Groups[ 1 ].Value == "fldToBePaidLabel" )
						fldToBePaidLabel = m0.Groups[ 2 ].Value;
					continue;
				}

				string spanNewHTML = m0.Groups[ 0 ].Value.Replace( m0.Groups[ 2 ].Value, GetValueByFieldId( m0.Groups[ 1 ].Value ) );
				html = html.Replace( m0.Groups[ 0 ].Value, spanNewHTML );
			}

			// очистка полей
			if( clearBlueFields )
				foreach( Match m0 in Regex.Matches( html, "<span [^>]*class=\"blank\"[^>]*>(.*?)</span>", RegexOptions.IgnoreCase ) )
				{
					string spanNewHTML = m0.Groups[ 0 ].Value.Replace( m0.Groups[ 1 ].Value, "&nbsp;" );
					html = html.Replace( m0.Groups[ 0 ].Value, spanNewHTML );
				}

			// определение структуры табличной части
			html = html.Replace( ((char)13).ToString(), "" ).Replace( ((char)10).ToString(), "" );
			XmlDocument xmlDoc = GetPositionsXML( html );

			// и ее обновление (если удалось определить структуру столбцов)
			if( columns.Count == 0 )
				doc._HTMLText = html;
			else
			{
				foreach( Match m in Regex.Matches( html, "<div[^>]*id=\"divPosition\"[^>]*>(.*?)</div>", RegexOptions.IgnoreCase ) )
					html = html.Replace( m.Groups[ 1 ].Value, RenderPositionTable( xmlDoc) ) ;

				doc._HTMLText = html;
			}
		}

		#endregion

		#region Private методы

		/// <summary>
		/// определение структуры табличной части
		/// </summary>
		/// <param name="html">HTML текст документа</param>
		/// <returns>XML с данными о табличной части</returns>
		private XmlDocument GetPositionsXML( string html )
		{
			#region Подучение языка табличной части и настроек подвала

			Match match = Regex.Match( html, "<table[^>]*id=\"(.*?)\"[^>]*>", RegexOptions.IgnoreCase );
			if( match.Success )
			{
				string[] ar = match.Groups[ 1 ].Value.Split( '_' );
				if( ar.Length >= 1 )
				{
					if( ar[0].ToLower() == "ruen" )
						language = PrintLang.Multi;
					else if( ar[0].ToLower() == "ru" )
						language = PrintLang.Russian;
					else
						language = PrintLang.English;
				}
				if( ar.Length >= 2 ) footerKey = ar[1].ToLower();
			}

			#endregion

			#region получение коллекции столбцов в табличной части и их свойств (анализ thead)

			columns = new ArrayList();

			foreach( Match m0 in Regex.Matches( html, "<thead>(.*?)</thead>", RegexOptions.IgnoreCase ) )
			{
				string head = m0.Groups[ 1 ].Value;
				if( head.Length == 0 ) continue;
				foreach( Match match_td in Regex.Matches( head, "(<td[^>]*>)(.*?)</td>", RegexOptions.IgnoreCase ) )
				{
					TemplatePrintColumnInvoice tpci = null;
					string td = match_td.Groups[ 2 ].Value;

					Match match_span = Regex.Match( td, "<span[^>]*id=\"(.*?)\"[^>]*>(.*?)</span>", RegexOptions.IgnoreCase );
					if( match_span.Success )
					{
						tpci = new TemplatePrintColumnInvoice( match_span.Groups[ 1 ].Value );
						if( tpci.Id == "clmnUnit" )
							hasUnitColumn = true;
					}
					else
						tpci = new TemplatePrintColumnInvoice( "", td );

					columns.Add( tpci );
				}
			}

			#endregion

			XmlDocument xmlDoc = new XmlDocument();
			xmlDoc.LoadXml( "<Positions></Positions>" );

			#region Анализ строк табличной части

			XmlElement root = xmlDoc.DocumentElement;

			string div_Pat = "<div[^>]*id=\"divPosition\"[^>]*>(.*?)</div>";
			string tr_Pat = "<tr[^>]*id=\"([^\"]*)\"[^>]*>(.*?)</tr>";
			string td_Pat = "<td[^>]*>(.*?)</td>";
			string span_Pat = "<span[^>]*>(.*?)</span>";

			foreach( Match match_div in Regex.Matches( html, div_Pat, RegexOptions.IgnoreCase ) ) //определяем содержимое divа табличной части
			{
				string html_div = match_div.Groups[ 1 ].Value;
				foreach( Match match_tr in Regex.Matches( html_div, tr_Pat, RegexOptions.IgnoreCase ) ) //находим только те записи, которые были сгенерированы из БД
				{
					XmlElement curRow = xmlDoc.CreateElement( "row" );
					curRow.SetAttribute( "id", match_tr.Groups[ 1 ].Value );

					string html_tr = match_tr.Groups[ 2 ].Value;
					int i = 0;

					foreach( Match match_td in Regex.Matches( html_tr, td_Pat, RegexOptions.IgnoreCase ) ) //определяем содержимое ячеек
					{
						string html_td = match_td.Groups[ 1 ].Value;

						Match match_span = Regex.Match( html_td, span_Pat, RegexOptions.IgnoreCase );
						if( match_span.Success ) //если ячейка содержит span
							html_td = match_span.Groups[ 1 ].Value;

						try
						{
							TemplatePrintColumnInvoice tpci = (TemplatePrintColumnInvoice)columns[ i ];

							XmlElement curCell = xmlDoc.CreateElement( "cell" );
							curCell.SetAttribute( "columnInx", i.ToString() );		// индекс ячейки в таблице
							curCell.SetAttribute( "columnId", tpci.Id );			// Id колонки в таблице(есть только у стандартных)
							curCell.SetAttribute( "columnName", tpci.Name );		// название колонки в таблице
							curCell.SetAttribute( "valueText", html_td );			// текстовое значение в ячейке

							curRow.AppendChild( curCell );
						}
						catch( Exception )
						{
							throw new Exception( "Структура табличной части не сооветствует структуре печатного документа! Необходимо полностью перестроить текст!" );
						}
						i++;
					}

					root.AppendChild( curRow );
				}
			}

			#endregion

			return xmlDoc;
		}


		/// <summary>
		/// Вывод табличной части документа на основании переданного списка столбцов
		/// </summary>
		/// <param name="xmlDoc">XML структура табличной части</param>
		/// <returns> строка с HTML табличной части</returns>
		private string RenderPositionTable( System.Xml.XmlDocument xmlDoc )
		{
			StringWriter w = new StringWriter();

			if( doc._Type.Equals( Kesco.Lib.Web.DocTypes.DocType._Invoice ) || doc._Type.Equals( Kesco.Lib.Web.DocTypes.DocType._InvoiceProforma ) )
			{
				#region Получение валюты инвойса и ее символа

				string currency = "", currencyLat = "";
				string symbol = "", symbolLat = "";
				if( invoice._Valyuta.Length > 0 )
				{
					Currency cur = invoice.Currency;
					// буквенный код классификатора
					currency = cur._Name;
					currencyLat = cur._Oklt;
					// символьное обозначение
					symbol = cur.CurrencySymbol;
					symbolLat = cur.CurrencySymbolLat;
				}

				// Получение общей единицы измерения для всех позиций
				string globalUnit = "", globalUnitLat = "";
				StringCollection col = new StringCollection();
				TemplatePrintColumnInvoice tpci = null;

				foreach( IInvoicePosition pos in invoice.GetPositions() )
					if( !col.Contains( pos._Unit ) )
						col.Add( pos._Unit );

				if( col.Count == 1 )
				{
					V2.Resources.Unit unit = new V2.Resources.Unit( col[ 0 ] );
					globalUnit = unit.SymbolRus;
					globalUnitLat = unit.SymbolLat;
				}

				#endregion

				string sTableId;
				switch( language )
				{
					case PrintLang.Multi:
						sTableId = "ruen";
						break;
					case PrintLang.Russian:
						sTableId = "ru";
						break;
					default:
						sTableId = "en";
						break;
				}
				sTableId += "_" + footerKey;

				w.Write( String.Format( "<table id=\"{0}\" class=\"bdTbl\" cellpadding=\"0\" cellspacing=\"0\">", sTableId ) );

				#region Шапка таблицы с заголовками столбцов

				w.Write( "<thead><tr class=\"alignC header\">" );
				for( int i=0; i<columns.Count; i++)
				{
					tpci = (TemplatePrintColumnInvoice)columns[i];
					string html = "";
					bool noWrap = false;

					switch( tpci.Id )
					{
						case "clmnProduct":
							noWrap = true;
							html = RenderPositionFieldValue( tpci.IdColumn, tpci.Name );
							break;
						case "clmnUnit":
							html = RenderPositionFieldValue( tpci.IdColumn, tpci.Name );
							break;
						case "clmnQuantity":
							html = RenderPositionFieldValue( tpci.IdColumn, String.Format( tpci.Name,
								( globalUnit != "" && !hasUnitColumn ? ",&nbsp;" + globalUnit : "" ),
								( globalUnitLat != "" && !hasUnitColumn ? ",&nbsp;" + globalUnitLat : "" ) ) );
							break;
						case "clmnPrice":
							html = RenderPositionFieldValue( tpci.IdColumn, String.Format( tpci.Name, currency, currencyLat,
								( globalUnit != "" && !hasUnitColumn ? "/" + globalUnit : "" ),
								( globalUnitLat != "" && !hasUnitColumn ? "/" + globalUnitLat : "" ) ) );
							break;
						case "clmnAmount":
							html = RenderPositionFieldValue( tpci.IdColumn, String.Format( tpci.Name, currency, currencyLat ) );
							tpciAmount = tpci;
							break;
						default:
							if( tpci.IdColumn != "" )
								html = RenderPositionFieldValue( tpci.IdColumn, tpci.Name );
							else
								html = tpci.Name;
							break;
					}

					RenderTD( w, 0, noWrap, tpci.Align, html );
				}
				w.Write( "</tr></thead>");

				#endregion

				#region Строки табличной части с данными позиций

				NumberFormatInfo nfiDouble = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
				nfiDouble.CurrencySymbol = "";
				nfiDouble.CurrencyDecimalDigits = 2;

				StringDictionary dictNDS = new StringDictionary();
				decimal totalAmount = 0;
				string text = "";

				foreach( IInvoicePosition pos in invoice.GetPositions() )
				{
					NumberFormatInfo nfi = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
					nfi.CurrencySymbol = "";
					nfi.CurrencyDecimalDigits = pos.Product.GetScale4Unit( pos._Unit, 3 );

					w.Write( "<tr id=\"rowData{0}\">", pos._IDPos );

					for( int i = 0; i< columns.Count; i++ )
					{
						tpci = (TemplatePrintColumnInvoice)columns[i];
						string html = "";
						V2.Resources.Unit u;

						switch( tpci.Id )
						{
							case "clmnProduct":
								text = String.Format( tpci.Template, pos._ProductRus, pos._ProductLat );
								html = RenderPositionFieldValue( "fldPosProduct" + pos._IDPos, text.Length > 0 ? text : "&nbsp;" );

								RenderTD( w, 0, tpci.NoWrap, tpci.Align, html );
								break;
							case "clmnUnit":
								u = new V2.Resources.Unit( pos._Unit );
								text = String.Format( tpci.Template, u._SymbolRus, u._SymbolLat );
								html = RenderPositionFieldValue( "fldPosUnit" + pos._IDPos, text.Length > 0 ? text : "&nbsp;" );

								RenderTD( w, 0, tpci.NoWrap, tpci.Align, html );
								break;
							case "clmnQuantity":
								// Если в шапке таблицы не вывели единицы измерения - выводим их в каждой строке
								if( !hasUnitColumn && ( ( globalUnit == "" && tpci.Name.IndexOf( "{1}" ) != -1 )|| ( globalUnitLat == "" && tpci.Name.IndexOf( "{2}" ) != -1 ) ) )
								{
									u = new V2.Resources.Unit( pos._Unit );
									text = String.Format( tpci.Template, pos.Quantity.ToString( "C", nfi ), u.SymbolRus, u.SymbolLat );
								}
								else
									text = pos.Quantity.ToString( "C", nfi );
								html = RenderPositionFieldValue( "fldPosQuantity" + pos._IDPos, text.Length > 0 ? text : "&nbsp;" );

								RenderTD( w, 0, tpci.NoWrap, tpci.Align, html );
								break;
							case "clmnPrice":
								text = String.Format( tpci.Template, pos.Price.ToString( "C", nfiDouble ), symbol, symbolLat );
								html = RenderPositionFieldValue( "fldPosPrice" + pos._IDPos, text.Length > 0 ? text : "&nbsp;" );

								RenderTD( w, 0, tpci.NoWrap, tpci.Align, html );
								break;
							case "clmnAmount":
								text = String.Format( tpci.Template, pos.Vsego.ToString( "C", nfiDouble ), symbol, symbolLat );
								html = RenderPositionFieldValue( "fldPosAmount" + pos._IDPos, text.Length > 0 ? text : "&nbsp;" );

								RenderTD( w, 0, tpci.NoWrap, tpci.Align, html );
								break;
							default:
								string XPath = "Positions/row[@id='rowData{0}']/cell[@columnInx='{1}']";
								string strXPath = string.Format( XPath, pos._IDPos, i );
								XmlNode curRow = xmlDoc.SelectSingleNode( strXPath );

								if( curRow != null )
									RenderTD( w, curRow.Attributes.GetNamedItem("valueText").InnerText );
								else
									RenderTD( w, tpci.Template.Length > 0 ? tpci.Template : "&nbsp;" );
								curRow = null;
								break;
						}
					}

					w.Write("</tr>");

					// Подсчет суммы НДС для разных ставок НДС
					if( pos.StavkaNDS != null )
					{
						string VatName = "";
						if( language == PrintLang.English )	VatName = pos.StavkaNDS._NameLat;
						else								VatName = pos.StavkaNDS._Name;

						if( dictNDS.ContainsKey( VatName ) )
							dictNDS[ VatName ] =  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( pos.SummaNDS + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( dictNDS[ VatName ] ), 0 );
						else
							dictNDS.Add( VatName, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( pos.SummaNDS, 0 ));
					}

					totalAmount += pos.Vsego;
				}

				#endregion

				#region Строки "ИТОГО"

				int colspan = GetIndexArrayList( columns, "clmnAmount" );

				if( footerKey.IndexOf( "vat" ) != -1 )
					foreach( string ndsName in dictNDS.Keys )
					{
						w.Write("<tr>");
						RenderTD(w, colspan, true, "right", RenderPositionFieldValue("fldPosNDSName" + ndsName, ( language == PrintLang.English ? "VAT " : "НДС " ) + ndsName));

						text = String.Format( tpciAmount.Template, Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( dictNDS[ ndsName ] ).ToString( "C", nfiDouble ), symbol, symbolLat );
						text = RenderPositionFieldValue( "fldPosNDSId" + ndsName, text );
						RenderTD(w, 0, true, tpciAmount.Align, text );

						if( columns != null && colspan < columns.Count - 1 )
							for(int i=0; i < columns.Count - 1 - colspan; i++)
								RenderTD(w,"&nbsp;");
						w.Write("</tr>");
					}

				decimal toBePaid = 0;

				bool printAlreadyPaid = footerKey.IndexOf( "already" ) != -1;
				bool printToBePaid = footerKey.IndexOf( "tobepaid" ) != -1;

				if( invoice._Type == Kesco.Lib.Web.DocTypes.DocType._Invoice )
				{
					InvoiceDocument invDoc = invoice as InvoiceDocument;
					toBePaid = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( invDoc._ToBePaid, 0 );

					printAlreadyPaid |= toBePaid != 0 && toBePaid != totalAmount;
					printToBePaid |= toBePaid != 0 && toBePaid != totalAmount;
				}

				if( printAlreadyPaid )
				{
					w.Write( "<tr class=\"header\">" );
					RenderTD( w, colspan, true, "", RenderPositionFieldValue( "fldAlreadyPaidLabel", fldAlreadyPaidLabel ) );

					if( toBePaid != 0 )
					{
						text = String.Format( tpciAmount.Template, ( totalAmount - toBePaid ).ToString( "C", nfiDouble ), symbol, symbolLat );
						text = RenderPositionFieldValue( "fldAlreadyPaidValue", text );
						RenderTD( w, 0, true, tpciAmount.Align, text );
					}
					else
						RenderTD( w,"&nbsp;" );

					if( columns != null && colspan < columns.Count - 1 )
						for( int i=0; i < columns.Count - 1 - colspan; i++ )
							RenderTD( w,"&nbsp;" );
					w.Write( "</tr>" );
				}

				if( printToBePaid )
				{
					w.Write( "<tr class=\"header\">" );
					RenderTD( w, colspan, true, "", RenderPositionFieldValue( "fldToBePaidLabel", fldToBePaidLabel ) );

					if( toBePaid != 0 )
					{
						text = String.Format( tpciAmount.Template, toBePaid.ToString( "C", nfiDouble ), symbol, symbolLat );
						text = RenderPositionFieldValue( "fldToBePaidValue", text );
						RenderTD( w, 0, true, tpciAmount.Align, text );
					}
					else
						RenderTD( w,"&nbsp;" );

					if( columns != null && colspan < columns.Count - 1 )
						for( int i=0; i < columns.Count - 1 - colspan; i++ )
							RenderTD( w,"&nbsp;" );
					w.Write( "</tr>" );
				}

				w.Write( "<tr class=\"header\">" );
				RenderTD( w, colspan, true, "left", RenderPositionFieldValue( "fldTotalLabel", fldTotalLabel ) );

				text = String.Format( tpciAmount.Template, totalAmount.ToString( "C", nfiDouble ), symbol, symbolLat );
				text = RenderPositionFieldValue( "fldTotalValue", text );
				RenderTD( w, 0, true, tpciAmount.Align, text );
				if( columns != null && colspan < columns.Count - 1 )
					for(int i=0; i < columns.Count - 1 - colspan; i++)
						RenderTD(w,"&nbsp;");
				w.Write( "</tr>" );

				#endregion

				w.Write( "</table>" );

				#region Все остальное в подвале табличной части

				if( footerKey.IndexOf( "say" ) != -1 )
					if( invoice._Valyuta.Length > 0 )
					{
						Currency cur = new Currency( invoice._Valyuta );

						CultureInfo oldUICl = Thread.CurrentThread.CurrentUICulture;
						CultureInfo oldCl = Thread.CurrentThread.CurrentCulture;
						if( language == PrintLang.Russian )
						{
							Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU", false);
							w.Write( "<p class=\"header\">(СУММА ПРОПИСЬЮ: " + cur.GetSummaInWords( System.Convert.ToDouble( totalAmount ) ).ToUpper() + ")</p>" );
						}
						else if( language == PrintLang.English )
						{
							Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US", false);
							w.Write( "<p class=\"header\">(SAY TOTAL " + cur.GetSummaInWords( System.Convert.ToDouble( totalAmount ) ).ToUpper() + ")</p>" );
						}
						Thread.CurrentThread.CurrentUICulture = oldUICl;
						Thread.CurrentThread.CurrentCulture = oldCl;
					}

				if( footerKey.IndexOf( "totaldue" ) != -1 )
					if( invoice._Valyuta.Length > 0 )
					{
						Currency cur = new Currency( invoice._Valyuta );
						string totalRu = "", totalEn = "";

						CultureInfo oldUICl = Thread.CurrentThread.CurrentUICulture;
						CultureInfo oldCl = Thread.CurrentThread.CurrentCulture;

						Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU", false);
						totalRu = cur.GetSummaInWords( System.Convert.ToDouble( totalAmount ) );
						Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US", false);
						totalEn = cur.GetSummaInWords( System.Convert.ToDouble( totalAmount ) );

						w.Write( @"
<table class=""Tbl"" cellpadding=""0"" cellspacing=""0"" border=""0""><tr><td colspan=""2"">&nbsp;</td></tr>
<tr class=""header""><td class=""firstCol"" width=""20%"">Всего к оплате:</td><td>" + totalRu + @"</td></tr>
<tr class=""header""><td class=""firstCol"">Total due:</td><td>" + totalEn + @"</td></tr>
</table>" );
						Thread.CurrentThread.CurrentUICulture = oldUICl;
						Thread.CurrentThread.CurrentCulture = oldCl;
					}

				#endregion
			}

			return w.ToString();
		}


		#region Рендеринг ячеек и span-ов

		/// <summary>
		/// Вывод значения поля позиции документа
		/// </summary>
		/// <param name="posFieldId">Id div-а на печатной форме со значением свойства позиции документа</param>
		/// <param name="posFieldText">текст, который необходимо выводить</param>
		/// <returns>значение свойства позиции документа</returns>
		private string RenderPositionFieldValue( string posFieldId, string posFieldText )
		{
			return String.Format( "<span class=\"field\" id=\"{0}\">{1}</span>", posFieldId, posFieldText );
		}


		private void RenderTD( TextWriter w, string valueText )
		{
			RenderTD( w, 0, false, "", valueText );
		}


		private void RenderTD( TextWriter w, int colspan, bool noWrap, string align, string valueText )
		{
			w.Write( "<td{0}{1}{2}>{3}</td>", new object[]{
					colspan > 0 ? " colspan=" + colspan : "",
					( align == null || align.Length == 0 ) ? "" : " align=\"" + align + "\"",
					noWrap ? " noWrap" : "",
					valueText }
				);
		}

		#endregion

		private int GetIndexArrayList( ArrayList arr, string columnId )
		{
			int ret = 0;

			if( arr == null || arr.Count == 0 ) return ret;
			for( int i = 0; i < arr.Count; i++ )
			{
				TemplatePrintColumnInvoice tpci = (TemplatePrintColumnInvoice)arr[i];
				if( tpci.Id.Length == 0 ) continue;
				if( tpci.Id.Equals(columnId) ) {ret = i; break;}
			}
			return ret;
		}


		#region Получение значений полей документа

		/// <summary>
		/// Получение значения с ЭФ документа, соответствующего указанному полю и его формату вывода
		/// </summary>
		/// <param name="fieldId">Id выводимого поля + формат его вывода</param>
		/// <returns></returns>
		private string GetValueByFieldId( string fieldId )
		{
			if( fieldId == null || fieldId == "" ) return "";
			string sRetVal = "";
			string[] Ids = fieldId.Split( '_' );
			string format = ( Ids.Length > 1 ? Ids[1] : "" );

			try
			{
				switch ( Ids[0] )
				{
					case "Number":
						#region Вывод номера документа на ПФ

						if( format == "" )
							sRetVal = doc._Number;
						else
						{
							// Тип и знак номера непосредственно перед номером
							string sPrefix = "";
							if( format.StartsWith( "TypeEn." ) )
							{
								if( invoice != null && invoice._Name.Length > 0 )
									sPrefix = invoice._Name + "&nbsp;";
								else
									sPrefix = "Invoice&nbsp;";
								format = format.Substring( 7 );
							}
							else if( format.StartsWith( "TypeRu." ) )
							{
								if( invoice != null && invoice._Name.Length > 0 )
									sPrefix = invoice._Name + "&nbsp;";
								else
									sPrefix = "Инвойс&nbsp;";
								format = format.Substring( 7 );
							}
							else if( format.StartsWith( "TypeRuEn." ) )
							{
								if( invoice != null && invoice._Name.Length > 0 )
									sPrefix = invoice._Name + "&nbsp;";
								else
									sPrefix = "Инвойс/Invoce&nbsp;";
								format = format.Substring( 9 );
							}

							if( format.StartsWith( "#." ) )
								sPrefix += "№&nbsp;";

							sRetVal = sPrefix + doc._Number;
						}

						#endregion

						break;
					case "Date":
						sRetVal = GetDateFiledValue( doc.Date, format );
						break;
					case "BarCode":
						sRetVal = "<img border=\"0\" src=\"barcode.ashx?id=" + doc._ID + "\"/>";
						break;
					case "PageHeader1":
						sRetVal = "<img border=\"0\" src=\"logotip.ashx?type=1&w=350&personid=" + doc._Person1 + "\"/>";
						break;
					case "PageFooter1":
						sRetVal = "<img border=\"0\" src=\"logotip.ashx?type=2&personid=" + doc._Person1 + "\"/>";
						break;
					default:
						Kesco.Lib.Web.DocTypes.Field field = new Kesco.Lib.Web.DocTypes.Field( Ids[0] );
						if( field != null )
						{
							string sValue;
							if( field._FieldType.Equals( Kesco.Lib.Web.DocTypes.FieldType._Doc ) )
								sValue = doc._GetBaseDocs( field._ID );
							else
								sValue = doc.GetPropData( field );

							if( sValue.Length > 0 )
								switch( field._FieldType )
								{
									// текстовые поля
									case Kesco.Lib.Web.DocTypes.FieldType._String:
										sRetVal = doc.GetPropData( field );
										break;
									// поля с датами
									case Kesco.Lib.Web.DocTypes.FieldType._Date:
									case Kesco.Lib.Web.DocTypes.FieldType._DateInfinit:
									case Kesco.Lib.Web.DocTypes.FieldType._Month:
										sRetVal = GetDateFiledValue( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( sValue, DateTime.MinValue ), format );
										break;
									// поля со ссылками на документы
									case Kesco.Lib.Web.DocTypes.FieldType._Doc:
										StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( sValue );

										#region однострочный вывод документов

										if( format.StartsWith( "Multi" ) )
										{
											if( format.StartsWith( "MultiGroup" ) )
											{
												string docsNumbers = "";
												DateTime docDate = new DateTime();
												for( int i = 0; i < col.Count; i++ )
												{
													Doc dc = new Doc( col[i] );
													if( i == 0 )
														docDate = dc.Date;
													else if( docDate != dc.Date )
													{
														format = format.Substring( 13 );
														break;
													}
													else
														docsNumbers += ", ";

													docsNumbers += dc._Number;
												}

												if( format.StartsWith( "MultiGroup" ) )
												{
													if( format.StartsWith( "MultiGroupEn." ) )
														docsNumbers += " dd ";
													else
														docsNumbers += " от ";

													docsNumbers += docDate.ToString( "dd.MM.yy" );
													sRetVal = docsNumbers;
												}
											}
											else
											{
												format = format.Substring( 6 );
												for( int i = 0; i < col.Count; i++ )
												{
													if( i > 0 ) sRetVal += ", ";
													sRetVal += GetDocumentFiledValue( new Doc( col[i] ), format );
												}
											}
										}

										#endregion

										// Если даты документов отличаются или выводить их в строчку не предполагалось форматом - выводим построчно
										if( sRetVal == "" )
											for( int i = 0; i < col.Count; i++ )
											{
												if( i > 0 ) sRetVal += "<br/>";
												sRetVal += GetDocumentFiledValue( new Doc( col[i] ), format );
											}
										break;
									// Ресурс (в т.ч. валюта)
									case Kesco.Lib.Web.DocTypes.FieldType._Resource:
										sRetVal = GetResourceFiledValue( new V2.Resources.Resource( sValue ), format );
										break;
									// Склады (в т.ч. р/с банков)
									case Kesco.Lib.Web.DocTypes.FieldType._Store:
										sRetVal = GetStoreFiledValue( new V2.Persons.Sklad2( sValue ), format );
										break;
									// Лица
									case Kesco.Lib.Web.DocTypes.FieldType._Person:
										sRetVal = GetPersonFiledValue( new V2.Person( sValue ), format );
										break;
									case Kesco.Lib.Web.DocTypes.FieldType._Basis:
										sRetVal = GetBasisFiledValue( new V2.BazisPostavki( sValue ), format );
										break;
									case Kesco.Lib.Web.DocTypes.FieldType._User:
										sRetVal =GetUserFiledValue( new Kesco.Lib.Web.Corporate.Employee( sValue ), format );
										break;
									case Kesco.Lib.Web.DocTypes.FieldType._Flag:
									case Kesco.Lib.Web.DocTypes.FieldType._Int:
										sRetVal = GetMiscFiledValue( sValue, format );
										break;
									// остальное выводим как текстовые поля
									case Kesco.Lib.Web.DocTypes.FieldType._Text:
									default:
										sRetVal = doc.GetPropData( field );
										break;
								}
						}
						break;
				}
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new Kesco.Lib.Log.DetailedException( ex.Message, ex, Priority.Info ) );
			}

			return sRetVal.Length > 0 ? sRetVal : "&nbsp;";
		}


		/// <summary>
		/// Получение строкового представления даты в соответствии с форматом
		/// </summary>
		/// <param name="date">дата</param>
		/// <param name="format">формат вывода даты (одно из предопределенных значений)</param>
		/// <returns>строковое представление типизированного поля в соответствии с форматом</returns>
		private string GetDateFiledValue( DateTime date, string format )
		{
			string s = "";

			if( date != DateTime.MinValue )
			{
				if( format == "AGN" )
					s = String.Format( "от {0} {1} {2}", doc.Date.ToString( "dd" ), Env.MonthRP[ doc.Date.Month ], doc.Date.ToString( "yyyy" ) );
				else if( format == "Akrilat" )
				{
					DateTimeFormatInfo frmEn = new CultureInfo("en-US",false).DateTimeFormat;
					DateTimeFormatInfo frmRu = new CultureInfo("ru-RU",false).DateTimeFormat;
					s = date.ToString( "MMMM dd, yyyy", frmRu ) +" / "+ date.ToString( "MMMM dd, yyyy", frmEn );
				}
				else if( format.StartsWith( "en." ) )
					s = date.ToString( format.Substring( 3 ), new System.Globalization.CultureInfo( "en-US" ) );
				else if( format.StartsWith( "ru." ) )
					s = date.ToString( format.Substring( 3 ), new System.Globalization.CultureInfo( "ru-RU" ) );
				else if( format.Length > 0 )
					s = date.ToString( format );
				else
					s = date.ToString( "dd.MM.yyyy" );
			}

			return s;
		}


		/// <summary>
		/// Получение строкового представления документа в соответствии с форматом
		/// </summary>
		/// <param name="document">документ</param>
		/// <param name="format">формат вывода документа (одно из предопределенных значений)</param>
		/// <returns>строковое представление типизированного поля в соответствии с форматом</returns>
		private string GetDocumentFiledValue( Doc document, string format )
		{
			string s = "";
			// Документ типа "Сделка" не должен отображаться на ПФ, а также контракт с номером, который "Пока не известен".
			if( document._Type != Kesco.Lib.Web.DocTypes.DocType._DogovorDeal && !( document._Type == Kesco.Lib.Web.DocTypes.DocType._DogovorKontrakt && document._Int7 != "" && document._Int7 != "0" ) )			//Аминь :(
				switch( format )
				{
					case "NumddDate":
						s = document._Number + " dd " + document.Date.ToString( "dd.MM.yy" );
						break;
					case "NumOtDate":
						s = document._Number + " от " + document.Date.ToString( "dd.MM.yy" );
						break;
					case "nNumddDate":
						s = "№ " + document._Number + " dd " + document.Date.ToString( "dd.MM.yy" );
						break;
					case "nNumOtDate":
						s = "№ " + document._Number + " от " + document.Date.ToString( "dd.MM.yy" );
						break;
					case "FullName":
						s = document.FullName;
						break;
					case "FullNameEng":
						s = document.FullNameEng;
						break;
					case "NameRusFull":
						if( document.Type.ChildOf( Kesco.Lib.Web.DocTypes.DocType._Dogovor ) )
							s = document.DogovorFullNameRus;
						break;
					case "NameEngFull":
						if( document.Type.ChildOf( Kesco.Lib.Web.DocTypes.DocType._Dogovor ) )
							s = document.DogovorFullNameLat;
						break;
				}

			return s;
		}


		/// <summary>
		/// Получение строкового представления ресурса в соответствии с форматом
		/// </summary>
		/// <param name="res">ресурс</param>
		/// <param name="format">формат вывода ресурса (одно из предопределенных значений)</param>
		/// <returns>строковое представление типизированного поля в соответствии с форматом</returns>
		private string GetResourceFiledValue( V2.Resources.Resource res, string format )
		{
			string s = "";

			if( format.StartsWith( "Currency." ) )
			{
				format = format.Substring( 9 );
				V2.Resources.Currency cur = new Currency( res._ID );
				if( cur != null )
					switch( format )
					{
						case "Oklt":
							s = cur._Oklt;
							break;
					}
			}

			return s;
		}


		/// <summary>
		/// Получение свойства склада (р/с)
		/// </summary>
		/// <param name="store">склад (р/с)</param>
		/// <param name="format">формат вывода свойства склада (одно из предопределенных значений)</param>
		/// <returns>строковое представление типизированного поля в соответствии с форматом</returns>
		private string GetStoreFiledValue( V2.Persons.Sklad2 store, string format )
		{
			string s = "";

			// Проверка того, что выводить нужно не свойства склада, а свойства банка хранителя
			if( format.StartsWith( "Bank." ) )
			{
				if( store._Hranitel.Length > 0 )
					s = GetPersonFiledValue( store.Hranitel, format.Substring( 5 ) );
			}
			else
				switch( format )
				{
					case "IBAN":
						s = store._Iban;
						break;
					case "Name":
						s = store.Name;
						break;
				}

			return s;
		}


		/// <summary>
		/// Получение свойства сотрудника
		/// </summary>
		/// <param name="user">сотрудник</param>
		/// <param name="format">формат вывода свойства лица (одно из предопределенных значений)</param>
		/// <returns>строковое представление типизированного поля в соответствии с форматом</returns>
		private string GetUserFiledValue(Kesco.Lib.Web.Corporate.Employee user, string format)
		{
			string s="";
			string[] fBuilder = format.Split( '.' );

			if( user.Unavailable )
				s = "#" + user._ID;
			else
				switch( fBuilder[0] )
				{
					case "NameEmlFIO":
						s = user._Name;
						break;
				}
			return s;
		}


		/// <summary>
		/// Получение свойства лица
		/// </summary>
		/// <param name="person">лицо</param>
		/// <param name="format">формат вывода свойства лица (одно из предопределенных значений)</param>
		/// <returns>строковое представление типизированного поля в соответствии с форматом</returns>
		private string GetPersonFiledValue( V2.Person person, string format )
		{
			string s = "";
			V2.Person.Card card;
			string _personJP = "";
			string _personJPField = "";
			string _typeSign ="";

			string[] fBuilder = format.Split( '.' );

			if( person.Unavailable )
				s = "#" + person._ID;
			else
				switch( fBuilder[0] )
				{
					case "Name":
						card = person.GetCard( doc.Date );
						if( card != null ) s = card.NameRus;
						break;
					case "NameLat":
						card = person.GetCard( doc.Date );
						if( card != null ) s = card.NameLat;
						break;
					case "Address":
						card = person.GetCard( doc.Date );
						if( card != null ) s = card._Address;
						break;
					case "AddressLat":
						card = person.GetCard( doc.Date );
						if( card != null ) s = card._AddressLat;
						break;
					case "NameAddress":
						card = person.GetCard( doc.Date );
						if( card != null ) s = card.NameRus + " " + card._Address;
						break;
					case "NameAddressLat":
						card = person.GetCard( doc.Date );
						if( card != null ) s = card.NameLat + " " + card._AddressLat;
						break;
					case "SWIFT":
						s = person._Swift;
						break;
					case "OGRN":
						s = person._Ogrn;
						break;
					case "INN":
						s = person._Inn;
						break;
					case "KPP":
						card = person.GetCard( doc.Date );
						if( card != null ) s = card._Kpp;
						break;
					case "NameRuEng":
						card = person.GetCard( doc.Date );
						if( card != null )
						{
							s = card.NameRus;
							s += (s.Length > 0 && card.NameLat.Length > 0) ? " / " : "";
							s += card.NameLat;
						}
						break;
					case "AddressRuEng":
						card = person.GetCard( doc.Date );
						if( card != null )
						{
							s = card._Address;
							s += (s.Length > 0 && card._AddressLat.Length > 0) ? " / " : "";
							s += card._AddressLat;
						}
						break;
					case "PostDP":
						_personJPField = fBuilder[1];
						_typeSign = fBuilder[2];
						if (person._Type.Equals(PersonType._Juridical)) {s = "<font color=red>Лицо не является физическим</font>"; break;}

						if (_personJPField.Length > 0)
						{
							Kesco.Lib.Web.DocTypes.Field personJPField = new Kesco.Lib.Web.DocTypes.Field( _personJPField );
							if( personJPField != null )
								_personJP = doc.GetPropData( personJPField );
							if (_personJP.Length > 0 )
								s = person.PersonNP_GetPostDatelPadeg(_personJP,  doc._Date.Length==0?  Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today): doc._Date, _typeSign);
							else
								s = "<font color=red>Не удалось получить лицо по полю " + _personJPField + "</font>";
						}
						else
							s = "<font color=red>Не удалось получить поле</font>";
						break;
					case "Post":
						 _personJPField = fBuilder[1];
						 _typeSign = fBuilder[2];
						if (person._Type.Equals(PersonType._Juridical)) {s = "<font color=red>Лицо не является физическим</font>"; break;}

						if (_personJPField.Length > 0)
						{
							Kesco.Lib.Web.DocTypes.Field personJPField = new Kesco.Lib.Web.DocTypes.Field( _personJPField );
							if( personJPField != null )
								_personJP = doc.GetPropData( personJPField );
							if (_personJP.Length > 0 )
								s = person.PersonNP_GetPostImenPadeg(_personJP,  doc._Date.Length==0?  Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today): doc._Date, int.Parse(_typeSign));
							else
								s = "<font color=red>Не удалось получить лицо по полю " + _personJPField + "</font>";
						}
						else
							s = "<font color=red>Не удалось получить поле</font>";
						break;
					case "Salutation":
						V2.Person.CardN crd=(V2.Person.CardN)person.GetCard(doc._Date.Length==0?DateTime.Today:doc.Date);

						if (crd!=null)
						{
							if (crd._Sex.Equals("Ж")) s = "Уважаемая"; else s = "Уважаемый";
							s += crd._Name2Rus.Length > 0 ? "&nbsp;" + crd._Name2Rus:"";
							s += crd._Name3Rus.Length > 0 ? "&nbsp;" + crd._Name3Rus:"";
						}
						else
						{
							s = "Уважаемый(ая)";
							s += person._Name;
						}
						s += "!";
						break;
					case "NameFIODP":
						if (person._Type.Equals(PersonType._Juridical)) {s = "<font color=red>Лицо не является физическим</font>"; break;}
						s = person.PersonNP_GetFIODadelPareg(doc._Date.Length==0?DateTime.Today:doc.Date);
						break;
					case "NameFIO":
						if (person._Type.Equals(PersonType._Juridical)) {s = "<font color=red>Лицо не является физическим</font>"; break;}
						V2.Person.CardN crdNameFIO=(V2.Person.CardN)person.GetCard(doc._Date.Length==0?DateTime.Today:doc.Date);
						s = "/";
						if (crdNameFIO !=null)
							s += crdNameFIO._FioRus;
						else
							s += person._Name;
						s += "/";
						break;

				}

			return s;
		}


		/// <summary>
		/// Получение строкового представления базиса
		/// </summary>
		/// <param name="basis">базис поставки</param>
		/// <param name="format">формат вывода базиса (определяет язык и тр. узел)</param>
		/// <returns>строковое представление типизированного поля в соответствии с форматом</returns>
		private string GetBasisFiledValue( V2.BazisPostavki basis, string format )
		{
			string s = "";

			if( !basis.Unavailable && invoice != null )
				s = invoice.BazisPostavki.GetIncoterms( invoice.Date ) + "&nbsp;";

			// определение транспортного узла
			Kesco.Lib.Web.DocTypes.Field field = new Kesco.Lib.Web.DocTypes.Field( format.Substring( 3 ) );
			if( field != null )
			{
				string wesselId = doc.GetPropData( field );
				if( wesselId.Length > 0 )
				{
					V2.TRWesel wes = new V2.TRWesel( wesselId );
				if( format.StartsWith( "Ru." ) )
					s += wes._Name;
				else if( format.StartsWith( "En." ) )
					s += wes._NameLat;
				}
			}

			return s;
		}


		/// <summary>
		/// Получение текста, зависящего от значения поля
		/// </summary>
		/// <param name="val">значение</param>
		/// <param name="format">признак того, как обрабатывать значение</param>
		/// <returns>текст для вывода на П.Ф.</returns>
		private string GetMiscFiledValue( string val, string format )
		{
			string s = "";

			if( format.Length > 0 )
				switch( format )
				{
					case "AssignClaims":
						if( val == "1" )
						{
							string bankName = "";
							InvoiceDocument invoice = doc as InvoiceDocument;
							if( invoice != null && invoice._ProdavetsRS.Length > 0 && !invoice.ProdavetsRS.Unavailable && invoice.ProdavetsRS._Hranitel.Length > 0 )
							{
								V2.Person.Card card = invoice.ProdavetsRS.Hranitel.GetCard( invoice.Date );
								if( card != null ) bankName = card.NameLat;
							}

							s = "This invoice and all rights under it have been assigned to " + bankName;
						}
						break;
				}
			else
				s = val;

			return s;
		}

		#endregion

		#endregion

		public TemplateBase( Doc d )
		{
			doc = d;

			ColumnIds.Add( "clmnProduct" );
			ColumnIds.Add( "clmnQuantity" );
			ColumnIds.Add( "clmnUnit" );
			ColumnIds.Add( "clmnPrice" );
			ColumnIds.Add( "clmnAmount" );
		}
	}


	/// <summary>
	/// Структура с информацией о столбце табличной части
	/// </summary>
	public class TemplatePrintColumnInvoice
	{
		/// <summary>
		/// Идентификатор ячейки в заголовочной строке, содержащий данные о формате вывода столбца.
		/// Формат строки следующий:
		/// clmn&lt;ID&gt;_&lt;Название поля&gt;_&lt;Шаблон вывода&gt;_&lt;выравнивание&gt;_&lt;перенос текста&gt;
		/// </summary>
		public string IdColumn = "";
		/// <summary>
		/// Идентификатор ячейки заголовка - используется при разборе структуры табличной части и ее рендеринге
		/// </summary>
		public string Id = "";
		/// <summary>
		/// Название столбца данных
		/// </summary>
		public string Name;
		/// <summary>
		/// Шаблон вывода данных табличной части для данного столбца
		/// </summary>
		public string Template = "{0}";
		/// <summary>
		/// Выравнивание текста в столбце (формат вывода)
		/// </summary>
		public string Align = "center";
		/// <summary>
		/// Перенос строк в ячейках столбца недопустим (формат вывода)
		/// </summary>
		public bool NoWrap = false;
		/// <summary>
		/// Выводить символ валюты перед значением ячейки (формат вывода)
		/// </summary>
		public bool ShowCurrency = false;


		public TemplatePrintColumnInvoice( string idColumn, string name )
		{
			IdColumn = idColumn;
			Name = name.Replace( "&lt;", "<" ).Replace( "&gt;", ">" );
		}


		/// <summary>
		/// Конструктор, выполняющий разбор параметров столбца табличной части по Id его заголовка
		/// </summary>
		/// <param name="idColumn">Id заголовка, содержащий параметры вывода ячеек столбца со значениями</param>
		public TemplatePrintColumnInvoice( string idColumn )
		{
			IdColumn = idColumn;

			string[] arStr = idColumn.Split( '_' );
			if( arStr.Length > 0 ) Id = arStr[ 0 ];
			if( arStr.Length > 1 ) Name = arStr[ 1 ].Replace( "&lt;", "<" ).Replace( "&gt;", ">" );
			if( arStr.Length > 2 ) Template = arStr[ 2 ];
			if( arStr.Length > 3 ) Align = arStr[ 3 ];
			if( arStr.Length > 4 ) NoWrap = arStr[ 4 ] == "1";
		}
	}


	/// <summary>
	/// Шаблон-заглушка для нереализованных шаблонов
	/// </summary>
	public class TemplateError : ITemplate
	{
		protected Doc doc;


		public TemplateError( Doc d )
		{
			doc = d;
		}


		public void Render( TextWriter w )
		{
			w.Write( "<p>Для документа " + doc.FullName + " не выбран шаблон печатной формы, либо подходящих шаблонов печатных форм не реализовано.</p>" );
		}


		public void UpdateHTMLFieldsValue(bool clearBlueFields){}
	}
}
