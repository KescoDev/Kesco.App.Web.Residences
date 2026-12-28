using System.Collections.Specialized;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter
{
	public class FilterSZOtgList: ConfigBasedEntity  
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}
		protected override StringDictionary GetDefaultMapping()
		{
			return defaultMapping;
		}

		//Код документа
		public string _IdSZ {get{return GetProp("idsz");}	set{SetProp("idsz",value);}}

		//Номер документа
		public string _NumberFlag {get{return GetProp("numf");}	set{SetProp("numf",value);}}
		public string _HowSearch {get{return GetProp("hows");}	set{SetProp("hows",value);}}
		public string _Number {get{return GetProp("num");}	set{SetProp("num",value);}}

		//Дата документа
		public string _DatePFlag {get{return GetProp("datepf");}	set{SetProp("datepf",value);}}
		public string _DateFrom {get{return GetProp("dfr");}	set{SetProp("dfr",value);}}
		public string _DateTo {get{return GetProp("dto");}	set{SetProp("dto",value);}}
		public string _PeriodType {get{return GetProp("ptype");}	set{SetProp("ptype",value);}}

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


		//Место хранения отправителя
		public string _SenderPlaceFlag {get{return GetProp("gowf");}	set{SetProp("gowf",value);}}
		public string _SenderPlaceIn {get{return GetProp("gowin");}	set{SetProp("gowin",value);}}
		public string _SenderPlace {get{return GetProp("gow");}	set{SetProp("gow",value);}}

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


		//Базис поставки
		public string _BazisPostavkiFlag {get{return GetProp("bpf");}	set{SetProp("bpf",value);}}
		public string _BazisPostavkiIn {get{return GetProp("bpin");}	set{SetProp("bpin",value);}}
		public string _BazisPostavki  {get{return GetProp("bp");}	set{SetProp("bp",value);}}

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
		public string _KolFlag {get{return GetProp("kolf");}	set{SetProp("kolf",value);}}
		public string _KolFrom{get{return GetProp("kolfr");}	set{SetProp("kolfr",value);}}
		public string _KolTo {get{return GetProp("kolto");}	set{SetProp("kolto",value);}}


		//Счет на предоплату schetpo
		public string _SchetNaPredoplatuFlag {get{return GetProp("schetpof");}	set{SetProp("schetpof",value);}}
		public string _SchetNaPredoplatuIn {get{return GetProp("schetpoin");}	set{SetProp("schetpoin",value);}}
		public string _SchetNaPredoplatu {get{return GetProp("schetpo");}	set{SetProp("schetpo",value);}}
		public Doc[] SchetNaPredoplatu
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_SchetNaPredoplatu);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}


		//ТТН
		public string _TTNFlag {get{return GetProp("ttnf");}	set{SetProp("ttnf",value);}}
		public string _TTNIn {get{return GetProp("ttnin");}	set{SetProp("ttnin",value);}}
		public string _TTN {get{return GetProp("ttn");}	set{SetProp("ttn",value);}}
		public Doc[] TTN
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_TTN);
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


		//Отгрузка по предоплате
		public string _PredoplataFlag {get{return GetProp("pof");}	set{SetProp("pof",value);}}
		public string _Predoplata {get{return GetProp("po");}	set{SetProp("po",value);}}
		
		//Подписи
		public string _Sign0Flag {get{return GetProp("s0f");}	set{SetProp("s0f",value);}}
		public string _SignMeFlag {get{return GetProp("smf");}	set{SetProp("smf",value);}}
		public string _SignEmlFlag {get{return GetProp("sef");}	set{SetProp("sef",value);}}
		public string _SignNoEmlFlag {get{return GetProp("snef");}	set{SetProp("snef",value);}}
		public string _Sign1Flag {get{return GetProp("s1f");}	set{SetProp("s1f",value);}}

	
				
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

	

		static FilterSZOtgList()
		{
			defaultMapping=new StringDictionary();

			defaultMapping.Add("SZType","tp");		  //Вид служебной записки
			
			defaultMapping.Add("SZHowSearch","hows"); //Вид поиска по номеру
			defaultMapping.Add("SZNumber","num");	  //Номер документа
			defaultMapping.Add("SZCodeDoc","idsz");   //Код документа

			defaultMapping.Add("SZDateFrom","dfr");   //Дата с
			defaultMapping.Add("SZDateTo","dto");	  //Дата по
			defaultMapping.Add("SZPeriodType","ptype"); //выбор периода
			
			
			defaultMapping.Add("SZProdavets","prod"); //Продавец
			defaultMapping.Add("SZProdavetsIn","prodin");
			defaultMapping.Add("SZPokupatel","pok");  //Покупатель
			defaultMapping.Add("SZPokupatelIn","pokin");
			defaultMapping.Add("SZGP","gp");		  //Грузополучатель
			defaultMapping.Add("SZGPIn","gpin");


			defaultMapping.Add("SZDogovor","dog");    //Договор
			defaultMapping.Add("SZDogovorIn","dogin");
			defaultMapping.Add("SZPril","pril");	  //Приложение
			defaultMapping.Add("SZPrilIn","prilin");
			defaultMapping.Add("SZZvkBuy","zvkbuy");  //Заявка на покупку
			defaultMapping.Add("SZZvkBuyIn","othparin");


			defaultMapping.Add("SZZVKShip","zvkship");	//заявка на отгрузку
			defaultMapping.Add("SZZVKShipIn","zvkshipin");
			defaultMapping.Add("SZSchetPO","schetpo");	//счет на предоплату
			defaultMapping.Add("SZSchetPOIn","schetpoin");	
			defaultMapping.Add("SZTTN","ttn");			//ТТН
			defaultMapping.Add("SZTTNIn","ttnin");			


			defaultMapping.Add("SZPredoplata","po");	//Отгрузка по предоплате
			defaultMapping.Add("SZPredoplataIn","poin");
			defaultMapping.Add("SZSenderPlace","gow");	//Место хранения отправителя
			defaultMapping.Add("SZSenderPlaceIn","gowin");
			defaultMapping.Add("SZBazisPostavki","bp");//базис поставки
			defaultMapping.Add("SZBazisPostavkiIn","bpin");
			defaultMapping.Add("SZGPWesel","gpw");		//Пункт назначения
			defaultMapping.Add("SZGPWeselIn","gpwin");

			defaultMapping.Add("SZSkladTo","sklto");	//Склад получателя
			defaultMapping.Add("SZSkladToIn","skltoin");
			defaultMapping.Add("SZResource","res");		//Ресурс
			defaultMapping.Add("SZResourceIn","resin");		
			defaultMapping.Add("SZKolFrom","kolfr");	//Количество с
			defaultMapping.Add("SZKolTo","kolto");		//Количество по


			defaultMapping.Add("SZSignMe","sm");
			defaultMapping.Add("SZSign1","s1");
			defaultMapping.Add("SZSign0","s0");
			defaultMapping.Add("SZSignEml","se");
			defaultMapping.Add("SZSignNoEml","sne");

			defaultMapping.Add("SZColSort","sort");
			defaultMapping.Add("SZColOrder","order");
		}

		public void ClearFilter()
		{
			_NumberFlag= 
			_DatePFlag=
			_ProdavetsFlag=
			_PokupatelFlag=
			_GPFlag= 
			_DogovorFlag= 
			_PrilFlag= 

			_ZvkBuyFlag=
			_SchetNaPredoplatuFlag=
			_TTNFlag=

			_SenderPlaceFlag=
			_GPWeselFlag=
			_BazisPostavkiFlag=
			_ZVKFlag=

			_SkladToFlag= 
			_ResourceFlag=
			_KolFlag=

			_PredoplataFlag=

			_SignMeFlag=_Sign1Flag=_Sign0Flag=_SignEmlFlag=_SignNoEmlFlag ="0";
		
		}

		public FilterSZOtgList():base("56","FilterSZOtgList")
		{		
			ClearFilter();
		}

	
	}
}
