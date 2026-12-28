using System.Data;
using System.Collections.Specialized;
using System.Text;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	public class StavkaNds : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public string _Name			{get{return GetProp("name");}		set{SetProp("name",value);}}
		public string _NameLat		{get{return GetProp("namelat");}	set{SetProp("namelat",value);}}
		public string _Area			{get{return GetProp("area");}		set{SetProp("area",value);}}
		public string _Value		{get{return GetProp("value");}		set{SetProp("value",value);}}
		public decimal Value		{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Value);}}
		public string _Priority		{get{return GetProp("priority");}	set{SetProp("priority",value);}}
		public string _ValidAtFrom      {get { return GetProp("validatFrom"); } set { SetProp("validatFrom", value); } }
		public string _ValidAtTo      {get { return GetProp("validatTo"); } set { SetProp("validatTo", value); } }


		/// <summary>
		/// sum + nds = total
		/// </summary>
		public string GetNdsFromTotal( string total )
		{
			decimal ttl = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( total ); //сумма с НДС
			decimal s = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Value ); //ставка НДС

			decimal n = ttl * s / ( 1 + s );

			return Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( n, 0 );
		}


		/// <summary>
		/// sum + nds = total
		/// </summary>
		public string GetNdsFromSum( string sum )
		{
			decimal sm = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( sum ); //сумма с НДС
			decimal s = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Value ); //ставка НДС

			decimal n = sm * s;

			return Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( n, 0 );
		}


		public static string FindCodeByName( string sName )
		{
			NameValueCollection ndsItems = new NameValueCollection();
			StavkaNds.FillItems( ndsItems );
			foreach( string key in ndsItems )
			{
				if( sName == ndsItems[ key ] )
					return key;
			}

			return string.Empty;
		}


		public string ValueInPercent
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Value, 0 ) * 100, 0 ); }
		}


		public static void FillItems( NameValueCollection items, int regionID )
		{
			FillItems( items, regionID, false );
		}


		public static void FillItems( NameValueCollection items )
		{
			FillItems( items, 0, true );
		}


		public static void FillItems( NameValueCollection items, int regionID, bool all )
		{
			DataTable dt = new DataTable();

			StringBuilder b = new StringBuilder();
			b.Append( "SELECT * FROM СтавкиНДС" );
			if( !all ) b.AppendFormat( " WHERE (КодТерритории IS NULL OR КодТерритории ={0})", regionID );
			b.Append( " ORDER BY Приоритет" );
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( b.ToString(), dt );

			StavkaNds s;
			foreach( DataRow row in dt.Rows )
			{
				s = new StavkaNds( row[ "КодСтавкиНДС" ].ToString() );
				s.Populate( row, defaultMapping );
				items.Add( s._ID, s._Name );
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(@"
SELECT  КодСтавкиНДС, СтавкаНДС, СтавкаНДСЛат, КодТерритории, 
        Величина, Приоритет, 
        ДействуетС, ISNULL(ДействуетДо,'20500101') ДействуетДо
FROM    СтавкиНДС
WHERE   КодСтавкиНДС=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static StavkaNds()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодСтавкиНДС", "id" );
			defaultMapping.Add( "СтавкаНДС", "name" );
			defaultMapping.Add( "СтавкаНДСЛат", "namelat" );
			defaultMapping.Add( "КодТерритории", "area" );
			defaultMapping.Add( "Величина", "value" );
			defaultMapping.Add( "Приоритет", "priority" );			
			defaultMapping.Add("ДействуетС", "validatFrom");
			defaultMapping.Add("ДействуетДо", "validatTo");
		}


		public StavkaNds( string id ) : base( id, "StavkaNds", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}