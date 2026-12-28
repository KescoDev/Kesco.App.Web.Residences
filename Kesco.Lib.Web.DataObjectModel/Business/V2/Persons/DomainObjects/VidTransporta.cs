using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	public class VidTransporta : Kesco.Lib.Web.Entities.Entity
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


		public static void FillItems( NameValueCollection items )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM ВидыТранспорта ORDER BY ВидТранспорта", dt );

			VidTransporta v;
			foreach( DataRow row in dt.Rows )
			{
				v = new VidTransporta( row[ "КодВидаТранспорта" ].ToString() );
				v.Populate( row, defaultMapping );
				items.Add( v._ID, v._Name );
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM ВидыТранспорта WHERE КодВидаТранспорта=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static VidTransporta()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодВидаТранспорта", "id" );
			defaultMapping.Add( "ВидТранспорта", "name" );
		}


		public VidTransporta( string id ) : base( id, "VidTransporta", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}