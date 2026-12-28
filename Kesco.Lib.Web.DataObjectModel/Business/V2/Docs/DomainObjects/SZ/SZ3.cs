using System.Collections.Specialized;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	/// <summary>
	/// Служебная записка - валютная
	/// </summary>
	public class SZ3_:SZ_
	{
		public override Kesco.Lib.Web.DocTypes.Field DataPlatezhaField			{get{return new Kesco.Lib.Web.DocTypes.Field("174");}} //дата платежа

		public override Kesco.Lib.Web.DocTypes.Field SummaField				{get{return new Kesco.Lib.Web.DocTypes.Field("184");}} //сумма платежа
		public override Kesco.Lib.Web.DocTypes.Field ConvertTypeField			{get{return null;}}	//Конвертация в рубли
		public override Kesco.Lib.Web.DocTypes.Field ConvertKursField			{get{return null;}}	//доп.% или курс конвертации
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField				{get{return new Kesco.Lib.Web.DocTypes.Field("173");}} //валюта суммы
		public override Kesco.Lib.Web.DocTypes.Field ValyutaPlatezhaField		{get{return new Kesco.Lib.Web.DocTypes.Field("178");}} //валюта платежа
		//лица и счета
		public override Kesco.Lib.Web.DocTypes.Field PlatelschikField			{get{return new Kesco.Lib.Web.DocTypes.Field("180");}} //плательщик
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("181");}} //получатель
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("182");}} //расчетный счет получателя
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelBankRSField		{get{return new Kesco.Lib.Web.DocTypes.Field("177");}} //счет банка получателя в банке корренспонденте

		public override Kesco.Lib.Web.DocTypes.Field StavkaNDSField			{get{return null;}}	//ставка НДС
		public override Kesco.Lib.Web.DocTypes.Field NaznacheniePlatezhaField	{get{return new Kesco.Lib.Web.DocTypes.Field("179");}} //назначение платежа
		//документы-основания
		public override Kesco.Lib.Web.DocTypes.Field DogovorField				{get{return new Kesco.Lib.Web.DocTypes.Field("175");}} //договор
		public override Kesco.Lib.Web.DocTypes.Field DokumentyOsnovaniyaField	{get{return new Kesco.Lib.Web.DocTypes.Field("176");}} //документы основания
		public override Kesco.Lib.Web.DocTypes.Field PasportSdelkiField		{get{return new Kesco.Lib.Web.DocTypes.Field("186");}} //Паспорт сделки

        public override Kesco.Lib.Web.DocTypes.Field OrderCodeField { get { return new Kesco.Lib.Web.DocTypes.Field("1825"); } }

        public Kesco.Lib.Web.DocTypes.Field   PlatelschikForField		{get{return new Kesco.Lib.Web.DocTypes.Field("1770");}} //плательщик за
		public Kesco.Lib.Web.DocTypes.Field   PoluchatelForField		{get{return new Kesco.Lib.Web.DocTypes.Field("1768");}} //получатель за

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
			/*
			 Володин JS
			dt = fillControlsFromBASE(rez.value,'КодЛицаДО:КодЛица1;КодЛицаПОСЛЕ:КодЛица2;КодВалюты:КодРесурса2;Сумма:Money1;КодСкладаПосле:КодСклада1');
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


		protected override void RenderDocumentsInNaznacheniePlatezha(System.IO.StringWriter w, string _dogovor, StringCollection prl, StringCollection sch, StringCollection schF, StringCollection sogl, StringCollection ttn)
		{

			//Payment of invoices No. 1 dated 17.11.2006,  No. 2 dated 17.11.2006  No.3 dated 17.11.2006  under Agreement on service rendering  No. 1 dated 01.01.2006  dated 01.01.2006 and under the enclosures  No. 1 dated 01.03.2006 and No. 2 dated 01.06.2006
			Doc doc;
			int n;
			int nn; //количество счетов и счетов фактур
			bool deal = false;
		
			if (_Dogovor.Length > 0 && !Dogovor.Unavailable)
				if (Dogovor._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorDeal) 
					|| (Dogovor._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorKontrakt) && (Dogovor._NumberOptions.Length > 0 && !Dogovor._NumberOptions.Equals("0"))))
					deal = true;

			w.Write("Payment");

			//Счета
			nn=n=sch.Count;
			if(n>0)
			{
				w.Write(" of");

				if(n>1) w.Write(" invoices");
				else w.Write(" invoice");

				for(int i=0; i<n; i++)
				{
					doc=new Doc(sch[i]);
					w.Write(" No. {0}",doc._Number);
					if(doc._Date.Length>0) w.Write(" dd {0}",doc.Date.ToString("dd.MM.yyyy"));

					if(i+1<n) w.Write(",");
				}
			}

			if(nn>0) w.Write(" and");

			nn+=n=schF.Count;
			if(n>0)
			{
				w.Write(" of");

				if(n>1) w.Write(" invoices");
				else w.Write(" invoice");

				for(int i=0; i<n; i++)
				{
					doc=new Doc(schF[i]);
					w.Write(" No. {0}",doc._Number);
					if(doc._Date.Length>0) w.Write(" dd {0}",doc.Date.ToString("dd.MM.yyyy"));

					if(i+1<n) w.Write(",");
				}
			}

			//Договор
			if(_dogovor.Length>0 && !deal)
			{
				doc=new Doc(_dogovor);
				w.Write(" under ");
				switch(doc._Type)
				{
					case "2301" : w.Write("Agreement on commission"); break;		//Договор комиссии
					case "2304" : w.Write("Agreement on service rendering"); break;	//Договор оказания услуг
					case "2305" : w.Write("Contract of sale and purchase"); break;	//Договор купли-продажи
					case "2306" : w.Write("Lease contract"); break;					//Договор аренды
					case "2307" : w.Write("Agent contract"); break;					//Договор агентирования
					case "2308" : w.Write("Storage contract"); break;				//Договор хранения
					case "2309" : w.Write("Forwarding contract"); break;			//Договор транспортной экспедиции
					case "2310" : w.Write("Conveyance contract"); break;			//Договор транспортировки
					case "2311" : w.Write("Processing contract"); break;			//Договор переработки
					case "2312" : w.Write("Facility agreement"); break;				//Договор займа (ресурсов)
					case "2313" : w.Write("Loan agreement"); break;					//Договор займа (денежного)
					case "2340" : w.Write("Contract of credit agreement"); break;	//Договор кредита
					case "2341" : w.Write("Concession agreement"); break;			//Договор уступки
					case "2342" : w.Write("Bank guarantee agreement "); break;		//Договор банковской гарантии
					case "2344" : w.Write("Debit transfer contract"); break;		//Договор перевода долга
					case "2300" : w.Write("Supply contract"); break;				//Договор поставки
					case "2303" : w.Write("Contract"); break;						//Контракт

					default: w.Write("Contract"); break;
				}

				w.Write(" No. {0}",doc._Number);
				if(doc._Date.Length>0) w.Write(" dd {0}",doc.Date.ToString("dd.MM.yyyy"));
			}


			//Приложения
			n=prl.Count;
			if(n>0 )
			{
				if(_dogovor.Length>0 && !deal) w.Write(" and");
				w.Write(" under");

				if(n>1) w.Write(" enclosures");
				else w.Write(" enclosure");

				for(int i=0; i<n; i++)
				{
					doc=new Doc(prl[i]);
					w.Write(" No. {0}",doc._Number);
					if(doc._Date.Length>0) w.Write(" dd {0}",doc.Date.ToString("dd.MM.yyyy"));

					if(i+1<n) w.Write(",");
				}
			}

			n = sogl.Count;
			if (n > 0)
			{
				if ((_dogovor.Length>0 && !deal) || prl.Count > 0 || sch.Count > 0 || schF.Count>0 ) w.Write(" and");
				w.Write(" under");

				if(n>1) w.Write(" agreements");
				else w.Write(" agreement");

				for(int i=0; i<n; i++)
				{
					doc=new Doc(sogl[i]);
					w.Write(" No. {0}",doc._Number);
					if(doc._Date.Length>0) w.Write(" dd {0}",doc.Date.ToString("dd.MM.yyyy"));

					if(i+1<n) w.Write(",");
				}


			}
		}


		protected override void RenderStavkaNDSInNaznacheniePlatezha(System.IO.StringWriter w)
		{
		}


		public SZ3_(string id):base(id)
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._SZ3;
		}
	}
}
