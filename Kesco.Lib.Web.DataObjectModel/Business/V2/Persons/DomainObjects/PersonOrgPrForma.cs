using System.Collections.Specialized;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	/// <summary>
	/// ќрганизационно-правова€ форма
	/// </summary>
	public class PersonOrgPrForma : Kesco.Lib.Web.Entities.Entity
	{
		/// <summary>
		/// »ндивидуальный предприниматель (ѕЅќёЋ)
		/// </summary>
		public const string _IChP = "91";

		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _Name			{get{return GetProp("name");}	set{SetProp("name",value);}}
		public string _ShortName	{get{return GetProp("sname");}	set{SetProp("sname",value);}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM ќргѕрав‘ормы WHERE  одќргѕрав‘ормы=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static PersonOrgPrForma()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( " одќргѕрав‘ормы", "id" );
			defaultMapping.Add( "ќргѕрав‘орма", "name" );
			defaultMapping.Add( " раткоеЌазвание", "sname" );
		}


		public PersonOrgPrForma( string id ) : base( id, "PersonOrgPrForma", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}