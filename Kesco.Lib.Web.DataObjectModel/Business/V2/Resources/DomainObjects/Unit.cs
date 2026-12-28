using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	public class Unit : Kesco.Lib.Web.Entities.Entity
	{
		public const string SysIdOsnUnit = "10000001";
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public const string _Tonna = "2";

		public string _SymbolRus
		{
			get { return GetProp( "symbolRus" ); }
		}

		public string _SymbolLat
		{
			get { return GetProp( "symbolLat" ); }
		}

		public string _Name
		{
			get { return GetProp( "name" ); }
		}

		public string _Group
		{
			get { return GetProp( "group" ); }
		}

		public string _Coef
		{
			get { return GetProp( "coef" ); }
		}

		public string _Okei
		{
			get { return GetProp( "okei" ); }
		}


		public string Name
		{
			get { return _Name; }
		}

		public string SymbolRus
		{
			get { return _SymbolRus; }
		}

		public string SymbolLat
		{
			get { return _SymbolLat; }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Resources.Find( "SELECT * FROM ≈диницы»змерени€ WHERE  од≈диницы»змерени€=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		public Resource.RcExUnit getExUnit( Resource r )
		{
			return getExUnit( r._ID );
		}


		public Resource.RcExUnit getExUnit( string resourceID )
		{
			Resource.RcExUnit eu = null;
			SqlCommand cm = new SqlCommand( "SELECT  од≈диницы»змерени€ƒополнительной FROM ≈диницы»змерени€ƒополнительные WHERE  од–есурса={0} AND  од≈диницы»змерени€={1}", new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_person ) );
			cm.CommandText = string.Format( cm.CommandText, resourceID, this._ID );
			cm.Connection.Open();
			SqlDataReader dr = cm.ExecuteReader();
			if( dr.Read() )
				eu = new Resource.RcExUnit( dr[ 0 ].ToString() );
			dr.Close();
			cm.Connection.Close();
			return eu;
		}


		static Unit()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( " од≈диницы»змерени€", "id" );
			defaultMapping.Add( "≈диница–ус", "symbolRus" );
			defaultMapping.Add( "≈диницаЋат", "symbolLat" );
			defaultMapping.Add( "ќписание", "name" );
			defaultMapping.Add( " од√руппы≈диниц", "group" );
			defaultMapping.Add( " оэффициент", "coef" );
			defaultMapping.Add( " одќ ≈»", "okei" );
		}


		public Unit( string id ) : base( id, "RcUnit", Env.Resources )
		{
			ContextLiver = true;
		}
	}
}