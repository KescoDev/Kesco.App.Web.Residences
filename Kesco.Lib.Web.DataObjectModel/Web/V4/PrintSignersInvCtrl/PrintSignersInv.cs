using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using String = System.String;
using Unit = System.Web.UI.WebControls.Unit;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	public class PrintSignersInv : Control, ICliendCommandProcessor
	{
		#region HTML TAGS

		private const string listenerTag = "[LISTENER]";

		private const string idTag = "[CID]";
		private const string lHeader = "[L_HEADER]";
		private const string tImgPost = "[T_IMG_POST]";
		private const string tImgClear = "[T_IMG_CLEAR]";

		private const string ttlFIO = "[TITLE_FIO]";
		private const string ttlPOST = "[TITLE_POST]";

		private const string ttlRus = "[TITLE_RUS]";
		private const string ttlLat = "[TITLE_LAT]";

		private const string linkDel1Tag = "[LINK_DEL1]";
		private const string linkDel2Tag = "[LINK_DEL2]";

		private const string linkChoose1Tag = "[LINK_CHOOSE1]";
		private const string linkChoose2Tag = "[LINK_CHOOSE2]";

		private const string personSign1LabelTag = "[L_SIGN1]";
		private const string personSign1Tag = "[C_SIGN1_SEL]";
		private const string personSign1FIOTag = "[C_SIGN1_FIO_TXT]";
		private const string personSign1POSTTag = "[C_SIGN1_POST_TXT]";
		private const string personSign1FIOLatTag = "[C_SIGN1_FIOLAT_TXT]";
		private const string personSign1POSTLatTag = "[C_SIGN1_POSTLAT_TXT]";

		private const string personSign2LabelTag = "[L_SIGN2]";
		private const string personSign2Tag = "[C_SIGN2_SEL]";
		private const string personSign2FIOTag = "[C_SIGN2_FIO_TXT]";
		private const string personSign2POSTTag = "[C_SIGN2_POST_TXT]";
		private const string personSign2FIOLatTag = "[C_SIGN2_FIOLAT_TXT]";
		private const string personSign2POSTLatTag = "[C_SIGN2_POSTLAT_TXT]";

		#endregion

		#region Protected

		protected int listenerPos;
		protected V3.Page page = null;
		protected string _dateWork = "";
		protected string _lSign1 = "";
		protected string _lSign2 = "";

		protected string _person1Company = "";
		protected string _person2Company = "";

		protected int _person1SignAuthority = 0;
		protected int _person2SignAuthority = 0;

		protected bool editable = true;
		protected bool person2Visible = false;

		#endregion

		#region Private

		private V3.Person personSign1;
		private V3.Person personSign2;

		private V3.String personSign1_FIO;
		private V3.String personSign1_POST;
		private V3.String personSign1_FIOLat;
		private V3.String personSign1_POSTLat;

		private V3.String personSign2_FIO;
		private V3.String personSign2_POST;
		private V3.String personSign2_FIOLat;
		private V3.String personSign2_POSTLat;

        private ResourceManager resx = new ResourceManager("Kesco.Lib.Web.DataObjectModel.Web.V4.PrintSignersInvCtrl.Resources.ResContainer", Assembly.GetExecutingAssembly());

		#endregion

		#region Public

		new public V3.Page Page
		{
			get
			{
				if( page == null ) page = (V3.Page) HttpContext.Current.Handler;
				return page;
			}
		}


		/// <summary>
		/// Рабочая дата для определения диапазона карточки работника и срока действия должностей
		/// </summary>
		public string DateWork
		{
			get { return _dateWork.Length > 0 ? _dateWork :  Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( DateTime.Today ); }
			set { _dateWork = value; }
		}

		#region Label Sign

		/// <summary>
		/// Надпись возле первого подписанта
		/// </summary>
		public string LabelSign1
		{
			get { return _lSign1 + ":"; }
			set { _lSign1 = value; }
		}

		/// <summary>
		/// Надпись возле второго подписанта
		/// </summary>
		public string LabelSign2
		{
			get { return _lSign2 + ":"; }
			set { _lSign2 = value; }
		}

		#endregion

		#region Person Company

		/// <summary>
		/// Компания работодатель первого подписанта
		/// </summary>
		public string Person1Company
		{
			get { return _person1Company; }
			set { _person1Company = value; }
		}

		/// <summary>
		/// Компания работодатель второго подписанта
		/// </summary>
		public string Person2Company
		{
			get { return _person2Company; }
			set { _person2Company = value; }
		}

		#endregion

		#region Sign Authority

		/// <summary>
		/// Право подписи первого подписанта [0;1;2]
		/// </summary>
		public int Person1SignAuthority
		{
			get { return _person1SignAuthority; }
			set { _person1SignAuthority = value; }
		}

		/// <summary>
		/// Право подписи второго подписанта [0;1;2]
		/// </summary>
		public int Person2SignAuthority
		{
			get { return _person2SignAuthority; }
			set { _person2SignAuthority = value; }
		}

		#endregion

		#region Editable and Visible

		/// <summary>
		/// Возможность редактирования
		/// </summary>
		public bool Editable
		{
			get { return editable; }
			set { editable = value; }
		}


		/// <summary>
		/// Скрывать первого подписанта и группу, если не указан ни один подписант. Работает только для нередактируемого режима
		/// </summary>
		public void PersonsVisible()
		{
			if( Editable ) return;
			bool visible = true;
			if( ( personSign1_FIO.Value.Length + personSign1_FIOLat.Value.Length + PersonSign1POST.Value.Length + PersonSign1POSTLat.Value.Length +
					personSign2_FIO.Value.Length + personSign2_FIOLat.Value.Length + PersonSign2POST.Value.Length + PersonSign2POSTLat.Value.Length ) == 0 ) visible = false;
			page.JS.Write( "if (document.all('{0}')) document.all('{0}').style.display='{1}';", ID, ( visible ? "block" : "none" ) );
		}


		/// <summary>
		/// Отображать второго подписанта
		/// </summary>
		public void Person2Visible( bool visible )
		{
			person2Visible = visible;
			if( !Editable && ( personSign2_FIO.Value.Length + personSign2_FIOLat.Value.Length + PersonSign2POST.Value.Length + PersonSign2POSTLat.Value.Length ) == 0 ) person2Visible = false;
			page.JS.Write( "if (document.all('tr{0}2')) document.all('tr{0}2').style.display='{1}';", ID, ( person2Visible ? "block" : "none" ) );
		}

		#endregion

		/// <summary>
		/// Инициализация элементов, связанных с должностями: чемоданы, доступность англ. должности для редактирования
		/// </summary>
		public void InitPostElements()
		{
			if( personSign1_POSTLat.Value.Length == 0 )
				personSign1_POSTLat.ReadOnly = true;

			if( personSign2_POSTLat.Value.Length == 0 )
				personSign2_POSTLat.ReadOnly = true;

			if( personSign1_FIO.Value.Length + personSign1_FIOLat.Value.Length + PersonSign1POST.Value.Length + PersonSign1POSTLat.Value.Length > 0 )
			{
				ShowHideControlElement( "spPerson", 1, false );
				ShowHideControlElement( "spDelete", 1, true );
			}
			else
			{
				ShowHideControlElement( "spPerson", 1, true );
				ShowHideControlElement( "spDelete", 1, false );
			}

			if( personSign2_FIO.Value.Length + personSign2_FIOLat.Value.Length + PersonSign2POST.Value.Length + PersonSign2POSTLat.Value.Length > 0 )
			{
				ShowHideControlElement( "spPerson", 2, false );
				ShowHideControlElement( "spDelete", 2, true );
			}
			else
			{
				ShowHideControlElement( "spPerson", 2, true );
				ShowHideControlElement( "spDelete", 2, false );
			}
		}

		#endregion

		#region Control accessors

		public V3.Person PersonSign1
		{
			get { return personSign1; }
		}

		public V3.Person PersonSign2
		{
			get { return personSign2; }
		}

		public V3.String PersonSign1FIO
		{
			get { return personSign1_FIO; }
		}

		public V3.String PersonSign2FIO
		{
			get { return personSign2_FIO; }
		}

		public V3.String PersonSign1FIOLat
		{
			get { return personSign1_FIOLat; }
		}

		public V3.String PersonSign2FIOLat
		{
			get { return personSign2_FIOLat; }
		}

		public V3.String PersonSign1POST
		{
			get { return personSign1_POST; }
		}

		public V3.String PersonSign2POST
		{
			get { return personSign2_POST; }
		}

		public V3.String PersonSign1POSTLat
		{
			get { return personSign1_POSTLat; }
		}

		public V3.String PersonSign2POSTLat
		{
			get { return personSign2_POSTLat; }
		}

		#endregion

		#region Override

		protected override void Render( HtmlTextWriter output )
		{
			Assembly currentAsm = Assembly.GetExecutingAssembly();
            StreamReader reader = new StreamReader(currentAsm.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.V4.PrintSignersInvCtrl.Resources.PrintSignersInv.htm"));
			System.String sourceContent = reader.ReadToEnd();

			sourceContent = sourceContent.Replace( idTag, ID );

			sourceContent = sourceContent.Replace( lHeader, resx.GetString( "lHeader" ) );
			sourceContent = sourceContent.Replace( tImgPost, resx.GetString( "tImgPost" ) );
			sourceContent = sourceContent.Replace( tImgClear, resx.GetString( "tImgClear" ) );

			sourceContent = sourceContent.Replace( ttlFIO, resx.GetString( "ttlFIO" ) );
			sourceContent = sourceContent.Replace( ttlPOST, resx.GetString( "ttlPOST" ) );
			sourceContent = sourceContent.Replace( ttlRus, resx.GetString( "ttlRus" ) );
			sourceContent = sourceContent.Replace( ttlLat, resx.GetString( "ttlLat" ) );

			sourceContent = sourceContent.Replace( personSign1LabelTag, LabelSign1 );
			sourceContent = sourceContent.Replace( personSign2LabelTag, LabelSign2 );

			string linkDel = @"<a href=""#"" onclick=""doSrvCmd('Listener', '[LISTENER]', 'Clear{0}');return false;""><img src='/styles/delete.gif' border=0></a>";

			sourceContent = sourceContent.Replace( linkDel1Tag, ( Editable ) ? String.Format( linkDel, "1" ) : "" );
			sourceContent = sourceContent.Replace( linkDel2Tag, ( Editable ) ? String.Format( linkDel, "2" ) : "" );

			string linkChoose = @"<a href=""#"" onclick=""doSrvCmd('Listener', '[LISTENER]', 'ChoosePost{0}');return false;""><img src='/styles/Portofolio.gif' border=0></a>";

			sourceContent = sourceContent.Replace( linkChoose1Tag, ( Editable ) ? String.Format( linkChoose, "1" ) : "" );
			sourceContent = sourceContent.Replace( linkChoose2Tag, ( Editable ) ? String.Format( linkChoose, "2" ) : "" );

			TextWriter wt = new StringWriter();
			HtmlTextWriter wh = new HtmlTextWriter( wt );
			string selCtrlContent = "";

			#region Select Control

			if( Editable )
			{
				personSign1.Render( wh );
				selCtrlContent = wt.ToString();
			}
			sourceContent = sourceContent.Replace( personSign1Tag, selCtrlContent );

			selCtrlContent = "";
			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			if( Editable && person2Visible )
			{
				personSign2.Render( wh );
				selCtrlContent = wt.ToString();
			}
			sourceContent = sourceContent.Replace( personSign2Tag, selCtrlContent );

			#endregion

			#region Text control

			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			personSign1_FIO.Render( wh );
			sourceContent = sourceContent.Replace( personSign1FIOTag, wt.ToString() );

			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			personSign1_FIOLat.Render( wh );
			sourceContent = sourceContent.Replace( personSign1FIOLatTag, wt.ToString() );

			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			personSign1_POST.Render( wh );
			sourceContent = sourceContent.Replace( personSign1POSTTag, wt.ToString() );

			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			if( !Editable ) personSign1_POSTLat.ReadOnly = true;
			personSign1_POSTLat.Render( wh );
			sourceContent = sourceContent.Replace( personSign1POSTLatTag, wt.ToString() );

			string txtCtrlContent = "";

			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			if( person2Visible )
			{
				personSign2_FIO.Render( wh );
				txtCtrlContent = wt.ToString();
			}
			sourceContent = sourceContent.Replace( personSign2FIOTag, txtCtrlContent );

			txtCtrlContent = "";
			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			if( person2Visible )
			{
				personSign2_FIOLat.Render( wh );
				txtCtrlContent = wt.ToString();
			}
			sourceContent = sourceContent.Replace( personSign2FIOLatTag, txtCtrlContent );

			txtCtrlContent = "";
			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			if( person2Visible )
			{
				personSign2_POST.Render( wh );
				txtCtrlContent = wt.ToString();
			}
			sourceContent = sourceContent.Replace( personSign2POSTTag, txtCtrlContent );

			txtCtrlContent = "";
			wt = new StringWriter();
			wh = new HtmlTextWriter( wt );
			if( person2Visible )
			{
				if( !Editable ) personSign2_POSTLat.ReadOnly = true;
				personSign2_POSTLat.Render( wh );
				txtCtrlContent = wt.ToString();
			}
			sourceContent = sourceContent.Replace( personSign2POSTLatTag, txtCtrlContent );

			#endregion

			sourceContent = sourceContent.Replace( listenerTag, listenerPos.ToString() );

			sourceContent = sourceContent.Replace( "\n", "" ).Replace( "\r", "" ).Replace( "\t", "" );

			output.Write( sourceContent );
		}


		protected override void OnInit( EventArgs e )
		{
			if( !Page.listeners.Contains( this ) ) Page.listeners.Add( this );
			listenerPos = Page.listeners.IndexOf( this );

			base.OnInit( e );

			#region Signer 1

			personSign1 = new V3.Person();
			personSign1.Page = page;
			personSign1.Width = new Unit( "150px" );
			personSign1.ID = "personSign1" + ID;
			personSign1.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			personSign1.DataSource.Type.Enabled = personSign1.DataSource.Type.Fixed = true;
			personSign1.DataSource.Link.Sign = V2.Persons.PersonSignRights.First;
			personSign1.DataSource.Link.Enabled = true;
			Page.v3Controls.Add( personSign1.ID, personSign1 );
			personSign1.V3EV_Changed += new ChangedEventHandler( personSign1_V3EV_Changed );

			personSign1_FIO = new V3.String();
			personSign1_FIO.Page = page;
			personSign1_FIO.ReadOnly = true;
			personSign1_FIO.ID = "personSign1_FIO" + ID;
			Page.v3Controls.Add( personSign1_FIO.ID, personSign1_FIO );

			personSign1_FIOLat = new V3.String();
			personSign1_FIOLat.Page = page;
			personSign1_FIOLat.ReadOnly = true;
			personSign1_FIOLat.ID = "personSign1_FIOLat" + ID;
			Page.v3Controls.Add( personSign1_FIOLat.ID, personSign1_FIOLat );

			personSign1_POST = new V3.String();
			personSign1_POST.Page = page;
			personSign1_POST.ReadOnly = true;
			personSign1_POST.ID = "personSign1_POST" + ID;
			Page.v3Controls.Add( personSign1_POST.ID, personSign1_POST );

			personSign1_POSTLat = new V3.String();
			personSign1_POSTLat.Page = page;
			personSign1_POSTLat.Width = new Unit( "100%" );
			personSign1_POSTLat.ID = "personSign1_POSTLat" + ID;
			personSign1_POSTLat.V3EV_Changed += new ChangedEventHandler( personSign_POSTLat_V3EV_Changed );
			Page.v3Controls.Add( personSign1_POSTLat.ID, personSign1_POSTLat );

			#endregion

			#region Signer 2

			personSign2 = new V3.Person();
			personSign2.Page = page;
			personSign2.Width = new Unit( "150px" );
			personSign2.ID = "personSign2" + ID;
			personSign2.DataSource.Type.Value = V2.Persons.PersonTypes.NP;
			personSign2.DataSource.Type.Enabled = personSign1.DataSource.Type.Fixed = true;
			personSign2.DataSource.Link.Sign = V2.Persons.PersonSignRights.Second;
			personSign2.DataSource.Link.Enabled = true;
			Page.v3Controls.Add( personSign2.ID, personSign2 );
			personSign2.V3EV_Changed += new ChangedEventHandler( personSign2_V3EV_Changed );

			personSign2_FIO = new V3.String();
			personSign2_FIO.Page = page;
			personSign2_FIO.ReadOnly = true;
			personSign2_FIO.ID = "personSign2_FIO" + ID;
			Page.v3Controls.Add( personSign2_FIO.ID, personSign2_FIO );

			personSign2_FIOLat = new V3.String();
			personSign2_FIOLat.Page = page;
			personSign2_FIOLat.ReadOnly = true;
			personSign2_FIOLat.ID = "personSign2_FIOLat" + ID;
			Page.v3Controls.Add( personSign2_FIOLat.ID, personSign2_FIOLat );

			personSign2_POST = new V3.String();
			personSign2_POST.Page = page;
			personSign2_POST.ReadOnly = true;
			personSign2_POST.ID = "personSign2_POST" + ID;
			Page.v3Controls.Add( personSign2_POST.ID, personSign2_POST );

			personSign2_POSTLat = new V3.String();
			personSign2_POSTLat.Page = page;
			personSign2_POSTLat.Width = new Unit( "100%" );
			personSign2_POSTLat.ID = "personSign2_POSTLat" + ID;
			personSign2_POSTLat.V3EV_Changed += new ChangedEventHandler( personSign_POSTLat_V3EV_Changed );
			Page.v3Controls.Add( personSign2_POSTLat.ID, personSign2_POSTLat );

			#endregion

			personSign1.NextControl = personSign2;
		}


		public void ProcessClientCommand( string name )
		{
			XmlElement el = Page.ElCmd;

			switch( name )
			{
				case "ChoosePost1":
					if( personSign1.Value.Length == 0 ) ShowErrAlert( resx.GetString( "msgErrEmptyEml" ) );
					else V4CS_RefreshPosts( 1, personSign1.Value, Person1Company, Person1SignAuthority );
					break;
				case "ChoosePost2":
					if( personSign2.Value.Length == 0 ) ShowErrAlert( resx.GetString( "msgErrEmptyEml" ) );
					else V4CS_RefreshPosts( 2, personSign2.Value, Person2Company, Person2SignAuthority );
					break;
				case "Clear1":
					Clear( 1 );
					break;
				case "Clear2":
					Clear( 2 );
					break;
				case "ReturnPost":
					SetChoosingPost( el.GetAttribute( "arg2" ), el.GetAttribute( "arg3" ) );
					break;
			}
		}

		#endregion

		#region Handlers

		private void personSign1_V3EV_Changed( KescoControl sender, ChangedEventArgs e )
		{
			if( e.OldValue.Equals( e.NewValue ) ) return;
			personSign1_FIO.Value = "";
			personSign1_FIOLat.Value = "";
			personSign1_POST.Value = "";
			personSign1_POSTLat.Value = "";
			if( e.NewValue.Length == 0 )
			{
				ShowHideControlElement( "spPerson", 1, true );
				personSign1_POSTLat.ReadOnly = true;
				personSign1_POSTLat.RefreshRequired = true;
				ShowHideControlElement( "spDelete", 1, false );
				return;
			}
			else
			{
				ShowHideControlElement( "spPerson", 1, false );
				personSign1_POSTLat.ReadOnly = false;
				personSign1_POSTLat.RefreshRequired = true;
				ShowHideControlElement( "spDelete", 1, true );
			}

			V2.Person p = new V2.Person( e.NewValue );
			if( p.Unavailable ) return;
			V2.Person.CardN crd = (V2.Person.CardN) p.GetCard( DateWork );
			if( crd == null )
				personSign1_FIO.Value = p._Name;
			else
			{
				personSign1_FIO.Value = crd._IofRus;
				personSign1_FIOLat.Value = crd._IFLat;
			}

			if( Person1Company.Length > 0 )
			{
				int postsCount = p.PersonNP_GetPostsNumber( Person1Company, DateWork, Person1SignAuthority );

				// Чемодан выводится только если должностей больше 1
				if( postsCount > 1 )
				{
					ShowHideControlElement( "spChoose", 1, true );
					personSign1_POSTLat.ReadOnly = true;
				}
				else if( postsCount == 1 )
				{
					personSign1_POST.Value = p.PersonNP_GetPostImenPadeg( Person1Company, DateWork, Person1SignAuthority );
					personSign1_POSTLat.ReadOnly = false;
				}
				else
					personSign1_POSTLat.ReadOnly = true;

				personSign1_POSTLat.RefreshRequired = true;
			}
		}


		private void personSign2_V3EV_Changed( KescoControl sender, ChangedEventArgs e )
		{
			if( e.OldValue.Equals( e.NewValue ) ) return;
			personSign2_FIO.Value = "";
			personSign2_FIOLat.Value = "";
			personSign2_POST.Value = "";
			personSign2_POSTLat.Value = "";
			if( e.NewValue.Length == 0 )
			{
				ShowHideControlElement( "spPerson", 2, true );
				personSign2_POSTLat.ReadOnly = true;
				personSign2_POSTLat.RefreshRequired = true;
				ShowHideControlElement( "spDelete", 2, false );
				return;
			}
			else
			{
				ShowHideControlElement( "spPerson", 2, false );
				personSign2_POSTLat.ReadOnly = false;
				personSign2_POSTLat.RefreshRequired = true;
				ShowHideControlElement( "spDelete", 2, true );
			}

			V2.Person p = new V2.Person( e.NewValue );
			if( p.Unavailable ) return;
			V2.Person.CardN crd = (V2.Person.CardN) p.GetCard( DateWork );
			if( crd == null )
				personSign2_FIO.Value = p._Name;
			else
			{
				personSign2_FIO.Value = crd._IofRus;
				personSign2_FIOLat.Value = crd._IFLat;
			}

			if( Person2Company.Length > 0 )
			{
				int postsCount = p.PersonNP_GetPostsNumber( Person2Company, DateWork, Person2SignAuthority );

				// Чемодан выводится только если должностей больше 1
				if( postsCount > 1 )
				{
					ShowHideControlElement( "spChoose", 2, true );
					personSign2_POSTLat.ReadOnly = true;
				}
				else if( postsCount == 1 )
				{
					personSign2_POST.Value = p.PersonNP_GetPostImenPadeg( Person2Company, DateWork, Person2SignAuthority );
					personSign2_POSTLat.ReadOnly = false;
				}
				else
					personSign2_POSTLat.ReadOnly = true;

				personSign2_POSTLat.RefreshRequired = true;
			}
		}


		private void personSign_POSTLat_V3EV_Changed( KescoControl sender, ChangedEventArgs e )
		{
			if( Regex.IsMatch( sender.Value, "[А-Я]", RegexOptions.IgnoreCase ) )
			{
				sender.Value = e.OldValue;
				ShowErrAlert( resx.GetString( "msgErrOnlyEnglish" ) );
				sender.SetFocus();
			}
		}

		#endregion

		#region Render

		private void V4CS_RefreshPosts( int inx, string eml, string p, int param )
		{
			if( p.Length == 0 )
			{
				ShowErrAlert( resx.GetString( "msgErrEmptyCompany" ) );
				return;
			}
			DataView dv = GetPostsFromDB( eml, p, param );
			if( dv.Count == 0 )
			{
				ShowErrAlert( resx.GetString( "msgErrNoPost" ) );
				return;
			}

			System.IO.StringWriter w = new System.IO.StringWriter();

			RenderPosts( w, inx, dv );
			page.JS.Write( "if (document.all('divChoosePost{0}')) document.all('divChoosePost{0}').innerHTML={1};", ID, page.AddJSArg( w.ToString() ) );
			page.JS.Write( "posts_show_center_block();" );
		}


		private void RenderPosts( System.IO.TextWriter w, int inx, DataView dv )
		{
			w.Write( "<table width='100%' class='grid8'>" );
			w.Write( "<tr class='gridHeader'>" );
			w.Write( "<td width='20px'>" );
			w.Write( "&nbsp;" );
			w.Write( "</td>" );
			w.Write( "<td noWrap width='100%'>" );
			w.Write( resx.GetString( "divPostHeader" ) );
			w.Write( "</td>" );
			w.Write( "<td width='20px'>" );
			w.Write( "<a href='#' onclick='posts_unshow_center_block();' title='{0}'><img src='/styles/cancel.gif' border=0></a>", resx.GetString( "tImgCancel" ) );
			w.Write( "</td>" );
			w.Write( "</tr>" );
			for( int i = 0; i < dv.Count; i++ )
			{
				w.Write( "<tr>" );
				w.Write( "<td width='20px'>" );
				w.Write( @"<a href='#' onclick=""doSrvCmd('Listener','{0}','{1}','{2}','{3}');"" title='{4}'><img src='/styles/backtolist.gif' border=0></a>",
					new object[]
					{
						listenerPos,
						"ReturnPost",
						inx,
						dv[ i ][ "Должность" ],
						resx.GetString( "tImgChoose" )
					} );
				w.Write( "</td>" );
				w.Write( "<td width='100%' colspan=2>" );
				w.Write( dv[ i ][ "Должность" ].ToString() + " " + dv[ i ][ "Диапазон" ].ToString() );
				w.Write( "</td>" );
				w.Write( "</tr>" );
			}
			w.Write( "</table>" );
		}

		#endregion

		#region Choose post

		private DataView GetPostsFromDB( string eml, string p, int param )
		{
			DataTable dt = new DataTable( "POSTS" );
			SqlCommand cmd = new SqlCommand( String.Format(@"
SELECT Описание Должность, '' Диапазон, До
FROM vwСвязиЛиц (nolock)
WHERE КодТипаСвязиЛиц=1 AND Описание <> ''
	AND КодЛицаРодителя=@JP
	AND КодЛицаПотомка=@NP
	AND От <= @Date AND До>@Date
	AND (Параметр=@Param OR 0=@Param)" ) );
			cmd.Parameters.Add( "@JP", p );
			cmd.Parameters.Add( "@NP", eml );
			cmd.Parameters.Add( "@Date",  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( DateWork ) );
			cmd.Parameters.Add( "@Param", param );
			Env.Persons.Find( cmd, dt );

			DataView dv = new DataView();
			dv.Table = dt;
			dv.Sort = "До, Должность";

			return dv;
		}


		private void SetChoosingPost( string inx, string post )
		{
			switch( inx )
			{
				case "1":
					personSign1_POST.Value = post;
					personSign1_POSTLat.ReadOnly = false;
					personSign1_POSTLat.RefreshRequired = true;
					break;
				case "2":
					personSign2_POST.Value = post;
					personSign2_POSTLat.ReadOnly = false;
					personSign2_POSTLat.RefreshRequired = true;
					break;
			}

			page.JS.Write( "posts_unshow_center_block();" );
		}


		private void Clear( int inx )
		{
			switch( inx )
			{
				case 1:
					personSign1.Value = personSign1_FIO.Value = personSign1_FIOLat.Value = personSign1_POST.Value = personSign1_POSTLat.Value = "";
					ShowHideControlElement( "spPerson", 1, true );
					ShowHideControlElement( "spChoose", 1, false );
					personSign1_POSTLat.ReadOnly = true;
					personSign1_POSTLat.RefreshRequired = true;
					ShowHideControlElement( "spDelete", 1, false );
					break;
				case 2:
					personSign2.Value = personSign2_FIO.Value = personSign2_FIOLat.Value = personSign2_POST.Value = personSign2_POSTLat.Value = "";
					ShowHideControlElement( "spPerson", 2, true );
					ShowHideControlElement( "spChoose", 2, false );
					personSign2_POSTLat.ReadOnly = true;
					personSign2_POSTLat.RefreshRequired = true;
					ShowHideControlElement( "spDelete", 2, false );
					break;
			}
		}


		/// <summary>
		/// Рендеринг скрипта, скрывающего/выводящего элемент контрола выбора подписантов
		/// </summary>
		/// <param name="elementId">часть Id элемента</param>
		/// <param name="index">индекс подписанта</param>
		/// <param name="show">true = отобразить; false = скрыть.</param>
		private void ShowHideControlElement( string elementId, int index, bool show )
		{
			string id = elementId + index + ID;
			string display = "";
			switch( index )
			{
				case 1:
					display = show ? "block" : "none";
					break;
				case 2:
					display = show && person2Visible ? "block" : "none";
					break;
			}

			page.JS.Write( "if (document.all('{0}')) document.all('{0}').style.display='{1}';", id, display );
		}

		#endregion

		private void ShowErrAlert( string msg )
		{
			page.V3CS_Alert( msg );
		}

	}
}