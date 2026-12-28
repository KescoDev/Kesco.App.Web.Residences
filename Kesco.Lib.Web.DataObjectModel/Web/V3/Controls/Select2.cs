using System;
using System.Web;
using System.Data;
using System.Text.RegularExpressions;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Collections;
using System.Collections.Specialized;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public delegate ArrayList GetItemsDelegate( string filter );


	/// <summary>
	/// web-control
	/// поле с выпадающим списком
	///		-	вид и данные в выпадающем списке определяются параметром dataSource
	///		который должен поддерживать интерфейс IDso4Select
	/// </summary>
	public class Select2 : KescoControl
	{
		public event ChangedEventHandler TextChanged;
		public event EventHandler NotFound;

		protected IDso4Select dataSource;
		protected int clid = 0;

		public GetItemsDelegate GetItems;
		private int lastCount = 0;

		private int popupMinWidth = 0;
		private int popupMaxHeight = 220;
		private int popupMaxRecords = 8;

		private int dialogWidth = 0;
		private int dialogHeight = 0;

		private bool cancelSearch = false;
		private bool dataSourceSettings = false;
		private string detailsUrl = "";
        private int detailsWidth = 0;
        private int detailsHeight = 0;
        private string advSearchUrl = "";

		protected string valueText4Value = "";

		protected string valueText = "";
		protected string searchText = "";
		public event System.EventHandler V3EV_BeforeSearch;

		protected DataTable dt;
		private string strongList = "";
		private string weakList = "";
		private string extendList = "";

		#region Accessors

		public int LastCount
		{
			get { return lastCount; }
		}

		public IDso4Select DataSource
		{
			get { return dataSource; }
			set { SetDataSource( value ); }
		}


		public void SetDataSource( IDso4Select dataSource )
		{
			this.dataSource = dataSource;
			dataSourceSettings = false;
		}


		public string WeakList
		{
			get { return weakList; }
			set { weakList = value; }
		}

		public string StrongList
		{
			get { return strongList; }
			set { strongList = value; }
		}

		public string ExtendList
		{
			get { return extendList; }
			set { extendList = value; }
		}

		/// <summary>
		/// Идентификатор набора параметров (НастройкиКлиенты, НастройкиПараметры...)
		/// </summary>
		public int CLID
		{
			get { return clid; }
			set { clid = value; }
		}

		/// <summary>
		/// Минимальная ширина выпадающего списка (максимальная определяется размерами контрола)
		/// </summary>
		public int PopupMinWidth
		{
			get { return popupMinWidth; }
			set { popupMinWidth = value; }
		}

		/// <summary>
		/// Минимальная высота выпадающего списка (не более 240)
		/// </summary>
		public int PopupMaxHeight
		{
			get { return popupMaxHeight; }
			set { popupMaxHeight = value; }
		}

		/// <summary>
		/// Максимальное количество записей в выпадающем списке
		/// </summary>
		public int PopupMaxRecords
		{
			get { return popupMaxRecords; }
			set { popupMaxRecords = value; }
		}

		/// <summary>
		/// Высота диалогового окна расширенного поиска (если CLID>0 и окно сохраняет свои размеры, высота будет браться из базы)
		/// </summary>
		public int DialogWidth
		{
			get { return dialogWidth; }
			set { dialogWidth = value; }
		}

		/// <summary>
		/// Ширина диалогового окна расширенного поиска (если CLID>0 и окно сохраняет свои размеры, ширина будет браться из базы)
		/// </summary>
		public int DialogHeight
		{
			get { return dialogHeight; }
			set { dialogHeight = value; }
		}


		public bool CancelSearch
		{
			get { return cancelSearch; }
			set { cancelSearch = value; }
		}

		public string ValueText
		{
			get
			{
				if( Value.Length == 0 ) return "";

				if( !Value.Equals( valueText4Value ) )
				{
					DataTable dt = dataSource.GetData( value );
					if( dt.Rows.Count == 1 ) valueText = dataSource.GetName( dt.Rows[ 0 ] );
					else valueText = "#" + value;
				}
				return valueText;
			}
			set
			{
				valueText = value;
				valueText4Value = Value;
			}
		}

		public int ValueInt
		{
			get
			{
				if( this.ValueIsUndefined ) throw new Exception( "Control " + ID + " has undefined value" );
				return int.Parse( value );
			}
			set
			{
				this.value = value.ToString();
				this.valueText = "";
			}
		}

		public object ValueInt_
		{
			get { return ValueIsUndefined ? DBNull.Value : (object) ValueInt; }
			set { this.value = value.Equals( DBNull.Value ) ? "" : value.ToString(); }
		}

		public override object V3Value
		{
			get { return ValueInt_; }
			set { ValueInt_ = value; }
		}

		public string DetailsUrl
		{
			get
			{
				if( !dataSourceSettings ) GetDataSourceSettings();
				return detailsUrl;
			}
		}

		public virtual string AdvSearchUrl
		{
			get
			{
				if( !dataSourceSettings ) GetDataSourceSettings();
				return advSearchUrl;
			}
		}

		#endregion

		public string SearchText
		{
			get { return searchText; }
		}


		public override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "Btn_OnClick":
					searchText = Page.ElCmd.GetAttribute( "arg2" );
					Btn_OnClick();
					break;
				case "TextChanged":
					OnTextChanged( new ChangedEventArgs( valueText, Page.ElCmd.GetAttribute( "arg2" ) ) );
					break;

					//case "Changed": OnChanged(); break;
				case "Search":
					SearchInternal();
					break;
				case "AdvSearch":
					AdvSearch( Page.ElCmd.GetAttribute( "arg2" ) );
					break;
				case "AdvSearchComplete":
					AdvSearchComplete();
					break;

				case "V3EV_PopupCommand":
					string atr = Page.ElCmd.GetAttribute( "arg1" );

					if( Regex.IsMatch( atr, "^\\d+$" ) )
					{
						string oldValue = this.value;
						this.value = atr;
						OnChanged( new V3.ChangedEventArgs( oldValue, atr ) );
					}
					break;

				case "RemoveItem":

					break;

				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		public override void V3_LoadState()
		{
			base.V3_LoadState();
			searchText = El.GetAttribute( "searchText" );
			valueText = El.GetAttribute( "text" );
			valueText4Value = El.GetAttribute( "vt4v" );
		}


		protected override void OnPreRender( EventArgs e )
		{
			base.OnPreRender( e );
		}


		public override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute( "searchText", searchText );
			El.SetAttribute( "text", ValueText );
			El.SetAttribute( "vt4v", valueText4Value );
		}


		private void GetDataSourceSettings()
		{
			dataSource.GetSettings( out detailsUrl, out advSearchUrl );
			if( detailsUrl == null ) detailsUrl = string.Empty;
			else detailsUrl = detailsUrl.Trim();
			if( advSearchUrl == null ) advSearchUrl = string.Empty;
			else advSearchUrl = advSearchUrl.Trim();

			dataSourceSettings = true;
		}


		public void OnNotFound( EventArgs e )
		{
			if( NotFound != null ) NotFound( this, e );
		}


		protected override void OnChanged( V3.ChangedEventArgs e )
		{
			base.OnChanged( e );
			//valueText4Value=Value;
			valueText = "";
		}


		protected void OnTextChanged( V3.ChangedEventArgs e )
		{
			if( TextChanged != null ) TextChanged( this, e );
			if( cancelSearch )
			{
				refreshRequered = true;
				return;
			}

			searchText = e.NewValue;
			if( searchText.Equals( "" ) )
			{
				V3.ChangedEventArgs e1 = new V3.ChangedEventArgs( value, "" );
				value = e1.NewValue;
				OnChanged( e1 );
				Checked = false;
				//TODO: ScriptProblem
				//Page.ElCmd.SetAttribute("script","refresh();");
				return;
			}
			else SearchInternal();
		}


		protected virtual void AdvSearch( string url )
		{
			if( strongList.Length > 0 ) throw new Exception( "Расширенный поиск не возможен, т.к. указан жесткий список." );
			if( url.Length == 0 && AdvSearchUrl.Length == 0 ) throw new Exception( "Расширенный поиск не поддерживается" );

			if( url.Length == 0 )
			{
				url = advSearchUrl + ( advSearchUrl.IndexOf( "?" ) > 0 ? "&" : "?" ) + "return=1&clid=" + clid + "&search=" + searchText;
				OnBeforeSearch();
				dataSource.SaveToUrl( ref url );
			}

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
					if( parameters[ "Width" ] != null && Regex.IsMatch( parameters[ "Width" ], "^\\d+$" ) ) width = int.Parse( parameters[ "Width" ] );
					if( parameters[ "Height" ] != null && Regex.IsMatch( parameters[ "Height" ], "^\\d+$" ) ) height = int.Parse( parameters[ "Height" ] );
				}
				catch
				{
				}
			}
			if( width > 0 ) par += "dialogWidth:" + width + "px;";
			if( height > 0 ) par += "dialogHeight:" + height + "px;";

			Page.JS.Write(@"
var r=Kesco.windowShowModalDialog({0});
doSrvCmd('V3EV_Control','{1}','AdvSearchComplete',r);", Page.AddJSArg( url ), ID );
		}


		protected void AdvSearchComplete()
		{
			Page.JS.Write( "document.cookie='DlgRez=0;domain={0};path=/';", Kesco.Lib.Web.Config.Settings.domain ); //сбрасываем DlgRez

			Match m;
			string v = this.value;

			//получаем из returnValue
			//m = Regex.Match( Page.ElCmd.GetAttribute( "arg2" ), @"^\d+" );
			//if( m.Success ) v = m.Groups[ 0 ].Value;
			if (Page.ElCmd.GetAttribute( "arg2" ).Length > 0)
				v = Page.ElCmd.GetAttribute( "arg2" );
			else
			{
				//получаем из Cooklie
				System.Web.HttpCookie dlgRez = Page.Request.Cookies[ "DlgRez" ];
				System.Web.HttpCookie retVal = Page.Request.Cookies[ "RetVal" ];
				if( dlgRez != null && retVal != null && dlgRez.Value.Equals( "1" ) )
				{
					m = Regex.Match( retVal.Value, @"^-?\d+" );
					if( m.Success ) v = m.Groups[ 0 ].Value;
				}
			}

			if( !this.value.Equals( v ) )
			{
				string oldValue = value;
				value = v;
				OnChanged( new V3.ChangedEventArgs( oldValue, v ) );
			}

			RefreshRequired = true; //обновляем контрол полюбому
		}


		protected virtual void OnBeforeSearch()
		{
			if( V3EV_BeforeSearch != null ) V3EV_BeforeSearch( this, new EventArgs() );
		}


		private void FillDTByIds( string ids, bool clear )
		{
			if( clear ) dt = null;

			DataTable dt0;
			StringCollection col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( ids );
			for( int i = 0; i < col.Count; i++ )
			{
				if( dt == null ) dt = dataSource.GetData( col[ i ] );
				else
				{
					if( dt.Select( dt.Columns[ 0 ].ColumnName + "=" + col[ i ] ).Length > 0 ) continue;
					dt0 = dataSource.GetData( col[ i ] );
					if( dt0.Rows.Count > 0 ) dt.Rows.Add( dt0.Rows[ 0 ].ItemArray );
				}
			}
		}


		private void FillDTByIds( string ids )
		{
			FillDTByIds( ids, true );
		}


		protected virtual bool SetSingleMatch()
		{
			return true;
		}


		protected virtual void SearchInternal()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			if( strongList.Length > 0 ) FillDTByIds( strongList );
			else if( weakList.Length > 0 && searchText.Length == 0 )
			{
				FillDTByIds( weakList );
				FillDTByIds( extendList, false );
			}
			else
			{
				OnBeforeSearch();
				dt = dataSource.GetData( searchText, popupMaxRecords );
				FillDTByIds( extendList, false );
				//if(dt.Rows.Count==1&&dataSource!=null&&!dataSource.HasEnabledNotFixedOptions())
				if( dt.Rows.Count == 1 && dataSource != null && SetSingleMatch() ) // перестал везде подставлять единственного
				{
					//если найдена только одна запись и условия поиска жесткие
					V3.ChangedEventArgs e = new V3.ChangedEventArgs( value, dataSource.GetID( dt.Rows[ 0 ] ) );
					value = e.NewValue;
					OnChanged( e );
					searchText = "";
					return;
				}
			}

			if( dt.Rows.Count == 0 && NotFound != null )
			{
				OnNotFound( new EventArgs() );
				return;
			}
			else
			{
				int h = 0; //высота списка в пикселах
				RenderDropDownList( w, ref h );
				h = Math.Min( h, popupMaxHeight );

				string s = "<Div id=\"mainDiv\"  style=\"width:100%;height:" + h + "px;overflow:auto;overflow-x:hidden;\" >";
				Page.V3CS_ShowPopup( ID, s + w.ToString(), ID + "Tbl", popupMinWidth, h );

				Page.JS.Write( "event.returnValue=false;" );
			}
		}


		public void TryFindSingleValue()
		{
			OnBeforeSearch();

			dt = dataSource.GetData( "", 2 );
			if( ( lastCount = dt.Rows.Count ) == 1 )
			{
				V3.ChangedEventArgs e = new V3.ChangedEventArgs( value, dataSource.GetID( dt.Rows[ 0 ] ) );
				value = e.NewValue;
				OnChanged( e );
			}
		}


		protected virtual void Btn_OnClick()
		{
			if( El.GetAttribute( "text" ).Equals( searchText ) ) searchText = "";
			if( AdvSearchUrl.Length > 0 && Page.ClientInfo.ShiftKey && strongList.Length == 0 ) AdvSearch( "" );
			else SearchInternal();
		}

		#region DropDownRendering

		protected virtual void RenderDropDownList( System.IO.TextWriter w, ref int h )
		{
			h += 6; //на div и table

			//<div is adding in the end;

			w.Write( "<Table width='100%' cellspacing='0' cellpadding='2' style='font-family:Arial;font-size:9pt'>" );

			//RenderDropDownStatus(w,count,count, ref h);

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				if( i == 0 )
				{
					w.Write( "<tr id=\"headerRow\" style=\"Z-INDEX: 10; POSITION: relative; TOP: expression(this.parentElement.parentElement.parentElement.scrollTop);BACKGROUND-COLOR:#BBBBBB;\">" );
					RenderDropDownHeaderCells( w, ref h );
					w.Write( "</tr>" );
				}
				RenderDropDownItem( w, dt.Rows[ i ], ref h );
			}

			w.Write( "</Table>" );

			if( weakList.Length > 0 && searchText.Length == 0 ) RenderWeakWarning( w, ref h );
			else if( dt.Rows.Count >= popupMaxRecords ) RenderWarning( w, ref h );
			else if( dt.Rows.Count == 0 ) RenderNotFound( w, ref h );
			else if( dataSource != null && dataSource.HasEnabledNotFixedOptions() ) RenderWeakWarning( w, ref h );
			else if( dt.Rows.Count > 0 && dt.Rows.Count <= popupMaxRecords ) RenderAddButton( w, ref h );

			w.Write( "</Div>" );
		}


		protected virtual void RenderDropDownHeaderCells( TextWriter w, ref int h )
		{
			//	if(ddlRenderer!=null) ddlRenderer.RenderHeader(w,ref h);
			//	else dataSource.RenderHeader(w, ref h);
		}


		protected virtual void RenderDropDownItem( TextWriter w, DataRow row, ref int h )
		{
			h += 18;

			w.Write( "<tr popup_cmd=\"" );

			//Переделать
			w.Write( "el=getControlElement('{0}');el.setAttribute('value','{1}');el.setAttribute('text',{2});",
			         ID, dataSource.GetID( row ), Page.AddJSArg( dataSource.GetName( row ) ) );

			w.Write( "document.popup.hide();doSrvCmd('V3EV_Control','" + ID + "','Changed','{0}','{1}');", Value, dataSource.GetID( row ) );
//			if(V3EV_ChangedIsHandled)
//				w.Write("document.popup.hide();doSrvCmd('V3EV_Control','"+ID+"','Changed');");
//			else
//			{
//				
//				w.Write("document.popup.hide();select_refresh('{0}');",ID);
//			}

			w.Write( "\">" );

			RenderDropDownItemCells( w, row, ref h );

			w.Write( "</tr>" );
		}


		protected virtual void RenderDropDownItemCells( TextWriter w, DataRow row, ref int h )
		{
			//	if(ddlRenderer!=null) ddlRenderer.RenderItem(w,dataSource.GetID(row).ToString(),ref h);
			//	else	dataSource.RenderCurrentItem(w, row, ref h);
		}


		protected void RenderAddButton( System.IO.TextWriter w, ref int h )
		{
			h += 40;
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" 
cellspacing=""0"" cellpadding=""2"" width=""100%"" " );

			RenderCreateEntityButton( w, ref h );
			w.Write( "</table>" );

		}


		protected virtual void RenderNotFound( System.IO.TextWriter w, ref int h )
		{
			h += 70;
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" 
cellspacing=""0"" cellpadding=""2"" width=""100%"" " );

			w.Write( "<tr><td colspan=2>" );
			w.Write( "Записей не найдено." );
			w.Write( "</tr></td>" );

			if( AdvSearchUrl.Length > 0 ) RenderAdvSearchButton( w );
			else
			{
				w.Write( "<tr><td colspan=2>" );
				w.Write( "Уточните запрос." );
				w.Write( "</tr></td>" );
			}
			RenderCreateEntityButton( w, ref h );
			w.Write( "</table>" );
		}


		protected virtual void RenderWarning( TextWriter w, ref int h )
		{
			h += 70;
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" 
cellspacing=""0"" cellpadding=""2"" width=""100%"" " );

			w.Write( "<tr><td colspan=2>" );
			w.Write( "Отображаются {0} записей, найдено больше!", popupMaxRecords );
			w.Write( "</tr></td>" );

			if( AdvSearchUrl.Length > 0 ) RenderAdvSearchButton( w );
			else
			{
				w.Write( "<tr><td colspan=2>" );
				w.Write( "Уточните запрос." );
				w.Write( "</tr></td>" );
			}

			w.Write( "</table>" );
		}


		protected virtual void RenderWeakWarning( TextWriter w, ref int h )
		{
			h += 45;
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" 
cellspacing=""0"" cellpadding=""2"" width=""100%"" " );

			w.Write( "<tr><td colspan=2>" );
			w.Write( "<hr size=\"1\">" );
			w.Write( "</td></tr>" );

			RenderAdvSearchButton( w );
			w.Write( "</table>" );
		}


		protected void RenderAdvSearchButton( TextWriter w )
		{
			w.Write( "<tr meta=\"adv\" popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','AdvSearch','');\">", ID );

			w.Write( "<td><img src=\"/styles/search.gif\" title=\"расширенный поиск\"></td>" );
			w.Write( "<td width=\"100%\" nowrap> расширенный поиск</td>" );

			w.Write( "</tr>" );
		}


		protected virtual void RenderCreateEntityButton( TextWriter w, ref int h )
		{
		}

		#endregion

		#region ContentRendering

		public override void RenderContent( TextWriter w )
		{
			if( GetItems != null )
			{
				ArrayList items = GetItems( "a" );
				foreach( object item in items ) w.Write( item.ToString() );

			}

			if( !preRendered ) OnPreRender( new EventArgs() );

			if( Page.IsPrintVersion )
			{
				RenderValueText( w );
				RenderNtf( w );
			}
			else if( ReadOnly )
			{
				bool link = value.Length > 0 && DetailsUrl.Length > 0;

				if( link )
				{
					w.Write( "<A href=\"#\" onclick=\"" );
					RenderShowDetailsScript( w );
					w.Write( "\" >" );
				}
				RenderValueText( w );
				if( link ) w.Write( "</A>" );
				RenderNtf( w );
			}
			else RenderTable( w );
		}


		protected override void RenderInputBlock( TextWriter w )
		{
			w.Write( "<Table cellspacing=\"0\" cellpadding=\"0\" border=\"0\">" );
			w.Write( "<TR><TD width=\"100%\">" );

			RenderInput( w );
			w.Write( "</TD><TD>" );

			RenderButton( w );

			w.Write( "</TD></TR></Table>" );
		}


		protected override void RenderInput( TextWriter w )
		{
			w.Write( "<INPUT id=\"{0}Inp\" type=\"text\" class='v3inp'", ID );

			RenderInputStyle( w );

			//value text
			w.Write( " value=\"" );
			RenderValueText( w );
			w.Write( "\"" );

			RenderInputDisabledOrHandlers( w );
			w.Write( " >" );
		}


		protected override void RenderInputHandlers( TextWriter w )
		{
			w.Write( " onpropertychange=\"select_onpropertychanged('{0}');\"", ID );
			w.Write( " onbeforedeactivate=\"select_onbeforedeactivate('{0}');\"", ID );
			w.Write( " onkeydown=\"select_onkeydown('{0}');\"", ID );
		}


		protected void RenderButton( TextWriter w )
		{
			bool link = value.Length > 0 && DetailsUrl.Length > 0;

			if( link )
			{
				w.Write( "<INPUT id=\"{0}BtnDetails\" type=\"button\"", ID );

				//details
				w.Write( " style=\"background:url(/styles/detail.gif) buttonface no-repeat center center;width:20px;height:17px;\"" );
				w.Write( " onclick=\"" );
				RenderShowDetailsScript( w );
				w.Write( "\"" );

				w.Write( ">" );
			}

			//search
			w.Write( "<INPUT id=\"{0}Btn\" type=\"button\"", ID );

			w.Write( " style=\"font-family:Verdana;font-size:8pt;width:20px;height:17px;" );
			if( link ) w.Write( "display:none;" );
			w.Write( "\" value=\"...\"" );

			if( Disabled || ( CheckBox && !Checked ) ) w.Write( " disabled" );
			else
			{
				w.Write( " onbeforedeactivate=\"select_onbeforedeactivate('{0}');\"", ID );
				w.Write( " onclick=\"frmXml.documentElement.setAttribute('aep','Next');doSrvCmd('V3EV_Control','{0}','Btn_OnClick',document.all('{0}Inp').value);\"", ID );
			}

			w.Write( ">" );
		}


		protected override void RenderValueText( TextWriter w )
		{
			if( value.Length > 0 ) w.Write( HttpUtility.HtmlEncode( ValueText ) );
		}


		protected virtual void RenderShowDetailsScript( TextWriter w )
		{
			w.Write("Kesco.windowOpen('{0}?id={1}','_blank', null, 'details');", DetailsUrl, value );
		}


		protected void RenderItems( TextWriter w )
		{
		}

		#endregion

		public Select2()
		{
		}
	}
}