using System.Data;
using System.Collections.Specialized;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Buh
{
	public class DirOU : Kesco.Lib.Web.Entities.Entity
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

		public string _Table
		{
			get { return GetProp( "tbl" ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Buh.Find( "SELECT * FROM СправочникиОУ WHERE КодСправочникаОУ=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ strPropUnavailable ] = strValTrue;
		}


		static DirOU()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодСправочникаОУ", "id" );
			defaultMapping.Add( "Справочник", "name" );
			defaultMapping.Add( "Таблица", "tbl" );
		}


		public DirOU( string id ) : base( id, "DirOU", Kesco.Lib.Web.DataObjectModel.Env.Buh )
		{
		}

	}
}