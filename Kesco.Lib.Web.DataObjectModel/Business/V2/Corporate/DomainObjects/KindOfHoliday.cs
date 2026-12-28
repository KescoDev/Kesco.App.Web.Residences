using System.Collections.Specialized;
using System.Data;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class KindOfHoliday : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _Name			{get{return GetProp("name");}}
		public string _NameLat		{get{return GetProp("namelat");}}

		public string Name
		{
			get
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				if( p._CurrentEmployee.Length > 0 && !p.CurrentEmployee.Unavailable )
				{
					if( p.CurrentEmployee._Language.Equals( "ru" ) )
						return _Name;
					else
						return _NameLat;
				}
				else return _Name;
			}
		}

		private NameValueCollection colKindHolidays = null;

		public NameValueCollection ColKindHolidays
		{
			get
			{
				if( colKindHolidays == null )
				{
					colKindHolidays = new NameValueCollection();
					DataTable dt = new DataTable();
					Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( "SELECT КодВидаОтпуска, " + ( ( !IsRusLocal ) ? "ВидОтпускаLat" : "ВидОтпуска" ) + ( ( !IsRusLocal ) ? "" : " + ISNULL(' [' + NULLIF(Примечание,'') + ']','')" ) + " ВидОтпуска FROM ВидыОтпуска", dt );
					foreach( DataRow row in dt.Rows )
						colKindHolidays.Add( row[ 0 ].ToString(), row[ 1 ].ToString() );
				}
				return colKindHolidays;
			}
		}

		public bool IsRusLocal
		{
			get
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

				if( p._CurrentEmployee.Length > 0 && !p.CurrentEmployee.Unavailable )
				{
					if( p.CurrentEmployee._Language.Equals( "ru" ) )
						return true;
					else
						return false;
				}

				return true;
			}
		}

		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( "SELECT * FROM ВидыОтпуска WHERE КодВидаОтпуска=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static KindOfHoliday()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодВидаОтпуска", "id" );
			defaultMapping.Add( "ВидОтпуска", "name" );
			defaultMapping.Add( "ВидОтпускаLat", "namelat" );
		}


		public KindOfHoliday( string id ) : base( id, "KindHoliday", Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ContextLiver = true;
		}
		public KindOfHoliday() 
		{
			
		}
	}
}