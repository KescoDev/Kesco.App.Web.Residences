using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment
{
	/// <summary>
	/// ЖД реестр
	/// </summary>
	public class RWReestr : RWDocument
	{
		public override Kesco.Lib.Web.DocTypes.Field GOPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1554" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1555" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonNoteField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1557" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1556" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1558" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1559" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonNoteField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1561" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1560" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field PrimechanieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1562" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field VendorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1566" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field CustomerField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1567" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field ZvkShipmentField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1661" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field ZvkBuyField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1662" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1552" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field PrilozhenieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1553" ); }
		}

		/// <summary>
		/// ЖД накладные (документы основания)
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   RWDocsField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "886" ); }
		}


		/// <summary>
		/// ЖД накладные
		/// </summary>
		public string _RWDocs
		{
			get { return _GetBaseDocs( RWDocsField._ID ); }
			set
			{
				// присваеваем пустую строку или единственное значение
				_SetBaseDocs( RWDocsField._ID, value );
			}
		}


		public RWNakladnaya[] RWNakladnii
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _RWDocs );
				RWNakladnaya[] arr = new RWNakladnaya[ col.Count ];
				for( int i = 0; i < col.Count; i++ )
					arr[ i ] = new RWNakladnaya( col[ i ] );
				return arr;
			}
		}


		/// <summary>
		/// Загрузка отправок по номерам связанных накладных
		/// </summary>
		public override void LoadShipments()
		{
			StringCollection col = new StringCollection();

			if( _RWDocs != "" )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( @"
SELECT * FROM vwОтправкаВагонов (nolock)
WHERE КодОтправкиВагона IN (
	SELECT ОВУ.КодОтправкиВагона FROM vwОтправкаВагоновУчастки ОВУ (nolock)
	WHERE ОВУ.НомерДокумента IN ( SELECT НомерДокумента FROM vwДокументы WHERE КодДокумента IN (" + _RWDocs + @") )
)
ORDER BY КодОтправкиВагона", dt );

				for( int i = 0; i < dt.Rows.Count; i++ )
				{
					Delivery position = new Delivery( dt.Rows[ i ][ "КодОтправкиВагона" ].ToString() );
					position.Populate( dt.Rows[ i ], V2.Docs.Deliveries.Delivery.DefaultMapping );
					col.Add( position._ID );
				}
			}

			props[ "ships" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public override string _NS
		{
			get { return GetProp( "nss", new Kesco.Lib.Web.Entities.LoadDelegate( LoadNS ) ); }
			set { SetProp( "nss", value ); }
		}


		public override string _NSOriginal
		{
			get { return props.ContainsKey( "nss" ) ? props[ "nss" ] : ""; }
		}


		public override void LoadNS()
		{
			if( _RWDocs.Length == 0 ) return;
			DataTable dt = new DataTable();
			Env.Docs.Find( @"
SELECT * FROM vwОтправкаВагоновУчастки
WHERE НомерДокумента IN ( SELECT НомерДокумента FROM vwДокументы WHERE КодДокумента IN (" + _RWDocs + @") )
ORDER BY КодУчасткаОтправкиВагона", dt );

			DeliveryPosition ns;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				ns = new DeliveryPosition( dt.Rows[ i ][ "КодУчасткаОтправкиВагона" ].ToString() );
				ns.Populate( dt.Rows[ i ], V2.Docs.Deliveries.DeliveryPosition.DefaultMapping );
				col.Add( ns._ID );
			}

			props[ "nss" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public override bool Modified
		{
			get
			{
				if( base.Modified ) return true;
				foreach( RWNakladnaya k in RWNakladnii )
					if( k.Modified ) return true;
				return false;
			}
		}


		/// <summary>
		/// Признак необходимости сохранения реестра
		/// </summary>
		protected string _NeedSave
		{
			get { return GetProp( "needSave" ); }
			set { SetProp( "needSave", value ); }
		}


		/// <summary>
		/// Необходимость сохранения реестра
		/// </summary>
		public bool NeedSave
		{
			get { return _NeedSave == "1"; }
			set { _NeedSave = ( value ? "1" : "" ); }
		}


		public RWReestr( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._RWReestr;
		}
	}
}