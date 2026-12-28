
namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Payments
{
	public class SWIFT:Payment
	{
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikBankIdField			{get{return new Kesco.Lib.Web.DocTypes.Field("1775");}}

		public override Kesco.Lib.Web.DocTypes.Field PlatelschikField			{get{return new Kesco.Lib.Web.DocTypes.Field("458");}}
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikByField		{get{return new Kesco.Lib.Web.DocTypes.Field("789");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("459");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelByField			{get{return new Kesco.Lib.Web.DocTypes.Field("1443");}}
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikRSField		{get{return new Kesco.Lib.Web.DocTypes.Field("460");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("461");}}

		public override Kesco.Lib.Web.DocTypes.Field PlatelschikRSTextField	{get{return new Kesco.Lib.Web.DocTypes.Field("1453");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelRSTextField		{get{return new Kesco.Lib.Web.DocTypes.Field("1454");}}

		public override Kesco.Lib.Web.DocTypes.Field PoluchatelTextField		{get {return new Kesco.Lib.Web.DocTypes.Field("1452");}}
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikTextField		{get {return new Kesco.Lib.Web.DocTypes.Field("1451");}}

		public override Kesco.Lib.Web.DocTypes.Field PlatelschikBankNameField			{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikBankOtdelenieField		{get{return null;}}

		public override Kesco.Lib.Web.DocTypes.Field PoluchatelBankNameField			{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelBankOtdelenieField		{get{return null;}}

		public override Kesco.Lib.Web.DocTypes.Field KursPayField				{get{return new Kesco.Lib.Web.DocTypes.Field("1482");}}

		public override Kesco.Lib.Web.DocTypes.Field DatePayField				{get{return new Kesco.Lib.Web.DocTypes.Field("675");}}
		public override Kesco.Lib.Web.DocTypes.Field DateGetField				{get{return  new Kesco.Lib.Web.DocTypes.Field("908");}}

		public override Kesco.Lib.Web.DocTypes.Field SummaField				{get{return new Kesco.Lib.Web.DocTypes.Field("462");}}
		public			Kesco.Lib.Web.DocTypes.Field SummaGetField				{get{return new Kesco.Lib.Web.DocTypes.Field("909");}}
		public			Kesco.Lib.Web.DocTypes.Field TransactionPayerField		{get{return new Kesco.Lib.Web.DocTypes.Field("1480");}}
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField				{get {return new Kesco.Lib.Web.DocTypes.Field("491");}}
		public override Kesco.Lib.Web.DocTypes.Field StavkaNDSField			{get{return new Kesco.Lib.Web.DocTypes.Field("670");}}
		public override Kesco.Lib.Web.DocTypes.Field SummaNDSField				{get{return new Kesco.Lib.Web.DocTypes.Field("671");}}

		public override Kesco.Lib.Web.DocTypes.Field NaznachenieField			{get{return new Kesco.Lib.Web.DocTypes.Field("493");}}

		public override Kesco.Lib.Web.DocTypes.Field DogovorField				{get{return new Kesco.Lib.Web.DocTypes.Field("463");}}
		public override Kesco.Lib.Web.DocTypes.Field PrilozhenieField			{get{return new Kesco.Lib.Web.DocTypes.Field("490");}}
		public override Kesco.Lib.Web.DocTypes.Field SchetField				{get{return new Kesco.Lib.Web.DocTypes.Field("673");}}
		public override Kesco.Lib.Web.DocTypes.Field SZField					{get{return new Kesco.Lib.Web.DocTypes.Field("492");}}
		public override Kesco.Lib.Web.DocTypes.Field TradeField				{get{return new Kesco.Lib.Web.DocTypes.Field("1628");}}
		public override Kesco.Lib.Web.DocTypes.Field FakturaField				{get{return new Kesco.Lib.Web.DocTypes.Field("1630");}}
		public override Kesco.Lib.Web.DocTypes.Field InvoiceField				{get{return new Kesco.Lib.Web.DocTypes.Field("1629");}}
		public override Kesco.Lib.Web.DocTypes.Field AkkredField				{get{return new Kesco.Lib.Web.DocTypes.Field("1513");}}

		public			System.DateTime DateGet			{get{ return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateGet);}}
		public override string _SummaGet			{get{return GetPropData(SummaGetField);}		set{SetProp(SummaGetField,value);}}
		public override string _TransactionPayer	{get{return GetPropData(TransactionPayerField);}set{SetProp(TransactionPayerField,value);}}

        public override Kesco.Lib.Web.DocTypes.Field PlatelschikINNField { get { return new Kesco.Lib.Web.DocTypes.Field("1792"); } }
        public override Kesco.Lib.Web.DocTypes.Field PoluchatelINNField { get { return new Kesco.Lib.Web.DocTypes.Field("1793"); } }


		public SWIFT(string id):base(id)
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._Swift;
		}
	}
}
