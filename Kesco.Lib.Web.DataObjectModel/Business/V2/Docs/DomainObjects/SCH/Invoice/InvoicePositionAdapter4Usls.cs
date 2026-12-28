using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice
{
	public class InvoicePositionAdapter4Usls : IInvoicePosition
	{
		private Docs.USL.FactUsl usl
		{
			get { return pos as Docs.USL.FactUsl; }
			set { pos = value; }
		}

		public override string _IDPos
		{
			get
			{
				if( usl != null ) return usl._ID;
				else if( row != null ) return row[ "”никальный люч" ].ToString() ;
				else return "";
			}
		}

		 
		public override string _ProductRus
		{
			get
			{
				if( usl != null ) return usl._ResourceRus;
				else if( row != null ) return row[ "–есурс–ус" ].ToString();
				else return "";
			}
		}
		public override string _ProductLat
		{
			get
			{
				if( usl != null ) return usl._ResourceLat;
				else if( row != null ) return row[ "–есурсЋат" ].ToString();
				else return "";
			}
		}


		public InvoicePositionAdapter4Usls( Docs.USL.FactUsl usl )
		{
			this.usl = usl;
		}


		public InvoicePositionAdapter4Usls( DataRow row )
		{
			this.row = row;
		}
	}
}
