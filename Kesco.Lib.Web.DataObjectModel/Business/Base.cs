using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Text.RegularExpressions;
using System.Xml;


namespace Kesco.Lib.Web.DataObjectModel.Business
{
	public enum States
	{
		New,
		Loading,
		Loaded,
		LoadDelayed,
		LoadFailed,
		Deleted
	}


	public delegate void ChangedDelegate();


	public class BeforeChangeEventArgs : EventArgs
	{
		private string propertyName;
		private object oldValue;
		private object newValue;
		private bool cancel;

		#region ACCESSORS

		public string PropertyName
		{
			get { return propertyName; }
		}

		public object OldValue
		{
			get { return oldValue; }
		}

		public object NewValue
		{
			get { return newValue; }
		}

		public bool Cancel
		{
			get { return cancel; }
			set { cancel = value; }
		}

		#endregion

		public BeforeChangeEventArgs( string propertyName, object oldValue, object newValue )
		{
			this.cancel = false;
			this.propertyName = ( propertyName.Equals(String.Empty) ? "" : propertyName );
			this.oldValue = oldValue;
			this.newValue = newValue;
		}
	}


	public delegate void BeforeChangeEventHandler( object sender, BeforeChangeEventArgs e );


	public abstract class Base
	{
		//protected ObjectsPool pool = ObjectsPool.GetCurrent();

		/// <summary>
		/// xml элемент из которого был загружен данный объект
		/// </summary>
		private XmlElement elCache;
		protected string connectionString;
		protected int id;
		protected States state;
		private OperationLog log = new OperationLog();
		private FieldNotifications fldNtf = new FieldNotifications();

		#region Accessors

		public FieldNotifications FldNtf
		{
			get { return fldNtf; }
		}

		public virtual bool IsNew
		{
			get { return ID == 0; }
		}

		public int ID
		{
			get { return id; }
		}

		public bool IsUnavailable
		{
			get
			{
				LoadIfDelayed();
				return ( state == States.LoadFailed );
			}
		}

		/// <summary>
		/// дата актуальности объекта (например, для выбора карточки лица)
		/// </summary>
		public virtual DateTime CurrentDate
		{
			get { return DateTime.Now; }
		}

		public OperationLog Log
		{
			get { return log; }
		}

		#endregion

		#region Fields

		protected abstract string ID_Field { get; }
		protected abstract string FillFrom_Table { get; }

		#endregion

		public static bool operator ==( Base obj1, Base obj2 )
		{
			bool b = ( (object) obj1 == null && (object) obj2 == null ) || ( (object) obj1 != null && (object) obj2 != null && obj1.ID == obj2.ID );
			return b;
		}


		public static bool operator !=( Base obj1, Base obj2 )
		{
			return !( obj1 == obj2 );
		}


		public static int[] GetIDsDifferenceIntArray( string s0, string s1 )
		{
			string[] SArr = GetIDsDifference( s0, s1 ).Split( ',' );
			if( SArr.Length == 1 && SArr[ 0 ].Equals( "" ) ) return new int[0];
			int[] IArr = new int[SArr.Length];
			for( int i = 0; i < SArr.Length; i++ ) IArr[ i ] = int.Parse( SArr[ i ] );
			return IArr;
		}


		public static string GetIDsDifference( string s0, string s1 )
		{
			string ret = "";
			foreach( string x in s0.Split( ',' ) )
			{
				if( !Regex.IsMatch( x, "^[\\d]+$" ) ) continue;
				if( Regex.IsMatch( s1, "(^|,)" + x + "(,|$)" ) ) continue;
				ret += x + ",";
			}
			return Regex.Replace( ret, ",$", "" );
		}

		#region Constructors

		public Base()
		{
			this.id = 0;
			this.state = States.New;
			Init();
		}


		public Base( int id )
		{
			this.id = id;
			this.state = States.LoadDelayed;
			Init();
		}


		protected virtual void Init()
		{
			connectionString = Kesco.Lib.Web.Config.Settings.DS_document;
		}

		#endregion

		#region XML

		public virtual string RootElementName
		{
			get { return this.GetType().ToString(); }
		}


		public bool SetAttribute( XmlElement el, string name, string value )
		{
			el.SetAttribute( name, value );
			return elCache == null || !value.Equals( elCache.GetAttribute( name ) );
		}


		public void SetAttributeFromCache( XmlElement el, string name )
		{
			el.SetAttribute( name, elCache.GetAttribute( name ) );
		}


		public void ClearCache()
		{
			elCache = null;
		}


		public virtual void SaveToXmlElement( XmlElement el )
		{
			Log.SaveToXmlElement( el );
			el.SetAttribute( "ID", ID.ToString() );
		}


		public virtual void LoadFromXmlElement( XmlElement el )
		{
			elCache = el;
			state = States.Loaded;
			string atr;

			atr = el.GetAttribute( "ID" );
			this.id = atr.Length > 0 ? int.Parse( atr ) : 0;
		}


		public void LoadFromXml( string xml )
		{
			XmlDocument xmlDoc = new XmlDocument();
			xmlDoc.LoadXml( xml );
			LoadFromXmlElement( xmlDoc.DocumentElement );
		}


		public XmlDocument GetXml()
		{
			XmlDocument xml = new XmlDocument();
			xml.AppendChild( xml.CreateElement( RootElementName ) );

			SaveToXmlElement( xml.DocumentElement );

			return xml;
		}

		#endregion

		#region DataBase

		protected void LoadIfDelayed()
		{
			if( state == States.LoadDelayed ) Load();
		}


		/// <summary>
		/// Загружает из БД запись по запросу 'SELECT * FROM _Table WHERE ID_Field=ID'
		/// и вызывает метод Fill для этой записи
		/// </summary>
		protected virtual void Load()
		{
			string query = string.Format( "SELECT * FROM {0} WHERE {1}={2}", FillFrom_Table, ID_Field, ID );
			DataTable dt = new DataTable();

			SqlDataAdapter da = new SqlDataAdapter( query, connectionString );
			try
			{
				da.Fill( dt );
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand);
			}

			if( dt.Rows.Count != 1 ) state = States.LoadFailed;
			else Fill( dt.Rows[ 0 ] );
		}


		protected virtual void Fill( DataRow row )
		{
			state = States.Loaded;
			id = row.IsNull( ID_Field ) ? 0 : (int) row[ ID_Field ];
		}


		public virtual void Validate()
		{
		}


		public virtual void DB_Save( bool ignoreWarnings )
		{
			Validate();
			if( log.HasErrors ) return;
			if( log.HasWarnings && !ignoreWarnings ) return;

			SqlConnection cn = new SqlConnection( connectionString );
			SqlTransaction tran = null;

			try
			{
				cn.Open();
				tran = cn.BeginTransaction( IsolationLevel.ReadCommitted );

				if( IsNew ) DB_Insert( tran );
				else DB_Update( null, tran );

				tran.Commit();
				Log.Add( new OperationLogEntry( OperationLogEntryType.Information, "SAVE_SUCCESS", "Сохранение прошло успешно", "" ) );
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex);
			}
			finally
			{
				cn.Close();
			}
		}


		public virtual void DB_Insert( SqlTransaction tran )
		{
			SqlCommand cm = new SqlCommand();
			cm.Connection = tran.Connection;
			cm.Transaction = tran;
			SaveToSqlParameters( null, cm.Parameters );
			string cols = "";
			string vals = "";
			foreach( SqlParameter p in cm.Parameters )
			{
				if( ID_Field.Equals( p.ParameterName.Substring( 1 ) ) ) continue;
				cols += ( cols.Length > 0 ? "," : "" ) + p.ParameterName.Substring( 1 );
				vals += ( vals.Length > 0 ? "," : "" ) + p.ParameterName;
			}
			cm.CommandText = string.Format( "INSERT {0}({1}) VALUES({2})",
				new object[] {FillFrom_Table, cols, vals} );

			try
			{
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
		}


		public virtual void DB_Update( Base originalObject, SqlTransaction tran )
		{
			SqlCommand cm = new SqlCommand();
			cm.Connection = tran.Connection;
			cm.Transaction = tran;
			SaveToSqlParameters( originalObject, cm.Parameters );
			string upds = "";

			foreach( SqlParameter p in cm.Parameters )
			{
				if( ID_Field.Equals( p.ParameterName.Substring( 1 ) ) ) continue;
				upds += ( upds.Length > 0 ? "," : "" ) + p.ParameterName.Substring( 1 ) + "=" + p.ParameterName;
			}
			cm.CommandText = string.Format( "UPDATE {0} SET {1} WHERE {2}={3}",
				new object[] {FillFrom_Table, upds, ID_Field, "@" + ID_Field} );

			try
			{
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
		}


		public virtual void DB_Delete()
		{
			SqlConnection cn = new SqlConnection( connectionString );
			SqlTransaction tran = null;

			try
			{
				cn.Open();
				tran = cn.BeginTransaction( IsolationLevel.ReadCommitted );

				DB_Delete( tran );

				tran.Commit();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( "Возникла ошибка при удалении.", ex );
			}
			finally
			{
				cn.Close();
			}
		}


		public virtual void DB_Delete( SqlTransaction tran )
		{
			SqlCommand cm = new SqlCommand();
			cm.Connection = tran.Connection;
			cm.Transaction = tran;

			cm.CommandText = string.Format( "DELETE {0} WHERE {1}={2}",
				new object[] {FillFrom_Table, ID_Field, ID} );

			try
			{
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
		}


		protected virtual void SaveToSqlParameters( Base original, SqlParameterCollection parameters )
		{
			SqlParameter p = new SqlParameter();
			p.ParameterName = "@" + ID_Field;
			p.Value = new SqlInt32( ID );
			p.Direction = ParameterDirection.InputOutput;
			parameters.Add( p );
		}

		#endregion
	}
}