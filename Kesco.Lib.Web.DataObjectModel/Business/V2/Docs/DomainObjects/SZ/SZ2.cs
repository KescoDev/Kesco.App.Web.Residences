
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	/// <summary>
	/// Служебная записка - рублевая нерезиденту
	/// </summary>
	public class SZ2_:SZ_
	{
		public override Kesco.Lib.Web.DocTypes.Field DataPlatezhaField			{get{return new Kesco.Lib.Web.DocTypes.Field("536");}}	//Дата оплаты

		public override Kesco.Lib.Web.DocTypes.Field SummaField				{get{return new Kesco.Lib.Web.DocTypes.Field("537");}}	//Сумма
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField				{get{return new Kesco.Lib.Web.DocTypes.Field("538");}}	//Валюта суммы
		public override Kesco.Lib.Web.DocTypes.Field ValyutaPlatezhaField		{get{return null;}} //валюта суммы
		public override Kesco.Lib.Web.DocTypes.Field ConvertTypeField			{get{return new Kesco.Lib.Web.DocTypes.Field("539");}}	//Конвертация в рубли
		public override Kesco.Lib.Web.DocTypes.Field ConvertKursField			{get{return new Kesco.Lib.Web.DocTypes.Field("540");}}	//доп.% или курс конвертации
		//лица и счета
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikField			{get{return new Kesco.Lib.Web.DocTypes.Field("541");}}	//Плательщик
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("542");}}	//Получатель
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("544");}}	//р./с.
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelBankRSField		{get{return new Kesco.Lib.Web.DocTypes.Field("546");}}	//р/с банка (типа K или N)

		public override Kesco.Lib.Web.DocTypes.Field NaznacheniePlatezhaField	{get{return new Kesco.Lib.Web.DocTypes.Field("547");}}	//Назначение платежа
		public override Kesco.Lib.Web.DocTypes.Field StavkaNDSField			{get{return new Kesco.Lib.Web.DocTypes.Field("548");}}	//ставка НДС

		//документы-основания
		public override Kesco.Lib.Web.DocTypes.Field DogovorField				{get{return new Kesco.Lib.Web.DocTypes.Field("549");}}	//Договор
		public override Kesco.Lib.Web.DocTypes.Field DokumentyOsnovaniyaField	{get{return new Kesco.Lib.Web.DocTypes.Field("550");}}	//Документы-основания
		public override Kesco.Lib.Web.DocTypes.Field PasportSdelkiField		{get{return new Kesco.Lib.Web.DocTypes.Field("551");}}	//Паспорт сделки

        public override Kesco.Lib.Web.DocTypes.Field OrderCodeField { get { return new Kesco.Lib.Web.DocTypes.Field("1824"); } }

        public Kesco.Lib.Web.DocTypes.Field   PlatelschikForField		{get{return new Kesco.Lib.Web.DocTypes.Field("1769");}} //плательщик за
		public Kesco.Lib.Web.DocTypes.Field   PoluchatelForField		{get{return new Kesco.Lib.Web.DocTypes.Field("1767");}} //получатель за

		public string _PlatelschikFor
		{
			get { return GetPropData(PlatelschikForField); }
			set { SetProp(PlatelschikForField, value); }
		}

		public Person PlatelschikFor
		{
			get { return _PlatelschikFor.Length == 0 ? null : new Person(_PlatelschikFor); }
		}


		public string _PoluchatelFor
		{
			get { return GetPropData(PoluchatelForField); }
			set { SetProp(PoluchatelForField, value); }
		}

		public Person PoluchatelFor
		{
			get { return _PoluchatelFor.Length == 0 ? null : new Person(_PoluchatelFor); }
		}


		public override void FillTransaction(Transaction tran)
		{
		}


		public override string _ValyutaPlatezha	{get{return Kesco.Lib.Web.DataObjectModel.Env.RusCurrencyID.ToString();}	set	{}}


		public SZ2_( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._SZ2;
		}
	}
}
