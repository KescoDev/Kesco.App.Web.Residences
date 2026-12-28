using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// web-control
	/// поле с выпадающим списком
	///		-	вид и данные в выпадающем списке определяются параметром dataSource
	///		который должен поддерживать интерфейс IDso4Select
	/// </summary>
	public class Select : KescoControl
	{
		protected EntityRenderer itemRenderer = null;
		private DropDownList4Select ddlRenderer = null;

		protected bool textValueEdited = false;

		public NameValueCollection AdvIconsCollection = null;
		

		public bool TextValueEdited
		{
			get { return textValueEdited; }
			set { textValueEdited = value; }
		}


		protected struct Item
		{
			public int id;
			public string name;
			public int status;
		}


		public event ChangedEventHandler TextChanged;
		public event NotFoundEventHandler NotFound;
        //public event EventHandler NotFound;

        protected IDso4Select dataSource;
		
		protected int clid = 0;

		protected int lastCount = 0;

		protected int popupMinWidth = 0;
		protected int popupMaxHeight = 220;
		protected int popupMaxRecords = 8;

		protected int dialogWidth = 0;
		protected int dialogHeight = 0;

		protected bool cancelSearch = false;
		protected bool dataSourceSettings = false;
		protected string detailsUrl = "";
		protected string advSearchUrl = "";

        /// <summary>
        ///     Название параметра ID для формы с детальной информацией
        /// </summary>
        public string DetailsIdParamName = "id";

        protected string valueText4Value = "";

		protected bool multiSelect = false;
		protected ArrayList items = new ArrayList();

		protected string valueText = "";
		protected string searchText = "";
		public event EventHandler V3EV_BeforeSearch;
        public event EventHandler V3EV_SetWeakStrongList;

        protected DataTable dt;
		protected string strongList = "";
		protected string weakList = "";
		protected string extendList = "";
		protected bool forceAdvSearch = false;

		#region Accessors



		public EntityRenderer ItemRenderer
		{
			get { return itemRenderer; }
			set
			{
				itemRenderer = value;
				if( itemRenderer == null ) ddlRenderer = null;
				else ddlRenderer = new DropDownList4Select( itemRenderer );
			}
		}

		public DropDownList4Select DDLRenderer
		{
			get { return ddlRenderer; }
			set { ddlRenderer = value; }
		}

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
		/// Открывать диалог расширенного поиска при любом поиске в контроле
		/// </summary>
		public bool ForceAdvSearch
		{
			get { return forceAdvSearch; }
			set { forceAdvSearch = value; }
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
					if( dt.Rows.Count == 1 )
					{
						valueText = dataSource.GetName( dt.Rows[ 0 ] );
						if( TextBinder != null && !ReadOnly && !Page.IsPrintVersion && !textValueEdited ) TextBinder.Value = valueText;
					}
					else valueText = "#" + value;

					//TO DO: приводило к ошибке - при очистке контрола и его последующем заполнении тем же значением рендерился пустой текст
					//valueText4Value = value;
				}
				else if( valueText.Equals( "" ) && TextBinder != null ) //??????? Решение для динамических контролов со значениями текста из пререндера
					valueText = TextBinder.Value;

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
			set
			{
				detailsUrl = value;
			}
		}

        /// <summary>
        ///     Ширина детального окна
        /// </summary>
        public int DetailsWidth { get; set; }

        /// <summary>
        ///     Высота детального окна
        /// </summary>
        public int DetailsHeight { get; set; }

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


		/// <summary>
		/// Функция-диспетчер выозва серверных команд с клиента для Select контрола отправок
		/// </summary>
		/// <param name="name">имя серверной функции</param>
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
						OnChanged( new ChangedEventArgs( oldValue, atr ) );
					}
					break;
				case "RemoveItem":
					break;
				case "Refresh":
					Refresh( Page.ElCmd.GetAttribute( "arg2" ) );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		private void Refresh( string textValue )
		{
			if( TextBinder != null )
			{
				TextBinder.Value = textValue;
				searchText = "";
				cancelSearch = true;
				refreshRequered = true;

				if( nextControl != null ) ( (KescoControl) nextControl ).SetFocus();
			}
		}


		public override void V3_LoadState()
		{
			base.V3_LoadState();
			searchText = El.GetAttribute( "searchText" );
			valueText = El.GetAttribute( "text" );
			valueText4Value = El.GetAttribute( "vt4v" );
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
			string _detailsUrl = detailsUrl;


            if (this is Employee)
                DetailsIdParamName = "employeeId";

            dataSource.GetSettings( out detailsUrl, out advSearchUrl );


			if( detailsUrl == null ) detailsUrl = (_detailsUrl.Length==0)?string.Empty:_detailsUrl;
			else detailsUrl = detailsUrl.Trim();
			if( advSearchUrl == null ) advSearchUrl = string.Empty;
			else advSearchUrl = advSearchUrl.Trim();

			dataSourceSettings = true;
		}


		public bool OnNotFound( EventArgs e )
		{
			bool _ret = false;
			if( NotFound != null )
			{
				_ret = NotFound( this, e );
			}
			return _ret;
		}


		protected override void OnChanged( ChangedEventArgs e )
		{
			base.OnChanged( e );
			//valueText4Value=Value;
			valueText = "";
		}


		protected void OnTextChanged( ChangedEventArgs e )
		{
			if( TextBinder != null && TextValueEdited && TextBinder.Value.Equals( e.NewValue ) ) return;

			if( TextChanged != null ) TextChanged( this, e );
			if( cancelSearch )
			{
				refreshRequered = true;
				return;
			}

			searchText = e.NewValue;
			if( searchText.Equals( "" ) )
			{
				ChangedEventArgs e1 = new ChangedEventArgs( value, "" );
				value = e1.NewValue;
				OnChanged( e1 );
				Checked = false;
				//TODO: ScriptProblem
				//Page.ElCmd.SetAttribute("script","refresh();");
				return;
			}
			else if(!string.IsNullOrEmpty(AdvSearchUrl) && ForceAdvSearch )
			{
				AdvSearch("");
			}
			else SearchInternal();
		}


		protected virtual string CreateAdvSearchUrl()
		{
			return advSearchUrl + ( advSearchUrl.IndexOf( "?" ) > 0 ? "&" : "?" ) + "return=1&clid=" + clid + "&search=" + HttpUtility.UrlPathEncode( searchText );
		}


		protected virtual string CreateSearchUrl( string url )
		{
			if( url.Length == 0 )
			{
				url = CreateAdvSearchUrl();
				OnBeforeSearch();
                dataSource.SetSearchText(searchText);
                dataSource.SaveToUrl( ref url );
			}

			return url;
		}


		protected virtual void AdvSearch( string url )
		{
			if(string.IsNullOrEmpty(AdvSearchUrl) && string.IsNullOrEmpty(url) )
				throw new Exception( "Расширенный поиск не поддерживается" );

			Page.JS.Write( "document.cookie='DlgRez=0;domain={0};path=/';", Kesco.Lib.Web.Config.Settings.domain ); //сбрасываем DlgRez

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

			// получаем из returnValue
			//m = Regex.Match( Page.ElCmd.GetAttribute( "arg2" ), @"^\d+" );
			//if( m.Success ) v = m.Groups[ 0 ].Value;
			if (Page.ElCmd.GetAttribute( "arg2" ).Length > 0)
				v = Page.ElCmd.GetAttribute( "arg2" );
			else
			{
				// получаем из Cooklie
				HttpCookie dlgRez = Page.Request.Cookies[ "DlgRez" ];
				HttpCookie retVal = Page.Request.Cookies[ "RetVal" ];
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
				OnChanged( new ChangedEventArgs( oldValue, v ) );
			}

			// обновляем контрол полюбому
			RefreshRequired = true;
		}

        protected virtual void OnSetWeakStrongList()
        {
            if (V3EV_SetWeakStrongList != null)
                V3EV_SetWeakStrongList(this, new EventArgs());
        }

        protected virtual void OnBeforeSearch()
		{
			if( V3EV_BeforeSearch != null ) 
                V3EV_BeforeSearch( this, new EventArgs() );
		}


		private void FillDTByIds( string ids, bool clear )
		{
			if( clear ) dt = null;

			DataTable dt0;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( ids );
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


		protected virtual bool SearchData()
		{
			if( dt.Rows.Count == 1 && dataSource != null && SetSingleMatch() ) // перестал везде подставлять единственного
			{
				//если найдена только одна запись и условия поиска жесткие
				ChangedEventArgs e = new ChangedEventArgs( value, dataSource.GetID( dt.Rows[ 0 ] ) );
				value = e.NewValue;
				OnChanged( e );
				searchText = "";

				return false;
			}

			return true;
		}


		protected virtual void SearchInternal()
		{
			StringWriter w = new StringWriter();

            OnSetWeakStrongList();

            if ( strongList.Length > 0 ) FillDTByIds( strongList );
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
				bool isContinue = SearchData();

				if( !isContinue )
					return;
			}

			if( dt.Rows.Count == 0 && NotFound != null )
				if( OnNotFound( new EventArgs() ) )
					return;

			//if (dt.Rows.Count>=popupMaxRecords&&AdvSearchUrl.Length>0)
			//{
			//	AdvSearch("");
			//	return;
			//}
			int h = 0; //высота списка в пикселах
			RenderDropDownList( w, ref h );
			h = Math.Min( h, popupMaxHeight );

			string s = "<Div id=\"mainDiv\"  style=\"width:100%;height:" + h + "px;overflow:auto;\" >";
			Page.V3CS_ShowPopup( ID, s + w.ToString(), ID + "Tbl", popupMinWidth, h );

			Page.JS.Write( "event.returnValue=false;" );
		}


		public void TryFindSingleValue()
		{
			OnBeforeSearch();

			// Для поиска единственного соответствия сортировка в запросе не нужна
			dataSource.UseOrderBy( false );
			dt = dataSource.GetData( "", 2 );
			dataSource.UseOrderBy( true );
			if( ( lastCount = dt.Rows.Count ) == 1 )
			{
				ChangedEventArgs e = new ChangedEventArgs( value, dataSource.GetID( dt.Rows[ 0 ] ) );
				value = e.NewValue;
				OnChanged( e );
			}
		}


		protected virtual void Btn_OnClick()
		{
			if( El.GetAttribute( "text" ).Equals( searchText ) ) searchText = "";
			if(!string.IsNullOrEmpty(AdvSearchUrl) && ( ( Page.ClientInfo.ShiftKey && strongList.Length == 0 ) || ForceAdvSearch ) )
				AdvSearch( "" );
			else SearchInternal();
		}


		#region DropDownRendering

		protected virtual void RenderDropDownList( TextWriter w, ref int h )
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

			if (!string.IsNullOrEmpty(weakList) && string.IsNullOrEmpty(searchText)) RenderWeakWarning( w, ref h );
			else if( dt.Rows.Count >= popupMaxRecords ) RenderWarning( w, ref h );
			else if( dt.Rows.Count == 0 ) RenderNotFound( w, ref h );
			else if( dataSource != null && dataSource.HasEnabledNotFixedOptions() ) RenderWeakWarning( w, ref h );
			else if( dt.Rows.Count > 0 && dt.Rows.Count <= popupMaxRecords ) RenderAddButton( w, ref h );

			w.Write( "</Div>" );
		}


		protected virtual void RenderDropDownHeaderCells( TextWriter w, ref int h )
		{
			if( ddlRenderer != null ) ddlRenderer.RenderHeader( w, ref h );
			else dataSource.RenderHeader( w, ref h );
		}


		protected virtual void RenderDropDownItem( TextWriter w, DataRow row, ref int h )
		{
			h += 18;

			w.Write( "<tr popup_cmd=\"" );

			//Переделать
			w.Write( "el=getControlElement('{0}');el.setAttribute('value','{1}');el.setAttribute('text',{2});",
				ID, dataSource.GetID( row ), Page.AddJSArg( HttpUtility.HtmlEncode( dataSource.GetName( row ) ) ) );

			//string ElName=dataSource.GetName(row).Replace("\r\n"," ").Replace("\n"," ");

			w.Write( "document.popup.hide();doSrvCmd('V3EV_Control','" + ID + "','Changed','{0}','{1}', '{2}');", Value, dataSource.GetID( row ), Page.AddJSArg( HttpUtility.HtmlEncode( dataSource.GetName( row ) ) ) );
			//if(V3EV_ChangedIsHandled)
			//	w.Write("document.popup.hide();doSrvCmd('V3EV_Control','"+ID+"','Changed');");
			//else
			//{
			//	w.Write("document.popup.hide();select_refresh('{0}');",ID);
			//}

			w.Write( "\">" );

			RenderDropDownItemCells( w, row, ref h );

			w.Write( "</tr>" );
		}


		protected virtual void RenderDropDownItemCells( TextWriter w, DataRow row, ref int h )
		{
			if( ddlRenderer != null ) ddlRenderer.RenderItem( w, dataSource.GetID( row ), ref h );
			else dataSource.RenderCurrentItem( w, row, ref h );
		}


		protected void RenderAddButton( TextWriter w, ref int h )
		{
			h += 40;
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" cellspacing=""0"" cellpadding=""2"" width=""100%"" >" );

			RenderCreateEntityButton( w, ref h );
			w.Write( "</table>" );
		}


		protected virtual void RenderNotFound( TextWriter w, ref int h )
		{
			h += 70;
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" cellspacing=""0"" cellpadding=""2"" width=""100%"" >" );

			w.Write( "<tr><td colspan=2>" );
			w.Write( "Записей не найдено." );
			w.Write( "</td></tr>" );

			if(!string.IsNullOrEmpty(AdvSearchUrl) ) RenderAdvSearchButton( w );
			else
			{
				w.Write( "<tr><td colspan=2>" );
				w.Write( "Уточните запрос." );
				w.Write( "</td></tr>" );
			}
			RenderCreateEntityButton( w, ref h );
			w.Write( "</table>" );
		}


		protected virtual void RenderWarning( TextWriter w, ref int h )
		{
			if( StrongList.Length > 0 ) return;
			h += 70;
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" cellspacing=""0"" cellpadding=""2"" width=""100%"" >" );

			w.Write( "<tr><td colspan=2>" );
			w.Write( "Отображаются {0} записей, найдено больше!", popupMaxRecords );
			w.Write( "</td></tr>" );

			if(!string.IsNullOrEmpty(AdvSearchUrl) ) RenderAdvSearchButton( w );
			else
			{
				w.Write( "<tr><td colspan=2>" );
				w.Write( "Уточните запрос." );
				w.Write( "</td></tr>" );
			}

			w.Write( "</table>" );
		}


		protected virtual void RenderWeakWarning( TextWriter w, ref int h )
		{
			if (string.IsNullOrEmpty(AdvSearchUrl))
				return;
			h += 45;
			w.Write( @"<table style=""font-family:Arial;font-size:8pt;color:gray"" cellspacing=""0"" cellpadding=""2"" width=""100%"" >" );

			w.Write( "<tr><td colspan=2>" );
			w.Write( "<hr size=\"1\">" );
			w.Write( "</td></tr>" );

			RenderAdvSearchButton( w );
			w.Write( "</table>" );
		}


		protected virtual void RenderAdvSearchButton( TextWriter w )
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
			if( !preRendered ) OnPreRender( new EventArgs() );

			if( Page.IsPrintVersion )
			{
				RenderAdvIcons(w, false);
				RenderValueText( w );
				RenderMsg( w );
				RenderNtf( w );
			}
			else if( ReadOnly )
			{
				bool link = value.Length > 0 && DetailsUrl.Length > 0;

				RenderAdvIcons(w, false);
				if( link )
				{
					w.Write( "<A href=\"#\" onclick=\"" );
					RenderShowDetailsScript( w );
					w.Write( "return false;\" >" );
				}
				RenderValueText( w );
				if( link ) w.Write( "</A>" );
				RenderMsg( w );
				RenderNtf( w );
			}
			else
				RenderTable( w );
		}


		protected override void RenderRealTextValue( TextWriter w )
		{
			if( !TextValueEdited || TextBinder == null ) return;

			// Строковая переменная для того, чтобы дважды не лезть в свойство и не выполнять запрос
			string strValue = ValueText;
			if( TextBinder.Value.Equals( strValue ) ) return;
			w.Write( "<<{0}>>", strValue );
		}


		protected void RenderAdvIcons( TextWriter w, bool t)
		{
			if (AdvIconsCollection == null  || AdvIconsCollection.Count==0) return;
			string s="";
			
			foreach(string key in AdvIconsCollection.AllKeys)
				if (t) w.Write("<td><img src=\"\\styles\\{0}\" title=\"{1}\" border=\"0\"></td>",key, AdvIconsCollection.Get(key));
				else s += string.Format("<img src=\"\\styles\\{0}\" title=\"{1}\" border=\"0\"/>",key, AdvIconsCollection.Get(key));
		
			if (!t) w.Write("<nobr>{0}</nobr>", s) ;
			
		}

		protected override void RenderInputBlock( TextWriter w )
		{
			w.Write( "<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\">" );
			w.Write( "<tr>");

			RenderAdvIcons(w, true);
			

			w.Write("<td width=\"100%\">");
			RenderInput( w );
			w.Write( "</td><td>" );

			RenderButton( w );
			w.Write( "</td><td>" );
			RenderComButtons( w );

			w.Write( "</td></tr></table>" );
		}


		protected override void RenderInput( TextWriter w )
		{
			w.Write( "<INPUT id=\"{0}Inp\" type=\"text\" class=\"v3inp\" {2} tabIndex={1}", ID, TabIndex, ( TextBinder != null && TextValueEdited ? "textEditable='" + TextBinder.Value + "'" : "" ) );

			RenderInputStyle( w );

			//value text
			w.Write( " value=\"" );
			RenderValueText( w );
			w.Write( "\"" );

			RenderInputDisabledOrHandlers( w );
			w.Write( "/>" );
		}


		protected override void RenderInputHandlers( TextWriter w )
		{
			w.Write( " onpropertychange=\"select_onpropertychanged('{0}');\"", ID );
			w.Write( " onbeforedeactivate=\"select_onbeforedeactivate('{0}');\"", ID );
			w.Write( " onkeydown=\"select_onkeydown('{0}');\"", ID );
			if( TextBinder != null && TextValueEdited ) w.Write( " ondblclick=\"select_ondblclick('{0}');\"", ID );
		}


		protected virtual void RenderComButtons( TextWriter w )
		{
		}


		protected void RenderButton( TextWriter w )
		{
			bool link = value.Length > 0 && DetailsUrl.Length > 0;

			if( link )
			{
				w.Write( "<INPUT id=\"{0}BtnDetails\" tabIndex={1} type=\"button\"", ID, TabIndex );

				//details
				w.Write( " style=\"background:url(/styles/detail.gif) buttonface no-repeat center center;width:20px;height:17px;\"" );
				w.Write( " onclick=\"" );
				RenderShowDetailsScript( w );
				w.Write( "return false;\"" );

				w.Write( ">" );
			}

			//search
			w.Write( "<INPUT id=\"{0}Btn\" type=\"button\" tabIndex={1}", ID, TabIndex );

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
			
			if( itemRenderer != null )
			{
				itemRenderer.SetLinkBanned( true ); //блокируем ссылки в Popup
				itemRenderer.Render( w, Value );
			}
			else
			{
				// Строковая переменная для того, чтобы дважды не лезть в свойство и не выполнять запрос
				string strValue = ValueText;

				//old
				if( TextBinder != null && ( ReadOnly || Page.IsPrintVersion || TextValueEdited ) )
					w.Write( HttpUtility.HtmlEncode( TextBinder.Value ) );
				else if( value.Length > 0 ) w.Write( HttpUtility.HtmlEncode( strValue ) );

				//if (TextBinder !=null && ValueText.Length>0 && !TextBinder.Value.Equals(ValueText))
				//	Ntf.Add("Сохранённый текст отличается от текущего значения");

				if( TextBinder != null && !TextValueEdited && ( ReadOnly || Page.IsPrintVersion ) && !TextBinder.Value.Equals( strValue ) )
					Ntf.Add( "Сохранённое значение отличается от текущего -->" + strValue );

			}
		}


		protected virtual void RenderShowDetailsScript( TextWriter w )
		{
            w.Write("Kesco.windowOpen('{0}{1}{2}={3}','d{3}');",
                         DetailsUrl,
                         (DetailsUrl != null && DetailsUrl.IndexOf("?") > 0) ? "&" : "?",
                         DetailsIdParamName,
                         value);
        }


		protected void RenderItems( TextWriter w )
		{
			foreach( Item item in items )
			{
				w.Write( item.name );
				w.Write( "<BR>" );
			}
		}

		#endregion
	}


	public class SelectTextBox : Select
	{
		protected override void RenderValueText( TextWriter w )
		{
			if( base.ItemRenderer != null )
			{
				ItemRenderer.SetLinkBanned( true ); //блокируем ссылки в Popup
				ItemRenderer.Render( w, Value );
			}
			else
			{
				w.Write( HttpUtility.HtmlEncode( ValueText ) );
			}
		}


		public override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute( "searchText", searchText );
			El.SetAttribute( "text", ValueText );
			El.SetAttribute( "vt4v", valueText4Value );
		}


		public new string ValueText
		{
			get
			{
				//if(Value.Length==0) return "";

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

	}
}