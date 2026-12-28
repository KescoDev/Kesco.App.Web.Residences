using System;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Payments
{
	public class MOrder:Payment
	{
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikBankIdField		{get{return null;}}
		

		public override Kesco.Lib.Web.DocTypes.Field PlatelschikField			{get{return new Kesco.Lib.Web.DocTypes.Field("774");}}
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikByField		{get{return new Kesco.Lib.Web.DocTypes.Field("789");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("775");}}
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikRSField		{get{return new Kesco.Lib.Web.DocTypes.Field("776");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("782");}}

		public override Kesco.Lib.Web.DocTypes.Field PoluchatelByField			{get{return new Kesco.Lib.Web.DocTypes.Field("1445");}}

		public override Kesco.Lib.Web.DocTypes.Field PlatelschikRSTextField	{get{return new Kesco.Lib.Web.DocTypes.Field("1457");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelRSTextField		{get{return new Kesco.Lib.Web.DocTypes.Field("1458");}}

		public override Kesco.Lib.Web.DocTypes.Field PoluchatelTextField		{get {return new Kesco.Lib.Web.DocTypes.Field("1456");}}
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikTextField		{get {return new Kesco.Lib.Web.DocTypes.Field("1455");}}

		public override Kesco.Lib.Web.DocTypes.Field PlatelschikBankNameField			{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikBankOtdelenieField		{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelBankNameField			{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelBankOtdelenieField		{get{return null;}}


        public override Kesco.Lib.Web.DocTypes.Field KursPayField { get { return new Kesco.Lib.Web.DocTypes.Field("1804"); } }

		public override Kesco.Lib.Web.DocTypes.Field DatePayField				{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field DateGetField				{get{return null;}}

		public override Kesco.Lib.Web.DocTypes.Field SummaField				{get{return new Kesco.Lib.Web.DocTypes.Field("777");}}
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField				{get {return new Kesco.Lib.Web.DocTypes.Field("787");}}
		public override Kesco.Lib.Web.DocTypes.Field StavkaNDSField			{get{return new Kesco.Lib.Web.DocTypes.Field("784");}}
		public override Kesco.Lib.Web.DocTypes.Field SummaNDSField				{get{return new Kesco.Lib.Web.DocTypes.Field("785");}}

		public override Kesco.Lib.Web.DocTypes.Field NaznachenieField			{get{return new Kesco.Lib.Web.DocTypes.Field("778");}}

		public override Kesco.Lib.Web.DocTypes.Field DogovorField				{get{return new Kesco.Lib.Web.DocTypes.Field("783");}}
		public override Kesco.Lib.Web.DocTypes.Field PrilozhenieField			{get{return new Kesco.Lib.Web.DocTypes.Field("786");}}
		public override Kesco.Lib.Web.DocTypes.Field SchetField				{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field SZField					{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field TradeField				{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field FakturaField				{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field InvoiceField				{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field AkkredField				{get{return new Kesco.Lib.Web.DocTypes.Field("1514");}}

        public override Kesco.Lib.Web.DocTypes.Field PlatelschikINNField { get { return new Kesco.Lib.Web.DocTypes.Field("1794"); } }
        public override Kesco.Lib.Web.DocTypes.Field PoluchatelINNField { get { return new Kesco.Lib.Web.DocTypes.Field("1795"); } }


		/// <summary>
		/// Для мемориальных ордеров дата платежа = дате документа (единственная дата)
		/// </summary>
		public override DateTime DatePay {get{ return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date,DateTime.Today);}}

		public override void FillTransaction(Transaction tran)
		{
			base.FillTransaction (tran);
			tran._PersonAfter = _Poluchatel;
			tran._PersonBefore = _Platelschik;
		}


		public MOrder(string id):base(id)
		{
			this._Type=Kesco.Lib.Web.DocTypes.DocType._MemorialnyiOrder;
		}
	}
}
