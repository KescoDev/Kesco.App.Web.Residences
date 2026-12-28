using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2._SCALA
{
    public class ScaHozOp : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _Name
		{
			get { return GetProp( "name" ); }
			set { SetProp( "name", value ); }
		}

		public string _TypeDocument
		{
			get { return GetProp( "td" ); }
			set { SetProp( "td", value ); }
		}

		public string _Role
		{
			get { return GetProp( "r" ); }
			set { SetProp( "r", value ); }
		}

		public string Name
		{
			get { return _Name; }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			module.Find( "SELECT * FROM vw’озќперацииScala WHERE  од’озќперацииScala=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ strPropUnavailable ] = strValTrue;
		}


		static ScaHozOp()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( " од’озќперацииScala", "id" );
			defaultMapping.Add( "’озќпераци€Scala", "name" );
			defaultMapping.Add( " од“ипаƒокумента", "td" );
			defaultMapping.Add( "–оль", "r" );
		}


		public ScaHozOp( string id ) : base( id, "ScaHozOp", Kesco.Lib.Web.DataObjectModel.Env.Buh )
		{
		}
	}
}