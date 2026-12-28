using System.Collections.Specialized;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	/// <summary>
	/// Транспортные узлы
	/// </summary>
	public class TRWesel : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public string _Type			{get{return GetProp("type");}}
		public string _Name			{get{return GetProp("name");}}
		public string _NameLat		{get{return GetProp("namelat");}}
		public string _NameRL		{get{return GetProp("namerl");}}
		public string _Area			{get{return GetProp("area");}}
		public string _RW			{get{return GetProp("rw");}}


		public Corporate.Area Area
		{
			get { return _Area.Length == 0 ? null : new Corporate.Area( _Area ); }
		}

		public RailWay RW
		{
			get { return _RW.Length == 0 ? null : new RailWay( _RW ); }
		}

		public VidTransporta Type
		{
			get { return _Type.Length == 0 ? null : new VidTransporta( _Type ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM ТранспортныеУзлы WHERE КодТранспортногоУзла=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static TRWesel()
		{
			defaultMapping = new StringDictionary();

			defaultMapping.Add( "КодТранспортногоУзла", "id" );
			defaultMapping.Add( "КодВидаТранспорта", "type" );
			defaultMapping.Add( "Название", "name" );
			defaultMapping.Add( "НазваниеЛат", "namelat" );
			defaultMapping.Add( "НазваниеRL", "namerl" );
			defaultMapping.Add( "КодЖелезнойДороги", "rw" );
			defaultMapping.Add( "КодТерритории", "area" );
		}


		public TRWesel( string id ) : base( id, "TRWesel", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}