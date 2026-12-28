using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	/// <summary>
	/// :Железные дороги
	/// </summary>
	public class RailWay : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _Name		{get{return GetProp("name");}}
		public string _Alias	{get{return GetProp("alias");}}
		public string _Area		{get{return GetProp("area");}}


		public Corporate.Area Area
		{
			get { return _Area.Length == 0 ? null : new Corporate.Area( _Area ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM ЖелезныеДороги WHERE КодЖелезнойДороги=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static RailWay()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодЖелезнойДороги", "id" );
			defaultMapping.Add( "ЖелезнаяДорога", "name" );
			defaultMapping.Add( "Псевдоним", "alias" );
			defaultMapping.Add( "КодТерритории", "area" );
		}


		public RailWay( string id ) : base( id, "RailWay", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}