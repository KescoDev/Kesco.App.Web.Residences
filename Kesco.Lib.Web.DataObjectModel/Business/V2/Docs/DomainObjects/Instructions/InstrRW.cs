using System;
using System.Collections.Specialized;
using System.Text;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Instructions
{
	public class InstrRW : Doc
	{
		/// <summary>
		/// Поле документа "Основание"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZVKField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1215" ); }
		}

		/// <summary>
		/// Основание
		/// </summary>
		public string _ZVK
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( ZVKField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";
			}
			set { _SetBaseDocs( ZVKField._ID, value ); }
		}

		public V2.Docs.ZVK.ZVKZdPlan ZVK
		{
			get { return _ZVK.Length == 0 ? null : new V2.Docs.ZVK.ZVKZdPlan( _ZVK ); }
		}


		/// <summary>
		/// Поле документа "Организация-заказчик"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1219" ); }
		}

		/// <summary>
		/// Id организации-заказчика
		/// </summary>
		public string _Zakazchik
		{
			get { return GetPropData( ZakazchikField ); }
			set { SetProp( ZakazchikField, value ); }
		}

		/// <summary>
		/// Id Организация-заказчик
		/// </summary>
		public V2.Person Zakazchik
		{
			get { return _Zakazchik.Length == 0 ? null : new V2.Person( _Zakazchik ); }
		}


		/// <summary>
		/// Поле документа "Исполнитель"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   IspolnitelField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1220" ); }
		}

		/// <summary>
		/// Исполнитель
		/// </summary>
		public string _Ispolnitel
		{
			get { return GetPropData( IspolnitelField ); }
			set { SetProp( IspolnitelField, value ); }
		}

		public V2.Person Ispolnitel
		{
			get { return _Ispolnitel.Length == 0 ? null : new V2.Person( _Ispolnitel ); }
		}


		public void FillFromDoc( string idDoc )
		{
			if( idDoc == null || !System.Text.RegularExpressions.Regex.IsMatch( idDoc, "^\\d+$" ) )
				return;

			V2.Docs.Doc d = new Doc( idDoc );
			if( d.Unavailable || d.DataUnavailable )
				return;

			switch( d._Type )
			{
				//заявка
				case Kesco.Lib.Web.DocTypes.DocType._ZVKZdPlan:
					V2.Docs.ZVK.ZVKZdPlan doc = new V2.Docs.ZVK.ZVKZdPlan( idDoc );
					this._Ispolnitel = doc._Prodavets;
					this._Zakazchik = doc._Pokupatel;
					this._ZVK = idDoc;

					break;
			}
		}

		#region TextHTML

		private void BarCode( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td align='right'>" );
			sb.Append( "<img border=0 src='barcode.ashx?id=" + _ID + "'>" );
			sb.Append( "<span style='WIDTH:25px'>&nbsp;</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private string ShortNamePerson( V2.Person p )
		{
			V2.Person.Card crd = p.GetCard( _Date.Length == 0 ? DateTime.Today : Date );
			if( crd == null )
				return p._Name;
			else
				return crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
		}


		private void Logotip_TR( StringBuilder sb )
		{
			sb.Append( "<tr><td><span id='REF1' contenteditable='false'>" );
			if( ZVK._Pokupatel.Length > 0 )
				sb.Append( "<img src='logotip.ashx?personid=" + ZVK._Pokupatel + "'>" );
			sb.Append( "</span></td></tr>" );
		}


		private void Adresat_TD( StringBuilder sb )
		{
			sb.Append( "<td style='WIDTH:40%' valign='top'>" );
			sb.Append( "<table cellpadding='0' cellspacing='0'>" );
			sb.Append( "<tr>" );
			sb.Append( "<td style='FONT-FAMILY:Verdana;FONT-SIZE:10pt;FONT-WEIGHT: bold;'><span class='spnRQ' id='REF3' contenteditable='false'>" );
			if( ZVK._Prodavets.Length > 0 && !ZVK.Prodavets.Unavailable )
			{
				V2.Person.Card crd = ZVK.Prodavets.GetCard( _Date.Length == 0 ? DateTime.Today : Date );
				if( crd != null ) sb.Append( crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat );
			}
			sb.Append( "</span></td>" );
			sb.Append( "</tr>" );
			sb.Append( "<tr>" );
			sb.Append( "<td style='FONT-FAMILY:Verdana;FONT-SIZE:11pt;FONT-WEIGHT: bold;'><span class='spnRQ' id='REF4' contenteditable='false'>" );
			if( ZVK._ProdavetsEmployee.Length > 0 && !ZVK.ProdavetsEmployee.Unavailable
				&& ZVK._Prodavets.Length > 0 && _Date.Length > 0 )
				sb.Append( ZVK.ProdavetsEmployee.PersonNP_GetPostDatelPadeg( ZVK._Prodavets, _Date ) );
			sb.Append( "</span></td>" );
			sb.Append( "</tr>" );
			sb.Append( "<tr>" );
			sb.Append( "<td style='FONT-FAMILY:Verdana;FONT-SIZE:11pt;FONT-WEIGHT: bold;'><span class='spnRQ' id='REF5' contenteditable='false'>" );
			if( ZVK._ProdavetsEmployee.Length > 0 && !ZVK.ProdavetsEmployee.Unavailable )
				sb.Append( ZVK.ProdavetsEmployee.PersonNP_GetFIODadelPareg( _Date.Length == 0 ? DateTime.Today : Date ) );
			sb.Append( "</span></td>" );
			sb.Append( "</tr>" );
			sb.Append( "</table>" );
			sb.Append( "</td>" );
		}


		private string _sep = "<tr><td>&nbsp;</td></tr>";


		public string GetText()
		{
			//Проверка доступа
			if( _ZVK.Length == 0 || ZVK.DataUnavailable ) return "Нет доступа к заявке на заказ ЖД плана. Формирование печатной формы невозможно.";
			if( ZVK._SZ.Length == 0 || ZVK.SZ.DataUnavailable ) return "Нет доступа к служебной записке. Формирование печатной формы невозможно.";
			if( ZVK.SZ._AgentRF.Length == 0 || ZVK.SZ.AgentRF.Unavailable ) return "Нет доступа к экспедитору по РЖД в служебной записке. Формирование печатной формы невозможно.";
			if( ZVK._Pokupatel.Length == 0 || ZVK.Pokupatel.Unavailable ) return "Нет доступа к организации в заявке на заказ ЖД плана. Формирование печатной формы невозможно.";
			if( ZVK._Prodavets.Length == 0 || ZVK.Prodavets.Unavailable ) return "Нет доступа к исполнителю в заявке на заказ ЖД плана. Формирование печатной формы невозможно.";
			if( ZVK.SZ._GPWesel.Length == 0 || ZVK.SZ.GPWesel.Unavailable ) return "Нет доступа к станции назначения в служебной записке на заказ плана ЖД. Формирование печатной формы невозможно.";

			StringBuilder sb = new StringBuilder();

			sb.Append( "<table cellpadding='0' cellspacing='0' style= \"BORDER: white 1px solid; FONT-SIZE: 12pt; WIDTH: 18cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px\" >" );
			Logotip_TR( sb );
			RWHeader( sb );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			RWSubHeader( sb );
			sb.Append( _sep );
			sb.Append( _sep );

			if( ZVK.SZ.GPWesel.Area._ID.Equals( "188" ) ) // Россия
				RWBody( sb );
			else
				RWBody2( sb );

			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			//RWFooter_3( sb );

			Footer_Sign( sb );
			sb.Append( _sep );
			BarCode( sb );
			sb.Append( "</table>" );
			return sb.ToString();
		}


		private void RWHeader( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<table cellpadding='0' cellspacing='0' width='100%'>" );
			sb.Append( "<tr>" );

			sb.Append( "<td style='WIDTH:30%'><span class='spnRQ' id='REF2' contenteditable='false'>Исх.&nbsp;" );
			string _NumDate = "№ " + _Number + "&nbsp;от&nbsp;" +  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date ).ToString( "dd.MM.yyyy" );
			sb.Append( _NumDate );
			sb.Append( "</span></td>" );

			sb.Append( "<td style='WIDTH:30%'>&nbsp;</td>" );
			Adresat_TD( sb );
			sb.Append( "</tr>" );
			sb.Append( "</table>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void RWSubHeader( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<p style='TEXT-INDENT: 25px'>Сообщаем Вам инструкцию по заполнению ж/д накладных для отгрузки в <b><span class='spnRQ' id='REF7' contenteditable='false'>" );
			if( ZVK._MonthShip.Length > 0 )
				sb.Append( Kesco.Lib.Web.DataObjectModel.Env.MonthWhen[ ZVK.MonthShip.Month - 1 ] + " " + ZVK.MonthShip.Year );

			sb.Append( " года </span></b>&nbsp; согласно заявке <b><i>исх. " );
			sb.Append( "<span class='spnRQ' id='REF8' contenteditable='false'>" );
			string _NumDateZVK = "№ " + ZVK._Number + "&nbsp;от&nbsp;" +  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( ZVK._Date ).ToString( "dd.MM.yyyy" );
			sb.Append( _NumDateZVK );
			sb.Append( "</span></i></b>" );

			sb.Append( "<span class='spnRQ' id='REF9' contenteditable='false'>" );
			sb.Append( ZVK.SZ.Resource.Name );
			sb.Append( "</span>" );

			sb.Append( " в количестве " );
			sb.Append( "<span class='spnRQ' id='REF10' contenteditable='false'>" );
			Render_Kolichestvo( sb );
			sb.Append( "</span>" );
			sb.Append( "&nbsp;" );
			sb.Append( "<span class='spnRQ' id='REF11' contenteditable='false'>" );
			Render_Unit( sb );
			sb.Append( "</span>" );
			sb.Append( " по следующим реквизитам:</p>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}

		#region body

		private void RWBody( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<li><b>Станция назначения: </b>" );
			sb.Append( "<span class='spnRQ' id='REF12' contenteditable='false' title='" + ZVK.SZ.GPWesel.Area._Name + "'>" );
			sb.Append( ZVK.SZ.GPWesel._Name );
			sb.Append( ", " );
			sb.Append( ZVK.SZ.GPWesel.RW._Name );
			sb.Append( ", код " );
			sb.Append( ZVK.SZ.GPWesel._ID.PadLeft( 6, '0' ) );

			sb.Append( "</span>" );

			sb.Append( "<li><b>Страна назначения: </b>" );
			sb.Append( "<span class='spnRQ' id='REF13' contenteditable='false'>" );
			sb.Append( ZVK.SZ.Country._Name );
			sb.Append( "</span>" );

			sb.Append( "<li><b>Получатель: </b>" );
			sb.Append( "<span class='spnRQ' id='REF14' contenteditable='false'>" );
			sb.Append( ShortNamePerson( ZVK.SZ.GP ) );
			sb.Append( ", код получателя " + ZVK.SZ._GPRwId );
			sb.Append( ", код ОКПО " + ZVK.SZ._GPOkpo );
			sb.Append( "</span>" );

			sb.Append( "<li><b>Графа 'Особые отметки'</b> из ресурсов <span class='spnRQ' id='REF15' contenteditable='false'>" );
			sb.Append( ShortNamePerson( ZVK.Pokupatel ) + " " );
			sb.Append( "</span>" );
			sb.Append( "<span class='spnRQ' id='REF16' contenteditable='false'>&nbsp;" );
			sb.Append( ZVK.SZ._GPNote );
			sb.Append( "</span>" );

			sb.Append( "<li><b>Пункт перевалки: </b>" );
			sb.Append( "<span class='spnRQ' id='REF17' contenteditable='false'>" );
			sb.Append( ShortNamePerson( ZVK.SZ.GP ) );
			sb.Append( "</span>" );

			if( ZVK.SZ._Primechanie.Length > 0 || ZVK.SZ._AdvNoteStandart.Length > 0 )
			{
				sb.Append( "<div valign='top'>" );
				sb.Append( "<li >" );
				if( ZVK.SZ._Primechanie.Length > 0 )
				{
					sb.Append( ZVK.SZ._Primechanie );
					sb.Append( "<br>" );
				}
				if( ZVK.SZ._AdvNoteStandart.Length > 0 )
					sb.Append( ZVK.SZ._AdvNoteStandart );
				sb.Append( "</div>" );
			}
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void RWBody2( StringBuilder sb )
		{
			//Графа 4
			sb.Append( _sep );
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<b>Графа 4 </b> - Оплата по РЖД -" );
			sb.Append( "<span class='spnRQ' id='REF012' contenteditable='false'>" );
			sb.Append( ShortNamePerson( ZVK.SZ.AgentRF ) ); //краткое русское название экспедитора
			sb.Append( "</span>" );
			sb.Append( ", код ОКПО " );
			sb.Append( "<span class='spnRQ' id='REF013' contenteditable='false'>" );
			sb.Append( ZVK.SZ._GPOkpo ); //ОКПО
			sb.Append( "</span>" );
			sb.Append( ", код плательщика ???" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			//Адрес экспедитора по РЖД
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "Адрес: " );
			sb.Append( "<span class='spnRQ' id='REF014' contenteditable='false'>" );
			sb.Append( ZVK.SZ._AgentRFAddress );
			//V2.Person.Card crdAgentRF=ZVK.SZ.AgentRF.GetCard(_Date.Length==0?DateTime.Today:Date);
			//if(crdAgentRF!=null)
			//	sb.Append(crdAgentRF._Address);
			sb.Append( "</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "Для вывоза водным транспортом, страна назначения - " );
			sb.Append( "<span class='spnRQ' id='REF015' contenteditable='false'>" );
			sb.Append( ZVK.SZ.Country._Name );
			sb.Append( "</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			//Графа 5
			//краткое название грузополучателя
			sb.Append( _sep );
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<b>Графа 5 </b> - " );
			sb.Append( "<span class='spnRQ' id='REF016' contenteditable='false'>" );
			sb.Append( ShortNamePerson( ZVK.SZ.GP ) );
			sb.Append( "</span>" );
			//железнодорожный код
			sb.Append( ", код " );
			sb.Append( "<span class='spnRQ' id='REF017' contenteditable='false'>" );
			sb.Append( ZVK.SZ._GPRwId );
			sb.Append( "</span>" );
			//почтовый адрес
			sb.Append( ", " );
			sb.Append( "<span class='spnRQ' id='REF018' contenteditable='false'>" );
			sb.Append( ZVK.SZ._GPAddress );
			sb.Append( "</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			//Графа 6
			sb.Append( _sep );
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<b>Графа 6 </b> - Из ресурсов " );
			sb.Append( "<span class='spnRQ' id='REF019' contenteditable='false'>" );
			sb.Append( ShortNamePerson( Zakazchik ) );
			sb.Append( "</span>" );
			if( ZVK.SZ._Prodavets.Length > 0 && ZVK.SZ._Pokupatel.Length > 0 )
				sb.Append( " по контракту ___________________________________________" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			sb.Append( "<tr>" );
			sb.Append( "<td>" );

			if( ZVK.SZ._Prodavets.Length > 0 && ZVK.SZ._Pokupatel.Length > 0 )
			{
				sb.Append( "между " );
				sb.Append( "<span class='spnRQ' id='REF0191' contenteditable='false'>" );
				sb.Append( ShortNamePerson( ZVK.SZ.Prodavets ) );
				sb.Append( "</span>" );
				sb.Append( " и " );

				sb.Append( "<span class='spnRQ' id='REF020' contenteditable='false'>" );
				sb.Append( ShortNamePerson( ZVK.SZ.Pokupatel ) );
				sb.Append( "</span>" );
				sb.Append( ", груз следует для " );
				//покупатель
				sb.Append( "<span class='spnRQ' id='REF0201' contenteditable='false'>" );
				sb.Append( ShortNamePerson( ZVK.SZ.Pokupatel ) );
				sb.Append( "</span>" );
			}
			else if( ZVK.SZ._Pokupatel.Length > 0 )
			{
				sb.Append( "<span class='spnRQ' id='REF0191' contenteditable='false'></span>" );
				//sb.Append(" для ");
				sb.Append( "<span class='spnRQ' id='REF020' contenteditable='false'>" );
				//sb.Append(ShortNamePerson(ZVK.SZ.Pokupatel));
				sb.Append( "</span>" );
				sb.Append( ", груз следует для " );
				sb.Append( "<span class='spnRQ' id='REF0201' contenteditable='false'>" );
				sb.Append( ShortNamePerson( ZVK.SZ.Pokupatel ) );
				sb.Append( "</span>" );
			}
			else
			{
				sb.Append( "<span class='spnRQ' id='REF0191' contenteditable='false'></span>" );
				sb.Append( "<span class='spnRQ' id='REF020' contenteditable='false'></span>" );
				sb.Append( "<span class='spnRQ' id='REF0201' contenteditable='false'></span>" );
			}

			sb.Append( ", для вывоза водным транспортом, далее на экспорт. Страна назначения - " );
			sb.Append( "<span class='spnRQ' id='REF0151' contenteditable='false'>" );
			sb.Append( ZVK.SZ.Country._Name );
			sb.Append( "</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			//Графа 7
			sb.Append( _sep );
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<b>Графа 7 </b> - " );
			bool xx = false;
			sb.Append( "<span class='spnRQ' id='REF021' contenteditable='false'>" );
			foreach( V2.TRWesel v in ZVK.SZ.GPBorderWesel )
			{
				if( xx ) sb.Append( " - " );
				xx = true;
				sb.Append( v._Name );
				sb.Append( " " );
				sb.Append( v.RW._Name );
				sb.Append( " (" );
				sb.Append( v.RW._ID );
				sb.Append( ") " );
			}
			sb.Append( "</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			//Графа 8
			sb.Append( _sep );
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<b>Графа 8 </b> - " );
			sb.Append( "<span class='spnRQ' id='REF022' contenteditable='false'>" );
			sb.Append( ZVK.SZ.GPWesel._Name );
			sb.Append( "," );
			sb.Append( ZVK.SZ.GPWesel.RW._Name );
			sb.Append( " ж.д, код " );
			sb.Append( ZVK.SZ.GPWesel.RW._ID );
			sb.Append( "</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			//Графа 11
			sb.Append( _sep );
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<b>Графа 11 </b> - " );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			//Графа 20
			sb.Append( _sep );
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<b>Графа 20 </b> - " );
			sb.Append( "<span class='spnRQ' id='REF023' contenteditable='false'>" );
			sb.Append( ZVK.SZ._AgentOutBorder );
			sb.Append( "</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			//Графа 23
			sb.Append( _sep );
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<b>Графа 23 </b> - " );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void Render_Kolichestvo( StringBuilder sb )
		{
			System.Globalization.NumberFormatInfo nfiDouble = (System.Globalization.NumberFormatInfo) System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 3;

			if( ZVK.SZ._Resource.Length > 0 )
				nfiDouble.CurrencyDecimalDigits = ZVK.SZ.Resource.GetScale4Unit( ZVK.SZ._Unit, 3 );

			sb.Append( "<span class='spnRQ' id='REF10' contenteditable='false'>" );
			if( ZVK.SZ._Kolichestvo.Length > 0 )
				sb.Append(  Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( ZVK.SZ._Kolichestvo ).ToString( "C", nfiDouble ) );
			sb.Append( "</span>" );
		}


		private void Render_Unit( StringBuilder sb )
		{
			sb.Append( "<span class='spnRQ' id='REF11' contenteditable='false'>" );
			sb.Append( ZVK.SZ.Unit._Name );
			sb.Append( "</span>" );
		}

		#endregion

		private void Footer_Sign( StringBuilder sb )
		{
			//			string _space="<span style='WIDTH:200px'>&nbsp;</span>";
			string _post = "";
			string _iof = "";

			//			V2.Person.Card crdE=ZVK.Zakazchik.GetCard(_Date.Length==0?DateTime.Today:Date);
			//			string _ZakazchikCrd=(crdE==null)?ZVK.SZ.AgentRF._Name:crdE.NameRus;

			_post = ZVK.PokupatelEmployee.PersonNP_GetPostImenPadeg( ZVK._Pokupatel, _Date );
			V2.Person.CardN crd = (V2.Person.CardN) ZVK.PokupatelEmployee.GetCard( _Date.Length > 0 ? DateTime.Today : Date );
			if( crd != null ) _iof = crd._IofRus;

			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<table width='100%'>" );
			sb.Append( "<tr>" );
			sb.Append( "" );
			sb.Append( "<td width='10%'></td>" );

			sb.Append( "<td width='40%' align='left'><span class='spnRQ' id='REF19' contenteditable='false' style='FONT-FAMILY:Verdana; FONT-WEIGHT: bold; FONT-SIZE: 11pt'>" );
			sb.Append( _post );
			sb.Append( "</span></td>" );

			//sb.Append("<span class='spnRQ' id='REF25' contenteditable='false' style='FONT-FAMILY:Verdana;FONT-WEIGHT: bold; FONT-SIZE: 11pt'>");
			//sb.Append("&nbsp;"+_ZakazchikCrd);
			//sb.Append("</span>");

			sb.Append( "<td width='40%' align='right'><span class='spnRQ' id='REF20' contenteditable='false' style='FONT-FAMILY:Verdana;FONT-WEIGHT: bold; FONT-SIZE: 11pt'>" );
			sb.Append( _iof );
			sb.Append( "</span></td>" );
			sb.Append( "<td width='10%'></td>" );
			sb.Append( "</tr>" );
			sb.Append( "</table>" );

			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}

		#endregion

		public InstrRW( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._InstrRW;
		}
	}
}