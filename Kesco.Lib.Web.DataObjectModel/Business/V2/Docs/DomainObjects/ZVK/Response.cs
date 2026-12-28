using System;
using System.Collections.Specialized;
using System.Text;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.ZVK
{
	public class Response:Doc
	{
		public Kesco.Lib.Web.DocTypes.Field   TypeResponseField			{get{return new Kesco.Lib.Web.DocTypes.Field("1086");}}  //Дата проводки
		public string _TypeResponse	{get{return GetPropData(TypeResponseField);}		set{SetProp(TypeResponseField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   DocOsnField	{get{return new Kesco.Lib.Web.DocTypes.Field("1087");}}
		public string _DocOsn
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(DocOsnField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(DocOsnField._ID);
				if(value.Length>0) AddBaseDoc(value,DocOsnField._ID);
			}
		}

		public V2.Docs.Doc	DocOsn	 {get{ return _DocOsn.Length==0?null:new V2.Docs.Doc(_DocOsn);}}

		public Kesco.Lib.Web.DocTypes.Field   OrganizationField			{get{return new Kesco.Lib.Web.DocTypes.Field("1088");}}  //Исполнитель
		public string _Organization	{get{return GetPropData(OrganizationField);}		set{SetProp(OrganizationField,value);}}
		public V2.Person Organization	{get{ return _Organization.Length==0?null:new V2.Person(_Organization);}}


		public Kesco.Lib.Web.DocTypes.Field   OrganizationEmployeeField			{get{return new Kesco.Lib.Web.DocTypes.Field("1092");}}  //Исполнитель
		public string _OrganizationEmployee	{get{return GetPropData(OrganizationEmployeeField);}		set{SetProp(OrganizationEmployeeField,value);}}
		public V2.Person OrganizationEmployee	{get{ return _OrganizationEmployee.Length==0?null:new V2.Person(_OrganizationEmployee);}}


		public Kesco.Lib.Web.DocTypes.Field   OrganizationManagerField			{get{return new Kesco.Lib.Web.DocTypes.Field("1094");}}  //Исполнитель
		public string _OrganizationManager	{get{return GetPropData(OrganizationManagerField);}		set{SetProp(OrganizationManagerField,value);}}
		public Kesco.Lib.Web.Corporate.Employee  OrganizationManager	{get{ return _OrganizationManager.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_OrganizationManager);}}


		public Kesco.Lib.Web.DocTypes.Field   KontragentField			{get{return new Kesco.Lib.Web.DocTypes.Field("1089");}}  //Исполнитель
		public string _Kontragent{get{return GetPropData(KontragentField);}		set{SetProp(KontragentField,value);}}
		public V2.Person Kontragent	{get{ return _Kontragent.Length==0?null:new V2.Person(_Kontragent);}}


		public Kesco.Lib.Web.DocTypes.Field   KontragentEmployeeField			{get{return new Kesco.Lib.Web.DocTypes.Field("1093");}}  //Исполнитель
		public string _KontragentEmployee	{get{return GetPropData(KontragentEmployeeField);}		set{SetProp(KontragentEmployeeField,value);}}
		public V2.Person KontragentEmployee	{get{ return _KontragentEmployee.Length==0?null:new V2.Person(_KontragentEmployee);}}


		public Kesco.Lib.Web.DocTypes.Field   DogovorField			{get{return new Kesco.Lib.Web.DocTypes.Field("1090");}}  // Договор с трубой
		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(DogovorField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(DogovorField._ID);
				if(value.Length>0) AddBaseDoc(value,DogovorField._ID);
			}
		}

		public V2.Docs.Dogovora.Dogovor	Dogovor	 {get{ return _Dogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Dogovor);}}


		public Kesco.Lib.Web.DocTypes.Field   PrilozhenieField		{get{return new Kesco.Lib.Web.DocTypes.Field("1091");}}  // Приложение
		public string _Prilozhenie
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(PrilozhenieField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(PrilozhenieField._ID);
				if(value.Length>0) AddBaseDoc(value,PrilozhenieField._ID);
			}
		}

		public V2.Docs.Dogovora.Prilozhenie	Prilozhenie	 {get{ return _Prilozhenie.Length==0?null:new V2.Docs.Dogovora.Prilozhenie(_Prilozhenie);}}


		public Kesco.Lib.Web.DocTypes.Field   ResourceField			{get{return new Kesco.Lib.Web.DocTypes.Field("1107");}}  //
		public string _Resource	{get{return GetPropData(ResourceField);}		set{SetProp(ResourceField,value);}}
		public V2.Resources.Resource  Resource	{get{ return _Resource.Length==0?null:new V2.Resources.Resource(_Resource);}}


		public Kesco.Lib.Web.DocTypes.Field   EdIzmField			{get{return new Kesco.Lib.Web.DocTypes.Field("1108");}}  //
		public string _EdIzm	{get{return GetPropData(EdIzmField);}		set{SetProp(EdIzmField,value);}}
		public V2.Resources.Unit EdIzm	{get{ return _EdIzm.Length==0?null:new V2.Resources.Unit(_EdIzm);}}


		public Kesco.Lib.Web.DocTypes.Field   KolichestvoField			{get{return new Kesco.Lib.Web.DocTypes.Field("1109");}}  //
		public string _Kolichestvo	{get{return GetPropData(KolichestvoField);}		set{SetProp(KolichestvoField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   CostField			{get{return new Kesco.Lib.Web.DocTypes.Field("1110");}}  //
		public string _Cost	{get{return GetPropData(CostField);}		set{SetProp(CostField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   CurrencyField			{get{return new Kesco.Lib.Web.DocTypes.Field("1113");}}  //Валюта
		public string _Currency	{get{return GetPropData(CurrencyField);}		set{SetProp(CurrencyField,value);}}
		public override Resources.Currency Currency {get{return _Currency.Length==0?null:new Resources.Currency(_Currency);}}


		public Kesco.Lib.Web.DocTypes.Field   StavkaNdsField			{get{return new Kesco.Lib.Web.DocTypes.Field("1111");}}  //
		public string _StavkaNds	{get{return GetPropData(StavkaNdsField);}		set{SetProp(StavkaNdsField,value);}}
		public V2.StavkaNds  StavkaNds	{get{ return _StavkaNds.Length==0?null:new V2.StavkaNds(_StavkaNds);}}


		public Kesco.Lib.Web.DocTypes.Field   WithNdsField			{get{return new Kesco.Lib.Web.DocTypes.Field("1112");}}  //
		public string _WithNds	{get{return GetPropData(WithNdsField);}		set{SetProp(WithNdsField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   HTMLTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("1095");}}  //текст
		public new string _HTMLText {get{return GetPropData(HTMLTextField);}		set{SetProp(HTMLTextField,value);}}


		public Response(string id):base(id)
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._Response;
		}


		#region TextHTML
		public string GetText_Response(string _vid)
		{
			string ret="не реализовано";
			switch(_vid)
			{
				case "1": ret= GetPredoplataText(); break;
				case "2": ret= GetResponseText(); break;

			}
			return ret;
		}


		void Logotip_TD(StringBuilder sb)
		{
			sb.Append("<td style='WIDTH:30%'>");
			if (_Kontragent.Length>0)
				sb.Append("<img src='logotip.ashx?personid="+_Kontragent+"'>");
			sb.Append("</td>");
		}
		void Adresat_TD(StringBuilder sb)
		{
			sb.Append("<td style='WIDTH:40%' valign='top'>");
				sb.Append("<table cellpadding='0' cellspacing='0'>");
					sb.Append("<tr>");
						sb.Append("<td style='FONT-FAMILY:Verdana;FONT-SIZE:10pt;FONT-WEIGHT: bold;'>");
							if (_Kontragent.Length>0&&!Kontragent.Unavailable)
							{
								V2.Person.Card crd=Kontragent.GetCard(_Date.Length==0?DateTime.Today:Date);
								if(crd!=null) sb.Append(crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
							}
						sb.Append("</td>");
					sb.Append("</tr>");
					sb.Append("<tr>");
						sb.Append("<td style='FONT-FAMILY:Verdana;FONT-SIZE:11pt;FONT-WEIGHT: bold;'>");
							if (_KontragentEmployee.Length>0&&!KontragentEmployee.Unavailable
								&&_Kontragent.Length>0&&_Date.Length>0)
								sb.Append(KontragentEmployee.PersonNP_GetPostDatelPadeg(_Kontragent,_Date));
						sb.Append("</td>");
					sb.Append("</tr>");
					sb.Append("<tr>");
						sb.Append("<td style='FONT-FAMILY:Verdana;FONT-SIZE:11pt;FONT-WEIGHT: bold;'>");
							if (_KontragentEmployee.Length>0&&!KontragentEmployee.Unavailable)
								sb.Append(KontragentEmployee.PersonNP_GetFIODadelPareg(_Date.Length==0?DateTime.Today:Date));
						sb.Append("</td>");
					sb.Append("</tr>");
				sb.Append("</table>");
			sb.Append("</td>");
		}


		void BarCode(StringBuilder sb)
		{
			sb.Append("<tr>");
				sb.Append("<td align='right'>");
					sb.Append("<img border=0 src='barcode.ashx?id="+_ID+"'>");
					sb.Append("<span style='WIDTH:25px'>&nbsp;</span>");
				sb.Append("</td>");
			sb.Append("</tr>");
		}

		string GetPredoplataText()
		{
			StringBuilder sb=new StringBuilder();
			string _sep="<tr><td>&nbsp;</td></tr>";

			sb.Append("<table cellpadding='0' cellspacing='0' style= 'BORDER: white 1px solid; FONT-SIZE: 10pt; WIDTH: 19cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px' >");
				Logotip(sb);
					sb.Append(_sep);
				Header(sb);
				SubHeader(sb);
					sb.Append(_sep);
					sb.Append(_sep);
				Adresat(sb);
					sb.Append(_sep);
					sb.Append(_sep);
				PredoplataBody(sb);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
				RspSign(sb);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
				RspManager(sb);
				sb.Append(_sep);
				BarCode(sb);
			sb.Append("</table>");
			return sb.ToString();
		}

		void Logotip(StringBuilder sb)
		{
			sb.Append("<tr>");
				Logotip_TD(sb);
			sb.Append("</tr>");
		}

		void Header(StringBuilder sb)
		{
			sb.Append("<tr>");
				sb.Append("<td>");
					sb.Append("<i>Исх. "+(_Number.Length>0?"№ " +_Number:"")  + " от " +  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date).ToString("dd.MM.yyyy г.")+"</i>");
				sb.Append("</td>");
			sb.Append("</tr>");
		}

		void SubHeader(StringBuilder sb)
		{
			sb.Append("<tr>");
				sb.Append("<td>");
					sb.Append("<table cellPaddinig=0 cellSpacing=0 border=0 style='WIDTH:100%'>");
						sb.Append("<tr>");
							sb.Append("<td style='WIDTH:60%' valign='top' align='left'>&nbsp;</td>");
								Adresat_TD(sb);
						sb.Append("</tr>");
					sb.Append("</table>");
				sb.Append("</td>");
			sb.Append("</tr>");
		}

		void Adresat(StringBuilder sb)
		{
			sb.Append("<tr>");
				sb.Append("<td>");
				if (_KontragentEmployee.Length>0&&!KontragentEmployee.Unavailable
					&&_Kontragent.Length>0&&_Date.Length>0)
				{
					sb.Append("<p style='TEXT-INDENT: 25px'>");
					sb.Append("<b>");
					V2.Person.CardN crd=(V2.Person.CardN)KontragentEmployee.GetCard(Date);
					string _io="";
					if (crd!=null)
					{
						if (crd._Sex.Equals("М")) sb.Append("Уважаемый ");
						else sb.Append("Уважаемая ");
						if (crd._Name2Rus.Length>0) _io=crd._Name2Rus + " ";
						if (crd._Name3Rus.Length>0) _io+=crd._Name3Rus + " ";
					}
					else
					{
						sb.Append("Уважаемый(ая) ");
						_io=KontragentEmployee._Name + " ";
					}
					_io=_io.Trim();
					sb.Append(_io + ",");
					sb.Append("</b>");
					sb.Append("</p>");
				}

				sb.Append("</td>");
			sb.Append("</tr>");
		}


		void PredoplataBody(StringBuilder sb)
		{
			sb.Append("<tr>");
				sb.Append("<td>");
					sb.Append("<p style='TEXT-INDENT: 25px'>");
						// Документ типа "Сделка" не должен отображаться на ПФ
						if( ( _Prilozhenie.Length > 0 && !Prilozhenie.Unavailable ) || ( _Dogovor.Length > 0 && !Dogovor.Unavailable && Dogovor._Type != Kesco.Lib.Web.DocTypes.DocType._DogovorDeal ) )
							sb.Append("В соотвествии с ");

						if (_Prilozhenie.Length>0&&!Prilozhenie.Unavailable)
						{
							sb.Append("Приложением " + (Prilozhenie._Number.Length>0?"№ " + Prilozhenie._Number:"") +
								(Prilozhenie._Date.Length>0?" от " +  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date).ToString("dd.MM.yyyy г."):""));
						}
						if( _Dogovor.Length > 0 && !Dogovor.Unavailable && Dogovor._Type != Kesco.Lib.Web.DocTypes.DocType._DogovorDeal )
						{
							string d=Dogovor.FullName;
							if (_Prilozhenie.Length>0&&!Prilozhenie.Unavailable)
								d=d.ToLower().Replace("договор","к договору");
							else
								d=d.ToLower().Replace("договор","Договором");

							sb.Append(" " + d + " ");
						}

						sb.Append("сообщаем, что ");
						if (_Organization.Length>0&&!Organization.Unavailable)
						{
							V2.Person.Card crd=Organization.GetCard(_Date.Length==0?DateTime.Today:Date);
							if(crd!=null) sb.Append(crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
							else sb.Append(Organization._Name);
						}
						sb.Append(" снимает с себя обязательства по поставке ");
						if (_Resource.Length>0&&!Resource.Unavailable)
							sb.Append(Resource._Name);

						sb.Append(" в количестве ");
						if (_Kolichestvo.Length>0)
						{
							sb.Append( Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Kolichestvo).ToString("N3"));
							sb.Append(" (");
							sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetNumberInWords( Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo),2));
							sb.Append(") ");
						}
						if (_EdIzm.Length>0&&!EdIzm.Unavailable)
							sb.Append(EdIzm._Name);

						sb.Append(" по цене ");
							if (_Currency.Length>0&&!Currency.Unavailable&&_Cost.Length>0)
							{

								sb.Append( Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Cost).ToString("N"+Currency.UnitScale) + " " + Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText( Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Cost),_Currency));
								sb.Append(" (");
								sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetNumberInWords( Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Cost),_Currency,0));
								sb.Append(") ");
							}
							if (_StavkaNds.Length>0&&!StavkaNds.Unavailable)
							{
								if (_WithNds.Equals("1")) sb.Append("c учетом ");
								else sb.Append("без учета ");
								sb.Append("НДС - " + StavkaNds.ValueInPercent + "%");
							}
						sb.Append(", в связи с несвоевременной оплатой.");
					sb.Append("</p>");
				sb.Append("</td>");
			sb.Append("</tr>");

		}
		void RspSign(StringBuilder sb)
		{
			string _space="<span style='WIDTH:100px'>&nbsp;</span>";
			string _post="";
			string _iof="";
			if (_OrganizationEmployee.Length>0&&!OrganizationEmployee.Unavailable
				&&_Organization.Length>0&&!Organization.Unavailable)
			{
				_post =OrganizationEmployee.PersonNP_GetPostImenPadeg(_Organization,_Date);
				V2.Person.CardN crd=(V2.Person.CardN)OrganizationEmployee.GetCard(_Date.Length>0?DateTime.Today:Date);
				if (crd!=null)_iof=crd._IofRus;
			}

			sb.Append("<tr>");
				sb.Append("<td style='FONT-WEIGHT: bold; FONT-SIZE: 11pt'>");
						sb.Append(_space);
						sb.Append(_post);
						sb.Append(_space);
						sb.Append(_space);
						sb.Append(_iof);
				sb.Append("</td>");
			sb.Append("</tr>");
		}

		void RspManager(StringBuilder sb)
		{
			if (_OrganizationManager.Length==0||OrganizationManager.Unavailable) return;
			sb.Append("<tr>");
				sb.Append("<td><i>");
					sb.Append("Менеджер:<br>");
					sb.Append(OrganizationManager.UserName(IsRusLocal) + "<br>");
					if (OrganizationManager._EMail.Length>0) sb.Append("e-mail: " + OrganizationManager._EMail);
				sb.Append("</i></td>");
			sb.Append("</tr>");
		}


		string GetResponseText()
		{
			StringBuilder sb=new StringBuilder();
			string _sep="<tr><td>&nbsp;</td></tr>";

			sb.Append("<table cellpadding='0' cellspacing='0' style= 'BORDER: white 1px solid; FONT-SIZE: 10pt; WIDTH: 19cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px' >");

				Logotip(sb);
					sb.Append(_sep);
				Header(sb);
				SubHeader(sb);
					sb.Append(_sep);
					sb.Append(_sep);
				Adresat(sb);
					sb.Append(_sep);
					sb.Append(_sep);
				ZVKBuyBody(sb);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
				RspSign(sb);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
					sb.Append(_sep);
				RspManager(sb);
				sb.Append(_sep);
				BarCode(sb);
			sb.Append("</table>");

			return sb.ToString();

		}

		void ZVKBuyBody(StringBuilder sb)
		{
			string _zvkUnavailable="заявка не может быть принята.";
			sb.Append("<tr>");
				sb.Append("<td>");
					sb.Append("<p style='TEXT-INDENT: 25px'>");
						sb.Append("Ваша ");
						if (_DocOsn.Length>0)
						{
							V2.Docs.ZVK.ZVKBuy zvk=new ZVKBuy(_DocOsn);
							if (!zvk.Unavailable)
							{
								sb.Append(zvk.FullName.ToLower());
								sb.Append(" не может быть принята по причине отсутствия в ней следующих данных:<br>");
								ZVKBuyBodyData(sb,zvk);
							}
							else
								sb.Append(_zvkUnavailable);

						}
						else
							sb.Append(_zvkUnavailable);



					sb.Append("</p>");
				sb.Append("</td>");
			sb.Append("</tr>");
		}

		void ZVKBuyBodyData(StringBuilder sb, V2.Docs.ZVK.ZVKBuy zvk)
		{

			if (zvk.DataUnavailable)
			{
				sb.Append("- нет электронной формы документа с кодом #"+zvk._ID+".");
				return;
			}

			StringCollection col=new StringCollection();

			if (zvk._Dogovor.Length==0) col.Add("1");
			if (zvk._BazisPostavki.Length==0) col.Add("2");

			if (zvk._Positions.Length>0)
			{
				StringCollection ps= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(zvk._Positions);
				V2.Docs.ZVK.ZVKBuy.Position pos=null;
				for(int i=0;i<ps.Count;i++)
				{
					pos=new V2.Docs.ZVK.ZVKBuy.Position(ps[i]);

					if (pos._SrokIspolneniya.Length==0&&!col.Contains("3")) col.Add("3");
					if (pos._GPPerson.Length==0&&!col.Contains("4")) col.Add("4");
					if (pos._GPAddress.Length==0&&!col.Contains("5")) col.Add("5");
					if (pos._GPSklad.Length==0&&!col.Contains("6")) col.Add("6");
					if (pos._Resource.Length==0&&!col.Contains("7")) col.Add("7");
					if (pos._Kolichestvo.Length==0&&!col.Contains("8")) col.Add("8");
					if (pos._Cost.Length==0&&!col.Contains("9")) col.Add("9");
					if (pos._Currency.Length==0&&!col.Contains("10")) col.Add("10");
				}
			}


			if (col.Contains("1")) sb.Append("- договора;<br>");
			if (col.Contains("2")) sb.Append("- базиса поставки;<br>");
			if (col.Contains("3")) sb.Append("- срока поставки;<br>");
			if (col.Contains("4")) sb.Append("- названия грузополучателя;<br>");
			if (col.Contains("5")) sb.Append("- адреса грузополучателя;<br>");
			if (col.Contains("6")) sb.Append("- банковского счета грузополучателя;<br>");
			if (col.Contains("7")) sb.Append("- продукта(ресурса);<br>");
			if (col.Contains("8")) sb.Append("- количества продукта(ресурса);<br>");
			if (col.Contains("9")) sb.Append("- цены продукта(ресурса);<br>");
			if (col.Contains("10")) sb.Append("- валюты оплаты;<br>");
		}

		#endregion
	}

}
