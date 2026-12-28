using System.Collections.Specialized;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class SharedFolder : Kesco.Lib.Web.Entities.Entity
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

		public string _Group
		{
			get { return GetProp( "group" ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Corporate.Find( "SELECT * FROM ОбщиеПапки WHERE КодОбщейПапки=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static SharedFolder()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодОбщейПапки", "id" );
			defaultMapping.Add( "ОбщаяПапка", "name" );
			defaultMapping.Add( "Группа", "group" );
		}


		public SharedFolder( string id ) : base( id, "SharedFolder", Env.Corporate )
		{
			ContextLiver = true;
		}
	}
}