using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;
using Kesco.Lib.Web.DBManager;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Xml;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Collections.Generic;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
    public enum DocDirs
	{
		Undefined = 0,
		In = 1,
		Out = 2
	}


	public struct SaveParams
	{
		/// <summary>
		/// 1 - надо проверить данные документа на корректность
		/// </summary>
		public string check4save;
		/// <summary>
		/// 1 - надо проверять данные перед подписанием (и выдавать окна)
		/// </summary>
		public string check4sign;
		/// <summary>
		/// код документа, который перезаписываем, либо ""
		/// </summary>
		public string saveAs;
		/// <summary>
		/// спрашивать можно ли перезаписать данные эл.формы
		/// </summary>
		public string ask4rewriting;
		/// <summary>
		/// если длина >0 надо подписать после сохранения
		/// </summary>
		public string signType;
		/// <summary>
		/// код сотрудника за которого подписыываем.
		/// 0 - обычная подпись; 1 - финальная
		/// </summary>
		public string signEmployee4;
		/// <summary>
		/// 1 - изначально ведется сохранение нового документа (в url отсутствует код, если форма не в DocView после сохранения надо будет открыть в DocView
		/// </summary>
		public string newDoc;
		/// <summary>
		/// 1 - надо выяснить какие права надо дать сотрудникам при добавлении документов-оснований
		/// </summary>
		public string rights;
		/// <summary>
		/// 1 - показать SQL запрос
		/// </summary>
		public string test;
		/// <summary>
		/// 1 - рассылать сообщения после сохранения/подписания
		/// </summary>
		public string sendMessage;
		/// <summary>
		/// Проверка на изменение документа другим в момент редактирования
		/// </summary>
		public string check4changed;

		/// <summary>
		/// Проверка, если номер документа не пустой и содержит цифры
		/// </summary>
		public string check4number;

		/// <summary>
		/// Перегружаем станицу после сохранения
		/// </summary>
		public string reloadOnSave;
		/// <summary>
		/// сохранение с удалением подписей.... если нет завершающей подписи
		/// </summary>
		public string forseSave;
		/// <summary>
		/// Подписываем документ 0-обычное сохранение; 1-добавлена подпись
		/// </summary>
		public string signDoc;

		/// <summary>
		/// документ редактирумый
		/// </summary>
		public string editable;

		/// <summary>
		/// показывать сообщение об изменении
		/// </summary>
		public bool showChangedActionDialog;

        public static Hashtable HTFromElCmd(XmlElement el)
        {
            Hashtable ht = new Hashtable();
                        
            if ( !el.HasAttribute("arg17")) return null;

            string[] arg = el.GetAttribute("arg17").Split(';');//Не нашел где назначается arg17
            string[] arg_props = null;

            for (int i = 0; i < arg.Length; i++)
            {
                arg_props = arg[i].Split(':');

                if (arg_props.Length > 1)
                    ht.Add(arg_props[0], arg_props[1]);

                arg_props = null;
            }

            return ht.Count == 0 ? null : ht;
        }
		public static SaveParams FromElCmd( XmlElement el )
		{
			SaveParams p=new SaveParams();
			p.check4save = el.GetAttribute( "arg0" );
			p.check4sign = el.GetAttribute( "arg1" );
			p.saveAs = el.GetAttribute( "arg2" );
			p.ask4rewriting = el.GetAttribute( "arg3" );
			p.signType = el.GetAttribute( "arg4" );
			p.signEmployee4 = el.GetAttribute( "arg5" );
			p.newDoc = el.GetAttribute( "arg6" );
			p.rights = el.GetAttribute( "arg7" );
			p.test = el.GetAttribute( "arg8" );
			if (p.signEmployee4.Length>0 && p.signEmployee4.IndexOf(":")>0)
			{
				string[] sm=p.signEmployee4.Split(':');
				if (sm.Length>1)
				{
					p.signEmployee4=sm[0];
					p.sendMessage=sm[1];
				}
				else
					p.sendMessage = el.GetAttribute( "arg9" );
			}
			else
				p.sendMessage = el.GetAttribute( "arg9" );

			p.check4changed = el.GetAttribute( "arg10" );
			p.reloadOnSave = el.GetAttribute( "arg11" );
			p.forseSave = el.GetAttribute( "arg12" );
			p.signDoc = el.GetAttribute( "arg13" );
			p.editable = el.GetAttribute( "arg14" );
			p.check4number = el.GetAttribute( "arg15" );
			p.showChangedActionDialog = Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(el.GetAttribute( "arg16" ));

			return p;
		}


		public SaveParams GetRaw()
		{
			SaveParams raw = new SaveParams();
			raw.check4save = "'" + check4save + "'";
			raw.check4sign = "'" + check4sign + "'";
			raw.saveAs = "'" + saveAs + "'";
			raw.ask4rewriting = "'" + ask4rewriting + "'";
			raw.signType = "'" + signType + "'";
			raw.signEmployee4 = "'" + signEmployee4 + "'";
			raw.newDoc = "'" + newDoc + "'";
			raw.rights = "'" + rights + "'";
			raw.test = "'" + test + "'";
			raw.sendMessage = "'" + sendMessage + "'";
			raw.check4changed = "'" + check4changed + "'";
			raw.check4number = "'" + check4number + "'";
			raw.reloadOnSave = "'" + reloadOnSave + "'";
			raw.forseSave = "'" + forseSave + "'";
			raw.signDoc = "'" + signDoc + "'";
			raw.editable = "'" + editable + "'";
			raw.showChangedActionDialog = showChangedActionDialog;
			return raw;
		}


		public void Render( TextWriter w )
		{
			GetRaw().RenderRaw( w );
		}


		public void RenderRaw( TextWriter w )
		{
			w.Write( "{" );

            w.Write("var sm= sm==null?{9}:sm; var r= r==null?r:r; var fs = r!=3?{12}:'1'; doSrvCmd('" + (saveAs.Length > 0 && saveAs.Equals("rez.value")?"PrepareUserConfirm":"SaveInternal")+"',{0},{1},{2},{3},{4},{5},{6},{7},{8},sm,{10},{11},fs,{13},{14},{15},{16});", 
                    new object[]
                        {   check4save,     //0
                            check4sign,     //1
                            saveAs,         //2
                            ask4rewriting,  //3
                            signType,       //4
                            signEmployee4,  //5
                            newDoc,         //6
                            rights,         //7
                            test,           //8
                            sendMessage,    //9
                            check4changed,  //10
                            reloadOnSave,   //11
                            forseSave,      //12
                            signDoc,        //13
                            editable,       //14
                            check4number,   //15
                            showChangedActionDialog ? "1" : "0" //16
                        });
			w.Write( "}" );
		}
	}


	/// <summary>
	/// Базовый класс, для форм документов - загрузка/сохранение документа
	/// </summary>
	public class DocPage : EntityPage
	{
		public static ResourceManager rc4DocPage = new ResourceManager( typeof( DocPage ) );
        protected static string makeLinkUrl = Settings.doc_makelink + "?parentID={0}&childID={1}&fieldID={2}";

		/// <summary>
		/// страница открыта в DocView
		/// </summary>
		private bool isInDocView = false;
		/// <summary>
		/// не выводить блок с подписями на ЭФ
		/// </summary>
		private bool noSign = false;
		/// <summary>
		/// Перезагружать в docview
		/// </summary>
		private bool openInDocView = true;
		/// <summary>
		/// страница открыта в DocView с параметром
		/// </summary>
		private string inDocViewParam = "";
		/// <summary>
		/// port
		/// </summary>
		private string inDocViewPort = "";
		/// <summary>
		/// ip-адрес
		/// </summary>
		private string inDocViewIpAddress = "";
		/// <summary>
		/// дополнительные URL параметры для перезагрузки страницы
		/// </summary>
		protected string Url4ReloadParams = "";

		/// <summary>
		/// номер поколения формы
		/// </summary>
		protected int generationNumber = 0;

		protected string _currentperson = "";
		protected DocDirs docdir = DocDirs.Undefined;

		/// <summary>
		/// Обязательность номера документа
		/// </summary>
		protected virtual bool numberRequired
		{
			get { return false; }
		}
		/// <summary>
		/// Контрол редактирования номера ReadOnly
		/// </summary>
		protected bool numberReadOnly = false;
		/// <summary>
		/// У документа нет номера - признак, связанный с соответствующим чек-боксом
		/// </summary>
		protected bool numberNotExists = false;

		protected KescoControl ctrlBeforeNumber;
		protected KescoControl ctrlAfterNumber;

		/// <summary>
		/// Контрол выбора даты документа
		/// </summary>
		protected V3.Date DocDate;
		/// <summary>
		/// Контрол для ввода названия документа
		/// </summary>
		protected V3.String DocName;
		/// <summary>
		/// Описание документа в АД
		/// </summary>
		protected V3.String DocDescription;

        protected V2.Docs.Doc doc = null;


		protected delegate void SaveCanceledHandler();
		/// <summary>
		/// Хендлер обработчика события отказа от сохранения документа в диалоге А.Д. (при найденных похожих)
		/// </summary>
		protected SaveCanceledHandler V3EV_SaveCanceled = null;

        protected void RenderNtfDocumentDate(TextWriter w)
        {
            if (doc == null || doc.New || doc.Unavailable || doc.DataUnavailable)
            {
                w.Write("");
                return;
            } 

            if (doc.Date > DateTime.Today)
                w.Write(string.Format("<div align='right' style='FONT-SIZE: 12px! important; WIDTH: 100%; COLOR: red'>{0}</div>", "Дата документа ещё не наступила"));

        }

        /// <summary>
        /// URL адрес страницы с help-ом для типа документа
        /// </summary>
        /// <returns>полный URL адрес</returns>
        public override string GetHelpUrl()
		{
			return doc.Type._HelpUrl;
		}


		protected string url4copy = null;


		public bool IsInDocView
		{
			get { return isInDocView; }
		}

		public bool OpenInDocView
		{
			get { return openInDocView; }
			set { openInDocView = value; }
		}


		public string Subscribe
		{
			get { return inDocViewParam; }
		}

		public string InDocViewParam
		{
			get { return inDocViewParam; }
		}

		public string InDocViewPort
		{
			get { return inDocViewPort; }
		}

		public string InDocViewIpAddress
		{
			get { return inDocViewIpAddress; }
		}

		protected int currentperson
		{
			get { return _currentperson.Length > 0 ? int.Parse( _currentperson ) : 0; }
			set { _currentperson = value.ToString(); }
		}


		/// <summary>
		/// Переданный в качестве параметра Id документа-основания
		/// </summary>
		protected int DocId
		{
			get { return GetQueryStringIntParameter( "DocId" ); }
		}


		#region Notifications
        public static string MSG_NDS_ValidAt
        {
            get { return DocPage_GetResxValue("sz_nds_validat"); }
        }

		public static string MSG_Attention
		{
			get{ return DocPage_GetResxValue( "MSG_Attention" ); }
		}
		public static string MSG_DocAlreadyCorrected
		{
			get{ return DocPage_GetResxValue( "MSG_DocAlreadyCorrected" ); }
		}
		public static string MSG_LastDocAsCorrected
		{
			get{ return DocPage_GetResxValue( "MSG_LastDocAsCorrected" ); }
		}
		public static string MSG_ChosenCorrected
		{
			get{ return DocPage_GetResxValue( "MSG_ChosenCorrected" ); }
		}
		public static string MSG_DataMergedWithCorrected
		{
			get{ return DocPage_GetResxValue( "MSG_DataMergedWithCorrected" ); }
		}
		public static string MSG_ConfirmUnlinkCorrected
		{
			get{ return DocPage_GetResxValue( "MSG_ConfirmUnlinkCorrected" ); }
		}
		public static string MSG_HasCorrecting
		{
			get{ return DocPage_GetResxValue( "MSG_HasCorrecting" ); }
		}
		public static string MSG_CorrectedWith
		{
			get{ return DocPage_GetResxValue( "MSG_CorrectedWith" ); }
		}
		public static string MSG_НеУказанКорректируемый
		{
			get{ return DocPage_GetResxValue( "MSG_НеУказанКорректируемый" ); }
		}
		public static string MSG_Больше1Корректирующего
		{
			get{ return DocPage_GetResxValue( "MSG_Больше1Корректирующего" ); }
		}
		public static string MSG_НевозможноПриФактуре
		{
			get{ return DocPage_GetResxValue( "MSG_НевозможноПриФактуре" ); }
		}

		public static string LBL_НеуказанаДатаПроводки
		{
			get{ return DocPage_GetResxValue( "LBL_НеуказанаДатаПроводки" ); }
		}

		public static string MSG_ДатаПроводкиМеньшеДатыДокумента
		{
			get{ return DocPage_GetResxValue( "MSG_ДатаПроводкиМеньшеДатыДокумента" ); }
		}

		public static string MSG_ДатаПодтвержденияМеньшеДатыДокумента
		{
			get{ return DocPage_GetResxValue( "MSG_ДатаПодтвержденияМеньшеДатыДокумента" ); }
		}

		public static string LBL_Куратор{get{ return DocPage_GetResxValue( "LBL_Куратор" ); }}

	
		public static string TBL_Количество{get{ return DocPage_GetResxValue( "TBL_Количество" ); }}
		public static string TBL_Претензия_Итого{get{ return DocPage_GetResxValue( "TBL_Претензия_Итого" ); }}

		/// <summary>
		/// дата основания должна быть меньше или равна дате текущего документа
		/// </summary>
		public static string NTF_DateBaseDoc { get { return DocPage_GetResxValue("NTF_DateBaseDoc"); } }


		#region SZ
		public static string sz_ps_EmptyPlatelschik{get{ return DocPage_GetResxValue( "sz_ps_EmptyPlatelschik" ); }}
		public static string sz_ps_EmptyPoluchatel{get{ return DocPage_GetResxValue( "sz_ps_EmptyPoluchatel" ); }}
		public static string sz_ps_EmptyPlatelschikArea{get{ return DocPage_GetResxValue( "sz_ps_EmptyPlatelschikArea" ); }}
		public static string sz_ps_EmptyPoluchatelArea{get{ return DocPage_GetResxValue( "sz_ps_EmptyPoluchatelArea" ); }}
		public static string sz_ps_EmptySZDate{get{ return DocPage_GetResxValue( "sz_ps_EmptySZDate" ); }}
		public static string sz_ps_EmptySZValyuta{get{ return DocPage_GetResxValue( "sz_ps_EmptySZValyuta" ); }}
		public static string sz_ps_EmptySZSumma{get{ return DocPage_GetResxValue( "sz_ps_EmptySZSumma" ); }}
		public static string sz_ps_NotValidUSD{get{ return DocPage_GetResxValue( "sz_ps_NotValidUSD" ); }}

		public static string sz_ps_required{get{ return DocPage_GetResxValue( "sz_ps_required" ); }}
		#endregion

		public static string DocPage_GetResxValue(string name)
		{
			return System.Web.HttpUtility.HtmlEncode(rc4DocPage.GetString( name ));
		}

		#endregion

		/// <summary>
		/// Создание и типизация документа, используемого на странице.
		/// Использование этого метода для типизации нужно для корректной привязки документов-оснований по полю конкретного типа документа.
		/// </summary>
		protected virtual void CreateDoc( ref V2.Docs.Doc doc )
		{
			doc = new V2.Docs.Doc( EntityID.ToString() );
		}


		public bool DocEditable
		{
			get
			{
				if( doc == null || ( !doc.New && doc.Unavailable ) ) return false;
				return ( doc.Signed ) ? false : (!IsInDocView && !"yes".Equals(Request["readonly"]));
			}
		}


		protected override void V3_Init()
		{
			base.V3_Init();

			CreateDoc( ref doc );
			SetBaseDocTypeFilter();

			doc._DocViewIP = string.Concat(
				Request.QueryString[ "docViewIP" ],
				Request.QueryString[ "ipaddress" ]
				);

			doc._DocViewPort = Request.QueryString[ "docViewPort" ];

			if( !doc.New && doc.Unavailable )
				throw new DetailedException( string.Format( DocPage_GetResxValue( "exDocUnavailable" ), doc._ID ), null, false );

			if( postRequest )
			{
				isInDocView = bool.Parse( El.GetAttribute( "isInDocView" ) );
				noSign = bool.Parse( El.GetAttribute( "noSign" ) );
				inDocViewParam = El.GetAttribute( "inDocViewParam" );
				inDocViewPort = El.GetAttribute( "inDocViewPort" );
				inDocViewIpAddress = El.GetAttribute( "inDocViewIpAddress" );

				doc._Subscribe=inDocViewParam;
				docdir = (DocDirs) int.Parse( El.GetAttribute( "docdir" ) );
				_currentperson = El.GetAttribute( "currentperson" );
				//LoadDataSet("ds1",ds); по требованию ? ....
				V3_LoadState();

				numberNotExists = El.GetAttribute( "nNotExists" ).Equals( "1" );
			}
			else
			{
				inDocViewParam ="";
				isInDocView = "yes".Equals( Request.QueryString[ "docview" ] );

				if( !isInDocView && Request.QueryString[ "docview" ] != null )
				{
					isInDocView = true;
					inDocViewParam = Request.QueryString[ "docview" ] ;
					doc._Subscribe=inDocViewParam;
				}

				if( !noSign && Request.QueryString[ "noSign" ] != null )
					noSign = "1".Equals( Request.QueryString[ "noSign" ] );

				if( Request.QueryString[ "docviewport" ] != null )
					inDocViewPort = Request.QueryString[ "docviewport" ];

				if( Request.QueryString[ "ipaddress" ] != null )
					inDocViewIpAddress = Request.QueryString[ "ipaddress" ];

				_currentperson = Request.QueryString[ "currentperson" ];
				if( _currentperson == null || !Regex.IsMatch( _currentperson, "^\\d+$" ) ) _currentperson = "";

				SetNumberNotExists( !doc.New && doc._Number.Length == 0 );

				string _docdir = Request.QueryString[ "docdir" ];
				if( _docdir != null )
					switch( _docdir.ToLower() )
					{
						case "in":
							docdir = DocDirs.In;
							break;
						case "out":
							docdir = DocDirs.Out;
							break;
						default:
							docdir = DocDirs.Undefined;
							break;
					}

				doc.Deserialize( Request.RawUrl );

				CopyDataFrom( Request.QueryString[ "parentID" ] );

				doc.LongLiver = true;

				Styles.Parse( @"
.docHeader {FONT-SIZE: 10pt}
.docHeaderNumber {FONT-WEIGHT: bold}
.signs {FONT-SIZE: 8pt; FONT-FAMILY: Verdana; TEXT-ALIGN: right}

.blg {BORDER-LEFT: gray 1px solid}
.brg {BORDER-RIGHT: gray 1px solid}
.btg {BORDER-TOP: gray 1px solid}
.bbg {BORDER-BOTTOM: gray 1px solid}
" );

				//if(IsPrintVersion||doc.Signed)
				if( IsPrintVersion || !DocEditable )
					Styles.Parse( @"
.blb {BORDER-LEFT: black 1px solid;}
.brb {BORDER-RIGHT: black 1px solid}
.btb {BORDER-TOP: black 1px solid}
.bbb {BORDER-BOTTOM: black 1px solid}
.spc {padding:4px;}
" );
				if( IsPrintVersion )
					Styles.Parse( @"
.edited {font-weight: bold}
.signs TD {FONT-SIZE: 8pt}
.vif {FONT-WEIGHT: bold}
.vif TD {FONT-WEIGHT: bold}
" );
				else
					Styles.Parse( @"
.docHeader {FONT-WEIGHT: bold}
" );
			}

			DocDate = new V3.Date();
			DocDate.Page = this;
			DocDate.ID = "DocDate";
			DocDate.Width = new System.Web.UI.WebControls.Unit( "100%" );
			DocDate.Binder = new V3.Binder( doc, "_Date" );
			DocDate.NextControl = DocName;
			v3Controls.Add( DocDate.ID, DocDate );

			DocName = new V3.String();
			DocName.Page = this;
			DocName.ID = "DocName";
			DocName.Width = new System.Web.UI.WebControls.Unit( "360px" );
			DocName.MaxLength = 100;
			DocName.Binder = new V3.Binder( doc, "_Name" );
			DocName.V3EV_Changed += new ChangedEventHandler( DocName_V3EV_Changed );
			v3Controls.Add( DocName.ID, DocName );

			DocDescription = new V3.String();
			DocDescription.Page = this;
			DocDescription.ID = "DocDescription";
			DocDescription.Width = new System.Web.UI.WebControls.Unit( "100%" );
			DocDescription.Height = new System.Web.UI.WebControls.Unit( "45px" );
			DocDescription.MultiLine = true;
			DocDescription.MaxLength = 300;
			DocDescription.Binder = new V3.Binder( doc, "_Description" );
			v3Controls.Add( DocDescription.ID, DocDescription );

			DocDate.ReadOnly = DocName.ReadOnly = DocDescription.ReadOnly = !DocEditable;

			if( !isInDocView && !doc.Signed ) V3EV_Closing += new EventHandler( DocPage_V3EV_Closing );
		}


/* TO DO:
		protected override void OnBeforeRenderScript( EventArgs e )
		{
			if( postRequest && !doc.New && !doc.DataUnavailable && doc.IsPropModified( "dataEdited" ) )
				JS.Write( @"document.all('divDocDrawUp').innerText=Kesco_ClientToLocalTime('{0}','{1}');", doc.DataEdited.ToString( "yyyy-MM-dd HH:mm:ss" ), "dd.mm.yyyy hh:mi:ss" );

			base.OnBeforeRenderScript( e );
		}
*/

		/// <summary>
		/// Заполняет данные документа на основе другого документа
		/// </summary>
		/// <param name="_doc">код документа основания</param>
		/// <returns></returns>
		protected virtual bool CopyDataFrom( string _doc )
		{
			return false;
		}


		/// <summary>
		/// Добавление Id документа основания соответствующему свойству объекта doc.
		/// </summary>
		protected void SetBaseDocTypeFilter()
		{
			if( !postRequest )
			{
				// Идентификатор поля, которому добавится документ
				string fieldId = Request.QueryString[ "fieldId" ];

				if( fieldId != "" && fieldId != null && V2.Docs.Doc.DocFieldsMapping.ContainsKey( fieldId ) && DocId != 0 )
				{
					// получение конкретного типа документа и метаинформации о его свойстве
					Type t = doc.GetType();
					PropertyInfo pi = t.GetProperty( V2.Docs.Doc.DocFieldsMapping[ fieldId ] );
					if( pi != null )
					{
						string docs = (string) pi.GetValue( doc, null );
						if( docs == "" )
						{
							pi.SetValue( doc, DocId.ToString(), null );
							//RefreshView();
						}
						else
						{
							// в случае, если по полю может создаваться множественная связь, добавляем
							Kesco.Lib.Web.DocTypes.Field f = new Kesco.Lib.Web.DocTypes.Field( fieldId );
							if( f.MultipleChoice )
							{
								StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( docs );
								col.Add( DocId.ToString() );
								docs = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
								pi.SetValue( doc, docs, null );
								//RefreshView();
							}
						}
					}
				}
			}
		}


		/// <summary>
		/// Задание ограничений по типам документов оснований, выбираемых в данном контроле
		/// </summary>
		/// <param name="control">контрол выбора документа</param>
		/// <param name="fieldId">код поля документа</param>
		protected void SetBaseDocTypes( V3.Doc control, string fieldId )
		{
			DataTable dt = new DataTable();
			string sSql = string.Format( @"
SELECT КодТипаДокументаОснования, РежимПоискаОснования, СтрогийПоискОснования FROM СвязиТиповДокументов
WHERE КодПоляДокумента={0} AND КодТипаДокументаВытекающего={1}", fieldId, doc._Type );
			Env.Docs.Find( sSql, dt );

			if( dt.Rows.Count > 0 )
			{
				foreach( DataRow dr in dt.Rows )
				{
					control.DataSource.Type.Fixed |= ( dr[ "СтрогийПоискОснования" ].ToString() == "1" );

					int searchType = int.Parse( dr[ "РежимПоискаОснования" ].ToString() );
					FOptItemFlags flags = new FOptItemFlags();
					switch( searchType )
					{
						case 0:
							flags = FOptItemFlags.Equals;
							break;
						case 1:
							flags = FOptItemFlags.ChildOf;
							break;
						case 3:
							flags = FOptItemFlags.SameAs | FOptItemFlags.ChildOf;
							break;
					}

					control.DataSource.Type.Add( dr[ "КодТипаДокументаОснования" ].ToString(), flags );
				}

				control.DataSource.Type.Enabled = true;
			}
		}


		/// <summary>
		/// Задание ограничений по сроку действия лица (срок действия лица "датаНачала...датаКонца" должен включать дату документа)
		/// </summary>
		/// <param name="control">контрол выбора лица с ЭФ документа</param>
		/// <param name="docDate">дата документа, если передана пустая строка - используется текущая дата</param>
		protected void SetPersonRestrictions( V3.Person control, string docDate )
		{
			control.DataSource.ValidAt.Clear();
			control.DataSource.ValidAt.Value = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( docDate, DateTime.Today );
			control.DataSource.ValidAt.Enabled = control.DataSource.ValidAt.Fixed = true;
		}

		/// <summary>
		/// Проверка на то, что дата вытек.документа >= дате основания
		/// </summary>
		/// <param name="baseDocControl">контрол, в который выводим валидационное сообщение</param>
		/// <param name="baseDoc">документ</param>
		protected void ValidateBaseDocDate( V3.Doc baseDocControl, V2.Docs.Doc baseDoc )
		{
			if (doc._Date.Length > 0 && baseDoc != null && baseDoc._Date.Length > 0 && doc.Date < baseDoc.Date )
				if (!baseDocControl.Ntf.Contains(NTF_DateBaseDoc))
					baseDocControl.Ntf.Add(NTF_DateBaseDoc);
		}


		/// <summary>
		/// Валидация контрола поиска лиц
		/// </summary>
		/// <param name="control">контрол</param>
		/// <param name="personId">идентификатор</param>
		/// <param name="docDate">дата документа, на который выполняется проверка</param>
		protected void SetPersonValidAtNtf( V3.Person control, string personId, string docDate )
		{
			if( personId.Length > 0 )
			{
				V2.Person p = new V2.Person( personId );

				DateTime dt = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( docDate, DateTime.Today );
				if( !p.Unavailable && (p.From > dt || p.To < dt ))
					control.Ntf.Add( DocPage_GetResxValue("msgNotExistsOnDocDate") );
			}
		}


		protected override void V3_SaveState()
		{
			base.V3_SaveState();

			El.SetAttribute( "isInDocView", isInDocView.ToString() );
			El.SetAttribute( "noSign", noSign.ToString() );
			El.SetAttribute( "inDocViewParam", inDocViewParam.ToString() );
			El.SetAttribute( "inDocViewPort", inDocViewPort.ToString() );
			El.SetAttribute( "inDocViewIpAddress", inDocViewIpAddress.ToString() );

			El.SetAttribute( "docdir", ( (int) docdir ).ToString() );
			El.SetAttribute( "currentperson", _currentperson );
			El.SetAttribute( "dn", doc._Number );

			El.SetAttribute( "nNotExists", numberNotExists ? "1" : "0" );
		}


		protected override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
					//case "AddPerson" : AddPerson(); break;
				case "AddBaseDoc":
					doc.AddBaseDoc(
						ElCmd.GetAttribute( "arg0" ),
						ElCmd.GetAttribute( "arg1" )
						);
					RefreshViewBaseDocs();
					break;
				case "RemoveBaseDoc":
					RemoveBaseDoc(
						ElCmd.GetAttribute( "arg0" ),
						ElCmd.GetAttribute( "arg1" )
						);
					RefreshViewBaseDocs();
					break;
					//case "RemovePreson": RemovePerson(); break;
				case "DocNumberClear":
					doc._Number = "";
					if (numberRequired)
					{
						V3CS_RefreshNumber();
						V3CS_SetFocus( "docNumberInp" );
					}
					else
					{
						if (ElCmd.GetAttribute( "arg0" )!=null && ElCmd.GetAttribute( "arg0" ).Length > 0)
							AddSign( ElCmd.GetAttribute( "arg0" ) );
						else
							Save();
					}
					break;
				case "Save":
                    Save();
                    break;
				case "AddSign":
					AddSign( ElCmd.GetAttribute( "arg0" ) );
					break;
				case "RefreshSigns":
					V3CS_RefreshSigns();
					break;

				case "SaveInternal":
					SaveInternal( SaveParams.FromElCmd( ElCmd ) );
					break;

                case "PrepareUserConfirm":
                    Hashtable ht = SaveParams.HTFromElCmd(ElCmd);
                    PrepareUserConfirm(SaveParams.FromElCmd(ElCmd), ht);
                    break;

				case "SaveSimilarCanceled":
					if( V3EV_SaveCanceled != null ) V3EV_SaveCanceled();
					break;

				case "RemoveSign":
					RemoveSign(
						ElCmd.GetAttribute( "arg0" ),
						ElCmd.GetAttribute( "arg1" )
						);
					break;

					//	case "SignFinal": SignFinal(); break;
					//	case "SignFinal1": SignFinal1(); break;

					//case "OnUnload": OnUnload(); break;
				case "RefreshView":

					if( !DocEditable )
					{
						V3CS_Navigate( Url4Reload );
						return;
					}
					StringWriter w = new StringWriter();
					doc.RenderCmdTextSave1( w );
					if( doc.ModifiedCounter == 0 )
					{
						V3CS_Navigate( Url4Reload );
						return;
					}
					if( ClientInfo.ShiftKey )
					{
						V3CS_Navigate( Url4Reload );
						return;
					}

					RefreshView();
					break;
				case "Reload":
					V3CS_Navigate( Url4Reload );
					break;
				case "ShowSaveCmd":
					V3CS_Alert( doc.SaveCommandText );
					break;

				case "SetNumber":
					SetNumber( ElCmd.GetAttribute( "arg0" ) );
					break;
				case "GenerateNumber":
					GenerateNumber( ElCmd.GetAttribute( "arg0" ) );
					break;
				case "SetNumberNotExists":
					SetNumberNotExists( ElCmd.GetAttribute( "arg0" ) == "1" ? true : false );
					break;

				case "DocCopy":
					DocCopy();
					break;

				case "ShowInDocView":
					OpenDoc( doc._ID, null, false, ( ElCmd.GetAttribute( "arg0" ) == "1" ? true : false ) );
					break;

                case "SaveDocumentDesription":
                    doc._Description = ElCmd.GetAttribute("arg0");
                    doc.SaveDescription();
                    if (!IsInDocView)
                    {
                        JS.Write("if(document.all('txaDocDescRead'))document.all('txaDocDescRead').innerHTML='{0}';", doc._Description);
                    }
                    break;
                default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		protected virtual void RemoveBaseDoc( string _document, string _field )
		{
			doc.RemoveBaseDoc( _document, _field );
		}


		protected virtual void SetNumber( string newValue )
		{
			doc._Number = ElCmd.GetAttribute( "arg0" );
			V3CS_RefreshNumber();

			if( newValue.Length == 0 && doc.Type.NumGenType == Kesco.Lib.Web.DocTypes.NumGenTypes.CanBeGenerated )
				V3CS_SetFocus( "docNumberBtn" );
			else
			{
				if( ActiveElementProposed.Length > 0 ) SetFocusToProposedElementIfNecessary( null );
				else
				{
					if( ClientInfo.ShiftKey )
					{
						if( ctrlBeforeNumber != null ) ctrlBeforeNumber.SetFocus();
					}
					else
					{
						if( ctrlAfterNumber != null ) ctrlAfterNumber.SetFocus();
					}
				}
			}
		}


		protected virtual void GenerateNumber( string f )
		{
			doc.GenerateNumber = f.Equals( "1" );
			V3CS_RefreshNumber();
			if( !doc.GenerateNumber ) V3CS_SetFocus( "docNumberInp" );
			else
			{
				if( ClientInfo.ShiftKey )
				{
					if( ctrlBeforeNumber != null ) ctrlBeforeNumber.SetFocus();
				}
				else
				{
					if( ctrlAfterNumber != null ) ctrlAfterNumber.SetFocus();
				}
			}
		}


		/// <summary>
		/// Обработчик изменения флага "у документа нет номера"
		/// </summary>
		/// <param name="notExist">true - флаг включен</param>
		protected void SetNumberNotExists( bool notExist )
		{
			numberNotExists = notExist;
			numberReadOnly = numberNotExists && !numberRequired;

			//if( numberNotExists ) doc._Number = "";

			if( postRequest )
			{
				V3CS_RefreshNumber();
				if( !numberNotExists  && !numberReadOnly) V3CS_SetFocus( "DocNumber" );
			}
		}


		

		protected override void OnPreRender( EventArgs e )
		{
			//	Css[".text"]["font-family"]="Arial";
			//	Css[".editor"]["font-weight"]="bold";
			//	Css["td"]"]

			//RefreshView();
			base.OnPreRender( e );
		}


		private void RemoveSign( string signID, string ask )
		{
			V2.Docs.Doc.Sign sign = new V2.Docs.Doc.Sign( signID );
			if( sign.Unavailable )
			{
				V3CS_Alert( DocPage_GetResxValue( "msgDelSignUnavaible" )  );
				if (IsInDocView)
				{
					doc.LoadSigns();
					V3CS_RefreshSigns();
				}
				else
					V3CS_Navigate( Url4Reload );
				return;
			}

			if( ask.Equals( "1" ) )
			{
				StringBuilder b = new StringBuilder();
				bool go = true;

				if( sign.IsFinal ) //подпись финальная
				{
					Kesco.Lib.Web.Corporate.ContextParams ctx = new Kesco.Lib.Web.Corporate.ContextParams();
					//StringCollection colS= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(ctx._CurrentEmployees);
					//if (!colS.Contains(sign._Employee))
					if( !sign._Employee.Equals( ctx._CurrentEmployee ) && !sign._Employee4.Equals( ctx._CurrentEmployee )) //сотрудник не совпадает
					{
						b.Append( DocPage_GetResxValue( "msgDelSignOtherEmplUnavaible" ));
						go = false;
					}
					else //сотрудник совпадает
					{
						if( doc._ConfirmationInTransactions.Length > 0 ) //есть транзакции
						{
							StringCollection cc = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( doc._ConfirmationInTransactions );
							Transaction t = new Transaction( cc[ 0 ] );
							//							WHEN 1 THEN 74 WHEN 2 THEN 72 WHEN 3 THEN 76

							if( ( t._GroupType.Equals( "1" ) && ctx.CheckRole( "74", "" ) ) || ( t._GroupType.Equals( "2" ) && ctx.CheckRole( "72", "" ) ) || ( t._GroupType.Equals( "3" ) && ctx.CheckRole( "76", "" ) ) ) //есть роль
							{
								StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( doc._ConfirmationInTransactions );

								b.Append( DocPage_GetResxValue( "msgDelFinishSign " ));
								b.AppendFormat( DocPage_GetResxValue( "msgDelFinishSign1" ), col.Count );
								b.Append( DocPage_GetResxValue( "msgDelFinishSign2" ));
							}
							else //нет роли
							{
								b.Append(DocPage_GetResxValue( "msgDelFinishSignWithTran" ));
								go = false;
							}
						}
						else //нет транзакций
						{
							b.AppendFormat( DocPage_GetResxValue( "msgDelFinishSign" ) + DocPage_GetResxValue( "msgDelFinishSign2" ) );
						}
					}

				}
				else //подпись обычная
				{
                    b.AppendFormat(rc4DocPage.GetString("msgDelSign"), sign.Employee.UserName(IsRusLocal));
				}

				if( go ) JS.Write( "if(confirm({0}))doSrvCmd('RemoveSign','{1}','0');", AddJSArg( b.ToString() ), signID );
				else JS.Write( "alert({0});", AddJSArg( b.ToString() ) );
				return;
			}

			doc.RemoveSign( signID );
			doc.LoadSigns();

			if (doc._Signs.Length==0 && !IsInDocView) {V3CS_Navigate( Url4Reload ); return;}
			V3CS_RefreshSigns();
			OnAfterRemoveSign();
		}


		protected void AddSign( string type )
		{
			SaveParams p = new SaveParams();
			p.newDoc = doc.New ? "1" : "0";
			p.rights = "1";
			p.saveAs = "";
			p.signEmployee4 = "";
			p.signType = type;
			p.ask4rewriting = "1";
			p.check4save = (!doc.Signed ) ? "1" : "0";
			p.check4sign = "1";
			p.test = ClientInfo.LeftAltCtrlShift ? "1" : "0";
			p.sendMessage = Config.Env.DBM_ConfigDV.ПодписьВыполненоСообщение;
			p.check4changed = ( !doc.New && !doc.Signed ) ? "1" : "0";
			p.check4number = DocNumberIsCorrect;
			p.reloadOnSave = "1";
			p.forseSave = "0";
			p.signDoc = "1";
			p.editable =(DocEditable)?"1":"0";
			p.showChangedActionDialog = true;
			SaveInternal( p );
		}


		protected void Save()
		{
			SaveParams p = new SaveParams();
			p.newDoc = doc.New ? "1" : "0";
			p.rights = "1";
			p.saveAs = "";
			p.signEmployee4 = "";
			p.signType = "";
			p.ask4rewriting = "1";
			p.check4save = "1";
			p.check4sign = "0";
			p.test = ClientInfo.LeftAltCtrlShift ? "1" : "0";
			//p.sendMessage = "1";
			p.sendMessage = Config.Env.DBM_ConfigDV.ПодписьВыполненоСообщение;
			p.check4changed = !doc.New ? "1" : "0";
			p.check4number = DocNumberIsCorrect;
			p.reloadOnSave = openInDocView ? "1" : "0";
			p.forseSave = "0";
			p.signDoc = "0";
			p.editable = (DocEditable)?"1":"0";
			p.showChangedActionDialog = true;
			SaveInternal( p );
		}

		#region Алгоритм сохранения документа

        protected void PrepareUserConfirm(SaveParams p, Hashtable ht)
        {
            var dCompare = new V2.Docs.Doc(p.saveAs);

            if (ht != null && ht.Count > 0)
            {

                if (ht.ContainsKey("0") && ht["0"].ToString().Equals("0"))
                    doc._Number = dCompare._Number;

                if (ht.ContainsKey("1") && ht["1"].ToString().Equals("0"))
                    doc._Date = dCompare._Date;

                if (ht.ContainsKey("2")) 
                {
                    switch(ht["2"].ToString())
                    {
                        case "0": 
                            doc._Description = dCompare._Description;
                            break;
                        case "10":
                            doc._Description = doc._Description + " " + dCompare._Description;
                            break;
                        case "01":
                            doc._Description = dCompare._Description + " " + doc._Description;
                            break;
                    
                    }                    
                }
                SaveInternal(p);
                return;
            }

            if (dCompare.DataUnavailable)
            {
                if (!dCompare._Number.Equals(doc._Number) && doc._Number.Length == 0)
                    doc._Number = dCompare._Number;

                if (!dCompare._Date.Equals(doc._Date) && doc._Date.Length == 0)
                    doc._Date = dCompare._Date;

                if (!dCompare._Description.Equals(doc._Description) && doc._Description.Length == 0)
                    doc._Description = dCompare._Description;
            }

            if (dCompare.DataUnavailable &&
               ((!dCompare._Number.Equals(doc._Number) && dCompare._Number.Length > 0)  ||
                (!dCompare._Date.Equals(doc._Date) && dCompare._Date.Length > 0) ||
                (!dCompare._Description.Equals(doc._Description) && dCompare._Description.Length > 0) ))
            {

                JS.Write("var n0='{0}';", System.Web.HttpUtility.UrlEncode(dCompare._Number));
                JS.Write("var n1='{0}';", System.Web.HttpUtility.UrlEncode(doc._Number));
                JS.Write("var d0=encodeURIComponent('{0}');", (dCompare._Date.Length > 0) ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dCompare._Date).ToString("dd.MM.yyyy") : "");
                JS.Write("var d1=encodeURIComponent('{0}');", (doc._Date.Length > 0) ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._Date).ToString("dd.MM.yyyy") : "");
                JS.Write("var descr0=encodeURIComponent('{0}');", System.Web.HttpUtility.UrlEncode(dCompare._Description));
                JS.Write("var descr1=encodeURIComponent('{0}');", System.Web.HttpUtility.UrlEncode(doc._Description));
                JS.Write("var lang = '{0}';", culture);
                JS.Write(@" 
var rSD = window.showModalDialog('?_rc=SimilarityData&n0='+n0+'&n1='+n1+'&d0='+d0+'&d1='+d1+'&descr0='+descr0+'&descr1='+descr1+'&lang='+lang, null, 'resizable:yes;dialogHeight:275px;dialogWidth:600px;center:yes;status:no;help:no;scroll:no;');
if (rSD != null && rSD.indexOf(':') > 0)");
                JS.Write("doSrvCmd('PrepareUserConfirm','{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{10}','{13}','{14}','{15}','{16}', rSD);",
                    new object[]
                    {   p.check4save,     //0
                        p.check4sign,     //1
                        p.saveAs,         //2
                        p.ask4rewriting,  //3
                        p.signType,       //4
                        p.signEmployee4,  //5
                        p.newDoc,         //6
                        p.rights,         //7
                        p.test,           //8
                        p.sendMessage,    //9
                        p.check4changed,  //10
                        p.reloadOnSave,   //11
                        p.forseSave,      //12
                        p.signDoc,        //13
                        p.editable,       //14
                        p.check4number,   //15
                        p.showChangedActionDialog ? "1" : "0" //16
                    });
            }
            else
                SaveInternal(p);
        }

		protected virtual int SaveInternal( SaveParams p )
		{
			if( p.check4save.Equals( "1" ) ) return Check4Save( p ); //проверка данных перед сохранением

			if( p.check4number.Equals( "1" ) )
			{
				int r = Check4Number( p ); //проверка номера
				if( r == 0 ) return r;
			}

			if( p.signType.Length > 0 )
			{
				if( p.check4sign.Equals( "1" ) ) return Check4Sign( p );
				if( p.signEmployee4.Length == 0 ) return InquireSigner( p );
			}

           

			if( p.saveAs.Equals( "" ) ) return Check4Similarity( p ); //проверка на похожие документы !!!может смениться ID
			if( ( !p.saveAs.Equals( "0" ) || doc.DataUnavailable ) && p.ask4rewriting.Equals( "1" ) ) return Check4Rewriting( p ); //проверка возможности добавления электронной формы к существующему документу

			if( p.check4changed.Equals( "1" ) )
			{
				int r = Check4Changed( p ); //проверка данных перед сохранением
				if( r == 0 ) return r;
			}

			if( p.forseSave.Equals( "1" ) )
			{
				int r = ForseSave( ref p ); //сохранение с удалением подписей
				if( r == 0 ) return r;
			}

			if( p.test.Equals( "1" ) ) return TestSave( p );

			if ( doc.GenerateNumber || numberNotExists ) doc._Number="";

			if (p.signDoc.Equals( "1" ) && !DocEditable)
				doc.AddSign( p.signType, p.signEmployee4 );
			else
			{
                OnBeforeSave();
				doc.Save( p.saveAs, p.signType, p.signEmployee4 );
                if (p.signDoc.Equals( "1" )) p.editable="1";
			}
			entityID = doc.ID;

			OnAfterSave();

			/*
			if(p.saveAs.Equals("0"))
			else doc.SaveAs(p.saveAs);
			entityID=doc.ID;
			if(p.signType.Length>0) doc.AddSign(p.signType,p.signEmployee4);
			*/

			//далее определяем что-же делать дальше

			if( !p.sendMessage.Equals( Config.Env.DBM_ConfigDV.ПодписьВыполненоСообщение ) && p.signType.Equals("1"))
			{
				Config.Env.DBM_ConfigDV.ПодписьВыполненоСообщение = p.sendMessage;
				Config.Env.DBM_ConfigDV.SaveDVParameters();
			}
			return AfterSave( p );
		}


		private int Check4Save( SaveParams p )
		{
			p.check4save = "0";

			Hashtable ht = new Hashtable();
			CheckBeforeSave( ht );

			if( ht.Count == 0 ) return SaveInternal( p );

			bool critical = false;
			bool system = false;
			StringWriter w = new StringWriter();
			RenderOnCheckNotifications( w, ht, ref critical, ref system );

			if( !system )
			{
				if( critical )
					{V3CS_Alert( w.ToString() + "\n" + ( doc.Signed ? "Подписание" : "Сохранение" ) + " документа невозможно." );}
				else
				{
					JS.Write( "if(confirm({0}))", AddJSArg( w.ToString() + "\nВы уверены что хотите " + ( doc.Signed ? "подписать" : "сохранить" ) + " документ?" ) );
					p.Render( JS );
				}
				V3CS_RefreshSigns();
			}
			return 0;
		}


		private int Check4Sign( SaveParams p )
		{
			p.check4sign = "0";

			Hashtable ht = new Hashtable();
			CheckBeforeSign( ht );
			if( ht.Count == 0 ) return SaveInternal( p );

			StringBuilder b = new StringBuilder();
			bool critical = false;
			OnCheckNotification ntf;

			ArrayList keys = new ArrayList( ht.Count );
			foreach( string key in ht.Keys ) keys.Add( key );
			keys.Sort();

			foreach( string key in keys )
			{
				ntf = (OnCheckNotification) ht[ key ];
				critical |= ntf.Critical;
				b.Append( ntf.Message + "\n" );
			}

			if( critical ) V3CS_Alert( b.ToString() + "\nПодписание невозможно." );
			else
			{
				JS.Write( "if(confirm({0}))", AddJSArg( b.ToString() + "\nВы уверены что хотите подписать?" ) );
				p.Render( JS );
			}
			return 0;
		}


		private int ForseSave( ref SaveParams p )
		{
			p.forseSave = "0";
			doc.LoadSigns();
			for( int i = doc.Signs.Length - 1; i > -1; i-- )
				doc.Signs[ i ].Delete();

			doc.LoadSigns();	// обновление подписей - кешируются в свойствах объекта
			return 1;
		}

		private int Check4Number( SaveParams p )
		{
			p.check4number = "0";

			if (!doc.GenerateNumber && !numberNotExists) 
			{
				JS.Write(@"if(r=window.showModalDialog(""?_rc=DocNumberAlert&lang={0}&dNum={1}"",null,""resizable:no;dialogHeight:115px;dialogWidth:407px;center:yes;status:no;help:no;""))", culture,  HttpUtility.UrlEncode(doc._Number )) ;

				JS.Write( "if (r==1) doSrvCmd('DocNumberClear','{0}');", p.signType);
				JS.Write( "else if (r==3){ var tmp=1;" );
				if(!numberReadOnly && DocEditable) V3CS_SetFocus("docNumberInp");
				else if (!doc.Signed && !DocEditable)
					JS.Write("Kesco.windowOpen('{0}{1}id={2}','_blank', null, 'opendoc');", doc.Type._Url, doc.Type._Url.IndexOf( "?" ) > 0 ? "&" : "?", doc._ID) ;
				JS.Write("}") ;

				JS.Write( "else if (r==2)" );
				p.Render( JS );
				return 0;
			}

			p.Render( JS );
			return 0;
		}

		private int Check4Changed( SaveParams p )
		{
			Kesco.Lib.Web.Corporate.ContextParams ctx = new Kesco.Lib.Web.Corporate.ContextParams();

			p.check4changed = "0";

			DateTime dt = doc.DataEdited;
			string usr = "";
			bool hasFinishSign = false;
			bool hasSign = false;

			SqlConnection cn = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document );
			SqlCommand cm = cn.CreateCommand();
			cm.CommandText += " SELECT Дата, КодСотрудника FROM ПодписиДокументов (nolock) WHERE КодИзображенияДокумента IS NULL AND ТипПодписи=1 AND КодДокумента= " + doc._ID + " ORDER BY КодПодписиДокумента DESC"; //+ " AND КодСотрудника <> " + ctx._CurrentEmployee;
			cm.CommandText += " SELECT Дата, КодСотрудника FROM ПодписиДокументов (nolock) WHERE КодИзображенияДокумента IS NULL AND ТипПодписи=0 AND КодДокумента= " + doc._ID + " ORDER BY КодПодписиДокумента DESC"; //+ " AND КодСотрудника <> " + ctx._CurrentEmployee;
			cm.CommandText += " SELECT Изменено, Изменил FROM vwДокументыДанные (nolock) WHERE КодДокумента = " + doc._ID; //+ " AND Изменил <> " + ctx._CurrentEmployee;

			SqlDataReader dr = null;

			try
			{
				cn.Open();
				dr = cm.ExecuteReader();
				if( dr.Read() )
				{
					hasFinishSign = true;
					dt = dr.GetDateTime( 0 );
					usr = dr[ 1 ].ToString();
				}
				else if( dr.NextResult() )
				{
					if( dr.Read() )
					{
						hasSign = true;
						dt = dr.GetDateTime( 0 );
						usr = dr[ 1 ].ToString();
					}
				}
				else if( dr.NextResult() )
				{
					if( dr.Read() )
					{
						dt = dr.GetDateTime( 0 );
						usr = dr[ 1 ].ToString();
					}
				}
			}
			catch( Exception ex )
			{
				throw new DetailedException( "check4changed" + ex.Message, ex, cm );
			}
			finally
			{
				if( dr != null ) dr.Close();
				if( cn.State == ConnectionState.Open ) cn.Close();
			}

			if( hasFinishSign || hasSign ||
				( dt != DateTime.MinValue && usr.Length > 0 && !Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( dt ).Equals( doc._DataEdited ) && usr != ctx._CurrentEmployee ) )
			{
				if( p.showChangedActionDialog )
				{
					ContextParams contex = new ContextParams();

					JS.Write("var r; r=window.showModalDialog('?_rc=DocChangeAlert{0}{1}{2}',null,'resizable:no;dialogHeight:150px;dialogWidth:650px;center:yes;status:no;help:no;');",
						( usr.Length > 0 ? "&person=" + HttpUtility.HtmlEncode( new Kesco.Lib.Web.Corporate.Employee( usr )._Name ) : "" ),
						hasFinishSign ? "&finishsign=" + usr : ( hasSign ? "&sign=" + usr : "" ),
						"&currentEmpl=" + contex._CurrentEmployee );
					JS.Write( "if (r==2) docView_show({0});", doc._ID );
					JS.Write( "else if (r==1||r==3)" );
					p.Render( JS );
				}
				else
				{
					V3CS_Alert( "Пока Вы редактировали электронную форму, её изменил/подписал другой сотрудник.\n\n(рекомендуется посмотреть текущее состояние электронной формы в архиве)" );
				}

				return 0;
			}

			return 1;
		}


		/// <summary>
		/// Проверка на сохранение и подписание документа (true - изменен)
		/// </summary>
		/// <returns>true - сохранен/подписан или изменен; false - не менялся</returns>
		public bool Check4Changed()
		{
			SaveParams p = new SaveParams();
			p.showChangedActionDialog = false;
			return Check4Changed( p ) == 0;
		}


		protected int Check4Similarity( SaveParams p )
		{
			p.saveAs = "0";
			if( !doc.SimilarCheckRequired() || doc.SimilarCount() == 0 ) return SaveInternal( p );

			//Вызываем взаимодействие с DocView - CHECKSIMILAR
			JS.Write( @"srv4js(""CHECKSIMILAR"",""type={0}&date={1}", doc._Type, doc._Date.Length > 0 ? doc.Date.ToString( "dd.MM.yyyy" ) : "" );
			JS.Write( "&number={0}&id={1}", doc._Number, doc.New ? "0" : doc._ID );

			JS.Write( "&personids=" );
			doc.RenderPersons4SimilarCheck( JS );

			JS.Write( @"""," );

			//очередной параметр srv4js
			//функция которая вызовется после окончания диалога с DocView
			JS.Write( "function(rez,obj){" ); //begin of callback function ()

			//проверка наличия ошибки после взаимодействия с DocView
			JS.Write( "if(rez.error){alert(rez.errorMsg + '\\n\\nДокумент не был сохранен, т.к. в найдены похожие документы.\\nОткройте Архив документов и пересохраните документ.');return;}" );

			//возможны варианты ответов от DocView
			JS.Write( "switch(rez.value){" ); //begin of switch

			JS.Write( "case '0':doSrvCmd('SaveSimilarCanceled'); break;" ); //отмена

			JS.Write( "case '-1':alert('Ошибка взаимодействия с архивом документов!');" );

			JS.Write( "case '-2':" ); //сохранение несмотря ни на что saveAs = '0' установлено выше
			p.Render( JS );
			JS.Write( "break;" );

			JS.Write( "default:" ); //добавление эл формы к сущ. документу saveAs = rez.value
			SaveParams raw = p.GetRaw();
			raw.saveAs = "rez.value";
			raw.RenderRaw( JS );
			JS.Write( "break;" );

			JS.Write( "}" ); //end of switch

			JS.Write( "}" ); //end of callback function

			//последний параметр srv4js	- stateObject для CallBack function
			JS.Write( ",null);" );

			return 0;
		}


		private int Check4Rewriting( SaveParams p )
		{
			p.ask4rewriting = "0";

			V2.Docs.Doc old = new V2.Docs.Doc( p.saveAs );
			if( p.saveAs.Equals( "0" ) ) old = doc;
			if( old.Signed )
			{
				// невозиожно сохраненить документ, т.к. такой документ уже существует и он подписан
				V3CS_Alert( "Невозможно сохранить электронную форму, т.к. она уже существует и подписана" );
				return 0;
			}

			if( !old.DataUnavailable )
			{
				/*
				string msg=@"ВНИМАНИЕ. Такой документ уже существует и имеет эл. форму.
Данные эл.формы будут перезаписаны.
";
				JS.Write("if(confirm({0}))",AddJSArg(msg));
				p.Render(JS);
				*/

				// невозиожно сохраненить документ, т.к. такой документ уже существует и он подписан
				V3CS_Alert( "Невозможно добавить электронную форму документу, т.к. такой документ уже имеет электронную форму" );
				return 0;
			}

            
			if(!old.IsContract() && old._SequelDocsAll.Length > 0 && old._1sExported.Equals( "1" ) )
			{
				//V3CS_Alert("Невозможно добавить эл. форму к документу, т.к. изображение уже использовалось как документ основание других документов и перенесено в 1С.\nПараметры переноса в 1С и создаваемой эл. формы могут несовпадать.\nВы сможете добавить эл. форму к изображению если: \n   1. Удалите связи с вытекающими документами из документа (изображения) с кодом <"+old._ID+">.\n   2. Снова нажмите кнопку сохранить на этой эл. форме.\n   3. Снова создадите связи с вытекающими документами и перепроведёте их в 1С, если это необходимо.");
				V3CS_Alert( "Невозможно добавить эл. форму к документу, т.к. изображение уже использовалось как документ основание других документов и перенесено в 1С.\nПараметры переноса в 1С и создаваемой эл. формы могут несовпадать.\nВы сможете добавить эл. форму к изображению если: \n   1. Пометите на удаление в 1С документ (изображение) с кодом <" + old._ID + ">.\n   2. Снова нажмите кнопку сохранить на этой эл. форме.\n   3. Перевыбирете этот документ в вытекающих документах и перепроведёте их в 1С, если это необходимо." );
				return 0;
			}

			return SaveInternal( p );
		}


		private int InquireSigner( SaveParams p )
		{
			Kesco.Lib.Web.Corporate.ContextParams ctx = new Kesco.Lib.Web.Corporate.ContextParams();
			p.signEmployee4 = ctx._CurrentEmployee;

			//if( p.signType.Equals( "1" ) ) return SaveInternal( p );
			Corporate.Employee[] arr = ctx.CurrentEmployees;

			if( arr.Length == 1 && p.signType.Equals( "0" ))
			{
				p.sendMessage="1";
				return SaveInternal( p );
			}

			StringWriter w = new StringWriter();
			RenderDialogMultipleSigner( w, p, arr );
			//string style = "dialogWidth:250px;dialogHeight:" + ( ( arr.Length + 1 ) * 24 + 24 ) + "px;help:0;resizable:0;scroll:0;status:0";
			string style ="";
			if( p.signType.Equals( "1" ))
				style ="dialogWidth:450px;dialogHeight:" + ( ( arr.Length + 1 ) * 24 + 140 ) + "px;help:0;resizable:1;scroll:0;status:0;";
			else
				style ="dialogWidth:250px;dialogHeight:" + ( ( arr.Length + 1 ) * 24 + 24 ) + "px;help:0;resizable:1;scroll:0;status:0;";
			JS.Write( "var s; var arr=new Array();arr[0]=frmXml;arr[1]={0};", JSArgs.Add( w.ToString() ) );
			JS.Write("s=window.showModalDialog('?_rc=std',arr,{0});", AddJSArg( style ));
			JS.Write( "if(s=='CANCEL'){ doSrvCmd('RefreshSigns'); }else" );

			SaveParams raw = p.GetRaw();
			raw.signEmployee4 = "s";
			raw.RenderRaw( JS );

			return 0;
		}


		private int AfterSave( SaveParams p )
		{
			/*

			после нового документа его надо открыть в DocView, если он открыт не в DocView

			если сохраняли новый документ в DocView
			после сохранения документа в DocView

			 1) при подписании документа в архиве документов не обновлять страницу,
				т.к. теряется фокус с формы послать сообщение (15.01.07,Serg)

			что делается после сохранения документа, зависит от:
			DocView	- документ открыт в DocView
			NewID	- сохранялся новый документ
			Signed	- имело место подписание документа (надо отправить сообщение)

			DocView NewID	Signed											dv	ms	rf
			0		0		0		обновляем										1
			0		0		1		шлем сообщение, обновляем					1	1
			0		1		0		открываем в DocView						1
			0		1		1		открываем в DocView, шлем сообщение		1	1
			1		0		0		ничего не делаем
			1		0		1		шлем сообщение								1
			1		1		0		обновляем										1
			1		1		1		шлем сообщение, обновляем					1	1

			rf - обновляем - перезагружаем страницу методом Get
			ms - шлем сообщение - шлем wm в DocView для открытия окна отправки сообщения по документу
			dv - открываем в DocView - пытаемся открыть в DocView, в новом окне (если неуспешно - обновляем, если успешно - закрываем окно)

			открываем в DocView, шлем сообщение, обновляем
			*/
			bool docView = isInDocView;
			bool newID = p.newDoc.Equals( "1" );
			bool signed = p.signType.Length > 0;
			bool allowSendMsg = !"yes".Equals(Request["noSendMsg"]);
			bool allowOpenInDocView = !"yes".Equals(Request["readonly"]);

			bool dv = !docView && p.reloadOnSave.Equals( "1" ) && allowOpenInDocView; //Всегда закрываем форму и открываем в архиве
			//bool ms = signed && ( !p.sendMessage.Equals( "0" ) || p.signType.Equals( "0" ) );
			bool ms = signed && ( !p.sendMessage.Equals( "0" )) && allowSendMsg;
			bool rf = true; //(docView&&newID)||(!docView&&!newID);		-- перегружаем всегда
			bool ret = ClientInfo.IsDialog && newID && !docView && p.reloadOnSave.Equals( "1" );

			string _doc = doc._ID;
			string _signer = p.signEmployee4;
			string msg = p.signType.Equals( "1" ) ? GetFinalSignMessage() : GetSignMessage();
			string empids = GetSendMsgEmpIds();
			

			if( doc.mergeAfterSave )
			{
				try
				{
					doc.MergeAfterSave();
				}
				catch( Exception )
				{
					JS.Write( "alert({0});", AddJSArg( "Документы не были объединены, попробуйте позднее." ) );
				}
			}

			if (!allowOpenInDocView && !allowSendMsg)
				V3CS_Close( _doc ); //при закрытии по любому возврашяем код документа

			if( dv ) //OPENDOC
			{
				JS.Write( "srv4js('OPENDOC','id={0}&newwindow=1',", _doc );
				JS.Write( "function(rez,obj){" );
			}

			// OPENDOC callback: (если есть OPENDOC)
			// SENDMESSAGE
			if( dv && ms) DocViewSendMessage( _doc, _signer, msg, empids );


			if( dv ) //условие OPENDOC SUCCEESS/FAILURE
			{
				if( ms ) JS.Write( "if(!obj.error)" );
				else JS.Write( "if(!rez.error)" );
				JS.Write( "{" );
				V3CS_Close( _doc ); //при закрытии по любому возврашяем код документа
				JS.Write( "}else{" );
			}

			if( dv || rf )
			{
				if( ret ) V3CS_Close( _doc ); //при закрытии по любому возврашяем код документа
				else
				{
					if (p.signDoc.Equals("1") && p.editable.Equals("0"))
					{
						doc.LoadSigns();
						V3CS_RefreshSigns();
					}
					else
						V3CS_Navigate( Url4Reload );
				}
			}

			if( dv ) JS.Write( "}" ); //конец условия OPENDOC SUCCEESS/FAILURE

			if( !dv && ms) 
			{
				DocViewSendMessage( _doc, _signer, msg, empids );
			}

			if( dv && ms ) JS.Write( "},rez);" ); //SENDMESSAGE
			if( dv || ms ) JS.Write( "},null);" ); //SENDMESSAGE или OPENDOC

			openInDocView = true;

			return 0;
		}

		private void DocViewSendMessage(string _doc, string _signer, string msg, string empids )
		{
			JS.Write( "srv4js('SENDMESSAGE','id={0}&userId={1}&message={2}&checkall=1{3}',", _doc, _signer, msg, ( empids.Length > 0 ) ? "&empids=" + empids : "" );
			JS.Write( "function (rez,obj){" );

			// SENDMESSAGE callback:
			JS.Write( "if(rez.error){alert('Ошибка взаимодействия с архивом документов:\\n'+rez.errorMsg);}" );

		}

		private int TestSave( SaveParams p )
        {
            string text = doc.GetCmdTextSave(p.saveAs, p.signType, p.signEmployee4);
            JS.Write("window.clipboardData.setData('Text', {0});", AddJSArg(text)); 
            V3CS_Alert(text);
			return 0;
		}


		protected virtual void OnAfterSave()
		{
		}

        protected virtual void OnBeforeSave()
        {
        }

		#endregion

		protected virtual void CheckBeforeSign( Hashtable ht )
		{
			//	CheckBeforeSave(ht);//времменно
		}


		protected virtual void CheckBeforeFinalSign( Hashtable ht )
		{
			//	CheckBeforeSave(ht);//времменно
		}

		protected virtual void OnAfterRemoveSign()
		{
		}

		protected virtual void CheckBeforeSave( Hashtable ht )
		{
			//проверка номера
			if( doc.New )
				switch( doc.Type.NumGenType )
				{
					case Kesco.Lib.Web.DocTypes.NumGenTypes.CanNotBeGenerated:
						if( numberRequired )
							if( doc._Number.Length == 0 )
								ht[ "X5" ] = new OnCheckNotification( "Небходимо заполнить поля, выделенные желтым цветом.", true );
						break;
					case Kesco.Lib.Web.DocTypes.NumGenTypes.CanBeGenerated:
						if( numberRequired )
							if( doc._Number.Length == 0 && !doc.GenerateNumber )
								ht[ "X5" ] = new OnCheckNotification( "Небходимо заполнить поля, выделенные желтым цветом.", true );
						break;
					case Kesco.Lib.Web.DocTypes.NumGenTypes.MustBeGenerated:
						break;
				}
			else if( numberRequired && doc._Number.Length == 0 && !doc.GenerateNumber )
				ht[ "X5" ] = new OnCheckNotification( "Небходимо заполнить поля, выделенные желтым цветом.", true );

			//проверка заполненности обязательных полей
			if( !ValidateControls() ) ht[ "X5" ] = new OnCheckNotification( "Небходимо заполнить поля, выделенные желтым цветом.", true );

			//if (!CheckNecessaryFields()) return;
		}


		public virtual string GetSendMsgEmpIds()
		{
			return "";
		}


		protected virtual string GetSignMessage()
		{
			string _signText =  "";

			if ( doc != null && !doc.Unavailable && doc._Type.Length > 0 ) _signText = doc.Type.GetSignText(0);
			if (_signText.Length==0) _signText = "Электронная форма документа подписана";

			return _signText;
		}


		protected virtual string GetFinalSignMessage()
		{
			string _signText =  "";

			if ( doc != null && !doc.Unavailable && doc._Type.Length > 0 ) _signText = doc.Type.GetSignText(1);
			if (_signText.Length==0) _signText = "Работа завершена";

			return _signText;
		}


		protected override void RefreshView()
		{
			RefreshViewBaseDocs();
			V3CS_RefreshNumber();
		}


		protected virtual void RefreshViewBaseDocs()
		{
		}


		protected void DocCopy()
		{
			if( doc == null || doc.Unavailable || doc.DataUnavailable )
				JS.Write( "alert('Копировать документ невозможно! Данный документ недоступен или не имеет эл. формы.');" );
			else
				JS.Write( "window.setTimeout({0},500);",
                    AddJSArg("kesco_simpleWindowOpen('" + (url4copy != null ? url4copy : Request.RawUrl.Substring(0, Request.RawUrl.IndexOf('?'))) + "?parentid=" + doc._ID + "','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');")
				);
		}


		protected virtual void DocPage_V3EV_Closing( object sender, EventArgs e )
		{
            //if( doc.Modified )
            //{
            //    JS.Write( "if(confirm({0}))", AddJSArg( DocPage_GetResxValue( "confirmSaveChanges" ) ) );
            //    JS.Write( "{doSrvCmd('Save');event.returnValue=false;}" );

            //    ElCmd.SetAttribute( "blockV3EV", "true" );
            //}
		}


		private void DocName_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			doc._Name = doc._Name.Trim();
		}


		public string Url4Reload
		{
			get
			{
				string url = Request.Url.AbsolutePath + "?id=" + doc._ID;
				if( IsInDocView && InDocViewParam.Length== 0 ) url += "&docview=yes";
				if( InDocViewParam.Length > 0 ) url += "&docview=" + InDocViewParam;
				if( InDocViewPort.Length > 0 ) url += "&docviewport=" + InDocViewPort;
				if( InDocViewIpAddress.Length > 0 ) url += "&ipaddress=" + InDocViewIpAddress;
				if( Url4ReloadParams.Length > 0 ) url += Url4ReloadParams;
				if( noSign ) url += "&noSign=1";


				return url;
			}
		}


		protected void V3CS_RefreshNumber()
		{
			StringWriter w = new StringWriter();
			RenderNumberContent( w );
			JS.Write( "if(document.all('docNumber'))document.all('docNumber').innerHTML={0};", AddJSArg( w.ToString() ) );
		}

        public override void V3CS_SetFocus( string controlID )
		{
			if( controlID.Equals( "DocNumber" ) )
			{
				if( doc.New )
					switch( doc.Type.NumGenType )
					{
						case Kesco.Lib.Web.DocTypes.NumGenTypes.CanNotBeGenerated:
							base.V3CS_SetFocus( "docNumberInp" );
							break;
						case Kesco.Lib.Web.DocTypes.NumGenTypes.CanBeGenerated:
							if( doc.GenerateNumber ) base.V3CS_SetFocus( "docNumberBtn" );
							else base.V3CS_SetFocus( "docNumberInp" );
							break;
						case Kesco.Lib.Web.DocTypes.NumGenTypes.MustBeGenerated:
							break;
					}
				else
				{
					base.V3CS_SetFocus( "docNumberInp" );
				}
			}
			else
				base.V3CS_SetFocus( controlID );
		}

		#region Rendering

		protected void RenderFieldValue( TextWriter w, Kesco.Lib.Web.DocTypes.Field f )
		{
			string s;
			switch( f.FieldType.ID )
			{
				case 5: //date
					s = doc.GetPropData( f );
					if( s.Length > 0 )
						w.Write( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( s ).ToString( "dd.MM.yyyy" ) );
					break;
				case 8:
					s = doc.GetPropData( f );
					if( s.Length > 0 )
						w.Write( Number.FormatNumber( s, f.DecimalScale, 99, " " ) );
					break;
				case 10:
					s = doc.GetPropData( f );
					if( s.Length > 0 )
						RenderListValue( w, s, f.ListItems, ';', ';' );
					break;

				case 21:
					RenderBaseDocsHTML( w, f );
					break;

				case 32:
					s = doc.GetPropData( f );
					if( s.Length > 0 )
						RenderPersonValue( w, s, null );
					break;
			}
		}


		public string GetSignsHtml()
		{
			TextWriter w = new StringWriter();
			if( entityID > 0 ) RenderSigns( w );
			RenderHeader( w );
			w.Write( "<BR>" );
			return w.ToString();
		}


		public string GetBaseDocsHTML( Kesco.Lib.Web.DocTypes.Field f )
		{
			StringWriter w = new StringWriter();
			RenderBaseDocsHTML( w, f );
			return w.ToString();
		}


		protected void RenderBaseDocsHTML( TextWriter w, Kesco.Lib.Web.DocTypes.Field f )
		{
			V2.Docs.Doc[] arr = doc.GetBaseDocs( f );
			if( arr.Length == 0 ) return;

			w.Write( "<TABLE cellspacing=\"0\" cellpadding=\"0\">" );
			foreach( V2.Docs.Doc d in arr )
			{
				w.Write( "<TR>" );

				if( !IsPrintVersion && DocEditable ) w.Write( @"<TD><IMG src=""/styles/removefromList.gif"" style=""cursor:hand;"" alt=""убрать из списка"" onclick=""doSrvCmd('RemoveBaseDoc','{0}','{1}')""></TD>", d._ID, f == null ? "" : f._ID );

				w.Write( "<TD width='99%'>" );

				RenderLinkDoc( w, d._ID );
				if( d.Unavailable ) w.Write( "#" + d._ID );
				else w.Write( d.FullName );
				RenderLinkEnd( w );

				w.Write( "</TD>" );

				w.Write( "</TR>" );

				if (doc._Date.Length > 0 && d._Date.Length > 0 && doc.Date < d.Date)
				{
					w.Write("<TR><TD colspan='2'>");
					RenderNtf(w, new ArrayList() { NTF_DateBaseDoc });
					w.Write("</TD></TR>");
				}

			}
			w.Write( "</TABLE>" );
		}


		private void RenderLinkedDocsInfo( TextWriter w )
		{
			DataTable dt = GetSettingsLinkedDocsInfo();
			if( dt.Rows.Count == 0 ) return;

			DataView dv = new DataView();
			dv.Table = dt;
			dv.Sort = "ПорядокВыводаВОсновании";
			dv.RowFilter = "КодТипаДокументаОснования=" + doc._Type;
			GetLinkedDocsInfo( w, dv );
		}


		private DataTable GetSettingsLinkedDocsInfo()
		{
			DataTable dt = new DataTable( "Settings" );
			string _sql = string.Format( Kesco.Lib.Web.DocTypes.SQLQueries.q_СвязиТиповДокументов_Вытекающие, doc._Type );
			Env.Docs.Find( _sql, dt );
			return dt;
		}


		private void GetLinkedDocsInfo( TextWriter w, DataView dv )
		{
			DataTable dt;
			for( int i = 0; i < dv.Count; i++ )
			{
				dt = new DataTable( "Dcs" );
				doc.LoadSequelDocs( dv[ i ][ "КодТипаДокументаВытекающего" ].ToString(), dv[ i ][ "КодПоляДокумента" ].ToString(), dt );
				RenderLinkedDocsInfoDetails( w, dt, 
					DocPage_GetResxValue( "listFollowType" ), 
					DocPage_GetResxValue( "oneFollowType" ),
					dv[ i ][ "КодТипаДокументаВытекающего" ].ToString(), dv[ i ][ "ТипСвязи" ].ToString(), dv[ i ][ "КодПоляДокумента" ].ToString(),
					dv[ i ][ "ПолеДокумента" ].ToString(), dv[ i ][ "ПолеДокументаEn" ].ToString() );
			}
		}


		private void RenderLinkedDocsInfoDetails( TextWriter w, DataTable dt, string _title, string _oneTitle, string _type, string _linkType, string fieldId, string field, string fieldEn )
		{
			DataView dvSys = new DataView();
			dvSys.Table = dt;

			DataView dv = new DataView();
			dv.Table = dt;
			dv.Sort = "КодРесурса1, ДатаДокумента";

			V2.Docs.Doc d = null;
			Currency cur = null;

			string curSml = "&nbsp;";
			int curScale = 2;
			decimal sum = 0;
			
			Kesco.Lib.Web.DocTypes.DocType dtp = new Kesco.Lib.Web.DocTypes.DocType( _type );
			if( !dtp.Unavailable )
			{
				w.Write( "<table border=0 style='BORDER-COLLAPSE:collapse;'>" );
				w.Write( "<tr>" );
				w.Write( "<td {0}>", ( dv.Count == 0 ? "style=\"padding-bottom:15px;\"" : "" ) );
				if( _linkType == "21" || _linkType == "11") w.Write( _oneTitle );
				else w.Write( _title );
				w.Write( " \"" + ( culture.Equals( "ru" ) ? dtp._Name : dtp._NameEng ) + "\"" );
				w.Write( " ("+ DocPage_GetResxValue( "LBL_ПоПолю" )+" \"" + ( culture.Equals( "ru" ) ? field : fieldEn ) + "\")" );

				/* ссылку на создание (связывание с документом) выводим в случае, если тип связи
					(типы связи 12, 22 - означают, что может быть несколько вытекающих; 11, 21 - только 1 вытекающий)
					и количество уже связанных документов это допускают */
				if( _linkType == "12" || _linkType == "22" || dv.Count == 0 )
				{
					// для допускающих несколько вытекающих документов - выводим диалог (выбор или привязка к существующему)
					if( _linkType == "12" || _linkType == "22" )
					{
						StringCollection col = new StringCollection();
						foreach( DataRow dr in dt.Rows )
							col.Add( dr[ "КодДокумента" ].ToString() );

						w.Write( " <a href=\"#\" onclick=\"return false;\"><img style=\"border:0;cursor:pointer;\" border=\"0\" src=\"/styles/new.gif\" title=\"{0}\"", DocPage_GetResxValue( "listNewDoc" ) );

						var _form = Kesco.Lib.Web.Config.Settings.AbsoluteUriByRequest(Context.Request, "linkedDoc.ashx");

						w.Write(" onclick=\"Kesco.windowShowModalDialog('{6}?type={0}&Id={1}&linkType={2}&basedate={3}&field={4}&linkedDocs={5}',null," +
							"'resizable:no;dialogHeight:140px;dialogWidth:520px;center:yes;status:no;help:no;');\"/></a>",
							_type, 
							doc.ID, 
							_linkType, 
							doc.Date.ToString( "yyyyMMdd" ), 
							fieldId, 
							Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col ),
							_form);
					}
					// для допускающих 1 вытекающий - сразу открываем создание нового документа на основе текущего
					else
					{
						string url = dtp._Url + ( dtp._Url.IndexOf( "?" ) > 0 ? "&" : "?" ) + "DocId=" + doc.ID + "&fieldId=" + fieldId;

                        w.Write(" <a href='{1}' target=\"blank\"><img style=\"border:0;cursor:pointer;\" border=\"0\" src=\"/styles/new.gif\" title=\"{0}\" /></a>", DocPage_GetResxValue("listNewDoc"), url);
                     
					}
				}
				w.Write( ":</td>" );
				w.Write( "</tr>" );
				w.Write( "</table>" );
			}

			if( dv.Count == 0 ) return;
			else w.Write( "<table border=0 style='BORDER-COLLAPSE:collapse;padding-bottom:15px;'>" );
			for( int i = 0; i < dv.Count; i++ )
			{
				d = new V2.Docs.Doc( dv[ i ][ "КодДокумента" ].ToString() );
				if( d.Unavailable ) continue;
				if( d._Resource1.Length > 0 )
				{
					cur = new Currency( d._Resource1 );
					cur._PersonID = doc._Person1;
					if( cur.Unavailable || cur.ParentOf( V2.Resources.Resource._Money ) ) curSml = "&nbsp;";
					else
					{
						curSml = cur.CurrencySymbol;
						curScale = int.Parse( cur._UnitScale );
					}
				}
				else
					curSml = "&nbsp;";

				w.Write( "<tr>" );
				w.Write( "<td style='PADDING-LEFT:10px;' valign='top'>" );
				RenderLinkDoc( w, d._ID );
				w.Write( "<img src='/styles/DocMain.gif' border=0>" );
				RenderLinkEnd( w );
				w.Write( "</td>" );
				w.Write( "<td noWrap valign='top'>" );
				RenderLinkDoc( w, d._ID );
				w.Write( ( d._Number.Length > 0 ) ? DocPage_GetResxValue( "lN" ) + " " + d._Number + " " : "" );
				if( d._Date != "" ) w.Write( DocPage_GetResxValue( "lD" ) + " " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( d._Date ).ToString( "dd.MM.yyyy" ) );
				RenderLinkEnd( w );
				w.Write( "</td>" );
				w.Write( "<td noWrap valign='top'style='PADDING-LEFT:5px;'>" );
				if( d.Finished ) w.Write( DocPage_GetResxValue( "listComplete" ) );
				else if( d.Signed ) w.Write( DocPage_GetResxValue( "listSigned" ) );
				else w.Write( DocPage_GetResxValue( "listNotSigned" ) );
				w.Write( "</td>" );
				w.Write( "<td align='right' noWrap valign='top' style='PADDING-LEFT:5px;'>" );
				if( d._Money1.Length > 0 )
					RenderNumber( w, d._Money1, curScale );
				else
					w.Write( "&nbsp;" );
				w.Write( "</td>" );
				w.Write( "<td valign='top'>" );
				w.Write( curSml );
				w.Write( "</td>" );
				w.Write( "<td valign='top' style='PADDING-LEFT:5px;'>" );
				w.Write( d._Description.Length == 0 ? "&nbsp;" : d._Description );
				w.Write( "</td>" );
				w.Write( "</tr>" );

				if( !dv[ i ][ "КодРесурса1" ].Equals( DBNull.Value ) && ( ( i < dv.Count - 1 && !dv[ i + 1 ][ "КодРесурса1" ].Equals( dv[ i ][ "КодРесурса1" ] ) )
					|| i == dv.Count - 1 ) )
				{
					dvSys.RowFilter = "КодРесурса1=" + dv[ i ][ "КодРесурса1" ].ToString();
					if( dvSys.Count > 1 )
					{
						sum = System.Convert.ToDecimal( dt.Compute( "SUM(Money1)", "КодРесурса1=" + dv[ i ][ "КодРесурса1" ].ToString() ) );
						w.Write( "<tr>" );
						w.Write( "<td colspan=3 align='right'>" );
						w.Write( DocPage_GetResxValue( "listTotal" ) + ":" );
						w.Write( "</td>" );
						w.Write( "<td align='right' noWrap style='PADDING-LEFT:5px;'>" );
						RenderNumber( w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( sum, curScale ), curScale );
						w.Write( "</td>" );
						w.Write( "<td>" );
						w.Write( curSml );
						w.Write( "</td>" );
						w.Write( "<td>" );
						w.Write( "&nbsp;" );
						w.Write( "</td>" );
						w.Write( "</tr>" );
					}
				}
				curScale = 2;
				curSml = "&nbsp;";
			}

			w.Write( "</table>" );
		}


		protected void RenderMenu( TextWriter w )
		{
			if( IsPrintVersion )
			{
				if( !doc.New ) RenderBarCode( w );
				return;
			}

			RenderMenuButtons( w );
			//RenderMenuPrint(w);

			if( !doc.New ) RenderLinkedDocsInfo( w );
		}


		protected virtual void RenderMenuButtons( TextWriter w )
		{
			if( DocEditable ) RenderSaveButton( w );
			RenderRefreshButton( w );
			//if(!IsPrintVersion) RenderReloadButton(w);
			RenderCopyButton( w );
			RenderHelpButton( w );
		}


		protected virtual void RenderMenuButtons( TextWriter w, ref short tabIndex )
		{
			if( DocEditable ) RenderSaveButton( w );
			RenderRefreshButton( w, tabIndex++ );
			//if(!IsPrintVersion) RenderReloadButton(w);
			RenderCopyButton( w );
			RenderHelpButton( w );
		}


		private void RenderSaveButton( TextWriter w )
		{
			if( Thread.CurrentThread != th )
				throw new Exception( "Текущий поток отличается от потока, в котором производилась настройка локализации." );
			if( !Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName.Equals( culture ) )
			{
				Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = CorporateCulture.GetCorporateCulture( culture );
				th = Thread.CurrentThread;

				//throw new Exception( "Локализация текущего потока - " + Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName + " отличается от заданной локализации страницы - " + culture );
			}


			w.Write( "<input type=\"button\" title='"+rc4Page.GetString("titleSave")+"'  style=\"BACKGROUND: buttonface url(/Styles/save.gif) no-repeat left center; height:25px;\" id=\"btSave\" onclick=\"if(document.activeElement==this) " );
			w.Write( "doSrvCmd('Save');" );
			w.Write( "\" value=\" {0}\">", rc4Page.GetString( "cmdSave" ) );
		}


		private void RenderRefreshButton( TextWriter w )
		{
			RenderRefreshButton( w, 0 );
		}


		private void RenderRefreshButton( TextWriter w, short tabIndex )
		{
			w.Write( "<input {0} type=\"button\" style=\"BACKGROUND: buttonface url(/Styles/refresh.gif) no-repeat left center; height:25px\" id=\"btRefresh\" onclick=\"if(document.activeElement==this) ", tabIndex == 0 ? "" : ( "tabIndex=" + tabIndex ) );
			w.Write( "doSrvCmd('RefreshView');" );
			w.Write( "\" value=\" {0}\" title=\"{1}\">", rc4Page.GetString( "cmdRefresh" ), rc4Page.GetString( "cmdRefreshDescription" ) );
		}


		private void RenderReloadButton( TextWriter w )
		{
			w.Write( "<input type=\"button\" style=\"BACKGROUND: buttonface url(/Styles/refresh.gif) no-repeat left center; height:25px\" id=\"btRefresh\" onclick=\"if(document.activeElement==this) " );
			w.Write( "doSrvCmd('Reload');" );
			w.Write( "\" value=\" Обновить данные\" title=\"Данные перегружаются.\">" );
		}


		private void RenderCopyButton( TextWriter w )
		{
			if( doc.New || doc.DataUnavailable || IsPrintVersion ) return;
			if( !CopyDataFrom( "" ) ) return;

			w.Write( "<input type=\"button\" style=\"BACKGROUND: url(/Styles/copy.gif) buttonface no-repeat left center; height: 25px; width:150px \" id=\"btCopy\" value=\" " + rc4Page.GetString("cmdCopy") + "\" title=\"" + rc4Page.GetString("cmdCopyTooltip") + "\" onclick=\"if(document.activeElement==this) doSrvCmd('DocCopy');\">" );
		}


		protected void RenderMenuPrint( TextWriter w )
		{
			if( doc.New || doc.DataUnavailable || IsPrintVersion || IsInDocView ) return;

            Kesco.Lib.Web.DocTypes.PrintForm[] frms = doc.Type.PrintForms;

			if( frms.Length == 0 ) return;

			w.Write( "<table><tr><td valign=top>Печатные формы:</td><td valign=top>" );

			for( int i = 0; i < frms.Length; i++ )
				w.Write( "<a href=\"{0}&autoprint=\" target=\"for_print\"><img src=\"/styles/print.gif\" border=\"0\">{1}</a><br>", frms[ i ].GetUrlWithID( doc._ID ), frms[ i ]._Name );

			w.Write( "</td></tr></table>" );
		}


		public override void RenderTitle( TextWriter w )
		{
			if( doc._Name.Length > 0 ) w.Write( doc._Name );
			else if( IsRusLocal ) w.Write( doc.Type.Name );
			else if( IsEstLocal ) w.Write( doc.Type.NameEst );
			else w.Write( doc.Type.NameEng );

			if( doc.New ) w.Write( " ({0})", DocPage_GetResxValue( "newDoc" ) );
			else
			{
				if( doc._Number.Length > 0 ) w.Write( " " + DocPage_GetResxValue( "lN" ) + " {0}", doc._Number );
				if( doc._Date.Length > 0 ) w.Write( " " + DocPage_GetResxValue( "lD" ) + " {0}", doc.Date.ToString( "dd.MM.yyyy" ) );
			}
		}


		protected virtual void RenderHeader( TextWriter w )
		{
			w.Write( "<div class='docHeader blackA'>" );

			if( !IsInDocView && !IsPrintVersion && !doc.New )
			{
				w.Write( "<a href=\"javascript:doSrvCmd('ShowInDocView', {0});\" title=\"{1}\">", ( doc._MainImage.Length > 0 ? "1" : "0" ), DocPage_GetResxValue( "cmdOpenDoc" ) );
				if( doc._MainImage.Length > 0 )
					w.Write( "<img src=\"/Styles/DocMain.gif\" border=\"0\" style=\"vertical-align:middle;\"/>" );
			}

			if( doc._Name.Length > 0 ) w.Write( doc._Name );
			else if( IsRusLocal ) w.Write( doc.Type.Name );
			else if( IsEstLocal ) w.Write( doc.Type.NameEst );
			else w.Write( doc.Type.NameEng );

			if( doc.New ) w.Write( " ({0})", DocPage_GetResxValue( "newDoc" ) );
			else
			{
				if( doc._Number.Length > 0 ) w.Write( " " + DocPage_GetResxValue( "lN" ) + "<span class=\"docHeaderNumber\">{0}</span>", doc._Number );
				if( doc._Date.Length > 0 ) w.Write( " " + DocPage_GetResxValue( "lD" ) + " <span class=\"docHeaderNumber\">{0}</span>", doc.Date.ToString( "dd.MM.yyyy" ) );
			}

			if( !IsInDocView && !IsPrintVersion && !doc.New ) w.Write( "</a>" );
			w.Write( "</div>" );
		}


		protected virtual void V3CS_RefreshSigns()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			System.IO.StringWriter wt = new System.IO.StringWriter();
			RenderSigns(w, wt);
			JS.Write("if (document.all('divDocSigns')) document.all('divDocSigns').innerHTML={0};", AddJSArg(w.ToString()));
			JS.Write(wt.ToString());
		}


		protected virtual void RenderSigns( TextWriter w )
		{
			System.IO.StringWriter wt = new System.IO.StringWriter();
			RenderSigns(w, wt);
		}


		protected virtual void RenderSigns( TextWriter w, TextWriter wt )
		{
			if (!postRequest)
				w.Write("<div id='divDocSigns'>");

			w.Write( "<table cellpadding=0 cellspacing=0 width='100%' border=0>" );
			w.Write( "<tr>" );
			w.Write( "<td width='1%' align='left' valign='top' noWrap>" );

			// Вывод признака версии формы: G1, G2, G....
			if( generationNumber > 0 )
				w.Write( "<span style=\"color:lightGrey;font-weight:bold;padding:0 0 10px;\">G{0}</span>", generationNumber );

			if( doc != null && !doc.Unavailable
				&& doc._Type.Length > 0 && !doc.Type.Unavailable && doc.Type._Url.Length > 0 )
			{
				if( !doc.Signed && IsInDocView && !IsPrintVersion )
				{
					w.Write( "<div class=\"blackA\" width='100%' align='left'>" );

					w.Write("<a class='lnkbtn' href='#' onclick=\"Kesco.windowOpen('{0}{1}id={2}', '_blank', null, 'opendoc');return false;\" title='{3}'>", doc.Type._Url, doc.Type._Url.IndexOf( "?" ) > 0 ? "&" : "?", doc._ID, DocPage_GetResxValue( "msgEdit" ) );

					w.Write( "<img src='/styles/edit.gif' border=0> {0}", DocPage_GetResxValue( "lEdit" ) );
					w.Write( "</a>" );
					w.Write( "</div>" );
				}
			}
			w.Write( "</td>" );

			w.Write( "<td noWrap>" );

			if( !noSign )
			{
				bool enableAddSigns = true;
				w.Write( "<div class=\"signs\">" );
				if( !doc.New )
				{
					SqlCommand cm = new SqlCommand( "sp_ПодписиДокумента", new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document ) );
					cm.CommandType = CommandType.StoredProcedure;
					cm.Parameters.Add( "@КодДокумента", doc._ID );
					SqlParameter enableSigns = cm.Parameters.Add( "@МожноПодписать", SqlDbType.SmallInt );
					enableSigns.Direction = ParameterDirection.Output;

					w.Write( "<table>" );
					try
					{
						cm.Connection.Open();
						SqlDataReader dr = cm.ExecuteReader();
						if( dr.HasRows )
						{

							while( dr.Read() )
							{
								w.Write( "<tr><td valign=\"top\" class=\"edited\" noWrap>{0}</td>", dr["ТекстПодписи"] );

								// Подписант / подписант ЗА
								w.Write( "<td valign=\"top\" class=\"edited\">" );
								if( !dr["КодСотрудника"].Equals( dr["КодСотрудникаЗА"] ) )
								{
									rndEmployee.RenderLink( w, dr["КодСотрудникаЗА"].ToString() );
									w.Write( dr["ФИОЗА"] );
									rndEmployee.RenderLinkEnd( w );
									w.Write( " / " );
								}
								rndEmployee.RenderLink( w, dr["КодСотрудника"].ToString() );
								w.Write( dr["ФИО"] );
								rndEmployee.RenderLinkEnd( w );
								w.Write( "</td>" );

								// Дата подписи - Вывод даты скриптом, т.к. только клиент знает свой локальный часовой пояс. Другие времена в блоке подписей - аналогично.
								w.Write( "<td valign=\"top\" class=\"edited\" ><div id='divDocSign{0}'>", dr["КодПодписиДокумента"] );
								if( postRequest )
									wt.Write(@"if (document.all('divDocSign{2}')) document.all('divDocSign{2}').innerText=Kesco_ClientToLocalTime('{0}','{1}');", dr.GetDateTime( dr.GetOrdinal( "Дата" ) ).ToString( "yyyy-MM-dd HH:mm:ss" ), "dd.mm.yyyy hh:mi:ss", dr["КодПодписиДокумента"] );
								else
									w.Write( "<script>document.write(Kesco_ClientToLocalTime('{0}','{1}'));</script>", dr.GetDateTime( dr.GetOrdinal( "Дата" ) ).ToString( "yyyy-MM-dd HH:mm:ss" ), "dd.mm.yyyy hh:mi:ss" );
								w.Write( "</div></td>" );

								// ссылка на удаление подписи
								if( !IsPrintVersion && !"yes".Equals(Request["readonly"]) )
									if( System.Convert.ToInt16( dr["МожноУдалить"] ) == 1 )
										w.Write( "<td><img src=\"/Styles/delete.gif\" border=\"0\" alt=\"{0}\" style=\"CURSOR:hand\" onclick=\"doSrvCmd('RemoveSign','{1}','1');\"></td>",
											DocPage_GetResxValue( "lCancelSign" ), dr["КодПодписиДокумента"] );
									else
										w.Write( "<td>&nbsp;</td>" );

								w.Write( "</tr>" );
							}
						}

						dr.Close();
						enableAddSigns = System.Convert.ToInt16( enableSigns.Value ) == 1 ;
					}
					catch (SqlException sex)
					{
						throw new DetailedException( sex.Message, sex, cm, Kesco.Lib.Web.DBManager.DBModule.GetSqlExceptionPriority(sex) );
					}
					catch (Exception ex)
					{
						throw new DetailedException( ex.Message, ex, ex.StackTrace );
					}
					finally
					{
						cm.Connection.Close();
					}
				}
				else
					w.Write( "<table>" );

				if( !IsPrintVersion && !doc.Finished && enableAddSigns )
					w.Write(@"
<tr><td colspan=""{2}"">
<script language=""javascript"">
function signDoc(type){{
    var sCommon = document.getElementById('sign-common');
    var sFinal = document.getElementById('sign-final');
    if (sCommon!=null) sCommon.onclick = null;
    if (sFinal!=null) sFinal.onclick = null;


	window.setTimeout(function(){{
		if (sCommon!=null) sCommon.onclick = function(){{signDoc('sign-common');}};
		if (sFinal!=null) sFinal.onclick = function(){{signDoc('sign-final');}};
	}}, 1000);

	if(type == 'sign-final') doSrvCmd('AddSign','1');
	else doSrvCmd('AddSign','0');
}}
</script>
<table style=""width:100%;"" cellpadding = ""0"" cellspacing = ""0""><tr>
	<td style=""text-align:left;"" noWrap><A id=""sign-final"" style=""color:#6495ED"" href=""javascript:void(0)"" onclick=""signDoc('sign-final');"">{0}</A></td>
	<td style=""text-align:right;"" noWrap><A id=""sign-common"" class=""lnkbtn"" href=""javascript:void(0)"" onclick=""signDoc('sign-common');"">{1}</A></td>
</tr></table></td>",
						DocPage_GetResxValue( "cmdSignFinal" ), 
						DocPage_GetResxValue( "cmdSign" ),
						( IsPrintVersion ? "3" : "4" ) );

					w.Write( "</table>" );
				w.Write( "</div>" );
			}
			else if(doc.New)
				w.Write( "&nbsp;" );

			#region надпись "Документ не по проектам холдинга"

			if(!doc.New)
			{
				SqlCommand cmd=new SqlCommand( System.String.Format(@"
DECLARE @Tbl TABLE(КодЛица int, Положение int)
INSERT @Tbl  SELECT КодЛица, Положение FROM vwЛицаДокументов (nolock) WHERE КодДокумента = {0}

IF EXISTS(SELECT * FROM Справочники.dbo.vwЛица Y (nolock) WHERE Y.КодЛица IN (SELECT КодЛица FROM @Tbl) AND КодБизнесПроекта IS NOT NULL)
    SELECT 1 
ELSE
    SELECT 0
"
                    , doc.ID), new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document ));
				try
				{
					cmd.Connection.Open();

					if((int)cmd.ExecuteScalar() == 0)
					{
						w.Write("<div id='msgNoBProject' style='color:red; text-align:right;'>");
						w.Write(DocPage_GetResxValue( "msgNoBProject" ));
						w.Write("</div>");
					}
					else
						w.Write( "&nbsp;" );
				}
				catch( Exception ex )
				{
					throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cmd );
				}
				finally
				{
					cmd.Connection.Close();
				}
			}

			#endregion

			w.Write( "</td>" );

			w.Write( "</tr>" );
			w.Write( "</table>" );

			if (!postRequest)
				w.Write("</div>");
		}


		private void RenderDialogMultipleSigner( TextWriter w, SaveParams p, Corporate.Employee[] arr )
		{
			w.Write( @"<html><head><title>" + DocPage_GetResxValue( "msgSign"  ) + @" ...</title>
<style> 
BODY {FONT-SIZE: 8pt; BACKGROUND-COLOR: buttonface; MARGIN: 0px; FONT-FAMILY: Verdana;}
TABLE{FONT-SIZE: 8pt; FONT-FAMILY: Verdana;}
input.buttons { FONT-SIZE: 8pt; background-color: buttonface; height: 24px; padding: 0; margin:0; width:100%; }
</style>

</head><body onload=""SetSize();"">
<script language=javascript>
	window.returnValue='CANCEL';
</script>
<div id='divMain' style='border: 0px dashed silver;'>
" );
			if (p.signType.Equals("1"))
				w.Write(@"
	<table ID='Table1'>
	<tr>
		<td><img id='img1' src='/Styles/attention.gif' width='40'' height='40'></td>
		<td>"+ rc4DocPage.GetString( "msgFinishSign" )+ @"</td>
	</tr>
	<tr>
		<td colspan='2' align='center'>
				");

			foreach( Corporate.Employee empl in arr )
			{
				w.Write( "<input class=\"buttons\" type=\"button\" value=\"{1}{0}\"", empl.IsCurrent ? "" : " "  + DocPage_GetResxValue( "msgAs"  ) + " [" + (empl.UserName(IsRusLocal)) + "]", DocPage_GetResxValue( "msgSign"  ) );
				w.Write( " style=\"width:100%\"" );
				w.Write( " onclick=\"window.returnValue='{0}:'+(sendMessage.checked?'1':'0');window.close();\"", empl._ID );
				w.Write( "/>" );
			}

			w.Write( "<input class=\"buttons\" type=\"button\" value=\"{0}\" style=\"width:100%\" onclick=\"window.close();\">", DocPage_GetResxValue( "msgCancel" ) );

			w.Write(@"");

			bool disableSendMsg = "yes".Equals(Request["noSendMsg"]);

			if (p.signType.Equals("1"))
			{
				w.Write(@"
		</td>
		</tr>
		<tr style='{2}'>
			<td  colspan=2 align=""right"" ><label for='sendMessage'>{0}</label><input id=""sendMessage"" type=""checkbox"" {1} {2} NAME=""sendMessage"">
			</td>
		</tr>
		</table>
						",
						DocPage_GetResxValue("msgSendFinishMsg"),
						((Config.Env.DBM_ConfigDV.ПодписьВыполненоСообщение.Equals("0") || disableSendMsg)?"":"checked"),
						(disableSendMsg)?"display: none;":""
					);
			}
			else
			{
				w.Write(@"
					<div style=""WIDTH:100%;height: 30px;"" align=""right"" >
								&nbsp;<span style='{2}'><label for='sendMessage'>{0}</label><input id=""sendMessage"" type=""checkbox"" {1} NAME=""sendMessage""></span>
							</div>",
						DocPage_GetResxValue("msgSendFinishMsg"),
						(disableSendMsg)?"":"checked",
						(disableSendMsg)?"display: none;":""
					);
			}
			w.Write(@"
	</div>
</body>
<script language=javascript>
function SetSize()
{
	window.dialogHeight = (document.all('divMain').offsetHeight + 5) + 'px';
}
</script>
");
			w.Write( "</html>" );
		}


		/// <summary>
		/// Вывод строк с реквизитами документа: Номер + Дата и Название документа
		/// </summary>
		/// <param name="w">Response.Output</param>
		/// <param name="colspan">количество столбцов, которые объединяем в первых двух строках с правой стороны</param>
		protected void RenderDocNumDateNameRows( TextWriter w, int colspan )
		{
			RenderDocNumDateNameRows( w, colspan > 1 ? "colspan=\"" + colspan + "\"" : "" );
		}


		private void RenderDocNumDateNameRows( TextWriter w, string colspan )
		{
			w.Write( @"
			<tr>
				<td vAlign=""top"">{0} :</td>
				<td width=""100%"" style=""padding-left:0px"" {1}>
					<table width=""100%"" cellSpacing=""0"" cellPadding=""0"">
						<tr>
							<td width=""150px"" vAlign=""top"" noWrap>", DocPage_GetResxValue( "lblDocNumber" ), colspan );
			RenderNumber( w );
			w.Write( @"</td>
							<td width=""50px"" vAlign=""top"" noWrap align=""right"">{0} :</td>
							<td vAlign=""top"" noWrap>", DocPage_GetResxValue( "lblDate" ) );
			DocDate.Render( w );
			w.Write( @"</td>
						</tr>
					</table>
				</td>
			</tr>" );

			// Строку с названием выводим в случае, если оно есть у документа или его можно задать (т.е. редактируем док-т)
			if( doc.Type.NameExist && ( DocEditable || doc._Name.Length > 0 ) )
			{
				w.Write( @"
				<tr>
					<td vAlign=""top"" title=""{2}"" noWrap>{0} :</td>
					<td vAlign=""top"" {1}>", DocPage_GetResxValue( "lblDocName" ), colspan, DocPage_GetResxValue( "lblNameTitle" ) );
				DocName.Render( w );
				w.Write( @"</td>
				</tr>" );
			}
		}


		protected void RenderDocDescription( TextWriter w, int colspan )
		{
			RenderDocDescription( w, colspan > 1 ? "colspan=\"" + colspan + "\"" : "" );
		}


		private void RenderDocDescription( TextWriter w, string colspan )
		{
			w.Write( @"
			<tr>
				<td vAlign=""top"">{0} :</td>
				<td width=""100%"" {1}>", DocPage_GetResxValue( "lblDescription" ), colspan );
			RenderDescriptionControl( w );
			w.Write( @"</td>
			</tr>" );
		}

		protected void RenderDescriptionControl( TextWriter w )
		{
            DocDescription.Render( w );
        }

        protected void RenderNumber( TextWriter w )
		{
			w.Write( "<div id=\"docNumber\">" );
			RenderNumberContent( w );
			w.Write( "</div>" );
		}

		protected void RenderNumberContent( TextWriter w )
		{
			if( !DocEditable || IsPrintVersion || numberReadOnly )
			{
				if (!numberNotExists) w.Write( HttpUtility.HtmlEncode( doc._Number ) );
				RenderNumberNotExistsInput( w );
				return;
			}

			if( doc.Type.NumGenType == Kesco.Lib.Web.DocTypes.NumGenTypes.MustBeGenerated )
			{
				if( doc.New ) w.Write( "<nobr>{0}</nobr><br>", DocPage_GetResxValue( "generatingNumberOfDocument" ) );
				else w.Write( "<nobr>{0}</nobr>", HttpUtility.HtmlEncode( doc._Number ) );
			}
			else if( doc.Type.NumGenType == Kesco.Lib.Web.DocTypes.NumGenTypes.CanNotBeGenerated )
			{
				RenderNumberInput( w );
				RenderNumberNotExistsInput( w );
			}
			else
			{
				if( doc.IsNumberGenerationAvailable() )
				{
					if( doc.GenerateNumber )
					{
						w.Write( "<nobr>{0}</nobr><br/>", DocPage_GetResxValue( "generatingNumberOfDocument" ) );
						w.Write( "<A class=\"lnkbtn\" id=\"docNumberBtn\" href=\"javascript:doSrvCmd('GenerateNumber','0');\">{0}</A>", DocPage_GetResxValue( "typeNumberOfDocument" ) );
					}
					else
					{
						RenderNumberInput( w );
						w.Write( "<br><A class=\"lnkbtn\" id=\"docNumberBtn\" href=\"javascript:doSrvCmd('GenerateNumber','1');\">{0}</A>", DocPage_GetResxValue( "generateNumberOfDocument" ) );
						RenderNumberNotExistsInput( w );
					}
				}
				else
				{
					RenderNumberInput( w );
					RenderNumberNotExistsInput( w );
				}
			}
		}


		private void RenderNumberInput( TextWriter w )
		{
			if( !postRequest && !doc.New && doc._Number.Length == 0 && !numberRequired ) return;

			w.Write( "<input value=\"{0}\" id=\"docNumberInp\" maxLength=\"50\" class=\"v3inp\" ", HttpUtility.HtmlEncode( doc._Number ) );

			//если номер изменился
			//w.Write(" onchange=\"doSrvCmd('SetNumber',this.value);\"");
			w.Write( " onkeydown=\"switch(event.keyCode){case 13: event.keyCode=9;break;}\"" );
			w.Write( " onbeforedeactivate=\"if(frmXml.documentElement.getAttribute('dn')!=this.value){frmXml.documentElement.setAttribute('aep',event.toElement?event.toElement.id:'Next');doSrvCmd('SetNumber',this.value)};\"" );

			w.Write( " style=\"width:200px;" );
			if( numberRequired )
				if( doc._Number.Trim().Length == 0 )
					w.Write( "background-color:#{0:x}{1:x}{2:x};", KescoControl.EmergencyColor.R, KescoControl.EmergencyColor.G, KescoControl.EmergencyColor.B );
			w.Write( "\"" );

			w.Write( " />" );
		}


		/// <summary>
		/// Вывод чек-бокса - документ не имеет номера
		/// </summary>
		private void RenderNumberNotExistsInput( TextWriter w )
		{
			if( numberRequired || (!DocEditable || IsPrintVersion) && !numberNotExists ) return;

			w.Write( "<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tr><td>" );
			if( !DocEditable || IsPrintVersion )
				w.Write( "&nbsp;<img style=\"vertical-align:middle;\" src=\"?_rc=icon&src=CheckBoxDisabled{0}.gif\"/>", numberNotExists ? "Checked" : "Unchecked" );
			else
			{
				w.Write( "<input id=\"numberNotExistsInp\" style=\"margin-top:3px;\" type=\"image\" src=\"?_rc=icon&src=CheckBoxEnabled{0}.gif\"", numberNotExists ? "Checked" : "Unchecked" );
				w.Write( " onclick=\"nNotExists_swap('numberNotExistsInp');\"" );
				w.Write( " onkeydown=\"if(document.activeElement==this&&event.keyCode==32)nNotExists_swap('numberNotExistsInp');\"" );
				w.Write( " onkeypress=\"if(document.activeElement==this)nNotExists_swap('numberNotExistsInp');\"" );
				w.Write( "/>" );
			}
			w.Write( "</td><td noWrap>&nbsp;{0}</td></tr></table>", DocPage_GetResxValue( "numberNotExists" ) );
		}


		public virtual bool IsNumberGenerationAvailable()
		{
			if( doc.New ) return true;
			return IsNumberRegenerationAvailable();

			//здесь выясняем в каких случаях пользователь имеет возможность перегенерировать номер
		}


		public bool IsNumberRegenerationAvailable()
		{
			return true;
		}


		protected virtual void RenderEditor( TextWriter w, Kesco.Lib.Web.Corporate.Employee empl )
		{
			RenderEmployee( w, empl );
			if( IsPrintVersion )
			{
				w.Write( "<br>" );
				RenderEmployeePhones( w, empl );
			}
		}


		protected virtual void RenderEmployee( TextWriter w, Kesco.Lib.Web.Corporate.Employee empl )
		{
			//	rndEmployee.Render(w,empl._ID);
			if( !IsPrintVersion ) w.Write( "<A href=\"{0}?employeeid={1}\" target=\"_blank\">", Env.PersonsParameters[ "person_form" ], empl._ID );
			w.Write( empl.UserName(IsRusLocal));
			if( !IsPrintVersion ) w.Write( "</A>" );
		}


		protected virtual void RenderEmployeePhones( TextWriter w, Kesco.Lib.Web.Corporate.Employee empl )
		{
			DataTable dt = V2.Corporate.PhoneNumber.Employee_PhoneNumbers(empl._ID);
            List<V2.Corporate.PhoneNumberContact> contacts = new List<V2.Corporate.PhoneNumberContact>();

            DataView dvPh = new DataView();
            dvPh.Table = dt;
            dvPh.RowFilter = "КодТипаКонтакта=-1";
            dvPh.Sort = "Порядок";

            if (dvPh.Count == 0 ) return;

			w.Write( "<span style=\"font-family:Arial;font-weight:normal;font-size:8pt;\">" + DocPage_GetResxValue( "lTel" ) + ": " );

			for( int i = 0; i < dvPh.Count; i++ )
			{
                if (contacts.Any(x => x.Icon == dvPh[i]["icon"].ToString() && x.Contact == dvPh[i]["Контакт"].ToString() && x.InDictionary == int.Parse(dvPh[i]["ВСправочнике"].ToString())))
                    continue;
                else
                {
                    var contact = new V2.Corporate.PhoneNumberContact()
                    {
                        Icon = dvPh[i]["icon"].ToString(),
                        Contact = dvPh[i]["Контакт"].ToString(),
                        InDictionary = int.Parse(dvPh[i]["ВСправочнике"].ToString())
                    };

                    contacts.Add(contact);
                }

                if ( i > 0 ) w.Write( ", " );
				w.Write(dvPh[ i ]["ТелефонныйНомер"].ToString());
			}
			w.Write( "</span>" );
		}


		protected virtual void RenderDescriptionCaption( TextWriter w )
		{
			w.Write( DocPage_GetResxValue( "descriptionCaption" ) );
		}


		public string GetMessagesHtml()
		{
			TextWriter w = new StringWriter();
			if( entityID > 0 ) RenderMessages( w );
			return w.ToString();
		}


		protected virtual void RenderMessages( TextWriter w )
		{
			if( !"yes".Equals( Request.QueryString[ "msg" ] ) ) return;
			if( doc.New ) return;

			w.Write( "<br>" );
			if( doc._Messages.Length > 0 )
			{
				w.Write( "<div style=\"FONT-WEIGHT: bolder;FONT-SIZE: 9pt\">Сообщения</div>" );

				w.Write( "<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\">" );
				V2.Docs.Doc.Message[] msgs = doc.Messages;
				foreach( V2.Docs.Doc.Message msg in msgs )
				{
					string sDate = "";
					if( msg._Sent.Length > 0 )
						sDate = System.String.Format( "<script>document.write(Kesco_ClientToLocalTime('{0}','{1}'));</script>", msg.Sent.ToString( "yyyy-MM-dd HH:mm:ss" ), "dd.mm.yyyy hh:mi:ss" );
					w.Write( "<tr><td width=\"150px\"><i>{0}</i></td><td style=\"padding-left:4px;\">{1}</td></tr>", msg._SenderName, sDate );
					w.Write( "<tr><td width=\"150px\" style=\"padding-bottom:12px;\">{0}</td><td style=\"padding-bottom:12px;padding-left:4px;\">{1}</td></tr>", msg._ReceiversNames, msg._Content );
				}
				w.Write( "</table>" );
			}
			else
			{
				w.Write( "<div style=\"FONT-WEIGHT: bolder;FONT-SIZE: 9pt\">Сообщений нет</div>" );
			}
		}


		protected void RenderBarCode( TextWriter w )
		{
			w.Write( "<img align=\"right\" style=\"margin:4px;\" src=\"?_rc=barcode&id={0}\"/>", doc._ID );
		}


		/// <summary>
		/// Вывод общей суммы по документу. Выполняется сравнение с Money1 и в случае несоответствия вывод Money1 [&lt;сумма позиций&gt;]
		/// </summary>
		/// <param name="dVsego">сумма позиций, которую сравниваем с Money1</param>
		/// <returns>строковое представление ВСЕГО</returns>
		protected string RenderVsegoMoney1( decimal dVsego )
		{
			int scale = doc.CurrencyScale;
			string money = V3.Number.FormatNumber( doc._Money1, scale, scale, " " );
			string vsego = V3.Number.FormatNumber( Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( dVsego, scale ), scale, scale, " " );

			if( !money.Equals( vsego ) ) money += " [" + vsego + "]";
			return money;
		}

		#endregion

		public static StringCollection RenderDialogCreateDocLink( TextWriter w, V2.Docs.Doc osn, V2.Docs.Doc doc, ref bool openDialog )
		{
			StringCollection osn_rights = new StringCollection();
			StringCollection doc_rights = new StringCollection();
			StringCollection users = new StringCollection();

			osn.FillRights( osn_rights );
			doc.FillRights( doc_rights );

			foreach( string _usr in doc_rights ) if( !users.Contains( _usr ) ) users.Add( _usr );
			foreach( string _usr in osn_rights ) if( !users.Contains( _usr ) ) users.Add( _usr );
			for( int i = users.Count - 1; i >= 0; i-- )
				if( osn_rights.Contains( users[ i ] ) && doc_rights.Contains( users[ i ] ) )
					users.RemoveAt( i );

			if( !( openDialog = ( users.Count > 0 ) ) ) return users;

			//Создаем индекс для сортировки - arr
			Kesco.Lib.Web.Corporate.Employee usr;
			string index;
			ArrayList arr = new ArrayList();
			Hashtable ht = new Hashtable();
			foreach( string _usr in users )
			{
				usr = new Kesco.Lib.Web.Corporate.Employee( _usr );
				index = usr._NameFull + usr._ID;
				arr.Add( index );
				ht.Add( index, usr );
			}
			arr.Sort(); //сортируем по нашему индексу

			w.Write( "<html>" );
			w.Write( "<head>" );
			w.Write( "<title>Создание связи</title>" );

			w.Write( @"<style>
BODY {FONT-SIZE: 8pt;BACKGROUND-COLOR: #efefef; MARGIN: 0px; FONT-FAMILY: Verdana; overflow:auto;}
A {COLOR: black;text-decoration: none;}
A:hover {COLOR: blue;text-decoration: underline;}
.lnkbtn {COLOR: blue}
TD {font-size:8pt;padding-left:2px;}
</style>" );

			w.Write( "<script language=\"javascript\">" );
			w.Write( @"
window.returnValue='CANCEL';
function createLink()
{
	var osn=''
	var doc='';
	var arr=document.getElementsByTagName('INPUT');

	for(var i=0;i<arr.length;i++)
	{
		if(arr[i].t=='Osn'&&arr[i].checked) osn+=arr[i].usr+',';
		if(arr[i].t=='Doc'&&arr[i].checked) doc+=arr[i].usr+',';
	}
" );
			if( HttpContext.Current.Handler is DocPage )
			{
				w.Write( "window.returnValue=osn+':'+doc;window.close();" );
			}
			else
			{
				w.Write( "doSrvCmd('CreateLink',osn+':'+doc);" );
			}
			w.Write( "}" );

			w.Write( "</script>" );
			w.Write( "</head>" );

			w.Write( "<body style=\"OVERFLOW: hidden\" >" );

			w.Write( "<table height=\"100%\" width=\"100%\">" );

			w.Write( "<tr height=\"10\"><td>" );

			#region Документы

			w.Write( "<table>" );

			w.Write( "<tr>" );
			w.Write( "<td align=\"right\">Основной:</td><td>" );

			w.Write( "[{0}] {1}", osn._ID, osn.FullName );

			w.Write( "</td>" );
			w.Write( "</tr>" );

			w.Write( "<tr>" );

			w.Write( "<td align=\"right\">Вытекающий:</td><td>" );

			if( doc.New ) w.Write( doc.FullName );
			else w.Write( "[{0}] {1}", doc._ID, doc.FullName );

			w.Write( "</td>" );

			w.Write( "</tr>" );
			w.Write( "</table>" );

			#endregion

			w.Write( "</td></tr>" );
			w.Write( "<tr vAlign=\"top\" height=\"100%\"><td>" );

			w.Write( @"
<div style=""OVERFLOW: auto; HEIGHT: 100%"">
	<table class=""bgMain"" cellspacing=""0"" border=""0"" id=""dg"" style=""width:100%;border-collapse:collapse;Z-INDEX: 101"">
		<tr >
			<td style=""background-color:Gainsboro;"" rowspan=""2"" align=""left"">
				Сотрудники имеющие в личном <br>архиве только один из документов
			</td>
			<td style=""background-color:Gainsboro;"" colspan=""2"" align=""center"">
				Добавление в личный архив
			</td>
		</tr>
		<tr>
			<td style=""background-color:Gainsboro;"" align=""center"">Основание</td>
			<td style=""background-color:Gainsboro;"" align=""center"">Вытекающий</td>
		</tr>
" );

			foreach( string key in arr )
			{
				usr = (Kesco.Lib.Web.Corporate.Employee) ht[ key ];
				w.Write( "<tr>" );
				w.Write( "<td>{0}</td>", usr.UserName(true) );

				w.Write( "<td align=\"Center\">" );

				if( osn_rights.Contains( usr._ID ) ) w.Write( "<input type=\"checkbox\" checked disabled />" );
				else w.Write( "<input type=\"checkbox\" checked t=\"Osn\" usr=\"{0}\" />", usr._ID );

				w.Write( "</td><td align=\"Center\">" );

				if( doc_rights.Contains( usr._ID ) ) w.Write( "<input type=\"checkbox\" checked disabled />" );
				else w.Write( "<input type=\"checkbox\" checked t=\"Doc\" usr=\"{0}\"/>", usr._ID );

				w.Write( "</tr></tr>" );
			}
			w.Write( @"
	</table>
</div>
" );

			w.Write( "</td></tr>" );

			w.Write( @"
				<tr height=""10""><td align=""center"">
<INPUT type=""button"" value=""Создать связь"" onclick=""createLink();""><INPUT type=""button"" value=""Отмена"" onclick=""window.close();"">
				</td></tr>
" );

			w.Write( "</table>" );
			w.Write( "</body>" );
			w.Write( "</html>" );
			/*

							</tr>
									<div style="OVERFLOW: auto; HEIGHT: 100%"><table class="bgMain" cellspacing="0" border="0" id="dg" style="width:100%;border-collapse:collapse;Z-INDEX: 101">
				<tr align="Center" style="background-color:Gainsboro;">
					<td><div align='left'>Сотрудники имеющие в личном <br> архиве только один из документов</div></td><td><div align='right'>Добавление в</div><div class='docParent' >Основание</div></td><td><div align='left'>личный архив</div><div class='docChildren' >Вытекающий</div></td>
				</tr><
			*/

			//	w.Write("hello world<br>");
			//	w.Write(osn.FullName+"<br>");
			//	w.Write(doc.FullName+"<br>");

			w.Write( "</body>" );
			w.Write( "</html>" );

			return users;
		}


		private string DocNumberIsCorrect
		{
			get
			{
				if (numberNotExists) return "0";
				if (doc.GenerateNumber) return "0";
				if (doc._Signs.Length > 0) return "0";

				string dNum = doc._Number.Trim();
				if (dNum.Length > 0 && (!Regex.IsMatch(dNum,"\\d",RegexOptions.IgnoreCase))) return "1";
				return "0";
			}
		}


        /// <summary>SaveDocumentDescription
        ///     Начало рендера изменяемой части документа
        /// </summary>
        protected void StartRenderVariablePart(TextWriter w, int labelWidth, int fieldWidth, int fieldHeight)
        {
            if (DocEditable || IsPrintVersion)
            {
                if (IsPrintVersion) w.WriteLine("<table><tr><td>");
                w.WriteLine("<div style='margin-left:2px'>{0}:</div>", DocPage_GetResxValue("lblDescription"));
                DocDescription.Render(w);
                if (IsPrintVersion) w.WriteLine("</td></tr></table>");
                return;
            }

            w.WriteLine("<div style='margin-left:2px'>{0}:</div>", DocPage_GetResxValue("lblDescription"));
            w.Write("<script>var docDescription = {0};</script>",AddJSArg(DocDescription.Value));
            w.Write("<table cellpadding='0' cellspacing='0' width='100%'>");
            w.Write("<tr>");
            if (!DocEditable)
            {
                w.Write("<td style='vertical-align: top;' width='20px'>");
                w.Write(
                    "<div><img id=\"btnTxaDocEdit\" src=\"/styles/edit.gif\" border=0 style=\"display:inline-block;cursor:pointer\" title=\"{0}\" onclick=\"{1}\"/></div>",
                    DocPage_GetResxValue("lblChangeDocumentDescription"), "EditDocumentDescription();");

                w.Write(
                    "<div><img id=\"btnTxaDocDesc\" src=\"/styles/save.gif\" border=0 style=\"display:inline-block;cursor:pointer\" title=\"{0}\" onclick=\"{1}\"/></div>",
                    DocPage_GetResxValue("lblSaveDocumentDescription"), "SaveDocumentDescription();");
                w.Write("<script>document.getElementById('btnTxaDocDesc').style.display = 'none';</script>");

                w.Write(
                    "<div><img id=\"btnTxaDocCancel\" src=\"/styles/cancel.gif\" border=0 style=\"display:inline-block;cursor:pointer\" title=\"{0}\" onclick=\"{1}\"/></div>",
                    DocPage_GetResxValue("lblCancelDocumentDescription"), "CancelDocumentDescription();");
                w.Write("<script>document.getElementById('btnTxaDocCancel').style.display = 'none';</script>");
                w.Write("</td>");
            }

            w.Write("<td style='vertical-align: top;'>");
            var txaDesc = new String
            {
                Page = this,
                Value = DocDescription.Value,
                MaxLength = 500,
                Width = fieldWidth == 0 ? new System.Web.UI.WebControls.Unit("100%") : fieldWidth,
                ID = "txaDocDesc",
                MultiLine = true,
                Height = fieldHeight
            };

            v3Controls.Add(txaDesc.ID, txaDesc);
            txaDesc.RenderControl(new HtmlTextWriter(w));

            if (!DocEditable)
            {
                var txaDescRead = new String
                {
                    Page = this,
                    Value = DocDescription.Value,
                    ID = "txaDocDescRead",
                    ReadOnly = true
                };
                v3Controls.Add(txaDescRead.ID, txaDescRead);
                txaDescRead.RenderControl(new HtmlTextWriter(w));
                w.Write("<script>document.getElementById('txaDocDesc').style.display = 'none';</script>");
            }

            w.Write("</td>");
            w.Write("</tr>");
            w.Write("</table><br/>");
            w.Write(@"<script language='javascript'>
                var docInp = document.getElementById('txaDocDescInp');
                document.getElementById('txaDocDescInp').onkeyup = function(e) {txaDocDesc_change(this, 0);};

                        function txaDocDesc_change(input, out)
                        {
                            var val = input.value;

                            if (document.getElementById('btnTxaDocDesc') == null) return;
                            if (docDescription != val)
                                document.getElementById('btnTxaDocDesc').style.display = '';
                            else {
                                document.getElementById('btnTxaDocDesc').style.display = 'none';
                                if (out == 1)  document.getElementById('btnTxaDocDesc').focus();
                            }

                        }

                        function EditDocumentDescription()
                        {
                            document.getElementById('txaDocDesc').style.display = '';
                            document.getElementById('txaDocDescRead').style.display = 'none';
                            document.getElementById('btnTxaDocEdit').style.display = 'none';
                            document.getElementById('btnTxaDocCancel').style.display = '';
                        }

                        function CancelDocumentDescription()
                        {
                            document.getElementById('txaDocDescInp').value = docDescription;

                            document.getElementById('btnTxaDocEdit').style.display = '';
                            document.getElementById('txaDocDesc').style.display = 'none';
                            document.getElementById('txaDocDescRead').style.display = '';
                            document.getElementById('btnTxaDocDesc').style.display = 'none';
                            document.getElementById('btnTxaDocCancel').style.display = 'none';
                        }

                        function SaveDocumentDescription()
                        {
                            docDescription = document.getElementById('txaDocDescInp').value;
                            document.getElementById('txaDocDescRead').value = docDescription;
                            document.getElementById('txaDocDescRead').innerHTML = docDescription;

                            doSrvCmd('SaveDocumentDesription', docDescription);

                            document.getElementById('btnTxaDocEdit').style.display = '';
                            document.getElementById('txaDocDesc').style.display = 'none';
                            document.getElementById('txaDocDescRead').style.display = '';
                            document.getElementById('btnTxaDocDesc').style.display = 'none';
                            document.getElementById('btnTxaDocCancel').style.display = 'none';
                        }

                </script>");
        }


        /// <summary>
        ///     Окончание Рендера изменяемой части документа
        /// </summary>
        protected void EndRenderVariablePart(TextWriter w)
        {
            //w.Write("</div></fieldset>");
        }

    }

}