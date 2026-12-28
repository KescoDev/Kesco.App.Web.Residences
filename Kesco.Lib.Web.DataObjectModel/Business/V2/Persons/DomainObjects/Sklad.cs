using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.Entities;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class Sklad2 : Kesco.Lib.Web.Entities.Entity
	{
		public const string _Poteri = "-3";
		public const string _Proizvodstvo = "-4";
		public const string _HalfStuff = "-5";
		public const string _NoNameValue = "_____________________";
		

		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _Name				{ get{ return GetProp( "name" ); }			set{ SetProp( "name", value ); } }
		public string _Iban				{ get{ return GetProp( "iban" ); }			set{ SetProp( "iban", value ); } }

        
		public string _ValidFrom		{ get{ return GetProp( "vfrom" ); }			set{ SetProp( "vfrom", value ); } }
		public string _ValidTo			{ get{ return GetProp( "vto" ); }			set{ SetProp( "vto", value ); } }

	
		

		public string _Type				{ get{ return GetProp( "type" ); }			set{ SetProp( "type", value ); } }
		public string _Place			{ get{ return GetProp( "place" ); }			set{ SetProp( "place", value ); } }
		public string _Resource			{ get{ return GetProp( "resource" ); }		set{ SetProp( "resource", value ); } }
		public string _Hranitel			{ get{ return GetProp( "hranitel" ); }		set{ SetProp( "hranitel", value ); } }
		public string _Rasporyaditel	{ get{ return GetProp( "rasporyaditel" ); }	set{ SetProp( "rasporyaditel", value ); } }
		public string _PSD				{ get{ return GetProp( "psd" ); }			set{ SetProp( "psd", value ); } }
		public string _Dogovor			{ get{ return GetProp( "dogovor" ); }		set{ SetProp( "dogovor", value ); } }
		public string _Filial			{ get{ return GetProp( "filial" ); }		set{ SetProp( "filial", value ); } }
		public string _Description		{ get{ return GetProp( "description" ); }	set{ SetProp( "description", value ); } }
		public string _Editor			{ get{ return GetProp( "editor" ); }		set{ SetProp( "editor", value ); } }
		public string _Edited			{ get{ return GetProp( "edited" ); }		set{ SetProp( "edited", value ); } }
		public string _NoName			{ get{ return GetProp( "nnm" ); }		set{ SetProp( "nnm", value ); } }


		
		public bool NoName
		{
			get
			{
				return _Name.Equals(_NoNameValue) || _Iban.Equals(_NoNameValue);
			}
		}

		public Kesco.Lib.Web.Corporate.Employee Editor
		{
			get { return _Editor.Length == 0 ? null : new Kesco.Lib.Web.Corporate.Employee( _Editor ); }
		}

		public DateTime Edited
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Edited, DateTime.Now.ToUniversalTime() ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();

			//Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM vwСклады (nolock) WHERE КодСклада=" + _ID, dt );
            Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT КодСклада,Склад,IBAN,От,DATEADD(day,-1,До) AS До, КодТипаСклада,КодМестаХранения,КодРесурса,КодХранителя,КодРаспорядителя,КодПодразделенияРаспорядителя,КодДоговора,Филиал,Примечание,Изменил,Изменено  FROM vwСклады (nolock) WHERE КодСклада=" + _ID, dt);
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}

        /// <summary>
        /// Действует на указанную дату
        /// </summary>
        /// <param name="date">Дата, на которую действует склад</param>
        /// <returns>true/false</returns>
        public bool IsActual(DateTime date)
        {
            if (_ValidFrom.Length > 0 && date < ValidFrom) return false;
            return _ValidTo.Length == 0 || !(date > ValidTo);
        }

        /// <summary>
        /// Действует на текущую дату
        /// </summary>
		public bool Alive
		{
		    get
		    {
                DateTime dNow = DateTime.Today;
                if (_ValidFrom.Length > 0 && dNow < ValidFrom) return false;
                return _ValidTo.Length == 0 || !(dNow > ValidTo);
		    }
		}

        public DateTime ValidFrom
        {
            get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_ValidFrom); }
        }

        public DateTime ValidTo
        {
            get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_ValidTo); }
        }

		public V2.Resources.Resource Resource
		{
			get { return _Resource.Length > 0 ? new V2.Resources.Resource( _Resource ) : null; }
		}

		public V2.Person Hranitel
		{
			get { return _Hranitel.Length > 0 ? new V2.Person( _Hranitel ) : null; }
		}

		public V2.Person Rasporyaditel
		{
			get { return _Rasporyaditel.Length > 0 ? new V2.Person( _Rasporyaditel ) : null; }
		}

		public V2.PersonSubDivision PSD
		{
			get { return _PSD.Length > 0 ? new V2.PersonSubDivision( _PSD ) : null; }
		}

		public V2.Persons.Place Place
		{
			get { return _Place.Length > 0 ? new V2.Persons.Place( _Place ) : null; }
		}

		public V2.Persons.SkladType Type
		{
			get { return _Type.Length > 0 ? new V2.Persons.SkladType( _Type ) : null; }
		}

		public string Name
		{
			get
			{
				//return _Name + ( _Name.Length > 0 && _Iban.Length > 0 ? "/" : "" ) + _Iban;
				return _Iban.Length > 0 ? _Iban : _Name; //так Света сказала
			}
		}

		public string IbanName
		{
			get { return _Iban + ( _Name.Length > 0 && _Iban.Length > 0 ? "/" : "" ) + _Name; }
		}

		public string IbanName2
		{
			get
			{
				if( _Iban.Length > 0 ) return _Iban;
				else if( _Name.Length > 0 ) return _Name;
				else return "#" + _ID;
			}
		}

		public string Filial
		{
			get { return _Filial; }
		}


		public static void CheckAccess( int id, int buhId )
		{
			SqlCommand cm = new SqlCommand( "sp_ПроверкаВозможностиЭкспортаСкладаВ1S" );
			cm.CommandType = CommandType.StoredProcedure;
			try
			{
				cm.Parameters.Add( "@КодСклада", id );
				cm.Parameters.Add( "@КодБухгалтерии", buhId );
				cm.Connection = new SqlConnection( Kesco.Lib.Web.DataObjectModel.Env.Persons.ConnectionString );
				cm.Connection.Open();
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw ex;
			}
			finally
			{
				if( cm.Connection.State == ConnectionState.Open ) cm.Connection.Close();
			}
		}


		static Sklad2()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодСклада", "id" );
			defaultMapping.Add( "Склад", "name" );
			defaultMapping.Add( "IBAN", "iban" );
			defaultMapping.Add( "От", "vfrom" );
			defaultMapping.Add( "До", "vto" );
			defaultMapping.Add( "КодТипаСклада", "type" );
			defaultMapping.Add( "КодМестаХранения", "place" );
			defaultMapping.Add( "КодРесурса", "resource" );
			defaultMapping.Add( "КодХранителя", "hranitel" );
			defaultMapping.Add( "КодРаспорядителя", "rasporyaditel" );
			defaultMapping.Add( "КодПодразделенияРаспорядителя", "psd" );
			defaultMapping.Add( "КодДоговора", "dogovor" );
			defaultMapping.Add( "Филиал", "filial" );
			defaultMapping.Add( "Примечание", "description" );
			defaultMapping.Add( "Изменил", "editor" );
			defaultMapping.Add( "Изменено", "edited" );
		}


		/// <summary>
		/// Возвращает объект "Склад" по номеру счета
		/// </summary>
		/// <param name="Number">номер счета</param>
		/// <returns>если найдено, то объект "Склад", иначе - null</returns>
		public static Sklad2 GetSkladByNumber( string Number )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT КодСклада FROM vwСклады (nolock) WHERE Склад = '" + Number + "'", dt );
			if( dt.Rows.Count > 0 )
				return new Sklad2( dt.Rows[ 0 ][ "КодСклада" ].ToString() );
			return null;
		}


		/// <summary>
		/// Возвращает объекты "Склад" по идентификатору банка и идентификатору распорядителя
		/// </summary>
		/// <param name="bankId">идентификатор банка</param>
		/// <param name="orgId">идентификатор организации</param>
		/// <returns>если найдено, то объект "Склад", иначе - null</returns>
		public static Sklad2 GetSkladListByBankId( string bankId, string orgId )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT КодСклада FROM vwСклады (nolock) WHERE КодХранителя = " + bankId +
				" AND КодРаспорядителя = " + orgId, dt );
			if( dt.Rows.Count > 0 )
			{
				Sklad2 sklad = new Sklad2( dt.Rows[ 0 ][ "КодСклада" ].ToString() );
				if( !sklad.Unavailable )
					return sklad;
				else
					return null;
			}
			return null;
		}


		/// <summary>
		/// Возвращает объект "Склад" указанного типа либо null по идентификатору банка и идентификатору распорядителя. Параметры могут быть = null.
		/// </summary>
		/// <param name="xranitel">идентификатор банка</param>
		/// <param name="rasporyaditel">идентификатор организации</param>
		/// <param name="skladType">тип склада</param>
		/// <returns>идентификатор склада либо "", если склад не найден или найдено больше 1 склада</returns>
		public static string TryFindSingleSklad( string xranitel, string rasporyaditel, string skladType )
		{
            string where = "WHERE (ISNULL(От,'19800101')<=GETDATE() AND ISNULL(До,'20500101') > GETDATE())";
			if( xranitel != null )
				where += " AND КодХранителя = " + xranitel;
			if( rasporyaditel != null )
				where += " AND КодРаспорядителя = " + rasporyaditel;
			if( skladType != null )
				where += " AND КодТипаСклада = " + skladType;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT КодСклада FROM vwСклады (nolock) " + ( where == "" ? "" : where ), dt );

			if( dt.Rows.Count == 1 )
				return dt.Rows[ 0 ][ "КодСклада" ].ToString();
			else
				return "";
		}

		/// <summary>
		/// Возвращает место хранения по идентификатору склада
		/// </summary>
		public static string GetSkladPlace( string skladId )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT МестаХранения.МестоХранения FROM vwСклады LEFT OUTER JOIN МестаХранения ON vwСклады.КодМестаХранения = МестаХранения.КодМестаХранения WHERE (vwСклады.КодСклада = " + skladId + ")", dt );
			if( dt.Rows.Count > 0 )
				return dt.Rows[ 0 ][ "МестоХранения" ].ToString() ;
			return null;
		}


		public Sklad2( string id ) : base( id, "Sklad", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
		}
	}


	/// <summary>
	/// Место хранения
	/// </summary>
	public class Place : TreeNodeEntity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _Name
		{
			get { return GetProp( "sname" ); }
			set { SetProp( "sname", value ); }
		}

		public string _Editor
		{
			get { return GetProp( "editor" ); }
		}

		public string _Edited
		{
			get { return GetProp( "edited" ); }
		}

		public override TreeNodeEntity TreeNodeParent
		{
			get { return Parent; }
		}

		public Place Parent
		{
			get { return _Parent.Length == 0 ? null : new Place( _Parent ); }
		}

		public override TreeNodeEntity[] TreeNodeChildren
		{
			get { return Children; }
		}

		public Place[] Children
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Children );
				Place[] children = new Place[col.Count];
				for( int i = 0; i < children.Length; i++ ) children[ i ] = new Place( col[ i ] );
				return children;
			}
		}


		public Kesco.Lib.Web.Corporate.Employee Editor
		{
			get { return _Editor.Length == 0 ? null : new Kesco.Lib.Web.Corporate.Employee( _Editor ); }
		}

		public DateTime Edited
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Edited, DateTime.Now.ToUniversalTime() ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM МестаХранения WHERE КодМестаХранения=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}


		public override void LoadChildren()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM МестаХранения WHERE Parent=" + _ID, dt );

			Place child;
			string s = "";
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				s += " " + dt.Rows[ i ][ "КодМестаХранения" ].ToString();
				child = new Place( dt.Rows[ i ][ "КодМестаХранения" ].ToString() );
				child.Populate( dt.Rows[ i ], DefaultMapping );
			}

			props[ "children" ] = s;
		}


		public override void LoadParents()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM МестаХранения WHERE L<" + _L + " AND R>" + _R, dt );

			Place parent;
			string s = "";
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				s += " " + dt.Rows[ i ][ "КодМестаХранения" ].ToString();
				parent = new Place( dt.Rows[ i ][ "КодМестаХранения" ].ToString() );
				parent.Populate( dt.Rows[ i ], DefaultMapping );
			}
			props[ "parents" ] = s;
		}


		static Place()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодМестаХранения", "id" );
			defaultMapping.Add( "МестоХранения", "sname" );
			defaultMapping.Add( "Parent", "parent" );
			defaultMapping.Add( "L", "l" );
			defaultMapping.Add( "R", "r" );
			defaultMapping.Add( "Изменил", "editor" );
			defaultMapping.Add( "Изменено", "edited" );
		}


		public Place( string id ) : base( id, "Place", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
		}
	}


#if ! CLEAR
	public class Sklad : V2.BaseEE
	{
		/*
		string name;
		Person hranitel;
		Person rasporyaditel;
		Resource resurs;
		Documents.Document doc;
		int _type;
		*/


		protected override void AttachRowInContext( ref DataRow row )
		{
			row = context.Persons.Склады.FindByКодСклада( ID );
			if( row == null ) Kesco.Lib.Web.DataObjectModel.Env.Persons.FillСкладыByID( context.Persons.Склады, ID );
			row = context.Persons.Склады.FindByКодСклада( ID );
			if( row == null ) throw new Exception( "Склад с кодом " + ID + " не найден" );
		}


		public object HranitelV3Value
		{
			get { return Row[ "КодХранителя" ]; }
			set { Row[ "КодХранителя" ] = value; }
		}

		public object RasporyaditelV3Value
		{
			get { return Row[ "КодРаспорядителя" ]; }
			set { Row[ "КодРаспорядителя" ] = value; }
		}

		public object ResourceV3Value
		{
			get { return Row[ "КодРесурса" ]; }
			set { Row[ "КодРесурса" ] = value; }
		}

		#region ACCESSORS

		public string Filial
		{
			get { return Row.IsNull( "Филиал" ) ? "" : (string) Row[ "Филиал" ]; }
		}

		public string Name
		{
			get { return Row.IsNull( "Склад" ) ? "" : (string) Row[ "Склад" ]; }
		}

		public int Type
		{
			get { return Row.IsNull( "КодТипаСклада" ) ? -1 : (int) Row[ "КодТипаСклада" ]; }
		}

		public V2.Resources.Resource Resource
		{
			get { return Row.IsNull( "КодРесурса" ) ? null : new V2.Resources.Resource( Row[ "КодРесурса" ].ToString() ); }
		}

		public Person Hranitel
		{
			get { return Row.IsNull( "КодХранителя" ) ? null : new Person( context, (int) Row[ "КодХранителя" ] ); }
		}

		public Person Rasporyaditel
		{
			get { return Row.IsNull( "КодРаспорядителя" ) ? null : new Person( context, (int) Row[ "КодРаспорядителя" ] ); }
		}

		public V2.Docs.Doc5 Doc
		{
			get { return Row.IsNull( "КодДоговора" ) ? null : new V2.Docs.Doc5( context, (int) Row[ "КодДоговора" ] ); }
		}

		#endregion

		public bool IsProduct
		{
			get
			{
				if( Type == -1 ) throw new Exception( "Тип склада не определен." );
				return Type == 21;
			}
		}


		public Sklad( V2.Context context, int id ) : base( context, id )
		{
		}

	}


#endif
}