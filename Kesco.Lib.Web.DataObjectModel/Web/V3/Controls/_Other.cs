using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.IO;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class SelectSimple : Select
	{
		public new Simple DataSource
		{
			get{ return (Simple)dataSource; }
		}
		public SelectSimple()
		{
			dataSource = new Simple();
		}
	}


	public class NalogType:Select
	{
		public new Dso4Select.NalogType DataSource{get{return (Dso4Select.NalogType)dataSource;}}
		protected override void RenderCreateEntityButton(TextWriter w, ref int h)
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			if(!p.CheckRole(Business.V2.Corporate.Role._Аудитор,"") && !p.CheckRole(Business.V2.Corporate.Role._Бухгалтер,"") &&
				!p.CheckRole(Business.V2.Corporate.Role._ГлавБух1С,"") || !p.CheckRole(Business.V2.Corporate.Role._Администратор1С,""))
				return;

			h+=40;

			string txt = Regex.Replace(searchText,"[^ A-ZА-Я0-9]","",RegexOptions.IgnoreCase);


			w.Write("<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}/Form.aspx?text={2}');\">",ID,Env.PersonsParameters["NalogType"],txt);
			w.Write("<td><img src=\"/styles/new.gif\" title=\"создать вид налога\"></td>");
			w.Write("<td width=\"100%\" nowrap> создать вид налога</td>");
			w.Write("</tr>");
		}

		public NalogType(){dataSource=new Dso4Select.NalogType();}
	}


    public class ContractSim : Select
    {
        public new Dso4Select.ContractSim DataSource
        {
            get { return (Dso4Select.ContractSim)dataSource; }
        }
        protected override void RenderShowDetailsScript(TextWriter w)
        {
            w.Write("docView_show({0});", value);
        }
        public ContractSim()
        {
            dataSource = new Dso4Select.ContractSim();
        }
    }

    public class StavkaNDS:Select
	{
		public new Dso4Select.StavkaNDS DataSource
		{
			get{ return (Dso4Select.StavkaNDS)dataSource; }
		}
		public StavkaNDS()
		{
			dataSource = new Dso4Select.StavkaNDS();
		}
	}


	public class DocWithEmptySF:Doc
	{
		public new Dso4Select.DocWithEmptySF DataSource
		{
			get
			{
				return (Dso4Select.DocWithEmptySF)dataSource;
			}
		}
		public DocWithEmptySF()
		{
			dataSource = new Dso4Select.DocWithEmptySF();
		}
	}


	public class BizProject : Select
	{
		public new Dso4Select.BizProject DataSource
		{
			get{ return (Dso4Select.BizProject)dataSource; }
		}
		public BizProject()
		{
			dataSource = new Dso4Select.BizProject();
		}
	}

    public class Errors : Select
    {
        public new Dso4Select.Errors DataSource
        {
            get { return (Dso4Select.Errors)dataSource; }
        }
        public Errors()
        {
            dataSource = new Dso4Select.Errors();
        }

        protected override void RenderAdvSearchButton(TextWriter w)
        {
            Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
            w.Write("<tr meta=\"adv\" popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}&return=1&_KODOTVETSTVENNOGOSOTRUDNIKA={2}');\">", ID, Settings.error_search, p._CurrentEmployee);
            w.Write("<td><img src=\"/styles/search.gif\" title=\"расширенный поиск\"></td>");
            w.Write("<td width=\"100%\" nowrap> расширенный поиск</td>");

            w.Write("</tr>");
        }
    }

    public class CashFlowItem : Select
	{
		public new Dso4Select.CashFlowItem DataSource
		{
			get{ return (Dso4Select.CashFlowItem)dataSource; }
		}
		int _Root = 0;
		public CashFlowItem()
		{
			dataSource = new Dso4Select.CashFlowItem( _Root );
		}
		public CashFlowItem( int root )
		{
			_Root = root;
            DetailsWidth = 451;
            DetailsHeight = 255;
            dataSource = new Dso4Select.CashFlowItem(_Root);
		}
	}


	public class ExpenseItem : Select
	{
		public new Dso4Select.ExpenseItem DataSource
		{
			get{ return (Dso4Select.ExpenseItem)dataSource; }
		}
		public ExpenseItem()
		{
			dataSource = new Dso4Select.ExpenseItem();
		}
	}


	public class BudgetLine : Select
	{
		public new Dso4Select.BudgetLine DataSource
		{
			get{ return (Dso4Select.BudgetLine)dataSource; }
		}
		protected override string CreateAdvSearchUrl()
		{
			return string.Format( "{0}?return=1", advSearchUrl );
		}

		protected override string CreateSearchUrl( string url )
		{
			if( url.Length == 0 )
			{
				url = CreateAdvSearchUrl();
				OnBeforeSearch();
				dataSource.SaveToUrl( ref url );
			}

			return url;
		}

		public BudgetLine()
		{
			dataSource = new Dso4Select.BudgetLine();
		}
	}


	public class Socket : Select
	{
		public new Dso4Select.Socket DataSource
		{
			get{ return (Dso4Select.Socket)dataSource; }
		}
		public Socket()
		{
			dataSource = new Dso4Select.Socket();
		}
	}

	

	public class TelNumber : Select
	{
		public new Dso4Select.TelNumber DataSource
		{
			get{ return (Dso4Select.TelNumber)dataSource; }
		}
		public TelNumber()
		{
			dataSource = new Dso4Select.TelNumber();
		}
	}


	public class TelNumberApparat:Select
	{
		public new Dso4Select.TelNumberApparat DataSource
		{
			get{ return (Dso4Select.TelNumberApparat)dataSource; }
		}

		public TelNumberApparat()
		{
			dataSource = new Dso4Select.TelNumberApparat();
		}

		
	}

    public class VoipPool : Select
    {
        public new Dso4Select.VoipPool DataSource
        {
            get { return (Dso4Select.VoipPool)dataSource; }
        }

        public VoipPool()
        {
            dataSource = new Dso4Select.VoipPool();
            DetailsIdParamName = "_code";
        }
    }

	public class Model : Select
	{
		public new Dso4Select.Model DataSource
		{
			get{ return (Dso4Select.Model)dataSource; }
		}
		public Model()
		{
			dataSource = new Dso4Select.Model();
		}
	}


    public class SIMPost : Select
    {
        public new Dso4Select.SIMPost DataSource
        {
            get { return (Dso4Select.SIMPost)dataSource; }
        }
        public SIMPost()
        {
            dataSource = new Dso4Select.SIMPost();
        }
    }


    public class Equipment : Select
	{
		public new Dso4Select.Equipment DataSource
		{
			get{ return (Dso4Select.Equipment)dataSource; }
		}
		public Equipment()
		{
			dataSource = new Dso4Select.Equipment();
		}
	}


	public class EquipmentInv : Select
	{
		public new Dso4Select.EquipmentInv DataSource
		{
			get{ return (Dso4Select.EquipmentInv)dataSource; }
		}
		public EquipmentInv()
		{
			dataSource = new Dso4Select.EquipmentInv();
		}
	}


    public class EquipmentSimple : Select
    {
        public new Dso4Select.EquipmentSimple DataSource
        {
            get { return (Dso4Select.EquipmentSimple)dataSource; }
        }
        public EquipmentSimple()
        {
            dataSource = new Dso4Select.EquipmentSimple();
        }

        protected override string CreateAdvSearchUrl()
        {
            return advSearchUrl + (advSearchUrl.IndexOf("?") > 0 ? "&" : "?") + "return=1&clid=" + clid;
        }
    }

    public class EquipmentTel : Select
	{
		
		public new Dso4Select.EquipmentTel DataSource
		{
			get{ return (Dso4Select.EquipmentTel)dataSource; }
		}
		public EquipmentTel()
		{
			dataSource = new Dso4Select.EquipmentTel();
		}
	}


	public class Role : Select
	{
		public new Dso4Select.Role DataSource
		{
			get{ return (Dso4Select.Role)dataSource; }
		}
		public Role()
		{
			dataSource = new Dso4Select.Role();
		}
	}

    public class ErrorsPlan : Select
    {
        public new Dso4Select.ErrorsPlan DataSource
        {
            get { return (Dso4Select.ErrorsPlan)dataSource; }
        }
        protected override bool SetSingleMatch()
        {
            return false;
        }
        public ErrorsPlan()
        {
            dataSource = new Dso4Select.ErrorsPlan();
        }
    }

	public class SharedFolder : Select
	{
		public new Dso4Select.SharedFolder DataSource
		{
			get{ return (Dso4Select.SharedFolder)dataSource; }
		}
		public SharedFolder()
		{
			dataSource = new Dso4Select.SharedFolder();
		}
	}


	public class Theme : Select
	{
		public new Dso4Select.Theme DataSource
		{
			get{ return (Dso4Select.Theme)dataSource; }
		}
		public Theme()
		{
			dataSource = new Dso4Select.Theme();
		}
	}


	public class Catalog : Select
	{
		public new Dso4Select.Catalog DataSource
		{
			get{ return (Dso4Select.Catalog)dataSource; }
		}
		public Catalog()
		{
			dataSource = new Dso4Select.Catalog();
            PopupMaxRecords = 100;
		}
	}


	public class PersonTypes : Select
	{
		public new Dso4Select.Types DataSource
		{
			get{ return (Dso4Select.Types)dataSource; }
		}
		public PersonTypes()
		{
			dataSource = new Dso4Select.Types();
		}
	}


	public class Unit : Select
	{
		public new Dso4Select.Unit DataSource
		{
			get{ return (Dso4Select.Unit)dataSource; }
		}
		protected override bool SetSingleMatch()
		{
			return false;
		}

		public Unit()
		{
			dataSource = new Dso4Select.Unit();
		}
	}

	public class LicenseType : Select
	{
		public new Dso4Select.LicenseType DataSource
		{
			get{ return (Dso4Select.LicenseType)dataSource; }
		}
		protected override bool SetSingleMatch()
		{
			return false;
		}

		public LicenseType()
		{
			dataSource = new Dso4Select.LicenseType();
		}
	}

	public class UnitAdv : Select
	{
		public new Dso4Select.UnitAdv DataSource
		{
			get{ return (Dso4Select.UnitAdv)dataSource; }
		}


		public UnitAdv()
		{
			dataSource = new Dso4Select.UnitAdv();
		}


		public UnitAdv( string _resource )
		{
			dataSource = new Dso4Select.UnitAdv();
			if( _resource.Length > 0 )
			{
				DataSource.Resource.Add( _resource );
				DataSource.Resource.Enabled = DataSource.Resource.Fixed = true;
			}
		}
	}


	public class Resource : Select
	{
		bool isCreateOptionAvaible;

		public bool IsCreateOptionAvaible
		{
			get{ return isCreateOptionAvaible; }
			set{ isCreateOptionAvaible = value; }
		}


		public new Dso4Select.Resource DataSource
		{
			get { return (Dso4Select.Resource)dataSource; }
		}


		private string GetRootList()
		{
			string rootList = string.Empty;
			for( int i = 0; i < ((Dso4Select.Resource)dataSource).Root.Count; i++ )
			{
				if( i > 0 )
					rootList = rootList + ",";
				rootList = ((Dso4Select.Resource)dataSource).Root.GetItemValue( i );
			}

			return rootList;
		}


		protected override string CreateAdvSearchUrl()
		{
			string rootList = GetRootList();

			string sUrl = advSearchUrl + ( advSearchUrl.IndexOf("?") > 0 ? "&" : "?" ) + "return=1" +
				( (rootList.Length == 0) ? string.Empty : string.Format( "&ResourceRoot={0}", rootList ) ) +
				"&clid=" + clid;

			if( PersonList != string.Empty )
				sUrl += "&orglist=" + PersonList;

			return sUrl;
		}


		protected override void AdvSearch( string url )
		{
			if(string.IsNullOrEmpty(AdvSearchUrl) && string.IsNullOrEmpty(url))
				throw new Exception( "Расширенный поиск не поддерживается" );

			url = CreateSearchUrl( url );

			//ширину и высоту модального окна получаем по CLID и устанавливаем сразу
			string par = "center:yes;status:no;help:no;resizable:yes;";
			int width = dialogWidth;
			int height = dialogHeight;

			if( clid > 0 )
			{
				try
				{
					NameValueCollection parameters = new NameValueCollection();
					parameters.Add( "Width", "0" );
					parameters.Add( "Height", "0" );
					Kesco.Lib.Web.Config.Env.DBM_Config.LoadParameters( clid, parameters );
					if( parameters[ "Width" ] != null && Regex.IsMatch( parameters[ "Width" ], "^\\d+$" ) )
						width = int.Parse( parameters[ "Width" ] );
					if( parameters[ "Height" ] != null && Regex.IsMatch( parameters[ "Height" ], "^\\d+$" ) )
						height = int.Parse( parameters[ "Height" ] );
				}
				catch{}
			}

			if( width > 0 ) par += "dialogWidth:" + width + "px;";
			if( height > 0 ) par += "dialogHeight:" + height + "px;";

			Page.JS.Write(@"var r=Kesco.windowShowModalDialog({0}+'&search={3}',null,{1});
			doSrvCmd('V3EV_Control','{2}','AdvSearchComplete',r);", Page.AddJSArg(url), Page.AddJSArg(par), ID, HttpUtility.UrlEncode(searchText).Replace("'", "\\'"));
		}


		protected override void RenderValueText( TextWriter w )
		{
			Business.V2.Resources.Resource res = null;
			Business.V2.Resources.ResourceSlanci resSlanci = null;

			// Строковая переменная для того, чтобы дважды не лезть в свойство и не выполнять запрос
			string strValue = ValueText;
			if( strValue != string.Empty )
			{
				// Получение имени для отображения в контроле в зависимости от "Сланцы/не Сланцы"
				if( DataSource.IsSlanciResource && Math.Abs(this.ValueInt) > V2.Resources.ResourceSlanci.ID_SHIFT )
				{
					resSlanci = new Business.V2.Resources.ResourceSlanci( Value );
					strValue = (resSlanci != null) ? resSlanci._Name : strValue;
				}
				else
				{
					res = new Business.V2.Resources.Resource( Value );
					strValue = (res != null) ? res._Name : strValue;
				}
			}

			if( itemRenderer != null )
			{
				itemRenderer.SetLinkBanned( true );		//блокируем ссылки в Popup
				itemRenderer.Render( w, strValue );
			}
			else
			{
				//old
				if( value.Length > 0 )
					w.Write( HttpUtility.HtmlEncode( strValue ) );
			}
		}


		public string PersonList
		{
			get{ return ( (Dso4Select.Resource)dataSource ).PersonList; }
			set{ ( (Dso4Select.Resource)dataSource ).PersonList = value; }
		}


		public Resource()
		{
			dataSource = new Dso4Select.Resource();
			IsCreateOptionAvaible = true;
		}

		protected override bool SearchData()
		{
			return true;
		}


		public override string AdvSearchUrl
		{
			get
			{
				if (DataSource.Currency.Enabled)
					return string.Empty;
				else
					return base.AdvSearchUrl;
			}
		}


		protected override void RenderShowDetailsScript( TextWriter w )
		{
			if (PersonList != null&&PersonList.Length>0)
			{
				string curOrgID = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(PersonList)[0];
				w.Write("Kesco.windowOpen('{0}{1}id={2}&orgID={3}&orgList={4}','_blank', null, 'details');", DetailsUrl,(DetailsUrl!=null&&DetailsUrl.IndexOf("?")>0)?"&":"?", value, curOrgID, PersonList);
			}
			else
				w.Write("Kesco.windowOpen('{0}{1}id={2}','_blank',  null, 'details');", DetailsUrl,(DetailsUrl!=null&&DetailsUrl.IndexOf("?")>0)?"&":"?", value);
		}


		protected override void RenderDropDownList(TextWriter w, ref int h)
		{
			h += 6;	//на div и table

			//<div is adding in the end;
			w.Write( "<Table width='100%' cellspacing='0' cellpadding='2' style='font-family:Arial;font-size:9pt'>" );

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				if( i == 0 )
				{
					w.Write( "<tr id=\"headerRow\" style=\"Z-INDEX: 10; POSITION: relative; TOP: expression(this.parentElement.parentElement.parentElement.scrollTop);BACKGROUND-COLOR:#BBBBBB;\">" );
					RenderDropDownHeaderCells( w, ref h );
					w.Write( "</tr>" );
				}
				RenderDropDownItem( w, dt.Rows[i], ref h );
			}

			w.Write("</Table>");

			if (!string.IsNullOrEmpty(weakList) && string.IsNullOrEmpty(searchText))
				RenderWeakWarning(w, ref h);
			else if (dt.Rows.Count>=popupMaxRecords)
				RenderWarning(w, ref h);
			else if (dataSource!=null&&dataSource.HasEnabledNotFixedOptions())
				RenderWeakWarning(w, ref h);
			else if (dt.Rows.Count>=0&&dt.Rows.Count<=popupMaxRecords)
			{
				if (dt.Rows.Count==0) RenderNotFound(w, ref h);
				RenderAddButton(w, ref h);
			}

			w.Write("</Div>");
		}

		protected override void RenderNotFound(TextWriter w, ref int h)
		{
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" cellspacing=""0"" cellpadding=""2"" width=""100%"" >" );

			w.Write( "<tr><td colspan=2>" );
			w.Write( "Записей не найдено." );
			w.Write( "</td></tr>" );
			w.Write( "</table>" );
		}


		protected new void RenderAddButton(TextWriter w, ref int h)
		{
			if (!isCreateOptionAvaible)
				return;

			string rootList = GetRootList();
			h+=70;
			w.Write(@"<table style=""font-family:Arial;font-size:8pt;color:gray"" cellspacing=""0"" cellpadding=""2"" width=""100%"" >");

			string urlParams = string.Format("?text={0}{1}{2}",
				HttpUtility.UrlEncode(searchText).Replace("'", "\\'"),
				(PersonList != null) ? string.Format("&orglist={0}", PersonList) : string.Empty,
				(rootList.Length == 0) ? string.Empty : string.Format("&parent={0}", rootList) );

			//string txt = System.Text.RegularExpressions.Regex.Replace(searchText,"[^ A-ZА-Я0-9]","",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
			w.Write("<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}{2}');\">", ID, Env.ResourcesParameters["resource_form"].ToLower().Replace("viewresource","editresource"), urlParams);

				w.Write("<td><img src=\"/styles/Resource.gif\" title=\"создать ресурс\"></td>");
				w.Write("<td width=\"100%\" nowrap> создать ресурс</td>");
			w.Write("</tr>");
			if( !string.IsNullOrEmpty(AdvSearchUrl) ) RenderAdvSearchButton( w );
			w.Write("</table>");

			
		}

		public virtual string GetRenderContent()
		{
			StringWriter wr = new StringWriter();
			
			RenderContent(wr);

			return string.Format("<span id='{1}'>{0}</span>",wr.ToString(),ID);
		}
	}

	public class SIM : Select
	{
		string equipmentId="";
		public string EquipmentId
		{
			get{ return equipmentId; }
			set{ equipmentId = value; }
		}

		public new Dso4Select.SIM DataSource
		{
			get{ return (Dso4Select.SIM)dataSource; }
		}
		public SIM()
		{
			dataSource = new Dso4Select.SIM();
		}

		protected override void RenderShowDetailsScript(TextWriter w)
		{
			if (value.Length==0) return;
			if (equipmentId.Length > 0)
				w.Write("Kesco.windowOpen('{0}{1}id={2}','_blank', null, 'details');", DetailsUrl,(DetailsUrl!=null&&DetailsUrl.IndexOf("?")>0)?"&":"?", equipmentId);
			else 
				w.Write("alert('Не удалось определить код оборудования по номеру телефона!');");
		}
  

	}

	public class Location:Select
	{
		public new Dso4Select.Location DataSource
		{
			get{return (Dso4Select.Location)dataSource;}
		}
		public Location()
		{
			dataSource=new Dso4Select.Location();
            DialogHeight = 600;
            DialogWidth = 1024;
        }
	}


	public class LocationAdv:Select
	{
		public new Dso4Select.LocationAdv DataSource{get{return (Dso4Select.LocationAdv)dataSource;}}
		public LocationAdv(){dataSource=new Dso4Select.LocationAdv();}
	}


	public class Area:Select
	{
		public new Dso4Select.Area DataSource{get{return (Dso4Select.Area)dataSource;}}
		public Area(){dataSource=new Dso4Select.Area();}
	}

	public class AreaRoaming:Select
	{
		public new Dso4Select.AreaRoaming DataSource{get{return (Dso4Select.AreaRoaming)dataSource;}}
		public AreaRoaming(){dataSource=new Dso4Select.AreaRoaming();}
	}

	public class ResourceTypesCtrl : Select
	{
		public new ResourceType DataSource
		{
			get{ return (ResourceType)dataSource; }
		}

		public ResourceTypesCtrl()
		{
			dataSource = new ResourceType();
		}

		protected override void RenderAdvSearchButton( TextWriter w )
		{
		}

		protected override void RenderWeakWarning( TextWriter w, ref int h )
		{
		}
	}


	public class Employee : Select
	{
		public bool showComButtons = false;
		public new Dso4Select.Employee DataSource
		{
			get{ return (Dso4Select.Employee)dataSource; }
		}


		protected override void RenderComButtons( TextWriter w )
		{
			base.RenderComButtons (w);
			if( value.Length == 0 || !showComButtons ) return;

			Kesco.Lib.Web.Corporate.Employee e = new Kesco.Lib.Web.Corporate.Employee( value );

			if( e._Login.Length > 0 )
			{
				w.Write( "<img id=\"{0}imgMSG\" border=0 tabIndex={1} onmouseover=\"javascript:this.style.cursor = 'hand'\"", ID, TabIndex );

				//details
				w.Write(" src=\"/styles/Messenger.gif\"");
				w.Write(" onclick=\"");
				w.Write("sendMessage('{0}@{1}');",e._Login, Kesco.Lib.Web.Config.Settings.domain);
				w.Write("\"");

				w.Write(">");
			}
			//if(e.HasLocalNumber)
			//{

			w.Write("<img id=\"{0}imgPH\" tabIndex={1} cnt=0 onreadystatechange=\"reg = new RegExp('netname="+Page.Request.Cookies["ClientName"].Value+"','i'); if(!this.src.match(reg)) this.src = this.src+'?netname="+Page.Request.Cookies["ClientName"].Value+"'; \" onmouseover=\"javascript:this.style.cursor = 'hand'\"",ID,TabIndex);

			//details
			w.Write(" src=\""+Settings.user_search.Replace("search.aspx","")+"phonedeviceimg.ashx\"");
			w.Write(" onclick=\"");
			w.Write(@"javascript:var r=Kesco.windowShowModalDialog('{0}',null,'{1}'); doSrvCmd('V3EV_Control','{2}','DialComplete',r);", "@dialer_form","center:yes;status:no;help:no;resizable:yes;dialogWidth:300px;dialogHeight:170px;",ID);
			w.Write("\"");

			w.Write(">");
			//}
		}

		public Employee(){dataSource=new Dso4Select.Employee();}

	}


	public class PersonRes : Person
	{
		public PersonRes()
		{
			dataSource = new Dso4Select.PersonRes();
		}

		protected override string CreateAdvSearchUrl()
		{
			return string.Format("{0}?id={1}&&selectmode=1", advSearchUrl, DataSource.ResID);
		}

		public new Dso4Select.PersonRes DataSource
		{
			get{ return (Dso4Select.PersonRes)dataSource; }
		}

		public StringCollection IDs
		{
			get{ return DataSource.IDs; }
			set{ DataSource.IDs = value; }
		}

		protected override void RenderCreateEntityButton( TextWriter w, ref int h )
		{
		}
	}


	public class Person : Select
	{
		public new Dso4Select.Person DataSource{get{return (Dso4Select.Person)dataSource;}}

		public Person()
		{
			//	пока закомнтировали иначе никакие PreRenders работать не будут
			//
			//	ItemRenderer = new PersonRenderer();
			dataSource=new Dso4Select.Person();
		}

		protected override void RenderCreateEntityButton(TextWriter w, ref int h)
		{
			h+=40;
			Dso4Select.Person dso = (Dso4Select.Person)dataSource;

			string txt = Regex.Replace(searchText,"[^ A-ZА-Я0-9]","",RegexOptions.IgnoreCase);
			
			if( dso == null
				|| !dso.Type.Enabled
				|| ( (int)dso.Type.Value & (int)Business.V2.Persons.PersonTypes.JP ) > 0
				|| ( (int)dso.Type.Value & (int)Business.V2.Persons.PersonTypes.Bank ) >0
			)
			{
				w.Write("<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}?return=1&clr=1&text={2}');\">",ID,Kesco.Lib.Web.Config.Settings.person_jp_add, System.Web.HttpUtility.UrlEncode(txt));
				w.Write("<td><img src=\"/styles/house.gif\" title=\"создать юридическое лицо\"></td>");
				w.Write("<td width=\"100%\" nowrap> создать юридическое лицо</td>");
				w.Write("</tr>");
			}

			
			if( dso == null
				|| !dso.Type.Enabled
				|| ( (int)dso.Type.Value & (int)Business.V2.Persons.PersonTypes.NP ) >0
			)
			{
				w.Write("<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}?return=1&clr=1&text={2}{3}');\">"
					,ID
					,Kesco.Lib.Web.Config.Settings.person_np_add
					,System.Web.HttpUtility.UrlEncode(txt)
					,(DataSource.Link.Enabled && DataSource.Link._Value.Length > 0 && DataSource.Link.Type == Business.V2.Persons.PersonLinkTypes.Работники) ? "&employerId=" + DataSource.Link._Value : "");
				w.Write("<td><img src=\"/styles/user.gif\" title=\"создать физическое лицо\"></td>");
				w.Write("<td width=\"100%\" nowrap> создать физическое лицо</td>");
				w.Write("</tr>");
			}
		}
	}


	public class ResourcePerson:Select
	{
		public new Dso4Select.Person DataSource
		{
			get
			{
				return (Dso4Select.Person)dataSource;
			}
		}

		public ResourcePerson()
		{
			dataSource = new Dso4Select.Person();
			
		}

		protected override void RenderInputBlock(TextWriter w)
		{
			w.Write("<Table cellspacing=\"0\" cellpadding=\"0\" border=\"0\">");
			w.Write("<TR><TD>");
			w.Write("</TD><TD width=\"100%\">");
			RenderInput(w);
			w.Write("</TD><TD>");
			RenderButton(w);
			w.Write("</TD></TR></Table>");
		}

		protected override void RenderCreateEntityButton(TextWriter w, ref int h)
		{
			h += 40;
			//Dso4Select.Person dso = (Dso4Select.Person)dataSource;
		}
	}


	/// <summary>
	/// list of members of staff
	/// </summary>
	public class PersonWS : Select
	{
		public new Dso4Select.Person DataSource{get{return (Dso4Select.Person)dataSource;}}

		public PersonWS()
		{
			//	пока закомнтировали иначе никакие PreRenders работать не будут
			//
			//	ItemRenderer = new PersonRenderer();
			dataSource=new Dso4Select.Person();
		}
	}


	/// <summary>
	/// list of members of staff
	/// </summary>
	public class EmplOrgList : Select
	{
		public string UserID
		{
			get{ return ((OrgList)dataSource).UserID; }
			set{ ((OrgList)dataSource).UserID = value; }
		}

		public new OrgList DataSource{get{return (OrgList)dataSource;}}

		public EmplOrgList()
		{
			//	пока закомнтировали иначе никакие PreRenders работать не будут
			//
			//	ItemRenderer = new PersonRenderer();
			dataSource=new OrgList();
		}
	}


	/// <summary>
	/// Select контрол для выбора вагонов отправок
	/// </summary>
	public class Shipment : Select
	{
		public new Dso4Select.Shipment DataSource
		{
			get{ return (Dso4Select.Shipment)dataSource; }
		}


		public Shipment()
		{
			dataSource = new Dso4Select.Shipment();
			PopupMaxRecords = 40;
		}


		protected override bool SetSingleMatch()
		{
			return false;
		}


		protected override void RenderCreateEntityButton( TextWriter w, ref int h )
		{
			h += 40;
			Dso4Select.Shipment dso = (Dso4Select.Shipment)dataSource;

			//string txt = System.Text.RegularExpressions.Regex.Replace(searchText,"[^ A-ZА-Я0-9]","",System.Text.RegularExpressions.RegexOptions.IgnoreCase);

			w.Write( "<tr popup_cmd=\"document.popup.hide(); doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}?return=1{2}{3}{4}{5}');\">",
				ID, Kesco.Lib.Web.Config.Settings.shipment_form, searchText.Length> 0 ? "&nv=" + searchText : "",
				dso.ResursOpt.Enabled ? "&res=" + ( (FOptItem)dso.ResursOpt.items[0] ).value : "",
				dso.GOStation.items.Count > 0 ? "&gos=" + ( (FOptItem)dso.GOStation.items[0] ).value : "",
				dso.GPStation.items.Count > 0 ? "&gps=" + ( (FOptItem)dso.GPStation.items[0] ).value : "" );
			w.Write( "<td><img src=\"/styles/user.gif\" title=\"создать отправку\"></td>" );
			w.Write( "<td width=\"100%\" nowrap> создать отправку</td>" );
			w.Write( "</tr>" );
		}
	}


	/// <summary>
	/// Select контрол для выбора участков отправок
	/// </summary>
	public class DeliveryPosSelect : Select
	{
		public new Dso4Select.DeliveryPosition DataSource
		{
			get { return (Dso4Select.DeliveryPosition)dataSource; }
		}


		public DeliveryPosSelect()
		{
			dataSource = new Dso4Select.DeliveryPosition();
			PopupMaxRecords = 40;
		}


		protected override bool SetSingleMatch()
		{
			return false;
		}
	}


	public class GTD:Select
	{
		public new Dso4Select.GTD DataSource{get{return (Dso4Select.GTD)dataSource;}}
		protected override void RenderShowDetailsScript(TextWriter w)
		{
			w.Write("docView_show({0});",value);
		}

		public GTD(){dataSource=new Dso4Select.GTD();}

		protected override void RenderCreateEntityButton(TextWriter w, ref int h)
		{
			Kesco.Lib.Web.DocTypes.DocType dt=new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._GTD);
			if (dt.Unavailable||dt._Url.Length==0) return;
			h+=20;
			w.Write("<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}');\">",ID,dt._Url+"?search="+SearchText);
			w.Write("<td><img src=\"/styles/doc.gif\" title=\"создать таможенную декларацию\"></td>");
			w.Write("<td width=\"100%\" nowrap> создать таможенную декларацию</td>");
			w.Write("</tr>");
		}
	}


	public class Sklad:Select
	{
		/*
		public override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "ExtAdvSearch":
					AdvSearch("extended");
					break;

				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}
		*/

		//		protected override string CreateSearchUrl(string url)
		//		{
		//			string searchUrl = CreateAdvSearchUrl(url);
		//			if (url == "extended")
		//				searchUrl = string.Format("{0}?extended=1", searchUrl);
		//			OnBeforeSearch();
		//			dataSource.SaveToUrl(ref searchUrl);
		//
		//			return searchUrl;
		//		}

		public new Dso4Select.Sklad DataSource{get{return (Dso4Select.Sklad)dataSource;}}
		public Sklad()
		{
			dataSource = new Dso4Select.Sklad();
			//extAdvSearchText = "доп. расширенный поиск";
		}

		protected override void RenderAdvSearchButton(TextWriter w)
		{
			w.Write("<tr meta=\"adv\" popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','');\">",ID);

			w.Write("<td><img src=\"/styles/search.gif\" title=\"расширенный поиск\"></td>");
			w.Write("<td width=\"100%\" nowrap> расширенный поиск</td>");

			w.Write("</tr>");

			/*
			if (DataSource.ExtendedAdvSearchEnabled)
			{
				w.Write("<tr meta=\"adv\" popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','ExtAdvSearch','');\">",ID);

				w.Write(string.Format("<td><img src=\"/styles/search.gif\" title=\"{0}\"></td>", extAdvSearchText));
				w.Write(string.Format("<td width=\"100%\" nowrap>{0}</td>", extAdvSearchText));

				w.Write("</tr>");
			}
			*/
		}
/*
		public bool ExtendedAdvSearchEnabled
		{
			get
			{
				return DataSource.ExtendedAdvSearchEnabled;
			}
			set
			{
				DataSource.ExtendedAdvSearchEnabled = value;
			}
		}

		protected string extAdvSearchText;

		public string ExtendedAdvSearchText
		{
			get
			{
				return extAdvSearchText;
			}
			set
			{
				extAdvSearchText = value;
			}
		}
		*/

		protected override void RenderCreateEntityButton(TextWriter w, ref int h)
		{
			h+=50;
			Dso4Select.Sklad dso = (Dso4Select.Sklad)dataSource;

			
			string txt = HttpUtility.HtmlEncode(Regex.Replace(searchText,"[^ A-ZА-Я0-9]","",RegexOptions.IgnoreCase));


			w.Write( "<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}?id=0&storemanager={3}&storename={2}&storekeeper={4}{5}');\">",
				ID, Kesco.Lib.Web.Config.Settings.store_form, txt,
				( dso.Rasporyaditel.Count == 1 ? dso.Rasporyaditel.GetItemValue(0) : "" ),
				( dso.Hranitel.Count == 1 ? dso.Hranitel.GetItemValue(0) : "" ),
				( dso.Type.Count >= 1 ? "&storetype=" + dso.Type.GetItemValue(0) : "" ) );		
			w.Write( "<td><img src=\"/styles/store.gif\" title=\"создать склад\"></td>" );
			w.Write( "<td width=\"100%\" nowrap> создать склад</td>" );
			w.Write( "</tr>" );
		}
	}


	public class PersonSubDivision:Select
	{
		public new Dso4Select.PersonSubDivision DataSource
		{
			get{ return (Dso4Select.PersonSubDivision)dataSource; }
		}
		public PersonSubDivision()
		{
			dataSource=new Dso4Select.PersonSubDivision();
		}
	}


	public class SkladType:Select
	{
		public new Dso4Select.SkladType DataSource
		{
			get{ return (Dso4Select.SkladType)dataSource; }
		}


		public SkladType()
		{
			PopupMaxRecords = 12;
			dataSource = new Dso4Select.SkladType();
		}
	}

//	public class TransferPlace:Select
//	{
//		public new Dso4Select.TransferPlace DataSource
//		{
//			get{ return (Dso4Select.TransferPlace)dataSource; }
//		}
//
//		public TransferPlace()
//		{
//			PopupMaxRecords = 12;
//			dataSource = new Dso4Select.TransferPlace();
//		}
//	}

	public class BazisPostavki:Select
	{
		public new Dso4Select.BazisPostavki DataSource
		{
			get{ return (Dso4Select.BazisPostavki)dataSource; }
		}


		public BazisPostavki()
		{
			PopupMaxRecords = 12;
			dataSource = new Dso4Select.BazisPostavki();
		}
	}
	public class SkladPlace:Select
	{
		public new Dso4Select.SkladPlace DataSource{get{return (Dso4Select.SkladPlace)dataSource;}}
		public SkladPlace(){dataSource=new Dso4Select.SkladPlace();}
	}


	public class DocType:Select
	{
		public new Dso4Select.DocType DataSource{get{return (Dso4Select.DocType)dataSource;}}
		public DocType(){dataSource=new Dso4Select.DocType();}
	}


	public class ConractAdv:Select
	{
		public new Contact DataSource{get{return (Contact)dataSource;}}
		public ConractAdv(){dataSource=new Contact();}

		protected override void RenderCreateEntityButton(TextWriter w, ref int h)
		{
			h+=30;
			Contact dso = (Contact)dataSource;

			string txt = Regex.Replace(searchText,"[^ A-ZА-Я0-9]","",RegexOptions.IgnoreCase);

			if(dso.Person.Enabled&&dso.Person.Count==1)
			{
				w.Write("<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}/contact.aspx?id=0&idclient={3}&personcontacttext={2}&personcontactcategor=1&personcontacttype={4}&docview=yes');\">",ID,Env.PersonsRoot,txt,dso.Person.GetItemValue(0),dso.Type.GetItemValue(0));
				w.Write("<td><img src=\"/styles/Contact.gif\" title=\"создать контакт\"></td>");
				w.Write("<td width=\"100%\" nowrap> создать контакт</td>");
				w.Write("</tr>");
			}
		}
	}


	public class PersonLink:Select
	{
		public new Dso4Select.PersonLink DataSource{get{return (Dso4Select.PersonLink)dataSource;}}
		public PersonLink(){dataSource=new Dso4Select.PersonLink();}
	}


	public class Processing:Select
	{
		public new Dso4Select.Processing DataSource{get{return (Dso4Select.Processing)dataSource;}}
		public Processing(){dataSource=new Dso4Select.Processing();}
	}

    public class KescoDecimal:Number
	{
	}


	public class KescoString:String
	{
	}


	public class KescoText:String
	{
		public KescoText()
		{
			MultiLine=true;
		}
	}


	public class KescoDate:Date
	{
	}


	public class KescoMonth:Month{}
	public class KescoTime:Time{}
	public class KescoSelectPerson: Person{}
	public class KescoSelectRS:Sklad{}
	public class KescoSelectDoc:Dso4Select.Doc{}


	public class Select1SDictionary : Select
	{
		public new Dictionary1S DataSource
		{
			get{return (Dictionary1S)dataSource;}
		}

		public Select1SDictionary( string type, string buhID )
		{
			dataSource = new Dictionary1S( type, buhID );
		}

		protected override void RenderCreateEntityButton(TextWriter w, ref int h)
		{
			h += 40;
			//Dictionary1S dso = (Dictionary1S)dataSource;

			//string txt = System.Text.RegularExpressions.Regex.Replace(searchText,"[^ A-ZА-Я0-9]","",System.Text.RegularExpressions.RegexOptions.IgnoreCase);

			//w.Write("<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','{1}?return=1&Sluzhebka={2}');\">",ID,Kesco.Lib.Web.Config.Settings.shipment_form,(dso!=null&&dso.SluzhebkaOpt.Count==1)?dso.SluzhebkaOpt.GetItemValue(0):"");
			//w.Write("<td><img src=\"/styles/user.gif\" title=\"создать доставку\"></td>");
			//w.Write("<td width=\"100%\" nowrap> создать доставку</td>");
			//w.Write("</tr>");
		}
	}
}
