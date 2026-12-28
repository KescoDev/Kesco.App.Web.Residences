using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DataObjectModel.Web.Handlers;
using Kesco.Lib.Web.DataObjectModel.Web.V4;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Entities;
using System.Reflection;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	[Flags]
	public enum PageFlags
	{
		None = 0,
		V3EV_Closing = 0x1
	}


	public delegate void RenderDelegate( TextWriter w );


	/// <summary>
	/// Базовый класс для всех web форм
	/// - серверные вызововы:
	/// 	сохранение/восстановление состояния формы,
	/// 	обработка клиентских вызовов (функция doSrvCmd),
	/// 	потоки скрипта и аргументы (блоки html и т.п.) для реакции на клиенте на doSrvCmd
	/// 		(два для операций с разными уровнями приоритета),
	/// 	скрипт на клиенте выполняется в блоке, try catch, ошибки регистрируются на сервере;
	///
	/// - инфраструктуру для контролов;
	///
	/// - взаимодействие с модальными формами (для редактирования позиций);
	///
	/// - локализацию формы:
	/// 	при вызове устанавливаются (пока по параметру culture из QueryString, потом предполагается брать из базы)
	/// 	Thread.CultureInfo и Thread.CultureUIInfo;
	///
	/// V3_ProcessClientRequest:
	/// 	V3_LoadState,
	/// 	V3_ProcessClientCommand,
	/// 	V3_SaveState;
	/// </summary>

	// TODO: реализация модальных окон в виде DIV (нет проблем с открытием и делением сессии)
	public class Page : System.Web.UI.Page
	{
		private static StyleBuilder globalStyles;
		private StyleBuilder styles = null;

        public const string _MSG_TRIGGER_ROLLBACK_RU = "Транзакция завершилась в триггере. Выполнение пакета прервано.";
        public const string _MSG_TRIGGER_ROLLBACK_EN = "The transaction ended in the trigger. The batch has been aborted.";

		public static StyleBuilder GlobalStyles
		{
			get { return globalStyles; }
		}

		public StyleBuilder Styles
		{
			get
			{
				if( styles == null ) styles = globalStyles.Clone();
				return styles;
			}
		}

		public bool IsRusLocal
		{
			get { return culture.Equals( "ru" ); }
		}

		public bool IsEstLocal
		{
			get { return culture.Equals( "et" ); }
		}

		public bool CheckPhoneDevice
		{
			get { return checkPhoneDevice; }
			set { checkPhoneDevice = value; }
		}

		public bool ClientAvaliblePhoneDevices
		{
			get { return clientAvaliblePhoneDevices; }
		}

		public static ResourceManager rc4Page = new ResourceManager( typeof( Page ) );

		protected Thread th;

		/// <summary>
		/// текущая локализация клиента, должна браться из БД
		/// </summary>
		protected string culture = "ru";

		/// <summary>
		/// для форм со списками, "1" означает, что надо добавить кнопку возврата значения
		/// </summary>
		protected string _return = "";

		/// <summary>
		/// предполагается что, если true идет обработка doSrvCmd
		/// </summary>
		protected bool postRequest;

		/// <summary>
		/// url страницы со справкой для пользователей формы.
		/// Надо делать так, что-бы справка генерировалась автоматически. Инициализируется до генерации кнопки.
		/// </summary>
		protected string helpUrl = null;

		/// <summary>
		/// рендерить скрипты на проверку наличия (IP)телефонов на рабочем месте
		/// </summary>
		private bool checkPhoneDevice = false;

		/// <summary>
		/// на клиентском месте есть доступные телефоны
		/// </summary>
		private bool clientAvaliblePhoneDevices = false;

		/// <summary>
		/// страница Render'ится без скриптов (только HTML)
		/// </summary>
		private bool isPrintVersion = false;

		/// <summary>
		/// код приложения откуда пришел запрос (referrer) от этого могут зависеть настройки внешнего вида и другие параметры
		/// </summary>
		private int clid = 0;

		/// <summary>
		/// смещение локального времени клиента в минутах (используется в функции ToClientLocalTime)
		/// </summary>
		private double tz = 0;

		private XmlDocument frmXml;

		/// <summary>
		/// XML элемент формы (корневой в XML тексте обмена клиента с сервером)
		/// </summary>
		private XmlElement el;

		/// <summary>
		/// XML элемент текущей команды обрабатываемой на сервере (содержит параметры)
		/// </summary>
		private XmlElement elCmd;

		/// <summary>
		/// установка в false отменяет сохранение состояния формы (например, при удалении объекта
		/// </summary>
		private bool saveState = true;

		/// <summary>
		/// скрипт на клиенте будет дергать сервер через этот интервал, чтоб сессия не пропадала (если < 0, дергать не будет)
		/// </summary>
		private int sessionRenewInterval = -1;

		/// <summary>
		/// НЕ ИСПОЛЬЗОВАТЬ, параметры пользователя, содержащиеся в Application
		/// </summary>
		private UserSettingsClass userSettings = null;

		/// <summary>
		/// поток со скриптом, который будет выполнен в конце doSrvCmd
		/// </summary>
		private StringWriter js0 = new StringWriter();

		/// <summary>
		/// поток со скриптом, который будет выполнен в конце doSrvCmd
		/// </summary>
		private StringWriter js = new StringWriter();

		/// <summary>
		/// поток с отладочной информацией (trace) - не используется
		/// </summary>
		private StringWriter trc = new StringWriter();

		/// <summary>
		/// текстовые параметры для этого потока (с кавычками, переносом строк и т.п.
		/// т.е. текст сообщений, HTML блоки, XML для передачи его куда-либо на клиенте)
		/// </summary>
		private ArrayList jsArgs = new ArrayList();

		/// <summary>
		/// событие, обрабатываемое на сервере при закрытии страницы
		/// </summary>
		public event EventHandler V3EV_Closing;

		/// <summary>
		/// содержит все kesco контролы
		/// </summary>
		public Hashtable v3Controls = new Hashtable();

		/// <summary>
		/// флаг устанавливается после генерации клиентских скриптов
		/// </summary>
		private bool clientCodeIsRendered = false;

		/// <summary>
		/// элемент на который будет установлен фокус
		/// </summary>
		private string activeElementCurrent = "";

		/// <summary>
		/// элемент на который предполагается установить фокус (вслучае успешного ввода в текущий элемент)
		/// </summary>
		private string activeElementProposed = "";


		public struct PerformanceCountersStruct
		{
			public int httpRequestsCounter;
			public int dbRequestsCounter;


			public override string ToString()
			{
				return string.Format( "{0};{1}", httpRequestsCounter, dbRequestsCounter );
			}


			public void Load( string s )
			{
				Match m = Regex.Match( s, @"^(\d+);(\d+)" );
				if( !m.Success ) return;

				httpRequestsCounter = int.Parse( m.Groups[ 1 ].Value );
				dbRequestsCounter = int.Parse( m.Groups[ 2 ].Value );
			}


			public PerformanceCountersStruct( int x )
			{
				httpRequestsCounter = 0;
				dbRequestsCounter = 0;
			}
		}


		private PerformanceCountersStruct performanceCounters = new PerformanceCountersStruct( 1 );

		public event EventHandler ButtonDOWN;
		public event EventHandler ButtonUP;


		public virtual void OnButtonUP( EventArgs e )
		{
			if( ButtonUP != null ) ButtonUP( this, e );
		}


		public virtual void OnButtonDOWN( EventArgs e )
		{
			if( ButtonDOWN != null ) ButtonDOWN( this, e );
		}

		#region Accessors

		public bool IsPrintVersion
		{
			get { return isPrintVersion; }
			set { isPrintVersion = value; }
		}


		public DateTime ToClientLocalTime( DateTime dt )
		{
//			TimeSpan s = DateTime.UtcNow - DateTime.Now;
			DateTime dt2 = dt.ToLocalTime();
//			return ( dt.ToLocalTime() + s ).AddMinutes( -tz );
			return dt2;
		}


		public DateTime ToUTCTime( DateTime dt )
		{
			return dt.AddMinutes(tz);
		}


		public XmlElement El
		{
			get { return el; }
		}

		public XmlElement ElCmd
		{
			get { return elCmd; }
		}

		/// <summary>
		/// после того, как объект удален и надо загурыть окно сохранять состояние никчему
		/// </summary>
		public bool SaveState
		{
			get { return saveState; }
			set { saveState = value; }
		}

		public int SessionRenewInterval
		{
			get { return sessionRenewInterval; }
			set { sessionRenewInterval = value; }
		}


		public ClientInfoClass ClientInfo
		{
			get
			{
				XmlElement el1 = (XmlElement) frmXml.SelectSingleNode( "Form/ClientInfo" );
				if( el1 != null ) return new ClientInfoClass( el1 );
				else return null;
				//return clientInfo;
			}
		}

		protected UserSettingsClass UserSettings
		{
			get
			{
				if( userSettings == null && ( userSettings = (UserSettingsClass) Application[ "userSettings" ] ) == null )
					Application[ "userSettings" ] = userSettings = new UserSettingsClass();
				return userSettings;
			}
		}

		/// <summary>
		/// поток системного скрипта (обновления контролов) будет выполнен до потока JS
		/// </summary>
		public StringWriter JS0
		{
			get { return js0; }
		}

		/// <summary>
		/// поток клиентского скрипта (alert, focus, dialogs и т.п.)
		/// </summary>
		public StringWriter JS
		{
			get { return js; }
		}

		/// <summary>
		/// добавляет переменную (text или HTML)
		/// </summary>
		public string AddJSArg( string arg )
		{
			return "getJSArg(" + jsArgs.Add( arg ) + ")";
		}


		public ArrayList JSArgs
		{
			get { return jsArgs; }
		}


		public StringWriter Trc
		{
			get { return trc; }
		}


		public ShareClass Share
		{
			get
			{
				ShareClass x = (ShareClass) Application[ "Share" ];
				if( x == null ) Application[ "Share" ] = x = new ShareClass();
				return x;
			}
		}


		//		public V2.Context MyContext
		//		{
		//			get
		//			{
		//				if (myContext==null) myContext = V2.Context.FromSession();
		//				return myContext;
		//			}
		//		}


		public int CLID
		{
			get { return clid; }
		}

		/*	public void SetStyle(string className, string propertyName, string propertyValue)
			{
				className=className.ToLower();
				propertyName=propertyName.ToLower();


				styles.Add(className+"\n"+propertyName,propertyValue);
			}*/

		public PerformanceCountersStruct PerformanceCounters
		{
			get { return performanceCounters; }
		}


		/// <summary>
		/// URL адрес страницы с help-ом
		/// </summary>
		/// <returns>полный URL адрес</returns>
		public virtual string GetHelpUrl()
		{
			return helpUrl;
		}


		public string ActiveElementCurrent
		{
			get { return activeElementCurrent; }
			set { activeElementCurrent = value; }
		}

		public string ActiveElementProposed
		{
			get { return activeElementProposed; }
			set { activeElementProposed = value; }
		}

		#endregion

		/// <summary>
		///
		/// </summary>
		/// <param name="returnValue"></param>
		/// <returns>-1 - отмена; 0 - пусто; </returns>
		public DialogReturn GetDialogReturn( string returnValue )
		{
			HttpCookie dlgRez = Page.Request.Cookies[ "DlgRez" ];
			HttpCookie retVal = Page.Request.Cookies[ "RetVal" ];

			DialogReturn ret = new DialogReturn( returnValue,
												 dlgRez != null ? dlgRez.Value : "",
												 retVal != null ? retVal.Value : "" );

			JS0.Write( "document.cookie='DlgRez=0;domain={0};path=/';", Kesco.Lib.Web.Config.Settings.domain ); //сбрасываем DlgRez

			return ret;
		}


		public bool GetQueryStringParameter( string name, ref string value )
		{
			Match m = Regex.Match( Request.RawUrl, "(\\?|&)" + name + "=([^&]*)(&|$)", RegexOptions.IgnoreCase );
			if( m.Success ) value = HttpUtility.UrlDecode( m.Groups[ 2 ].Value );
			return m.Success;
		}


		public bool GetQueryStringParameter( string name, ref int value )
		{
			Match m = Regex.Match( Request.RawUrl, "(\\?|&)" + name + "=(-?\\d+)(&|$)", RegexOptions.IgnoreCase );
			if( m.Success ) value = int.Parse( m.Groups[ 2 ].Value );
			return m.Success;
		}


		/// <summary>
		/// Получение целочисленного значения параметра из строки запроса
		/// </summary>
		/// <param name="name">параметр</param>
		/// <returns>целое значение либо 0 в случае неудачного преобразования к целому</returns>
		protected int GetQueryStringIntParameter( string name )
		{
			if( Request.QueryString[ name ] == null ) return 0;
			if( !Regex.IsMatch( Request.QueryString[ name ], "^-?\\d+$", RegexOptions.IgnoreCase ) ) return 0;
			return int.Parse( Request.QueryString[ name ] );
		}


		public Page()
		{
			InitRenderers();
        }


        static Page()
		{
			if( Kesco.Lib.Web.Config.Settings.styles_path != null && Kesco.Lib.Web.Config.Settings.styles_path.Length > 0 )
			{
				globalStyles = StyleBuilder.LoadFromFile( Kesco.Lib.Web.Config.Settings.styles_path );
				if( globalStyles == null )
				{
                    globalStyles = StyleBuilder.LoadFromResource("Kesco.Lib.Web.DataObjectModel.Web.Resources.GlobalStyles.css", typeof(Page));
				}
			}
			else
			{
                globalStyles = StyleBuilder.LoadFromResource("Kesco.Lib.Web.DataObjectModel.Web.Resources.GlobalStyles.css", typeof(Page));
			}
		}


		protected override void OnInit( EventArgs e )
		{
			if( CheckForSysResourceRequest() ) return; //никаких events не допускаем (надо делать отдельный handler)
			base.OnInit( e );
		}


		protected override void OnLoad( EventArgs e )
		{
			try
			{
				V3_InitXml();
				V3_Init();
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( ex );

				Response.ContentType = "text/html";
				Response.ContentEncoding = Encoding.UTF8;
				RenderDialogException( Response.Output, ex, false );
				Response.End();

				base.OnLoad( e );
				return;
			}

			CollectV3Controls( this ); //собираем все контролы для групповых операций

			if( postRequest )
			{
				V3_ProcessClientRequest();
				return;
			}

			base.OnLoad( e );
		}


		private void CollectV3Controls( Control parent )
		{
			foreach( Control ctrl in parent.Controls )
			{
				if( ctrl is KescoControl ) v3Controls[ ctrl.ID ] = ctrl;
				CollectV3Controls( ctrl );
			}
		}


		private void V3_InitXml()
		{
			frmXml = new XmlDocument();
			if( Request.HttpMethod.Equals( "GET" ) )
			{
				frmXml.AppendChild( el = frmXml.CreateElement( "Form" ) );
				elCmd = null;
			}
			else
			{
				frmXml.Load( Request.InputStream );

				//временно
				if( frmXml.DocumentElement.Name.Equals( "SessionRenew" ) )
				{
					Response.Write( "OK" );
					Response.End();
					return;
				}

				el = frmXml.DocumentElement;
				elCmd = (XmlElement) frmXml.SelectSingleNode( "Form/Command" );
				Entity.LoadFromXmlElement( el );
			}
		}


		protected virtual void V3_Init()
		{
			Response.CacheControl = "no-cache";
			postRequest = Request.HttpMethod.Equals( "POST" );
            
            HttpCookie cookie = Request.Cookies[ "ClientName" ];
			if( checkPhoneDevice )
			{
				if( cookie == null )
					RenderClientCodeShared_ClientCode( js0 );
				else
				{
					HttpCookie c = Request.Cookies[ "capd" ];
					if( c == null )
					{
						c = new HttpCookie( "capd" );
						c.Domain = Kesco.Lib.Web.Config.Settings.domain;
						c.Path = "/";
						c.Expires = DateTime.Now.AddDays( 1 );
						clientAvaliblePhoneDevices = Env.HasAvaliblePhoneDevices( cookie.Value );
						c.Value = clientAvaliblePhoneDevices ? "1" : "0";
						Response.Cookies.Add( c );
					}
					else if( postRequest )
						clientAvaliblePhoneDevices = c.Value.Equals( "1" );
					else
					{
						clientAvaliblePhoneDevices = Env.HasAvaliblePhoneDevices( cookie.Value );
						c.Value = clientAvaliblePhoneDevices ? "1" : "0";
					}
				}
			}

			//tz - получаем текущую временную зону от клиента (через cookie)
			//при каждом GET запросе генерируется скрипт, устанавливающий её на клиенте
			//соответственно при первом GET запросе используется временная зона сервера (такое вот допущение)
			cookie = Request.Cookies[ "tz" ];
			if( cookie != null && Regex.IsMatch( cookie.Value, "^[-]{0,1}\\d+$" ) ) tz = double.Parse( cookie.Value );
			else
			{
				DateTime dt = DateTime.Now;
				tz = dt.ToUniversalTime().Subtract( dt ).TotalMinutes;
			}

			//инициализация параметров формы по параметрам запроса (GET), либо восстановление из состояния (POST)
			//раньше для этого использовался виртуальный метод LoadState, но он выполняется чуть позже, после восстановления
			//состояния контролов, т.е. если состав контролов зависит от параметров формы, то получать их надо здесь
			//если зависит от значений контролов, то в LoadState
			if( postRequest )
			{
				OnLoadStateFromXml( EventArgs.Empty );
			}
			else
			{
				isPrintVersion = Request.QueryString[ "prn" ] != null;

				if( IsPrintVersion ) Styles.Parse( "TD {FONT-SIZE: 9pt}BODY {BACKGROUND-COLOR: white; MARGIN: 5px;}" );
				else Styles.Parse( "TD {font-size:8pt;padding-left:2px;}BODY {BACKGROUND-COLOR: #efefef; MARGIN: 0px;}" );

				GetQueryStringParameter( "clid", ref clid ); //сохраняеем и в XML
				GetQueryStringParameter( "return", ref _return );

				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

				if( p._CurrentEmployee.Length > 0 && !p.CurrentEmployee.Unavailable )
					culture = p.CurrentEmployee._Language;

				//GetQueryStringParameter( "culture", ref culture );
			}

			// Устанавливаем культуру для пользовательского запроса
			Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = CorporateCulture.GetCorporateCulture( culture );
			th = Thread.CurrentThread;
		}


		public event EventHandler LoadStateFromXml;
		public event EventHandler SaveStateToXml;
		public event EventHandler BeforeRenderScript;


		protected virtual void OnLoadStateFromXml( EventArgs e )
		{
			clid = int.Parse( El.GetAttribute( "clid" ) );
			performanceCounters.Load( El.GetAttribute( "performance" ) );
			activeElementCurrent = El.GetAttribute( "aec" );
			activeElementProposed = El.GetAttribute( "aep" );
			_return = El.GetAttribute( "return" );
			culture = El.GetAttribute( "userLang" );
			//clientAvaliblePhoneDevices = El.GetAttribute("capd").Equals("1");

			if( LoadStateFromXml != null ) LoadStateFromXml( this, e );
		}


		protected virtual void OnSaveStateToXml( EventArgs e )
		{
			performanceCounters.httpRequestsCounter++;
			El.SetAttribute( "performance", performanceCounters.ToString() );
			El.SetAttribute( "clid", clid.ToString() );
			El.SetAttribute( "aec", activeElementCurrent );
			El.SetAttribute( "aep", activeElementProposed );
			El.SetAttribute( "return", _return );
			El.SetAttribute( "userLang", culture );
			//El.SetAttribute("capd", clientAvaliblePhoneDevices?"1":"0");

			if( SaveStateToXml != null ) SaveStateToXml( this, e );
		}


		protected virtual void OnBeforeRenderScript( EventArgs e )
		{
			if( BeforeRenderScript != null ) BeforeRenderScript( this, e );
		}


		protected virtual void V3_AfterLoadControls()
		{
			V3_LoadState();
		}


		/// <summary>
		/// Обработка POST запроса от клиента, содержащего серверную комманду (серверные коммманды в будущем)
		/// Включает восстановление состояния
		/// Обработку команды V3_ProcessClientCommand (комманд)
		/// Сохранение состояния, скриптов и HTML блоков.
		/// </summary>
		protected virtual void V3_ProcessClientRequest()
		{
			if( ElCmd != null )
				try
				{
					//загружаем состояние контролов
					if( Request.HttpMethod.Equals( "POST" ) )
						foreach( DictionaryEntry de in v3Controls ) ( (KescoControl) de.Value ).V3_LoadState();
					V3_AfterLoadControls();
					//foreach(IKescoControl ctrl in controls) ctrl.ProcessRequest(ElCmd);

					DataBind();

					try
					{
						V3_ProcessClientCommand( elCmd.GetAttribute( "name" ) );
					}
					catch( Exception ex )
					{
						Kesco.Lib.Log.Logger.WriteEx( ex );
						ShowDialogException( ex );
					}

					if( saveState ) V3_SaveState();
				}
				catch( Exception ex )
				{
					Kesco.Lib.Log.Logger.WriteEx( ex );
					ShowDialogException( ex );
					JS.Write( "if(document.all('refreshDIV') && document.all('content')) {document.all('content').style.display='block'; document.all('refreshDIV').style.display='none'; document.all('refreshDIV').innerHTML='';}" );
				}

			//добавляем скрипт (js0,js) и аргументы jsArgs
			//JS.Write(@"if (document.body) document.body.style.cursor = document.activeElement.style.cursor= 'default';");
			OnBeforeRenderScript( EventArgs.Empty );
			js.WriteLine( "try{document.all(frmXml.documentElement.getAttribute('aec')).focus();}catch(e){}" );
			El.SetAttribute( "script", js0.ToString() + js.ToString() );

			AddJSArgsToXml();

			//выдаем Xml клиенту
			Entity.SaveToXmlElement( el );

			El.SetAttribute( "trc", trc.ToString() );

			Response.ContentType = "text/xml";
			Response.ContentEncoding = Encoding.UTF8;
			frmXml.DocumentElement.SetAttribute("dict_count", Entity.GetContextDict().Count.ToString());
			frmXml.Save( Response.OutputStream );
			Response.End();
		}


		/// <summary>
		/// Обработка клиентской комманды doSrvCmd('SomeCommand',arg0,arg1,....)
		/// Имя комманды передается параметром, остальные аргументы надо брать как атрибуты из XmlElement'a ElCmd.
		/// Имена атрибутов arg0, arg1, ...
		/// За один WebRequest может быть обработанно несколько комманд (в будущем)
		/// </summary>
		/// <param name="name">имя комманды</param>
		protected virtual void V3_ProcessClientCommand( string name )
		{
			if( !K_ProcessCommand( ElCmd ) )
				switch( name )
				{
					case "Listener":
						ICliendCommandProcessor listener;
						listener = (ICliendCommandProcessor) listeners[ int.Parse( ElCmd.GetAttribute( "arg0" ) ) ];
						listener.ProcessClientCommand( ElCmd.GetAttribute( "arg1" ) );
						break;

					case "DefaultAction":
						OnDefaultAction();
						break;

					case "CHECKClientAvaliblePhoneDevices":
						CheckClientAvaliblePhoneDevices( ElCmd.GetAttribute( "arg0" ) );
						break;

					case "V3EV_Closing":
						if( V3EV_Closing != null ) V3EV_Closing( this, new EventArgs() );
						break;

					case "V3EV_PopupCommand":
						KescoControl ctrl2 = (KescoControl) FindControl( ElCmd.GetAttribute( "arg0" ) );
						if( ctrl2 != null ) ctrl2.V3_ProcessClientCommand( "V3EV_PopupCommand" );
						break;

					case "V3EV_Control":
						( (KescoControl) v3Controls[ ElCmd.GetAttribute( "arg0" ) ] ).V3_ProcessClientCommand( ElCmd.GetAttribute( "arg1" ) );
						break;

					case "ReturnFromDialog":
						ReturnFromDialog( ElCmd.GetAttribute( "arg0" ) );
						break;

					case "OpenDoc":
						OpenDoc( ElCmd.GetAttribute( "arg0" ) );
						break;

					case "OpenDocWithReplicate":
						OpenDocWithReplicate( ElCmd.GetAttribute( "arg0" ) );
						break;

					case "RegisterScriptException":
						RegisterScriptException( ElCmd.GetAttribute( "arg0" ), ElCmd.GetAttribute( "arg1" ) );
						break;

					case "RemoveListItem":
						RemoveListItem( ElCmd.GetAttribute( "arg0" ), ElCmd.GetAttribute( "arg1" ) );
						break;

					case "FillEmployeeDiv":
						FillEmployeeDiv( ElCmd.GetAttribute( "arg0" ) );
						break;
					case "ButtonUP":
						OnButtonUP( EventArgs.Empty );
						break;
					case "ButtonDOWN":
						OnButtonDOWN( EventArgs.Empty );
						break;
					default:

						ICliendCommandProcessor ctrl = FindControl( name ) as ICliendCommandProcessor;
						if( ctrl != null )
							ctrl.ProcessClientCommand( elCmd.GetAttribute( "arg0" ) );
						else
							V3CS_Alert( "Серверная команда '" + name + "' не поддерживается" );
						break;

						//default: if(ClientRequest!=null) ClientRequest(el); break;
				}
		}


		/// <summary>
		/// это основная функция обработки контролов версии K (System.Web.Controls) 24.04.08
		/// </summary>
		protected virtual bool K_ProcessCommand( XmlElement cmd )
		{
			bool done = false;
			Controls.Control kCtrl;
			string sid = cmd.GetAttribute( "name" ); //control's server identificator
			if( sid.Length > 0 )
			{
				Control ctrl = null;
				string[] arr = sid.Split( '_' );
				for( int i = 0; i < arr.Length; i++ )
					if( i == 0 ) ctrl = FindControl( arr[ i ] );
					else
					{
						if( ctrl == null ) break;
						else ctrl = ctrl.FindControl( arr[ i ] );
					}
				kCtrl = ctrl as Controls.Control;
				if( kCtrl != null )
				{
					for( int i = 0; i < kCtrl.Args.Length; i++ )
						kCtrl.Args[ i ] = cmd.GetAttribute( "arg" + ( i + 1 ) );
					kCtrl.ProcessCommand( cmd.GetAttribute( "arg0" ) );
					done = true;
				}
			}
			return done;
		}


		/// <summary>
		/// Восстановление параметров формы, сохраненных в El (XmlElement формы) при POST запросах.
		/// Вызывается после восстановления состояния всех контролов.
		/// Т.е. если от какого-то параметра зависит состав контролов, то восстанавливать необходимо в методе V3_Init.
		/// Вообще, лучше ВСЕ восстанавливать в V3_Init, кроме того, что зависит от состояния контролов.
		/// </summary>
		protected virtual void V3_LoadState()
		{
		}


		/// <summary>
		/// Сохранение состояния формы (и всех контролов) непосредственно перед отдачей клиенту ответа
		/// при любых запросах (GET, POST).
		/// При переопределении метода не забывать в начале вызывать базовый.
		/// </summary>
		protected virtual void V3_SaveState()
		{
			//здесь важен порядок
			KescoControl[] arr = new KescoControl[v3Controls.Count];
			v3Controls.Values.CopyTo( arr, 0 );

			KescoControl ctrl;

			for( int i = 0; i < arr.Length; i++ )
				for( int j = 0; j < arr.Length; j++ )
					if( arr[ i ].Equals( arr[ j ].Master ) )
					{
						ctrl = arr[ j ];
						arr[ j ] = arr[ i ];
						arr[ i ] = ctrl;
					}

			for( int i = 0; i < arr.Length; i++ ) arr[ i ].V3_SaveState();
			//foreach(DictionaryEntry de in v3Controls) ((KescoControl)de.Value).V3_SaveState();

			OnSaveStateToXml( EventArgs.Empty );
		}

		#region	Обработка серверных комманд

		protected void CheckClientAvaliblePhoneDevices( string clientName )
		{
			clientAvaliblePhoneDevices = Env.HasAvaliblePhoneDevices( clientName );
		}


		protected virtual void OnDefaultAction()
		{
		}


		protected void OpenDocWithReplicate( string _doc )
		{
			OpenDoc( _doc, null, true, true );
		}


		protected void OpenDoc( string _doc )
		{
			OpenDoc( _doc, null, false, false );
		}


		protected void OpenDoc( string _doc, ThreadStart onready )
		{
			OpenDoc( _doc, onready, false, false );
		}


		protected void OpenDoc( string _doc, ThreadStart onready, bool replicate, bool openImage )
		{
			Business.V2.Docs.Doc doc = new Business.V2.Docs.Doc( _doc );

			JS.Write( "srv4js('OPENDOC','id={0}&newwindow=1{2}{1}',", _doc, replicate ? "&replicate=true" : "", openImage ? "&imageid=-2" : "&imageid=0" );
			JS.Write( "function(rez,obj){if(rez.error){" );
			if( !doc.DataUnavailable ) JS.Write("Kesco.windowOpen('{0}','_blank', null, 'opendoc');", doc.Type._Url + ( doc.Type._Url.IndexOf( "?" ) > 0 ? "&" : "?" ) + "id=" + _doc );
			else JS.Write( "alert({0}+rez.errorMsg);", AddJSArg( "Документ не имеет эдектронной формы.\nПросмотр изображения в архиве документов невозможен:\n" ) );

			JS.Write( "}" );
			if( onready != null ) onready();
			JS.Write( "}" );
			JS.Write( ",null);" );
		}


		protected void PrintDocs( StringCollection col )
		{
			PrintDocs( Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col ) );
		}


		protected void PrintDocs( string _docs )
		{
			JS.Write( "srv4js('OPENDOC','cmd=PRINT&ids={0}',", _docs );

			JS.Write( "function(rez,obj){if(rez.error){" );
			JS.Write( "alert({0}+rez.errorMsg);", AddJSArg( "Ошибка взаимодействия с архивом документов:\n" ) );
			JS.Write( "}}" );

			JS.Write( ",null);" );
		}


		protected void ReturnFromDialog( string id )
		{
            if (Request.QueryString["mvc"] == "1" || Request.QueryString["mvc"] == "4")
            {
                var control = Request.QueryString["control"];
                var callbackkey = Request.QueryString["callbackkey"];
                var multiReturn = Request.QueryString["return"] == "2";
                
                JS.Write("var result = [];");
                JS.Write("result[result.length] = {{ value: '{0}', label:\"\"}};", id);
                JS.Write("returnMvcDialogResult(result, false, true,'{0}','{1}','{2}');", control, callbackkey, multiReturn);
            }
            else
            {
                JS.Write("document.cookie='DlgRez=1;domain={0};path=/';", Kesco.Lib.Web.Config.Settings.domain);
                JS.Write("document.cookie='RetVal={0};domain={1};path=/';", id, Kesco.Lib.Web.Config.Settings.domain);
                JS.Write("document.cookie='ParentAction=0;domain={0};path=/';", Kesco.Lib.Web.Config.Settings.domain);
                JS.Write("try {");
                JS.Write("window.returnValue={0};", id);
                JS.Write("} catch(e){}");

                JS.Write(@"
var version = parseFloat(navigator.appVersion.split('MSIE')[1]);
if (version<7) window.opener=this;
else window.open('','_parent','');
window.close();");
            }
			
		}


		private void RegisterScriptException( string exception, string script )
		{
			throw new DetailedException( "Ошибка в скрипте (js):" + exception, null, script.Replace( ";", ";\n" ) );
		}


		protected virtual void RemoveListItem( string listID, string item )
		{
			V3CS_Alert( "Невозможно удалить элемент " + item + " из списка " + listID + "\nСписок не обнаружен." );
		}


		protected void FillEmployeeDiv( string _employee )
		{
			StringWriter w = new StringWriter();
			w.Write( "<span style=\"color:green\">{0}</span>", _employee );
			JS.Write( "employeeDiv.innerHTML={0};", AddJSArg( w.ToString() ) );
		}

		#endregion

		#region Взаимодействие с модальным окном

		protected void ChannelWrite()
		{
			XmlDocument d = new XmlDocument();
			XmlElement el = d.CreateElement( "Dict" );
			d.AppendChild( el );
			Entity.SaveToXmlElement( el );

			Session[ "dict" ] = d.OuterXml;

			/* не прошло по размеру
			HttpCookie cookie = new HttpCookie("dict",System.Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(d.OuterXml)));
			cookie.Expires=DateTime.Now.AddDays(1); // expires tomorrow
			Response.Cookies.Add(cookie);
			*/
		}


		protected void ChannelRead()
		{
			XmlDocument d = new XmlDocument();

			/*
			HttpCookie cookie=Request.Cookies["dict"];
			d.LoadXml(System.Text.Encoding.Unicode.GetString(Convert.FromBase64String(cookie.Value)));
			*/
			string dict = (string) Session[ "dict" ];

			if( dict != null )
			{
				d.LoadXml( dict );
				Entity.LoadFromXmlElement( d.DocumentElement );
			}
		}


		protected void ChannelClose()
		{
			/*
			HttpCookie cookie = new HttpCookie("dict");
			cookie.Expires=DateTime.Now.AddDays(-1);
			Response.Cookies.Add(cookie);
			*/
			Session.Remove( "dict" );
		}

		#endregion

		/// <summary>
		/// Проверка контролов формы, добавленных в коллекцию v3Controls, в соответствии с прописанным им валидатором
		/// </summary>
		/// <returns>true - проверка пройдена всеми контролами; false - есть ошибки</returns>
		protected bool ValidateControls()
		{
			bool f = true;
			KescoControl ctrl;
			foreach( DictionaryEntry de in v3Controls )
			{
				ctrl = (KescoControl) de.Value;
				if( !ctrl.Validate() && !ctrl.ReadOnly )
				{
					ctrl.RefreshRequired = true;
					if( f )
					{
						ctrl.SetFocus();
						if( ctrl.Validator != null && !ctrl.Validator.Validate( ctrl ) ) f = false;
					}
				}
			}
			return f;
		}


		protected override void Render( HtmlTextWriter w )
		{
			//тест
			RenderClientCode( w );

           
            w.Write(@"<style>");
            w.Write(Styles.ToString());
            w.WriteLine("</style>");
            

            base.Render( w );

			//RenderClientCode(w);
		}


		public void RenderClientCode( TextWriter w )
		{
            w.WriteLine("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=6\">");
			if( clientCodeIsRendered ) return;
			clientCodeIsRendered = true;
			if( isPrintVersion )
            {
                AddJSArgsToXml();
				RenderKesco_ClientToLocalTime(w,true);
				return; //ибо нафиг нам скрипты
			}

			if( saveState )
			{
				V3_SaveState();
				Entity.SaveToXmlElement( el );
			}

			AddJSArgsToXml();
			w.WriteLine( "\n\n<xml id=\"frmXml\">" + El.OuterXml + "</xml>" );

			//генерируем стили

			//<script language='JavaScript' src='?v3specialwindow=script' type='text/javascript'></script>
			//генерируем клиентский скрипт

			string url4post = Request.Url.GetLeftPart( UriPartial.Scheme | UriPartial.Path );
			StringBuilder b = new StringBuilder();
			foreach( string key in Request.QueryString.AllKeys )
			{
				if( b.Length > 0 ) b.Append( "&" );
				else b.Append( "?" );
				b.AppendFormat( "{0}={1}", key, HttpUtility.UrlEncode( Request.QueryString[ key ] ) );
			}
			url4post += b.ToString();

            w.WriteLine("<script src='{0}jquery-1.12.4.min.js?v={1}' type='text/javascript'></script>", Settings.styles_js, Settings.styles_cache);
            w.WriteLine("<script src='{0}json2.js?v={1}' type='text/javascript'></script>", Settings.styles, Settings.styles_cache);
            w.WriteLine("<script src='{0}jquery.cookie.js?v={1}' type='text/javascript'></script>", Settings.styles_js, Settings.styles_cache);
            w.WriteLine("<script src='{0}Kesco.js?v={1}' type='text/javascript'></script>", Settings.styles_js, Settings.styles_cache);
            w.Flush();

            w.WriteLine(@"<script language=""javascript"">
<!--
	try {{ $.support.cors = true; }} catch (e) {{ }}
    try {{ Kesco.globals.settingsFormLocation = '{2}'; }} catch (e) {{ }}
    try {{ Kesco.globals.settingsFormLocationAdv = '{3}'; }} catch (e) {{ }}
    try {{ Kesco.globals.version = '{4}'; }} catch (e) {{ }}

    httpUrl = ""{0}"";
	var kesco_ip = ""{1}"";
-->
</script>"
, url4post
, Request.ServerVariables["REMOTE_ADDR"]
, Settings.settings_form_location
, Settings.settings_form_location_adv
, Env.Version);

			// Выбрасываем ответ, чтобы избежать ошибки
			// Заявка №12656. A potential dangerous request
			w.WriteLine( @"
<script type=""text/javascript"" src=""?_rc=script""></script>
<!-- //-->
" );
			w.Flush();
			w.WriteLine( @"
<script language=""javascript"">
<!--
" );

			RenderJS( w ); //все клиентские функции которые смогут понадобиться

			//начальное выполнение JS только
			w.Write( "window.attachEvent('onload',function(){" );
			OnBeforeRenderScript( EventArgs.Empty );
			w.Write( js0.ToString() + js.ToString() );
			w.WriteLine( "try{document.all(frmXml.documentElement.getAttribute('aec')).focus();}catch(e){}" );
			w.WriteLine( "});" );

			w.WriteLine( "-->" );
			w.WriteLine( "</script>" );


        }


		private void AddJSArgsToXml()
		{
			XmlElement elArg;
			for( int i = 0; i < jsArgs.Count; i++ )
			{
				el.AppendChild( elArg = frmXml.CreateElement( "Arg" ) );
				elArg.SetAttribute( "id", i.ToString() );
				elArg.InnerText = (string) jsArgs[ i ];
			}
		}


		protected virtual void RefreshView()
		{
		}

		#region StaticScript

		/// <summary>
		/// генерация статического скрипта на странице при GET вызове.
		/// </summary>
		protected virtual void RenderJS( TextWriter w )
		{
			RenderClientCodeShared_TimeZoneCookieSet( w );
			RenderClientCodeShared_Closing( w );
			RenderClientCodeShared_SessionRenew( w );

			RenderClientCodeShared_Popup( w );
			RenderClientCodeShared_OpenSimpleWindow( w );


			ArrayList arr = new ArrayList();

			//заглушка
			//раньше не предполагалось, что в процессе работы клиента с формой на ней будут появляться новые контролы
			//если одна из серверных комманд создает новый контрол и контролов такого типа не было он не будет работать
			//т.к. в инфраструктуре нет его клиентского кода

			//здесь принудительно генерируем код для всех контролов
			//по хорошему, надо, что-бы в момент компиляции создавался .js подключаемый на всех страницах

			Select sel = new Select();
			sel.RenderClientCodeShared( w, arr );
			String str = new String();
			str.RenderClientCodeShared( w, arr );
			Number num = new Number();
			num.RenderClientCodeShared( w, arr );
			Date dt = new Date();
			dt.RenderClientCodeShared( w, arr );
			List lst = new List();
			lst.RenderClientCodeShared( w, arr );
			Month mnth = new Month();
			mnth.RenderClientCodeShared( w, arr );
			Grid.CheckBoxColumn.RenderClientCodeShared( w );
			//конец заглушки
			foreach( DictionaryEntry de in v3Controls ) ( (KescoControl) de.Value ).RenderClientCodeShared( w, arr );
			RenderKesco_ClientToLocalTime(w);
		}


		private void RenderClientCodeShared_ClientCode( TextWriter writer )
		{
			string s = @"
			srv4js('GETCLIENTNAME','', doo);
			function doo(rez, obj)
			{
				var currentDate = new Date();
				currentDate.setDate(currentDate.getDate()+1);
				if (rez.error!=1)
				{
					document.cookie='ClientName='+rez.value+';expires='+currentDate.toGMTString()+';domain=" + Kesco.Lib.Web.Config.Settings.domain + @";path=/';
					window.location.href=window.location.href;
				}
				else
					alert(srv4js_rez.errorMsg);
			}";
			writer.WriteLine( s );
		}


		private void RenderClientCodeShared_Closing( TextWriter writer )
		{
			if( V3EV_Closing == null ) return;
			writer.WriteLine( "window.attachEvent('onunload',function(){if (elC==null||elC.getAttribute('blockV3EV')!='true') doSrvCmd('V3EV_Closing');});" );
		}


		private void RenderClientCodeShared_Popup( TextWriter writer )
		{
			writer.WriteLine( @"
var popup=window.createPopup();
document.popup=popup;
var doc=popup.document;
doc.body.style.backgroundColor = '#e4e4e4';
doc.body.style.border = 'solid black 1px';


document.popup_init=function(popupContent)
{
	var doc=document.popup.document;
	document.popup_arr=new Array();
	document.popup_arg='';
	//document.popup_control=elC.getAttribute('popupControl');
	doc.body.innerHTML=popupContent;

	for(i=0;i<doc.all.length;i++)
		if (doc.all[i].getAttribute('popup_cmd')!=null)
		{
			document.popup_arr.push(doc.all[i].getAttribute('popup_cmd'));
			doc.all[i].onclick=function(){window.execScript(this.popup_cmd);};
			doc.all[i].onmouseout=function(){document.popup_arg='';document.popup_refresh();};
			doc.all[i].onmouseover=function(){document.popup_arg=this.popup_cmd;document.popup_refresh();};
			doc.all[i].style.cursor='default';
		}
}

document.popup_mvNext=function()
{
	var n=-1;
	for(var i=0;i<document.popup_arr.length;i++) if(document.popup_arr[i]==document.popup_arg) n=i;
	if (n<document.popup_arr.length-1) n++;
	else return;
	//if (n==-1||n==document.popup_arr.length-1) n=0;
	//else n++;
	document.popup_arg=document.popup_arr[n];
	document.popup_refresh();
}

document.popup_mvPrev=function()
{
	var n=-1;
	for(var i=0;i<document.popup_arr.length;i++) if(document.popup_arr[i]==document.popup_arg) n=i;
	if(n>0) n--;
	else return;
	//if (n==-1||n==0) n=document.popup_arr.length-1
	//else n--;

	document.popup_arg=document.popup_arr[n];
	document.popup_refresh();
}

document.popup_refresh=function()
{
	var doc=document.popup.document;
	for(i=0;i<doc.all.length;i++)
		if (doc.all[i].getAttribute('popup_cmd')!=null)
			if(doc.all[i].getAttribute('popup_cmd')==document.popup_arg)
			{
				doc.all[i].style.backgroundColor = '#bbbbFF';
				var bottom_shift=0;
				var top_shift=doc.all('headerRow')?doc.all('headerRow').clientHeight:0;

				var p=doc.all[i];
				var t=p.offsetTop;
				while(p=p.parentElement)
					if(p.offsetTop&&p.tagName!='TBODY') //offsetTop у TBODY почему-то равен doc.all('mainDiv').scrollTop и все портит
						t+=p.offsetTop;

				var b=t+doc.all[i].offsetHeight;
				var T=doc.all('mainDiv').scrollTop+top_shift;
				var B=doc.all('mainDiv').scrollTop+doc.all('mainDiv').clientHeight-bottom_shift;
				if(t<T) doc.all('mainDiv').scrollTop=t-top_shift;
				if(b>B) doc.all('mainDiv').scrollTop=b-doc.all('mainDiv').clientHeight+bottom_shift;

				//if(doc.all('mainDiv').scrollTop<50) doc.all('mainDiv').scrollTop=0;

			}
			else
			{
				doc.all[i].style.backgroundColor = '';
			}
}

function document_OnKeyDown()
{
	switch(event.keyCode)
	{
		case 8:
			if(frmXml.documentElement.getAttribute('isInDocView')=='True')
			{
				var inp=document.activeElement;

				window.event.returnValue=
				(
					inp!=null &&
					(
						(inp.tagName=='DIV' && inp.contentEditable=='true') ||
						((
							(inp.tagName=='INPUT' && inp.type=='text') ||
							(inp.tagName=='TEXTAREA')
						) &&
						inp.readOnly==false)
					)
				);
			}
			return;
		case 13:
			if(document.popup!=null&&document.popup.isOpen&&document.popup_arg)
				{window.execScript(document.popup_arg);event.returnValue=false;}
			break;
		case 38:
			if(document.popup!=null&&document.popup.isOpen)
			{
				document.popup_mvPrev();
				event.returnValue=false;
			}
			break;
		case 40:
			if(document.popup!=null&&document.popup.isOpen)
			{
				document.popup_mvNext();
				event.returnValue=false;
			}
			break;
		case 27:
			if (window.dialogWidth)
				{window.opener=window;window.close();}
			break;
		" );

			if( GetHelpUrl() != null )
			{
				writer.Write( " case 112:" );
				RenderJSOpenHelp( writer );
				writer.Write( "break;" );
			}

			writer.Write( @"
	}
}

document.attachEvent('onkeydown',document_OnKeyDown);

window.onhelp = function(){
	" );

			//if( GetHelpUrl() != null ) RenderJSOpenHelp( writer );
			writer.Write( @"
	return false;
}
" );
		}


		private void RenderClientCodeShared_TimeZoneCookieSet( TextWriter writer )
		{
			writer.Write( "var d=new Date();d.setFullYear('2020');" );
			writer.WriteLine( "document.cookie = 'tz='+ d.getTimezoneOffset() +';domain={0};expires=' + d.toGMTString()+';path=/';", Kesco.Lib.Web.Config.Settings.domain );
		}

		private void RenderKesco_ClientToLocalTime( TextWriter writer )
		{
			RenderKesco_ClientToLocalTime(writer, false);
		}
		private void RenderKesco_ClientToLocalTime( TextWriter writer, bool prn )
		{
			/*

			instr - строка в формате ODBC canonical (yyyy-mm-dd hh:mi:ss(24h))

			format - будут разобраны следующие лексемы:
			  dd - номер дня в месяце
			  mm - номер месяца в году
			  yyyy - полный номер года
			  yy - номер года в столетии
			  hh - часы
			  mi - минуты
			  ss - секунды
			  Month - наименование месяца с прописной буквы
			  Monthg - наименование месяца с прописной буквы в родительном падеже
			  month - наименование месяца со строчной буквы
			  monthg - наименование месяца со строчной буквы в родительном падеже
			  Mon - сокращенное наименование месяца с прописной буквы
			  mon - сокращенное наименование месяца со строчной буквы
			  Dayofweek - наименование дня недели с прописной буквы
			  dayofweek - наименование дня недели со строчной буквы
			  Dof - сокращенное наименование дня недели с прописной буквы
			  dof - сокращенное наименование дня недели со строчной буквы

			lang - язык ('ru' (default), 'en')

			*/

			if (prn)
			{
				writer.WriteLine( @"
<script language=""javascript"">
<!--
" );
			}

			writer.WriteLine( @"

function TableCell_ToLocal(tblId, tblCellId, format)
{

if (!document.all(tblId)) return;
var r=document.all(tblId).rows;
	for(var i=0;i<r.length;i++)
	{
		for(var j=0;j<r[i].cells.length;j++)
		{
			if (r[i].cells(j).id.indexOf(tblCellId)>=0)
				r[i].cells(j).innerText = Kesco_ClientToLocalTime(r[i].cells(j).innerText, format);
		}
	}
}

function Kesco_ClientToLocalTime(instr, format, lang)
{
  var re = /^([1][9]|[2][0-9])([0-9][0-9])(-([0][1-9]|[1][0-2]|[0-9]))(-([0-2][0-9]|[3][0-1]|[0-9]))( ([0-1][0-9]|[2][0-3]|[0-9]))(:([0-5][0-9]|[0-9]))(:([0-5][0-9]|[0-9]))$/i;

  if (re.test(instr)) { // проверка входной строки регулярным выражением
  	var arrdatetime = instr.toString().split(' ');
				var d = new Date();

			if ((arrdatetime[0])!=null)
			{
				var arrdate = arrdatetime[0].split('-');
				d.setUTCFullYear(arrdate[0], arrdate[1]-1, arrdate[2]);
			}

			if ((arrdatetime[1])!=null)
			{
				var arrtime = arrdatetime[1].split(':');
				d.setUTCHours(arrtime[0], arrtime[1], arrtime[2]);
			}

			var hours = d.getHours().toString();
			if ( hours.length == 1 ) hours = '0' + hours;

			var minutes = d.getMinutes().toString();
			if ( minutes.length == 1 ) minutes = '0' + minutes;

			var seconds = d.getSeconds().toString();
			if ( seconds.length == 1 ) seconds = '0' + seconds;

			var day = d.getDate().toString();
			if ( day.length == 1 ) day = '0' + day;

			var month = ((d.getMonth())+1).toString();
			if ( month.length == 1 ) month = '0' + month;

			var dayofweek = d.getDay();

			format = format.replace(new RegExp('dd','g'), day);
			format = format.replace(new RegExp('mm','g'), month);
			format = format.replace(new RegExp('hh','g'), hours);
			format = format.replace(new RegExp('mi','g'), minutes);
			format = format.replace(new RegExp('ss','g'), seconds);


			if (d.getYear().toString().length>2)
			{
				format = format.replace(new RegExp('yyyy','g'), d.getYear().toString());
				format = format.replace(new RegExp('yy','g'), d.getYear().toString().substring(2,4));
			}
			else if (d.getYear().toString().length>1)
			{
				format = format.replace(new RegExp('yyyy','g'), '19' + d.getYear().toString());
				format = format.replace(new RegExp('yy','g'), d.getYear().toString());
			}
			else
			{
				format = format.replace(new RegExp('yyyy','g'), '190' + d.getYear().toString());
				format = format.replace(new RegExp('yy','g'), '0' + d.getYear().toString());
			}

			var monthFull, monthShort, monthFullG;
			monthFullG = '';

			if ( lang == 'en' )
			{
				switch (month)
				{
					case '01':
						monthFull = 'January';
						monthFullG = 'January';
						monthShort = 'Jan';
						break
					case '02':
						monthFull = 'February';
						monthFullG = 'February';
						monthShort = 'Feb';
						break
					case '03':
						monthFull = 'March';
						monthFullG = 'March';
						monthShort = 'Mar';
						break
					case '04':
						monthFull = 'April';
						monthFullG = 'April';
						monthShort = 'Apr';
						break
					case '05':
						monthFull = 'May';
						monthFullG = 'May';
						monthShort = 'May';
						break
					case '06':
						monthFull = 'June';
						monthFullG = 'June';
						monthShort = 'Jun';
						break
					case '07':
						monthFull = 'July';
						monthFullG = 'July';
						monthShort = 'Jul';
						break
					case '08':
						monthFull = 'August';
						monthFullG = 'August';
						monthShort = 'Aug';
						break
					case '09':
						monthFull = 'September';
						monthFullG = 'September';
						monthShort = 'Sept';
						break
					case '10':
						monthFull = 'October';
						monthFullG = 'October';
						monthShort = 'Oct';
						break
					case '11':
						monthFull = 'November';
						monthFullG = 'November';
						monthShort = 'Nov';
						break
					case '12':
						monthFull = 'December';
						monthFullG = 'December';
						monthShort = 'Dec';
						break
						}
				switch (dayofweek)
				{
					case 0:
						dayFull = 'Sunday';
						dayShort = 'Sun';
						break
					case 1:
						dayFull = 'Monday';
						dayShort = 'Mon';
						break
					case 2:
						dayFull = 'Tuesday';
						dayShort = 'Tue';
						break
					case 3:
						dayFull = 'Wednesday';
						dayShort = 'Wed';
						break
					case 4:
						dayFull = 'Thursday';
						dayShort = 'Thu';
						break
					case 5:
						dayFull = 'Friday';
						dayShort = 'Fri';
						break
					case 6:
						dayFull = 'Saturday';
						dayShort = 'Sat';
						break
						}
			}
			else
			{
				switch (month)
				{
					case '01':
						monthFull = 'Январь';
						monthFullG = 'Января';
						monthShort = 'Янв';
						break
					case '02':
						monthFull = 'Февраль';
						monthFullG = 'Февраля';
						monthShort = 'Фев';
						break
					case '03':
						monthFull = 'Март';
						monthFullG = 'Марта';
						monthShort = 'Мар';
						break
					case '04':
						monthFull = 'Апрель';
						monthFullG = 'Апреля';
						monthShort = 'Апр';
						break
					case '05':
						monthFull = 'Май';
						monthFullG = 'Мая';
						monthShort = 'Май';
						break
					case '06':
						monthFull = 'Июнь';
						monthFullG = 'Июня';
						monthShort = 'Июн';
						break
					case '07':
						monthFull = 'Июль';
						monthFullG = 'Июля';
						monthShort = 'Июл';
						break
					case '08':
						monthFull = 'Август';
						monthFullG = 'Августа';
						monthShort = 'Авг';
						break
					case '09':
						monthFull = 'Сентябрь';
						monthFulGl = 'Сентября';
						monthShort = 'Сент';
						break
					case '10':
						monthFull = 'Октябрь';
						monthFullG = 'Октября';
						monthShort = 'Окт';
						break
					case '11':
						monthFull = 'Ноябрь';
						monthFullG = 'Ноября';
						monthShort = 'Ноя';
						break
					case '12':
						monthFull = 'Декабрь';
						monthFullG = 'Декабря';
						monthShort = 'Дек';
						break
						}
				switch (dayofweek)
				{
					case 0:
						dayFull = 'Воскресенье';
						dayShort = 'Вск';
						break
					case 1:
						dayFull = 'Понедельник';
						dayShort = 'Пн';
						break
					case 2:
						dayFull = 'Вторник';
						dayShort = 'Вт';
						break
					case 3:
						dayFull = 'Среда';
						dayShort = 'Ср';
						break
					case 4:
						dayFull = 'Четверг';
						dayShort = 'Чт';
						break
					case 5:
						dayFull = 'Пятница';
						dayShort = 'Пт';
						break
					case 6:
						dayFull = 'Суббота';
						dayShort = 'Сб';
						break
						}
			}

			format = format.replace(new RegExp('Monthg','g'), monthFullG);
			format = format.replace(new RegExp('monthg','g'), monthFullG.toLowerCase());

			format = format.replace(new RegExp('Month','g'), monthFull);
			format = format.replace(new RegExp('month','g'), monthFull.toLowerCase());

			format = format.replace(new RegExp('Mon','g'), monthShort);
			format = format.replace(new RegExp('mon','g'), monthShort.toLowerCase());

			format = format.replace(new RegExp('Dof','g'), dayShort);
			format = format.replace(new RegExp('dof','g'), dayShort.toLowerCase());

			format = format.replace(new RegExp('Dayofweek','g'), dayFull);
			format = format.replace(new RegExp('dayofweek','g'), dayFull.toLowerCase());

			return(format);
		}
		return 'Incorrect date format';
	}

" );

			if (prn)
			{
				writer.WriteLine( "-->" );
				writer.WriteLine( "</script>" );
			}
		}

		private void RenderClientCodeShared_SessionRenew( TextWriter writer )
		{
			if( sessionRenewInterval <= 0 ) return;
			writer.Write( "function sessionRenew(){" );

			writer.Write( @"
var http = new ActiveXObject(""Msxml2.XMLHTTP"");
http.open(""POST"", """ + Request.Url + @""", false);
http.send(""<SessionRenew/>"");
" );

			writer.WriteLine( "window.setTimeout('sessionRenew();',{0});", sessionRenewInterval );

			writer.WriteLine( "}" );
			writer.WriteLine( "window.setTimeout('sessionRenew();',{0});", sessionRenewInterval );
		}


		private void RenderClientCodeShared_OpenSimpleWindow( TextWriter writer )
		{
			writer.WriteLine(@"
function OpenSimpleWindow(url, id, advParam)
{

	if (url.length==0)
	{
		alert('Не указан url. Открытие страницы невозможно!')
		return;
	}
	if (id.length==0)
	{
		alert('Не указан id. Открытие страницы невозможно!')
		return;
	}

	Kesco.windowOpen(url+'?id='+id + (advParam.length==0?'':'&'+advParam),'blank'+id, null, 'openwindow');
}
");
		}

		#endregion  StaticScript

		protected void RenderJSOpenHelp( TextWriter w )
		{
			w.Write("Kesco.windowOpen('{0}','_blank');", GetHelpUrl() );
		}


		public void SetFocusToProposedElementIfNecessary( object nextControl )
		{
			if( ActiveElementProposed.Length > 0 )
			{
				if( ActiveElementProposed.Equals( "Next" ) )
				{
					if( nextControl != null )
					{
						if( nextControl is KescoControl ) ( (KescoControl) nextControl ).SetFocus();
						if( nextControl is string ) V3CS_SetFocus( (string) nextControl );
					}

				}
				else
					ActiveElementCurrent = ActiveElementProposed;

				ActiveElementProposed = "";
			}
		}

		#region V3CS	V3 ClientScript

		//функции генерирующие клиентский скрипт в ответ на серверные команды

		public void V3CS_Close( bool success )
		{
			V3CS_Close( success ? "true" : "false" );
		}


		public void V3CS_Close( string returnValue )
		{
			int rez = returnValue.Equals( "false" ) ? 0 : 1; //

			//int parentAction=0;	// ? какие они вообще бывают?

			JS.Write(@"
var retVal={0};

document.cookie='DlgRez={1};domain={2};path=/';
document.cookie='RetVal='+escape(retVal)+';domain={2};path=/';
document.cookie='ParentAction={1};domain={2};path=/';

var version = parseFloat(navigator.appVersion.split('MSIE')[1]);
if (version<7)
	window.opener=this;
else
	window.open('','_parent','');

window.returnValue=retVal;
window.close();", AddJSArg( returnValue ), rez, Kesco.Lib.Web.Config.Settings.domain );

			if( ElCmd != null ) ElCmd.SetAttribute( "blockV3EV", "true" );
		}


		public void V3CS_SetTitle( string title )
		{
			js.Write( "document.title={0};", AddJSArg( title ) );
		}


		public virtual void V3CS_SetFocus( string controlID )
		{
			this.activeElementCurrent =
				this.activeElementProposed = controlID;
		}


		public void V3CS_Alert( string message )
		{
			js.Write( "alert({0});", AddJSArg( message ) );
		}


		public void V3CS_Refresh() //не используется (теперь обновление отдельных блоков прописывается сразу в поток скрипта)
		{
			ElCmd.SetAttribute( "script", "refresh();" );
		}


		public void V3CS_ShowPopup( string name, string content, string bindControlName, int width, int height )
		{
			JS.Write( "var cnt = document.all('{0}');", bindControlName );
			JS.Write( "document.popup_init({0});", AddJSArg( content ) );
            JS.Write("var jspw = \"document.popup.show(0, cnt.offsetHeight-2, Math.max(cnt.offsetWidth,{0}), Math.min({1},436),cnt);\";", width, height);	// такой высоты DropDownList 20 строк в KescoSelect
            JS.Write("window.setTimeout(jspw,100);");
			JS.Write( "event.returnValue=false;" );
		}


		public void ShowModalDialog( string url, string successScript )
		{
			ShowModalDialog( elCmd, url, successScript );
		}


		public void V3CS_Navigate( string url )
		{
			ElCmd.SetAttribute( "blockV3EV", "true" );
			js.Write( "var a = document.createElement('A');a.href={0};document.body.appendChild(a);a.click();", AddJSArg( url ) );
		}


		public void V3CS_ShowException( Exception ex )
		{
			//SQL ошибки регистрируются в DBModule
			if( !( ex is SqlException ) )
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( "V3CS_ShowException - непонятный метод, если встретиться - переделать вызывающее приложение", ex, Priority.Info ) );

			V3CS_Alert( ex.Message + "\n" + ex.StackTrace );

			return;
		}


		public void AlertAndNavigate( string message, string url )
		{
			AlertAndNavigate( elCmd, message, url );
		}


		public void Navigate( string url )
		{
			Navigate( elCmd, url );
		}

		#endregion V3CS

		#region Static

		public static void Alert( XmlElement el, string message )
		{
			el.SetAttribute( "message", message );
			el.SetAttribute( "script", "var el=frmXml.selectSingleNode('//Command');if(el!=null)alert(el.getAttribute('message'));" );
		}


		public static void AlertAndNavigate( XmlElement el, string message, string url )
		{
			el.SetAttribute( "message", message );
			el.SetAttribute( "url", url );
			el.SetAttribute( "script", "var el=frmXml.selectSingleNode('//Command');if(el!=null){alert(el.getAttribute('message'));kescoWindow_navigate(el.getAttribute('url'));}" );
		}


		public static void DialogClose( XmlElement el, bool success )
		{
			DialogClose( el, success ? "true" : "false" );
		}


		public static void DialogClose( XmlElement el, string returnValue )
		{
			el.SetAttribute( "script", "window.opener=this;window.returnValue=" + returnValue + ";window.close();" );
		}


		public static void ShowModalDialog( XmlElement el, string url, string successScript )
		{
			el.SetAttribute( "url", url );

			string script = @"
var el=frmXml.selectSingleNode('//Command');
if(el!=null)
{
	var result=Kesco.windowShowModalDialog(el.getAttribute('url'));
	if (result>0) {" + successScript + @"}
}";
			el.SetAttribute( "script", script );
		}


		/// <summary>
		///
		/// </summary>
		/// <param name="el"></param>
		/// <param name="rez">0</param>
		/// <param name="val"></param>
		/// <param name="parentAction">1</param>
		public static void DialogClose( XmlElement el, int rez, string val, int parentAction )
		{
			el.SetAttribute( "script", string.Format( @"
document.cookie='DlgRez={0};domain={3};path=/';
document.cookie='RetVal={1};domain={3};path=/';
document.cookie='ParentAction={2};domain={3};path=/';
window.opener=this;window.close();", rez, val, parentAction, Kesco.Lib.Web.Config.Settings.domain ) );
		}


		public static void DialogOpen( XmlElement el )
		{
		}


		public static void Reload( XmlElement el )
		{
			Navigate( el, "document.location.href" );
		}


		public static void Navigate( XmlElement el, string url )
		{
			el.SetAttribute( "script", "kescoWindow_navigate(" + url + ");" );
		}

		#endregion

		#region Notifications

		// TODO: все надо перенести в ресурсы!!!!
		public static string NTF_PaymentDateIsEarlierDocumentDate
		{
			get{ return Page_GetResxValue( "ntf_PaymentDateIsEarlierDocumentDate" ); }
		}
		public static string NTF_PaymentExpired
		{
			get{ return Page_GetResxValue( "ntf_PaymentExpired" ); }
		}
		public static string NTF_NotAvailable
		{
			get{ return Page_GetResxValue( "ntf_NotAvailable" ); }
		}
		public static string NTF_NotValid
		{
			get{ return Page_GetResxValue( "ntf_NotValid" ); }
		}
		public static string NTF_NotValidAt
		{
			get{ return Page_GetResxValue( "ntf_NotValidAt" ); }
		}

		public static string NTF_PersonIsNotAvailable
		{
			get{ return Page_GetResxValue( "ntf_PersonIsNotAvailable" ); }
		}
		public static string NTF_PersonIsNotChecked
		{
			get{ return Page_GetResxValue( "ntf_PersonIsNotChecked" ); }
		}
		public static string NTF_PersonCardIsNotAvailable
		{
			get{ return Page_GetResxValue( "ntf_PersonCardIsNotAvailable" ); }
		}
		public static string NTF_PersonIsRFResident
		{
			get{ return Page_GetResxValue( "ntf_PersonIsRFResident" ); }
		}
		public static string NTF_PersonIsNotRFResident
		{
			get{ return Page_GetResxValue( "ntf_PersonIsNotRFResident" ); }
		}
		public static string NTF_PersonHasNotShortNameLat
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotShortNameLat" ); }
		}
		public static string NTF_PersonHasNotShortNameRus
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotShortNameRus" ); }
		}
		public static string NTF_PersonHasNotAddressRus
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotAddressRus" ); }
		}
		public static string NTF_PersonHasNotAddressLat
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotAddressLat" ); }
		}
		public static string NTF_PersonHasNotKpp
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotKpp" ); }
		}

		public static string NTF_PersonHasNotInn
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotInn" ); }
		}
		public static string NTF_PersonHasNotBik
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotBik" ); }
		}
		public static string NTF_PersonHasNotKs
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotKs" ); }
		}
		public static string NTF_PersonHasNotSwift
		{
			get{ return Page_GetResxValue( "ntf_PersonHasNotSwift" ); }
		}
		public static string NTF_RSIsNotAvailable
		{
			get{ return Page_GetResxValue( "ntf_RSIsNotAvailable" ); }
		}

		public static string NTF_RSCurrencyIsNotMatchPaymentCurrency
		{
			get{ return Page_GetResxValue( "ntf_RSCurrencyIsNotMatchPaymentCurrency" ); }
		}
		public static string NTF_RSCurrencyIsNotMatchSCH
		{
			get{ return Page_GetResxValue( "ntf_RSCurrencyIsNotMatchSCH" ); }
		}
		public static string NTF_PolBankIsNotPolRSRasporyaditel
		{
			get{ return Page_GetResxValue( "ntf_PolBankIsNotPolRSRasporyaditel" ); }
		}

		public static string NTF_SmthIsNotMatchSZ
		{
			get{ return Page_GetResxValue( "ntf_SmthIsNotMatchSZ" ); }
		}
		public static string NTF_SmthIsNotMatchDogovor
		{
			get{ return Page_GetResxValue( "ntf_SmthIsNotMatchDogovor" ); }
		}
		public static string NTF_SmthIsNotMatchPrilozhenie
		{
			get{ return Page_GetResxValue( "ntf_SmthIsNotMatchPrilozhenie" ); }
		}

		public static string NTF_SmthIsNotMatchDogovor2
		{
			get{ return Page_GetResxValue( "ntf_SmthIsNotMatchDogovor2" ); }
		}
		public static string NTF_SmthIsNotMatchPrilozhenie2
		{
			get{ return Page_GetResxValue( "ntf_SmthIsNotMatchPrilozhenie2" ); }
		}

		public static string NTF_SkladPostavshikIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_SkladPostavshikIsNotMatch" ); }
		}
		public static string NTF_SkladPlatelschikIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_SkladPlatelschikIsNotMatch" ); }
		}

		public static string NTF_BSPostavshikIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_BSPostavshikIsNotMatch" ); }
		}
		public static string NTF_BSGOIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_BSGOIsNotMatch" ); }
		}
		public static string NTF_BSPlatelschikIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_BSPlatelschikIsNotMatch" ); }
		}
		public static string NTF_BSGPIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_BSGPIsNotMatch" ); }
		}

		public static string NTF_RSPostavshikIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_RSPostavshikIsNotMatch" ); }
		}
		public static string NTF_RSProdavetsIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_RSProdavetsIsNotMatch" ); }
		}
		public static string NTF_RSPokupatelIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_RSPokupatelIsNotMatch" ); }
		}
		public static string NTF_RSPlatelschikIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_RSPlatelschikIsNotMatch" ); }
		}
		public static string NTF_RSPoluchatelIsNotMatch
		{
			get{ return Page_GetResxValue( "ntf_RSPoluchatelIsNotMatch" ); }
		}

		public static string NTF_RSHranitelIsNotAvailable
		{
			get{ return Page_GetResxValue( "ntf_RSHranitelIsNotAvailable" ); }
		}
		public static string NTF_RSHranitelIsNotChecked
		{
			get{ return Page_GetResxValue( "ntf_RSHranitelIsNotChecked" ); }
		}
		public static string NTF_RSHranitelCardIsNotAvailable
		{
			get{ return Page_GetResxValue( "ntf_RSHranitelCardIsNotAvailable" ); }
		}

		public static string NTF_DocHasNotEForm
		{
			get{ return Page_GetResxValue( "ntf_DocHasNotEForm" ); }
		}
		public static string NTF_DogovorIsNotSignedByAdministrator
		{
			get{ return Page_GetResxValue( "ntf_DogovorIsNotSignedByAdministrator" ); }
		}
		public static string NTF_DocIsNotSigned
		{
			get{ return Page_GetResxValue( "ntf_DocIsNotSigned" ); }
		}
		public static string NTF_DocIsNotFinished
		{
			get{ return Page_GetResxValue( "ntf_DocIsNotFinished" ); }
		}

		public static string ESG_Person_Ks
		{
			get{ return Page_GetResxValue( "ESG_Person_Ks" ); }
		}
		public static string ESG_Person_Inn
		{
			get{ return Page_GetResxValue( "ESG_Person_Inn" ); }
		}
		public static string ESG_Person_Kpp
		{
			get{ return Page_GetResxValue( "ESG_Person_Kpp" ); }
		}
		public static string ESG_Person_Bik
		{
			get{ return Page_GetResxValue( "ESG_Person_Bik" ); }
		}
		public static string ESG_Person_Swift
		{
			get{ return Page_GetResxValue( "ESG_Person_Swift" ); }
		}

		public static string CMD_ShowText
		{
			get{ return Page_GetResxValue( "cmdShowText" ); }
		}

		public static string CMD_EditText
		{
			get{ return Page_GetResxValue( "cmdEditText" ); }
		}

		
	#region Надписи формы редактирования табличной части

		public static string LBL_Ресурс{get{ return Page_GetResxValue( "LBL_Ресурс" ); }}
		public static string LBL_Рус{get{ return Page_GetResxValue( "LBL_Рус" ); }}
		public static string LBL_Лат{get{ return Page_GetResxValue( "LBL_Лат" ); }}
		public static string LBL_ВыборЕдиницыИзмерения{get{ return Page_GetResxValue( "LBL_ВыборЕдиницыИзмерения" ); }}
		public static string LBL_ЕдиницаИзмерения{get{ return Page_GetResxValue( "LBL_ЕдиницаИзмерения" ); }}
		public static string LBL_Эквивалент{get{ return Page_GetResxValue( "LBL_Эквивалент" ); }}
		public static string LBL_Количество{get{ return Page_GetResxValue( "LBL_Количество" ); }}
		public static string LBL_ЦенаБезНДС{get{ return Page_GetResxValue( "LBL_ЦенаБезНДС" ); }}
		public static string LBL_СтавкаНДС{get{ return Page_GetResxValue( "LBL_СтавкаНДС" ); }}
		public static string LBL_СуммаБезНДС{get{ return Page_GetResxValue( "LBL_СуммаБезНДС" ); }}
		public static string LBL_НДС{get{ return Page_GetResxValue( "LBL_НДС" ); }}
		public static string LBL_Всего{get{ return Page_GetResxValue( "LBL_Всего" ); }}
		public static string LBL_Валюта{get{ return Page_GetResxValue( "LBL_Валюта" ); }}
		public static string BTN_Подтверждаю{get{ return Page_GetResxValue( "BTN_Подтверждаю" ); }}
		public static string BTN_НаУдаление{get{ return Page_GetResxValue( "BTN_НаУдаление" ); }}
		public static string BTN_Закрыть{get{ return Page_GetResxValue( "BTN_Закрыть" ); }}
		public static string TTL_Form_ПозицияПретензии{get{ return Page_GetResxValue( "TTL_Form_ПозицияПретензии" ); }}

		


	#endregion

		public static string Page_GetResxValue(string name)
		{
			return System.Web.HttpUtility.HtmlEncode(rc4Page.GetString( name ));
		
		}
		#endregion

		protected void RenderHelpButton( TextWriter w )
		{
			string url = GetHelpUrl();
			if( IsPrintVersion || url == null || url.Length == 0 ) return;

			w.Write( "<input type=\"button\" title='"+Page_GetResxValue("titleHelp")+"' style=\"BACKGROUND: buttonface url(/Styles/information.gif) no-repeat left center; height:25px\" id=\"btRefresh\" onclick=\"if(document.activeElement==this) " );

			RenderJSOpenHelp( w );
			w.Write( "\" value=\" {0}\">", Page_GetResxValue( "cmdHelp" ) );
		}


		protected bool CheckForSysResourceRequest()
		{
			IHttpHandler handler = null;
			//выбор handler'а !!!
			string _rc = Request.QueryString[ "_rc" ];
			if( _rc == null ) return false;
			CreateHandler4SysResource( _rc, ref handler );

			if( handler != null )
			{
				if( this.GetType() == handler.GetType() ) return false;
				handler.ProcessRequest( Context );
			}
			else
				switch( _rc )
				{
                    case "SimilarityData":
                        Stream stSD = typeof(Page).Assembly.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.Resources.SimilarityData.htm");
                        StreamReader rSD = new StreamReader(stSD, Encoding.Default);
                        Response.Write(rSD.ReadToEnd());
						break;

					case "FinalSignConfirm":
						//Response.Write(GetResource("FinalSignConfirm.htm"));
                        Stream stream = typeof(Page).Assembly.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.Resources.FinalSignConfirm.htm");
						StreamReader reader = new StreamReader( stream, Encoding.Default );
						Response.Write( reader.ReadToEnd() );
						break;

					case "DocChangeAlert":
						//Response.Write(GetResource("FinalSignConfirm.htm"));
                        Stream st = typeof(Page).Assembly.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.Resources.DocChangeAlert.htm");
						StreamReader rr = new StreamReader( st, Encoding.Default );
						Response.Write( rr.ReadToEnd() );
						break;

					case "DocNumberAlert":
                        Stream stN = typeof(Page).Assembly.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.Resources.DocNumberAlert.htm");
						StreamReader rrN = new StreamReader( stN, Encoding.Default );
						Response.Write( rrN.ReadToEnd() );
						break;

					case "Docs.SignAs.htm":
						//Response.Write(GetResource("FinalSignConfirm.htm"));
                        Stream s1 = typeof(Page).Assembly.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.Resources.Docs.SignAs.htm");
						StreamReader r1 = new StreamReader( s1, Encoding.Default );
						Response.Write( r1.ReadToEnd() );
						break;
					case "std":
						//генерируется пустое окошко
						//в которое из родительской формы передается массив	arr, где
						//arr[0] XmlDocument
						//arr[1] число для поиска блока текста Form/Arg[@id=12]
						//текст из этого элемента и загружается как html контент окна

						Response.Write( @"
<base target = '_self'>
<script language=""javascript"">
<!--
document.write(dialogArguments[0].selectSingleNode('Form/Arg[@id=\""'+dialogArguments[1]+'\""]').text);
-->
</script>
" );
						break;

					default:
						Response.Write( "handler for <i>" + _rc + "</i> is not defined" );
						break;
				}

			Response.End();
			return true;
		}


		protected virtual void CreateHandler4SysResource( string key, ref IHttpHandler handler )
		{
			switch( key )
			{
				case "icon":
					handler = new IconHandler();
					break;
				case "script":
					handler = new PageScriptHandler();
					break;
				case "barcode":
					handler = new DocumentBarCodeHandler();
					break;
				case "config":
					handler = new ConfigHandler();
					break;
				case "sample":
					handler = new SamplePage();
					break;
				case "export1sdict":
					handler = new Export1SDictPage();
					break;
				case "exportScadict":
					handler = new ExportScaDictPage();
					break;
				case "dvopener":
					handler = new DVOpenerPage();
					break;
				case "error":
					handler = new ErrorHandler();
					break;
				case "linkedDoc":
					handler = new LinkedDocPage();
					break;
			}
		}


		protected string GetMonthValue( DataRow row, string columnName )
		{
			if( row.IsNull( columnName ) ) return "";
			return ( (DateTime) row[ columnName ] ).ToString( "yyyyMM" );
		}


		protected string GetDateValue( DataRow row, string columnName )
		{
			if( row.IsNull( columnName ) ) return "";
			return Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( (DateTime) row[ columnName ] );
		}


		protected string GetNumberValue( DataRow row, string columnName, int minScale, int maxScale, string groupSeparator )
		{
			if( row.IsNull( columnName ) ) return "";
			return Number.FormatNumber( Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( System.Convert.ToDecimal( row[ columnName ] ), maxScale ), minScale, maxScale, groupSeparator );
		}

		#region Rendering values

		protected void RenderListValue( TextWriter w, string key, string list, char itemsSeparator, char pairSeparator )
		{
			string pattern = string.Format( "(?:^|{1}){0}{2}([^{1}]+)(?:{1}|$)", key, itemsSeparator, pairSeparator );

			Match m = Regex.Match( list, pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline );

			if( m.Success ) w.Write( m.Groups[ 1 ].Value );
			else w.Write( "#" + key );
		}


		public static void RenderStringMasked( TextWriter w, string value, string mask )
		{
			char[] m = mask.ToCharArray();
			char[] d = value.ToCharArray();
			char[] b = new char[m.Length + d.Length];

			int mi = 0;
			char mc;
			int di = 0;
			int bi = 0;
			while( di < d.Length )
			{
				mc = mi < m.Length ? m[ mi++ ] : '#';
				b[ bi++ ] = mc == '#' ? d[ di++ ] : mc;
			}
			w.Write( b, 0, bi );
		}


		public void RenderButtonReturn( TextWriter w, string returnValue )
		{
			w.Write( "<img src=\"/styles/BackToList.gif\" style=\"vertical-align:middle;\"" );

			w.Write( " onkeydown=\"" );
			w.Write( "if(event.keyCode==13||event.keyCode==32)" );
			w.Write( "doSrvCmd('ReturnFromDialog','{0}');", returnValue );
			w.Write( "\"" );

			w.Write( " onclick=\"" );
			w.Write( "doSrvCmd('ReturnFromDialog','{0}');", returnValue );
			w.Write( "\"" );

			w.Write( " style=\"padding-right:4px;\" tabindex=\"0\" />" );
		}


		public void RenderButtonSync1S( TextWriter w, string _entity )
		{
			w.Write( "<img src=\"/styles/BackToList.gif\" style=\"vertical-align:middle;\" onclick=\"showWait();setTimeout('doSrvCmd(\\'Sync1S\\',\\'{0}\\');',0);\" style=\"padding-right:4px;\" tabindex=\"0\" />", _entity );
		}


		/// <summary>
		/// Рендеринг нижней подписи контрола
		/// </summary>
		/// <param name="w">Исходный поток для записи HTML - кода</param>
		/// <param name="ntf">Список подписей контрола</param>
		public void RenderNtf( TextWriter w, ArrayList ntf )
		{
			RenderNtf( w, ntf, "red" );
		}


		/// <summary>
		/// Рендеринг нижней подписи контрола
		/// </summary>
		/// <param name="w">Исходный поток для записи HTML - кода</param>
		/// <param name="ntf">Список подписей контрола</param>
		/// <param name="color">Цвет отображения подписей</param>
		public void RenderNtf( TextWriter w, ArrayList ntf, string color )
		{
			int n = ntf.Count;
			string n4check = "";
			if( n > 0 )
			{
				w.Write( "<div style=\"color:{0};font-size:7pt;font-family:Verdana;font-weight:normal;\">", color );
			}
			for( int i = 0; i < n; i++ )
			{
				n4check = (string) ntf[ i ];
				if( n4check.IndexOf( "<ns>" ) != -1 )
				{
					n4check = n4check.Remove( 0, 4 );
					n4check = " - " + n4check.Replace( "<ns>", "<br> - " );
					w.Write( n4check );
				}
				else
				{
					if( i > 0 )
					{
					    w.Write( "<BR>" );
                        w.Write(" - ");
					}
					//HttpUtility.HtmlEncode( (string) ntf[ i ], w );
					w.Write( (string) ntf[ i ] );
				}
			}
			if( n > 0 ) w.Write( "</div>" );
		}


		public void RenderMsg( TextWriter w, ArrayList msg)
		{
			int n = msg.Count;
			if( n > 0 )
				w.Write( "<div style=\"font-size:8pt;font-family:Verdana;font-weight:normal;\">" );

			for( int i = 0; i < n; i++ )
			{
				if( i > 0 ) w.Write( "<BR>" );
				HttpUtility.HtmlEncode( (string) msg[ i ], w );
			}
			if( n > 0 ) w.Write( "</div>" );

		}
		#endregion

		private void ShowDialogException( Exception ex )
		{
			StringWriter w = new StringWriter();
			RenderDialogException( w, ex );
			string style = "dialogWidth:600px;dialogHeight:240px;help:0;resizable:1;scroll:0;status:0";

			JS0.Write( "var arr=new Array();arr[0]=frmXml;arr[1]={0};", JSArgs.Add( w.ToString() ) );
			JS0.Write("window.showModalDialog('?_rc=std',arr,{0});", AddJSArg( style ) );
		}

		private void RenderDialogException( TextWriter w, Exception ex )
		{
			RenderDialogException( w, ex, true );
		}


		private void RenderDialogException( TextWriter w, Exception ex, bool close )
		{
			if( ex == null ) ex = new Exception( "undefined exception" );

			w.Write( "<html>" );
			w.Write( "<head>" );
			w.Write( "<title>Ошибка</title>" );

			w.Write( "<style>td { cursor: default; }</style>" );

			w.Write( @"<script language=""javascript"">

function toClipboard()
{
	if(event.ctrlKey&&(event.keyCode==45||event.keyCode==67))
		if(window.clipboardData && clipboardData.setData )
		{
			var s=document.all('msg').innerText;
			if (document.all('dtl')) s+='\r\n\r\n'+document.all('dtl').innerText
			clipboardData.setData('Text',s);
		}
}
document.attachEvent('onkeydown',toClipboard);

function showDetails()
{
	document.all('details0').style.display='none';document.all('details1').style.display='block';
}
function hideDetails()
{
	document.all('details0').style.display='block';document.all('details1').style.display='none';
}
</script>" );

			w.Write( "</head>" );

			w.Write( "<body onSelectStart=\"return false;\" style=\"BACKGROUND-COLOR: #efefef; MARGIN: 0px;OVERFLOW: hidden\"  >" );

			w.Write( "<table width=\"100%\" height=\"100%\"><tr><td><img src=\"/styles/ErrorHand.gif\"></td><td width=\"100%\" style='font-family:verdana;font-size:9pt;' id=\"msg\">" );
            w.Write(HttpUtility.HtmlEncode(ex.GetBaseException().Message.Replace(_MSG_TRIGGER_ROLLBACK_RU, "").Replace(_MSG_TRIGGER_ROLLBACK_EN, "")).Replace("\n", "<br>"));
			w.Write( "</td></tr><tr><td colspan=\"2\" width=\"100%\" height=\"100%\" valign=\"top\">" );

			w.Write( "<div style=\"OVERFLOW: auto; width: 100%; HEIGHT: 100%;font-family:verdana;font-size:8pt;\">" );

			w.Write( "<div style=\"display:block;\" id=\"details0\">" );
			w.Write( "<a style=\"color:blue;\" href=\"javascript:showDetails();\">показать детали</a><br>" );
			w.Write( "</div>" );

			w.Write( "<div style=\"display:none;\" id=\"details1\" >" );

			w.Write( "<a style=\"color:blue;\" href=\"javascript:hideDetails();\">скрыть детали</a><br>" );

			w.Write( "<div id=\"dtl\">" );
			try
			{
				if( ex is DetailedException )
					w.Write( "<br><br><pre>\tDetails:<br>" + ( (DetailedException) ex ).GetExtendedDetails() + "</pre>" );
				else
					w.Write( "<pre>" + HttpUtility.HtmlEncode( ex.StackTrace ) + "</pre>" );
			}
			catch{}

			w.Write( "</div>" );

			w.Write( "</div>" );
			w.Write( "</div>" );

			w.Write( "</td></tr><tr><td colspan=\"2\" align=\"center\" >" );

			if( close ) w.Write( "<INPUT type=\"button\" value=\"OK\" tabIndex=\"1\" onclick=\"window.close();\" style=\"width:80px;\">" );

			w.Write( "</td></tr></table>" );

			w.Write( "</body>" );
			w.Write( "</html>" );
		}


		protected void ShowDialogOnCheckNotifications( Hashtable ht, ref bool critical )
		{
			ArrayList keys = new ArrayList( ht.Count );
			foreach( string key in ht.Keys ) keys.Add( key );
			keys.Sort();

			OnCheckNotification[] ntfs = new OnCheckNotification[keys.Count];
			for( int i = 0; i < ntfs.Length; i++ )
			{
				ntfs[ i ] = (OnCheckNotification) ht[ keys[ i ] ];
				critical |= ntfs[ i ].Critical;
			}

			StringWriter w = new StringWriter();
			RenderDialogOnCheckNotifications( w, ntfs, critical );
			string style = "dialogWidth:450px;dialogHeight:340px;help:0;resizable:1;scroll:0;status:0";

			JS.Write( "var arr=new Array();arr[0]=frmXml;arr[1]={0};", JSArgs.Add( w.ToString() ) );
			JS.Write("window.showModalDialog('?_rc=std',arr,{0});", AddJSArg( style ) );
		}


		private void RenderDialogOnCheckNotifications( TextWriter w, OnCheckNotification[] ntfs, bool critical )
		{
			w.Write( "<html>" );
			w.Write( "<head>" );
			w.Write( "<title>Ошибка ввода</title>" );
			w.Write( "</head>" );

			w.Write( "<body style=\"BACKGROUND-COLOR: #efefef; MARGIN: 0px;OVERFLOW: hidden\">" );
			w.Write( "<table width=\"100%\" height=\"100%\"><tr><td>" );

			/*
			w.Write("<tr>");
			w.Write("<td><img src=\"/styles/ErrorHand.gif\"></td>");
			w.Write("<td style='font-family:verdana;font-size:9pt;'>");
			w.Write(ex.Message);
			w.Write("</td>");
			w.Write("</tr>");
			*/

			w.Write( "<tr><td colspan=\"2\" width=\"100%\" height=\"100%\" valign=\"top\">" );
			w.Write( "<div  style=\"OVERFLOW: auto; width: 100%; HEIGHT: 100%;font-family:verdana;font-size:8pt;\">" );

			w.Write( "<table style=\"padding:10px\">" );

			foreach( OnCheckNotification ntf in ntfs )
			{
				w.Write( "<tr><td style=\"background-color:{0};\">", ntf.Critical ? "red" : "yellow" );
				w.Write( ntf.Message );
				w.Write( "</td></tr>" );
			}

			w.Write( "</table>" );

			w.Write( "</div>" );
			w.Write( "</td></tr>" );

			w.Write("<tr><td colspan=\"2\" align=\"center\" >");

			w.Write("<INPUT type=\"button\" value=\"Отмена\" tabIndex=\"2\" onclick=\"window.close();\" style=\"width:80px;\"/>");
			if(!critical) w.Write("<INPUT type=\"button\" value=\"Сохранить\" tabIndex=\"1\" onclick=\"window.close();\" style=\"width:80px;\"/>");


			w.Write("</td></tr>");
			w.Write("</table>");
			w.Write("</body>");
			w.Write("</html>");

		}


		public void ShowDialog( string htmlStruct )
		{
			ShowDialog( htmlStruct, "450", "340" );
		}


		public void ShowDialog( string htmlStruct, string width, string height )
		{
			StringWriter w = new StringWriter();
			RenderDialog( w, htmlStruct );
			string style = "dialogWidth:450px;dialogHeight:340px;help:0;resizable:1;scroll:0;status:0";

			JS.Write( "var arr=new Array();arr[0]=frmXml;arr[1]={0};", JSArgs.Add( w.ToString() ) );
			JS.Write("var r = window.showModalDialog('?_rc=std',arr,{0});", AddJSArg( style ) );
			JS.Write( "if (r!=null) {doSrvCmd('returnDialogValue', r);}" );
		}


		private void RenderDialog( TextWriter w, string htmlStruct )
		{
			w.Write( "<html>" );
			w.Write( "<head>" );
			w.Write( "<title>Вопрос</title>" );
			w.Write( "</head>" );

			w.Write( "<body style=\"BACKGROUND-COLOR: #efefef; MARGIN: 0px;OVERFLOW: hidden\">" );

			w.Write( htmlStruct );
			//w.Write("<table width=\"100%\" height=\"100%\"><tr><td>");
			//
			//
			//w.Write("<tr><td colspan=\"2\" width=\"100%\" height=\"100%\" valign=\"top\">");
			//w.Write("<div  style=\"OVERFLOW: auto; width: 100%; HEIGHT: 100%;font-family:verdana;font-size:8pt;\">");
			//
			//w.Write("<table style=\"padding:10px\">");
			//
			//
			//w.Write("</table>");
			//
			//
			//w.Write("</div>");
			//w.Write("</td></tr>");
			//
			//w.Write("<tr><td colspan=\"2\" align=\"center\" >");
			//
			//w.Write("<INPUT type=\"button\" value=\"Отмена\" tabIndex=\"2\" onclick=\"window.close();\" style=\"width:80px;\">");
			//w.Write("<INPUT type=\"button\" value=\"Сохранить\" tabIndex=\"1\" onclick=\"window.close();\" style=\"width:80px;\">");
			//
			//
			//w.Write("</td></tr>");
			//w.Write("</table>");
			w.Write( "</body>" );
			w.Write( "</html>" );
		}


		public TableRow AddNewRow( params HTML_TCell[] args )
		{
			TableRow row = new TableRow();
			for( int i = 0; i < args.Length; i++ )
				row.Cells.Add( args[ i ] );
			return row;
		}


		public static Page GetFromContext()
		{
			Page page = null;
			HttpContext cnt = HttpContext.Current;
			if( cnt.Handler != null && cnt.Handler is Page ) page = (Page) cnt.Handler;
			return page;
		}


		public class DialogReturn
		{
			private bool success;
			private string returnValue;
			private string dlgRez;
			private string retVal;
			private int id;


			public bool Success
			{
				get { return success; }
			}

			public int Code
			{
				get { return id; }
			}


			public string ReturnValue
			{
				get { return returnValue; }
			}

			public string DlgRez
			{
				get { return dlgRez; }
			}

			public string RetVal
			{
				get { return retVal; }
			}


			internal DialogReturn( string returnValue, string dlgRez, string retVal )
			{
				this.returnValue = returnValue;
				this.dlgRez = dlgRez;
				this.retVal = retVal;

				success = false;

				Match m;

				m = Regex.Match( returnValue, @"^\d+" );
				if( m.Success )
				{
					id = int.Parse( m.Value );
					success = true;
				}

				if( dlgRez.Equals( "1" ) )
				{
					m = Regex.Match( retVal, @"^\d+" );
					if( m.Success )
					{
						id = int.Parse( m.Value );
						success = true;
					}

				}
			}
		}


		public class ClientInfoClass
		{
			private int dialogWidth = 0;
			private int dialogHeight = 0;
			private int dialogTop = 0;
			private int dialogLeft = 0;
			private bool altKey = false;
			private bool altLeft = false;
			private bool ctrlKey = false;
			private bool ctrlLeft = false;
			private bool shiftKey = false;
			private bool shiftLeft = false;


			public bool IsDialog
			{
				get { return dialogWidth > 0; }
			}

			public int DialogWidth
			{
				get { return dialogWidth; }
			}

			public int DialogHeight
			{
				get { return dialogHeight; }
			}

			public int DialogTop
			{
				get { return dialogTop; }
			}

			public int DialogLeft
			{
				get { return dialogLeft; }
			}

			public bool AltKey
			{
				get { return altKey; }
			}

			public bool AltLeft
			{
				get { return altLeft; }
			}

			public bool CtrlKey
			{
				get { return ctrlKey; }
			}

			public bool CtrlLeft
			{
				get { return ctrlLeft; }
			}

			public bool ShiftKey
			{
				get { return shiftKey; }
			}

			public bool ShiftLeft
			{
				get { return shiftLeft; }
			}


			public bool LeftAltCtrlShift
			{
				get { return altLeft && ctrlLeft && shiftLeft; }
			}


			public ClientInfoClass( XmlElement el )
			{
				Match m;
				string[] rect = el.GetAttribute( "rect" ).Split( ',' );

				m = Regex.Match( rect[ 0 ], "^(\\d+)$" );
				if( m.Success ) dialogLeft = int.Parse( m.Groups[ 1 ].Value );
				m = Regex.Match( rect[ 1 ], "^(\\d+)$" );
				if( m.Success ) dialogTop = int.Parse( m.Groups[ 1 ].Value );
				m = Regex.Match( rect[ 2 ], "^(\\d+)px$" );
				if( m.Success ) dialogWidth = int.Parse( m.Groups[ 1 ].Value );
				m = Regex.Match( rect[ 3 ], "^(\\d+)px$" );
				if( m.Success ) dialogHeight = int.Parse( m.Groups[ 1 ].Value );

				m = Regex.Match( el.GetAttribute( "event_altKey" ), "^-1$" );
				if( m.Success ) altKey = true;
				m = Regex.Match( el.GetAttribute( "event_altLeft" ), "^-1$" );
				if( m.Success ) altLeft = true;
				m = Regex.Match( el.GetAttribute( "event_ctrlKey" ), "^-1$" );
				if( m.Success ) ctrlKey = true;
				m = Regex.Match( el.GetAttribute( "event_ctrlLeft" ), "^-1$" );
				if( m.Success ) ctrlLeft = true;
				m = Regex.Match( el.GetAttribute( "event_shiftKey" ), "^-1$" );
				if( m.Success ) shiftKey = true;
				m = Regex.Match( el.GetAttribute( "event_shiftLeft" ), "^-1$" );
				if( m.Success ) shiftLeft = true;
			}
		}


		public class ShareClass
		{
			private string[] arr = new string[100];
			private int i = -1;


			public int SetItem( string s )
			{
				i++;
				if( i == arr.Length ) i = 0;

				arr[ i ] = s;
				return i;
			}


			public string GetItem( int i )
			{
				return arr[ i ];
			}
		}


		public class UserSettingsClass
		{
			private Hashtable ht = new Hashtable();


			public string this[ string key ]
			{
				get { return (string) ht[ key + "-" + WindowsIdentity.GetCurrent().Name ]; }
				set { ht[ key + "-" + WindowsIdentity.GetCurrent().Name ] = value; }
			}
		}


		public virtual void RenderTitle( TextWriter w )
		{
		}


		public virtual void RenderBody( TextWriter w )
		{
		}


		public virtual void Render2( TextWriter w )
		{
			w.Write( "<html>" );

			//ТЕСТ
			RenderClientCode( w ); //поднимаем скрипты наверх
			//ТЕСТ

			w.Write( "\n<head>" );
			//заголовок
			w.Write( "\n<title>" );
			RenderTitle( w );
			w.Write( "</title>" );

			//стили
			w.Write( "<style type=\"text/css\">" );
			w.Write( Styles.ToString() );
			w.Write( "\n</style>" );

			w.Write( "\n</head>" );

			w.Write( "\n<body>" );
			RenderBody( w );
			//

			//скрипт
			//			RenderClientCode(w); //поднимаем скрипты наверх

			w.Write( "\n</body>" );
			w.Write( "\n</html>" );
		}


		public void Refresh( string ctrlID, RenderDelegate dlg )
		{
			StringWriter w = new StringWriter();
			dlg( w );
			JS.Write( "if(document.all('{0}'))document.all('{0}').innerHTML={1};", ctrlID, AddJSArg( w.ToString() ) );
		}


		public ArrayList listeners = new ArrayList();

		#region RENDERERS

		protected DocRenderer rndDoc;
        protected EquipmentRenderer rndEquip;
		protected ResourceRenderer rndResource;
		protected EmployeeRenderer rndEmployee;
		protected SkladRenderer rndSklad;
		protected PersonRenderer rndPerson;
		protected ShipmentRenderer rndShipment;


		private void InitRenderers()
		{
			//инициализация для исключения nullreference ошибок at designtime
			try
			{
				//if(Kesco.Lib.Web.DataObjectModel.Env.Resources==null) Kesco.Lib.Web.DataObjectModel.Env.Init4Test();

				//System.ComponentModel.d
				if( Env.Docs != null )
				{
					rndDoc = new DocRenderer();
					rndShipment = new ShipmentRenderer();
				}
				if( Env.Resources != null ) rndResource = new ResourceRenderer();
				rndEmployee = new EmployeeRenderer();
                rndEquip = new EquipmentRenderer();

				if( Env.Persons != null )
				{
					rndPerson = new PersonRenderer();
					rndSklad = new SkladRenderer();
				}

			}
			catch( Exception ex )
			{
				throw new Exception( ex.ToString() );
			}
		}


		/*
		 * В этот регион вынесены все функции, которые надо пустить через (объектную модель рендереров)
		 *
		 */


		protected void RenderWeselHTML( TextWriter w, string _wesels, string _name, bool readOnly )
		{
			new EntityListRenderer( new WeselRenderer(), _name, readOnly ).Render( w, _wesels );
		}


		protected void RenderEmplHTML( TextWriter w, string _empls, string _name, bool readOnly )
		{
			new EntityListRenderer( new EmployeeRenderer(), _name, readOnly ).Render( w, _empls );
		}


		protected void RenderPlaceHTML( TextWriter w, string _places, string _name, bool readOnly )
		{
			new EntityListRenderer( new PlaceRenderer(), _name, readOnly ).Render( w, _places );
		}


		protected void RenderSkladHTML( TextWriter w, string _sklads, string _name, bool readOnly )
		{
			new EntityListRenderer( new SkladRenderer(), _name, readOnly ).Render( w, _sklads );
		}


		protected void RenderPersonHTML( TextWriter w, string _persons, string _name, bool readOnly )
		{
			new EntityListRenderer( new PersonRenderer(), _name, readOnly ).Render( w, _persons );
		}


		protected void RenderPersonHTML( TextWriter w, string _persons, string _name, string _date, bool readOnly )
		{
			new EntityListRenderer( new PersonRenderer(_date), _name, readOnly ).Render( w, _persons );
		}


		protected void RenderThemeHTML( TextWriter w, string _themes, string _name, bool readOnly )
		{
			new EntityListRenderer( new ThemeRenderer(), _name, readOnly ).Render( w, _themes );
		}


		protected void RenderBProjectHTML( TextWriter w, string _bProjects, string _name, bool readOnly )
		{
			new EntityListRenderer( new BProjectRenderer(), _name, readOnly ).Render( w, _bProjects );
		}


		protected void RenderDocHTML( TextWriter w, string _docs, string _name, bool readOnly )
		{
			new EntityListRenderer( new DocRenderer(), _name, readOnly ).Render( w, _docs );
		}


		protected void RenderBudgetHTML( TextWriter w, string _docs, string _name, bool readOnly )
		{
			new EntityListRenderer( new BudgetRenderer(), _name, readOnly ).Render( w, _docs );
		}


		protected void RenderResourceHTML( TextWriter w, string _resources, string _name, bool readOnly )
		{
			new EntityListRenderer( new ResourceRenderer(), _name, readOnly ).Render( w, _resources );
		}


		public static void RenderKolichestvo( TextWriter w, string _Kolichestvo, Business.V2.Resources.Resource Resource, string _Uint )
		{
			decimal num = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Kolichestvo );
			int scale = Resource.GetScale4Unit( _Uint, 3 );
			string s = ( num - decimal.Truncate( num ) ).ToString();
			s = s.Replace( "-", "" );
			while( s.EndsWith( "0" ) )
				s = s.Remove( s.Length - 1, 1 );

			w.Write( num.ToString( "N" + Math.Max( s.Length - 2, scale ) ) );
		}


		public static void RenderNumber( TextWriter w, string _number, int scale )
		{
			NumberRenderer rndNumber = new NumberRenderer( scale, scale, " " );
			rndNumber.Render( w, _number );
		}

		public static void RenderNumber( TextWriter w, string _number, int scale, string groupSeparator )
		{
			NumberRenderer rndNumber = new NumberRenderer( scale, scale, groupSeparator );
			rndNumber.Render( w, _number );
		}


		public static void RenderNumber( TextWriter w, string _number, int minScale, int maxScale, string groupSeparator )
		{
			NumberRenderer rndNumber = new NumberRenderer( minScale, maxScale, groupSeparator );
			rndNumber.Render( w, _number );
		}


		public virtual void RenderLink( TextWriter w, string id, string url )
		{
			if( !isPrintVersion )
				w.Write( "<A href=\"{0}{1}\" target=\"_blank\">", url, $"{(url.Contains("?")?"&":"?")}id={id}");
		}


		public virtual void RenderLinkDelivery( TextWriter w, string id )
		{
			w.Write( @"<a href=""#"" onclick=""OpenSimpleWindow('{0}','{1}','{2}');"">",
				Env.DocsParameters[ "delivery_form" ], id, "edit=1" );
		}


		public virtual void RenderLinkShipment( TextWriter w, string id )
		{
			rndShipment.RenderLink( w, id );
		}


		public virtual void RenderLinkPerson( TextWriter w, string id )
		{
			rndPerson.RenderLink( w, id );
		}


		public virtual void RenderLinkSklad( TextWriter w, string id )
		{
			rndSklad.RenderLink( w, id );
		}

        public virtual void RenderLinkEmployee(TextWriter w, string id, string tabIndex, string className, string title)
        {
            rndEmployee.RenderLink(w, id, tabIndex, className, title);
        }

		public virtual void RenderLinkEmployee( TextWriter w, string id )
		{
			rndEmployee.RenderLink( w, id );
		}

        public virtual void RenderLinkEquipment(TextWriter w, string id, string className, string title)
        {
            rndEquip.RenderLink(w, id, className, title);
        }

		public virtual void RenderLinkEmployee( TextWriter w, string id, string tabIndex )
		{
			rndEmployee.RenderLink( w, id, tabIndex );
		}


		public virtual void RenderLinkDoc( TextWriter w, string id )
		{
			rndDoc.RenderLink( w, id );
		}

		public virtual void RenderLinkRWNakl( TextWriter w, string _number )
		{
			rndDoc.RenderLinkRWNakl( w, _number );
		}

		public void RenderRedLinkDoc( TextWriter w, string id )
		{
			rndDoc.RenderRedLink( w, id );
		}


		public virtual void RenderLinkResource( TextWriter w, string id )
		{
			rndResource.RenderLink( w, id );
		}


		public virtual void RenderLinkResource( TextWriter w, string id, string tabIndex )
		{
			rndResource.RenderLink( w, id, tabIndex );
		}


		public virtual void RenderLinkEnd( TextWriter w )
		{
			rndResource.RenderLinkEnd( w );
		}


		protected virtual void Render( TextWriter w, Kesco.Lib.Web.Corporate.Employee empl )
		{
			rndEmployee.Render( w, empl._ID );
		}


		protected virtual void RenderPersonValue( TextWriter w, string key, Kesco.Lib.Web.DBManager.DSO dso )
		{
			rndPerson.Render( w, key );
		}


		protected virtual void RenderResourceValue( TextWriter w, string key, Kesco.Lib.Web.DBManager.DSO dso )
		{
			rndResource.Render( w, key );
		}


		protected virtual void RenderDiv( string html, string divId )
		{
			JS.Write( "document.all('{1}').innerHTML={0};", AddJSArg( html ), divId );
		}


		protected virtual void RenderDiv( TextWriter w, string divId )
		{
			RenderDiv( w.ToString(), divId );
		}


		protected virtual void CloseForm( string ret )
		{
			JS.Write( "window.returnValue='{0}';window.close();", ret );
		}

		#endregion
	}
}