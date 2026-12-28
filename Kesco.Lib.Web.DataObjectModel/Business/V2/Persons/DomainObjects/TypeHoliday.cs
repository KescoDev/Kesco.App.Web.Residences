using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class TypeHoliday : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		//public string Name	{get{return _Name;}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM ВидыОтпусков WHERE КодВидаОтпуска=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static TypeHoliday()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодВидаОтпуска", "id" );
			defaultMapping.Add( "ВидОтпуска", "name" );
		}


		public TypeHoliday( string id ) : base( id, "TypeHoliday", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}