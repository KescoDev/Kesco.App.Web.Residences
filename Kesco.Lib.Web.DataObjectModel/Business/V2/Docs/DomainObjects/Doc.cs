using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Instructions;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Payments;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Processing;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.ZVK;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;
using Kesco.Lib.Web.DocTypes;
using Kesco.Lib.Web.Entities;
using Kesco.Lib.Log;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Area = Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate.Area;
using BudgetLine = Kesco.Lib.Web.DataObjectModel.Business.V2.BudgetLines.BudgetLine;
using Employee = Kesco.Lib.Web.Corporate.Employee;
using Equipment = Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate.Equipment;
using Resource = Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.Resource;
using String = System.String;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class EventSubscription
	{
		/*
		/// <summary>
		/// код регистрации
		/// </summary>
		private int id;
		private IPAddress ip; //varchar 15
		/// <summary>
		/// Порт
		/// </summary>
		private int port;
		/// <summary>
		/// Надёжность
		/// </summary>
		private byte reliability; //tinyint
		/// <summary>
		/// Код Условия
		/// </summary>
		private int condition;
		/// <summary>
		/// Код Параметра
		/// </summary>
		private int parameter;
		private bool parameterUndefined;

		public static EventSubscription LoadSubscription( string ip, int port )
		{
			return LoadSubscription( IPAddress.Parse( ip ), port );
		}


		public static EventSubscription LoadSubscription( IPAddress ip, int port )
		{
			EventSubscription ev = null;
			string query = string.Format( @"
		SELECT КодРегистрацииРассылки, IPАдрес, Порт, Надёжность, КодУсловия, КодПараметра
		FROM dbo.РегистрацияРассылки WHERE IPАдрес='{0}' AND Порт={1}
		ORDER BY Надёжность DESC
		", ip, port );
			DataTable dt = new DataTable();
			Env.Docs.Find( query, dt );
			if( dt.Rows.Count > 0 )
			{
				ev = new EventSubscription();
				ev.id = (int) dt.Rows[ 0 ][ "КодРегистрацииРассылки" ];
				ev.ip = IPAddress.Parse( (string) dt.Rows[ 0 ][ "IPАдрес" ] );
				ev.port = (int) dt.Rows[ 0 ][ "Порт" ];
				ev.reliability = (byte) dt.Rows[ 0 ][ "Надёжность" ];
				ev.condition = (int) dt.Rows[ 0 ][ "КодУсловия" ];
				ev.parameterUndefined = dt.Rows[ 0 ].IsNull( "КодПараметра" );
				ev.parameter = ev.parameterUndefined ? 0 : (int) dt.Rows[ 0 ][ "КодПараметра" ];
			}
			return ev;
		}


		public static EventSubscription LoadSubscription( int subsid )
		{
			EventSubscription ev = null;
			string query = string.Format( @"
		SELECT КодРегистрацииРассылки, IPАдрес, Порт, Надёжность, КодУсловия, КодПараметра
		FROM dbo.РегистрацияРассылки WHERE КодРегистрацииРассылки={0}", subsid );
			DataTable dt = new DataTable();
			Env.Docs.Find( query, dt );
			if( dt.Rows.Count == 1 )
			{
				ev = new EventSubscription();
				ev.id = (int) dt.Rows[ 0 ][ "КодРегистрацииРассылки" ];
				ev.ip = IPAddress.Parse( (string) dt.Rows[ 0 ][ "IPАдрес" ] );
				ev.port = (int) dt.Rows[ 0 ][ "Порт" ];
				ev.reliability = (byte) dt.Rows[ 0 ][ "Надёжность" ];
				ev.condition = (int) dt.Rows[ 0 ][ "КодУсловия" ];
				ev.parameterUndefined = dt.Rows[ 0 ].IsNull( "КодПараметра" );
				ev.parameter = ev.parameterUndefined ? 0 : (int) dt.Rows[ 0 ][ "КодПараметра" ];
			}
			return ev;
		}
		*/


		public static void Subscribe( string subsuid )
		{
			StringBuilder b = new StringBuilder();
			b.AppendFormat( "WAITFOR DELAY '00:00:02' DELETE dbo.ИзменяющиеФормы WHERE КодИзменяющейФормы='{0}'", subsuid );
			Env.Docs.ExecuteScalar( b.ToString() );
		}


		public static void UnSubscribe( string subsuid )
		{
			StringBuilder b = new StringBuilder();
			b.AppendFormat( @"IF NOT EXISTS(SELECT * FROM dbo.ИзменяющиеФормы
WHERE КодИзменяющейФормы='{0}')", subsuid );
			b.Append( "\nINSERT dbo.ИзменяющиеФормы (КодИзменяющейФормы)" );
			b.AppendFormat( "\nVALUES ('{0}')", subsuid );
			Env.Docs.ExecuteScalar( b.ToString() );
		}


		private EventSubscription()
		{
		}
	}       


	/// <summary>
	/// Бизнес-объект - документ
	/// </summary>
	public class Doc : Kesco.Lib.Web.Entities.Entity
	{
		public class Link : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}

			public string _Base
			{
				get { return GetProp( "base" ); }
				set { SetProp( "base", value ); }
			}

			public string _Sequel
			{
				get { return GetProp( "sequel" ); }
				set { SetProp( "sequel", value ); }
			}

			public string _Field
			{
				get { return GetProp( "field" ); }
				set { SetProp( "field", value ); }
			}

			public string _BaseOrder
			{
				get { return GetProp( "baseOrder" ); }
				set { SetProp( "baseOrder", value ); }
			}

			public string _SequelOrder
			{
				get { return GetProp( "sequelOrder" ); }
				set { SetProp( "sequelOrder", value ); }
			}

			public string _Editor
			{
				get { return GetProp( "editor" ); }
				set { SetProp( "editor", value ); }
			}

			public string _Edited
			{
				get { return GetProp( "edited" ); }
				set { SetProp( "edited", value ); }
			}


			public Doc Base
			{
				get { return _Base != null && _Base.Length > 0 ? new Doc( _Base ) : null; }
			}

			public Doc Sequel
			{
				get { return _Sequel != null && _Sequel.Length > 0 ? new Doc( _Sequel ) : null; }
			}

			public Kesco.Lib.Web.DocTypes.Field   Field
			{
				get { return _Field != null && _Field.Length > 0 ? new Kesco.Lib.Web.DocTypes.Field( _Field ) : null; }
			}


			static Link()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодСвязиДокументов", "id" );
				defaultMapping.Add( "КодДокументаОснования", "base" );
				defaultMapping.Add( "КодДокументаВытекающего", "sequel" );
				defaultMapping.Add( "КодПоляДокумента", "field" );
				defaultMapping.Add( "ПорядокОснования", "baseOrder" );
				defaultMapping.Add( "ПорядокВытекающего", "sequelOrder" );
				defaultMapping.Add( "Изменил", "editor" );
				defaultMapping.Add( "Изменено", "edited" );
			}


			public Link( string id ) : base( id, "DocLink", Env.Docs )
			{
			}
		}


		public class Sign : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}

			public string _Employee
			{
				get
				{
					if( !props.ContainsKey( "employee" ) ) Load();
					return props[ "employee" ];
				}
			}

			public string _Employee4
			{
				get
				{
					if( !props.ContainsKey( "employee4" ) ) Load();
					return props[ "employee4" ];
				}
			}

			public string _Date
			{
				get
				{
					if( !props.ContainsKey( "date" ) ) Load();
					return props[ "date" ];
				}
			}

			public string _Type
			{
				get
				{
					if( !props.ContainsKey( "type" ) ) Load();
					return props[ "type" ];
				}
			}


			public DateTime Date
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date, DateTime.MinValue ); }
			}

			public Employee Employee
			{
				get { return _Employee.Length == 0 ? null : new Employee( _Employee ); }
			}

			public Employee Employee4
			{
				get { return _Employee4.Length == 0 ? null : new Employee( _Employee4 ); }
			}


			public override void RenderCmdTextDelete( StringWriter w )
			{
				base.RenderCmdTextDelete( w );
				w.Write( "DELETE FROM ПодписиДокументов WHERE КодПодписиДокумента={0}", _ID );
			}


			public bool IsFinal
			{
				get { return "1".Equals( _Type ); }
			}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM ПодписиДокументов WHERE КодПодписиДокумента=" + _ID, dt );
				if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
				else props[ "unavailable" ] = "1";
			}


			static Sign()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодПодписиДокумента", "id" );
				defaultMapping.Add( "КодДокумента", "doc" );
				defaultMapping.Add( "КодСотрудника", "employee" );
				defaultMapping.Add( "КодСотрудникаЗА", "employee4" );
				defaultMapping.Add( "Дата", "date" );
				defaultMapping.Add( "ТипПодписи", "type" );
			}


			public Sign( string id ) : base( id, "DocSign", Env.Docs )
			{
			}
		}


		public class Message : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}

			public string _Content
			{
				get { return GetProp( "content" ); }
			}

			public string _Sender
			{
				get { return GetProp( "sender" ); }
			}

			public string _SenderName
			{
				get { return GetProp( "sendername" ); }
			}

			public string _ReceiversNames
			{
				get { return GetProp( "receiversnames" ); }
			}

			public string _Sent
			{
				get { return GetProp( "sent" ); }
			}

			public string _Read
			{
				get { return GetProp( "read" ); }
			}


			public DateTime Sent
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Sent, DateTime.MinValue ); }
			}

			public DateTime Read
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Read, DateTime.MinValue ); }
			}

			public Employee Sender
			{
				get { return _Sender.Length == 0 ? null : new Employee( _Sender ); }
			}


			public override void Load()
			{
				throw new Exception( "Load is unsupported." );
			}


			static Message()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодСообщения", "id" );
				defaultMapping.Add( "Сообщение", "content" );
				defaultMapping.Add( "КодСотрудникаОтправителя", "sender" );
				defaultMapping.Add( "Отправитель", "sendername" );
				defaultMapping.Add( "Получатели", "receiversnames" );
				defaultMapping.Add( "Отправлено", "sent" );
				defaultMapping.Add( "Прочитано", "read" );
			}


			public Message( string id ) : base( id, "DocMsg", Env.Docs )
			{
			}
		}


		public struct Link2Insert
		{
			public string baseDocID;
			public string subsDocID;
			public string fieldID;


			public Link2Insert( string baseDocID, string subsDocID, string fieldID )
			{
				this.baseDocID = baseDocID;
				this.subsDocID = subsDocID;
				this.fieldID = fieldID;
			}
		}


		public class PrintForm : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}

			public string _Name
			{
				get { return GetProp( "name" ); }
			}

			public string _Url
			{
				get { return GetProp( "url" ); }
			}

			public string _PrintType
			{
				get { return GetProp( "id" ); }
			}


			public string GetUrlWithID( string id )
			{
				return Regex.Replace( _Url, "(?<a>(\\?|&)id=)[^&]{0,}(?<b>&|$)", "${a}" + id + "${b}", RegexOptions.IgnoreCase );
			}


			static PrintForm()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодПечатнойФормы", "id" );
				defaultMapping.Add( "КодТипаДокумента", "doctypeid" );
				defaultMapping.Add( "ПечатнаяФорма", "name" );
				defaultMapping.Add( "URL", "url" );
				defaultMapping.Add( "ТипПечати", "printType" );
			}


			public PrintForm( string id ) : base( id, "DocPF", Env.Docs )
			{
			}
		}


		private static StringDictionary defaultMapping;
		private static StringDictionary dataMapping;

		private static StringDictionary typeMappting;

		private static StringDictionary propColMapping;

		private static StringDictionary docFieldsMapping;

		private static Hashtable docTypeMapping;

		protected ArrayList links2insert = new ArrayList();
		//переменные для сохранения документа
		private string saveAs = "";
		private string signType = "";
		private string signEmployee4 = "";

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public static StringDictionary DataMapping
		{
			get { return dataMapping; }
		}

		public override StringDictionary TypeMapping
		{
			get { return typeMappting; }
		}

		/// <summary>
		/// Маппинг кодов полей документа типа "документы-основания" на соответствующие имена свойств объектов
		/// </summary>
		public static StringDictionary DocFieldsMapping
		{
			get { return docFieldsMapping; }
		}

		public DataTable GetDocSigners()
		{
			return GetDocSigners( 1 );
		}


		/// <summary>
		/// Получение текста печатной формы предыдущего документа
		/// </summary>
		/// <param name="_docType">Код типа документа</param>
		/// <param name="_docId">Код документа</param>
		/// <param name="_docDate">Дата документа</param>
		/// <param name="_template">Код шаблона печатной формы</param>
		/// <param name="_person1">Код лица 1(Продавец)</param>
		/// <param name="_person2">Код лица 2(Продавец)</param>
		/// <param name="_dogovor">Код договора</param>
		/// <param name="_pril">Код приложения</param>
		/// <param name="_dogovorFieldId">Код поля договора</param>
		/// <param name="_prilFieldId">Код поля приложения</param>
		/// <param name="newDoc">Является ли документ новым</param>
		/// <returns></returns>
		public static string GetTextByPrevDoc(string _docType, string _docId, string _docDate, string _template,
												string _person1, string _person2,
												string _dogovor, string _pril,
												string _dogovorFieldId, string _prilFieldId, bool newDoc )
		{
			DataTable dt=new DataTable();
			string ret= "";

			SqlCommand cmd = new SqlCommand( @"
IF object_id('tempdb..#TempInv') IS NOT NULL DROP TABLE #TempInv
	CREATE TABLE #TempInv (	КодДокумента int PRIMARY KEY,
							ДатаДокумента datetime,
							КодЛица1 int,
							КодЛица2 int,
							ТекстДокумента text)

	INSERT #TempInv(КодДокумента, ДатаДокумента, КодЛица1, КодЛица2, ТекстДокумента)
	SELECT КодДокумента, ДатаДокумента, КодЛица1, КодЛица2, ТекстДокумента
	FROM vwДокументыДокументыДанные ДД (nolock)
	WHERE 	КодДокумента <> @КодДокумента
			AND КодТипаДокумента = @КодТипаДокумента
			AND ДатаДокумента <= @ДатаДокумента
			AND КодЛица1 = @КодЛица1
			AND Int6 IS NOT NULL AND Int6 = @Шаблон

	IF @@ROWCOUNT = 0
	BEGIN
		SELECT * FROM #TempInv
		GOTO EndBatch
	END

	IF COALESCE(@КодДоговора, @КодПриложения) IS NOT NULL
	BEGIN
		IF object_id('tempdb..#КодыДокументовInv') IS NOT NULL DROP TABLE #КодыДокументовInv
			CREATE TABLE #КодыДокументовInv(КодДокумента int PRIMARY KEY)

		INSERT #КодыДокументовInv
		SELECT КодДокументаВытекающего
		FROM vwСвязиДокументов Связи (nolock)
		WHERE КодДокументаОснования = CASE WHEN @КодПриложения IS NOT NULL THEN @КодПриложения ELSE @КодДоговора END
				AND КодДокументаВытекающего IN (SELECT КодДокумента FROM #TempInv)
				AND КодПоляДокумента = CASE WHEN @КодПриложения IS NOT NULL THEN @КодПоляДокумента_Приложение ELSE @КодПоляДокумента_Договор END
		IF @@ROWCOUNT > 0
		BEGIN
			SELECT TOP 1 ТекстДокумента
			FROM #TempInv
			WHERE КодДокумента IN (SELECT КодДокумента FROM #КодыДокументовInv)
			ORDER BY ДатаДокумента DESC, КодДокумента DESC
			GOTO EndBatch
		END
	END

	IF EXISTS(SELECT * FROM #TempInv WHERE КодЛица2 = @КодЛица2)
	BEGIN
		SELECT TOP 1 ТекстДокумента
		FROM #TempInv
		WHERE КодЛица2 = @КодЛица2
		ORDER BY ДатаДокумента DESC, КодДокумента DESC
		GOTO EndBatch
	END

	SELECT '' ТекстДокумента

EndBatch:
IF object_id('tempdb..#КодыДокументовInv') IS NOT NULL DROP TABLE #КодыДокументовInv
IF object_id('tempdb..#TempInv') IS NOT NULL DROP TABLE #TempInv " );

			cmd.Parameters.Add("@КодДокумента", newDoc?System.DBNull.Value:(object)_docId);
			cmd.Parameters.Add("@ДатаДокумента",_docDate.Length == 0?  Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(System.DateTime.Today): _docDate);
			cmd.Parameters.Add("@КодТипаДокумента",_docType);
			cmd.Parameters.Add("@КодЛица1",_person1);
			cmd.Parameters.Add("@КодЛица2",_person2);
			cmd.Parameters.Add("@Шаблон", _template);
			cmd.Parameters.Add("@КодДоговора", (_dogovor.Length == 0)? System.DBNull.Value:(object)_dogovor);
			cmd.Parameters.Add("@КодПриложения",(_pril.Length == 0)? System.DBNull.Value:(object)_pril);
			cmd.Parameters.Add("@КодПоляДокумента_Договор",_dogovorFieldId);
			cmd.Parameters.Add("@КодПоляДокумента_Приложение",_dogovorFieldId);
			Env.Docs.Find( cmd, dt );

			if(dt.Rows.Count==1)
				ret = dt.Rows[0][0].ToString();

			return ret;
		}


		public DataTable GetDocSigners( int PersonIndex )
		{
			DataTable dt = new DataTable( "DocSigns" );
			string PersonCondition = "КодЛица1=" + ( _Person1.Length == 0 ? "-1" : _Person1 );

			switch( PersonIndex )
			{
				case 1:
					PersonCondition = "КодЛица1=" + ( _Person1.Length == 0 ? "-1" : _Person1 );
					break;
				case 2:
					PersonCondition = "КодЛица2=" + ( _Person2.Length == 0 ? "-1" : _Person2 );
					break;
			}

			Env.Docs.Find( @"
SELECT TOP 1	Text50_1, Text50_2, Text50_3, Text50_4, Text50_11, Text50_12,
				Text100_1, Text100_2, Text100_3, Text100_4,Text100_5,Text100_6,
				КодЛица3, КодЛица4
FROM vwДокументыДокументыДанные (nolock)
WHERE " + PersonCondition+ @"
	AND КодТипаДокумента=" + ( _Type.Length == 0 ? "-1" : _Type ) + @" AND КодДокумента IS NOT NULL
ORDER BY Изменено DESC"
//OPTION (MAXDOP 1)"
                           , dt );
			return dt;
		}


		public string GetPropData( string name )
		{
			return GetProp( name, new Kesco.Lib.Web.Entities.LoadDelegate( LoadData ) );
		}


		public string GetPropData( string name, bool updatable )
		{
			return GetProp( name, name, new Kesco.Lib.Web.Entities.LoadDelegate( LoadData ), updatable );
		}


		public string GetPropData( Kesco.Lib.Web.DocTypes.Field field )
		{
			return field == null ? "" : GetPropData( dataMapping[ field._ColumnName ] );
		}


		public void SetProp( Kesco.Lib.Web.DocTypes.Field field, string value )
		{
			SetProp( dataMapping[ field._ColumnName ], value );
		}

		#region _Properties

		/// <summary>
		/// для передачи типа документа на основании которого создаётся текущий
		/// </summary>
		public string _DataType = "";

		public string _Type
		{
			get { return GetProp( "type" ); }
			set
			{
				SetProp( "type", value );
				// Костыль для загрузки всех полей документа одним запросом
				if( value != "" ) new Kesco.Lib.Web.DocTypes.DocType( value ).LoadFields();
			}
		}


		public string _Number
		{
			get { return GetProp( "number" ); }
			set { SetProp( "number", value ); }
		}


		public string _Date
		{
			get { return GetProp( "date" ); }
			set { SetProp( "date", value ); }
		}


		public string _Name
		{
			get { return GetProp( "name" ); }
			set { SetProp( "name", value ); }
		}


		public string _Description
		{
			get { return GetProp( "description" ); }
			set { SetProp( "description", value ); }
		}


		public string _MainImage
		{
			get { return GetProp( "mainImage" ); }
			set { SetProp( "mainImage", value ); }
		}

		public string _Editor
		{
			get { return GetProp( "editor" ); }
			set { SetProp( "editor", value ); }
		}

		public string _Edited
		{
			get { return GetProp( "edited" ); }
			set { SetProp( "edited", value ); }
		}


		public string _DataEditor
		{
			get { return GetPropData( "dataEditor" ); }
			set { SetProp( "dataEditor", value ); }
		}

		public string _DataEdited
		{
			get { return GetPropData( "dataEdited" ); }
			set { SetProp( "dataEdited", value ); }
		}

		public string _Person1
		{
			get { return GetPropData( "person1" ); }
			set { SetProp( "person1", value ); }
		}

		public string _Person2
		{
			get { return GetPropData( "person2" ); }
			set { SetProp( "person2", value ); }
		}

		public string _Person3
		{
			get { return GetPropData( "person3" ); }
			set { SetProp( "person3", value ); }
		}

		public string _Person4
		{
			get { return GetPropData( "person4" ); }
			set { SetProp( "person4", value ); }
		}

		public string _Person5
		{
			get { return GetPropData( "person5" ); }
			set { SetProp( "person5", value ); }
		}

		public string _Person6
		{
			get { return GetPropData( "person6" ); }
			set { SetProp( "person6", value ); }
		}

		public string _Sklad1
		{
			get { return GetPropData( "sklad1" ); }
			set { SetProp( "sklad1", value ); }
		}

		public string _Sklad2
		{
			get { return GetPropData( "sklad2" ); }
			set { SetProp( "sklad2", value ); }
		}

		public string _Sklad3
		{
			get { return GetPropData( "sklad3" ); }
			set { SetProp( "sklad3", value ); }
		}

		public string _Sklad4
		{
			get { return GetPropData( "sklad4" ); }
			set { SetProp( "sklad4", value ); }
		}

		public string _Resource1
		{
			get { return GetPropData( "resource1" ); }
			set { SetProp( "resource1", value ); }
		}

		public string _Resource2
		{
			get { return GetPropData( "resource2" ); }
			set { SetProp( "resource2", value ); }
		}

		public string _Employee1
		{
			get { return GetPropData( "employee1" ); }
			set { SetProp( "employee1", value ); }
		}

		public string _Employee2
		{
			get { return GetPropData( "employee2" ); }
			set { SetProp( "employee2", value ); }
		}

		public string _Employee3
		{
			get { return GetPropData( "employee3" ); }
			set { SetProp( "employee3", value ); }
		}

		
		public string _BazisPostavki
		{
			get { return GetPropData( "bazispostavki" ); }
			set { SetProp( "bazispostavki", value ); }
		}

		public string _VidTransporta
		{
			get { return GetPropData( "vidtransporta" ); }
			set { SetProp( "vidtransporta", value ); }
		}

		public string _StoragePlace
		{
			get { return GetPropData( "storageplace" ); }
			set { SetProp( "storageplace", value ); }
		}

		public string _Unit
		{
			get { return GetPropData( "unit" ); }
			set { SetProp( "unit", value ); }
		}

		public string _RateVAT
		{
			get { return GetPropData( "rateVAT" ); }
			set { SetProp( "rateVAT", value ); }
		}

		public string _TRWesel1
		{
			get { return GetPropData( "trWesel1" ); }
			set { SetProp( "trWesel1", value ); }
		}

		public string _TRWesel2
		{
			get { return GetPropData( "trWesel2" ); }
			set { SetProp( "trWesel2", value ); }
		}

		public string _PosZvkBuy
		{
			get { return GetPropData( "poszvkbuy" ); }
			set { SetProp( "poszvkbuy", value ); }
		}

		public string _Area
		{
			get { return GetPropData( "area" ); }
			set { SetProp( "area", value ); }
		}

		public virtual string _BudgetLine
		{
			get { return GetPropData( "budgetLine" ); }
			set { SetProp( "budgetLine", value ); }
		}

//		public virtual string _TranType
//		{
//			get { return GetPropData( "tranType" ); }
//			set { SetProp( "tranType", value ); }
//		}

		public string _Equipment
		{
			get { return GetPropData( "equipment" ); }
			set { SetProp( "equipment", value ); }
		}

		public string _Date2
		{
			get { return GetPropData( "date2" ); }
			set { SetProp( "date2", value ); }
		}

		public string _Date3
		{
			get { return GetPropData( "date3" ); }
			set { SetProp( "date3", value ); }
		}

		public string _Date4
		{
			get { return GetPropData( "date4" ); }
			set { SetProp( "date4", value ); }
		}

		public string _Date5
		{
			get { return GetPropData( "date5" ); }
			set { SetProp( "date5", value ); }
		}

		public string _Flag1
		{
			get { return GetPropData( "flag1" ); }
			set { SetProp( "flag1", value ); }
		}

		public string _Flag2
		{
			get { return GetPropData( "flag2" ); }
			set { SetProp( "flag2", value ); }
		}

		public string _Flag3
		{
			get { return GetPropData( "flag3" ); }
			set { SetProp( "flag3", value ); }
		}

		public string _Flag4
		{
			get { return GetPropData( "flag4" ); }
			set { SetProp( "flag4", value ); }
		}

		public string _Flag5
		{
			get { return GetPropData( "flag5" ); }
			set { SetProp( "flag5", value ); }
		}

		public string _Int1
		{
			get { return GetPropData( "int1" ); }
			set { SetProp( "int1", value ); }
		}

		public string _Int2
		{
			get { return GetPropData( "int2" ); }
			set { SetProp( "int2", value ); }
		}

		public string _Int3
		{
			get { return GetPropData( "int3" ); }
			set { SetProp( "int3", value ); }
		}

		public string _Int4
		{
			get { return GetPropData( "int4" ); }
			set { SetProp( "int4", value ); }
		}

		public string _Int5
		{
			get { return GetPropData( "int5" ); }
			set { SetProp( "int5", value ); }
		}

		public string _Int6
		{
			get { return GetPropData( "int6" ); }
			set { SetProp( "int6", value ); }
		}

		public string _Int7
		{
			get { return GetPropData( "int7" ); }
			set { SetProp( "int7", value ); }
		}

		public string _Text50_1
		{
			get { return GetPropData( "text50_1" ); }
			set { SetProp( "text50_1", value ); }
		}

		public string _Text50_2
		{
			get { return GetPropData( "text50_2" ); }
			set { SetProp( "text50_2", value ); }
		}

		public string _Text50_3
		{
			get { return GetPropData( "text50_3" ); }
			set { SetProp( "text50_3", value ); }
		}

		public string _Text50_4
		{
			get { return GetPropData( "text50_4" ); }
			set { SetProp( "text50_4", value ); }
		}

		public string _Text50_5
		{
			get { return GetPropData( "text50_5" ); }
			set { SetProp( "text50_5", value ); }
		}

		public string _Text50_6
		{
			get { return GetPropData( "text50_6" ); }
			set { SetProp( "text50_6", value ); }
		}

		public string _Text50_7
		{
			get { return GetPropData( "text50_7" ); }
			set { SetProp( "text50_7", value ); }
		}

		public string _Text50_8
		{
			get { return GetPropData( "text50_8" ); }
			set { SetProp( "text50_8", value ); }
		}

		public string _Text50_9
		{
			get { return GetPropData( "text50_9" ); }
			set { SetProp( "text50_9", value ); }
		}

		public string _Text50_10
		{
			get { return GetPropData( "text50_10" ); }
			set { SetProp( "text50_10", value ); }
		}
		public string _Text50_11
		{
			get { return GetPropData( "text50_11" ); }
			set { SetProp( "text50_11", value ); }
		}
		public string _Text50_12
		{
			get { return GetPropData( "text50_12" ); }
			set { SetProp( "text50_12", value ); }
		}
		public string _Text50_13
		{
			get { return GetPropData( "text50_13" ); }
			set { SetProp( "text50_13", value ); }
		}

		public string _Text50_14
		{
			get { return GetPropData( "text50_14" ); }
			set { SetProp( "text50_14", value ); }
		}

		public string _Text50_15
		{
			get { return GetPropData( "text50_15" ); }
			set { SetProp( "text50_15", value ); }
		}

		public string _Text100_1
		{
			get { return GetPropData( "text100_1" ); }
			set { SetProp( "text100_1", value ); }
		}

		public string _Text100_2
		{
			get { return GetPropData( "text100_2" ); }
			set { SetProp( "text100_2", value ); }
		}

		public string _Text100_3
		{
			get { return GetPropData( "text100_3" ); }
			set { SetProp( "text100_3", value ); }
		}

		public string _Text100_4
		{
			get { return GetPropData( "text100_4" ); }
			set { SetProp( "text100_4", value ); }
		}

		public string _Text100_5
		{
			get { return GetPropData( "text100_5" ); }
			set { SetProp( "text100_5", value ); }
		}

		public string _Text100_6
		{
			get { return GetPropData( "text100_6" ); }
			set { SetProp( "text100_6", value ); }
		}

		public string _Text300_1
		{
			get { return GetPropData( "text300_1" ); }
			set { SetProp( "text300_1", value ); }
		}

		public string _Text300_2
		{
			get { return GetPropData( "text300_2" ); }
			set { SetProp( "text300_2", value ); }
		}

		public string _Text300_3
		{
			get { return GetPropData( "text300_3" ); }
			set { SetProp( "text300_3", value ); }
		}

		public string _Text300_4
		{
			get { return GetPropData( "text300_4" ); }
			set { SetProp( "text300_4", value ); }
		}

		public string _Text300_5
		{
			get { return GetPropData( "text300_5" ); }
			set { SetProp( "text300_5", value ); }
		}

		public string _Text300_6
		{
			get { return GetPropData( "text300_6" ); }
			set { SetProp( "text300_6", value ); }
		}

		public string _Text1000_1
		{
			get { return GetPropData( "text1000_1" ); }
			set { SetProp( "text1000_1", value ); }
		}

		public string _Text1000_2
		{
			get { return GetPropData( "text1000_2" ); }
			set { SetProp( "text1000_2", value ); }
		}

		/// <summary>
		/// В большинстве документов поле используется для хранения РАССЧЕТНОЙ (считается в триггерах, процедурах...) суммы
		/// </summary>
		public string _Money1
		{
			get { return GetPropData( "money1" ); }
			set { SetProp( "money1", value ); }
		}

		public string _Money2
		{
			get { return GetPropData( "money2" ); }
			set { SetProp( "money2", value ); }
		}

		public string _Money3
		{
			get { return GetPropData( "money3" ); }
			set { SetProp( "money3", value ); }
		}

		public string _Money4
		{
			get { return GetPropData( "money4" ); }
			set { SetProp( "money4", value ); }
		}

		public string _Money5
		{
			get { return GetPropData( "money5" ); }
			set { SetProp( "money5", value ); }
		}

		public string _Money6
		{
			get { return GetPropData( "money6" ); }
			set { SetProp( "money6", value ); }
		}

		public string _Money7
		{
			get { return GetPropData( "money7" ); }
			set { SetProp( "money7", value ); }
		}

		public string _Money8
		{
			get { return GetPropData( "money8" ); }
			set { SetProp( "money8", value ); }
		}

		public string _Money9
		{
			get { return GetPropData( "money9" ); }
			set { SetProp( "money9", value ); }
		}

		public string _Decimal1
		{
			get { return GetPropData( "Decimal1" ); }
			set { SetProp( "Decimal1", value ); }
		}

		public string _Decimal2
		{
			get { return GetPropData( "Decimal2" ); }
			set { SetProp( "Decimal2", value ); }
		}

		public string _Float1
		{
			get { return GetPropData( "float1" ); }
			set { SetProp( "float1", value ); }
		}

		public string _TextDoc
		{
			get { return GetPropData( "textdoc" ); }
			set { SetProp( "textdoc", value ); }
		}

		/// <summary>
		/// Добавить в работу
		/// </summary>
		public string _AddToWork
		{
			get { return GetPropData( "addtowork", false ); }
			set { SetProp( "addtowork", value ); }
		}

		public string _1sExported
		{
			get { return Is1sExported(); }
		}

		public string _Signs
		{
			get
			{
				if( !props.ContainsKey( "signs" ) ) LoadSigns();
				return props[ "signs" ];
			}
		}

		public string _Signed
		{
			get
			{
				if( !props.ContainsKey( "signs" ) ) LoadSigns();
				return props[ "signed" ];
			}
		}

		public string _Finished
		{
			get
			{
				if( !props.ContainsKey( "signs" ) ) LoadSigns();
				return props[ "finished" ];
			}
		}

		public string _Signers
		{
			get
			{
				if( !props.ContainsKey( "signers" ) ) LoadSigners();
				return props[ "signers" ];
			}
		}

		public string _Persons
		{
			get { return GetProp( "persons", new Kesco.Lib.Web.Entities.LoadDelegate( LoadPersons ) ); }
		}

		protected string _PersonsOfData
		{
			get { return GetProp( "personsd", new Kesco.Lib.Web.Entities.LoadDelegate( LoadPersonsOfData ) ); }
		}


		public string _BaseDocsLinks
		{
			get
			{
				if( !props.ContainsKey( "baseDocsLinks" ) ) LoadBaseDocs();
				return props[ "baseDocsLinks" ];
			}
		}

		public string _BaseDocsAll
		{
			get
			{
				if( !props.ContainsKey( "baseDocsAll" ) ) LoadBaseDocs();
				return props[ "baseDocsAll" ];
			}
		}

		public string _SequelDocsAll
		{
			get
			{
				if( !props.ContainsKey( "sequelDocsAll" ) ) LoadSequelDocs();
				return props[ "sequelDocsAll" ];
			}
		}


		public string _GetBaseDocs( string field )
		{
			if( props.ContainsKey( "@baseDocs" + field ) ) return props[ "@baseDocs" + field ];

			if( !props.ContainsKey( "baseDocsAll" ) && !New ) LoadBaseDocs();

			if( !props.ContainsKey( "baseDocs" + field ) ) return props[ "@baseDocs" + field ] = ""; //автоинициализация
			return props[ "baseDocs" + field ];
		}


		public string _GetBaseDoc( string field )
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( field ) );
			return col.Count > 0 ? col[ 0 ] : "";
		}


		public void _SetBaseDocs( string field, string value )
		{
			SetProp( "baseDocs" + field, value );
		}


		public string _GetSequelDocs( string field )
		{
			if( props.ContainsKey( "@sequelDocs" + field ) ) return props[ "@sequelDocs" + field ];

			if( !props.ContainsKey( "sequelDocsAll" ) && !New ) LoadSequelDocs();

			if( !props.ContainsKey( "sequelDocs" + field ) ) return props[ "@sequelDocs" + field ] = ""; //автоинициализация
			return props[ "sequelDocs" + field ];
		}


		public void _SetSequelDocs( string field, string value )
		{
			SetProp( "sequelDocs" + field, value );
		}


		public string _Messages
		{
			get
			{
				if( !props.ContainsKey( "messages" ) ) LoadMessages();
				return props[ "messages" ];
			}
		}


		/// <summary>
		/// транзакции, в которых данный документ является основанием
		/// </summary>
		public string _FoundationInTransactions
		{
			get
			{
				if( !props.ContainsKey( "tr0" ) ) LoadFoundationInTransactions();
				return props[ "tr0" ];
			}
		}

		/// <summary>
		/// транзакции, в которых данный документ является подтверждением
		/// </summary>
		public string _ConfirmationInTransactions
		{
			get
			{
				if( !props.ContainsKey( "tr1" ) ) LoadConfirmationInTransactions();
				return props[ "tr1" ];
			}
		}


		public string _Subscribe
		{
			get { return props[ "inDocViewParam" ]; }
			set { props[ "inDocViewParam" ] = value; }
		}

		public string _DocViewIP
		{
			get { return props[ "docviewip" ]; }
			set { props[ "docviewip" ] = value; }
		}

		public string _DocViewPort
		{
			get { return props[ "docviewport" ]; }
			set { props[ "docviewport" ] = value; }
		}

		#endregion

		public DateTime Date
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date, DateTime.MinValue ); }
		}

        public DateTime Date2
        {
            get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date2, DateTime.MinValue); }
        }

        public DateTime Date3
        {
            get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date3, DateTime.MinValue); }
        }

		public DateTime DataEdited
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DataEdited, DateTime.MinValue ); }
		}

		public Kesco.Lib.Web.DocTypes.DocType Type
		{
			get { return _Type.Length == 0 ? null : new Kesco.Lib.Web.DocTypes.DocType( _Type ); }
		}

		public string FullName
		{
			get
			{
				StringBuilder b = new StringBuilder();

				if( _Name.Length > 0 ) b.Append( _Name );
				else if( _Type.Length > 0 )
				{
					Kesco.Lib.Web.DocTypes.DocType t = this.Type;
					if( t.Unavailable ) b.AppendFormat( "ТипДокумента #{0}", _Type );
					else b.Append( t.Name );
				}

				if( New ) b.Append( " (новый документ)" );
				else
				{
					if( Unavailable )
						b.Append( "#" + _ID );
					else
					{
						if( _Number.Length > 0 ) b.Append( " № " + _Number );
						if( _Date.Length > 0 ) b.Append( " от " + Date.ToString( "dd.MM.yyyy" ) );
                    }
                }

				return b.ToString();
			}
		}

        public string ValidDate
        {
            get
            {
                StringBuilder b = new StringBuilder();
                if (!New && !Unavailable)
                {
                    if (Date2 != DateTime.MinValue || Date3 != DateTime.MaxValue && Date3 != DateTime.MinValue && Date3 != new DateTime(2050, 1, 1))
                    {
                        b.Append(" (дата действия ");

                        if (Date2 != DateTime.MinValue)
                        {
                            b.Append("с " + Date2.ToString("dd.MM.yyyy"));
                        }

                        if (Date3 != DateTime.MaxValue && Date3 != DateTime.MinValue &&
                            Date3 != new DateTime(2050, 1, 1))
                        {
                            b.Append(" по " + Date3.ToString("dd.MM.yyyy"));
                        }
                        b.Append(")");
                    }
            }

                return b.ToString();
            }
        }

        public string FullNameEng
		{
			get
			{
				StringBuilder b = new StringBuilder();

				if( _Name.Length > 0 ) b.Append( _Name );
				else if( _Type.Length > 0 )
				{
					Kesco.Lib.Web.DocTypes.DocType t = this.Type;
					if( t.Unavailable ) b.AppendFormat( "DocType #{0}", _Type );
					else if( t._NameEng.Length > 0 ) b.Append( t.NameEng );
					else b.Append( t.Name );
				}

				if( New ) b.Append( " (new document)" );
				else
				{
					if( _Number.Length > 0 ) b.Append( " № " + _Number );
					if( _Date.Length > 0 ) b.Append( " dd " + Date.ToString( "dd.MM.yyyy" ) );
				}

				return b.ToString();
			}
		}

		public bool GenerateNumber
		{
			get { return props.ContainsKey( "generateNumber" ); }
			set
			{
				if( value )
				{
					if( Type.NumGenType == Kesco.Lib.Web.DocTypes.NumGenTypes.CanBeGenerated ) props[ "generateNumber" ] = "1";
				}
				else
					props.Remove( "generateNumber" );
			}
		}


		public string Description
		{
			get { return _Description; }
		}

		public Person Person1
		{
			get { return _Person1.Length == 0 ? null : new Person( _Person1 ); }
		}

		public Person Person2
		{
			get { return _Person2.Length == 0 ? null : new Person( _Person2 ); }
		}

		public Person Person3
		{
			get { return _Person3.Length == 0 ? null : new Person( _Person3 ); }
		}

		public Person Person4
		{
			get { return _Person4.Length == 0 ? null : new Person( _Person4 ); }
		}

		public Person Person5
		{
			get { return _Person5.Length == 0 ? null : new Person( _Person5 ); }
		}

		public Person Person6
		{
			get { return _Person6.Length == 0 ? null : new Person( _Person6 ); }
		}

		public Sklad2 Sklad1
		{
			get { return _Sklad1.Length == 0 ? null : new Sklad2( _Sklad1 ); }
		}

		public Sklad2 Sklad2
		{
			get { return _Sklad2.Length == 0 ? null : new Sklad2( _Sklad2 ); }
		}

		public Sklad2 Sklad3
		{
			get { return _Sklad3.Length == 0 ? null : new Sklad2( _Sklad3 ); }
		}

		public Sklad2 Sklad4
		{
			get { return _Sklad4.Length == 0 ? null : new Sklad2( _Sklad4 ); }
		}

		public Resources.Resource Resource1
		{
			get { return _Resource1.Length == 0 ? null : new Resources.Resource( _Resource1 ); }
		}

		public Resources.Resource Resource2
		{
			get { return _Resource2.Length == 0 ? null : new Resources.Resource( _Resource2 ); }
		}

		public Person Employee1
		{
			get { return _Employee1.Length == 0 ? null : new Person( _Employee1 ); }
		}

		public Person Employee2
		{
			get { return _Employee2.Length == 0 ? null : new Person( _Employee2 ); }
		}

		public Person Employee3
		{
			get { return _Employee3.Length == 0 ? null : new Person( _Employee3 ); }
		}

		public Employee Editor
		{
			get { return _Editor.Length == 0 ? null : new Employee( _Editor ); }
		}

		public Employee DataEditor
		{
			get { return _DataEditor.Length == 0 ? null : new Employee( _DataEditor ); }
		}
	

		public BazisPostavki BazisPostavki
		{
			get { return _BazisPostavki.Length == 0 ? null : new BazisPostavki( _BazisPostavki ); }
		}

		public VidTransporta VidTransporta
		{
			get { return _VidTransporta.Length == 0 ? null : new VidTransporta( _VidTransporta ); }
		}

		public ZVKBuy.Position PosZvkBuy
		{
			get { return _PosZvkBuy.Length == 0 ? null : new ZVKBuy.Position( _PosZvkBuy ); }
		}

		public Corporate.Area Area
		{
			get { return _Area.Length == 0 ? null : new Corporate.Area( _Area ); }
		}

		public BudgetLines.BudgetLine BudgetLine
		{
			get { return _BudgetLine.Length == 0 ? null : new BudgetLines.BudgetLine( _BudgetLine ); }
		}

		public Corporate.Equipment Equipment
		{
			get { return _Equipment.Length == 0 ? null : new Corporate.Equipment( _Equipment ); }
		}

		#region Валюта и ее точность

		private int _currencyScale = -1;

		/// <summary>
		/// Точность вывода валют. Кэшируется как свойство документа (для предотвращения доп запросов по ресурсу).
		/// </summary>
		public int CurrencyScale
		{
			get
			{
				if( _currencyScale == -1 )
					_currencyScale = ( Currency != null && !Currency.Unavailable ? Currency.UnitScale : 2 );

				return _currencyScale;
			}
		}

		public virtual V2.Resources.Currency Currency
		{
			get { return null; }
		}

		#endregion

		public Link[] BaseDocsLinks
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _BaseDocsLinks );
				Link[] arr = new Link[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Link( col[ i ] );
				return arr;
			}

		}

		public Sign[] Signs
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Signs );
				Sign[] arr = new Sign[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Sign( col[ i ] );
				return arr;
			}
		}

		public Message[] Messages
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Messages );
				Message[] arr = new Message[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Message( col[ i ] );
				return arr;
			}
		}


		public DataTable GetDogovorFullName()
		{
			DataTable dt = new DataTable() ;

			Env.Docs.Find(string.Format(@"
DECLARE @РусскоеНаименование nvarchar(300), @АнглийскоеНаименование nvarchar(300), @ЭстонскоеНаименование nvarchar(300)
SELECT @РусскоеНаименование = '', @АнглийскоеНаименование = '', @ЭстонскоеНаименование = ''

	IF NOT EXISTS(SELECT * FROM vwКодыДокументов (nolock) WHERE КодДокумента = {0})
	SELECT @РусскоеНаименование = '#' + CONVERT(varchar, {0}), @АнглийскоеНаименование = '#' + CONVERT(varchar, {0})

	DECLARE @Договор_ТипДокумента int, @Контракт_ТипДокумента int, @Сделка_ТипДокумента int
	SELECT @Договор_ТипДокумента = 2039, @Контракт_ТипДокумента = 2303, @Сделка_ТипДокумента = 2372

	IF EXISTS(SELECT * FROM ТипыДокументов Parent INNER JOIN ТипыДокументов Child ON Parent.L <= Child.L AND Parent.R >= Child.R
					WHERE Child.КодТипаДокумента = @Сделка_ТипДокумента OR
							  Parent.КодТипаДокумента = @Договор_ТипДокумента AND Child.КодТипаДокумента IN(SELECT КодТипаДокумента FROM Документы (nolock) WHERE КодДокумента = {0}))
		SELECT 	@РусскоеНаименование = CASE WHEN Д.КодТипаДокумента = @Сделка_ТипДокумента OR (Д.КодТипаДокумента = @Контракт_ТипДокумента AND Int7 = 1) THEN ''
					ELSE ISNULL(NULLIF(Text100_1,''), ТипДокумента)+ ISNULL(' № '+ NULLIF(НомерДокумента,''),'') + ISNULL(' от '+ CONVERT(varchar,ДатаДокумента,104),'') END,
				@АнглийскоеНаименование = CASE WHEN Д.КодТипаДокумента = @Сделка_ТипДокумента OR (Д.КодТипаДокумента = @Контракт_ТипДокумента AND Int7 = 1) THEN ''
					ELSE ISNULL(NULLIF(Text100_2,''), TypeDoc)	+ ISNULL(' № '+ NULLIF(НомерДокумента,''),'') + ISNULL(' от '+ CONVERT(varchar,ДатаДокумента,104),'') END,
				@ЭстонскоеНаименование = CASE WHEN Д.КодТипаДокумента = @Сделка_ТипДокумента OR (Д.КодТипаДокумента = @Контракт_ТипДокумента AND Int7 = 1) THEN ''
					ELSE ISNULL(NULLIF(Text100_2,''), TypeDocEt)	+ ISNULL(' № '+ NULLIF(НомерДокумента,''),'') + ISNULL(' от '+ CONVERT(varchar,ДатаДокумента,104),'') END
		FROM Документы Д (nolock)
				INNER JOIN ТипыДокументов Типы ON Типы.КодТипаДокумента=Д.КодТипаДокумента
				LEFT JOIN ДокументыДанные ДД (nolock) ON Д.КодДокумента = ДД.КодДокумента
		WHERE Д.КодДокумента = {0}
	ELSE
		SELECT 	@РусскоеНаименование = ТипДокумента + ISNULL(' № '+ NULLIF(НомерДокумента,''),'') + ISNULL(' от '+ CONVERT(varchar,ДатаДокумента,104),''),
				@АнглийскоеНаименование = TypeDoc	+ ISNULL(' № '+ NULLIF(НомерДокумента,''),'') + ISNULL(' от '+ CONVERT(varchar,ДатаДокумента,104),''),
				@ЭстонскоеНаименование = TypeDocEt	+ ISNULL(' № '+ NULLIF(НомерДокумента,''),'') + ISNULL(' от '+ CONVERT(varchar,ДатаДокумента,104),'')
		FROM Документы Д (nolock)
				INNER JOIN ТипыДокументов Типы ON Типы.КодТипаДокумента=Д.КодТипаДокумента
				LEFT JOIN ДокументыДанные ДД (nolock) ON Д.КодДокумента = ДД.КодДокумента
		WHERE Д.КодДокумента = {0}

SELECT @РусскоеНаименование РусскоеНаименование, @АнглийскоеНаименование АнглийскоеНаименование, @ЭстонскоеНаименование ЭстонскоеНаименование
",_ID),dt) ;

			return dt;
		}

		public string DogovorFullNameRus
		{
			get
			{
				DataTable dt = GetDogovorFullName();
				return dt.Rows[0]["РусскоеНаименование"].ToString();
			}
		}

		public string DogovorFullNameLat
		{
			get
			{
				DataTable dt = GetDogovorFullName();
				return dt.Rows[0]["АнглийскоеНаименование"].ToString();
			}
		}

		public Doc[] GetBaseDocs( Kesco.Lib.Web.DocTypes.Field f )
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( f == null ? "" : f._ID ) );
			Doc[] arr = new Doc[col.Count];
			for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
			return arr;
		}


		public Person[] Persons
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Persons );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}


		public int GetPersonIndex( string person )
		{
			if( New ) return -1;
			if( !DataUnavailable )
			{
				if( _Person1.Equals( person ) ) return 1;
				if( _Person2.Equals( person ) ) return 2;
				if( _Person3.Equals( person ) ) return 3;
				if( _Person4.Equals( person ) ) return 4;
				if( _Person5.Equals( person ) ) return 5;
				if( _Person6.Equals( person ) ) return 6;
			}
			if( Regex.IsMatch( _Persons, "(^|,)" + person + "(,|$)" ) ) return 0;
			return -1;
		}


		public string GetPersonByIndex( int index )
		{
			switch( index )
			{
				case 1:
					return _Person1;
				case 2:
					return _Person2;
				case 3:
					return _Person3;
				case 4:
					return _Person4;
				case 5:
					return _Person5;
				case 6:
					return _Person6;

				default:
					throw new Exception( "В эл. форме документа нет лица с индексом " + index );
			}
		}


		public void SetPersonByIndex( int index, string _person )
		{
			switch( index )
			{
				case 1:
					_Person1 = _person;
					break;
				case 2:
					_Person2 = _person;
					break;
				case 3:
					_Person3 = _person;
					break;
				case 4:
					_Person4 = _person;
					break;
				case 5:
					_Person5 = _person;
					break;
				case 6:
					_Person6 = _person;
					break;

				default:
					throw new Exception( "В эл. форме документа нет лица с индексом " + index );
			}
		}


		public int GetSkladIndex( string sklad )
		{
			if( !DataUnavailable )
			{
				if( _Sklad1.Equals( sklad ) ) return 1;
				if( _Sklad2.Equals( sklad ) ) return 2;
				if( _Sklad3.Equals( sklad ) ) return 3;
				if( _Sklad4.Equals( sklad ) ) return 4;
			}
			return -1;
		}


		public string GetSkladByIndex( int index )
		{
			switch( index )
			{
				case 1:
					return _Sklad1;
				case 2:
					return _Sklad2;
				case 3:
					return _Sklad3;
				case 4:
					return _Sklad4;

				default:
					throw new Exception( "В эл. форме документа нет склада с индексом " + index );
			}
		}


		public void SetSkladByIndex( int index, string _sklad )
		{
			switch( index )
			{
				case 1:
					_Sklad1 = _sklad;
					break;
				case 2:
					_Sklad2 = _sklad;
					break;
				case 3:
					_Sklad3 = _sklad;
					break;
				case 4:
					_Sklad4 = _sklad;
					break;

				default:
					throw new Exception( "В эл. форме документа нет склада с индексом " + index );
			}
		}


		public Kesco.Lib.Web.DocTypes.Field   GetFieldByName( string name )
		{
			name = name.ToLower().Replace( " ", "" );
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( Type._Fields );
			Field f;
			for( int i = 0; i < col.Count; i++ )
			{
				f = new Kesco.Lib.Web.DocTypes.Field( col[ i ] );
				if( f._Name.ToLower().Replace( " ", "" ).Equals( name ) )
					return f;
			}
			return null;
		}


		//этод метод нужен в классе Dogovor
		//для получения полей договора для объекта приложения
		protected virtual Kesco.Lib.Web.DocTypes.DocType GetType4StructureRetrieving()
		{
			return Type;
		}


		public Kesco.Lib.Web.DocTypes.Field   GetFieldByColumnName( string columnName )
		{
			Kesco.Lib.Web.DocTypes.DocType type = GetType4StructureRetrieving();
			columnName = columnName.ToLower().Replace( " ", "" );
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( type._Fields );
			Field f;
			for( int i = 0; i < col.Count; i++ )
			{
				f = new Kesco.Lib.Web.DocTypes.Field( col[ i ] );
				if( f._ColumnName.ToLower().Replace( " ", "" ).Equals( columnName ) )
					return f;
			}
			return null;
		}


		public void AddBaseDoc( string docID, string fieldID )
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( fieldID ) );
			for( int i = col.Count - 1; i >= 0; i-- ) if( col[ i ].Equals( docID ) ) col.RemoveAt( i );
			col.Add( docID );
			SetProp( "baseDocs" + fieldID, Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col ) );
		}


		public void RemoveBaseDoc( string docID, string fieldID )
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( fieldID ) );
			for( int i = col.Count - 1; i >= 0; i-- ) if( col[ i ].Equals( docID ) ) col.RemoveAt( i );
			SetProp( "baseDocs" + fieldID, Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col ) );
		}


		public void RemoveAllBaseDocs( string fieldID )
		{
			SetProp( "baseDocs" + fieldID, "" );
		}


		public virtual bool Signed
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool( _Signed, false ); }
		}


		public bool SignedByRole( string role )
		{
			return Regex.IsMatch(
				Env.Corporate.GetRoles( Env.Docs.GetSigners( _ID ) ),
				"(^| |,)" + role + "( |,|:|$)" );
		}


		public bool SignedByUser( string user )
		{
			return Regex.IsMatch(
				Env.Docs.GetSigners( _ID ),
				"(^| |,)" + user + "( |,|:|$)" );
		}


		public bool Finished
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool( _Finished, false ); }
		}


		public Link2Insert[] Links2Insert
		{
			get
			{
				Link2Insert[] arr = (Link2Insert[]) links2insert.ToArray( typeof( Link2Insert ) );
				for( int i = 0; i < arr.Length; i++ ) arr[ i ].subsDocID = _ID;

				return arr;
			}
		}


		public bool DataUnavailable
		{
			get
			{
				if( !props.ContainsKey( "dataUnavailable" ) ) LoadData();
				return props[ "dataUnavailable" ].Equals( "1" );
			}
		}


		public bool HasChanges( string[] keys )
		{
			foreach( string key in keys ) if( IsPropModified( key ) ) return true;
			return false;
		}


		public string Subscribe
		{
			get
			{
				string s = _Subscribe;
				if( s != null ) return s;
				return "";
			}
		}

		public int DocViewPort
		{
			get
			{
				string s = _DocViewPort;
				if( s != null && Regex.IsMatch( s, "^\\d{1,8}$" ) ) return int.Parse( s );
				return 0;
			}
		}


		public IPAddress DocViewIP
		{
			get
			{
				string s = _DocViewIP;
				if( s != null && Regex.IsMatch( s, "^\\d+.\\d+.\\d+.\\d+$" ) ) return IPAddress.Parse( s );
				return IPAddress.None;
			}
		}


		public Hashtable trnCollection = null;


		public virtual void FillTransaction()
		{
		}


		public virtual void FillTransaction( Transaction tran )
		{
		}


		public virtual void FillTransaction( V2.Transactions.Transaction tran, bool correct )
		{
		}


		public bool SimilarCheckRequired()
		{
			if( New ) //если новая запись таблицы Документы проверяем всегда (Анисимов 23.01.2007)
				return true;
			//было:
			//			if(GenerateNumber||Type.NumGenType==NumGenTypes.MustBeGenerated) return false; //номер генерируется (проверка не нужна)
			//			else return true;

			if( IsPropModified( "number" ) ) return true; //номер изменился
			if( IsPropModified( "date" ) ) return true; //дата изменилась
			if( IsPropModified( "name" ) ) return true; //название изменилась

			StringCollection ps = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Persons ); //все лица по документу раньше (и сейчас до сохранения, пока тригер не обновит их)
			StringCollection dps0 = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _PersonsOfData ); //лица в документах данных раньше
			StringCollection dps1 = new StringCollection(); //лица в документах данных сейчас (потом заполним, постепенно)

			//если все лица по документу не содержат лицо, то оно туда будет добавлено -> надо проверять
			if( _Person1.Length > 0 )	if( !ps.Contains( _Person1 ) ) return true;
										else dps1.Add( _Person1 );
			if( _Person2.Length > 0 )	if( !ps.Contains( _Person2 ) ) return true;
										else dps1.Add( _Person2 );
			if( _Person3.Length > 0 )	if( !ps.Contains( _Person3 ) ) return true;
										else dps1.Add( _Person3 );
			if( _Person4.Length > 0 )	if( !ps.Contains( _Person4 ) ) return true;
										else dps1.Add( _Person4 );
			if( _Person5.Length > 0 )	if( !ps.Contains( _Person5 ) ) return true;
										else dps1.Add( _Person5 );
			if( _Person6.Length > 0 )	if( !ps.Contains( _Person6 ) ) return true;
										else dps1.Add( _Person6 );

			//если хотябы одно лицо убрали из лиц в документах данных, оно будет удалено из всех лиц  -> надо проверять
			foreach( string p in dps0 ) if( !dps1.Contains( p ) ) return true;

			return false;
		}


		public void RenderPersons4SimilarCheck( TextWriter w )
		{
			ArrayList a = new ArrayList();

			StringCollection old = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Persons ); //все старые лица по документу
			StringCollection oldData = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _PersonsOfData ); //лица, которые раньше исп. в эл. форме
			foreach( string p in oldData ) if( old.Contains( p ) ) old.Remove( p );
			foreach( string p in old ) a.Add( p ); //добавили в а лица, которые были привязаны не по эл. форме

			if( _Person1.Length > 0 && !a.Contains( _Person1 ) ) a.Add( _Person1 );
			if( _Person2.Length > 0 && !a.Contains( _Person2 ) ) a.Add( _Person2 );
			if( _Person3.Length > 0 && !a.Contains( _Person3 ) ) a.Add( _Person3 );
			if( _Person4.Length > 0 && !a.Contains( _Person4 ) ) a.Add( _Person4 );
			if( _Person5.Length > 0 && !a.Contains( _Person5 ) ) a.Add( _Person5 );
			if( _Person6.Length > 0 && !a.Contains( _Person6 ) ) a.Add( _Person6 );

			a.Sort();

			for( int i = 0; i < a.Count; i++ )
			{
				if( i > 0 ) w.Write( "," );
				w.Write( a[ i ] );
			}
		}


		public int SimilarCount()
		{
			StringWriter w = new StringWriter();
			w.Write( "sp_ПохожиеДокументы" );
			w.Write( " " + _Type + "," );
			RenderSqlValueText(w, _Number);

			if( _Date.Length > 0 ) w.Write( ",'" + _Date + "'" );
			else w.Write( ",NULL" );

			w.Write( ",'" );
			RenderPersons4SimilarCheck( w );
			w.Write( "'," );

			if( New ) w.Write( "0" );
			else w.Write( _ID );

			DataTable dt = new DataTable();
			Env.Docs.Find( w.ToString(), dt );
			return dt.Rows.Count;
		}


		public override void Init()
		{
			_Number = "";
			_Date = "";
			_Description = "";

			foreach( DictionaryEntry de in dataMapping )
				SetProp( (string) de.Value, "" );
		}


		public override void Load()
		{
			// не выполняем запрос к документам, если не задан его Id (EntityId = 0)
			if( _ID.Equals( "0" ) )
				props[ "unavailable" ] = "1";
			else
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwДокументы (nolock) WHERE КодДокумента=" + _ID, dt );
				if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
				else props[ "unavailable" ] = "1";
			}
		}


		public void LoadData()
		{
			// не выполняем запрос к документам, если не задан его Id (EntityId = 0)
			if( _ID.Equals( "0" ) )
				props[ "dataUnavailable" ] = "1";
			else
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwДокументыДанные (nolock) WHERE КодДокумента=" + _ID, dt );
				if( dt.Rows.Count == 1 )
				{
					Populate( dt.Rows[ 0 ], dataMapping );
					props[ "dataUnavailable" ] = "0";
				}
				else
					props[ "dataUnavailable" ] = "1";
			}
		}


		public void LoadSigns()
		{
			StringCollection col = new StringCollection();
			bool signed = false;
			bool finished = false;

			if( !New )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM ПодписиДокументов (nolock) WHERE КодИзображенияДокумента IS NULL AND КодДокумента=" + _ID + " ORDER BY Дата", dt );

				for( int i = 0; i < dt.Rows.Count; i++ )
				{
					Sign sgn = new Sign( dt.Rows[ i ][ "КодПодписиДокумента" ].ToString() );
					sgn.Populate( dt.Rows[ i ], Sign.DefaultMapping );
					col.Add( sgn._ID );

					signed = true;
					if( sgn.IsFinal ) finished = true;
				}
			}

			props[ "signs" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
			props[ "signed" ] = Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str( signed );
			props[ "finished" ] = Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str( finished );
		}


		public void LoadSigners()
		{
		}


		public void LoadBaseDocs()
		{
			StringCollection colLinks = new StringCollection();
			StringCollection col = new StringCollection();
			StringCollection col1;
			Hashtable ht = new Hashtable();

			string key;
			if( !New )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwСвязиДокументов (nolock) WHERE КодДокументаВытекающего=" + _ID + " ORDER BY ПорядокОснования", dt );

				Link link;
				foreach( DataRow row in dt.Rows )
				{
					link = new Link( row[ "КодСвязиДокументов" ].ToString() );
					link.Populate( row, Link.DefaultMapping );

					col.Add( link._Base );
					colLinks.Add( link._ID );

					key = "baseDocs" + link._Field;
					if( !ht.ContainsKey( key ) ) ht[ key ] = col1 = new StringCollection();
					else col1 = (StringCollection) ht[ key ];
					col1.Add( link._Base );
				}
			}

			props[ "baseDocsLinks" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( colLinks );
			props[ "baseDocsAll" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
			foreach( DictionaryEntry de in ht )
				props[ (string) de.Key ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( (StringCollection) de.Value );
		}


		public void LoadBaseDocs( string _type, string _field, DataTable dt )
		{
			if( New ) return;
			string _sql = string.Format( @"
		SELECT D._КодДокумента КодДокумента, D.ДатаДокумента, D.КодТипаДокумента, D.КодРесурса1, ISNULL(D.Money1,0) Money1
		FROM vwСвязиДокументов S (nolock)
					INNER JOIN vwДокументыДокументыДанные D (nolock) ON S.КодДокументаОснования=D._КодДокумента
		WHERE КодДокументаВытекающего={0} {1} {2}", _ID,	(_type.Length > 0 ? string.Format(" AND КодТипаДокумента IN ({0})",_type):"") ,
															(_field.Length > 0 ? string.Format(" AND КодПоляДокумента IN ({0})",_field):"")
							) ;

			Env.Docs.Find( _sql, dt );
		}


		public string Is1sExported()
		{
			bool _ret = false;
			SqlConnection cn = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document );
			cn.Open();
			SqlCommand cm = cn.CreateCommand();
			cm.CommandText = @"SELECT * FROM БухПараметрыДокумента WHERE КодДокумента={0}
							SELECT * FROM БухПараметрыДоговоров WHERE КодДокумента={0}";
			cm.CommandText = string.Format( cm.CommandText, _ID );
			try
			{
				SqlDataReader dr = cm.ExecuteReader();
				_ret = dr.HasRows;
				dr.NextResult();
				_ret |= dr.HasRows;
				dr.Close();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if( cn.State == ConnectionState.Open ) cn.Close();
			}

			return _ret ? "1" : "0";
		}


		public void LoadSequelDocs()
		{
			StringCollection col = new StringCollection();
			StringCollection col1;
			Hashtable ht = new Hashtable();

			string key;
			if( !New )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования=" + _ID + " ORDER BY ПорядокВытекающего", dt );

				Link link;
				foreach( DataRow row in dt.Rows )
				{
					link = new Link( row[ "КодСвязиДокументов" ].ToString() );
					link.Populate( row, Link.DefaultMapping );

					col.Add( link._Sequel );

					key = "sequelDocs" + link._Field;
					if( !ht.ContainsKey( key ) ) ht[ key ] = col1 = new StringCollection();
					else col1 = (StringCollection) ht[ key ];
					col1.Add( link._Sequel );
				}
			}

			props[ "sequelDocsAll" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
			foreach( DictionaryEntry de in ht )
				props[ (string) de.Key ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( (StringCollection) de.Value );
		}


		public void LoadSequelDocs( string _type, string _field, DataTable dt )
		{
			if( New ) return;
			string _sql = string.Format( @"
SELECT D._КодДокумента КодДокумента, D.ДатаДокумента, D.КодТипаДокумента, D.КодРесурса1,ISNULL(D.Money1,0) Money1
FROM vwСвязиДокументов S (nolock)
			INNER JOIN vwДокументыДокументыДанные D (nolock) ON S.КодДокументаВытекающего=D.КодДокумента
WHERE КодДокументаОснования={0} {1} {2}", _ID,
	( _type.Length > 0 ? string.Format( " AND КодТипаДокумента IN ({0})", _type ) : "" ),
	( _field.Length > 0 ? string.Format( " AND КодПоляДокумента IN ({0})", _field ) : "" )
);

			Env.Docs.Find( _sql, dt );
		}


		public void LoadMessages()
		{
			StringCollection col = new StringCollection();

			if( !New )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "sp_Сообщения " + _ID, dt );

				Message msg;
				foreach( DataRow row in dt.Rows )
				{
					msg = new Message( row[ "КодСообщения" ].ToString() );
					msg.Populate( row, Message.DefaultMapping );
					col.Add( msg._ID );
				}
			}

			props[ "messages" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public void LoadPersons()
		{
			StringCollection col = new StringCollection();
			if( !New )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwЛицаДокументов (nolock) WHERE КодДокумента=" + _ID, dt );
				foreach( DataRow row in dt.Rows )
					col.Add( row[ "КодЛица" ].ToString() );
			}

			props[ "persons" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		protected void LoadPersonsOfData()
		{
			StringCollection col = new StringCollection();
			if( !New )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwЛицаДокументов (nolock) WHERE Положение>0 AND КодДокумента=" + _ID, dt );
				foreach( DataRow row in dt.Rows )
					col.Add( row[ "КодЛица" ].ToString() );
			}

			props[ "personsd" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public void LoadFoundationInTransactions() //транзакции в которых данный документ является основанием
		{
			StringCollection col = new StringCollection();
			if( !New )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwТранзакции (nolock) WHERE КодДокументаОснования=" + _ID, dt );
				foreach( DataRow row in dt.Rows )
					col.Add( row[ "КодТранзакции" ].ToString() );
			}

			props[ "tr0" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public void LoadConfirmationInTransactions() //транзакции в которых данный документ является подтверждением
		{
			StringCollection col = new StringCollection();
			if( !New )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwТранзакции (nolock) WHERE КодДокументаПодтверждения=" + _ID, dt );
				foreach( DataRow row in dt.Rows )
					col.Add( row[ "КодТранзакции" ].ToString() );
			}

			props[ "tr1" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public string GetCmdTextSave( string saveAs, string signType, string signEmployee4 )
		{
			this.saveAs = saveAs;
			this.signType = signType;
			this.signEmployee4 = signEmployee4;

			StringWriter w = new StringWriter();
			RenderCmdTextSave( w );

			return w.ToString();
		}


		private bool checkDocIn1S( string person )
		{
			return false;
			/*
			bool _ret = false;
			PersonBuh b = new PersonBuh( person );
			if( !b.Is1CBuh ) return _ret;

			SqlConnection cn = new SqlConnection( b.DBServerConnectionString );
			SqlCommand cm = null;
			SqlDataReader dr = null;
			try
			{
				cn.Open();
				cm = cn.CreateCommand();
				cm.CommandText = string.Format( "SELECT 1 FROM [{0}].dbo.ДокументыСостояние WHERE Код={1} AND НаУдаление=0", b._DataBase, _ID );
				dr = cm.ExecuteReader();
				_ret = dr.HasRows;

			}
			catch( Exception ex )
			{
				throw new DetailedException( "Ошибка при определении состояния документа в 1С", ex, cm );
			}
			finally
			{
				if( dr != null ) dr.Close();
				if( cn.State == ConnectionState.Open ) cn.Close();
			}

			return _ret;
			*/
		}


		public virtual void Save( string saveAs, string signType, string signEmployee4 )
		{
			this.saveAs = saveAs;
			this.signType = signType;
			this.signEmployee4 = signEmployee4;

			try
			{
				if( Subscribe.Length > 0 ) EventSubscription.UnSubscribe( Subscribe );

				DataTable dt = new DataTable();
				Env.Docs.Find( SaveCommandText, dt );
				if( dt.Rows.Count == 1 )
                {
                    string newID = dt.Rows[0][0].ToString();

                    // сохранение документов оснований
                    if (!Signed)
                        SaveBaseDocs(newID);

                    // сохранение подписей
                    if (signType.Length > 0 && signEmployee4.Length > 0)
                        AddSign(signType, signEmployee4, newID);

                    ChangeID(newID);
//TO DO:					_DataEdited = Entity.Object2Str( dt.Rows[ 0 ][ 1 ] );
				}
			}
			finally
			{
				if( Subscribe.Length > 0 ) EventSubscription.Subscribe( Subscribe );
			}

			ClearProps();
		}


		public override void Save()
		{
			Save( _ID, "", "" );
		}


		public void ShadowSave( ThreadStart saveDelegate )
		{
			if( saveDelegate == null ) return;

			try
			{
				if( Subscribe.Length > 0 ) EventSubscription.UnSubscribe( Subscribe );
				saveDelegate();
			}
			finally
			{
				if( Subscribe.Length > 0 ) EventSubscription.Subscribe( Subscribe );
			}
		}


#if NOTRAN4DOC
		/*
		protected virtual void RenderCmdTextBeginTran(StringWriter w)
		{
			//w.Write("BEGIN TRAN");
		}
		protected virtual void RenderCmdTextCommitTran(StringWriter w)
		{
			//w.Write("\n\nCOMMIT TRAN");
		}
		*/


		public override void RenderCmdTextOnError( StringWriter w )
		{
			if( New || DataUnavailable )
			{
				w.Write( "\nIF @@ERROR > 0 BEGIN" );
				w.Write( "\n--no warranty for next operations" );

				w.Write( "\nDELETE vwДокументыДанные WHERE КодДокумента=@id" );
				//	if(New) w.Write("\nEXEC dbo.sp_Delete_Документ @id, -1, 1");

				w.Write( "\nRETURN END" );
			}
			else
				w.Write( "\nIF @@ERROR > 0 BEGIN RAISERROR('При сохранении изменений в документе произошли ошибки, требуется проверка документа.',16,1) RETURN END" );
		}
#else
		protected virtual void RenderCmdTextBeginTran( StringWriter w )
		{
			//w.Write("BEGIN TRAN");
		}


		protected virtual void RenderCmdTextCommitTran( StringWriter w )
		{
			//w.Write("\n\nCOMMIT TRAN");
		}
#endif


		protected override void RenderCmdTextSave( StringWriter w )
		{
			RenderCmdTextBeginTran( w );
			RenderCmdTextSave1( w );

			StringBuilder sb = w.GetStringBuilder();
			if( sb.Length > 0 )
			{
				sb.Insert( 0, "\nDECLARE @id int, @link int, @stateDoc int" );
				w.Write( "\n\nSELECT @id" );
//TO DO:
//				w.Write( @"
//
//SELECT @Id, CASE WHEN ISNULL(ДокументыДанные.Изменено, Документы.Изменено) > Документы.Изменено THEN ДокументыДанные.Изменено ELSE Документы.Изменено END
//FROM Документы (nolock) LEFT JOIN ДокументыДанные (nolock) ON ДокументыДанные.КодДокумента = Документы.КодДокумента
//WHERE Документы.КодДокумента = @Id" );

				if( !New && Type.IsBuh )
				{
					if( _Person1.Length > 0 )
						if( checkDocIn1S( _Person1 ) )
							throw new DetailedException( "Документ обнаружен в бухгалтерии 1C <" + Person1._Name + ">. <br>Для изменения документа в архиве, пометьте документ в 1С на удаление.", null, false );
					if( _Person2.Length > 0 )
						if( checkDocIn1S( _Person2 ) )
							throw new DetailedException( "Документ обнаружен в бухгалтерии 1C <" + Person2._Name + ">. <br>Для изменения документа в архиве, пометьте документ в 1С на удаление.", null, false );

				}
			}
			RenderCmdTextCommitTran( w );
		}


		public void MergeAfterSave()
		{
			module.ExecuteScalar( "sp_Delete_Документ " + saveAs + "," + _ID + ",1" );
		}


		public bool mergeAfterSave = false;


		/// <summary>
		/// создаем новый документ
		/// добавляем новую эл.форму существующему документу
		/// сохраняем существующий документ
		/// производим сохранение и необязательное сливание с другим документом
		/// </summary>
		public void RenderCmdTextSave1( StringWriter w )
		{
			if( New || DataUnavailable )
			{
				if( !"0".Equals( saveAs ) && !_ID.Equals( saveAs ) && saveAs.Length > 0 )
					w.Write( "\nSET @id={0}", saveAs ); //если не saveAs этой строчки вообще нет

				w.Write( "\nSET @stateDoc={0}", New ? "0" : "1" );

				RenderCmdTextBeforeInsert( w );
				RenderCmdTextInsert( w );
			}
			else
			{
				if( !Signed )
				{
					w.Write( "\nSET @stateDoc=2" );
					RenderCmdTextBeforeUpdate( w );
					//RenderCmdTextUpdate(w);
					//RenderCmdTextUpdateData(w);
					RenderCmdTextInsert( w );
				}
			}

			// Подписи нужно обновить перед проверкой на сохранение - кешируются в свойствах объекта
			LoadSigns();
			if( !Signed )
            {
                //RenderCmdTextSaveBaseDocs( w ); // сохранение документов оснований вынесено в метод SaveBaseDocs, который вызывается в Save
                RenderCmdTextSavePositions( w );
			}

            //if( signType.Length > 0 && signEmployee4.Length > 0 )
			//	RenderCmdTextSaveAddSign( w, signType, signEmployee4 ); // реализация перенесена в метод Save


            StringBuilder sb = w.GetStringBuilder();
			if( sb.Length > 0 )
				sb.Insert( 0, "\nSET @id=" + _ID );

			if( saveAs.Length > 0 && !"0".Equals( saveAs ) && !_ID.Equals( saveAs ) && !( New || DataUnavailable ) )
			{
				mergeAfterSave = true;
				w.Write( "\n\n--mergeAfterSave: sp_Delete_Документ {0},{1},1 ", saveAs, _ID );
			}
		}

        /// <summary>
        ///     Метод сохранения документов оснований
        /// </summary>
        private void SaveBaseDocs(string id)
        {
            const string sqlError = "\nIF @@ERROR > 0 BEGIN RAISERROR('При сохранении изменений в документе произошли ошибки, требуется проверка документа.',16,1) RETURN END";

            links2insert.Clear();

            if (!props.ContainsKey("baseDocsAll")) LoadBaseDocs();

            Match m;
            string _field;
            foreach (DictionaryEntry de in props)
            {
                m = Regex.Match((string)de.Key, "@baseDocs(\\d*)", RegexOptions.IgnoreCase);
                if (!m.Success) continue;
                _field = m.Groups[1].Value;

                foreach (string _parent in GetDeletedItems("baseDocs" + _field))
                {
                    string sql = string.Format(@"
                        DECLARE @link int
                        SELECT @link=КодСвязиДокументов FROM vwСвязиДокументов (nolock) 
                        WHERE КодДокументаОснования={0} AND КодДокументаВытекающего={1} AND КодПоляДокумента{2}
                        DELETE vwСвязиДокументовПорядок WHERE КодСвязиДокументов=@link {3}", 
                        _parent,
                        id,
                        _field.Length > 0 ? "=" + _field : " IS NULL",
                        sqlError);

                    Env.Docs.ExecuteScalar(sql);
                    modifiedCounter++;
                }

                foreach (string _parent in GetInsertedItems("baseDocs" + _field))
                {
                    string sql = string.Format(@"
                        EXEC sp_MakeDocsLink @ParentDocID={0}, @ChildDocID={1}, @FildID={2} {3}", 
                        _parent,
                        id,
                        _field.Length == 0 ? "NULL" : _field, 
                        sqlError);

                    Env.Docs.ExecuteScalar(sql);
                    modifiedCounter++;
                }
            }
        }

        public bool IsNumberGenerationAvailable()
		{
			if( Type.NumGenType ==  Kesco.Lib.Web.DocTypes.NumGenTypes.CanNotBeGenerated ) return false;

			if( New )
				return true;
			else
			{
				// Для старых инвойсов и счетов-фактур изменение основания должно приводить к возможность генерации номера при сохранении
				if( _Type == Kesco.Lib.Web.DocTypes.DocType._Invoice && IsPropModified( "baseDocs" + (this as V2.Docs.SCH.Invoice.InvoiceDocument).OsnovanieField._ID ) ) return true;
				if( _Type == Kesco.Lib.Web.DocTypes.DocType._SchetFaktura && IsPropModified( "baseDocs" + (this as V2.Docs.SCH.Faktura).OsnovanieField._ID ) ) return true;
			}

			// далее смотрим изменились ли параметры, отвечающие за генерацию номера Date + Person1 + Person2
			if( IsPropModified( "date" ) ) return true;
			if( Type._NumGenMethod.Equals( "20" ) ) return IsPropModified( "person1" ) || IsPropModified( "person2" );

			return false;
		}


		public bool IsNumberGenerationRequired()
		{
			return IsNumberGenerationAvailable() && ( GenerateNumber || Type.NumGenType ==  Kesco.Lib.Web.DocTypes.NumGenTypes.MustBeGenerated );
		}


		protected void RenderCmdTextNumberDefinitionAndAssignment( StringWriter w )
		{
			w.Write( "\nDECLARE @number nvarchar(50)" );
			w.Write( "\nEXEC @number = sp_СозданиеНомераДокумента " );
			RenderSqlValue( w, _Type );
			w.Write( "," );
			RenderSqlValueDate( w, _Date );
			w.Write( "," );
			RenderSqlValue( w, _Person1 );
			w.Write( "," );
			RenderSqlValue( w, _Person2 );
            w.Write(",");
            RenderSqlValue(w, _Person5);

            w.Write("\nIF @number = 0 SET @number=''"); 

			RenderCmdTextOnError( w );
		}


		protected override void RenderCmdTextInsert( StringWriter w )
		{
			StringDictionary props2save = new StringDictionary(); //поля которые надо сохранить
			bool mainDocChange = false;
			foreach( DictionaryEntry de in dataMapping )
			{
				//if(IsPropModified((string)de.Value)&&props["@"+(string)de.Value].Length>0)
				if( IsPropModified( (string) de.Value ) )
					mainDocChange = true;
				Field f = this.GetFieldByColumnName( (string) de.Key );

				if( ( IsPropModified( (string) de.Value ) || ( props.ContainsKey( (string) de.Value ) && props[ (string) de.Value ].Length > 0 ) ) && ( f != null || de.Value.ToString() == "addtowork" ) )
					props2save.Add( (string) de.Value, (string) de.Key );
			}
			//исключения
			props2save.Remove( "dataEditor" );
			props2save.Remove( "dataEdited" );

			//StringDictionary props2save = new StringDictionary();
			foreach( DictionaryEntry de in defaultMapping ) //поля которые надо обновить из Д
				if( IsPropModified( (string) de.Value ) )
				{
					mainDocChange = true;
					props2save.Add( (string) de.Value, (string) de.Key );
				}

			if( mainDocChange )
			{
				//mainDocChange = true;
				if( props2save.Count == 1 && props2save.ContainsKey( "type" ) )
					mainDocChange = false;
			}

			if( !mainDocChange && this.Type._Fields.Length > 0 ) return; //Неодно поле из ДД неизменилось

			if( !New ) w.Write( "\nSET @id={0}", _ID );

			if( IsNumberGenerationRequired() ) RenderCmdTextNumberDefinitionAndAssignment( w );

			if( props2save.ContainsKey( "number" ) ) props2save.Remove( "number" );
			if( props2save.ContainsKey( "date" ) ) props2save.Remove( "date" );
			if( props2save.ContainsKey( "name" ) ) props2save.Remove( "name" );
			if( props2save.ContainsKey( "description" ) ) props2save.Remove( "description" );
			if( props2save.ContainsKey( "type" ) ) props2save.Remove( "type" );

			w.Write( "\n\nEXEC sp_ДокументыДанные_InsUpd" );
			w.Write( "\n\t@КодДокумента=@id OUT" );
			w.Write( ",\n\t@КодТипаДокумента=" );
			RenderSqlValue( w, _Type );

			w.Write( ",\n\t@НазваниеДокумента=" );
			RenderSqlValueText( w, _Name );

			w.Write( ",\n\t@НомерДокумента=" );

			if( IsNumberGenerationRequired() ) w.Write( "@number" );
			else RenderSqlValueText( w, _Number );

			w.Write( ",\n\t@ДатаДокумента=" );
			RenderSqlValueDate( w, _Date );
			w.Write( ",\n\t@Описание=" );
			RenderSqlValueText( w, _Description );

			foreach( DictionaryEntry de in props2save )
			{
				w.Write( ",\n\t@" );
				RenderSqlAssignment( w, de );
			}

			if( _DataType.Length > 0 ) w.Write( ",\n\t@КодТипаДокументаДанных={0}", _DataType );

			RenderCmdTextOnError( w );

			modifiedCounter++;
		}


		protected override void RenderCmdTextUpdate( StringWriter w )
		{
			StringDictionary props2save = new StringDictionary(); //поля которые надо обновить
			foreach( DictionaryEntry de in defaultMapping )
				if( IsPropModified( (string) de.Value ) )
					props2save.Add( (string) de.Value, (string) de.Key );

			if( Type.NumGenType ==  Kesco.Lib.Web.DocTypes.NumGenTypes.MustBeGenerated ) props2save.Remove( "number" );

			if( IsNumberGenerationRequired() )
			{
				RenderCmdTextNumberDefinitionAndAssignment( w );
				if( !props2save.ContainsKey( "number" ) ) props2save.Add( "number", "НомерДокумента" );
			}

			props2save.Remove( "editor" );
			props2save.Remove( "edited" );

			if( props2save.Count == 0 ) return;

			w.Write( "\n\nUPDATE vwДокументы SET" );

			int n = 0;
			foreach( DictionaryEntry de in props2save )
			{
				w.Write( "{0}\n\t", n++ > 0 ? "," : "" );
				RenderSqlAssignment( w, de );
			}
			ContextParams prm = new ContextParams();
			if( n > 0 ) w.Write( "," );
			w.Write( "\n\tИзменил={0},\n\tИзменено=GetUTCDate()", prm._CurrentEmployee );

			w.Write( "\nWHERE КодДокумента=@id" );

			RenderCmdTextOnError( w );

			modifiedCounter++;
		}


		protected void RenderCmdTextUpdateData( StringWriter w )
		{
			StringDictionary props2save = new StringDictionary(); //поля которые надо обновить
			foreach( DictionaryEntry de in dataMapping )
				if( IsPropModified( (string) de.Value ) )
					props2save.Add( (string) de.Value, (string) de.Key );
			props2save.Remove( "dataEditor" );
			props2save.Remove( "dataEdited" );

			if( props2save.Count == 0 ) return;

			w.Write( "\n\nUPDATE vwДокументыДанные SET" );

			int n = 0;
			foreach( DictionaryEntry de in props2save )
			{
				w.Write( "{0}\n\t", n++ > 0 ? "," : "" );
				RenderSqlAssignment( w, de );
			}
			ContextParams prm = new ContextParams();
			if( n > 0 ) w.Write( "," );
			w.Write( "\n\tИзменил={0},\n\tИзменено=GetUTCDate()", prm._CurrentEmployee );

			w.Write( "\nWHERE КодДокумента=@id" );

			RenderCmdTextOnError( w );

			modifiedCounter++;
		}


		protected virtual void RenderCmdTextSavePositions( StringWriter w )
		{
		}


		protected virtual void RenderCmdTextSaveBaseDocs( StringWriter w )
		{
			links2insert.Clear();

			if( !props.ContainsKey( "baseDocsAll" ) ) LoadBaseDocs();

			Match m;
			string _field;
			foreach( DictionaryEntry de in props )
			{
				m = Regex.Match( (string) de.Key, "@baseDocs(\\d*)", RegexOptions.IgnoreCase );
				if( !m.Success ) continue;
				_field = m.Groups[ 1 ].Value;

				foreach( string _parent in GetDeletedItems( "baseDocs" + _field ) ) RenderCmdTextDeleteParentDoc( w, _parent, _field );
				foreach( string _parent in GetInsertedItems( "baseDocs" + _field ) ) RenderCmdTextInsertParentDoc( w, _parent, _field );
			}
		}


		public StringCollection GetNewBaseDocs()
		{
			StringCollection col = new StringCollection();
			Match m;
			string _field;
			foreach( DictionaryEntry de in props )
			{
				m = Regex.Match( (string) de.Key, "@baseDocs(\\d*)", RegexOptions.IgnoreCase );
				if( !m.Success ) continue;
				_field = m.Groups[ 1 ].Value;

				foreach( string _osn in GetInsertedItems( "baseDocs" + _field ) )
					if( !col.Contains( _osn ) ) col.Add( _osn );
			}
			return col;
		}


		protected void RenderCmdTextDeleteParentDoc( StringWriter w, string _parent, string _field )
		{
			w.Write( @"
SELECT @link=КодСвязиДокументов FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования={0} AND КодДокументаВытекающего=@id AND КодПоляДокумента{1}
DELETE vwСвязиДокументовПорядок WHERE КодСвязиДокументов=@link
", _parent, _field.Length > 0 ? "=" + _field : " IS NULL" );

			RenderCmdTextOnError( w );

			modifiedCounter++;
		}


		protected void RenderCmdTextInsertParentDoc( StringWriter w, string _parent, string _field )
		{
			RenderCmdTextInsertDocsLink( w, _parent, "@id", _field);
			RenderCmdTextOnError( w );

			modifiedCounter++;
		}


		public static void RenderCmdTextInsertDocsLink( StringWriter w, string _parent, string _child, string _field)
		{
			w.Write( "\nEXEC sp_MakeDocsLink @ParentDocID={0}, @ChildDocID={1}, @FildID={2}", _parent, _child, _field.Length == 0 ? "NULL" : _field );
		}


		private void RenderCmdTextSaveAddSign( StringWriter w, string signType, string signEmployee4 )
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			w.Write( "\n\nINSERT ПодписиДокументов(КодДокумента,КодСотрудника,КодСотрудникаЗА,Дата,ТипПодписи)" );
			w.Write( "\nVALUES (@id,{0},{1},GETUTCDATE(),{2})",
					 p.CurrentEmployee._ID,
					 signEmployee4.Length > 0 ? signEmployee4 : p.CurrentEmployee._ID,
					 signType );

			w.Write( "\nIF @@ERROR > 0 BEGIN RAISERROR('При подписании документа произошли ошибки. Подпись не сохранена.',16,1) RETURN END" );
		}


		protected virtual void RenderCmdTextBeforeInsert( StringWriter w )
		{
			RenderCmdTextBeforeInsertUpdate( w );
		}


		protected virtual void RenderCmdTextBeforeUpdate( StringWriter w )
		{
			RenderCmdTextBeforeInsertUpdate( w );
		}


		protected virtual void RenderCmdTextBeforeInsertUpdate( StringWriter w )
		{
		}


		public void FillRights( StringCollection col )
		{
			if( New )
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				col.Add( p._CurrentEmployee );
				return;
			}
			DataTable dt = new DataTable();
			module.Find( "sp_ПраваНаДокумент " + _ID, dt );
			foreach( DataRow row in dt.Rows ) col.Add( row[ 0 ].ToString() );
		}


		protected new void RenderSqlAssignment( StringWriter w, DictionaryEntry de )
		{
			string prop = (string) de.Key;
			string column = (string) de.Value;

			w.Write( column );
			w.Write( "=" );

			switch( typeMappting[ prop ] )
			{
				case "dt":
					RenderSqlValueDate( w, GetPropData( prop ) );
					break;
				case "st":
					if( prop.Equals( "number" ) && IsNumberGenerationRequired() ) w.Write( "@number" );
					else RenderSqlValueText( w, GetPropData( prop ) );
					break;
				default:
					RenderSqlValue( w, GetPropData( prop ) );
					break;
			}
		}


		public void RemoveSign( string signID )
		{
			StringBuilder b = new StringBuilder();
			//b.Append("BEGIN TRAN");

			Sign sign = new Sign( signID );

			if( sign.IsFinal && _ConfirmationInTransactions.Length > 0 )
			{
				b.AppendFormat( "\nDELETE vwТранзакции WHERE КодДокументаПодтверждения={0}", _ID );
				//b.Append("\nIF @@ERROR > 0 BEGIN ROLLBACK TRAN RETURN END");
				b.Append( "\nIF @@ERROR > 0 BEGIN RAISERROR('При удалении фин. операций произошли ошибки.',16,1) RETURN END" );
			}

			b.AppendFormat( "\nDELETE ПодписиДокументов WHERE КодПодписиДокумента={0}", signID );
			b.Append( "\nIF @@ERROR > 0 BEGIN RAISERROR('При удалении подписи произошли ошибки.',16,1) RETURN END" );

			b.AppendFormat( "\nIF EXISTS(SELECT * FROM ПодписиДокументов WHERE КодПодписиДокумента={0})", signID );
			b.AppendFormat( "\nRAISERROR('Ошибка удаления подписи.\nПодпись не была удалена.', 16, 1)" );

			//b.Append("\nIF @@ERROR > 0 BEGIN ROLLBACK TRAN RETURN END");

			//b.Append("\n\nCOMMIT TRAN");

			DataTable dt = new DataTable();
			try
			{
				if (Subscribe.Length > 0) EventSubscription.UnSubscribe(Subscribe);

				Env.Docs.Find( b.ToString(), dt );
			}
			finally
			{
				if (Subscribe.Length > 0) EventSubscription.Subscribe(Subscribe);
			}

		}

        public void AddSign(string type, string employee4)
        {
            if ( New ) throw new Exception("Перед подписанием документ необходимо сохранить.");

            AddSign(type, employee4, _ID);
        }

        public void AddSign(string type, string employee4, string id)
		{
			StringWriter w = new StringWriter();
			//w.Write("BEGIN TRAN");
			w.Write( "\nDECLARE @id int" );
			w.Write( "\nSET @id={0}", id);
			RenderCmdTextSaveAddSign( w, type, employee4 );
			//w.Write("\n\nCOMMIT TRAN");

			DataTable dt = new DataTable();

			try
			{
				if (Subscribe.Length > 0) EventSubscription.UnSubscribe(Subscribe);

				Env.Docs.Find( w.ToString(), dt );
			}
			finally
			{
				if (Subscribe.Length > 0) EventSubscription.Subscribe(Subscribe);
			}
		}


		static Doc()
		{
			propColMapping = new StringDictionary();
			typeMappting = new StringDictionary();
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодДокумента", "id" );
			defaultMapping.Add( "КодТипаДокумента", "type" );
			defaultMapping.Add( "НомерДокумента", "number" );
			typeMappting.Add( "number", "st" );
			defaultMapping.Add( "ДатаДокумента", "date" );
			typeMappting.Add( "date", "dt" );
			defaultMapping.Add( "НазваниеДокумента", "name" );
			typeMappting.Add( "name", "st" );
			defaultMapping.Add( "Описание", "description" );
			typeMappting.Add( "description", "st" );
			defaultMapping.Add( "КодИзображенияДокументаОсновного", "mainImage" );
			defaultMapping.Add( "Изменил", "editor" );
			defaultMapping.Add( "Изменено", "edited" );
			typeMappting.Add( "edited", "dt" );

			dataMapping = new StringDictionary();
			//defaultMapping.Add("КодДокумента","id");
			dataMapping.Add( "Изменил", "dataEditor" );
			dataMapping.Add( "Изменено", "dataEdited" );
			typeMappting.Add( "dataEdited", "dt" );
			dataMapping.Add( "КодЛица1", "person1" );
			dataMapping.Add( "КодЛица2", "person2" );
			dataMapping.Add( "КодЛица3", "person3" );
			dataMapping.Add( "КодЛица4", "person4" );
			dataMapping.Add( "КодЛица5", "person5" );
			dataMapping.Add( "КодЛица6", "person6" );
			dataMapping.Add( "КодСклада1", "sklad1" );
			dataMapping.Add( "КодСклада2", "sklad2" );
			dataMapping.Add( "КодСклада3", "sklad3" );
			dataMapping.Add( "КодСклада4", "sklad4" );
			dataMapping.Add( "КодРесурса1", "resource1" );
			dataMapping.Add( "КодРесурса2", "resource2" );
			dataMapping.Add( "КодСотрудника1", "employee1" );
			dataMapping.Add( "КодСотрудника2", "employee2" );
			dataMapping.Add( "КодСотрудника3", "employee3" );
			dataMapping.Add( "КодРасположения1", "disposition1" );
			dataMapping.Add( "КодБазисаПоставки", "bazispostavki" );
			dataMapping.Add( "КодВидаТранспорта", "vidtransporta" );
			dataMapping.Add( "КодМестаХранения", "storageplace" );
			dataMapping.Add( "КодЕдиницыИзмерения", "unit" );
			dataMapping.Add( "КодСтавкиНДС", "rateVAT" );
			dataMapping.Add( "КодТУзла1", "trWesel1" );
			dataMapping.Add( "КодТУзла2", "trWesel2" );
			dataMapping.Add( "КодПозицииЗаявкиНаПокупку", "poszvkbuy" );
			dataMapping.Add( "КодТерритории", "area" );
			dataMapping.Add( "КодСтатьиБюджета", "budgetLine" );
            //dataMapping.Add( "КодТипаТранзакции", "tranType" );			
            dataMapping.Add("КодОборудования", "equipment");
            dataMapping.Add("КодЗаявки", "orderCode");

            dataMapping.Add( "Дата2", "date2" );
			typeMappting.Add( "date2", "dt" );
			dataMapping.Add( "Дата3", "date3" );
			typeMappting.Add( "date3", "dt" );
			dataMapping.Add( "Дата4", "date4" );
			typeMappting.Add( "date4", "dt" );
			dataMapping.Add( "Дата5", "date5" );
			typeMappting.Add( "date5", "dt" );

			dataMapping.Add( "Flag1", "flag1" );
			dataMapping.Add( "Flag2", "flag2" );
			dataMapping.Add( "Flag3", "flag3" );
			dataMapping.Add( "Flag4", "flag4" );
			dataMapping.Add( "Flag5", "flag5" );

			dataMapping.Add( "Int1", "int1" );
			dataMapping.Add( "Int2", "int2" );
			dataMapping.Add( "Int3", "int3" );
			dataMapping.Add( "Int4", "int4" );
			dataMapping.Add( "Int5", "int5" );
			dataMapping.Add( "Int6", "int6" );
			dataMapping.Add( "Int7", "int7" );

			dataMapping.Add( "Text50_1", "text50_1" );
			typeMappting.Add( "text50_1", "st" );
			dataMapping.Add( "Text50_2", "text50_2" );
			typeMappting.Add( "text50_2", "st" );
			dataMapping.Add( "Text50_3", "text50_3" );
			typeMappting.Add( "text50_3", "st" );
			dataMapping.Add( "Text50_4", "text50_4" );
			typeMappting.Add( "text50_4", "st" );
			dataMapping.Add( "Text50_5", "text50_5" );
			typeMappting.Add( "text50_5", "st" );
			dataMapping.Add( "Text50_6", "text50_6" );
			typeMappting.Add( "text50_6", "st" );
			dataMapping.Add( "Text50_7", "text50_7" );
			typeMappting.Add( "text50_7", "st" );
			dataMapping.Add( "Text50_8", "text50_8" );
			typeMappting.Add( "text50_8", "st" );
			dataMapping.Add( "Text50_9", "text50_9" );
			typeMappting.Add( "text50_9", "st" );
			dataMapping.Add( "Text50_10", "text50_10" );
			typeMappting.Add( "text50_10", "st" );
			dataMapping.Add( "Text50_11", "text50_11" );
			typeMappting.Add( "text50_11", "st" );
			dataMapping.Add( "Text50_12", "text50_12" );
			typeMappting.Add( "text50_12", "st" );
			dataMapping.Add( "Text50_13", "text50_13" );
			typeMappting.Add( "text50_13", "st" );
			dataMapping.Add( "Text50_14", "text50_14" );
			typeMappting.Add( "text50_14", "st" );
			dataMapping.Add( "Text50_15", "text50_15" );
			typeMappting.Add( "text50_15", "st" );

			dataMapping.Add( "Text100_1", "text100_1" );
			typeMappting.Add( "text100_1", "st" );
			dataMapping.Add( "Text100_2", "text100_2" );
			typeMappting.Add( "text100_2", "st" );
			dataMapping.Add( "Text100_3", "text100_3" );
			typeMappting.Add( "text100_3", "st" );
			dataMapping.Add( "Text100_4", "text100_4" );
			typeMappting.Add( "text100_4", "st" );
			dataMapping.Add( "Text100_5", "text100_5" );
			typeMappting.Add( "text100_5", "st" );
			dataMapping.Add( "Text100_6", "text100_6" );
			typeMappting.Add( "text100_6", "st" );

			dataMapping.Add( "Text300_1", "text300_1" );
			typeMappting.Add( "text300_1", "st" );
			dataMapping.Add( "Text300_2", "text300_2" );
			typeMappting.Add( "text300_2", "st" );
			dataMapping.Add( "Text300_3", "text300_3" );
			typeMappting.Add( "text300_3", "st" );
			dataMapping.Add( "Text300_4", "text300_4" );
			typeMappting.Add( "text300_4", "st" );
			dataMapping.Add( "Text300_5", "text300_5" );
			typeMappting.Add( "text300_5", "st" );
			dataMapping.Add( "Text300_6", "text300_6" );
			typeMappting.Add( "text300_6", "st" );
			dataMapping.Add( "Text300_7", "text300_7" );
			typeMappting.Add( "text300_7", "st" );
			dataMapping.Add( "Text300_8", "text300_8" );
			typeMappting.Add( "text300_8", "st" );
			dataMapping.Add( "Text300_9", "text300_9" );
			typeMappting.Add( "Text300_9", "st" );

			dataMapping.Add( "Text1000_1", "text1000_1" );
			typeMappting.Add( "text1000_1", "st" );
			dataMapping.Add( "Text1000_2", "text1000_2" );
			typeMappting.Add( "text1000_2", "st" );

			dataMapping.Add( "Money1", "money1" );
			dataMapping.Add( "Money2", "money2" );
			dataMapping.Add( "Money3", "money3" );
			dataMapping.Add( "Money4", "money4" );
			dataMapping.Add( "Money5", "money5" );
			dataMapping.Add( "Money6", "money6" );
			dataMapping.Add( "Money7", "money7" );
			dataMapping.Add( "Money8", "money8" );
			dataMapping.Add( "Money9", "money9" );

			dataMapping.Add( "Decimal1", "Decimal1" );
			dataMapping.Add( "Decimal2", "Decimal2" );

			dataMapping.Add( "Float1", "float1" );
			dataMapping.Add( "ТекстДокумента", "textdoc" );
			typeMappting.Add( "textdoc", "st" );

			dataMapping.Add( "ДобавитьВРаботу", "addtowork" );

			//-----------------------------------------------------------

			//propColMapping.Add("КодДокумента","id");
			propColMapping.Add( "КодТипаДокумента", "type" );
			//propColMapping.Add("НомерДокумента","number");		typeMappting.Add("number","st");
			//propColMapping.Add("ДатаДокумента","date");			typeMappting.Add("date","dt");
			//propColMapping.Add("Описание","description");		typeMappting.Add("description","st");
			//propColMapping.Add("КодИзображенияДокументаОсновного","mainImage");
			//propColMapping.Add("Изменил","editor");
			//propColMapping.Add("Изменено","edited");			typeMappting.Add("edited","dt");

			propColMapping.Add( "person1", "_Person1" );
			propColMapping.Add( "person2", "_Person2" );
			propColMapping.Add( "person3", "_Person3" );
			propColMapping.Add( "person4", "_Person4" );
			propColMapping.Add( "person5", "_Person5" );
			propColMapping.Add( "person6", "_Person6" );

			propColMapping.Add( "sklad1", "_Sklad1" );
			propColMapping.Add( "sklad2", "_Sklad2" );
			propColMapping.Add( "sklad3", "_Sklad3" );
			propColMapping.Add( "sklad4", "_Sklad4" );

			propColMapping.Add( "resource1", "_КодРесурса1" );
			propColMapping.Add( "resource2", "_КодРесурса2" );
			propColMapping.Add( "employee1", "_КодСотрудника1" );
			propColMapping.Add( "employee2", "_КодСотрудника2" );
			propColMapping.Add( "employee3", "_КодСотрудника3" );
			propColMapping.Add( "disposition1", "_КодРасположения1" );

            propColMapping.Add("orderCode", "_КодЗаявки");

            propColMapping.Add( "bazispostavki", "_BazisPostavki" );
			propColMapping.Add( "vidtransporta", "_VidTransporta" );
			propColMapping.Add( "storageplace", "_StoragePlace" );	//КодМестаХранения
			propColMapping.Add( "unit", "_Unit" );
			propColMapping.Add( "rateVAT", "_RateVAT" );
			propColMapping.Add( "trWesel1", "_TRWesel1" );
			propColMapping.Add( "trWesel2", "_TRWesel2" );
			propColMapping.Add( "poszvkbuy", "_PosZvkBuy" );
			propColMapping.Add( "area", "_Area" );
			propColMapping.Add( "budgetLine", "_BudgetLine" );	//Статья бюджета
			//propColMapping.Add( "tranType", "_TranType" );	//КодТипаТранзации

			propColMapping.Add( "equipment", "_Equipment" );	//Оборудование

			propColMapping.Add( "date2", "_Date2" );
			propColMapping.Add( "date3", "_Date3" );
			propColMapping.Add( "date4", "_Date4" );
			propColMapping.Add( "date5", "_Date5" );

			propColMapping.Add( "flag1", "_Flag1" );
			propColMapping.Add( "flag2", "_Flag2" );
			propColMapping.Add( "flag3", "_Flag3" );
			propColMapping.Add( "flag4", "_Flag4" );
			propColMapping.Add( "flag5", "_Flag5" );

			propColMapping.Add( "int1", "_Int1" );
			propColMapping.Add( "int2", "_Int2" );
			propColMapping.Add( "int3", "_Int3" );
			propColMapping.Add( "int4", "_Int4" );
			propColMapping.Add( "int5", "_Int5" );
			propColMapping.Add( "int6", "_Int6" );
			propColMapping.Add( "int7", "_Int7" );

			propColMapping.Add( "text50_1", "_Text50_1" );
			propColMapping.Add( "text50_2", "_Text50_2" );
			propColMapping.Add( "text50_3", "_Text50_3" );
			propColMapping.Add( "text50_4", "_Text50_4" );
			propColMapping.Add( "text50_5", "_Text50_5" );
			propColMapping.Add( "text50_6", "_Text50_6" );
			propColMapping.Add( "text50_7", "_Text50_7" );
			propColMapping.Add( "text50_8", "_Text50_8" );
			propColMapping.Add( "text50_9", "_Text50_9" );
			propColMapping.Add( "text50_10", "_Text50_10" );
			propColMapping.Add( "text50_11", "_Text50_11" );
			propColMapping.Add( "text50_12", "_Text50_12" );
			propColMapping.Add( "text50_13", "_Text50_13" );
			propColMapping.Add( "text50_14", "_Text50_14" );
			propColMapping.Add( "text50_15", "_Text50_15" );

			propColMapping.Add( "text100_1", "_Text100_1" );
			propColMapping.Add( "text100_2", "_Text100_2" );
			propColMapping.Add( "text100_3", "_Text100_3" );
			propColMapping.Add( "text100_4", "_Text100_4" );
			propColMapping.Add( "text100_5", "_Text100_5" );
			propColMapping.Add( "text100_6", "_Text100_6" );

			propColMapping.Add( "text300_1", "_Text300_1" );
			propColMapping.Add( "text300_2", "_Text300_2" );
			propColMapping.Add( "text300_3", "_Text300_3" );
			propColMapping.Add( "text300_4", "_Text300_4" );
			propColMapping.Add( "text300_5", "_Text300_5" );
			propColMapping.Add( "text300_6", "_Text300_6" );
			propColMapping.Add( "text300_7", "_Text300_7" );
			propColMapping.Add( "text300_8", "_Text300_8" );
			propColMapping.Add( "text300_9", "_Text300_9" );

			propColMapping.Add( "text1000_1", "_Text1000_1" );
			propColMapping.Add( "text1000_2", "_Text1000_2" );

			propColMapping.Add( "money1", "_Money1" );
			propColMapping.Add( "money2", "_Money2" );
			propColMapping.Add( "money3", "_Money3" );
			propColMapping.Add( "money4", "_Money4" );
			propColMapping.Add( "money5", "_Money5" );
			propColMapping.Add( "money6", "_Money6" );
			propColMapping.Add( "money7", "_Money7" );
			propColMapping.Add( "money8", "_Money8" );
			propColMapping.Add( "money9", "_Money9" );

			propColMapping.Add( "Decimal1", "_Decimal1" );
			propColMapping.Add( "Decimal2", "_Decimal2" );

			propColMapping.Add( "float1", "_Float1" );
			propColMapping.Add( "textdoc", "_TextDoc" );
			propColMapping.Add( "addtowork", "_AddToWork" );

			#region Маппинг полей документов-оснований на соответствующие свойства объектов

			docFieldsMapping = new StringDictionary();
			// Далее - хардкод, красиво именуемый маппингом. Но т.к. он тесно связан с уже существовавшим
			// ранее хардкодом Id полей, принципиально хуже приложению это не сделает. Хотя, конечно, это писец.
			// TO DO: переделать ;)
			docFieldsMapping.Add( "50", "_SZ" );
			docFieldsMapping.Add( "63", "_Dogovor" );
			docFieldsMapping.Add( "74", "_DokumentyOsnovaniya" );
			docFieldsMapping.Add( "94", "_Prilozhenie" );
			docFieldsMapping.Add( "104", "_Platezhki" );
			docFieldsMapping.Add( "119", "_Dogovor" );
			docFieldsMapping.Add( "175", "_Dogovor" );
			docFieldsMapping.Add( "176", "_DokumentyOsnovaniya" );
			docFieldsMapping.Add( "186", "_PasportSdelki" );
			docFieldsMapping.Add( "417", "_Prilozhenie" );
			docFieldsMapping.Add( "442", "_Dogovor" );
			docFieldsMapping.Add( "448", "_Dogovor" );
			docFieldsMapping.Add( "449", "_Prilozhenie" );
			docFieldsMapping.Add( "451", "_Dogovor" );
			docFieldsMapping.Add( "452", "_Prilozhenie" );
			docFieldsMapping.Add( "463", "_Dogovor" );
			docFieldsMapping.Add( "490", "_Prilozhenie" );
			docFieldsMapping.Add( "492", "_SZ" );
			docFieldsMapping.Add( "494", "_Scheta" );
			docFieldsMapping.Add( "549", "_Dogovor" );
			docFieldsMapping.Add( "550", "_DokumentyOsnovaniya" );
			docFieldsMapping.Add( "551", "_PasportSdelki" );
			docFieldsMapping.Add( "574", "_Dogovor" );
			docFieldsMapping.Add( "584", "_Dogovor" );
			docFieldsMapping.Add( "585", "_Prilozhenie" );
			docFieldsMapping.Add( "673", "_Scheta" );
			docFieldsMapping.Add( "676", "_PasportSdelki" );
			docFieldsMapping.Add( "677", "_Dogovor" );
			docFieldsMapping.Add( "707", "_Dogovor" );
			docFieldsMapping.Add( "708", "_Prilozhenie" );
			docFieldsMapping.Add( "740", "_SupplyAgreement" );
			docFieldsMapping.Add( "741", "_AgreementAppendix" );
			docFieldsMapping.Add( "773", "_Schets" );
			docFieldsMapping.Add( "783", "_Dogovor" );
			docFieldsMapping.Add( "786", "_Prilozhenie" );
			docFieldsMapping.Add( "791", "_Osnovanie" );
			docFieldsMapping.Add( "816", "_Dogovors" );
			docFieldsMapping.Add( "835", "_Dogovor" );
			docFieldsMapping.Add( "838", "_Act1" );
			docFieldsMapping.Add( "839", "_Act2" );
			docFieldsMapping.Add( "886", "_RWDocs" );
			docFieldsMapping.Add( "916", "_Dogovor" );
			docFieldsMapping.Add( "920", "_Prilozhenie" );
			docFieldsMapping.Add( "953", "_Dogovor" );
			docFieldsMapping.Add( "954", "_Prilozhenie" );
			docFieldsMapping.Add( "1080", "_DogovorMNTP" );
			docFieldsMapping.Add( "1084", "_SZ" );
			docFieldsMapping.Add( "1085", "_SZ" );
			docFieldsMapping.Add( "1087", "_DocOsn" );
			docFieldsMapping.Add( "1090", "_Dogovor" );
			docFieldsMapping.Add( "1091", "_Prilozhenie" );
			docFieldsMapping.Add( "1125", "_Dogovor" );
			docFieldsMapping.Add( "1145", "_Osnovanie" );
			docFieldsMapping.Add( "1146", "_Dogovor" );
			docFieldsMapping.Add( "1147", "_Prilozhenie" );
			docFieldsMapping.Add( "1160", "_Prilozhenie" );
			docFieldsMapping.Add( "1177", "_Dogovor" );
			docFieldsMapping.Add( "1196", "_Dogovor" );
			docFieldsMapping.Add( "1199", "_Osnovanie" );
			docFieldsMapping.Add( "1201", "_Prilozhenie" );
			docFieldsMapping.Add( "1212", "_Dogovor" );
			docFieldsMapping.Add( "1213", "_SZ" );
			docFieldsMapping.Add( "1215", "_ZVK" );
			docFieldsMapping.Add( "1348", "_Price" );
			docFieldsMapping.Add( "1350", "_Distribution" );
			docFieldsMapping.Add( "1353", "_Dogovor" );
			docFieldsMapping.Add( "1360", "_Prilozhenie" );
			docFieldsMapping.Add( "1388", "_Osnovanie" );
			docFieldsMapping.Add( "1407", "_Osnovanie" );
			docFieldsMapping.Add( "1483", "_Contract" );
			docFieldsMapping.Add( "1504", "_SchetPred" );
			docFieldsMapping.Add( "1512", "_Akkreditiv" );
			docFieldsMapping.Add( "1513", "_Akkreditiv" );
			docFieldsMapping.Add( "1514", "_Akkreditiv" );
			docFieldsMapping.Add( "1552", "_Dogovor" );
			docFieldsMapping.Add( "1553", "_Prilozhenie" );
			docFieldsMapping.Add( "1568", "_ZvkB" );
			docFieldsMapping.Add( "1575", "_Schets" );
			docFieldsMapping.Add( "1578", "_ZvkBuy" );
			docFieldsMapping.Add( "1579", "_SchetPred" );
			docFieldsMapping.Add( "1584", "_TTNTr" );
			docFieldsMapping.Add( "1598", "_ZvkB" );
			docFieldsMapping.Add( "1621", "_Processings" );
			docFieldsMapping.Add( "1623", "_Trade" );
			docFieldsMapping.Add( "1628", "_Trade" );
			docFieldsMapping.Add( "1629", "_Invoice" );
			docFieldsMapping.Add( "1632", "_BillOfLading" );
			docFieldsMapping.Add( "1633", "_Invoice" );
			docFieldsMapping.Add( "1636", "_Faktura" );
			docFieldsMapping.Add( "1638", "_Schets" );
			docFieldsMapping.Add( "1639", "_Platezhki" );
			docFieldsMapping.Add( "1659", "_ZvkShipment" );
			docFieldsMapping.Add( "1660", "_ZvkBuy" );
			docFieldsMapping.Add( "1661", "_ZvkShipment" );
			docFieldsMapping.Add( "1662", "_ZvkBuy" );
			docFieldsMapping.Add( "1663", "_RWPlan" );

			docFieldsMapping.Add( "1707", "_Akkred" );

			#endregion


			#region docTypeMapping - маппинг типов документов на классы в V2

			docTypeMapping = new Hashtable();
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._SZ1, typeof( SZ1_ ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._SZ2, typeof( SZ2_ ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._SZ3, typeof( SZ3_ ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._SZ4, typeof( SZ4_ ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._SZ5, typeof( SZ5_ ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._SZ_OTG, typeof( OTG ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._RWReestr, typeof( RWReestr ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya, typeof( RWNakladnaya ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._RWKvitanciya, typeof( RWKvitanciya ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._Dogovor, typeof( Dogovor ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie, typeof( Prilozhenie ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._MemorialnyiOrder, typeof( MOrder ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie, typeof( PP ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._Swift, typeof( SWIFT ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._Processing, typeof( Prc ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._ProcessingAkt1, typeof( Akt1 ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._ProcessingAkt2, typeof( Akt2 ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._ActPPT, typeof( AktMove ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._AktSpisaniya, typeof( AktSpisaniya ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._Claim, typeof( Claim ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._SchetFaktura, typeof( Faktura ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._TTN, typeof( Nakladnaya ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata, typeof( Predoplata ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._ActUSL, typeof( AktUsl ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._Invoice, typeof( InvoiceDocument ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._InvoiceProforma, typeof( InvoiceProformaDocument ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._ZVKShipment, typeof( ZVKShipment ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._ZVKZdPlan, typeof( ZVKZdPlan ) );
			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._InstrRW, typeof( InstrRW ) );

			docTypeMapping.Add( Kesco.Lib.Web.DocTypes.DocType._Answer, typeof( Answer ) );

			#endregion

		}

        public bool IsContract()
        {
            var dt = new DataTable();
            var da = new SqlDataAdapter(@"
SELECT Child.КодТипаДокумента 
FROM ТипыДокументов Parent INNER JOIN  ТипыДокументов Child ON Parent.L <= Child.L AND Parent.R >= Child.R 
WHERE Parent.КодТипаДокумента = 2039 AND Child.КодТипаДокумента = @КодТипаДокумента
", Kesco.Lib.Web.Config.Settings.DS_document);

            try
            {
                da.SelectCommand.Parameters.AddWithValue("@КодТипаДокумента", int.Parse(_Type));
                da.Fill(dt);
                if (dt.Rows.Count == 1) return true;
            }
            catch (Exception ex)
            {
                Logger.WriteEx(new DetailedException("Ошибка при проверке типа документа",ex, da.SelectCommand));
                throw ex;
            }


            return false;
        }

        public static string GetPropertyName( string ColumnName )
		{
			return propColMapping[ dataMapping[ ColumnName ] ];
		}


		public Doc( string id ) : base( id, "Doc", Env.Docs )
		{
		}


		public static void FillAdvIcons(string _d, NameValueCollection col )
		{
			if (_d == null || _d.Length ==0 || col == null) return;
			DataTable dt = new DataTable() ;
			SqlDataAdapter da = null;
			try
			{
				da = new SqlDataAdapter("dbo.sp_СостояниеДокумента", Kesco.Lib.Web.Config.Settings.DS_document) ;
				da.SelectCommand.CommandType = CommandType.StoredProcedure;
				da.SelectCommand.Parameters.Add("@КодДокумента", _d);
				da.Fill(dt);

				for(int i = 0; i < dt.Rows.Count; i++)
				{
					if (col == null) col = new NameValueCollection();
					if (col.Get(dt.Rows[i][0].ToString()) != null) continue;
					col.Add(dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString());
				}
					
			}
			catch(System.Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException("Ошибка при получении состояния документа", ex, da.SelectCommand);
			}
		}


		public static string GetTRWeselLastNote( string _id, string _docType, int idDoc, DateTime date )
		{
			string sql = string.Format( @"
SELECT TOP 1 (CASE WHEN КодТУзла1={0} THEN Text100_1 ELSE Text100_2 END) Note FROM vwДокументыДокументыДанные (nolock)
WHERE КодТипаДокумента={1} AND {0} IN (КодТУзла1,КодТУзла2) " + ( ( idDoc > 0 ) ? " AND КодДокумента!=" + idDoc : "" ) + @"
AND ДатаДокумента <='" + date.ToString( "yyyyMMdd" ) + @"'
ORDER BY ДатаДокумента DESC
", _id, _docType );
			string ret = Env.Docs.ExecuteScalar( sql );
			return ret == null ? "" : ret;
		}

		public static string GetRWNaklIdByNumber( string _number)
		{
			string sql = string.Format( @"
SELECT TOP 1 КодДокумента FROM vwДокументы (nolock) WHERE КодТипаДокумента={1} AND НомерДокумента={0}", Entity.GetSqlLiteral(_number), Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya);
			string ret = Env.Docs.ExecuteScalar( sql );
			return ret == null ? "" : ret;
		}


		public virtual bool ExistsLinkedDocs( string DocType )
		{
			string SQL = "if exists({0}) select 1 else select 0";

			string SQLLinks = @"	SELECT vwСвязиДокументов.КодДокументаВытекающего
							FROM vwСвязиДокументов (nolock)
							INNER JOIN vwДокументы result (nolock) ON vwСвязиДокументов.КодДокументаВытекающего = result.КодДокумента
							WHERE (result.КодТипаДокумента={0})  AND (vwСвязиДокументов.КодДокументаОснования = @КодДокумента)";

			SQLLinks = String.Format( SQLLinks, DocType );
			SQL = String.Format( SQL, SQLLinks );

			bool rez = false;
			SqlConnection conn = new SqlConnection();
			SqlCommand cm = new SqlCommand( SQL, conn );
			cm.Parameters.Add( "@КодДокумента", this.ID );
			try
			{
				conn.ConnectionString = Env.Docs.ConnectionString;
				cm.Connection = conn;
				conn.Open();
				object x = cm.ExecuteScalar();
				if( x != null )
					rez = x.ToString().Equals( "1" );
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				conn.Close();
				conn.Dispose();
			}
			return rez;
		}


		public static Doc CreateConcrete( string id )
		{
			Doc doc = new Doc( id );

			string _docType = doc._Type;

			while( _docType.Length > 0 )
			{
				if( docTypeMapping.Contains( _docType ) )
				{
					Type t = (Type) docTypeMapping[ _docType ];
					return (Doc) Activator.CreateInstance( t, new object[] {id} );
				}

				Kesco.Lib.Web.DocTypes.DocType docType = new Kesco.Lib.Web.DocTypes.DocType( _docType );
				_docType = docType._Parent;
			}

			return doc;
		}


		public virtual Doc[] GetLinkedDocs( string docType, string fId )
		{
			if( docType.Length == 0 ) return null;
			Doc[] rez = null;
			string SQLLinks = @"
SELECT КодДокументаВытекающего FROM
(
	SELECT DISTINCT vwСвязиДокументов.КодДокументаВытекающего,result.ДатаДокумента,result.НомерДокумента
	FROM vwСвязиДокументов (nolock)
		INNER JOIN vwДокументы result (nolock) ON vwСвязиДокументов.КодДокументаВытекающего = result.КодДокумента
	WHERE (result.КодТипаДокумента={0}) AND (vwСвязиДокументов.КодДокументаОснования = @КодДокумента AND vwСвязиДокументов.КодПоляДокумента={1})
) x ORDER BY ДатаДокумента,НомерДокумента";

			DataTable dt = new DataTable( "dt" );
			SqlCommand cmd = new SqlCommand( String.Format( SQLLinks, docType, fId ) );
			cmd.Parameters.Add( "@КодДокумента", this.ID );
			Env.Docs.Find( cmd, dt );

			rez = new Doc[dt.Rows.Count];
			int i = 0;
			foreach( DataRow r in dt.Rows )
			{
				rez[ i ] = CreateConcrete( r[ 0 ].ToString() );
				i++;
			}

			return rez;
		}


		public virtual Doc[] GetLinkedDocs( string docType )
		{
			if( docType.Length == 0 ) return null;
			Doc[] rez = null;
			string SQLLinks = @"
SELECT КодДокументаВытекающего FROM
(
	SELECT DISTINCT vwСвязиДокументов.КодДокументаВытекающего,result.ДатаДокумента,result.НомерДокумента
	FROM vwСвязиДокументов (nolock)
		INNER JOIN vwДокументы result (nolock) ON vwСвязиДокументов.КодДокументаВытекающего = result.КодДокумента
	WHERE (result.КодТипаДокумента={0}) AND (vwСвязиДокументов.КодДокументаОснования = @КодДокумента)
) x ORDER BY ДатаДокумента,НомерДокумента ";

			DataTable dt = new DataTable( "dt" );
			SqlCommand cmd = new SqlCommand( String.Format( SQLLinks, docType ) );
			cmd.Parameters.Add( "@КодДокумента", this.ID );
			Env.Docs.Find( cmd, dt );

			rez = new Doc[dt.Rows.Count];
			int i = 0;
			foreach( DataRow r in dt.Rows )
			{
				rez[ i ] = CreateConcrete( r[ 0 ].ToString() );
				i++;
			}

			return rez;
		}


		public virtual Doc[] GetLinkedDocs( string docType, bool WithChildren )
		{
			if( docType.Length == 0 ) return null;
			if( !WithChildren ) return GetLinkedDocs( docType );

			Doc[] rez = null;

			string SQL = @"
SELECT vwСвязиДокументов.КодДокументаВытекающего
FROM vwСвязиДокументов (nolock)
	INNER JOIN vwДокументы result (nolock) ON vwСвязиДокументов.КодДокументаВытекающего = result.КодДокумента
	INNER JOIN ТипыДокументов td ON td.КодТипаДокумента = result.КодТипаДокумента
WHERE (EXISTS (SELECT * FROM ТипыДокументов WHERE КодТипаДокумента=" + docType + @"
		AND ТипыДокументов.L<=td.L AND ТипыДокументов.R>=td.R))
	AND (vwСвязиДокументов.КодДокументаОснования = " + this.ID + @")
ORDER BY result.ДатаДокумента";

			DataTable dt = new DataTable( "dt" );
			Env.Docs.Find( SQL, dt );

			rez = new Doc[dt.Rows.Count];
			int i = 0;
			foreach( DataRow r in dt.Rows )
			{
				rez[ i ] = new Doc( r[ 0 ].ToString() );
				i++;
			}

			return rez;
		}


		public virtual StringCollection GetBaseDocs( string docType, bool WithChildren )
		{
			StringCollection rez = new StringCollection();

			if( docType.Length != 0 )
			{
				if( !WithChildren )
				{
					foreach( Doc doc in GetLinkedDocs( docType ) ) rez.Add( doc._ID );
				}
				else
				{
					string SQL = string.Format( @"
SELECT vwСвязиДокументов.КодДокументаОснования
FROM vwСвязиДокументов (nolock)
	INNER JOIN vwДокументы result (nolock) ON vwСвязиДокументов.КодДокументаОснования = result.КодДокумента
	INNER JOIN ТипыДокументов td ON td.КодТипаДокумента = result.КодТипаДокумента
WHERE (EXISTS ( SELECT * FROM ТипыДокументов
				WHERE КодТипаДокумента={0} AND ТипыДокументов.L<=td.L AND ТипыДокументов.R>=td.R))
	AND (vwСвязиДокументов.КодДокументаВытекающего = {1})
ORDER BY result.ДатаДокумента", docType, ID );

					DataTable dt = new DataTable( "dt" );
					Env.Docs.Find( SQL, dt );
					foreach( DataRow r in dt.Rows ) rez.Add( r[ 0 ].ToString() );
				}
			}

			return rez;
		}


        /// <summary>
        /// Функция сохранения описания документа 
        /// </summary>
        public void SaveDescription()
        {
            SqlConnection conn = new SqlConnection(Env.Docs.ConnectionString);
            SqlCommand cmd = new SqlCommand("UPDATE vwДокументы SET Описание = @Описание WHERE КодДокумента = @id", conn);
            cmd.Parameters.Add("@Описание", this.Description);
            cmd.Parameters.Add("@id", this.ID);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }

        }

        #region HTML

        /*
		 * класс является базовым для классов, описывающих параметры рендеринга
		 * HTML документов.
		 *
		 * т.е. документу для которого требутеся параметризированный рендеринг HTML
		 * сопоставляется класс наследующий от HTMLRendererParameters, например
		 *
		 * Invoice - InvoiceHTMLRendererParameters
		 *
		 * В этом классе описываются параметры рендеринга, их сериализация - десериализация
		 * функция рендеринга меню (которое будет появляться при нажатии кнопку "сформировать" в окне HTML редактора)
		 * функция обработки комманд от формы HTML редактора
		 */


        public class HTMLRendererParameters
		{
			protected Page page;


			public virtual void ProcessClientCommand( string name )
			{
				//page.ElCmd.GetAttribute("arg1") - первый аргумент после имени команды
			}


			public virtual void Serialize( XmlElement elState )
			{
			}


			public virtual void Deserialize( XmlElement elState )
			{
			}


			public void Render( TextWriter w ) //функция рендеринга меню
			{
				w.Write( "<div id=\"HTMLRendererParameters\">" );
				RenderContent( w );
				w.Write( "</div>" );
			}


			protected virtual void RenderContent( TextWriter w )
			{
				w.Write( "<table>" );

				w.Write( "<tr><td>" );
				w.Write( "Меню" );
				w.Write( "</td></tr>" );

				w.Write( "</table>" );
			}


			protected void Refresh()
			{
				page.Refresh( "HTMLRendererParameters", new RenderDelegate( RenderContent ) );
			}


			public HTMLRendererParameters( Page page )
			{
				this.page = page;
			}
		}


		public virtual string _HTMLText
		{
			get { return _TextDoc; }
			set { _TextDoc = value; }
		}

		/// <summary>
		/// задание параметров текста для генерации ПФ
		/// </summary>
		public virtual void InitializeHTMLRendererParameters( ref HTMLRendererParameters p, Page page )
		{
		}


		/// <summary>
		/// генерация текста в соответствии с переданными параметрами
		/// </summary>
		public virtual void RenderHTML( TextWriter w, HTMLRendererParameters p )
		{
		}

		/// <summary>
		/// Обновление существующего текста
		/// </summary>
		public virtual void UpdateHTML(bool clearBlueFields)
		{
			StringWriter w = new StringWriter() ;
			UpdateHTML(w, false, clearBlueFields);
		}


		public virtual void UpdateHTML(TextWriter w, bool streamText, bool clearBlueFields)
		{
		}


		/// <summary>
		/// Определение шаблонов для наиболее подходящей степени детализации:
		/// 1. Для типа, пары лиц (лицо + контрагент);
		/// 2. Для типа, лица1;
		/// 3. По-умолчанию для данного типа документа.
		/// </summary>
		/// <returns>коллекция идентификаторов подходящих шаблонов печатных форм</returns>
		public StringDictionary GetPrintTemplates()
		{
			DataTable dt=new DataTable();
			// Запрос на получение лиц и доступных им шаблонов
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(
				String.Format( @"
SELECT КодЛица, КодКонтрагента, КодШаблонаПечатнойФормы, НазваниеШаблона, НазваниеШаблонаЛат
FROM vwШаблоныПечатныхФорм
WHERE КодТипаДокумента = {0}
	AND ( КодЛица IS NULL {1})
	AND ( КодКонтрагента IS NULL {2})
	AND От <= {3} AND {3} <= До
ORDER BY IsNull(КодЛица, 0) DESC, IsNull(КодКонтрагента, 0) DESC, КодШаблонаПечатнойФормы",
				_Type,
				( _Person1.Length > 0 ? "OR КодЛица=" + _Person1 : "" ),
				( _Person2.Length > 0 ? "OR КодКонтрагента=" + _Person2 : "" ),
				Entity.GetSqlLiteral( _Date.Length > 0 ? Date : DateTime.Today )
				), dt );

			StringDictionary items = new StringDictionary();
			string person = "", contactor = "";
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				// Для первого подходящего шаблона определяем условия (лиц), для которых шаблон подошел
				if( i == 0 )
				{
					person = dt.Rows[ i ][ "КодЛица" ].ToString();
					contactor = dt.Rows[ i ][ "КодКонтрагента" ].ToString();
				}
				// если лица изменились - прекращаем получение шаблонов
				else if( person != dt.Rows[ i ][ "КодЛица" ].ToString() || contactor != dt.Rows[ i ][ "КодКонтрагента" ].ToString() )
					break;

				if( !items.ContainsKey( dt.Rows[ i ][ "КодШаблонаПечатнойФормы" ].ToString() ) )
				{
					if( this.IsRusLocal )
						items.Add( dt.Rows[ i ][ "КодШаблонаПечатнойФормы" ].ToString(), dt.Rows[ i ][ "НазваниеШаблона" ].ToString() );
					else
						items.Add( dt.Rows[ i ][ "КодШаблонаПечатнойФормы" ].ToString(), dt.Rows[ i ][ "НазваниеШаблонаЛат" ].ToString() );
				}
			}

			return items;
		}

		public bool IsRusLocal
		{
			get
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

				if( p._CurrentEmployee.Length > 0 && !p.CurrentEmployee.Unavailable )
				{
					if( p.CurrentEmployee._Language.Equals( "ru" ) )
						return true;
					else
						return false;
				}

				return true;
			}
		}

		/// <summary>
		/// Получение кода шаблона ПФ по последнему документу между 2 этими лицами
		/// </summary>
		/// <returns>код шаблона ПФ или пустая строка, если не нашлось такого документа</returns>
		public string GetPrintTemplateId()
		{
			DataTable dt = new DataTable();

			Env.Docs.Find( @"
SELECT TOP 1 Int6
FROM vwДокументыДокументыДанные (nolock)
WHERE Int6 IS NOT NULL
	AND КодТипаДокумента=" + ( _Type.Length == 0 ? "-1" : _Type ) + @" AND КодДокумента IS NOT NULL
	AND КодЛица1 = " + ( _Person1.Length == 0 ? "-1" : _Person1 ) + @"
	AND КодЛица2 = " + ( _Person2.Length == 0 ? "-1" : _Person2 ) + @"
ORDER BY Изменено DESC"
//OPTION (MAXDOP 1)"
                 , dt );
			return dt.Rows.Count == 1 ? dt.Rows[0][0].ToString() : "";
		}

		#endregion

		#region Методы док-тов реализации, связанные с отправками

		public static void ClearDeliveryTemporary( string guid )
		{
			SqlConnection conn = new SqlConnection( Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString );
			SqlCommand cmd = new SqlCommand( "DELETE FROM ОтправкаВагоновВыгрузка WHERE guid=@guid", conn );
			cmd.Parameters.Add( "@guid", guid );

			try
			{
				conn.Open();
				cmd.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw ex;
			}
			finally
			{
				if( conn.State == ConnectionState.Open ) conn.Close();
			}
		}


		/// <summary>
		/// Запрос получения ГО, ГП, пунктов отправления/назначения через выгружаемые отправки
		/// </summary>
		protected string DeliveryFieldsRequest = @"
IF object_id('tempdb..#СвойстваУчастка') IS NOT NULL DROP TABLE #СвойстваУчастка

CREATE TABLE #СвойстваУчастка (
	НомерДокумента nvarchar(50),
	КодДокумента int,
	КодГО int,
	УзелОтправления int,
	ОтметкиГО nvarchar(100),
	РеквизитыГО nvarchar(300),
	КодГП int,
	УзелНазначения int,
	ОтметкиГП nvarchar(100),
	РеквизитыГП nvarchar(300)
)

INSERT #СвойстваУчастка( НомерДокумента )
SELECT vwОтправкаВагоновУчастки.НомерДокумента
FROM ОтправкаВагоновВыгрузка (nolock)
	INNER JOIN vwОтправкаВагоновУчастки ON vwОтправкаВагоновУчастки.КодУчасткаОтправкиВагона = ОтправкаВагоновВыгрузка.КодОтправкиВагонаУчасток
WHERE guid = @gd

UPDATE #СвойстваУчастка SET КодДокумента = vwДокументы.КодДокумента
FROM #СвойстваУчастка
	INNER JOIN vwДокументы (nolock) ON КодТипаДокумента = 2144 AND vwДокументы.НомерДокумента = #СвойстваУчастка.НомерДокумента

-- Если существуют отправки, по которым были найдены ЖД накладные, ищем данные в Э.Ф.
IF EXISTS( SELECT * FROM #СвойстваУчастка WHERE КодДокумента IS NOT NULL )
BEGIN
	UPDATE #СвойстваУчастка SET
		КодГО = vwДокументыДанные.КодЛица3,
		УзелОтправления = vwДокументыДанные.КодТУзла1,
		ОтметкиГО = vwДокументыДанные.Text100_1,
		РеквизитыГО = vwДокументыДанные.Text300_1,
		КодГП = vwДокументыДанные.КодЛица4,
		УзелНазначения = vwДокументыДанные.КодТУзла2,
		ОтметкиГП = vwДокументыДанные.Text100_2,
		РеквизитыГП = vwДокументыДанные.Text300_2
	FROM #СвойстваУчастка
		INNER JOIN vwДокументыДанные (nolock) ON vwДокументыДанные.КодДокумента = #СвойстваУчастка.КодДокумента
END

SELECT DISTINCT КодГО, УзелОтправления, ОтметкиГО, РеквизитыГО, КодГП, УзелНазначения, ОтметкиГП, РеквизитыГП FROM #СвойстваУчастка

IF object_id('tempdb..#СвойстваУчастка') IS NOT NULL DROP TABLE #СвойстваУчастка";


		/// <summary>
		/// Заполнение свойств документа реализации по переданным через временную таблицу отправкам.
		/// Заполняются ГО, ГП, их реквизиты и отметки, а также узлы отправления/назначения.
		/// </summary>
		/// <param name="guid">GUID, используемый при выгрузке отправок</param>
		/// <param name="values">коллекция с полученными значениями свойств документа</param>
		protected void GetGPersonsByGUID( string guid, ref StringDictionary values )
		{
			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand( DeliveryFieldsRequest );
			cmd.Parameters.Add( "@gd", guid );
			Env.Docs.Find( cmd, dt );

			/*	Поля заполняются только в том случае, если по всем выбранным отправкам реквизиты имеют одно и то же значение
				(либо пустую строку, которая может отличаться, если ЭФ документа не создано)

				Проверка подставляемого значения выполняется по следующему алгоритму:
					1. Значения инициализируются значениями из первой строки
					2. Для каждой последующей строки смотрим, что значение не отличается от уже сохраненного.
						Отличие допускается только в случае, если строка пустая (уже сохраненная или проверяемая).
					3. Если уже сохраненное значение было пустой строкой- обновляем значение.
			*/

			StringCollection columns = new StringCollection();
			columns.Add( "кодго" );
			columns.Add( "узелотправления" );
			columns.Add( "отметкиго" );
			columns.Add( "реквизитыго" );
			columns.Add( "кодгп" );
			columns.Add( "узелназначения" );
			columns.Add( "отметкигп" );
			columns.Add( "реквизитыгп" );

			if( values == null ) values = new StringDictionary();

			foreach( string column in columns )
				values.Add( column, null );

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				DataRow row = dt.Rows[ i ];

				foreach( string column in columns )
					if( i == 0 )
						values[ column ] = row[ column ].ToString();
					else if( values[ column ] != null && values[ column ] != row[ column ].ToString() )
					{
						if( values[ column ] == "" ) values[ column ] = row[ column ].ToString();
						else if( row[ column ].ToString() != "" ) values[ column ] = null;
					}
			}
		}


		/// <summary>
		/// Получение свойств документа реализации по переданным через временную таблицу отправкам.
		/// Переданный словарь заполняется парами "кодго|кодгп" - все Ids ГО, ГП, а также транспортные узлы.
		/// </summary>
		/// <param name="guid">GUID, используемый при выгрузке отправок</param>
		/// <param name="values">коллекция с кодами всех ГО и ГП, ТУ, связанным с выгружаемыми отправками</param>
		public void GetAllGPersonsByGUID( string guid, ref StringDictionary values )
		{
			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand( DeliveryFieldsRequest );
			cmd.Parameters.Add( "@gd", guid );
			Env.Docs.Find( cmd, dt );

			FillGPersonsDictionary( dt, ref values );
		}


		/// <summary>
		/// Получение свойств документа реализации по выntrf ЖД реестрам.
		/// Переданный словарь заполняется парами "кодго|кодгп" - все Ids ГО, ГП, а также транспортные узлы.
		/// </summary>
		/// <param name="rwrIds">идентификаторы реестров</param>
		/// <param name="values">коллекция с кодами всех ГО и ГП, ТУ, связанных с реестром</param>
		public void GetAllGPersonsByRWReestrs( string rwrIds, ref StringDictionary values )
		{
			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand( String.Format( @"
SELECT DISTINCT КодЛица3 as КодГО, КодТУзла1 as УзелОтправления, Text100_1 as ОтметкиГО, Text300_1 as РеквизитыГО,
	КодЛица4 as КодГП, КодТУзла2 as УзелНазначения, Text100_2 as ОтметкиГП, Text300_2 as РеквизитыГП
FROM vwДокументыДанные (nolock)
WHERE КодДокумента IN ( {0} )", rwrIds) );
			Env.Docs.Find( cmd, dt );

			FillGPersonsDictionary( dt, ref values );
		}


		protected void FillGPersonsDictionary( DataTable dt, ref StringDictionary values )
		{
			StringCollection GOs = new StringCollection();
			StringCollection GPs = new StringCollection();
			StringCollection GOWesels = new StringCollection();
			StringCollection GPWesels = new StringCollection();
			string GONotes = "", GPNotes = "", GOData = "", GPData = "";

			foreach( DataRow row in dt.Rows )
			{
				if( row["кодго"].ToString() != "" && !GOs.Contains( row["кодго"].ToString() ) ) GOs.Add( row["кодго"].ToString() );
				if( row["кодгп"].ToString() != "" && !GPs.Contains( row["кодгп"].ToString() ) ) GPs.Add( row["кодгп"].ToString() );

				if( row["узелотправления"].ToString() != "" && !GOWesels.Contains( row["узелотправления"].ToString() ) ) GOWesels.Add( row["узелотправления"].ToString() );
				if( row["узелназначения"].ToString() != "" && !GPWesels.Contains( row["узелназначения"].ToString() ) ) GPWesels.Add( row["узелназначения"].ToString() );

				if( GONotes == "" && row["отметкиго"].ToString() != "" ) GONotes = row["отметкиго"].ToString();
				if( GPNotes == "" && row["отметкигп"].ToString() != "" ) GPNotes = row["отметкигп"].ToString();

				if( GOData == "" && row["реквизитыго"].ToString() != "" ) GOData = row["реквизитыго"].ToString();
				if( GPData == "" && row["реквизитыгп"].ToString() != "" ) GPData = row["реквизитыгп"].ToString();
			}

			if( values == null ) values = new StringDictionary();
			values.Add( "кодго", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( GOs ) );
			values.Add( "кодгп", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( GPs ) );

			values.Add( "узелотправления", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( GOWesels ) );
			values.Add( "узелназначения", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( GPWesels ) );

			values.Add( "отметкиго", GONotes );
			values.Add( "отметкигп", GPNotes );

			values.Add( "реквизитыго", GOData );
			values.Add( "реквизитыгп", GPData );
		}

		#endregion
	}
}