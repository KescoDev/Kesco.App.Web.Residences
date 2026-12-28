using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	/// <summary>
	/// Cлужебная записка - рублевая
	/// </summary>
	public class SZ1_: SZ_
	{
		public override Kesco.Lib.Web.DocTypes.Field DataPlatezhaField			{get{return new Kesco.Lib.Web.DocTypes.Field("67");}}

		public override Kesco.Lib.Web.DocTypes.Field SummaField				    {get{return new Kesco.Lib.Web.DocTypes.Field("68");}}
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField				{get{return new Kesco.Lib.Web.DocTypes.Field("69");}}
		public override Kesco.Lib.Web.DocTypes.Field ValyutaPlatezhaField		{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field ConvertTypeField			{get{return new Kesco.Lib.Web.DocTypes.Field("70");}}
		public override Kesco.Lib.Web.DocTypes.Field ConvertKursField			{get{return new Kesco.Lib.Web.DocTypes.Field("71");}}
		//лица и счета
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikField			{get{return new Kesco.Lib.Web.DocTypes.Field("60");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("61");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("62");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelBankRSField		{get{return null;}}

		public override Kesco.Lib.Web.DocTypes.Field NaznacheniePlatezhaField	{get{return new Kesco.Lib.Web.DocTypes.Field("72");}}
		public override Kesco.Lib.Web.DocTypes.Field StavkaNDSField			    {get{return new Kesco.Lib.Web.DocTypes.Field("64");}}

		//документы-основания
		public override Kesco.Lib.Web.DocTypes.Field DogovorField				{get{return new Kesco.Lib.Web.DocTypes.Field("63");}}
		public override Kesco.Lib.Web.DocTypes.Field DokumentyOsnovaniyaField	{get{return new Kesco.Lib.Web.DocTypes.Field("74");}}
		public override Kesco.Lib.Web.DocTypes.Field PasportSdelkiField		    {get{return new Kesco.Lib.Web.DocTypes.Field("676");}}

        public override Kesco.Lib.Web.DocTypes.Field OrderCodeField             {get{return new Kesco.Lib.Web.DocTypes.Field("1823");}}

        public Kesco.Lib.Web.DocTypes.Field   PlatelschikForField		        {get{return new Kesco.Lib.Web.DocTypes.Field("1765");}} //плательщик за
		public Kesco.Lib.Web.DocTypes.Field   PoluchatelForField			    {get{return new Kesco.Lib.Web.DocTypes.Field("1766");}} //получатель за

		public override string _ValyutaPlatezha	{get{return Kesco.Lib.Web.DataObjectModel.Env.RusCurrencyID.ToString();}	set	{}}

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
			tran._Type=Transactions.TransactionType._Oplata;
			if(tran._PersonBefore.Length==0) tran._PersonBefore=_Platelschik;
			if(tran._PersonAfter.Length==0) tran._PersonAfter=_Poluchatel;
			if(tran._StoreAfter.Length==0) tran._StoreAfter=_PoluchatelRS;

			if(tran._Currency.Length==0) tran._Currency=Kesco.Lib.Web.DataObjectModel.Env._RusCurrency;
			if(tran._Summ.Length==0) tran._Summ=_Summa;
			if(tran._DocDogovor.Length==0) tran._DocDogovor=_Dogovor;
			if(tran._DocPrilozhenie.Length==0) tran._DocPrilozhenie=_Prilozhenie;

			tran._BusinessProjectBefore=tran._PersonBefore.Length>0?tran.PersonBefore._BProject:"";
			tran._BusinessProjectAfter=tran._PersonAfter.Length>0?tran.PersonAfter._BProject:"";

			/*
			 Володин JS

			dt = fillControlsFromBASE(rez.value,'КодЛицаДО:КодЛица1;КодЛицаПОСЛЕ:КодЛица2;КодВалюты:КодРесурса1;Сумма:Money1;КодСкладаПосле:КодСклада1');
			document.all('пТип').setValue(1);
			if (obj != null) document.all('пДокумент1').setValue(obj);
			if (document.all('пДокумент4').value == "") //Договора
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[(@type >= "2300" and @type < "2314") or @type = "2340"]'))
					document.all('пДокумент4').setValue(nd.getAttribute("docID"));
			}

			if (document.all('пДокумент5').value == "") //Приложения
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[@type = _DogovorPrilozhenie]'))
					document.all('пДокумент5').setValue(nd.getAttribute("docID"));
			}
			*/
		}


		public SZ1_( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._SZ1;
		}
	}
}
