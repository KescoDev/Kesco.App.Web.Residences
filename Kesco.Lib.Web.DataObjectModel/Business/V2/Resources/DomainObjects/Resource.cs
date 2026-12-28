using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using Kesco.Lib.Log;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.Entities;
using Employee = Kesco.Lib.Web.Corporate.Employee;
using String = System.String;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	public class Resource : TreeNodeEntity
	{
		private static readonly string tabel4load = "Ресурсы";
		private static readonly string tabel4save = "vwРесурсыТекущегоСотрудника_Редактирование";

		public const string _Money = "1";
		public const string _Producty = "2";
		public const string _Nefteproducty = "247";
		public const string _AgentPremiya = "4232";


		public class RcExUnit : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}

			public string _Resource
			{
				get { return GetProp( "resource" ); }
				set { SetProp( "resource", value ); }
			}

			public string _Unit
			{
				get { return GetProp( "unit" ); }
				set { SetProp( "unit", value ); }
			}

			public string _Scale
			{
				get { return GetProp( "scale" ); }
				set { SetProp( "scale", value ); }
			}

			public string _Coef
			{
				get { return GetProp( "coef" ); }
				set { SetProp( "coef", value ); }
			}

			public string _Amount
			{
				get { return GetProp( "amount" ); }
				set { SetProp( "amount", value ); }
			}

			public string _Equivalent
			{
				get { return GetProp( "equivalent" ); }
				set { SetProp( "equivalent", value ); }
			}

			public string _WeightGross
			{
				get { return GetProp( "wg" ); }
				set { SetProp( "wg", value ); }
			}

			public decimal Amount
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Amount ); }
			}

			public decimal Equivalent
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Equivalent.Length > 0 ? _Equivalent : "1" ); }
			}

			public Resource Resource
			{
				get { return _Resource.Length == 0 ? null : new Resource( _Resource ); }
			}

			public Unit Unit
			{
				get
				{
					return _Unit.Length == 0 ? null : new Unit( _Unit );
				}
			}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Env.Resources.Find( "SELECT * FROM ЕдиницыИзмеренияДополнительные WHERE КодЕдиницыИзмеренияДополнительной=" + _ID, dt );
				if( dt.Rows.Count == 1 )
					Populate( dt.Rows[ 0 ], DefaultMapping );
				else
					props[ "unavailable" ] = "1";
			}


			static RcExUnit()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодЕдиницыИзмеренияДополнительной", "id" );
				defaultMapping.Add( "КодРесурса", "resource" );
				defaultMapping.Add( "КодЕдиницыИзмерения", "unit" );
				defaultMapping.Add( "Точность", "scale" );

				defaultMapping.Add( "Коэффициент", "coef" );
				defaultMapping.Add( "КоличествоЕдиниц", "amount" );
				defaultMapping.Add( "КоличествоЕдиницОсновных", "equivalent" );

				defaultMapping.Add( "МассаБрутто", "wg" );
				defaultMapping.Add( "Изменил", "editor" );
				defaultMapping.Add( "Изменено", "edited" );
			}


			public RcExUnit( string id ) : base( id, "RcExUnit", Env.Resources )
			{
			}

		}


		public class Right : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}

			
			public string _Admin
			{
				get { return GetProp( "admin" ); }
			}

			public string _User
			{
				get { return GetProp( "user" ); }
			}

			public string _UserName
			{
				get { return GetProp( "username" ); }
			}

			public string _UserNameFull
			{
				get { return GetProp( "usernamefull" ); }
			}

			public string _Inherited
			{
				get { return GetProp( "inherited" ); }
			}

			public string _EditorName
			{
				get { return GetProp( "editorname" ); }
			}

			public string _Edited
			{
				get { return GetProp( "edited" ); }
			}

			public Employee User
			{
				get { return _User.Length == 0 ? null : new Employee( _User ); }
			}

			public bool Inherited
			{
				get { return _Inherited.Equals( "1" ); }
			}

			public bool Admin
			{
				get { return _Admin.Equals( "1" ); }
			}


			public override void Load()
			{
				throw new Exception( "Loading by ID is not supported." );
			}


			static Right()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "МожетДаватьПрава", "admin" );
				defaultMapping.Add( "КодСотрудника", "user" );
				defaultMapping.Add( "ФИО", "username" );
				defaultMapping.Add( "Сотрудник", "usernamefull" );
				defaultMapping.Add( "Наследуется", "inherited" );
				defaultMapping.Add( "ФИОИзменил", "editorname" );
				defaultMapping.Add( "Изменено", "edited" );
			}


			public Right( string id ) : base( id, "RcRight", Env.Resources )
			{
			}
		}


		protected static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public int AllChild
		{
			get
			{
				StringBuilder query = new StringBuilder();

				query.Append( " SELECT count(*) " );
				query.Append( " FROM Ресурсы T0, Ресурсы T1 " );
				query.Append( string.Format( " WHERE T0.L > T1.L AND T0.R < T1.R AND T1.КодРесурса = {0} ", _ID ) );

				DataTable dt = new DataTable();
				Env.Resources.Find( query.ToString(), dt );
				if( dt.Rows.Count == 1 )
					return (int) dt.Rows[ 0 ][ 0 ];

				return 0;
			}
		}

		public string _Name
		{
			get { return GetProp( "name" ); }
			set { SetProp( "name", value.Trim() ); }
		}

		public string _NameLat
		{
			get { return GetProp( "nameLat" ); }
			set { SetProp( "nameLat", value.Trim() ); }
		}

		public string _Unit
		{
			get { return GetProp( "unit" ); }
			set { SetProp( "unit", value ); }
		}

		public string _DefaultUnitScale
		{
			get { return GetProp( "defaultScale" ); }
			set { SetProp( "defaultScale", value ); }
		}

		public string _UnitScale
		{
			get
			{
				if( _PersonResourceID == null || _PersonResourceID.Length == 0 )
					return _DefaultUnitScale;
				PersonResource perRes = new PersonResource( _PersonResourceID );
				return ( perRes._Scale == string.Empty ) ? _DefaultUnitScale : perRes._Scale;
			}
			set
			{
				if( New || _PersonResourceID == null || _PersonResourceID.Length == 0 )
					_DefaultUnitScale = value;
				else
				{
					PersonResource perRes = new PersonResource( _PersonResourceID );
					perRes._Scale = value;
				}
			}
		}

		public string _PersonResourceID
		{
			get
			{
				if( props.ContainsKey( "@PersonResource" ) )
					return props[ "@PersonResource" ];

				if( !props.ContainsKey( "PersonResource" ) )
					if( !New )
						LoadPersonResource();
					else
						throw new Exception( "Property 'PersonResource' of new instance of '" + this.GetType().ToString() + "' class not initialized!" );

				return props[ "PersonResource" ];
			}
			set { SetProp( "PersonResource", value ); }
		}


		public bool IsPersonHaveAccess( string personList, bool isCriteriaAnd )
		{
			StringBuilder queryBuilder = new StringBuilder();

			if( !isCriteriaAnd )
			{
				queryBuilder.Append( "SELECT T0.* " );
				queryBuilder.Append( " FROM [Справочники]..[Ресурсы] T0 (nolock) " );
				queryBuilder.Append( string.Format( "WHERE T0.[КодРесурса] = {0} AND EXISTS(SELECT * FROM РесурсыЛица T1 WHERE T0.КодРесурса=T1.КодРесурса AND КодЛица IN({1}))", _ID, personList ) );
			}
			else
			{
				queryBuilder.Append( "DECLARE @Persons TABLE(PersonID int) " );
				queryBuilder.Append( "DECLARE @Resources TABLE(ResourceID int, PersonID int) " );

				queryBuilder.Append( "INSERT @Persons " );
				queryBuilder.Append( "" );
				StringCollection persons = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( personList );
				foreach( string person in persons )
				{
					if( persons[ 0 ] != person )
						queryBuilder.Append( " UNION " );

					queryBuilder.Append( string.Format( " SELECT {0} ", person ) );
				}

				queryBuilder.Append( "INSERT @Resources " );
				queryBuilder.Append( "SELECT T2.КодРесурса, Лица.PersonID " );
				queryBuilder.Append( "FROM @Persons Лица  " );
				queryBuilder.Append( "LEFT JOIN [Справочники]..[РесурсыЛица] T1 ON Лица.PersonID = T1.[КодЛица] " );
				queryBuilder.Append( string.Format( "LEFT JOIN (SELECT * FROM [Справочники]..[Ресурсы] T0 WHERE T0.[КодРесурса] = {0}", _ID ) );
				queryBuilder.Append( ") T2 ON  T2.[КодРесурса] = T1.[КодРесурса] " );

				queryBuilder.Append( "SELECT " );
				queryBuilder.Append( "T0.[КодРесурса], T0.[РесурсРус], T0.[РесурсЛат], T0.[РесурсRL], T0.[КодЕдиницыИзмерения], T0.[Точность], " );
				queryBuilder.Append( "T0.[СпецНДС], T0.[КодВидаПодакцизногоТовара], T0.Parent, T0.L, T0.R, T0.[Изменил], T0.[Изменено] " );
				queryBuilder.Append( "FROM [Справочники]..[Ресурсы] T0 " );
				queryBuilder.Append( "LEFT JOIN @Resources T2 ON T0.КодРесурса = T2.ResourceID " );
				queryBuilder.Append( "WHERE T0.КодРесурса IN (SELECT ResourceID FROM @Resources) " );
				queryBuilder.Append( "GROUP BY " );
				queryBuilder.Append( "T0.[КодРесурса], T0.[РесурсРус], T0.[РесурсЛат], T0.[РесурсRL], T0.[КодЕдиницыИзмерения], T0.[Точность], " );
				queryBuilder.Append( "T0.[СпецНДС], T0.[КодВидаПодакцизногоТовара], T0.Parent, T0.L, T0.R, T0.[Изменил], T0.[Изменено] " );
				queryBuilder.Append( string.Format( "HAVING COUNT(T2.ResourceID) = {0}", persons.Count ) );
			}

			return ( null != module.ExecuteScalar( queryBuilder.ToString() ) );
		}


		public string _IsCriteriaAnd
		{
			get { return GetProp( "IsCriteriaAnd", false ); }
			set { SetProp( "IsCriteriaAnd", value ); }
		}

		public string _PersonID
		{
			get { return GetProp( "PersonID", false ); }
			set
			{
				SetProp( "PersonID", value );
				_SetPRPerson = value;
			}
		}


		public string _SetPRPerson
		{
			set
			{
				if( int.Parse( _ID ) > 0 )
				{
					if( value.Length > 0 )
					{
						_PersonResourceID = PersonResource.GetIDByResoureAndPerson( _ID, value );
						PersonResource perRes = new PersonResource( _PersonResourceID );
						perRes._PersonCode = value;
					}
					else
						_PersonResourceID = value;
				}
			}
		}

		public string _AktsizGroup
		{
			get { return GetProp( "aktsizGroup" ); }
			set { SetProp( "aktsizGroup", value ); }
		}

		public string _SpecNDS
		{
			get { return GetProp( "specNDS" ); }
			set { SetProp( "specNDS", value ); }
		}

		public string _ExUnits
		{
			get
			{
				if( props.ContainsKey( "@exUnits" ) )
					return props[ "@exUnits" ];
				else if( New )
				{
					props[ "@exUnits" ] = "";
					return props[ "@exUnits" ];
				}

				if( !props.ContainsKey( "exUnits" ) )
					if( !New )
						LoadExUnits();
					else
						throw new Exception( "Property 'exUnits' of new instance of '" + this.GetType().ToString() + "' class not initialized!" );
				return props[ "exUnits" ];
			}
			set { SetProp( "exUnits", value ); }
		}

		public string _Units
		{
			get
			{
				if( props.ContainsKey( "@exUnits" ) ) return props[ "@exUnits" ];
				if( !props.ContainsKey( "exUnits" ) )
				{
					if( !New )
						LoadExUnits();
					else
						throw new Exception( "Property '" + "exUnits" + "' of new instance of '" + this.GetType().ToString() + "' class not initialized!" );
				}

				return props[ "units" ];
			}
			set { SetProp( "exUnits", value ); }
		}

		public string _Rights
		{
			get
			{
				if( !props.ContainsKey( "#rights" ) ) LoadRights();
				return props[ "#rights" ];
			}
		}

		public string _Editable
		{
			get
			{
				if( !props.ContainsKey( "editable" ) ) LoadEditable();
				return props[ "editable" ];
			}
		}

		public string _Adminable
		{
			get
			{
				if( !props.ContainsKey( "adminable" ) ) LoadAdminable();
				return props[ "adminable" ];
			}
		}

		public string _Editor
		{
			get { return GetProp( "editor" ); }
		}

		public string _Edited
		{
			get { return GetProp( "edited" ); }
		}

		public bool Editable
		{
			get
			{
				if( New ) return true;
				return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool( _Editable, false );
			}
		}

		public bool Adminable
		{
			get
			{
				if( New ) return false;
				return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool( _Adminable, false );
			}
		}

		public Unit Unit
		{
			get { return _Unit.Length > 0 ? new Unit( _Unit ) : null; }
		}

		public Unit[] Units
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Units );
				Unit[] arr = new Unit[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new Unit( col[ i ] );
				return arr;
			}
		}

		public RcExUnit[] ExUnits
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _ExUnits );
				RcExUnit[] arr = new RcExUnit[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new RcExUnit( col[ i ] );
				return arr;
			}
		}

		public Right[] Rights
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Rights );
				Right[] arr = new Right[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new Right( col[ i ] );
				return arr;
			}
		}


		public override TreeNodeEntity TreeNodeParent
		{
			get { return Parent; }
		}

		public Resource Parent
		{
			get { return _Parent.Length == 0 ? null : new Resource( _Parent ); }
		}

		public override TreeNodeEntity[] TreeNodeChildren
		{
			get { return Children; }
		}

		public Resource[] Children
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Children );
				Resource[] children = new Resource[col.Count];
				for( int i = 0; i < children.Length; i++ ) children[ i ] = new Resource( col[ i ] );
				return children;
			}
		}


		public Employee Editor
		{
			get { return _Editor.Length == 0 ? null : new Employee( _Editor ); }
		}

		public DateTime Edited
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Edited, DateTime.Now.ToUniversalTime() ); }
		}


		public string Name
		{
			get { return _Name; }
		}

		public int UnitScale
		{
			get { return _UnitScale.Length > 0 ? int.Parse( _UnitScale ) : 0; }
		}

		public AktsizGroup AktsizGroup
		{
			get { return _AktsizGroup.Length == 0 ? null : new AktsizGroup( _AktsizGroup ); }
		}


		public bool ParentOf( string _rc )
		{
			Resource rc = new Resource( _rc );
			return rc.ChildOf( _ID );
		}


		public double ConvertionCoefficient( Unit oldUnit, Unit newUnit )
		{
			if( oldUnit == null )
				throw new ArgumentNullException( "oldUnit", "Необходимо указать" );
			if( newUnit == null )
				throw new ArgumentNullException( "newUnit", "Необходимо указать" );

			double oldCoef = double.MinValue;
			double newCoef = double.MinValue;

			if( Unit == null ) throw new Exception( "Ресурс не имеет единиц измерения" );

			if( oldUnit._ID.Equals( Unit._ID ) )
				oldCoef = 1;
			if( newUnit._ID.Equals( Unit._ID ) )
				newCoef = 1;

			foreach( RcExUnit exu in ExUnits )
			{
				if( oldUnit._ID.Equals( exu.Unit._ID ) )
					oldCoef =Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( exu._Coef );
				if( newUnit._ID.Equals( exu.Unit._ID ) )
					newCoef =Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( exu._Coef );
			}

			if( oldCoef == double.MinValue || newCoef == double.MinValue )
				throw new LogicalException( "Ресурс " + this.Name + " не имеет единицы измерения - " + oldUnit._Name, "", System.Reflection.Assembly.GetExecutingAssembly().GetName(), Priority.Info );

			return newCoef / oldCoef;
		}


		public Right GetRight( string _employeee )
		{
			return new Right( ( ID * 10000 + int.Parse( _employeee ) ).ToString() );
		}


		public int GetScale4Unit( string _unit, int @default )
		{
			if( _Unit.Equals( _unit ) )
				return _UnitScale.Length == 0 ? @default : int.Parse( _UnitScale );

			RcExUnit[] exUnits = ExUnits;
			foreach( RcExUnit exu in exUnits )
				if( exu._Unit.Equals( _unit ) )
					return exu._Scale.Length == 0 ? @default : int.Parse( exu._Scale );

			return @default;
		}


		public void FillUnitsItems( NameValueCollection items )
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Units );
			Unit u;
			for( int i = 0; i < col.Count; i++ )
			{
				u = new Unit( col[ i ] );
				string[] vals = items.GetValues( u._ID );
				if( vals == null || vals.Length == 0 )
					items.Add( u._ID, u.SymbolRus );
				else
					items.Add( u._ID, u.SymbolRus + " " + u._Coef );
			}
		}


		public void FillUpakovkaItems( NameValueCollection items, string _curUnit )
		{
			items.Clear();
			if( _curUnit.Length == 0 || !_Unit.Equals( _curUnit ) ) return;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _ExUnits );
			RcExUnit exu;
			Unit u;
			for( int i = 0; i < col.Count; i++ )
			{
				exu = new RcExUnit( col[ i ] );
				if( exu._WeightGross.Length > 0 )
				{
					u = new Unit( exu._Unit );
					items.Add( exu._ID, u.SymbolRus );
				}
			}
			if( items.Count > 0 ) items.Add( "-1", "<не указано>" );
		}


		public string GetResourceTypeByCategory( string catID )
		{
			string _ret = "";

			SqlCommand cm = new SqlCommand( @"
SELECT TOP 1 КодЭкспорта
FROM РесурсыТипыРесурсов РТР 
	INNER JOIN ТипыРесурсов ТР ON ТР.КодТипаРесурса = РТР.КодТипаРесурса AND ТР.КодКатегорииТипаРесурса = @КодКатегории
	INNER JOIN Ресурсы Р ON Р.КодРесурса = РТР.КодРесурса
WHERE РТР.КодРесурса IN ( SELECT p.КодРесурса FROM Ресурсы p INNER JOIN Ресурсы r ON r.L >= p.L AND r.R<=p.R AND r.КодРесурса=@КодРесурса )
ORDER BY L DESC", new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_person ) );

			cm.Parameters.Add( "@КодКатегории", catID );
			cm.Parameters.Add( "@КодРесурса", _ID );
			cm.Connection.Open();
			try
			{
				SqlDataReader dr = cm.ExecuteReader();
				if( dr.Read() ) _ret = dr[ 0 ].ToString();
				dr.Close();
			}
			catch( Exception ex )
			{
				throw new DetailedException( "Ошибка определения Типа Ресурса для  <" + _Name + ">", ex, cm );
			}
			finally
			{
				cm.Connection.Close();
			}

			return _ret;
		}


		/// <summary>
		/// Добавляет в список типы родительского ресурса
		/// </summary>
		/// <param name="sourceTable">Исходная таблица с данными</param>
		private void AppendParentResourceTypes( DataTable sourceTable )
		{
			if( _Parent != null && !_Parent.Equals( String.Empty ) )
			{
				DataTable tempDt = new DataTable();

				StringBuilder sQuery = new StringBuilder();
				sQuery.Append( "SELECT РТР.КодРесурса, РТР.КодТипаРесурса, ТР.ТипРесурса, ТР.КодКатегорииТипаРесурса, КТР.КатегорияТипаРесурса, 0 AS AllowDelete " );
				sQuery.Append( "FROM РесурсыТипыРесурсов РТР " );
				sQuery.Append( "INNER JOIN ТипыРесурсов ТР ON (РТР.КодТипаРесурса = ТР.КодТипаРесурса) " );
				sQuery.Append( "INNER JOIN КатегорииТиповРесурсов КТР ON (КТР.КодКатегорииТипаРесурса = ТР.КодКатегорииТипаРесурса)" );
				sQuery.Append( string.Format( "WHERE РТР.КодРесурса = {0}", _Parent ) );

				Env.Resources.Find( sQuery.ToString(), tempDt );

				if( sourceTable.Rows.Count == 0 )
				{
					foreach( DataRow row in tempDt.Rows )
					{
						sourceTable.ImportRow( row );
					}
				}
				else
				{
					if( tempDt.Rows.Count > 0 )
					{
						DataRow parentRow = tempDt.Rows[ 0 ];
						DataRow sourceRow = sourceTable.Rows[ 0 ];

						if( sourceRow["КодКатегорииТипаРесурса"] != parentRow["КодКатегорииТипаРесурса"] )
						{
							foreach( DataRow row in tempDt.Rows )
							{
								sourceTable.ImportRow( row );
							}
						}
					}
				}
			}
		}


		/// <summary>
		/// Формирует список типов для заданного ресурса
		/// </summary>
		/// <returns>Результирующая таблица</returns>
		public DataTable GetResourceTypesList()
		{
			DataTable dt = new DataTable();
			StringBuilder sQuery = new StringBuilder();

			sQuery.Append( "SELECT РТР.КодРесурса, РТР.КодТипаРесурса, ТР.ТипРесурса, ТР.КодКатегорииТипаРесурса, КТР.КатегорияТипаРесурса, 1 AS AllowDelete " );
			sQuery.Append( "FROM РесурсыТипыРесурсов РТР " );
			sQuery.Append( "INNER JOIN ТипыРесурсов ТР ON (РТР.КодТипаРесурса = ТР.КодТипаРесурса) " );
			sQuery.Append( "INNER JOIN КатегорииТиповРесурсов КТР ON (КТР.КодКатегорииТипаРесурса = ТР.КодКатегорииТипаРесурса)" );
			sQuery.Append( string.Format( "WHERE РТР.КодРесурса = {0}", _ID ) );

			Env.Resources.Find( sQuery.ToString(), dt );
			AppendParentResourceTypes( dt );

			return dt;
		}


		/// <summary>
		/// Проверяет существует ли заданный тип ресурса у текущего объекта
		/// </summary>
		/// <param name="resourceTypeId">Исходный идентификатор типа ресурса</param>
		/// <returns>Результирующий флаг</returns>
		public bool ExistsResourceType( int resourceTypeId )
		{
			DataTable tempTable = new DataTable();
			StringBuilder sQuery = new StringBuilder();
			sQuery.Append( String.Format( "SELECT * FROM РесурсыТипыРесурсов WHERE (КодРесурса = {0}) AND (КодТипаРесурса = {1})", _ID, resourceTypeId ) );
			Env.Resources.Find( sQuery.ToString(), tempTable );
			return ( tempTable.Rows.Count > 0 );
		}


		/// <summary>
		/// Добавляет тип ресурса
		/// </summary>
		/// <param name="resourceTypeId"></param>
		public void AppendResourceType( int resourceTypeId )
		{
			StringBuilder sQuery = new StringBuilder();
			sQuery.Append( "INSERT INTO РесурсыТипыРесурсов (КодРесурса, КодТипаРесурса) " );
			sQuery.Append( String.Format( "VALUES ({0}, {1})", _ID, resourceTypeId ) );
			Env.Resources.ExecuteScalar( sQuery.ToString() );
		}


		/// <summary>
		/// Производит удаление заданного типа ресурса
		/// </summary>
		/// <param name="resourceTypeId">Идентификатор типа ресурса</param>
		public void DeleteResourceType( int resourceTypeId )
		{
			StringBuilder sQuery = new StringBuilder();
			sQuery.Append( "DELETE FROM РесурсыТипыРесурсов " );
			sQuery.Append( String.Format( "WHERE (КодРесурса = {0}) AND (КодТипаРесурса = {1})", _ID, resourceTypeId ) );
			Env.Resources.ExecuteScalar( sQuery.ToString() );
		}

		#region Loading

		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Resources.Find( "SELECT * FROM " + tabel4load + " (nolock) WHERE КодРесурса=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		private void LoadPersonResource()
		{
			if( _PersonID == string.Empty )
				return;
			DataTable dt = new DataTable();
			StringBuilder sQuery = new StringBuilder();
			sQuery.Append( string.Format( "SELECT * FROM РесурсыЛица (nolock) WHERE РесурсыЛица.КодРесурса = {0} AND ( ", _ID ) );

			StringCollection persons = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _PersonID );
			foreach( string person in persons )
			{
				if( persons[ 0 ] != person )
					sQuery.Append( ( ( _IsCriteriaAnd == "true" ) ? " AND " : " OR " ) );
				sQuery.Append( string.Format( "РесурсыЛица.КодЛица = {0}", person ) );
			}
			sQuery.Append( ")" );

			Env.Resources.Find( sQuery.ToString(), dt );

			if( dt.Rows.Count != 1 )
			{
				//throw new Exception(string.Format("Неудачный поиск РесурсаЛица(КодРесурса:{0}; КодЛица:{1})", _ID, _PersonID));
				PersonResource pr = new PersonResource( Kesco.Lib.Web.Entities.Entity.GetNewID() );
				props[ "PersonResource" ] = pr._PersonResourceCode;
			}
			else
			{
				PersonResource pr = new PersonResource( dt.Rows[ 0 ][ "КодРесурсаЛица" ].ToString() );
				props[ "PersonResource" ] = pr._PersonResourceCode;
			}
		}


		public override void LoadChildren()
		{
			DataTable dt = new DataTable();
			Env.Resources.Find( "SELECT * FROM Ресурсы (nolock) WHERE Parent=" + _ID, dt );

			Resource child;
			string s = "";
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				s += " " + dt.Rows[ i ][ "КодРесурса" ].ToString();
				child = new Resource( dt.Rows[ i ][ "КодРесурса" ].ToString() );
				child.Populate( dt.Rows[ i ], DefaultMapping );
			}

			props[ "children" ] = s;
		}


		public override void LoadParents()
		{
			DataTable dt = new DataTable();
			Env.Resources.Find( "SELECT * FROM Ресурсы (nolock) WHERE L<" + _L + " AND R>" + _R, dt );

			Resource parent;
			string s = "";
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				s += " " + dt.Rows[ i ][ "КодРесурса" ].ToString();
				parent = new Resource( dt.Rows[ i ][ "КодРесурса" ].ToString() );
				parent.Populate( dt.Rows[ i ], DefaultMapping );
			}

			props[ "parents" ] = s;
		}


		public void LoadExUnits()
		{
			DataTable dt = new DataTable();
			Env.Resources.Find( "SELECT * FROM ЕдиницыИзмеренияДополнительные WHERE КодРесурса=" + _ID, dt );

			RcExUnit exu;
			StringCollection col = new StringCollection();
			StringCollection col2 = new StringCollection();
			if( _Unit.Length > 0 ) col2.Add( _Unit );
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				exu = new RcExUnit( dt.Rows[ i ][ "КодЕдиницыИзмеренияДополнительной" ].ToString() );
				exu.Populate( dt.Rows[ i ], RcExUnit.DefaultMapping );
				col.Add( exu._ID );
				col2.Add( exu._Unit );
			}

			props[ "exUnits" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
			props[ "units" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col2 );
		}


		public void LoadRights()
		{
			if( New ) //надо справшивать у родителя
			{
				props[ "#rights" ] = Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str( true );
				props[ "editable" ] = Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str( true );
				return;
			}
			ArrayList users = new ArrayList();
			StringCollection col = new StringCollection();
			DataTable dt = new DataTable();
			Env.Resources.Find( "sp_СотрудникиРесурсы " + _ID, dt );
			Right rt;

			foreach( DataRow row in dt.Rows )
			{
				//rights.Add(new Right2(row[]))
				if( users.Contains( row[ "КодСотрудника" ] ) &&
					row[ "МожетДаватьПрава" ].ToString().Equals( "0" ) ) continue;

				rt = new Right( ( ID * 10000 + (int) row[ "КодСотрудника" ] ).ToString() );
				rt.Populate( row, Right.DefaultMapping );

				if( !users.Contains( rt._User ) )
				{
					col.Add( rt._ID );
					users.Add( rt._User );
				}
			}

			props[ "#rights" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );

		}


		public void LoadEditable()
		{
			props[ "editable" ] = Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str( module.ExecuteScalar( "SELECT КодРесурса FROM " + tabel4save + " WHERE КодРесурса=" + _ID ) != null );
		}


		public void LoadAdminable()
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			string _user = p._CurrentEmployee;
			bool adminable = false;
			foreach( Right r in Rights )
				if( r._User.Equals( _user ) && r.Admin )
				{
					adminable = true;
					break;
				}

			props[ "adminable" ] = Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str( adminable );
		}

		#endregion

		#region Direct DB affecting

		public void RemoveRight( string _user )
		{
			DataTable dt = new DataTable();
			props.Remove( "rights" );
			props.Remove( "editable" );

			Env.Resources.Find( "DELETE ПраваРесурсы WHERE КодРесурса=" + _ID + " AND КодСотрудника=" + _user, dt );
		}


		public void AddRight( string user )
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			DataTable dt = new DataTable();
			props.Remove( "rights" );
			props.Remove( "editable" );

			string query = "INSERT ПраваРесурсы(КодРесурса,КодСотрудника,Изменил,Изменено) " +
				"VALUES(" + _ID + "," + user + "," + p._CurrentEmployee + ",GetUtcDate())";

			Env.Resources.Find( query, dt );
		}


		public void Delete( string _heir, Web.V3.Page page )
		{
			if( _heir.Length == 0 ) _heir = "-1";
			SqlConnection conn = new SqlConnection( Env.Corporate.ConnectionString );
			conn.Open();
			SqlCommand cmd = new SqlCommand( "master.dbo.sp_Delete_Ресурс", conn );
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.Add( "@КодРесурсаУдаляемого", int.Parse( _ID ) );
			cmd.Parameters.Add( "@КодРесурсаЗамещающего", int.Parse( _heir ) );
			cmd.Parameters.Add( "@Выполнить", 1 );
		    try
		    {
		        cmd.ExecuteNonQuery();
		    }
		    catch (Exception ex)
		    {
                Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException("Ошибка удаления", ex, cmd));
		        page.V3CS_Alert("Ошибка удаления!\n" + ex.Message);
		    }
		    finally
		    {
		        conn.Close();
		    }
		}

		#endregion

		public override void Save()
		{
			DataTable dt = new DataTable();
			Env.Resources.Find( SaveCommandText, dt );
			if( dt.Rows.Count == 1 ) ChangeID( dt.Rows[ 0 ][ 0 ].ToString() );
		}


		protected override void RenderCmdTextSave( StringWriter w )
		{
			//w.Write("BEGIN TRAN");
			w.Write( "\nDECLARE  @id int" );

			if( New )
			{
				RenderCmdTextInsert( w );
			}
			else
			{
				if( _PersonResourceID == string.Empty )
					_DefaultUnitScale = _UnitScale;
				w.Write( "\nSET  @id={0}", _ID );
				RenderCmdTextUpdate( w );
			}

			w.Write( "\n" );
			RenderCmdTextSaveExUnits( w );
			if( New )
				RenderCmdTextSavePersonResource( w );

			w.Write( "\n\nSELECT @id" );
			//w.Write("\n\nCOMMIT TRAN");
		}


		protected override void RenderCmdTextInsert( StringWriter w )
		{
			int n = 0;
			int colpos = -1;

			w.WriteLine( "\nINSERT {0}(", tabel4save );
			colpos = w.GetStringBuilder().Length;
			w.Write( "\n) VALUES (" );
			RenderCmdTextInsertUpdateParameters( w, ref colpos, ref n );
			w.Write( ")\nSET @id=@@IDENTITY" );

			modifiedCounter += n;
		}


		protected override void RenderCmdTextUpdate( StringWriter w )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nUPDATE {0} SET", tabel4save );
			RenderCmdTextInsertUpdateParameters( w, ref colpos, ref n );
			w.Write( "\nWHERE КодРесурса=@id" );

			if( n > 0 ) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos; //откатываем
		}


		protected override void RenderCmdTextInsertUpdateParameters( StringWriter w, ref int colpos, ref int n )
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			if( IsPropModified( "name" ) )
				RenderCmdTextParameter( w, ref colpos, ref n, "РесурсРус", _Name, "st" );
			if( IsPropModified( "nameLat" ) || _NameLat.Equals( "" ) )
				RenderCmdTextParameter( w, ref colpos, ref n, "РесурсЛат", _NameLat, "st" );
			RenderCmdTextParameter( w, ref colpos, ref n, "РесурсRL", _Name + " " + _NameLat, "st" );
			if( IsPropModified( "unit" ) )
				RenderCmdTextParameter( w, ref colpos, ref n, "КодЕдиницыИзмерения", _Unit );
			//-----------------
			if( ( _PersonResourceID == null || _PersonResourceID == string.Empty || int.Parse( _PersonResourceID ) < 1 ) && IsPropModified( "defaultScale" ) )
			{
				if( int.Parse( _DefaultUnitScale ) < nMinScale || int.Parse( _DefaultUnitScale ) > nMaxScale )
					throw new Exception( string.Format( "Точность должна находится в диапазоне от {0} до {1}", nMinScale, nMaxScale ) );
				RenderCmdTextParameter( w, ref colpos, ref n, "Точность", _DefaultUnitScale );
			}
			//-----------------
			if( IsPropModified( "specNDS" ) )
				RenderCmdTextParameter( w, ref colpos, ref n, "СпецНДС", _SpecNDS );
			if( IsPropModified( "aktsizGroup" ) )
				RenderCmdTextParameter( w, ref colpos, ref n, "КодВидаПодакцизногоТовара", _AktsizGroup );
			if( IsPropModified( "parent" ) && _Parent.Length > 0 )
				RenderCmdTextParameter( w, ref colpos, ref n, "Parent", _Parent );
			if( IsPropModified( "l" ) )
				RenderCmdTextParameter( w, ref colpos, ref n, "L", _L );
			if( IsPropModified( "r" ) )
				RenderCmdTextParameter( w, ref colpos, ref n, "R", _R );
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменил", p._CurrentEmployee ); //добавляем всегда
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменено", "GetUTCDate()" ); //добавляем всегда

			n -= 3;
		}


		private void RenderCmdTextSaveExUnits( StringWriter w )
		{
			//типовая процедура сохранения позиций

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( props.ContainsKey( "exUnits" ) ? props[ "exUnits" ] : "" ); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _ExUnits ); //inserted

			foreach( string _exUnit in del )
				if( !ins.Contains( _exUnit ) )
					RenderCmdTextSaveExUnitDelete( w, _exUnit );
			foreach( string _exUnit in ins )
				if( del.Contains( _exUnit ) ) RenderCmdTextSaveExUnitUpdate( w, _exUnit );
				else RenderCmdTextSaveExUnitInsert( w, _exUnit );
		}


		private void RenderCmdTextSavePersonResource( StringWriter w )
		{
			if( !New )
			{
				if( _PersonResourceID != string.Empty )
					RenderCmdTextSavePersonResourceUpdate( w, _PersonResourceID );
			}
			//	else
			//	{
			//		if (_PersonID != string.Empty)
			//			RenderCmdTextSavePersonResourceInsert(w, _PersonResourceID);
			//	}
		}


		private void RenderCmdTextSavePersonResourceInsert( StringWriter w, string _PersonResourceID )
		{
			if( _PersonResourceID == null || _PersonResourceID.Length == 0 )
				return;

			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nINSERT [dbo].[РесурсыЛица](" );
			colpos = w.GetStringBuilder().Length;
			w.Write( "\n)VALUES(" );
			RenderCmdTextPersonResourceInsertUpdateParameters( w, ref colpos, ref n, _PersonResourceID );
			w.Write( ")" );

			if( n > 0 ) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos;
		}


		private void RenderCmdTextSavePersonResourceUpdate( StringWriter w, string _PersonResourceID )
		{
			if( _PersonResourceID == null || _PersonResourceID.Length == 0 )
				return;

			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nUPDATE [dbo].[РесурсыЛица] SET" );
			RenderCmdTextPersonResourceInsertUpdateParameters( w, ref colpos, ref n, _PersonResourceID );
			w.Write( "\nWHERE [dbo].[РесурсыЛица].[КодРесурсаЛица]=" + _PersonResourceID );

			if( n == 0 )
				w.GetStringBuilder().Length = pos; //отменяем чего записали
			else
				modifiedCounter += n;
		}


		private const int nMaxScale = 8;
		private const int nMinScale = 0;


		private void RenderCmdTextPersonResourceInsertUpdateParameters( StringWriter w, ref int colpos, ref int n, string _PersonResourceID )
		{
			PersonResource perRes = new PersonResource( _PersonResourceID );
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter( w, ref colpos, ref n, "КодРесурса", "@id" );
			RenderCmdTextParameter( w, ref colpos, ref n, "КодЛица", ( int.Parse( _PersonResourceID ) > 0 ) ? perRes._PersonCode : _PersonID );
			string _insScale = ( int.Parse( _PersonResourceID ) > 0 ) ? perRes._Scale : _UnitScale;
			if( int.Parse( _insScale ) < nMinScale || int.Parse( _insScale ) > nMaxScale )
				throw new Exception( string.Format( "Точность должна находится в диапазоне от {0} до {1}", nMinScale, nMaxScale ) );
			RenderCmdTextParameter( w, ref colpos, ref n, "Точность", _insScale );

			RenderCmdTextParameter( w, ref colpos, ref n, "Изменил", p._CurrentEmployee ); //добавляем всегда
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменено", "GetUTCDate()" ); //добавляем всегда

			n -= 3;
		}


		private void RenderCmdTextSaveExUnitInsert( StringWriter w, string _exUnit )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nINSERT vwЕдиницыИзмеренияДополнительные(" );
			colpos = w.GetStringBuilder().Length;
			w.Write( "\n)VALUES(" );
			RenderCmdTextExUnitInsertUpdateParameters( w, ref colpos, ref n, _exUnit );
			w.Write( ")" );

			if( n > 0 )
				modifiedCounter += n;
			else
				w.GetStringBuilder().Length = pos;
		}


		private void RenderCmdTextSaveExUnitUpdate( StringWriter w, string _exUnit )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nUPDATE vwЕдиницыИзмеренияДополнительные SET" );
			RenderCmdTextExUnitInsertUpdateParameters( w, ref colpos, ref n, _exUnit );
			w.Write( "\nWHERE КодЕдиницыИзмеренияДополнительной=" + _exUnit );

			if( n == 0 )
				w.GetStringBuilder().Length = pos; //отменяем чего записали
			else
				modifiedCounter += n;
		}


		private void RenderCmdTextExUnitInsertUpdateParameters( StringWriter w, ref int colpos, ref int n, string _exUnit )
		{
			RcExUnit exUnit = new RcExUnit( _exUnit );
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter( w, ref colpos, ref n, "КодРесурса", "@id" );
			if( exUnit.IsPropModified( "unit" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодЕдиницыИзмерения", exUnit._Unit );
			if( exUnit.IsPropModified( "scale" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Точность", exUnit._Scale );
			if( exUnit.IsPropModified( "amount" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КоличествоЕдиниц", exUnit._Amount );
			if( exUnit.IsPropModified( "equivalent" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КоличествоЕдиницОсновных", exUnit._Equivalent );
			if( exUnit.IsPropModified( "wg" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "МассаБрутто", exUnit._WeightGross );

			RenderCmdTextParameter( w, ref colpos, ref n, "Изменил", p._CurrentEmployee ); //добавляем всегда
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменено", "GetUTCDate()" ); //добавляем всегда

			n -= 3;
		}


		private void RenderCmdTextSaveExUnitDelete( StringWriter w, string _exUnit )
		{
			w.Write( "\nDELETE vwЕдиницыИзмеренияДополнительные WHERE КодЕдиницыИзмеренияДополнительной=" + _exUnit );
			modifiedCounter++;
		}


		public void SetParent( Resource parent )
		{
			if( parent._ID.Length == 0 ) throw new Exception( string.Format( "Перемещение ресурса '{0}' на верхний уровень невозможно!", Name ) );
			if( _Parent.Length == 0 ) throw new Exception( string.Format( "Перемещение ресурса '{0}' невозможно!", Name ) );
			if( !Editable ) throw new Exception( string.Format( "У Вас нет прав на редактирование ресурса '{0}'.\nПеремещение ресурса '{0}' невозможно!", Name ) );
			if( !parent.Editable ) throw new Exception( string.Format( "У Вас нет прав на редактирование ресурса '{0}'.\nПеремещение ресурса '{1}' невозможно!", parent.Name, Name ) );
			if( parent.ChildOf( _ID ) ) throw new Exception( string.Format( "Ресурс '{0}' является дочерним по отношению к ресурсу '{1}'.\nПеремещение ресурса '{1}' невозможно!", parent.Name, Name ) );

			StringBuilder cmd = new StringBuilder();
			cmd.AppendFormat( "UPDATE {0} SET Parent={1} WHERE КодРесурса={2}", tabel4save, parent._ID, _ID );

			module.ExecuteScalar( cmd.ToString() );
		}


		public void SetBrother( Resource brother )
		{
			if( !Editable ) throw new Exception( string.Format( "У Вас нет прав на редактирование ресурса '{0}'.\nПеремещение ресурса '{0}' невозможно!", Name ) );

			// тригер перебрасывает индексы после поста, поэтому перед вставкой делаю изменение родителя в отдельном посте
			/*
			if(!_Parent.Equals(brother._Parent))
			{	
				if (brother._Parent.Length==0) throw new Exception(string.Format("Нельзя перенести ресурс {0} в корень дерева",Name));
				Resource parentResource = new Resource(brother._Parent);
				SetParent(parentResource);
			}
			*/
			StringBuilder cmd = new StringBuilder();
			cmd.AppendFormat( "UPDATE {0} SET L={1} WHERE КодРесурса={2}", tabel4save, brother._L, _ID );

			module.ExecuteScalar( cmd.ToString() );
		}


		static Resource()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодРесурса", "id" );
			defaultMapping.Add( "РесурсРус", "name" );
			defaultMapping.Add( "РесурсЛат", "nameLat" );
			defaultMapping.Add( "РесурсRL", "nameRusLat" );
			defaultMapping.Add( "КодЕдиницыИзмерения", "unit" );
			defaultMapping.Add( "КодВидаПодакцизногоТовара", "aktsizGroup" );
			defaultMapping.Add( "Точность", "defaultScale" );
			defaultMapping.Add( "СпецНДС", "specNDS" );
			defaultMapping.Add( "Parent", "parent" );
			defaultMapping.Add( "L", "l" );
			defaultMapping.Add( "R", "r" );
			defaultMapping.Add( "Изменил", "editor" );
			defaultMapping.Add( "Изменено", "edited" );

		}


		public Resource( string id ) : base( id, "Resource", Env.Resources )
		{
			if( New ) _PersonResourceID = Kesco.Lib.Web.Entities.Entity.GetNewID();
			ContextLiver = true;
		}


		public class PersonResource : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}

			public string _ResourceCode
			{
				get { return GetProp( "ResourceCode" ); }
				set { SetProp( "ResourceCode", value ); }
			}

			public string _PersonCode
			{
				get { return GetProp( "PersonCode" ); }
				set { SetProp( "PersonCode", value ); }
			}

			public string _Scale
			{
				get { return GetProp( "Scale" ); }
				set { SetProp( "Scale", value ); }
			}

			public string _PersonResourceCode
			{
				get { return GetProp( "PersonResourceCode" ); }
				set { SetProp( "PersonResourceCode", value ); }
			}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Env.Resources.Find( "SELECT * FROM [Справочники]..[РесурсыЛица] WHERE [Справочники]..[РесурсыЛица].[КодРесурсаЛица]=" + _ID, dt );
				if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
				else props[ "unavailable" ] = "1";
			}


			public static string GetIDByResoureAndPerson( string ResourceID, string PersonID )
			{
				StringBuilder sQuery = new StringBuilder();
				sQuery.Append( "SELECT КодРесурсаЛица " );
				sQuery.Append( "FROM [Справочники]..[РесурсыЛица] T0 " );
				sQuery.Append( string.Format( "WHERE КодЛица = {0} AND КодРесурса = {1} ", PersonID, ResourceID ) );

				DataTable dt = new DataTable();
				Env.Resources.Find( sQuery.ToString(), dt );

				return ( dt.Rows.Count == 1 ) ? dt.Rows[ 0 ][ 0 ].ToString() : string.Empty;
			}


			public static void LinkWithPerson( string resID, string personID, string scale )
			{
				StringBuilder sQuery = new StringBuilder();

				sQuery.Append( "INSERT INTO РесурсыЛица " );
				sQuery.Append( "(КодРесурса, КодЛица, Точность) " );
				sQuery.Append( string.Format( "VALUES ('{0}', '{1}', {2}) ", resID, personID, scale ) );

				Env.Resources.ExecuteScalar( sQuery.ToString() );
			}


			/// <summary>
			/// Возвращает набор данных о лицах, использующих заданный ресурс
			/// </summary>
			/// <param name="resId">Исходный идентификатор ресурса</param>
			/// <returns>Результирующий набор данных</returns>
			public static DataSet GetPersonsByResourceId( int resId )
			{
				DataSet result = new DataSet();
				DataTable dt = new DataTable("РесурсыЛица");

				StringBuilder sQuery = new StringBuilder();
				sQuery.Append( "SELECT T1.Кличка, T1.КодЛица, T0.Точность, T0.КодРесурсаЛица " );
				sQuery.Append( "FROM РесурсыЛица T0 (nolock)" );
				sQuery.Append( "INNER JOIN vwЛица T1 (nolock) ON T0.КодЛица = T1.КодЛица " );
				sQuery.Append( string.Format( "WHERE T0.КодРесурса = {0} ", resId ) );
				sQuery.Append( "ORDER BY Кличка ASC" );
				Env.Resources.Find( sQuery.ToString(), dt );

				result.Tables.Add(dt);
				return result;
			}


			/// <summary>
			/// Производит обновление записи РесурсыЛица
			/// </summary>
			/// <param name="resPersonId">Идентификатор исходной записи</param>
			/// <param name="scale">Исходная точность</param>
			/// <param name="editor">Изменил</param>
			public static void UpdateResoursePersonScale( int resPersonId, byte scale, int editor )
			{
				StringBuilder sQuery = new StringBuilder();
				sQuery.Append( "UPDATE [Справочники]..[РесурсыЛица] " );
				sQuery.Append( string.Format( " SET [Точность] = {0}, ", scale ) );
				sQuery.Append( string.Format( " [Изменил] = {0}, ", editor ) );
				sQuery.Append( " [Изменено] = GetUTCDate() " );
				sQuery.Append( string.Format( " WHERE  КодРесурсаЛица = {0} ", resPersonId ) );
				Env.Resources.ExecuteScalar( sQuery.ToString() );
			}


			static PersonResource()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодРесурсаЛица", "PersonResourceCode" );
				defaultMapping.Add( "КодРесурса", "ResourceCode" );
				defaultMapping.Add( "КодЛица", "PersonCode" );
				defaultMapping.Add( "Точность", "Scale" );

				defaultMapping.Add( "Изменил", "editor" );
				defaultMapping.Add( "Изменено", "edited" );
			}


			public PersonResource( string id ) : base( id, "RcPersonResource", Env.Resources )
			{
				ContextLiver = true;
			}


			public override void RenderCmdTextDelete( StringWriter w )
			{
				w.Write( string.Format( "DELETE FROM [Справочники]..[РесурсыЛица] WHERE [Справочники]..[РесурсыЛица].[КодРесурсаЛица] = {0}", _ID ) );
			}
		}
	}
}