using System.Data;
using System.Collections.Specialized;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Themes
{
	public class Theme : Kesco.Lib.Web.Entities.Entity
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
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( "SELECT * FROM vwТемыЛиц WHERE КодТемыЛица=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ strPropUnavailable ] = strValTrue;
		}


		static Theme()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодТемыЛица", "id" );
			defaultMapping.Add( "ТемаЛица", "name" );
			defaultMapping.Add( "Parent", "parent" );
			defaultMapping.Add( "L", "l" );
			defaultMapping.Add( "R", "r" );
			defaultMapping.Add( "Изменил", "editor" );
			defaultMapping.Add( "Изменено", "edited" );
		}


		public Theme( string id ) : base( id, "Theme", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
		}
	}
}