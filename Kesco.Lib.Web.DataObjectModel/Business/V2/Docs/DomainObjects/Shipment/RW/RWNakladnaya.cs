namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment
{
	/// <summary>
	/// ЖД накладная
	/// </summary>
	public class RWNakladnaya : RWDocument
	{
		public override Kesco.Lib.Web.DocTypes.Field GOPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "914" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "924" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonNoteField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "951" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "925" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "915" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "923" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonNoteField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "952" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "926" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field PrimechanieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "921" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field VendorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1564" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field CustomerField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1565" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field ZvkShipmentField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1659" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field ZvkBuyField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1660" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "916" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field PrilozhenieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "920" ); }
		}

		/// <summary>
		/// Поле документа "Дата перехода границы"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DateBorderField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1517" ); }
		}


		/// <summary>
		/// Дата перехода границы
		/// </summary>
		public string _DateBorder
		{
			get { return GetPropData( DateBorderField ); }
			set { SetProp( DateBorderField, value ); }
		}


		public RWNakladnaya( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya;
		}

	}
}