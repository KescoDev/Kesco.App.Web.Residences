using System;
using System.Collections.Specialized;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH
{
	public class PassDeal: Doc
	{
		public Kesco.Lib.Web.DocTypes.Field   RezidentField			{get{return new Kesco.Lib.Web.DocTypes.Field("1484");}}  //резидент
		public string _Rezident	{get{return GetPropData(RezidentField);}		set{SetProp(RezidentField,value);}}
		public V2.Person Rezident	{get{ return _Rezident.Length==0?null:new V2.Person(_Rezident);}}

		public Kesco.Lib.Web.DocTypes.Field   KontragentField			{get{return new Kesco.Lib.Web.DocTypes.Field("1485");}}  //Контрагент
		public string _Kontragent	{get{return GetPropData(KontragentField);}		set{SetProp(KontragentField,value);}}
		public V2.Person Kontragent	{get{ return _Kontragent.Length==0?null:new V2.Person(_Kontragent);}}

		public Kesco.Lib.Web.DocTypes.Field   BankField			{get{return new Kesco.Lib.Web.DocTypes.Field("1489");}}  //Банк
		public string _Bank	{get{return GetPropData(BankField);}		set{SetProp(BankField,value);}}
		public V2.Person Bank	{get{ return _Bank.Length==0?null:new V2.Person(_Bank);}}


		public Kesco.Lib.Web.DocTypes.Field   CurrencyField			{get{return new Kesco.Lib.Web.DocTypes.Field("1486");}}  //Валюта
		public string _Currency	{get{return GetPropData(CurrencyField);}		set{SetProp(CurrencyField,value);}}
		public override Resources.Currency Currency {get{return _Currency.Length==0?null:new Resources.Currency(_Currency);}}

		public Kesco.Lib.Web.DocTypes.Field   SummaField			{get{return new Kesco.Lib.Web.DocTypes.Field("1487");}}  //Сумма
		public string _Summa	{get{return GetPropData(SummaField);}		set{SetProp(SummaField,value);}}
		public decimal Summa	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Summa,0);}}

		public Kesco.Lib.Web.DocTypes.Field   DateOffField			{get{return new Kesco.Lib.Web.DocTypes.Field("1488");}}  //дата off
		public string _DateOff	{get{return GetPropData(DateOffField);}		set{SetProp(DateOffField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   KonvCursField			{get{return new Kesco.Lib.Web.DocTypes.Field("1491");}}  //Конвертация в рубли
		public string _KonvCurs	{get{return GetPropData(KonvCursField);}		set{SetProp(KonvCursField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   SumPercentField			{get{return new Kesco.Lib.Web.DocTypes.Field("1492");}}  //доп.% или курс конвертации
		public string _SumPercent	{get{return GetPropData(SumPercentField);}		set{SetProp(SumPercentField,value);}}
		public decimal SumPercent	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SumPercent,0);}}


		public Kesco.Lib.Web.DocTypes.Field   ContractField			{get{return new Kesco.Lib.Web.DocTypes.Field("1483");}}  // Контракт
		public string _Contract
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(ContractField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(ContractField._ID);
				if(value.Length>0) AddBaseDoc(value,ContractField._ID);
			}
		}

		public V2.Docs.Dogovora.Dogovor	Contract	 {get{ return _Contract.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Contract);}}


		public decimal ConvertSummaToRUR(DateTime date)
		{
			try
			{
				if (_Summa.Length==0) _Summa="0";
				if (_Currency.Length==0||Currency._Oklt == "RUB" )
					return Summa;

				switch (_KonvCurs)
				{
					case "0":
						return Summa * Currency.GetKursCbrf(date) * (1 + SumPercent / (decimal) 100);
					case "1":
						return Summa * Currency.GetKursCbrf(date.AddDays(-1)) * (1 + SumPercent / (decimal) 100);
					case "2":
						return Summa * SumPercent;
					default:
						return Summa;
				}
			}
			catch( Exception )
			{
			}
			return 0;
		}


		public PassDeal( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._PasportSdelki;
		}
	}
}
