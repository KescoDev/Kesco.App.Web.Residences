using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice
{
	public class InvoicePositionAdapter4MRIS : IInvoicePosition
	{
		private Docs.MRIS.Sale sale
		{
			get { return pos as Docs.MRIS.Sale; }
			set { pos = value; }
		}

		public override string _IDPos
		{
			get
			{
				if( sale != null ) return sale._ID;
				else if( row != null ) return row[ "”никальный люч" ].ToString();
				else return "";
			}
		}


		public override string _ProductRus
		{
			get
			{
				if( sale != null ) return sale._ResourceRus;
				else if( row != null ) return row[ "–есурс–ус" ].ToString();
				else return "";
			}
		}
		public override string _ProductLat
		{
			get
			{
				if( sale != null ) return sale._ResourceLat;
				else if( row != null ) return row[ "–есурсЋат" ].ToString();
				else return "";
			}
		}


		public InvoicePositionAdapter4MRIS( Docs.MRIS.Sale sale )
		{
			this.sale = sale;
		}


		public InvoicePositionAdapter4MRIS( DataRow row )
		{
			this.row = row;
		}
	}
}
