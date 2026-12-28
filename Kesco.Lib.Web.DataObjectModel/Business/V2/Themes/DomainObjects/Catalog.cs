using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Themes
{
	/// <summary>
	/// Каталоги лиц
	/// </summary>
	public class Catalog : Kesco.Lib.Web.Entities.Entity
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


		public string Name
		{
			get { return _Name; }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( "SELECT * FROM vwКаталоги WHERE КодКаталога=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static Catalog()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодКаталога", "id" );
			defaultMapping.Add( "Каталог", "name" );
		}


		public Catalog( string id ) : base( id, "Catalog", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}