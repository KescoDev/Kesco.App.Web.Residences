using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice
{
	public abstract class IInvoicePosition
	{
		protected ITradePosition pos;

		protected DataRow row;


		public string _Product
		{
			get
			{
				if( pos != null ) return pos._Resource;
				else if( row != null ) return row[ " од–есурса" ].ToString();
				else return "";
			}
		}
		public string _Unit
		{
			get
			{
				if( pos != null ) return pos._Unit;
				else if( row != null ) return row[ " од≈диницы»змерени€" ].ToString();
				else return "";
			}
		}
		public string _Quantity
		{
			get
			{
				if( pos != null ) return pos._Kolichestvo;
				else if( row != null ) return row[ " оличество" ].ToString();
				else return "";
			}
		}
		public string _Price
		{
			get
			{
				if( pos != null ) return pos._CostOutNDS;
				else if( row != null ) return row[ "÷енаЅезЌдс" ].ToString();
				else return "";
			}
		}
		public string _Amount
		{
			get
			{
				if( pos != null ) return pos._SummaOutNDS;
				else if( row != null ) return row[ "—уммаЅезЌдс" ].ToString();
				else return "";
			}
		}
		public string _Vsego
		{
			get
			{
				if( pos != null ) return pos._Vsego;
				else if( row != null ) return row[ "¬сего" ].ToString();
				else return "";
			}
		}
		public string _SummaNDS
		{
			get
			{
				if( pos != null ) return pos._SummaNDS;
				else if( row != null ) return row[ "—уммаЌдс" ].ToString();
				else return "";
			}
		}
		public string _StavkaNDS
		{
			get
			{
				if( pos != null ) return pos._StavkaNDS;
				else if( row != null ) return row[ " од—тавкиЌдс" ].ToString();
				else return "";
			}
		}


		public abstract string _IDPos { get; }
		public abstract string _ProductRus	{ get; }
		public abstract string _ProductLat	{ get; }

		public decimal Quantity		{ get { return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Quantity, 0 ); } }
		public decimal Price		{ get { return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Price, 0 ); } }
		public decimal Amount		{ get { return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Amount, 0 ); } }
		public decimal Vsego		{ get { return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _Vsego, 0 ); } }
		public decimal SummaNDS		{ get { return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _SummaNDS, 0 ); } }

		public V2.Resources.Resource Product { get { return _Product.Length == 0 ? null : new V2.Resources.Resource( _Product ); } }
		public StavkaNds StavkaNDS	{ get { return _StavkaNDS.Length == 0 ? null : new StavkaNds( _StavkaNDS ); } }
	}
}
