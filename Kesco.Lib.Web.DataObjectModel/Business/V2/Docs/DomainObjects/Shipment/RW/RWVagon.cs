using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment
{
	/// <summary>
	/// ЖД Вагоны
	/// </summary>
	public class RWVagon : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public string _Document
		{
			get { return GetProp( "doc" ); }
			set { SetProp( "doc", value ); }
		}

		public string _VNumber
		{
			get { return GetProp( "vnumber" ); }
			set { SetProp( "vnumber", value ); }
		}

		public string _Kolichestvo
		{
			get { return GetProp( "kolichestvo" ); }
			set { SetProp( "kolichestvo", value ); }
		}

		public string _Resource
		{
			get { return GetProp( "res" ); }
			set { SetProp( "res", value ); }
		}

		public string _Unit
		{
			get { return GetProp( "unit" ); }
			set { SetProp( "unit", value ); }
		}


		public Doc Document
		{
			get { return _Document.Length == 0 ? null : new Doc( _Document ); }
		}

		public Resource Resource
		{
			get { return _Resource.Length == 0 ? null : new Resource( _Resource ); }
		}

		public Unit Unit
		{
			get { return _Unit.Length == 0 ? null : new Unit( _Unit ); }
		}

		public double Kolichestvo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _Kolichestvo ); }
		}

		public bool OurVagon
		{
			get { return GetProp( "our" ).Length > 0 && !GetProp( "our" ).Equals( "0" ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( @"SELECT *, ISNULL(СЦ.НомерВагона, 0) НашВагон 
							FROM vwЖДВагоны В
									LEFT OUTER JOIN Справочники.dbo.СобственныеЦистерны СЦ ON CONVERT(varchar(50),СЦ.НомерВагона)=В.НомерВагона 
							WHERE КодЖДВагона=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static RWVagon()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодЖДВагона", "id" );
			defaultMapping.Add( "КодДокумента", "doc" );
			defaultMapping.Add( "КодРесурса", "res" );
			defaultMapping.Add( "КодЕдиницыИзмерения", "unit" );

			defaultMapping.Add( "НомерВагона", "vnumber" );
			defaultMapping.Add( "Количество", "kolichestvo" );
			defaultMapping.Add( "НашВагон", "our" );
		}


		public RWVagon( string id ) : base( id, "RWVagon", Env.Docs )
		{
		}
	}
}