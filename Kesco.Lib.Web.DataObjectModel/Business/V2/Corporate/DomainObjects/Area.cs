using System.Collections.Specialized;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class Area : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		/// <summary>
		/// Код территории Россия
		/// </summary>
		public static readonly string RussiaID = "188";


		public string _Name			{get{return GetProp("name");}}
		public string _Caption		{get{return GetProp("caption");}}
		public string _Abbreviation	{get{return GetProp("abbr");}}
        public string _OKSM         { get { return GetProp("oksm"); } }

		public string Name			{get{return _Name;}}
		public string Abbreviation	{get{return _Abbreviation;}}
		public string Caption		{get{return _Caption;}}

		private static StringCollection customsUnion = null;

		public static StringCollection CustomsUnion
		{
			get
			{
				if( customsUnion == null )
				{
					customsUnion = new StringCollection();
					DataTable dt = new DataTable();
					Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM ТаможенныйСоюз", dt );
					foreach( DataRow row in dt.Rows )
						customsUnion.Add( row[ 0 ].ToString() );
				}
				return customsUnion;
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( "SELECT * FROM Территории WHERE КодТерритории=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static Area()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодТерритории", "id" );
			defaultMapping.Add( "КодТТерритории", "type" );
			defaultMapping.Add( "Территория", "name" );
			defaultMapping.Add( "Caption", "caption" );
			defaultMapping.Add( "Аббревиатура", "abbr" );
            defaultMapping.Add( "КодОКСМ", "oksm");
		}


		public Area( string id ) : base( id, "Area", Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ContextLiver = true;
		}
	}
}