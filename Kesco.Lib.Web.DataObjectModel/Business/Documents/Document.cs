using System;
using System.Text.RegularExpressions;
using System.Data;
using System.Xml;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using Kesco.Lib.Web.DataObjectModel.Business;
using Kesco.Lib.Web.DataObjectModel.Business.Persons;


namespace Kesco.Lib.Web.DataObjectModel.Business.Documents
{
	public enum DocumentStates
	{
		New,
		NoEForm,
		EForm,
		Signed,
		Finished
	}


	public class Document : BaseEE
	{
		private const string context_key = "DocumentKey"; //ключ по которому надо доставать документ из контекста


		private const string type_field = "КодТипаДокумента";
		protected string typeField = type_field;
		private const string number_field = "НомерДокумента";
		private const string date_field = "ДатаДокумента";
		private const string description_field = "Описание";
		private const string mainImage_field = "КодИзображенияДокументаОсновного";
		private const string dataEditor_field = "Изменил1";
		private const string dataEdited_field = "Изменено1";
		private const string number_createProc = "Документы.dbo.sp_СозданиеНомераДокумента";

		/// <summary>
		/// тип документа (всегда есть)
		/// </summary>
		private DocumentType type;

		/// <summary>
		/// дата документа
		/// </summary>
		private DateTime date;
		private DateTime dateOriginal;
		/// <summary>
		/// номер документа
		/// </summary>
		private string number;
		private string numberOriginal;
		/// <summary>
		/// описание документа
		/// </summary>
		private string description;
		/// <summary>
		/// основное изображение
		/// </summary>
		private DocumentImage mainImage;

		private PersonCollection persons;

		private Person currentPerson;

		#region ACCESSORS

		public override bool IsNew
		{
			get
			{
				return Editor == null; // исправить
			}
		}


		/// <summary>
		/// тип документа
		/// </summary>
		public DocumentType Type
		{
			get
			{
				if( type == null ) LoadIfDelayed();
				return type;
			}
		}


		/// <summary>
		/// номер документа
		/// </summary>
		public string Number
		{
			get
			{
				LoadIfDelayed();
				return number;
			}
			set { number = value; }
		}

		/// <summary>
		/// оригинальный номер документа
		/// </summary>
		public string NumberOriginal
		{
			get
			{
				LoadIfDelayed();
				return numberOriginal;
			}
		}

		/// <summary>
		/// дата документа
		/// </summary>
		public DateTime Date
		{
			get
			{
				LoadIfDelayed();
				return date;
			}
			set
			{
				if( date == value ) return;
				date = value;
				ClearCache();
			}
		}

		/// <summary>
		/// оригинальная дата документа
		/// </summary>
		public DateTime DateOriginal
		{
			get
			{
				LoadIfDelayed();
				return dateOriginal;
			}
		}


		public override DateTime CurrentDate
		{
			get { return Date == DateTime.MinValue ? DateTime.Now : Date; }
		}

		public Person CurrentPerson
		{
			get { return currentPerson; }
			set { currentPerson = value; }

		}

		/// <summary>
		/// описание документа
		/// </summary>
		public string Description
		{
			get
			{
				LoadIfDelayed();
				return description;
			}
			set { description = value; }
		}

		public DocumentImage MainImage
		{
			get
			{
				LoadIfDelayed();
				return mainImage;
			}
			set
			{
				if( mainImage == value ) return;
				mainImage = value;
			}
		}


		public PersonCollection Persons
		{
			get
			{
				if( persons == null )
				{
					persons = new PersonCollection();

					SqlDataAdapter da = null;
					DataTable dt = new DataTable();
					try
					{
						da = new SqlDataAdapter( "SELECT КодЛица FROM Документы.dbo.vwЛицаДокументов WHERE КодДокумента=" + this.ID + " ORDER BY Положение", connectionString );
						da.Fill( dt );
						for( int i = 0; i < dt.Rows.Count; i++ )
							persons.Add( new Person( (int) dt.Rows[ i ][ 0 ] ) );
					}
					catch( Exception ex )
					{
						throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
					}
				}
				return persons;
			}
		}

		#endregion

		#region LABELS

		public string MainImageID
		{
			get { return MainImage == null ? "" : MainImage.ID.ToString(); }
		}


		public string DocTypeName
		{
			get { return Type.Name; }
		}

		/// <summary>
		/// полное имя документа
		/// для существующего - [тип] №[номер] от [дата]
		/// для нового - [тип] (новый)
		/// </summary>
		public string FullName
		{
			get
			{
				if( ID > 0 )
					return Type.Name +
						( Number.Length > 0 ? " №" + Number : "" ) +
						( Date == DateTime.MinValue ? "" : " от " + Date.ToString( "dd.MM.yyyy" ) );
				else
					return Type.Name + " (новый документ)";
			}
		}

		public string DateText
		{
			get { return Date == DateTime.MinValue ? "" : Date.ToString( "dd.MM.yyyy" ); }

		}

		public string DateOriginalText
		{
			get { return DateOriginal == DateTime.MinValue ? "" : DateOriginal.ToString( "dd.MM.yyyy" ); }

		}

		public string DateString
		{
			get { return Date == DateTime.MinValue ? "" : Date.ToString( "\\\"dd\\\" MMMM yyyy г." ); }
		}

		#endregion

		public string GetLink( string text )
		{
			if( ID == 0 ) return text;
			return "<A href=\"javascript:docView_show(" + ID + ");\">" + text + "</A>";
		}


		public static Document CreateInContext( System.Type type, System.Web.HttpContext context )
		{
			string id = context.Request.QueryString[ "id" ];
			//string typeID = context.Request.QueryString["type"];
			if( context.Items.Contains( context_key ) ) return (Document) context.Items[ context_key ];

			object[] args = ( id != null && Regex.IsMatch( id, "\\d+" ) ) ?
				new object[] {int.Parse( id )} :
				new object[] {};

			Document doc = (Document) Activator.CreateInstance( type, args );
			context.Items[ context_key ] = doc;
			if( doc.IsUnavailable ) throw new Exception( "Документ с кодом " + doc.ID + " несуществует или недоступен." );
			return doc;
		}


		public static Document Create( int id, bool throwOnError )
		{
			SqlDataAdapter da = null;
			try
			{
				DataTable dt = new DataTable();
				da = new SqlDataAdapter( "SELECT КодТипаДокумента FROM vwДокументы WHERE КодДокумента=" + id, Kesco.Lib.Web.Config.Settings.DS_document );

				da.Fill( dt );

				if( dt.Rows.Count != 1 ) throw new Exception( "Объект с кодом " + id + " не найден" );

				object[] args = new object[] {id};
				DocumentType t = new DocumentType( (int) dt.Rows[ 0 ][ 0 ] );

				Document doc = (Document) Activator.CreateInstance( t.Type, args );
				return doc;
			}
			catch( Exception ex )
			{
				if( throwOnError ) throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
				else return null;
			}
		}


		/*

		public void SetSign()
		{
			SetSign(Employee.Current);
		}
		public void SetSign(Employee empl)
		{
			Sign sign = new Sign(this,empl,0);
			signs=null;
		}
		public void Unsign()
		{
			Sign sign = (Sign)this.Signs[this.Signs.Count-1];
			if (sign.IsFinal) return;
			sign.Delete();
			signs=null;
		}
		public void Finish()
		{
			Sign sign = new Sign(this,Employee.Current,1);
			signs=null;
		}
		*/


		public virtual string GetSignMessageText()
		{
			return "Подписано";

		}


		public virtual string GetNewNumber()
		{
			return Document.GetNewNumber( Type.ID, SqlDateTime.Null, null, null );
		}


		protected static string GetNewNumber( int typeid, SqlDateTime date, Persons.Person person1, Persons.Person person2 )
		{
			SqlCommand cm = new SqlCommand( number_createProc );
			cm.CommandType = CommandType.StoredProcedure;
			cm.Parameters.Add( "@RETURN_VALUE", SqlDbType.Int, 4 );
			cm.Parameters[ "@RETURN_VALUE" ].Direction = ParameterDirection.ReturnValue;
			cm.Parameters.Add( "@КодТипаДокумента", new SqlInt32( typeid ) );
			cm.Parameters.Add( "@ДатаДокумента", date );
			cm.Parameters.Add( "@КодЛица1", person1 == null ? SqlInt32.Null : new SqlInt32( person1.ID ) );
			cm.Parameters.Add( "@КодЛица2", person2 == null ? SqlInt32.Null : new SqlInt32( person2.ID ) );

			cm.Connection = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document );
			try
			{
				cm.Connection.Open();
				cm.ExecuteNonQuery();
				if( cm.Parameters[ "@RETURN_VALUE" ].Value == null || cm.Parameters[ "@RETURN_VALUE" ].Value.Equals( DBNull.Value ) ) throw new Exception( "Не удалось сгенерировать номер для документа" );
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				cm.Connection.Close();
			}

			return cm.Parameters[ "@RETURN_VALUE" ].Value.ToString();
		}

		#region Constructors

		//Конструктор для существующего документа
		public Document( int id ) : base( id )
		{
			connectionString = Kesco.Lib.Web.Config.Settings.DS_document;
		}


		//конструктор для нового документа
		public Document( DocumentType type ) : base()
		{
			this.type = type;
			connectionString = Kesco.Lib.Web.Config.Settings.DS_document;
			//другие параметры по умолчанию
		}


		protected override void Init()
		{
			base.Init();
			dateOriginal = DateTime.MinValue;
			numberOriginal = "";
		}

		#endregion

		#region XML

		public override void LoadFromXmlElement( XmlElement el )
		{
			base.LoadFromXmlElement( el );

			string atr;

			atr = el.GetAttribute( "TypeID" );
			this.type = new DocumentType( int.Parse( atr ) );

			atr = el.GetAttribute( "Date" );
			this.date = atr.Length > 0 ? DateTime.Parse( atr ) : DateTime.MinValue;

			atr = el.GetAttribute( "DateOriginal" );
			this.dateOriginal = atr.Length > 0 ? DateTime.Parse( atr ) : DateTime.MinValue;

			atr = el.GetAttribute( "Number" );
			this.number = atr;

			atr = el.GetAttribute( "NumberOriginal" );
			this.numberOriginal = atr;

			atr = el.GetAttribute( "Description" );
			this.description = atr;

			atr = el.GetAttribute( "CurrentPerson" );
			this.currentPerson = atr.Length > 0 ? new Person( int.Parse( atr ) ) : null;

		}


		public override void SaveToXmlElement( XmlElement el )
		{
			base.SaveToXmlElement( el );

			if( SetAttribute( el, "TypeID", Type.ID.ToString() ) ) el.SetAttribute( "TypeName", Type.Name );
			else SetAttributeFromCache( el, "TypeName" );

			el.SetAttribute( "Number", Number );
			el.SetAttribute( "NumberOriginal", NumberOriginal );

			el.SetAttribute( "Date", DateText );
			el.SetAttribute( "DateOriginal", DateOriginalText );

			el.SetAttribute( "Description", Description );
			el.SetAttribute( "FullName", FullName );

		}

		#endregion

		#region DataBase

		//описание полей

		protected override string FillFrom_Table
		{
			get { return "Документы.dbo.vwДокументы" + " T0 LEFT OUTER JOIN " + "Документы.dbo.vwДокументыДанные" + " T1 ON T0." + ID_Field + "=T1." + ID_Field; }
		}

		protected override string ID_Field
		{
			get { return "КодДокумента"; }
		}

		protected override string Edited_Field
		{
			get { return dataEdited_field; }
		}

		protected override string Editor_Field
		{
			get { return dataEditor_field; }
		}


		public virtual void Save( bool ignoreWarnings )
		{
			DB_Save( ignoreWarnings );
		}


		public override void DB_Insert( SqlTransaction tran )
		{
			SqlCommand cm = new SqlCommand();
			cm.Connection = tran.Connection;
			cm.Transaction = tran;

			SaveToSqlParameters( null, cm.Parameters );
			cm.CommandText = "sp_ДокументыДанные_Ins";
			cm.CommandType = CommandType.StoredProcedure;

			try
			{
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}

			//TODO: разобраться с видимостью id
			this.id = int.Parse( cm.Parameters[ "@" + ID_Field ].Value.ToString() );
		}


		public override void DB_Update( Base original, SqlTransaction tran )
		{
			SqlCommand cm = new SqlCommand();
			cm.Connection = tran.Connection;
			cm.Transaction = tran;

			SaveToSqlParameters( original, cm.Parameters );

			string u0 = "";
			string u1 = "";
			SqlParameter p;
			for( int i = 0; i < cm.Parameters.Count; i++ )
			{
				p = cm.Parameters[ i ];
				if( p.ParameterName.Equals( "@" + ID_Field ) ) continue;

				if( p.SourceColumn.Equals( "0" ) )
					u0 += ( u0.Length > 0 ? "," : "" ) + p.ParameterName.Substring( 1 ) + "=" + p.ParameterName;
				else
					u1 += ( u1.Length > 0 ? "," : "" ) + p.ParameterName.Substring( 1 ) + "=" + p.ParameterName;
			}

			if( u0.Length == 0 && u1.Length == 0 ) return;

			string sql = @"BEGIN TRAN
" + ( u0.Length == 0 ? "" : @"
UPDATE vwДокументы SET
	" + u0 + @"
WHERE КодДокумента = @КодДокумента" ) + @"

" + ( u1.Length == 0 ? "" : @"
UPDATE vwДокументыДанные SET
" + u1 + @"
WHERE КодДокумента = @КодДокумента" ) + @"
COMMIT TRAN";

			cm.CommandText = sql;

			try
			{
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
		}


		public override void DB_Delete( SqlTransaction tran )
		{
			throw new Exception( "Удаление документов отсюда не работает" );
		}


		protected override void SaveToSqlParameters( Base original, SqlParameterCollection parameters )
		{
#if ! CLEAR
			base.SaveToSqlParameters( original, parameters );
			Document orig = (Document) original;

			ParametersFactory pf = new ParametersFactory( parameters, original != null );
			pf.SourceColumn = "0"; //записываем в vwДокументы

			//тип
			if( this.Type == null ) throw new Exception( "Необходимо указать тип документа!" );
			pf.Type = SqlDbType.Int;
			pf.ParameterName = "@" + type_field;
			pf.CurrentValue = Type.ID;
			if( pf.CheckChanges ) pf.OriginalValue = orig.Type.ID;
			pf.Add();

			//номер документа
			pf.Type = SqlDbType.VarChar;
			pf.ParameterName = "@" + number_field;
			pf.CurrentValue = Number;
			if( pf.CheckChanges ) pf.OriginalValue = orig.Number;
			pf.Add();

			//дата документа
			pf.Type = SqlDbType.DateTime;
			pf.ParameterName = "@" + date_field;
			pf.CurrentValue = Date;
			if( pf.CheckChanges ) pf.OriginalValue = orig.Date;
			pf.Add();

			//описание
			pf.Type = SqlDbType.VarChar;
			pf.ParameterName = "@" + description_field;
			pf.CurrentValue = Description;
			if( pf.CheckChanges ) pf.OriginalValue = orig.Description;
			pf.Add();
#endif
		}


		protected override void Load()
		{
			string query = string.Format( @"SELECT * FROM {0} T0
LEFT OUTER JOIN {1} T1 ON T0.{2}=T1.{2}
WHERE T0.{2}={3}", new object[] {"Документы.dbo.vwДокументы", "Документы.dbo.vwДокументыДанные", "КодДокумента", ID} );
			DataTable dt = new DataTable();

			SqlDataAdapter da = new SqlDataAdapter( query, connectionString );
			try
			{
				da.Fill( dt );
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}

			if( dt.Rows.Count == 1 ) Fill( dt.Rows[ 0 ] );
			else this.state = States.LoadFailed;
		}


		protected override void Fill( DataRow row )
		{
			base.Fill( row );
			type = new DocumentType( (int) row[ type_field ] );
			date = row.IsNull( date_field ) ? DateTime.MinValue : (DateTime) row[ date_field ];

			number = row.IsNull( number_field ) ? "" : (string) row[ number_field ];
			description = row.IsNull( description_field ) ? "" : (string) row[ description_field ];

			mainImage = row.IsNull( mainImage_field ) ? null : new DocumentImage( (int) row[ mainImage_field ] );
			dateOriginal = date;
			numberOriginal = number;
		}

		#endregion
	}

}