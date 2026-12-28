using System.Collections.Specialized;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter
{
	public class FilterAllSZList : ConfigBasedEntity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}
		protected override StringDictionary GetDefaultMapping()
		{
			return defaultMapping;
		}

		//Вытекающие документы(платежные документы)
		public string _PaymentListFlag {get{return GetProp("paymentf");}	set{SetProp("paymentf",value);}}
		public string _PaymentListIn {get{return GetProp("paymentin");}	set{SetProp("paymentin",value);}}
		public string _PaymentList {get{return GetProp("payment");}	set{SetProp("payment",value);}}
		public Doc[] PaymentList
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PaymentList);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}
		public string _SwiftFlag {get{return GetProp("swiftf");}	set{SetProp("swiftf",value);}}
		public string _SwiftIn {get{return GetProp("swiftin");}	set{SetProp("swiftin",value);}}
		public string _Swift {get{return GetProp("swift");}	set{SetProp("swift",value);}}
		public Doc[] Swift
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Swift);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++)
					arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		//Банки
		public string _BankFlag {get{return GetProp("dostavkif");}	set{SetProp("dostavkif",value);}}
		public string _BankIn {get{return GetProp("dostavkiin");}	set{SetProp("dostavkiin",value);}}
		public string _Bank {get{return GetProp("dostavki");}	set{SetProp("dostavki",value);}}
		public Doc[] Bank
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Bank);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		//Заявка на отгрузку
		public string _ZVKFlag {get{return GetProp("zvkshipf");}	set{SetProp("zvkshipf",value);}}
		public string _ZVKIn {get{return GetProp("zvkshipin");}	set{SetProp("zvkshipin",value);}}
		public string _ZVK {get{return GetProp("zvkship");}	set{SetProp("zvkship",value);}}
		public Doc[] ZVK
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ZVK);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		//ТТН
		public string _StoreFlag {get{return GetProp("Storef");}	set{SetProp("Storef",value);}}
		public string _StoreIn {get{return GetProp("Storein");}	set{SetProp("Storein",value);}}
		public string _Store {get{return GetProp("Store");}	set{SetProp("Store",value);}}
		public Doc[] Store
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Store);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		//Код документа
		public string _IdSZ {get{return GetProp("idsz");}	set{SetProp("idsz",value);}}

		//Номер документа
		public string _NumberFlag {get{return GetProp("numf");}	set{SetProp("numf",value);}}
		public string _HowSearch {get{return GetProp("hows");}	set{SetProp("hows",value);}}
		public string _Number {get{return GetProp("num");}	set{SetProp("num",value);}}

		//Назначение платежа
		public string _PurposeFlag {get{return GetProp("purf");}	set{SetProp("purf",value);}}
		public string _Purpose {get{return GetProp("pur");}	set{SetProp("pur",value);}}

		//Дата документа
		public string _DatePFlag {get{return GetProp("datepf");}	set{SetProp("datepf",value);}}
		public string _DateFrom {get{return GetProp("dfr");}	set{SetProp("dfr",value);}}
		public string _DateTo {get{return GetProp("dto");}	set{SetProp("dto",value);}}
		public string _PeriodType {get{return GetProp("ptype");}	set{SetProp("ptype",value);}}

		//Вид документа (резервирование/реализация)
		public string _SZTypeFlag {get{return GetProp("sztpf");}	set{SetProp("sztpf",value);}}
		public string _SZType {get{return GetProp("sztp");}	set{SetProp("sztp",value);}}

		//Статьи бюджета
		public string _BudgetLineFlag {get{return GetProp("budgetlinef");}	set{SetProp("budgetlinef",value);}}
		public string _BudgetLineIn {get{return GetProp("budgetlinein");}	set{SetProp("budgetlinein",value);}}
		public string _BudgetLine {get{return GetProp("budgetline");}	set{SetProp("budgetline",value);}}

		//Ресурс
		public string _CurrencyFlag {get{return GetProp("cmrisf");}	set{SetProp("cmrisf",value);}}
		public string _CurrencyIn {get{return GetProp("cmrisin");}	set{SetProp("cmrisin",value);}}
		public string _Currency {get{return GetProp("cmris");}	set{SetProp("cmris",value);}}
		public Resources.Resource[] Currency
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Currency);
				Resources.Resource[] arr = new Resources.Resource[col.Count];
				for(int i=0;i<arr.Length;i++) 
					arr[i]=new Resources.Resource(col[i]);

				return arr;
			}
		}

		//Грузополучатель
		public string _GPFlag {get{return GetProp("gpf");}	set{SetProp("gpf",value);}}
		public string _GPIn {get{return GetProp("gpin");}	set{SetProp("gpin",value);}}
		public string _GP {get{return GetProp("gp");}	set{SetProp("gp",value);}}
		public Person[]	GP
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GP);
				Person[] arr = new Person[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Person(col[i]);
				return arr;
			}
		}

		//Место хранения отправителя
		public string _SenderPlaceFlag {get{return GetProp("gowf");}	set{SetProp("gowf",value);}}
		public string _SenderPlaceIn {get{return GetProp("gowin");}	set{SetProp("gowin",value);}}
		public string _SenderPlace {get{return GetProp("gow");}	set{SetProp("gow",value);}}

		//Отгрузка по предоплате
		public string _PredoplataFlag {get{return GetProp("pof");}	set{SetProp("pof",value);}}
		public string _Predoplata {get{return GetProp("po");}	set{SetProp("po",value);}}

		//Пункт назначения
		public string _GPWeselFlag {get{return GetProp("gpwf");}	set{SetProp("gpwf",value);}}
		public string _GPWeselIn {get{return GetProp("gpwin");}	set{SetProp("gpwin",value);}}
		public string _GPWesel {get{return GetProp("gpw");}	set{SetProp("gpw",value);}}
		public TRWesel[] GPWesel
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GPWesel);
				TRWesel[] arr = new TRWesel[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new TRWesel(col[i]);
				return arr;
			}
		}

		//Продавец	
		public string _ProdavetsFlag {get{return GetProp("prodf");}	set{SetProp("prodf",value);}}
		public string _ProdavetsIn {get{return GetProp("prodin");}	set{SetProp("prodin",value);}}
		public string _Prodavets {get{return GetProp("prod");}	set{SetProp("prod",value);}}
		public Person[]	Prodavets
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Prodavets);
				Person[] arr = new Person[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Person(col[i]);
				return arr;
			}
		}

		//Покупатель
		public string _PokupatelFlag {get{return GetProp("pokf");}	set{SetProp("pokf",value);}}
		public string _PokupatelIn {get{return GetProp("pokin");}	set{SetProp("pokin",value);}}
		public string _Pokupatel {get{return GetProp("pok");}	set{SetProp("pok",value);}}
		public Person[]	Pokupatel
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Pokupatel);
				Person[] arr = new Person[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Person(col[i]);
				return arr;
			}
		}

		//Договор
		public string _DogovorFlag {get{return GetProp("dogf");}	set{SetProp("dogf",value);}}
		public string _DogovorIn {get{return GetProp("dogin");}	set{SetProp("dogin",value);}}
		public string _Dogovor {get{return GetProp("dog");}	set{SetProp("dog",value);}}
		public Doc[] Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Dogovor);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		//Приложение
		public string _PrilFlag {get{return GetProp("prilf");}	set{SetProp("prilf",value);}}
		public string _PrilIn {get{return GetProp("prilin");}	set{SetProp("prilin",value);}}
		public string _Pril {get{return GetProp("pril");}	set{SetProp("pril",value);}}
		public Doc[] Pril
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Pril);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		//Базис поставки
		public string _BazisPostavkiFlag {get{return GetProp("bpf");}	set{SetProp("bpf",value);}}
		public string _BazisPostavkiIn {get{return GetProp("bpin");}	set{SetProp("bpin",value);}}
		public string _BazisPostavki  {get{return GetProp("bp");}	set{SetProp("bp",value);}}

		//Pasport
		public string _ZvkPasportFlag {get{return GetProp("pasportf");}	set{SetProp("pasportf",value);}}
		public string _ZvkPasportIn {get{return GetProp("pasportin");}	set{SetProp("pasportin",value);}}
		public string _ZvkPasport {get{return GetProp("pasport");}	set{SetProp("pasport",value);}}
		public Doc[] ZvkPasport
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ZvkPasport);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		//Ресурс
		public string _ResourceFlag {get{return GetProp("mrisf");}	set{SetProp("mrisf",value);}}
		public string _ResourceIn {get{return GetProp("mrisin");}	set{SetProp("mrisin",value);}}
		public string _Resource {get{return GetProp("mris");}	set{SetProp("mris",value);}}
		public Resources.Resource[] Resource
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Resource);
				Resources.Resource[] arr = new Resources.Resource[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Resources.Resource(col[i]);
				return arr;
			}
		}

		//Количество
		public string _KolFlag 
		{
			get
			{
				return GetProp("kolf");
			}	
			set
			{
				SetProp("kolf",value);
			}
		}

		public string _KolFrom{get{return GetProp("kolfr");}	set{SetProp("kolfr",value);}}
		public string _KolTo {get{return GetProp("kolto");}	set{SetProp("kolto",value);}}

		public string _SumFlag 
		{
			get
			{
				return GetProp("sumf");
			}	
			set
			{
				SetProp("sumf",value);
			}
		}

		public string _SumFrom{get{return GetProp("sumfr");}	set{SetProp("sumfr",value);}}
		public string _SumTo {get{return GetProp("sumto");}	set{SetProp("sumto",value);}}

		//Склад получателя
		public string _SkladToFlag {get{return GetProp("skltof");}	set{SetProp("skltof",value);}}
		public string _SkladToIn {get{return GetProp("skltoin");}	set{SetProp("skltoin",value);}}
		public string _SkladTo {get{return GetProp("sklto");}	set{SetProp("sklto",value);}}
		public Persons.Sklad2[] SkladTo
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_SkladTo);
				Persons.Sklad2[] arr = new Persons.Sklad2[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Persons.Sklad2(col[i]);
				return arr;
			}
		}


		//Подписи
		public string _Sign0Flag {get{return GetProp("s0f");}	set{SetProp("s0f",value);}}
		public string _SignMeFlag {get{return GetProp("smf");}	set{SetProp("smf",value);}}
		public string _SignEmlFlag {get{return GetProp("sef");}	set{SetProp("sef",value);}}
		public string _SignNoEmlFlag {get{return GetProp("snef");}	set{SetProp("snef",value);}}
		public string _Sign1Flag {get{return GetProp("s1f");}	set{SetProp("s1f",value);}}

		public string _SZPaymentFlag {get{return GetProp("szpf");}	set{SetProp("szpf",value);}}
		public string _SignMe {get{return GetProp("sm");}	set{SetProp("sm",value);}}
		public string _Sign1 {get{return GetProp("s1");}	set{SetProp("s1",value);}}
		public string _Sign0 {get{return GetProp("s0");}	set{SetProp("s0",value);}}
		public string _SignEml {get{return GetProp("se");}	set{SetProp("se",value);}}
		public string _SignNoEml {get{return GetProp("sne");}	set{SetProp("sne",value);}}

		public Kesco.Lib.Web.Corporate.Employee SignEml	{get{ return _SignEml.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_SignEml);}}
		public Kesco.Lib.Web.Corporate.Employee SignNoEml	{get{ return _SignNoEml.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_SignNoEml);}}

		public string _ColSort {get{return GetProp("sort");}	set{SetProp("sort",value);}}
		public string _ColOrder {get{return GetProp("order");}	set{SetProp("order",value);}}
		public string []Columns 
		{
			get
			{
				if(_ColOrder.Length>0)
					return _ColOrder.Split(',');
				else
					return new string[]{};
			}
		}

		//Заявка на покупку
		public string _ZvkBuyFlag {get{return GetProp("othparf");}	set{SetProp("othparf",value);}}
		public string _ZvkBuyIn {get{return GetProp("othparin");}	set{SetProp("othparin",value);}}
		public string _ZvkBuy {get{return GetProp("othpar");}	set{SetProp("othpar",value);}}
		public Doc[] ZvkBuy
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ZvkBuy);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		static FilterAllSZList()
		{
			defaultMapping=new StringDictionary();
			
			defaultMapping.Add("SZHowSearch","hows"); //Вид поиска по номеру
			defaultMapping.Add("SZNumber","num");	  //Номер документа
			defaultMapping.Add("SZBudgetLine","budgetline");//Статьи бюджета
			
			defaultMapping.Add("SZPurpose","pur");	  //Назначение платежа
			defaultMapping.Add("SZCodeDoc","idsz");   //Код документа

			defaultMapping.Add("SZDateFrom","dfr");   //Дата с
			defaultMapping.Add("SZDateTo","dto");	  //Дата по
			defaultMapping.Add("SZPeriodType","ptype"); //выбор периода
			
			defaultMapping.Add("SZProdavets","prod"); //Продавец
			defaultMapping.Add("SZProdavetsIn","prodin");
			defaultMapping.Add("SZPokupatel","pok");  //Покупатель
			defaultMapping.Add("SZPokupatelIn","pokin");

			defaultMapping.Add("SZDogovor","dog");    //Договор
			defaultMapping.Add("SZDogovorIn","dogin");
			defaultMapping.Add("SZPril","pril");	  //Приложение
			defaultMapping.Add("SZPrilIn","prilin");

			defaultMapping.Add("SZCurrency","res");		//Ресурс
			defaultMapping.Add("SZCurrencyIn","resin");		
			defaultMapping.Add("SZKolFrom","kolfr");	//Количество с
			defaultMapping.Add("SZKolTo","kolto");		//Количество по

			defaultMapping.Add("SZSignMe","sm");
			defaultMapping.Add("SZSign1","s1");
			defaultMapping.Add("SZSign0","s0");
			defaultMapping.Add("SZSignEml","se");
			defaultMapping.Add("SZSignNoEml","sne");

			defaultMapping.Add("SZGPWesel","gpw");		//Пункт назначения
			defaultMapping.Add("SZGPWeselIn","gpwin");

			defaultMapping.Add("SZColSort","sort");
			defaultMapping.Add("SZColOrder","order");
		}

		public void ClearFilter()
		{
			_NumberFlag		= 
			_PurposeFlag	=
			_DatePFlag		=
			_SenderPlaceFlag= 
			_ProdavetsFlag	=
			_PokupatelFlag	=
			_ZvkPasportFlag =
			_SZPaymentFlag	=
			_DogovorFlag	= 
			_PrilFlag		=	 
			_GPWeselFlag	= 
			_BazisPostavkiFlag =
			_ZvkBuyFlag		=
			_CurrencyFlag	=
			_KolFlag		=
			_SkladToFlag	= 
			_ZVKFlag		=
			_BudgetLineFlag	=
			_StoreFlag		=
			_SumFlag		=
			_SZTypeFlag		=
			_ResourceFlag	=
			_GPFlag			=
			_SignMeFlag		=
			_PaymentListFlag =
			_SwiftFlag =
			_Sign1Flag		=
			_PredoplataFlag =
			_Sign0Flag		=
			_SignEmlFlag	=
			_SignNoEmlFlag	= "0";
		}

		public FilterAllSZList():base("56","FilterSZList")
		{		
			ClearFilter();
		}
	}
}
