using System;
using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class Types : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public string _CatalogId
		{
			get { return GetProp( "catalogid" ); }
		}

		public string _Themeid
		{
			get { return GetProp( "themeid" ); }
		}

		public V2.Persons.Catalog CatalogId
		{
			get { return _CatalogId.Length == 0 ? null : new V2.Persons.Catalog( _CatalogId ); }
		}

		public V2.Persons.Theme Themeid
		{
			get { return _Themeid.Length == 0 ? null : new V2.Persons.Theme( _Themeid ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM “ипыЋиц WHERE  од“ипаЋица=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ strPropUnavailable ] = strValTrue;
		}


		static Types()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( " од“ипаЋица", "id" );
			defaultMapping.Add( " од аталога", "catalogid" );
			defaultMapping.Add( " од“емыЋица", "themeid" );
		}


		public Types( string id ) : base( id, "Types", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
		}
	}
}