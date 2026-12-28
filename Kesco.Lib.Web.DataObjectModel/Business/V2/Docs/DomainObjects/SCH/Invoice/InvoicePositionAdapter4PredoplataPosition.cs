namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice
{
	public class InvoicePositionAdapter4PredoplataPosition : IInvoicePosition
	{
		private Docs.SCH.Predoplata.Position predPos
		{
			get { return pos as Docs.SCH.Predoplata.Position; }
			set { pos = value; }
		}

		public override string _IDPos
		{
			get
			{
				if( predPos != null ) return predPos._ID;
				else if( row != null ) return row[ "КодДокумента" ].ToString() + row[ "КодПозицииСчетаНаПредоплату" ].ToString();
				else return "";
			}
		}

		public override string _ProductRus	{ get { return predPos._ResourceText; } }
		public override string _ProductLat	{ get { return predPos._ResourceTextLat; } }


		public InvoicePositionAdapter4PredoplataPosition( Docs.SCH.Predoplata.Position pos )
		{
			this.pos = pos;
		}
	}
}
