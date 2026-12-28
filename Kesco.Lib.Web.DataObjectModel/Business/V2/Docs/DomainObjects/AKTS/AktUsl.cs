using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.USL;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	/// <summary>
	/// Акт оказание услуг
	/// </summary>
	public class AktUsl: Doc
	{
		#region Generate text

		private void CheckFieldDogovorUE( out bool UE, out string formulaDescr )
		{
			UE=false;
			formulaDescr="";

			if (_Dogovor.Length>0&&!Dogovor.Unavailable&&!Dogovor.DataUnavailable)
			{
				V2.Docs.Doc dc=new V2.Docs.Doc(_Dogovor);
				if (dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{
					if (!Dogovor.DataUnavailable)
						UE=Dogovor.UE;
					formulaDescr=Dogovor._FormulaDescr;
				}
			}
		}


		public string GetNumberDoc()
		{
			string ret="";
			ret+= "<span class=spnRQ id=Akt020000 CONTENTEDITABLE=false>";
			if (_Number.Length>0)
				ret+="&nbsp;№" + _Number;
			else ret+=" ";
			ret+="</span>";
			return ret;
		}


		public string GetDateString(string _emtyStr)
		{
			if (_Date.Length==0) return "<span class=spnRQ id=Akt030000 CONTENTEDITABLE=false >"+_emtyStr+"</span>";
			return "<span class=spnRQ id=Akt030000 CONTENTEDITABLE=false >" + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date).ToString("dd MMMM yyyy г.") + "</span>";
		}


		public string GetDogovorName(string _emtyStr)
		{
			return GetDogovorName(_emtyStr,1);
		}


		public string GetDogovorName(string _emtyStr, int inx)
		{
			string ret="<span class=spnRQ id=Akt040000 CONTENTEDITABLE=false >"+_emtyStr+"</span>";

			if (_Dogovor.Length==0) return ret;
			V2.Docs.Doc d=new V2.Docs.Doc(_Dogovor);
			if (d.Unavailable) return ret;
			if (d.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
			{
				if( d._Type != Kesco.Lib.Web.DocTypes.DocType._DogovorDeal )
				{
					V2.Docs.Dogovora.Dogovor dog=new V2.Docs.Dogovora.Dogovor(_Dogovor);
					if (d.DataUnavailable) return ret;
					ret=dog.NameRusFull;
				}
				else
					ret = "";
			}
			else
				ret=d.FullName;

			if (inx==1)
			{
				ret=ret.ToLower();
				return "<span class=spnRQ id=Akt040000 CONTENTEDITABLE=false >" + ret.Replace("договор","с договором").Replace("счет","со счетом").Replace("приложение","с приложением") +"</span>";
			}

			return "<span class=spnRQ id=Akt040000 CONTENTEDITABLE=false >"+ret+"</span>";
		}


		public string GetPersonName(string _p, int inx, string _emtyStr)
		{
			string ret="<span class=spnRQ id=Akt0"+inx+"0000 CONTENTEDITABLE=false >"+_emtyStr+"</span>";

			if (_p.Length==0) return ret;
			V2.Person p=new V2.Person(_p);
			if (p.Unavailable) return ret;

			V2.Person.Card crd=p.GetCard(_Date.Length==0?DateTime.Today:Date);

			ret="<span class=spnRQ id=Akt0"+inx+"0000 CONTENTEDITABLE=false >";
			ret += crd==null ? p._Name : (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
			ret+="</span>";

			return ret;
		}


		private string GetTypeName()
		{
			if (Type.Unavailable) return "<font color='red'>ТИП ДОКУМЕНТА НЕ ОПРЕДЕЛЕН!</font>";

			string ret = "", name = "";

			if( _Name.Length > 0 ) name = _Name;
			else name = Type.Name;

			ret= "<span class=spnRQ id=Akt010000 CONTENTEDITABLE=false >" + name.ToUpper() + "</span>";
			return ret;
		}


		/// <summary>
		/// Формирование табличной части с оказанными услугами
		/// </summary>
		/// <returns>табличная часть отчета</returns>
		private string GetPositions_AktUSl( bool UE )
		{
			StringBuilder sb = new StringBuilder();

			// Получение табличной части одним запросом - группируем по названию и ресурсу
			string sSql = @"
SELECT
	T.КодРесурса,
	T.РесурсРус,
	T.Количество,
	T.КодЕдиницыИзмерения,
	E.ЕдиницаРус,
	T.Всего,
	NDS.СтавкаНДС,
	T.СуммаНДС
FROM (
	SELECT SUM( Всего ) as Всего, SUM( Количество ) as Количество, КодРесурса, РесурсРус, КодСтавкиНДС, КодЕдиницыИзмерения, SUM( СуммаНДС ) as СуммаНДС
	FROM Документы.dbo.vwОказанныеУслуги (nolock)
	WHERE КодДокумента = @КодДокумента AND КодУчасткаОтправкиВагона IS NOT NULL
	GROUP BY КодРесурса, РесурсРус, КодСтавкиНДС, КодЕдиницыИзмерения
/* Соединение всех строк без удаления дубликатов, т.к. несгруппированные услуги (непривязанные к вагонам) могут содержать одинаковые записи */
	UNION ALL
	SELECT Всего, Количество, КодРесурса, РесурсРус, КодСтавкиНДС, КодЕдиницыИзмерения, СуммаНДС
	FROM Документы.dbo.vwОказанныеУслуги (nolock)
	WHERE КодДокумента = @КодДокумента AND КодУчасткаОтправкиВагона IS NULL
) T
	INNER JOIN Справочники.dbo.СтавкиНДС NDS ON NDS.КодСтавкиНДС = T.КодСтавкиНДС
	LEFT JOIN Справочники.dbo.ЕдиницыИзмерения E ON E.КодЕдиницыИзмерения = T.КодЕдиницыИзмерения
ORDER BY T.РесурсРус, E.ЕдиницаРус";

			SqlCommand cmd = new SqlCommand( sSql );
			cmd.Parameters.Add( "@КодДокумента", this.ID );
			DataTable dt = new DataTable();
			Env.Docs.Find( cmd, dt );

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				DataRow dr = dt.Rows[ i ];
				string resourceId = dr[ "КодРесурса" ].ToString();
				string resourceRus = dr[ "РесурсРус" ].ToString();
				string number = dr[ "Количество" ].ToString();
				string unitId = dr[ "КодЕдиницыИзмерения" ].ToString();
				string unitRus = dr[ "ЕдиницаРус" ].ToString();
				string total = dr[ "Всего" ].ToString();
				string ndsRus = dr[ "СтавкаНДС" ].ToString();
				string nds = dr[ "СуммаНДС" ].ToString();

				// РесурсРус
				sb.Append( "<p style=\"text-indent:25px;\">" + (i + 1) + ". " );
				sb.Append( resourceRus + " " );

				#region Количество и единица измерения

				// есть ресурс и это не 1 месяц (unitId=6 - месяц)
				if( unitId.Length > 0 && !( unitId == "6" && number == "1" ) )
				{
					if(number.Length > 0)
					{
						int kolScale = 0;
						if( resourceId.Length != 0 && unitId.Length != 0 )
							kolScale = ( new V2.Resources.Resource( resourceId ) ).GetScale4Unit( unitId, 0 );

						double dNumber = Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( number );
						sb.Append( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( dNumber, kolScale ) );
					}

					sb.Append( " " + System.Web.HttpUtility.HtmlEncode( unitRus ) );
				}

				#endregion

				#region На сумму

				double dTotal = (double)( total.Length == 0 ? 0M : Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( total ) );

				sb.Append( " на сумму " );
				sb.Append( "<span class=\"spnRQ\" id=\"Akt13" + i.ToString().PadLeft( 4, '0' ) + "\" contenteditable=\"false\">" );
				sb.Append( dTotal.ToString( "N2" ) );
				sb.Append( "</span> " );

				if( _Currency.Length == 0 )
				{
					sb.Append( Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText( dTotal, "0" ).ToLower() );
					sb.Append( " (" );
					sb.Append( Kesco.Lib.Web.DataObjectModel.NumberInWords.GetNumberInWords( dTotal, "0", 0 ).ToLower() );
				}
				else
				{
					sb.Append( Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText( dTotal, ( UE ? "0" : _Currency ) ).ToLower() );
					sb.Append( " (" );
					sb.Append( Kesco.Lib.Web.DataObjectModel.NumberInWords.GetNumberInWords(dTotal, ( UE ? "0" : _Currency ), 0 ).ToLower());
				}
				sb.Append( ")" );

				#endregion

				#region В том числе НДС

				if( nds.Length > 0)
				{
					decimal dNDS = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( nds );

					sb.Append( ", в том числе НДС " );
					if( ndsRus.Length > 0 )
						sb.Append( ndsRus + " " );
					sb.Append( "- в сумме " );
					sb.Append( "<span class=\"spnRQ\" id=\"Akt14" + i.ToString().PadLeft( 4, '0' ) + "\" contenteditable=\"false\">" );
					sb.Append( dNDS.ToString( "N2" ) );
					sb.Append( "</span> " );

					if( _Currency.Length == 0 )
						sb.Append( Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText( (double)dNDS, "0" ).ToLower() );
					else
						sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText( (double)dNDS, ( UE ? "0" : _Currency ) ).ToLower() );
				}

				#endregion

				sb.Append( ";</p>" );
			}

			return sb.ToString();
		}


		private string GetBody_AktUsl()
		{
			StringBuilder sb=new StringBuilder();

			bool UE;
			string _formulaDescr;

			CheckFieldDogovorUE(out UE, out _formulaDescr);

			sb.Append("<p style='TEXT-INDENT: 25px'>");

			// Документ типа "Сделка" не должен отображаться на ПФ
			if( _Dogovor.Length > 0 && !Dogovor.Unavailable )
			{
				if( Dogovor._Type != Kesco.Lib.Web.DocTypes.DocType._DogovorDeal )
				{
					sb.Append("В соответствии ");
					sb.Append(GetDogovorName("договор")+ " ");
				}
				else
					sb.Append( "<span class=spnRQ id=Akt040000 CONTENTEDITABLE=false >&nbsp;</span>" );
			}
			else
				sb.Append("В соответствии ");


			sb.Append(GetPersonName(_Ispolnitel,5,"название исполнителя")+ " ");

			sb.Append("предоставило ");

			sb.Append(GetPersonName(_Zakazchik,6,"название заказчика")+ " ");

			sb.Append("следующие услуги:");
			sb.Append("</p>");

			sb.Append(GetPositions_AktUSl(UE));

			GetItogoUsls(sb, UE,_formulaDescr);
			return sb.ToString();
		}


		private string GetTblBody_AktUsl()
		{
			StringBuilder sb=new StringBuilder();
			System.IO.StringWriter w= new StringWriter(sb);

			sb.Append("<tr>");
				sb.Append("<td  colspan=2 style=\"PADDING-TOP:15px\">");

					sb.Append("<table style=\"BORDER-COLLAPSE: collapse; FONT-SIZE: 10pt; WIDTH:100%\" border=1>");
						sb.Append("<tr>");
							sb.Append("<td align='center'>");
								sb.Append("№");
							sb.Append("</td>");
							sb.Append("<td align='center' nowrap>");
								sb.Append("Наименование работы (услуги)");
							sb.Append("</td>");
							sb.Append("<td align='center' nowrap>");
								sb.Append("Ед. изм.");
							sb.Append("</td>");
							sb.Append("<td align='center'>");
								sb.Append("Количество");
							sb.Append("</td>");
							sb.Append("<td align='center'>");
								sb.Append("Цена");
							sb.Append("</td>");
							sb.Append("<td align='center'>");
								sb.Append("Сумма");
							sb.Append("</td>");
						sb.Append("</tr>");

			if (_Usls.Length>0)
			{
				StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
				USL.FactUsl usl=null;

				for(int i=0; i<col.Count;i++)
				{
					usl=new V2.Docs.USL.FactUsl(col[i]);
					if (usl.Unavailable) continue;
					sb.Append("<tr>");
						sb.Append("<td align='center'>");
						sb.Append(i+1);
						sb.Append("</td>");


						sb.Append("<td>");
						sb.Append(usl._ResourceRus.Length==0?usl._ResourceLat:usl._ResourceRus);
						sb.Append("</td>");

						sb.Append("<td align='center'>");
						if (usl._Unit.Length>0)
							sb.Append(" " + System.Web.HttpUtility.HtmlEncode(usl.Unit._SymbolRus));
						sb.Append("</td>");

						int scale = 0;
						if (usl._Resource.Length != 0)
							scale = usl.Resource.GetScale4Unit(usl._Unit, 0);

						sb.Append("<td align='right'>");
						sb.Append(usl._Kolichestvo.Length == 0 ? "" : " " + Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( usl.Kolichestvo, scale));
						sb.Append("</td>");

						sb.Append("<td align='right'>");
							V3.Page.RenderNumber(w, usl._CostOutNDS,2,2," ");
						sb.Append("</td>");

						sb.Append("<td align='right'>");
							sb.Append("<span class=spnRQ id=Akt14"+i.ToString().PadLeft(4,'0')+" CONTENTEDITABLE=false >");
							sb.Append("<span class=spnRQ id=Akt13"+i.ToString().PadLeft(4,'0')+" CONTENTEDITABLE=false >");
								V3.Page.RenderNumber(w, usl._SummaOutNDS,2,2," ");
							sb.Append("</span>");
							sb.Append("</span>");
						sb.Append("</td>");

					sb.Append("</tr>");
				}
			}

					sb.Append("<tr>");
						sb.Append("<td colspan=5 align='right'>");
							sb.Append("<b>");
							sb.Append("Итого:");
							sb.Append("</b>");
						sb.Append("</td>");
						sb.Append("<td align='right'>");
							sb.Append("<b>");
							sb.Append("<span class=spnRQ id=AktItogOutNds CONTENTEDITABLE=false >");
								V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(SummaOutNDSAll, CurrencyScale),2,2," ");
							sb.Append("</span>");
							sb.Append("</b>");
						sb.Append("</td>");
					sb.Append("</tr>");
					sb.Append("<tr>");
						sb.Append("<td colspan=5 align='right'>");
							sb.Append("<b>");
							sb.Append("Итого НДС:");
							sb.Append("</b>");
						sb.Append("</td>");
						sb.Append("<td align='right'>");
							sb.Append("<b>");
							sb.Append("<span class=spnRQ id=AktItogOutNds CONTENTEDITABLE=false >");
								V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(SummaNDSAll, CurrencyScale),2,2," ");
							sb.Append("</span>");
							sb.Append("</b>");
						sb.Append("</td>");
					sb.Append("</tr>");
					sb.Append("<tr>");
						sb.Append("<td colspan=5 align='right'>");
							sb.Append("<b>");
								sb.Append("Всего (с учетом НДС):");
							sb.Append("</b>");
						sb.Append("</td>");
						sb.Append("<td align='right'>");
							sb.Append("<b>");
							sb.Append("<span class=spnRQ id=AktItogOutNds CONTENTEDITABLE=false >");
								V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(VsegoAll, CurrencyScale),2,2," ");
							sb.Append("</span>");
							sb.Append("</b>");
						sb.Append("</td>");
					sb.Append("</tr>");
					sb.Append("</table>");
				sb.Append("</td>");
			sb.Append("</tr>");

			return sb.ToString();
		}


		private string GetTblZgv_AktUsl()
		{
			StringBuilder sb=new StringBuilder();
			string _addr="";
			sb.Append("<tr>");
				sb.Append("<td  colspan=2 style=\"PADDING-TOP:15px\">");
				sb.Append("<span class=spnRQ id=Akt050000 CONTENTEDITABLE=false >");
				sb.Append("<u><b>");
				if (_Ispolnitel.Length>0 && !Ispolnitel.Unavailable)
				{
					V2.Person.Card crd=Ispolnitel.GetCard(_Date.Length==0?DateTime.Today:Date);
					if (crd==null)
						sb.Append("<span color=red>Нет данных по исполнителю на дату акта.</span>");
					else
					{
						string _isp="";
						_isp=crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;

						if (Ispolnitel._Type.Equals("1"))
						{
							V2.Person.CardJ crdJ=(V2.Person.CardJ)crd;
							if (crdJ._FullName.Length>0)
								_isp=crdJ._FullName + " / " + _isp;
						}
						_addr=(crd._Address.Length==0)? crd._AddressLat: crd._Address;
						sb.Append(_isp);
					}
				}
				else
					sb.Append("&nbsp;");
						sb.Append("</u></b>");
				sb.Append("</span>");
					sb.Append("</td>");
				sb.Append("</tr>");
				sb.Append("<tr>");
				sb.Append("<td colspan=2>");
					sb.Append("<b>");
						sb.Append("Адрес: ");
						sb.Append(_addr);
					sb.Append("</b>");
				sb.Append("</td>");
			sb.Append("</tr>");

			return sb.ToString();
		}


		private string GetTblHeader_AktUsl()
		{
			StringBuilder sb=new StringBuilder();

			sb.Append("<tr>");
				sb.Append("<td  colspan=2 style=\"PADDING-TOP:15px\" align=\"center\" noWrap>");
					sb.Append("<b>");
					sb.Append(GetTypeName());
					sb.Append(" № ");

					sb.Append("<span class=spnRQ id=Akt020000 CONTENTEDITABLE=false>");
						if (_Number.Length==0) sb.Append("б/н");
						else sb.Append(_Number);
					sb.Append("</span>");
					if (_Date.Length>0)
					{
						sb.Append(" от ");

						sb.Append("<span class=spnRQ id=Akt030000 CONTENTEDITABLE=false>");
						sb.Append(Date.ToString("dd MMMM yyyy г."));
						sb.Append("</span>");
					}
					sb.Append("</b>");
				sb.Append("</td>");
			sb.Append("</tr>");
			return sb.ToString();
		}


		private string GetTblSubHeader_AktUsl()
		{
			StringBuilder sb=new StringBuilder();

			sb.Append("<tr>");
				sb.Append("<td  colspan=2 style=\"PADDING-TOP:15px\" align=\"left\">");
					sb.Append("Заказчик: ");
					sb.Append(GetPersonName(_Zakazchik,6,"название заказчика"));
				sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
				sb.Append("<td  colspan=2 align=\"left\">");
					sb.Append("Основание: ");
					sb.Append(GetDogovorName("договор/счет",0));
				sb.Append("</td>");
			sb.Append("</tr>");

			return sb.ToString();
		}


		private void GetItogoUsls(StringBuilder sb, bool UE, string _formulaDescr)
		{
			sb.Append("<p style='TEXT-INDENT: 25px'>");
			sb.Append("Всего предоставлено услуг на сумму ");

			StringWriter w = new StringWriter(sb);

			sb.Append("<span class=spnRQ id=Akt150000 CONTENTEDITABLE=false >");
			V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(VsegoAll, CurrencyScale),2,2," ");
			sb.Append("</span>");

			sb.Append(" ");
			if (_Currency.Length==0)
			{
				sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText((double)VsegoAll,"0").ToLower());
				sb.Append(" (");
				sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetNumberInWords((double)VsegoAll,"0",0).ToLower());
			}
			else
			{
				sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText((double)VsegoAll,((UE)?"0":_Currency)).ToLower());
				sb.Append(" (");
				sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetNumberInWords((double)VsegoAll,((UE)?"0":_Currency),0).ToLower());
			}
			sb.Append(")");

			if (SummaNDSAll>0)
			{
				sb.Append(", в том числе НДС ");

				sb.Append("- в сумме ");
				sb.Append("<span class=spnRQ id=Akt160000 CONTENTEDITABLE=false >");
				V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(SummaNDSAll, CurrencyScale),2,2," ");
				sb.Append("</span>");

				sb.Append(" ");
				if (_Currency.Length==0)
					sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText((double)SummaNDSAll,"0").ToLower());
				else
					sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText((double)SummaNDSAll,((UE)?"0":_Currency)).ToLower());
			}
			sb.Append(".</p>");

			if (_formulaDescr.Length>0)
			{
				sb.Append("<p style='TEXT-INDENT: 25px'>");
				sb.Append(_formulaDescr);
				sb.Append(".</p>");
			}
		}


		private void GetPatternSubFooterText(StringBuilder sb)
		{
			sb.Append(@"<p style='TEXT-INDENT: 25px'>Вышеуказанные услуги предоставлены в полном объеме, качественно и в срок.
				Заказчик претензий по объему, качеству и срокам оказания услуг не имеет.</p>");
		}


		private void GetPostEmlAndPersonName(string _p, ref Hashtable ht, int inx)
		{
			ht["post"]="";
			ht["eml"]="";
			ht["person"]="";

			ht["person"]=GetPersonName(_p,inx,"");

			DataTable dt=new DataTable();
			SqlCommand cmd = new SqlCommand( @"
SELECT ИОФРус,Должность FROM Справочники.dbo.vwКарточкиФизЛиц ФизЛица INNER JOIN
(
	SELECT КодЛицаПотомка КодЛица,Описание Должность FROM Справочники.dbo.vwСвязиЛиц Связи
	WHERE КодЛицаРодителя=@КодЛица AND Параметр=1 AND КодТипаСвязиЛиц=1 AND @Дата BETWEEN От AND До
) X ON ФизЛица.КодЛица=X.КодЛица
WHERE @Дата BETWEEN От AND До " );
			cmd.Parameters.Add("@КодЛица",_p);
			cmd.Parameters.Add("@Дата",(_Date.Length>0)?Date:DateTime.Today);

			Env.Persons.Find( cmd, dt );

			bool fl=true;

			switch(inx)
			{
				case 5:
					if (_IspolnitelSuper.Length>0)
					{
						ht["post"]=_IspolnitelSuperPost;
						ht["eml"]=_IspolnitelSuper;
						fl=false;
					}
					break;
				case 6:
					if (_ZakazchikSuper.Length>0)
					{
						ht["post"]=_ZakazchikSuperPost;
						ht["eml"]=_ZakazchikSuper;
						fl=false;
					}
					break;
			}

			if (fl)
			{
				if (dt.Rows.Count!=1) return;

				ht["post"]=dt.Rows[0]["Должность"];
				ht["eml"]=dt.Rows[0]["ИОФРус"];
			}
		}


		private void GetBarCode(StringBuilder sb)
		{
			sb.Append("<tr>");
			sb.Append("<td align='right' colspan=2 style=\"PADDING-TOP:15px\">");
			sb.Append("<img border=0 src='barcode.ashx?id="+_ID+"'>");
			sb.Append("<span style='WIDTH:25px'>&nbsp;</span>");
			sb.Append("</td>");
			sb.Append("</tr>");
		}


		private void GetTbl_Signers(StringBuilder sb)
		{
			sb.Append("<tr>");
				sb.Append("<td  colspan=2 style=\"PADDING-TOP:40px\">");

					sb.Append("<table style=\"BORDER-COLLAPSE: collapse; FONT-SIZE: 10pt; WIDTH:100%\">");
						sb.Append("<tr>");

							Hashtable htIspolnitel=new Hashtable();
							htIspolnitel.Add("post","");
							htIspolnitel.Add("person","");
							htIspolnitel.Add("eml","");
							GetPostEmlAndPersonName(_Ispolnitel,ref htIspolnitel,5);

							sb.Append("<td>");
								sb.Append("Исполнитель:");
							sb.Append("</td>");
							sb.Append("<td>");
								sb.Append("_____________");
							sb.Append("</td>");
							sb.Append("<td>");
								sb.Append("/");
								sb.Append(htIspolnitel["eml"].ToString());
								sb.Append("/");
							sb.Append("</td>");

							Hashtable htZakazchik=new Hashtable();
							htZakazchik.Add("post","");
							htZakazchik.Add("person","");
							htZakazchik.Add("eml","");
							GetPostEmlAndPersonName(_Zakazchik,ref htZakazchik,6);

							sb.Append("<td>");
								sb.Append("Заказчик:");
							sb.Append("</td>");
							sb.Append("<td>");
								sb.Append("_____________");
							sb.Append("</td>");
							sb.Append("<td>");
								sb.Append("/");
								sb.Append(htZakazchik["eml"].ToString());
								sb.Append("/");
							sb.Append("</td>");

						sb.Append("</tr>");
						sb.Append("<tr>");
								sb.Append("<td colspan=3 align='center' style=\"FONT-SIZE:7pt\">");
									sb.Append("подпись");
								sb.Append("</td>");
								sb.Append("<td colspan=3 align='center' style=\"FONT-SIZE:7pt\">");
									sb.Append("подпись");
								sb.Append("</td>");
						sb.Append("</tr>");

						sb.Append("<tr>");
							sb.Append("<td colspan=2 align='right'>");
								sb.Append("М.П.");
							sb.Append("</td>");
							sb.Append("<td>");
								sb.Append("&nbsp;");
							sb.Append("</td>");
							sb.Append("<td colspan=2 align='right'>");
								sb.Append("М.П.");
							sb.Append("</td>");
							sb.Append("<td>");
								sb.Append("&nbsp;");
							sb.Append("</td>");
						sb.Append("</tr>");
					sb.Append("</table>");

				sb.Append("</td>");
			sb.Append("</tr>");
		}


		public string GetText_AktUsl()
		{
			StringBuilder sb=new StringBuilder();

			sb.Append("<table cellpadding='0' cellspacing='0' style='MARGIN-LEFT: 1cm; FONT-SIZE: 10pt; WIDTH: 18cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse;'>");
			sb.Append("<tr style='FONT-WEIGHT: bold;HEIGHT: 3cm' align='center' valign='middle'>");
			sb.Append("<td colspan='2'>");
			sb.Append(GetTypeName());
			sb.Append(GetNumberDoc());
			sb.Append("</td>");
			sb.Append("</tr>");

			sb.Append("<tr style='HEIGHT: 30px'>");
			sb.Append("<td style='WIDTH:13.5cm'>");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:13.5cm' align='center'>");
			sb.Append(GetDateString("дата документа"));
			sb.Append("</td>");
			sb.Append("</tr>");

			sb.Append("<tr>");
			sb.Append("<td colspan='2' valign='top'>");
			sb.Append(GetBody_AktUsl());

			GetPatternSubFooterText(sb);

			sb.Append("</td>");
			sb.Append("</tr>");

			sb.Append("<tr style='HEIGHT: 3cm'>");
			sb.Append("<td colspan='2'>&nbsp;");
			sb.Append("</td>");
			sb.Append("</tr>");

			sb.Append("<tr style='FONT-WEIGHT: bold; HEIGHT: 2cm'>");
			sb.Append("<td style='WIDTH:13.5cm' align='center'>");
			sb.Append("ИСПОЛНИТЕЛЬ:");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:13.5cm' align='center'>");
			sb.Append("ЗАКАЗЧИК:");
			sb.Append("</td>");
			sb.Append("</tr>");

			Hashtable htIspolnitel=new Hashtable();

			htIspolnitel.Add("post","");
			htIspolnitel.Add("person","");
			htIspolnitel.Add("eml","");

			GetPostEmlAndPersonName(_Ispolnitel,ref htIspolnitel,5);

			Hashtable htZakazchik=new Hashtable();
			htZakazchik.Add("post","");
			htZakazchik.Add("person","");
			htZakazchik.Add("eml","");

			GetPostEmlAndPersonName(_Zakazchik,ref htZakazchik,6);

			sb.Append("<tr style='FONT-WEIGHT: bold;HEIGHT: 2cm'>");
			sb.Append("<td style='WIDTH:13.5cm' align='left'>");
			sb.Append(htIspolnitel["post"].ToString()+"<br>");
			sb.Append(htIspolnitel["person"].ToString());
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:13.5cm' align='left'>");
			sb.Append(htZakazchik["post"].ToString()+"<br>");
			sb.Append(htZakazchik["person"].ToString());
			sb.Append("</td>");
			sb.Append("</tr>");

			sb.Append("<tr style='FONT-WEIGHT: bold;'>");
			sb.Append("<td style='WIDTH:13.5cm' align='left'>");
			sb.Append("________________/");
			sb.Append(htIspolnitel["eml"].ToString());
			sb.Append("/");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:13.5cm' align='left'>");
			sb.Append("________________/");
			sb.Append(htZakazchik["eml"].ToString());
			sb.Append("/");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr><td colspan=2>&nbsp;</td></tr>");
			GetBarCode(sb);

			sb.Append("</table>");

			return sb.ToString();
		}


		public string GetText_AktUsl_Table()
		{
			StringBuilder sb=new StringBuilder();

			bool UE;
			string _formulaDescr;

			CheckFieldDogovorUE(out UE, out _formulaDescr);

			sb.Append("<table cellpadding='0' cellspacing='0' style='MARGIN-LEFT: 1cm; FONT-SIZE: 10pt; WIDTH: 18cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse;'>");

			sb.Append(GetTblZgv_AktUsl());
			sb.Append(GetTblHeader_AktUsl());
			sb.Append(GetTblSubHeader_AktUsl());
			sb.Append(GetTblBody_AktUsl());

			sb.Append("<tr>");
			sb.Append("<td colspan='2' valign='top' style=\"PADDING-TOP:15px\">");
				GetItogoUsls(sb,UE,_formulaDescr);
			sb.Append("</td>");
			sb.Append("</tr>");

			sb.Append("<tr>");
			sb.Append("<td colspan='2' valign='top' style=\"PADDING-TOP:15px\">");
				GetPatternSubFooterText(sb);
			sb.Append("</td>");
			sb.Append("</tr>");

			GetTbl_Signers(sb);
			GetBarCode(sb);

			sb.Append("</table>");

			return sb.ToString();
		}

		#endregion

		#region Описание полей документа
		/// <summary>
		/// Дата проводки
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DateProvodkiField			{get{return new Kesco.Lib.Web.DocTypes.Field("804");}}
		public string _DateProvodki	{get{return GetPropData(DateProvodkiField);}		set{SetProp(DateProvodkiField,value);}}
		public DateTime DateProvodki	{get{ return _DateProvodki.Length==0?DateTime.Today: Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateProvodki);}}

		/// <summary>
		/// Валюта
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   CurrencyField			{get{return new Kesco.Lib.Web.DocTypes.Field("806");}}
		public string _Currency	{get{return GetPropData(CurrencyField);}		set{SetProp(CurrencyField,value);}}
		public override Resources.Currency Currency {get{return _Currency.Length==0?null:new Resources.Currency(_Currency);}}

		/// <summary>
		/// Исполнитель
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   IspolnitelField			{get{return new Kesco.Lib.Web.DocTypes.Field("582");}}
		public string _Ispolnitel	{get{return GetPropData(IspolnitelField);}		set{SetProp(IspolnitelField,value);}}
		public V2.Person Ispolnitel	{get{ return _Ispolnitel.Length==0?null:new V2.Person(_Ispolnitel);}}

		/// <summary>
		/// БС исполнителя
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   IspolnitelBSField			{get{return new Kesco.Lib.Web.DocTypes.Field("1505");}}
		public string _IspolnitelBS	{get{return GetPropData(IspolnitelBSField);}		set{SetProp(IspolnitelBSField,value);}}
		public V2.Persons.Sklad2 IspolnitelBS	{get{ return _IspolnitelBS.Length==0?null:new V2.Persons.Sklad2(_IspolnitelBS);}}

		/// <summary>
		/// БС реквизиты исполнителя
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   IspolnitelBSDataField			{get{return new Kesco.Lib.Web.DocTypes.Field("1508");}}
		public string _IspolnitelBSData	{get{return GetPropData(IspolnitelBSDataField);}		set{SetProp(IspolnitelBSDataField,value);}}

		/// <summary>
		/// Руководитель исполнителя
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   IspolnitelSuperField			{get{return new Kesco.Lib.Web.DocTypes.Field("1414");}}
		public string _IspolnitelSuper	{get{return GetPropData(IspolnitelSuperField);}		set{SetProp(IspolnitelSuperField,value);}}

		/// <summary>
		/// Должность руководителя исполнителя
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   IspolnitelSuperPostField			{get{return new Kesco.Lib.Web.DocTypes.Field("1415");}}
		public string _IspolnitelSuperPost	{get{return GetPropData(IspolnitelSuperPostField);}		set{SetProp(IspolnitelSuperPostField,value);}}

		/// <summary>
		/// Бухгалтер
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   BuhgalterTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("1506");}}
		public string _BuhgalterText	{get{return GetPropData(BuhgalterTextField);}		set{SetProp(BuhgalterTextField,value);}}

		/// <summary>
		/// Бухгалтер по расчету
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   BuhgalterTextAccountField			{get{return new Kesco.Lib.Web.DocTypes.Field("1507");}}
		public string _BuhgalterTextAccount	{get{return GetPropData(BuhgalterTextAccountField);}		set{SetProp(BuhgalterTextAccountField,value);}}

		/// <summary>
		/// Заказчик
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikField			{get{return new Kesco.Lib.Web.DocTypes.Field("583");}}
		public string _Zakazchik	{get{return GetPropData(ZakazchikField);}		set{SetProp(ZakazchikField,value);}}
		public V2.Person Zakazchik	{get{ return _Zakazchik.Length==0?null:new V2.Person(_Zakazchik);}}

		/// <summary>
		/// Руководитель заказчика
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikSuperField			{get{return new Kesco.Lib.Web.DocTypes.Field("1416");}}
		public string _ZakazchikSuper	{get{return GetPropData(ZakazchikSuperField);}		set{SetProp(ZakazchikSuperField,value);}}

		/// <summary>
		/// Должность руководителя заказчика
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikSuperPostField			{get{return new Kesco.Lib.Web.DocTypes.Field("1417");}}
		public string _ZakazchikSuperPost	{get{return GetPropData(ZakazchikSuperPostField);}		set{SetProp(ZakazchikSuperPostField,value);}}

		/// <summary>
		/// Поле документа "Договор"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DogovorField { get { return new Kesco.Lib.Web.DocTypes.Field( "584" ); } }
		/// <summary>
		/// Id документа "Договор"
		/// </summary>
		public string _Dogovor
		{
			get { return _GetBaseDoc( DogovorField._ID ); }
			set { _SetBaseDocs( DogovorField._ID, value ); }
		}
		/// <summary>
		/// Договор
		/// </summary>
		public V2.Docs.Dogovora.Dogovor Dogovor
		{
			get{ return _Dogovor.Length == 0 ? null : new V2.Docs.Dogovora.Dogovor( _Dogovor ); }
		}


		/// <summary>
		/// Поле документа "Приложение"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PrilozhenieField { get { return new Kesco.Lib.Web.DocTypes.Field( "585" ); } }
		/// <summary>
		/// Id документа "Приложение"
		/// </summary>
		public string _Prilozhenie
		{
			get { return _GetBaseDoc( PrilozhenieField._ID ); }
			set { _SetBaseDocs( PrilozhenieField._ID, value ); }
		}
		/// <summary>
		/// Приложение
		/// </summary>
		public V2.Docs.Dogovora.Prilozhenie Prilozhenie
		{
			get{ return _Prilozhenie.Length == 0 ? null : new V2.Docs.Dogovora.Prilozhenie( _Prilozhenie ); }
		}


		/// <summary>
		/// Поле документа "Коносамент"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   BillOfLadingField { get { return new Kesco.Lib.Web.DocTypes.Field( "1634" ); } }
		/// <summary>
		/// Id документа "Коносамент"
		/// </summary>
		public string _BillOfLading
		{
			get { return _GetBaseDocs( BillOfLadingField._ID ); }
			set{_SetBaseDocs( BillOfLadingField._ID, value ); }
		}
		/// <summary>
		/// Коносамент
		/// </summary>
		public V2.Docs.Doc BillOfLading
		{
			get { return _BillOfLading.Length == 0 ? null : new V2.Docs.Doc( _BillOfLading ); }
		}


		#region Корректировки

		/// <summary>
		/// Поле документа "Документ корректирующий"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   CorrectingFlagField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1749" ); }
		}
		/// <summary>
		/// Документ корректирующий
		/// </summary>
		public string _CorrectingFlag
		{
			get { return GetPropData( CorrectingFlagField ); }
			set{ SetProp( CorrectingFlagField, value ); }
		}


		/// <summary>
		/// Поле "Корректируемый документ"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field CorrectingDocField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1750"); }
		}
		/// <summary>
		/// ID корректируемого документа
		/// </summary>
		public string _CorrectingDoc
		{
			get { return _GetBaseDoc( CorrectingDocField._ID ); }
			set { _SetBaseDocs( CorrectingDocField._ID, value ); }
		}
		/// <summary>
		/// Корректируемый документ (Акт)
		/// </summary>
		public V2.Docs.AKTS.AktUsl CorrectingDoc
		{
			get { return _CorrectingDoc.Length == 0 ? null : new V2.Docs.AKTS.AktUsl(_CorrectingDoc); }
		}


		/// <summary>
		/// Документ откорректирован
		/// </summary>
		public bool IsCorrected
		{
			get { return !New && _GetSequelDocs( CorrectingDocField._ID ).Length > 0; }
		}
		/// <summary>
		/// Id корректирующего документа (ТТН)
		/// </summary>
		public string _CorrectingSequelDoc
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetSequelDocs( CorrectingDocField._ID ) );
				return ( col.Count > 0 ) ? col[0] : "";
			}
		}
		/// <summary>
		/// Корректирующий документ (ТТН)
		/// </summary>
		public Doc CorrectingSequelDoc
		{
			get { return ( _CorrectingSequelDoc.Length > 0 ) ? new Doc( _CorrectingSequelDoc ) : null; }
		}

		#endregion


		public Kesco.Lib.Web.DocTypes.Field   GOPersonField			{get{return new Kesco.Lib.Web.DocTypes.Field("802");}}  //ГО
		public string _GOPerson	{get{return GetPropData(GOPersonField);}		set{SetProp(GOPersonField,value);}}
		public V2.Person GOPerson	{get{ return _GOPerson.Length==0?null:new V2.Person(_GOPerson);}}


		public Kesco.Lib.Web.DocTypes.Field   GOPersonNoteField			{get{return new Kesco.Lib.Web.DocTypes.Field("938");}}  //отметки ГО
		public string _GOPersonNote	{get{return GetPropData(GOPersonNoteField);}		set{SetProp(GOPersonNoteField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   GOPersonDataField			{get{return new Kesco.Lib.Web.DocTypes.Field("826");}}  //Реквизиты ГО
		public string _GOPersonData	{get{return GetPropData(GOPersonDataField);}		set{SetProp(GOPersonDataField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   GOPersonWeselField			{get{return new Kesco.Lib.Web.DocTypes.Field("807");}}  //Пункт отправления
		public string _GOPersonWesel	{get{return GetPropData(GOPersonWeselField);}		set{SetProp(GOPersonWeselField,value);}}
		public V2.TRWesel GOPersonWesel	{get{ return _GOPersonWesel.Length==0?null:new V2.TRWesel(_GOPersonWesel);}}


		public Kesco.Lib.Web.DocTypes.Field   GPPersonField			{get{return new Kesco.Lib.Web.DocTypes.Field("803");}}  //ГП
		public string _GPPerson	{get{return GetPropData(GPPersonField);}		set{SetProp(GPPersonField,value);}}
		public V2.Person GPPerson	{get{ return _GPPerson.Length==0?null:new V2.Person(_GPPerson);}}


		public Kesco.Lib.Web.DocTypes.Field   GPPersonNoteField			{get{return new Kesco.Lib.Web.DocTypes.Field("939");}}  //отметки ГП
		public string _GPPersonNote	{get{return GetPropData(GPPersonNoteField);}		set{SetProp(GPPersonNoteField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   GPPersonDataField			{get{return new Kesco.Lib.Web.DocTypes.Field("827");}}  //Реквизиты ГП
		public string _GPPersonData	{get{return GetPropData(GPPersonDataField);}		set{SetProp(GPPersonDataField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   GPPersonWeselField			{get{return new Kesco.Lib.Web.DocTypes.Field("808");}}  //Пункт назначения
		public string _GPPersonWesel	{get{return GetPropData(GPPersonWeselField);}		set{SetProp(GPPersonWeselField,value);}}
		public V2.TRWesel GPPersonWesel	{get{ return _GPPersonWesel.Length==0?null:new V2.TRWesel(_GPPersonWesel);}}


		public Kesco.Lib.Web.DocTypes.Field   PrimechanieField			{get{return new Kesco.Lib.Web.DocTypes.Field("588");}}  //Примечание
		public string _Primechanie	{get{return GetPropData(PrimechanieField);}		set{SetProp(PrimechanieField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   KursField			{get{return new Kesco.Lib.Web.DocTypes.Field("1046");}}  //Курс
		public string _Kurs	{get{return GetPropData(KursField);}		set{SetProp(KursField,value);}}

		/// <summary>
		/// Поле документа "Распределение"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DistributionField { get { return new Kesco.Lib.Web.DocTypes.Field("1350"); } }
		/// <summary>
		/// Id документов распределения
		/// </summary>
		public string _Distribution
		{
			get { return _GetBaseDocs( DistributionField._ID ); }
			set{ _SetBaseDocs( DistributionField._ID, value ); }
		}
		/// <summary>
		/// Документы распределения
		/// </summary>
		public V2.Docs.Doc[] Distribution
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Distribution );
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		public Kesco.Lib.Web.DocTypes.Field   FormulaDescrField			{get{return new Kesco.Lib.Web.DocTypes.Field("1063");}}  //описание формулы
		public string _FormulaDescr {get{return GetPropData(FormulaDescrField);}		set{SetProp(FormulaDescrField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   HTMLTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("1071");}}  //текст
		public override string _HTMLText {get{return GetPropData(HTMLTextField);}		set{SetProp(HTMLTextField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   SchetPredField { get { return new Kesco.Lib.Web.DocTypes.Field( "1504" ); } }
		public string _SchetPred
		{
			get{ return _GetBaseDocs( SchetPredField._ID ); }
			set{ _SetBaseDocs( SchetPredField._ID, value ); }
		}
		public Doc[] SchetPred
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_SchetPred);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}


		/// <summary>
		/// Поле документа "Платежные документы"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PlatezhkiField { get { return new Kesco.Lib.Web.DocTypes.Field( "1633" ); } }
		/// <summary>
		/// Id документов "Платежные документы"
		/// </summary>
		public string _Platezhki
		{
			get{ return _GetBaseDocs( PlatezhkiField._ID ); }
			set{ _SetBaseDocs( PlatezhkiField._ID, value ); }
		}
		/// <summary>
		/// Платежные документы
		/// </summary>
		public V2.Docs.Doc[] Platezhki
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Platezhki);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		#endregion

		#region FactUsl

		public string _nfKolichestvo
		{
			get { return "Kolichestvo"; }
		}

		public string _nfCostOutNDS
		{
			get { return "CostOutNDS"; }
		}

		public string _nfSummaOutNDS
		{
			get { return "SummaOutNDS"; }
		}

		public string _nfSummaNDS
		{
			get { return "SummaNDS"; }
		}

		public string _nfVsego
		{
			get { return "Vsego"; }
		}

		public string _nfStavkaNDS
		{
			get { return "StavkaNDS"; }
		}

		public Kesco.Lib.Web.DocTypes.Field   UslField			{get{return new Kesco.Lib.Web.DocTypes.Field("805");}}  //Транспортная часть

		public string _Usls {get{return GetProp("usls",new Kesco.Lib.Web.Entities.LoadDelegate(LoadUsls));}set{SetProp("usls",value);}}

		public USL.FactUsl[] Usls
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
				USL.FactUsl[] arr = new USL.FactUsl[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new USL.FactUsl(col[i]);
				return arr;
			}
		}
		public void LoadUslsOstatki(DataTable dt)
		{
			if(dt.Rows.Count>0)
			{
				int cnt = dt.Rows.Count;
				StringCollection col = new StringCollection();
				USL.FactUsl[] arr = new USL.FactUsl[cnt];

				for(int i=0;i<arr.Length;i++)
				{
					USL.FactUsl usl = arr[i] = new USL.FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());

					usl._Document = this._ID; //GetCellValue(dt.Rows[i],"КодДокумента");
					usl._Agent1 = "0";
					usl._Agent2 = "1";
					//usl._MrisSale = GetCellValue(dt.Rows[i],"КодДвиженияНаСкладе");
					usl._Delivery =  GetCellValue(dt.Rows[i],"КодУчасткаОтправкиВагона");
					usl._Resource = GetCellValue(dt.Rows[i],"КодРесурса");
					usl._ResourceRus = GetCellValue(dt.Rows[i],"РесурсРус");
					usl._ResourceLat = GetCellValue(dt.Rows[i],"РесурсЛат");
					usl._Kolichestvo = GetCellValue(dt.Rows[i],"Количество");
					usl._Unit = GetCellValue(dt.Rows[i],"КодЕдиницыИзмерения");
					usl._CostOutNDS = GetCellValue(dt.Rows[i],"ЦенаБезНДС");
					usl._StavkaNDS = GetCellValue(dt.Rows[i],"КодСтавкиНДС");
					usl._SummaNDS = GetCellValue(dt.Rows[i],"СуммаНДС");
					usl._SummaOutNDS = GetCellValue(dt.Rows[i],"СуммаБезНДС");
					usl._Vsego = GetCellValue(dt.Rows[i],"Всего");
					usl._Order = GetCellValue(dt.Rows[i],"Порядок");
					usl._MCoef = GetCellValue(dt.Rows[i],"Коэффициент");

					col.Add(usl._ID);
				}
				props["usls"]=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}

		}
		public void LoadUsls()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( @"
IF object_id('tempdb..#UslData') IS NOT NULL DROP TABLE #UslData
CREATE TABLE #UslData (
	КодОказаннойУслуги int,
	GuidОказаннойУслуги uniqueidentifier PRIMARY KEY,
	КодДокумента int, Агент1 tinyint, Агент2 tinyint,
	КодУчасткаОтправкиВагона int, КодОтправкиВагона int, ОтправкаВагона nvarchar(300), НомерВагона varchar(100),
	КодРесурса int, РесурсРус nvarchar(300), РесурсЛат varchar(300), Количество float, КодЕдиницыИзмерения int, Коэффициент float,
	ЦенаБезНДС money, КодСтавкиНДС int, СуммаНДС money, СуммаБезНДС money, Всего money, Порядок int, Изменил int, Изменено datetime,
	Перевыставлена int)

INSERT #UslData
SELECT
	КодОказаннойУслуги, GuidОказаннойУслуги, КодДокумента, Агент1, Агент2,
	КодУчасткаОтправкиВагона, NULL КодОтправкиВагона, '' ОтправкаВагона, '' НомерВагона,
	КодРесурса, РесурсРус, РесурсЛат, Количество, КодЕдиницыИзмерения, Коэффициент,
	ЦенаБезНДС, КодСтавкиНДС, СуммаНДС, СуммаБезНДС, Всего,
Порядок, Изменил, Изменено, 0 Перевыставлена
FROM vwОказанныеУслуги (nolock)
WHERE КодДокумента = " + _ID + @"

UPDATE #UslData
SET Перевыставлена = 1
FROM #UslData
WHERE EXISTS(SELECT * FROM НаборыУслуг (nolock) WHERE GuidОказаннойУслугиВходящей = #UslData.GuidОказаннойУслуги)

UPDATE #UslData
SET НомерВагона = CONVERT(varchar, Участки.НомерВагона) + ISNULL(' [' + CONVERT(varchar, Участки.ДатаОтправления, 104) + ']',''),
	КодОтправкиВагона = Участки.КодОтправкиВагона,
	ОтправкаВагона = Отправки.ОтправкаВагона
FROM #UslData
	INNER JOIN vwОтправкаВагоновУчастки Участки ON #UslData.КодУчасткаОтправкиВагона = Участки.КодУчасткаОтправкиВагона
	INNER JOIN vwОтправкаВагонов Отправки ON Отправки.КодОтправкиВагона = Участки.КодОтправкиВагона

SELECT * FROM #UslData
ORDER BY Порядок

IF object_id('tempdb..#UslData') IS NOT NULL DROP TABLE #UslData", dt );

			USL.FactUsl usl;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				string cod = dt.Rows[i]["КодОказаннойУслуги"].ToString();

				usl = new USL.FactUsl (dt.Rows[i]["КодОказаннойУслуги"].ToString());

				usl.Populate(dt.Rows[i],USL.FactUsl.DefaultMapping);
//				usl._Document = GetCellValue(dt.Rows[i],"КодДокумента");
				//usl._Agent1 = GetCellValue(dt.Rows[i],"Агент1");
				//usl._Agent2 = GetCellValue(dt.Rows[i],"Агент2");
//				usl._Delivery = GetCellValue(dt.Rows[i],"КодУчасткаОтправкиВагона");
//				usl._Resource = GetCellValue(dt.Rows[i],"КодРесурса");
				usl._ResourceRus = GetCellValue(dt.Rows[i],"РесурсРус");
				usl._ResourceLat = GetCellValue(dt.Rows[i],"РесурсЛат");
//				usl._Kolichestvo = GetCellValue(dt.Rows[i],"Количество");
//				usl._Unit = GetCellValue(dt.Rows[i],"КодЕдиницыИзмерения");
//				usl._CostOutNDS = GetCellValue(dt.Rows[i],"ЦенаБезНДС");
//				usl._StavkaNDS = GetCellValue(dt.Rows[i],"КодСтавкиНДС");
//				usl._SummaNDS = GetCellValue(dt.Rows[i],"СуммаНДС");
//				usl._SummaOutNDS = GetCellValue(dt.Rows[i],"СуммаБезНДС");
//				usl._Vsego = GetCellValue(dt.Rows[i],"Всего");
//				usl._Order = GetCellValue(dt.Rows[i],"Порядок");
//				usl._MCoef = GetCellValue(dt.Rows[i],"Коэффициент");

				col.Add(cod);
			}

			props["usls"]=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

		}
		public void ReloadUsls()
		{
			props.Remove("usls");
			props.Remove("@usls");
			LoadUsls();
		}

		public static DataTable GetUslsGroup(string id)
		{
			DataTable dt = new DataTable();
			if( id.Length > 0 )
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( String.Format( @"
DECLARE @КодДокумента int
SET @КодДокумента = {0}

SELECT X.*, Ед.ЕдиницаРус, НДС.СтавкаНдс,
		CASE	WHEN X.GUIDОказаннойУслуги IS NOT NULL AND EXISTS(SELECT 1 FROM НаборыУслуг (nolock) WHERE GuidОказаннойУслугиВходящей = X.GUIDОказаннойУслуги)
				THEN 1 ELSE 0
		END Перевыставлена,
		CASE WHEN КодОказаннойУслуги IS NULL THEN КодРесурса ELSE КодОказаннойУслуги END КодГруппы,
		CONVERT(varchar, @КодДокумента) + '_' + CONVERT(varchar, X.КодРесурса) + '_' + CONVERT(varchar,X.КодСтавкиНДС) + '_' + REPLACE(REPLACE(CONVERT(varchar,ЦенаБезНДС), '.','_'),',','_') УникальныйКлюч
FROM
	(SELECT 1 Вагон, КодРесурса, РесурсРус, РесурсЛат, КодЕдиницыИзмерения, КодСтавкиНДС,
			ЦенаБезНДС, SUM( ROUND( Всего/Количество, 2 ) ) ЦенаНДС, SUM( ROUND( Количество, 3 ) ) Количество,
			SUM( СуммаБезНДС ) СуммаБезНДС, SUM( СуммаНДС ) СуммаНДС, SUM( Всего ) Всего,
			0 Агент1, 0 Агент2, NULL GUIDОказаннойУслуги, NULL КодОказаннойУслуги
	FROM vwОказанныеУслуги Услуги (nolock)
	WHERE КодДокумента = @КодДокумента AND КодУчасткаОтправкиВагона IS NOT NULL
	GROUP BY КодРесурса, РесурсРус, РесурсЛат, КодЕдиницыИзмерения, КодСтавкиНДС, ЦенаБезНДС
	UNION ALL
	SELECT 0 Вагон, КодРесурса, РесурсРус, РесурсЛат, КодЕдиницыИзмерения, КодСтавкиНДС,
			ЦенаБезНДС, ROUND( Всего/Количество, 2 ) ЦенаНДС, ROUND( Количество, 3 ) Количество,
			СуммаБезНДС, СуммаНДС, Всего,
			Агент1, Агент2, GUIDОказаннойУслуги, КодОказаннойУслуги
	FROM vwОказанныеУслуги Услуги (nolock)
	WHERE КодДокумента = @КодДокумента AND КодУчасткаОтправкиВагона IS NULL) X
		LEFT JOIN Справочники.dbo.ЕдиницыИзмерения Ед ON Ед.КодЕдиницыИзмерения = X.КодЕдиницыИзмерения
		LEFT JOIN Справочники.dbo.СтавкиНДС НДС ON НДС.КодСтавкиНДС = X.КодСтавкиНдс
ORDER BY Вагон DESC", id ), dt );

			return dt;
		}


		public static void SetAgent2(string id,bool isAgent2)
		{
			Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar(String.Format("UPDATE vwОказанныеУслуги SET Агент2={0} WHERE КодОказаннойУслуги={1}",isAgent2?1:0,id)) ;
		}


		public static void SetAllAgent2(string docID,bool isAgent2,bool all)
		{
			if(all)
				Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar(String.Format("UPDATE vwОказанныеУслуги SET Агент2={0} WHERE СуммаБезНДС>0 AND Всего>0 AND КодДокумента={1}",isAgent2?1:0,docID)) ;
			else
				Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar(String.Format("UPDATE vwОказанныеУслуги SET Агент2={0} WHERE СуммаБезНДС>0 AND Всего>0 AND КодДокумента={1} AND КодУчасткаОтправкиВагона is NULL",isAgent2?1:0,docID)) ;
		}


		/// <summary>
		/// Проверка на существование наборов услуг, которые выбирали позиции акта
		/// </summary>
		public bool ExistsNaborsOut()
		{
			string sNumber = Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar( @"
SELECT CASE WHEN EXISTS(
	SELECT * FROM vwОказанныеУслуги ОУ (nolock)
		INNER JOIN НаборыУслуг НУ (nolock) ON НУ.GuidОказаннойУслугиВходящей = ОУ.GuidОказаннойУслуги
	WHERE ОУ.КодДокумента = " + _ID + @" )
THEN 1 ELSE 0 END" );
			return sNumber == "1";
		}


		/// <summary>
		/// Проверка на существование наборов услуг, из которых набирались позиции акта
		/// </summary>
		public bool ExistsNaborsIn()
		{
			string sNumber = Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar( @"
SELECT CASE WHEN EXISTS(
	SELECT * FROM vwОказанныеУслуги ОУ (nolock)
		INNER JOIN НаборыУслуг НУ (nolock) ON НУ.GuidОказаннойУслугиИсходящей = ОУ.GuidОказаннойУслуги
	WHERE ОУ.КодДокумента = " + _ID + @" )
THEN 1 ELSE 0 END" );
			return sNumber == "1";
		}


		/// <summary>
		/// Услуги акта набирались из других актов, т.е. исполнитель - агент
		/// </summary>
		public bool ExistsFaktUslsInWithoutNabors()
		{
			string sNumber = Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar( @"
SELECT CASE WHEN EXISTS(
	SELECT * FROM vwОказанныеУслуги (nolock)
	WHERE NOT EXISTS( SELECT * FROM НаборыУслуг (nolock) WHERE GuidОказаннойУслугиИсходящей = GuidОказаннойУслуги )
		AND Агент1 = 1 AND КодДокумента = " + _ID + @" )
THEN 1 ELSE 0 END" );
			return sNumber == "1";
		}


		protected override void RenderCmdTextBeforeInsertUpdate(StringWriter w)
		{
			base.RenderCmdTextBeforeInsertUpdate(w);

			#region Изменение связанных наборов

			w.Write("\nDECLARE @moveID int");

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("usls")?props["usls"]:""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);	 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
				{
					RenderCmdTextSaveNaborDelete(w,"",_pos);
					RenderCmdTextSaveUSLDelete(w,_pos);
				}

			foreach(string _pos in ins)
				RenderCmdTextBeforeInsertUpdateNabors(w,_pos);

			#endregion
		}


		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			//FactUSL
			int order = 0;
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("usls")?props["usls"]:""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);	 //inserted

			if(this.New)
			{
				RenderSaveUslBulkInsert(w,ins);
			}
			else
			{
				foreach(string _pos in ins)
				{
					if(del.Contains(_pos))
					{
						w.Write("\nSET @moveID="+_pos + " --UpdUsl");
						RenderCmdTextSaveNabors(w,_pos);
						//RenderCmdTextSaveUSLUpdate(w,_pos, ref order);
						UpdateUslPosition(_pos,ref order);
					}
					else
					{
						RenderCmdTextSaveUSLInsert(w,_pos, ref order);
						RenderCmdTextSaveNabors(w,_pos);
					}
				}
			}
		}


		private void RenderSaveUslBulkInsert(StringWriter wr, StringCollection col)
		{
			StringWriter w = new StringWriter();

			int order = 0;
			bool fl=false;
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			foreach (string _pos in col)
			{
				V2.Docs.USL.FactUsl usl = new V2.Docs.USL.FactUsl(_pos);
				usl.LongLiver=true;

				if (usl.New)
				{
					if(usl._Resource.Length>0 && usl._Vsego.Length>0)
					{
						fl=true;
						if (order > 0)
						{
							w.Write("\n UNION ALL \n");
						}

						order++;

						w.Write(@"SELECT @id, {0}, {1}, {2},{3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, GetUTCDate()",
							usl._Agent1.Length == 0 ? "0" : usl._Agent1,
							usl._Agent2.Length == 0 ? "0" : usl._Agent2,
							usl._Resource.Length == 0 ? "NULL" : usl._Resource,
							Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( usl._ResourceRus ),
							Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( usl._ResourceLat ),
							usl._Kolichestvo.Length == 0 ? "NULL" : usl._Kolichestvo.Replace(',','.'),
							usl._CostOutNDS.Length == 0 ? "NULL" : usl._CostOutNDS.Replace(',','.'),
							usl._StavkaNDS.Length == 0 ? "NULL" : usl._StavkaNDS.Replace(',','.'),
							usl._SummaNDS.Length == 0 ? "NULL" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.SummaNDS,2), CurrencyScale),
							usl._SummaOutNDS.Length == 0 ? "NULL" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.SummaOutNDS,2), CurrencyScale),
							usl._Vsego.Length == 0 ? "NULL" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.Vsego,2), CurrencyScale),
							usl._Delivery.Length == 0 ? "NULL" : usl._Delivery,
							usl._Unit.Length == 0 ? "NULL" : usl._Unit,
							order,
							usl._MCoef.Length == 0 ? "NULL" : usl._MCoef,
							p._CurrentEmployee
						);
					}
				}
			}
			if (fl)
			{
				wr.Write("\n\nINSERT vwОказанныеУслуги(КодДокумента,Агент1,Агент2,КодРесурса,РесурсРус,РесурсЛат,Количество,ЦенаБезНДС,КодСтавкиНДС,СуммаНДС,СуммаБезНДС,Всего, КодУчасткаОтправкиВагона,КодЕдиницыИзмерения,Порядок,Коэффициент,Изменил,Изменено)\n");
				wr.Write(w.ToString());
				wr.Write("\n");
				RenderCmdTextOnError(wr);
			}
		}

		void RenderCmdTextSaveUSLInsert(StringWriter w, string _usl, ref int order)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwОказанныеУслуги(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveUSLInsertUpdateParameters(w,ref colpos, ref n, _usl,ref order);
			w.Write(")");
			RenderCmdTextOnError(w);
			w.Write("\nSET @moveID=SCOPE_IDENTITY()");

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;
		}


		void RenderCmdTextSaveUSLUpdate(StringWriter w, string _usl, ref int order)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwОказанныеУслуги SET");
			RenderCmdTextSaveUSLInsertUpdateParameters(w,ref colpos, ref n, _usl, ref order);
			w.Write("\nWHERE КодОказаннойУслуги="+_usl);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}


		void RenderCmdTextSaveUSLDelete(StringWriter w, string _usl)
		{
			w.Write("\nDELETE vwОказанныеУслуги WHERE КодОказаннойУслуги="+_usl);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		void RenderCmdTextSaveUSLInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _usl,ref int order)
		{
			order++;
			USL.FactUsl usl = new USL.FactUsl (_usl);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");
			if(usl.IsPropModified("agent1"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Агент1",usl._Agent1);
			if(usl.IsPropModified("agent2"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Агент2",usl._Agent2);
			//if(usl.IsPropModified("mrissale"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДвиженияНаСкладе",usl._MrisSale);
			if(usl.IsPropModified("resource"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",usl._Resource);
			if(usl.IsPropModified("resourcerus"))		RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсРус",usl._ResourceRus,"st");
			if(usl.IsPropModified("resource") || usl.IsPropModified("resourcelat"))
														RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсЛат",usl._ResourceLat,"st");
			if(usl.IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",usl._Kolichestvo);
			if(usl.IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",usl._Unit);
			if(usl.IsPropModified("mcoef"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Коэффициент",usl._MCoef);

			if(usl.IsPropModified("costoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"ЦенаБезНДС",usl._CostOutNDS);
			if(usl.IsPropModified("stavkands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтавкиНДС",usl._StavkaNDS);
			if(usl.IsPropModified("summands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.SummaNDS,2), CurrencyScale));
			if(usl.IsPropModified("summaoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаБезНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.SummaOutNDS,2), CurrencyScale));
			if(usl.IsPropModified("vsego"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Всего", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.Vsego,2), CurrencyScale));
			if(usl.IsPropModified("ship"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодУчасткаОтправкиВагона",usl._Delivery);
			if(!usl._Order.Equals(order.ToString()))	RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",order.ToString());

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}
		string GetValueOrNull(string val,bool retEmpty)
		{
			return val!=null && val.Length>0 ? val : retEmpty ? "" : "NULL";
		}
		string GetValueOrNull(string val)
		{
			return GetValueOrNull(val,false);
		}
		void UpdateUslPosition(string posId,ref int order)
		{
			order++;
			USL.FactUsl usl = new USL.FactUsl (posId);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			SqlConnection conn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
			SqlCommand cmd = new SqlCommand("",conn);

			StringBuilder paramText = new StringBuilder();

			if(usl.IsPropModified("agent1"))
			{
				paramText.AppendFormat("Агент1={0},",usl._Agent1);
			}
			if(usl.IsPropModified("agent2"))
			{
				paramText.AppendFormat("Агент2={0},",usl._Agent2);
			}
			if(usl.IsPropModified("resource"))
			{
				paramText.AppendFormat("КодРесурса={0},",usl._Resource);
			}
			if(usl.IsPropModified("resourcerus"))
			{
				paramText.AppendFormat("РесурсРус={0},", GetSqlLiteral( usl._ResourceRus ) );
			}
			if(usl.IsPropModified("resource") || usl.IsPropModified("resourcelat"))
			{
				paramText.AppendFormat("РесурсЛат={0},", GetSqlLiteral( usl._ResourceLat ) );
			}
			if(usl.IsPropModified("kolichestvo"))
			{
				paramText.AppendFormat("Количество={0},",GetValueOrNull(usl._Kolichestvo.Replace(',','.')));
			}
			if(usl.IsPropModified("unit"))
			{
				paramText.AppendFormat("КодЕдиницыИзмерения={0},",GetValueOrNull(usl._Unit.Length==0 ? "NULL" : usl._Unit));
			}
			if(usl.IsPropModified("mcoef"))
			{
				paramText.AppendFormat("Коэффициент={0},",GetValueOrNull(usl._MCoef.Replace(',','.')));
			}
			if(usl.IsPropModified("costoutnds"))
			{
				paramText.AppendFormat("ЦенаБезНДС={0},",GetValueOrNull(usl._CostOutNDS.Replace(',','.')));
			}
			if(usl.IsPropModified("stavkands"))
			{
				paramText.AppendFormat("КодСтавкиНДС={0},",GetValueOrNull(usl._StavkaNDS));
			}
			if(usl.IsPropModified("summands"))
			{
				paramText.AppendFormat("СуммаНДС={0},",GetValueOrNull(usl._SummaNDS));
			}
			if(usl.IsPropModified("summaoutnds"))
			{
				paramText.AppendFormat("СуммаБезНДС={0},",GetValueOrNull(usl._SummaOutNDS));
			}
			if(usl.IsPropModified("vsego"))
			{
				paramText.AppendFormat("Всего={0},",GetValueOrNull(usl._Vsego));
			}
			if(usl.IsPropModified("ship"))
			{
				paramText.AppendFormat("КодУчасткаОтправкиВагона={0},",GetValueOrNull(usl._Delivery));
			}
			if(!usl._Order.Equals(order.ToString()))
			{
				paramText.AppendFormat("Порядок={0},",order);
			}

			if(paramText.Length>0)
			{
				try
				{
					conn.Open();
					cmd.CommandText = String.Format("UPDATE vwОказанныеУслуги SET {0} Изменено=GetUTCDate(),Изменил='{1}' WHERE КодОказаннойУслуги={2}",
						paramText.ToString(),p._CurrentEmployee,posId);
					cmd.CommandType = CommandType.Text;
					cmd.ExecuteNonQuery();
				}
				catch( Exception ex )
				{
					throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cmd );
				}
				finally
				{
					if(conn.State == ConnectionState.Open)
						conn.Close();
				}
			}
		}


		void RenderCmdTextBeforeInsertUpdateNabors(StringWriter w,string _move)
		{
			USL.FactUsl move=new USL.FactUsl(_move);

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._NaborsOriginal);	//deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._Nabors);			//inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
				{
					w.Write("\nSET @moveID="+_pos + " --DelNaborUsl");
					RenderCmdTextSaveNaborDelete(w,_pos);
				}
		}


		void RenderCmdTextSaveNabors(StringWriter w,string _move)
		{
			USL.FactUsl move=new USL.FactUsl(_move);

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._NaborsOriginal); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._Nabors);	 //inserted

			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSaveNaborUpdate(w,_pos);
				else RenderCmdTextSaveNaborInsert(w,_pos);
		}


		void RenderCmdTextSaveNaborInsert(StringWriter w, string _Nabor)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT НаборыУслуг(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
			w.Write(")");
			RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;
		}


		void RenderCmdTextSaveNaborUpdate(StringWriter w, string _Nabor)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE НаборыУслуг SET");
			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
			w.Write("\nWHERE КодНабораУслуг="+_Nabor);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}


		void RenderCmdTextSaveNaborDelete(StringWriter w, string _Nabor)
		{
			RenderCmdTextSaveNaborDelete(w,_Nabor,"");
		}
		void RenderCmdTextSaveNaborDelete(StringWriter w, string _Nabor, string _moveFactUslId)
		{
			if( _moveFactUslId.Length > 0 )
			{
				USL.FactUsl uslPos = new FactUsl( _moveFactUslId );

				if( uslPos._Guid.Length > 0 )
					w.Write( "\nDELETE НаборыУслуг WHERE GuidОказаннойУслугиИсходящей=" + Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( uslPos._Guid ) );
			}
			else
				w.Write("\nDELETE НаборыУслуг WHERE КодНабораУслуг="+_Nabor);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}


		void RenderCmdTextSaveNaborInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _Nabor)
		{

			USL.NaborUsl Nabor = new USL.NaborUsl (_Nabor);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"GuidОказаннойУслугиИсходящей","@moveID","st");
			if(Nabor.IsPropModified("moveto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"GuidОказаннойУслугиВходящей",Nabor._MoveTo,"st");
			if(Nabor.IsPropModified("kol"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",Nabor._Kolichestvo);
			if(Nabor.IsPropModified("summa"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Сумма",Nabor._Summa);
			if(Nabor.IsPropModified("freekol"))			RenderCmdTextParameter(w,ref colpos,ref n,	"ПроизвольноеКоличество",Nabor._FreeKol);

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}


		public decimal VsegoAll
		{
			get
			{
				decimal all=0;
				USL.FactUsl[] sales = Usls;
				foreach(USL.FactUsl sl in sales) all+=sl._Vsego.Length>0?sl.Vsego:0;
				return all;
			}
		}

		public decimal SummaNDSAll
		{
			get
			{
				decimal all=0;
				USL.FactUsl[] sales = Usls;
				foreach(USL.FactUsl sl in sales)
					if(sl._SummaNDS.Length>0)	//если сумма НДС в sl не указана была ошибка //дрижов
						all+=sl.SummaNDS;
				return all;
			}
		}

		public decimal SummaOutNDSAll
		{
			get
			{
				decimal all=0;
				USL.FactUsl[] sales = Usls;
				foreach(USL.FactUsl sl in sales) all+=sl._SummaOutNDS.Length>0?sl.SummaOutNDS:0;
				return all;
			}
		}

		public int MaxOrder
		{
			get
			{
				int all=0;
				USL.FactUsl[] sales = Usls;
				foreach(USL.FactUsl sl in sales) if (all<sl.Order) all=sl.Order;
				return all;
			}
		}


		public void GetAllSumm(ref decimal summaOutNDSAll,ref decimal summaNDSAll,ref decimal vsegoAll)
		{
			DataTable dt = new DataTable();

			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( String.Format( @"
SELECT SUM(СуммаБезНДС) СуммаБезНДС, SUM(СуммаНДС) СуммаНДС, SUM(Всего) Всего
FROM vwОказанныеУслуги (nolock) WHERE КодДокумента={0}",ID),dt);

			summaOutNDSAll = System.Convert.IsDBNull(dt.Rows[0]["СуммаБезНДС"]) ? 0 : (decimal)dt.Rows[0]["СуммаБезНДС"];
			summaNDSAll = System.Convert.IsDBNull(dt.Rows[0]["СуммаНДС"]) ? 0 : (decimal)dt.Rows[0]["СуммаНДС"];
			vsegoAll = System.Convert.IsDBNull(dt.Rows[0]["Всего"]) ? 0 : (decimal)dt.Rows[0]["Всего"];
		}


		public void USL_ClearAgent1()
		{
			USL.FactUsl us;
			StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
			for(int i=0; i<col.Count;i++)
			{
				us=new USL.FactUsl(col[i]);
				us._Agent1="0";
				us.LongLiver=true;
			}
		}
		public void USL_ClearAgent2()
		{
			USL.FactUsl us;
			StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
			for(int i=0; i<col.Count;i++)
			{
				us=new USL.FactUsl(col[i]);
				us._Agent2="0";
				us.LongLiver=true;
			}
		}
		public void USL_ClearNabors()
		{
			USL.FactUsl us;
			StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
			for(int i=0; i<col.Count;i++)
			{
				us=new V2.Docs.USL.FactUsl(col[i]);
				us._Nabors="";
				us.LongLiver=true;
			}
		}

		//public void Cancel
		public void CancelLastPostions()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._Usls);
			if(col.Count>0)
			{
				int last = col.Count-1;
				string s = col[last];

				if(int.Parse(s)<0)
				{
					col.RemoveAt(last);
				}
			}
			this._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}
		public void RemovePosition(string posId)
		{
			if(posId.Length>0)
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._Usls);
				if(col.Count>0)
				{
					col.Remove(posId);
				}
				this._Usls = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}
		}
		#endregion


		#region SaveCopy

		public void SaveByCopy(V3.Page page, string _parentId)
		{
			string _newId="";

			try
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( SaveCommandText, dt );
				if (dt.Rows.Count!=1)
				{
					page.V3CS_Alert("При копировании документа произошли ошибки!");
					page.V3CS_Close(false);
					return;
				}
				_newId = dt.Rows[0][0].ToString();
			}
			catch( Exception )
			{
				page.V3CS_Alert("При копировании документа произошли ошибки!");
			}

			SqlCommand cmd = new SqlCommand( @"
INSERT vwОказанныеУслуги(КодДокумента, Агент1, Агент2, КодДвиженияНаСкладе, КодРесурса, РесурсРус, РесурсЛат, КодУчасткаОтправкиВагона,
						Количество, КодЕдиницыИзмерения, Коэффициент, ЦенаБезНДС, КодСтавкиНДС, СуммаНДС, СуммаБезНДС, Всего,
						Порядок, Изменил, Изменено)
SELECT @id, Агент1, Агент2, КодДвиженияНаСкладе, КодРесурса, РесурсРус, РесурсЛат, КодУчасткаОтправкиВагона, Количество,
		КодЕдиницыИзмерения, Коэффициент, ЦенаБезНДС, КодСтавкиНДС, ROUND(СуммаНДС,2) СуммаНДС, ROUND(СуммаБезНДС,2) СуммаБезНДС, ROUND(Всего,2) Всего, Порядок, Изменил, Изменено
FROM dbo.vwОказанныеУслуги (nolock)
WHERE (КодДокумента = @parentID)
SELECT @@ROWCOUNT" );
			cmd.Parameters.Add("@id",_newId);
			cmd.Parameters.Add("@parentID",_parentId);

			try
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( cmd, dt );
			}
			catch(Exception ex)
			{
				page.V3CS_Alert("При копировании позиций документа произошли ошибки!");
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cmd );
			}


			page.V3CS_Navigate(Type._Url+"?id="+_newId);
		}


		#endregion

		public override void FillTransaction(V2.Transactions.Transaction tran)
		{
			FillTransaction( tran, false );
		}

		public override void FillTransaction(V2.Transactions.Transaction tran, bool correct)
		{
			if(DataUnavailable) return;

			StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
			if (col.Count==0) return;

			// Удаление существующих транзакций для документа
			if (correct)
				V2.Transactions.Transaction.clearByDocPodtverzhdenie(_ID);

			V2.Docs.USL.FactUsl uslTran=null;
			V2.Docs.AKTS.AktUsl originalAkt = CorrectingDoc;

			V2.Transactions.Transaction trn=new V2.Transactions.Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());
			if (col.Count==1 && !correct) trn=tran;
			for(int i=0;i<col.Count;i++)
			{
				uslTran=new V2.Docs.USL.FactUsl(col[i]);
				if (uslTran.Unavailable) continue;

				if (!uslTran._Agent1.Equals("0"))
					trn._Type=Transactions.TransactionType._Person1Agent;
				else if (uslTran._Resource.Equals(V2.Resources.Resource._AgentPremiya))
					trn._Type=Transactions.TransactionType._AgentPremiya;
				else
					trn._Type=Transactions.TransactionType._Realizatsiya;

				trn._Date=DateProvodkiField==null?_Date:_DateProvodki; //в MOrder нет даты платежа


				trn._Currency = _Currency;
				if (_Dogovor.Length>0&&!Dogovor.Unavailable&&!Dogovor.DataUnavailable)
				{
					if (Dogovor._UE.Equals("1")) trn._Currency = "0";
					if (trn._Currency.Length==0) trn._Currency=Dogovor._Valyuta;
				}

				trn._PersonBefore=_Ispolnitel;
				trn._PersonAfter=_Zakazchik;
				trn._BusinessProjectBefore=trn._PersonBefore.Length>0?trn.PersonBefore._BProject:"";
				trn._BusinessProjectAfter=trn._PersonAfter.Length>0?trn.PersonAfter._BProject:"";

				trn._Description=_Description;

				//документы
				trn._DocDogovor=_Dogovor;
				trn._DocPrilozhenie=_Prilozhenie;

				trn._DocPodtverzhdenie=_ID;

				trn._Resource=uslTran._Resource;
				trn._Quantity=uslTran._Kolichestvo;

				if( originalAkt != null )
				{
					// создание фин. операций по оригинальному акту...
					originalAkt.FillTransaction( tran, true );

					// ... и расчет разницы для создания ФО по данному документу
					decimal originalVsego = 0m;
					// ищем оригинальную позицию (корректируемое движение на складе), которая соответствует текущей
					StringCollection originalColU = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(originalAkt._Usls);
					for (int j = 0; j < originalColU.Count; j++)
					{
						FactUsl originalUsl = new FactUsl(originalColU[j]);
						if( originalUsl._Resource == uslTran._Resource && originalUsl._Unit == uslTran._Unit && originalUsl._StavkaNDS == uslTran._StavkaNDS )
						{
							originalVsego = originalUsl.Vsego;
							break;
						}
					}
					trn._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(uslTran.Vsego - originalVsego, 0);
				}
				else
					trn._Summ = uslTran._Vsego;

				if (!trn._Currency.Equals("0"))
					trn.RecalcSummaRUR();
				else
				{
					trn._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(trn._Summ.Length==0?"0":trn._Summ)
											* Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Kurs.Length==0?"1": _Kurs), 0);

					if (_Dogovor.Length>0&&!Dogovor.Unavailable&&!Dogovor.DataUnavailable)
						if (!Dogovor._Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
						{
							decimal d=V2.Resources.Currency.MoneyConverter(Dogovor._Valyuta,Kesco.Lib.Web.DataObjectModel.Env._RusCurrency,trn._SummRUB,trn.Date, 2);
							if(d==-1) throw new Exception("Невозможно определить рублёвую сумму акта для создания финоперации на дату " + (trn._Date.Length > 0? trn.Date.ToString("dd.MM.yyyy"):"[не указана дата документа]"));
							else trn._SummRUB=Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, 0);
						}
				}
				if (i!=col.Count-1 || correct)
				{
					try
					{
						trn.Save();
					}
					catch( SqlException ex )
					{
						throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, "Ошибка произошла при создании фин. операций по документу: " + this.FullName );
					}

					trn=new V2.Transactions.Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());
					if (i==col.Count-2 && !correct) trn=tran;
				}
			}
		}


		public void FillPositionsByGuid(Guid guid)
		{
			DataTable dt = new DataTable();

			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(string.Format(@"
SELECT v.*,res.РесурсРус,res.РесурсЛат FROM ОтправкаВагоновВыгрузка v (nolock)
	INNER JOIN Справочники.dbo.Ресурсы res on v.КодРесурса = res.КодРесурса
WHERE guid='{0}'",guid.ToString()),dt);

			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				DataRow row = dt.Rows[i];

				USL.FactUsl usl = new FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());

				usl._Delivery = System.Convert.IsDBNull(row["КодОтправкиВагонаУчасток"]) ? "" : row["КодОтправкиВагонаУчасток"].ToString();
				usl._Resource = row["КодРесурса"].ToString();
				usl._ResourceRus = row["РесурсРус"].ToString();
				usl._ResourceLat = row["РесурсЛат"].ToString();
				usl._Kolichestvo = row["Количество"].ToString();
				usl._Unit = row["КодЕдиницыИзмерения"].ToString();
				usl.LongLiver = true;

				col.Add(usl._ID);
			}
			props["usls"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ClearDeliveryTemporary( guid.ToString() );
		}
		public void FillPositionsByOstatki(DataTable ost,DataTable deliveryTemp)
		{
			StringCollection col=new StringCollection();

			foreach(DataRow rowDelivery in deliveryTemp.Rows)
			{
				int deliveryId = (int)rowDelivery["КодОтправкиВагонаУчасток"];

				if(ost != null && ost.Rows.Count>0)
				{
					DataRow []rowsOst = ost.Select(string.Format("КодУчасткаОтправкиВагона={0}",deliveryId));
					if(rowsOst.Length==1)
					{
						DataRow row = rowsOst[0];
						USL.FactUsl usl = new FactUsl(Kesco.Lib.Web.Entities.Entity.GetNewID());

						usl._Delivery = System.Convert.IsDBNull(row["КодУчасткаОтправкиВагона"]) ? "" : row["КодУчасткаОтправкиВагона"].ToString();
						usl._Resource = System.Convert.IsDBNull(row["КодРесурса"]) ? "" : row["КодРесурса"].ToString();
						usl._Kolichestvo = System.Convert.IsDBNull(row["ДоступноеКоличество"]) ? "" : row["ДоступноеКоличество"].ToString();
						usl._SummaNDS = "0";
						usl._SummaOutNDS = "0";
						usl._Vsego = "0";
						usl._CostOutNDS = System.Convert.IsDBNull(row["ЦенаБезНДС"]) ? "" : row["ЦенаБезНДС"].ToString();
						usl._StavkaNDS = System.Convert.IsDBNull(row["КодСтавкиНДС"]) ? "" : row["КодСтавкиНДС"].ToString();
						usl._Unit = System.Convert.IsDBNull(row["КодЕдиницыИзмерения"]) ? "" : row["КодЕдиницыИзмерения"].ToString();
						usl.LongLiver = true;
						usl.Recalc(null,"", "2", "CostOutNDS", "0",2);
						col.Add(usl._ID);
					}
				}
			}
			props["usls"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}
		public DataTable GetNaborsIsp()
		{
			DataTable dt = new DataTable();

			if(!this.New)
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(@"
SELECT
	u.КодОказаннойУслуги
	,CASE WHEN u2.КодОказаннойУслуги IS NOT NULL THEN td.ТипДокумента +' № '+ d.НомерДокумента +' от '+ convert(nvarchar(10),d.ДатаДокумента,104)
		ELSE '#' + cast(u.КодДокумента as nvarchar(10))+' код документа' END [Акт]
	,u2.КодДокумента
	,n.*
	,CASE WHEN isnull(r.Точность,0)=0 THEN 3 ELSE r.Точность END Точность2
FROM vwОказанныеУслуги u (nolock)
	INNER JOIN НаборыУслуг n (nolock) ON n.GuidОказаннойУслугиИсходящей = u.GuidОказаннойУслуги
	LEFT JOIN vwОказанныеУслуги u2 (nolock) ON u2.GuidОказаннойУслуги = n.GuidОказаннойУслугиВходящей
	LEFT JOIN vwДокументы d (nolock) ON d.КодДокумента = u2.КодДокумента
	LEFT JOIN ТипыДокументов td ON td.КодТипаДокумента = d.КодТипаДокумента
	INNER JOIN Справочники..Ресурсы r ON r.КодРесурса = u.КодРесурса
WHERE u.КодДокумента="+this._ID,dt);
			}

			return dt;
		}


		public DataTable GetNaborsZak()
		{
			DataTable dt = new DataTable();

			if(!this.New)
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(@"
SELECT
	u.КодОказаннойУслуги
	,CASE WHEN u2.КодОказаннойУслуги IS NOT NULL THEN td.ТипДокумента +' № '+ d.НомерДокумента +' от '+ convert(nvarchar(10),d.ДатаДокумента,104)
		ELSE '#' + cast(u.КодДокумента as nvarchar(10))+' код документа' END [Акт]
	,u2.КодДокумента
	,n.*
	,CASE WHEN isnull(r.Точность,0)=0 THEN 3 ELSE r.Точность END Точность2
FROM vwОказанныеУслуги u (nolock)
	INNER JOIN НаборыУслуг n ON n.GuidОказаннойУслугиВходящей = u.GuidОказаннойУслуги
	LEFT JOIN vwОказанныеУслуги u2 ON u2.GuidОказаннойУслуги = n.GuidОказаннойУслугиИсходящей
	LEFT JOIN vwДокументы d (nolock) ON d.КодДокумента = u2.КодДокумента
	LEFT JOIN ТипыДокументов td ON td.КодТипаДокумента = d.КодТипаДокумента
	INNER JOIN Справочники..Ресурсы r ON r.КодРесурса = u.КодРесурса
WHERE u.КодДокумента="+this._ID,dt);
			}

			return dt;
		}


		public int GetMaxOrderPosition()
		{
			int res = 0;

			if(!New)
			{
				string s = Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar(String.Format("select max(Порядок) from vwОказанныеУслуги (nolock) where КодДокумента={0}",ID));
				if(s!=null && s.Length>0) res = int.Parse(s);
			}

			return res;
		}


		public static int GetMaxOrderPosition(int idDoc)
		{
			int res = 0;

			string s = Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar(String.Format("select max(Порядок) from vwОказанныеУслуги (nolock) where КодДокумента={0}",idDoc));
			if(s!=null && s.Length>0) res = int.Parse(s);

			return res;
		}


		public bool CheckDelivery( string deliveryID, string currentRowId, string resourceId )
		{
			bool res = false;

			V2.Docs.USL.FactUsl[] fArr = this.Usls;

			for( int i = 0; i <= fArr.Length - 1; i++ )
			{
				V2.Docs.USL.FactUsl f = fArr[i];
				if( f._ID != currentRowId && f._Delivery.Equals( deliveryID ) && resourceId != "" && f._Resource.Equals( resourceId ) )
				{
					res = true;
					break;
				}
			}

			return res;
		}


		#region Методы, связанные с отправками

		/// <summary>
		/// Заполнение свойств документа реализации по переданным через временную таблицу отправкам.
		/// Заполняются ГО, ГП, их реквизиты и отметки, а также узлы отправления/назначения.
		/// </summary>
		/// <param name="guid">GUID, используемый при выгрузке отправок</param>
		public void FillPositionsByGuid( string guid )
		{
			StringDictionary values = new StringDictionary();
			GetGPersonsByGUID( guid, ref values );

			// Собственно обновление полей документа
			foreach( string column in values.Keys )
				if( values[ column ] != null && values[ column ] != "" )
					switch( column )
					{
						case "кодго":
							this._GOPerson = values[ column ];
							break;
						case "узелотправления":
							this._GOPersonWesel = values[ column ];
							break;
						case "отметкиго":
							this._GOPersonNote = values[ column ];
							break;
						case "реквизитыго":
							this._GOPersonData = values[ column ];
							break;
						case "кодгп":
							this._GPPerson = values[ column ];
							break;
						case "узелназначения":
							this._GPPersonWesel = values[ column ];
							break;
						case "отметкигп":
							this._GPPersonNote = values[ column ];
							break;
						case "реквизитыгп":
							this._GPPersonData = values[ column ];
							break;
					}
		}

		/// <summary>
		/// Запрос получения идентификаторов связанных оказанных услуг
		/// </summary>
		private string GetLinkedUslsIdsRequest = @"
IF object_id('tempdb..#УслугиПоУчасткам') IS NOT NULL DROP TABLE #УслугиПоУчасткам

CREATE TABLE #УслугиПоУчасткам (
	КодОказаннойУслуги int,
	НомерДокумента nvarchar(50),
	КодДокумента int
)

-- Добавление услуг, связанных с отправками
INSERT #УслугиПоУчасткам( КодОказаннойУслуги, НомерДокумента )
SELECT
	vwОказанныеУслуги.КодОказаннойУслуги,
	vwОтправкаВагоновУчастки.НомерДокумента
FROM vwОказанныеУслуги
	INNER JOIN vwОтправкаВагоновУчастки ON vwОтправкаВагоновУчастки.КодУчасткаОтправкиВагона = vwОказанныеУслуги.КодУчасткаОтправкиВагона
WHERE vwОказанныеУслуги.КодУчасткаОтправкиВагона IS NOT NULL AND vwОказанныеУслуги.КодДокумента = @docId

UPDATE #УслугиПоУчасткам SET КодДокумента = vwДокументы.КодДокумента
FROM #УслугиПоУчасткам
	INNER JOIN vwДокументы (nolock) ON КодТипаДокумента = 2144 AND vwДокументы.НомерДокумента = #УслугиПоУчасткам.НомерДокумента

-- Убираем неподходящие услуги
DELETE FROM #УслугиПоУчасткам
WHERE ( #УслугиПоУчасткам.КодДокумента IS NOT NULL AND NOT EXISTS (
		SELECT * FROM vwДокументыДанные
		WHERE vwДокументыДанные.КодДокумента = #УслугиПоУчасткам.КодДокумента
			{0} )
	)

-- Услуги, не связанные с отправками
INSERT #УслугиПоУчасткам( КодОказаннойУслуги )
SELECT КодОказаннойУслуги FROM vwОказанныеУслуги
WHERE КодУчасткаОтправкиВагона IS NULL AND КодДокумента = @docId

SELECT DISTINCT КодОказаннойУслуги FROM #УслугиПоУчасткам

IF object_id('tempdb..#УслугиПоУчасткам') IS NOT NULL DROP TABLE #УслугиПоУчасткам";


		/// <summary>
		/// Получение идентификаторов оказанных услуг документа, связанных с участками отправок по переданным ГО/ГП и транспортным узлам,
		/// либо не связанных с участками отправок
		/// </summary>
		/// <param name="goPersonId">Id грузоотправителя</param>
		/// <param name="gpPersonId">Id грузополучателя</param>
		/// <param name="goWesselId">Id станции отправления</param>
		/// <param name="gpWesselId">Id станции назначения</param>
		/// <returns>коллекция Id оказанных услуг</returns>
		public StringCollection GetLinkedUslsIds( string goPersonId, string gpPersonId, string goWesselId, string gpWesselId )
		{
			string sSqlWhere = "";
			if( goPersonId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодЛица3 = @goPerson ";
			if( gpPersonId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодЛица4 = @gpPerson ";
			if( goWesselId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодТУзла1 = @goWessel ";
			if( gpWesselId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодТУзла2 = @gpWessel ";

			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand( String.Format( GetLinkedUslsIdsRequest, sSqlWhere ) );
			cmd.Parameters.Add( "@docId", this._ID );
			cmd.Parameters.Add( "@goPerson", goPersonId );
			cmd.Parameters.Add( "@gpPerson", gpPersonId );
			cmd.Parameters.Add( "@goWessel", goWesselId );
			cmd.Parameters.Add( "@gpWessel", gpWesselId );
			Env.Docs.Find( cmd, dt );

			StringCollection Usls = new StringCollection();
			foreach( DataRow row in dt.Rows )
				Usls.Add( row["кодоказаннойуслуги"].ToString() );

			return Usls;
		}


		/// <summary>
		/// Запрос на проверку соответствия участка отправки ГО/ГП и тр. узлам
		/// </summary>
		private string CheckDeliveryPartByPersonsRequest = @"
IF object_id('tempdb..#Накладные') IS NOT NULL DROP TABLE #Накладные

CREATE TABLE #Накладные ( НомерДокумента nvarchar(50), КодДокумента int )

-- Добавление номеров накладных, связанных с отправками
INSERT #Накладные( НомерДокумента, КодДокумента )
SELECT vwОтправкаВагоновУчастки.НомерДокумента, vwДокументы.КодДокумента
FROM vwОтправкаВагоновУчастки
	INNER JOIN vwДокументы (nolock) ON КодТипаДокумента = 2144 AND vwДокументы.НомерДокумента = vwОтправкаВагоновУчастки.НомерДокумента
WHERE vwОтправкаВагоновУчастки.КодУчасткаОтправкиВагона = @partId

SELECT CASE WHEN EXISTS (
	SELECT * FROM vwДокументыДанные
		INNER JOIN #Накладные ON #Накладные.КодДокумента = vwДокументыДанные.КодДокумента
	WHERE 1=1 {0}
) THEN 1 ELSE 0 END

IF object_id('tempdb..#Накладные') IS NOT NULL DROP TABLE #Накладные";


		/// <summary>
		/// Проверка соответствия участка отправки переданным ГО/ГП и тр. узлам
		/// </summary>
		/// <param name="partId">Id участка отправки</param>
		/// <param name="goPersonId">Id грузоотправителя</param>
		/// <param name="gpPersonId">Id грузополучателя</param>
		/// <param name="goWesselId">Id станции отправления</param>
		/// <param name="gpWesselId">Id станции назначения</param>
		/// <returns>true - правильные лица; false - лица не соответствуют</returns>
		public bool CheckDeliveryPartByPersons( string partId, string goPersonId, string gpPersonId, string goWesselId, string gpWesselId )
		{
			string sSqlWhere = "";
			if( goPersonId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодЛица3 = @goPerson ";
			if( gpPersonId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодЛица4 = @gpPerson ";
			if( goWesselId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодТУзла1 = @goWessel ";
			if( gpWesselId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодТУзла2 = @gpWessel ";

			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand( String.Format( CheckDeliveryPartByPersonsRequest, sSqlWhere ) );
			cmd.Parameters.Add( "@partId", partId );
			cmd.Parameters.Add( "@goPerson", goPersonId );
			cmd.Parameters.Add( "@gpPerson", gpPersonId );
			cmd.Parameters.Add( "@goWessel", goWesselId );
			cmd.Parameters.Add( "@gpWessel", gpWesselId );
			Env.Docs.Find( cmd, dt );

			if( dt.Rows.Count == 1 )
				return dt.Rows[ 0 ][ 0 ].ToString() == "1";
			else
				return false;
		}

		#endregion

		public AktUsl( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._ActUSL;
		}
	}
}

