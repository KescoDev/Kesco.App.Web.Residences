using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class DsoPriceList : DsoDoc
	{
		public class DateFromOption : FOptDateTime
		{
			protected override void RenderSqlLValue()
			{
				V2.Docs.Dogovora.PriceList p = new V2.Docs.Dogovora.PriceList( "-1" );
				ds.w.Write( p.DateFromField._ColumnName );
			}


			public DateFromOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "дата начала действия прайс листа";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		private DateFromOption dateFrom;

		public DateFromOption DateFrom
		{
			get { return dateFrom; }
		}


		public DsoPriceList() : base()
		{
			dateFrom = new DateFromOption( this, "PriceListDateFrom" );
		}
	}
}