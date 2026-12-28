using System;
using System.Globalization;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.Entities;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter
{
	public class FilterMrisUsl: ConfigBasedEntity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}
		protected override StringDictionary GetDefaultMapping()
		{
			return defaultMapping;
		}

		#region flags
		public string _IdDDF {get{return GetProp("idddf");}	set{SetProp("idddf",value);}}
		public string _ProdavetsFlag {get{return GetProp("prodf");}	set{SetProp("prodf",value);}}
		public string _PokupatelFlag {get{return GetProp("pokf");}	set{SetProp("pokf",value);}}
		public string _GOFlag {get{return GetProp("gof");}	set{SetProp("gof",value);}}
		public string _GPFlag {get{return GetProp("gpf");}	set{SetProp("gpf",value);}}
		public string _DogovorFlag {get{return GetProp("dogf");}	set{SetProp("dogf",value);}}
		public string _PrilFlag {get{return GetProp("prilf");}	set{SetProp("prilf",value);}}
		public string _OtherParentFlag {get{return GetProp("othparf");}	set{SetProp("othparf",value);}}
		public string _SchetFlag {get{return GetProp("schf");}	set{SetProp("schf",value);}}
		public string _InvoiceFlag {get{return GetProp("invf");}	set{SetProp("invf",value);}}
		public string _OtherChildFlag {get{return GetProp("othcldf");}	set{SetProp("othcldf",value);}}
		public string _GOWeselFlag {get{return GetProp("gowf");}	set{SetProp("gowf",value);}}
		public string _GPWeselFlag {get{return GetProp("gpwf");}	set{SetProp("gpwf",value);}}
		public string _FactUslFlag {get{return GetProp("uslf");}	set{SetProp("uslf",value);}}
		public string _MrisSaleFlag {get{return GetProp("mrisf");}	set{SetProp("mrisf",value);}}

		public string _SkladToFlag {get{return GetProp("skltof");}	set{SetProp("skltof",value);}}
		public string _SkladFromFlag {get{return GetProp("sklfrf");}	set{SetProp("sklfrf",value);}}

		public string _NumberFlag {get{return GetProp("numf");}	set{SetProp("numf",value);}}


		public string _Sign0Flag {get{return GetProp("s0f");}	set{SetProp("s0f",value);}}
		public string _SignMeFlag {get{return GetProp("smf");}	set{SetProp("smf",value);}}
		public string _SignEmlFlag {get{return GetProp("sef");}	set{SetProp("sef",value);}}
		public string _SignNoEmlFlag {get{return GetProp("snef");}	set{SetProp("snef",value);}}
		public string _Sign1Flag {get{return GetProp("s1f");}	set{SetProp("s1f",value);}}

		public string _TypeFlag {get{return GetProp("tpf");}	set{SetProp("tpf",value);}}
		public string _DocNameFlag {get{return GetProp("dnf");}	set{SetProp("dnf",value);}}
		public string _KolFlag {get{return GetProp("kolf");}	set{SetProp("kolf",value);}}
		public string _KolMrisFlag {get{return GetProp("kolmrf");}	set{SetProp("kolmrf",value);}}
		public string _SumFlag {get{return GetProp("sumf");}	set{SetProp("sumf",value);}}

		public string _SumMrisFlag {get{return GetProp("summrf");}	set{SetProp("summrf",value);}}

		public string _EFFlag {get{return GetProp("eff");}	set{SetProp("eff",value);}}
		public string _ImgDocFlag {get{return GetProp("imgf");}	set{SetProp("imgf",value);}}


		public string _FOFlag {get{return GetProp("fof");}	set{SetProp("fof",value);}}


		public string _CurFlag {get{return GetProp("curf");}	set{SetProp("curf",value);}}

		#endregion

		#region In
		public string _ProdavetsIn {get{return GetProp("prodin");}	set{SetProp("prodin",value);}}
		public string _PokupatelIn {get{return GetProp("pokin");}	set{SetProp("pokin",value);}}
		public string _GOIn {get{return GetProp("goin");}	set{SetProp("goin",value);}}
		public string _GPIn {get{return GetProp("gpin");}	set{SetProp("gpin",value);}}

		public string _DogovorIn {get{return GetProp("dogin");}	set{SetProp("dogin",value);}}
		public string _PrilIn {get{return GetProp("prilin");}	set{SetProp("prilin",value);}}
		public string _OtherParentIn {get{return GetProp("othparin");}	set{SetProp("othparin",value);}}
		public string _SchetIn {get{return GetProp("schin");}	set{SetProp("schin",value);}}
		public string _InvoiceIn {get{return GetProp("invin");}	set{SetProp("invin",value);}}
		public string _OtherChildIn {get{return GetProp("othcldin");}	set{SetProp("othcldin",value);}}
		public string _GOWeselIn {get{return GetProp("gowin");}	set{SetProp("gowin",value);}}
		public string _GPWeselIn {get{return GetProp("gpwin");}	set{SetProp("gpwin",value);}}
		public string _FactUslIn {get{return GetProp("uslin");}	set{SetProp("uslin",value);}}
		public string _MrisSaleIn {get{return GetProp("mrisin");}	set{SetProp("mrisin",value);}}


		public string _SkladToIn {get{return GetProp("skltoin");}	set{SetProp("skltoin",value);}}

		public string _SkladFromIn {get{return GetProp("sklfrin");}	set{SetProp("sklfrin",value);}}


		public string _CurIn {get{return GetProp("curin");}	set{SetProp("curin",value);}}

		#endregion


		public string _idDoc {get{return GetProp("iddoc");}	set{SetProp("iddoc",value);}}
		public string _DateFrom {get{return GetProp("dfr");}	set{SetProp("dfr",value);}}
		public string _DateTo {get{return GetProp("dto");}	set{SetProp("dto",value);}}
		public string _PeriodType {get{return GetProp("ptype");}	set{SetProp("ptype",value);}}

		public string _HowSearch {get{return GetProp("hows");}	set{SetProp("hows",value);}}
		public string _Number {get{return GetProp("num");}	set{SetProp("num",value);}}

		public string _Prodavets {get{return GetProp("prod");}	set{SetProp("prod",value);}}
		public string _Pokupatel {get{return GetProp("pok");}	set{SetProp("pok",value);}}
		public string _GO {get{return GetProp("go");}	set{SetProp("go",value);}}
		public string _GP {get{return GetProp("gp");}	set{SetProp("gp",value);}}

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

		public Person[]	GO
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GO);
				Person[] arr = new Person[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Person(col[i]);
				return arr;
			}
		}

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


		public string _Dogovor {get{return GetProp("dog");}	set{SetProp("dog",value);}}
		public string _Pril {get{return GetProp("pril");}	set{SetProp("pril",value);}}
		public string _OtherParent {get{return GetProp("othpar");}	set{SetProp("othpar",value);}}

		public string _Schet {get{return GetProp("sch");}	set{SetProp("sch",value);}}
		public string _Invoice {get{return GetProp("inv");}	set{SetProp("inv",value);}}
		public string _OtherChild {get{return GetProp("othcld");}	set{SetProp("othcld",value);}}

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

		public Doc[] OtherParent
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_OtherParent);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		public Doc[] Schet
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Schet);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		public Doc[] Invoice
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Invoice);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		public Doc[] OtherChild
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_OtherChild);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}


		public string _GOWesel {get{return GetProp("gow");}	set{SetProp("gow",value);}}
		public string _GPWesel {get{return GetProp("gpw");}	set{SetProp("gpw",value);}}

		public TRWesel[] GOWesel
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GOWesel);
				TRWesel[] arr = new TRWesel[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new TRWesel(col[i]);
				return arr;
			}
		}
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


		public string _MrisSale {get{return GetProp("mris");}	set{SetProp("mris",value);}}
		public string _FactUsl {get{return GetProp("usl");}	set{SetProp("usl",value);}}

		public Resources.Resource[] MrisSale
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSale);
				Resources.Resource[] arr = new Resources.Resource[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Resources.Resource(col[i]);
				return arr;
			}
		}
		public Resources.Resource[] FactUsl
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_FactUsl);
				Resources.Resource[] arr = new Resources.Resource[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Resources.Resource(col[i]);
				return arr;
			}
		}


		public string _SkladTo {get{return GetProp("sklto");}	set{SetProp("sklto",value);}}
		public string _SkladFrom {get{return GetProp("sklfr");}	set{SetProp("sklfr",value);}}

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
		public Persons.Sklad2[] SkladFrom
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_SkladFrom);
				Persons.Sklad2[] arr = new Persons.Sklad2[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Persons.Sklad2(col[i]);
				return arr;
			}
		}


		public string _SignMe {get{return GetProp("sm");}	set{SetProp("sm",value);}}
		public string _Sign1 {get{return GetProp("s1");}	set{SetProp("s1",value);}}
		public string _Sign0 {get{return GetProp("s0");}	set{SetProp("s0",value);}}
		public string _SignEml {get{return GetProp("se");}	set{SetProp("se",value);}}
		public string _SignNoEml {get{return GetProp("sne");}	set{SetProp("sne",value);}}

		public Kesco.Lib.Web.Corporate.Employee SignEml	{get{ return _SignEml.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_SignEml);}}
		public Kesco.Lib.Web.Corporate.Employee SignNoEml	{get{ return _SignNoEml.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_SignNoEml);}}


		public string _Type {get{return GetProp("tp");}	set{SetProp("tp",value);}}
		public string _DocName {get{return GetProp("dn");}	set{SetProp("dn",value);}}
		public string _KolFrom{get{return GetProp("kolfr");}	set{SetProp("kolfr",value);}}
		public string _KolTo {get{return GetProp("kolto");}	set{SetProp("kolto",value);}}
		public string _KolMrisFrom{get{return GetProp("kolmrfr");}	set{SetProp("kolmrfr",value);}}
		public string _KolMrisTo {get{return GetProp("kolmrto");}	set{SetProp("kolmrto",value);}}

		public string _Cur {get{return GetProp("cur");}	set{SetProp("cur",value);}}

		public string _SumFrom {get{return GetProp("sumfr");}	set{SetProp("sumfr",value);}}
		public string _SumTo {get{return GetProp("sumto");}	set{SetProp("sumto",value);}}

		public string _SumMrisFrom {get{return GetProp("summrfr");}	set{SetProp("summrfr",value);}}
		public string _SumMrisTo {get{return GetProp("summrto");}	set{SetProp("summrto",value);}}


		public Kesco.Lib.Web.DocTypes.DocType Type	{get{ return _Type.Length==0?null:new Kesco.Lib.Web.DocTypes.DocType(_Type);}}

		public string _EF {get{return GetProp("ef");}	set{SetProp("ef",value);}}
		public string _ImgDoc {get{return GetProp("img");}	set{SetProp("img",value);}}

		public string _FO {get{return GetProp("fo");}	set{SetProp("fo",value);}}

		public double KolFrom	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_KolFrom,0d);}}
		public double KolTo	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_KolTo,0d);}}

		public double KolMrisFrom	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_KolMrisFrom,0d);}}
		public double KolMrisTo	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_KolMrisTo,0d);}}


		public decimal SumFrom	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SumFrom,0M);}}
		public decimal SumTo	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SumTo,0M);}}

		public decimal SumMrisFrom	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SumMrisFrom,0M);}}
		public decimal SumMrisTo	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SumMrisTo,0M);}}


		public string _ColSort{get{return GetProp("colsort");}	set{SetProp("colsort",value);}}

		public string _ColVisible {get{return GetProp("colvis");}	set{SetProp("colvis",value);}}
		public string _ColOrder {get{return GetProp("colord");}	set{SetProp("colord",value);}}


		public Column[] ColVisible
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ColVisible);
				if (col.Count==0) {return columns;}
				Column[] arr = new Column[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=GetColumn(col[i]);
				return arr;
			}
		}
		public Column[] ColOrder
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ColOrder);
				if (col.Count==0) {return columns;}
				Column[] arr = new Column[columns.Length];

				for(int i=0; i<col.Count;i++)
					arr[i]=GetColumn(col[i]);

				for(int j=col.Count;j<arr.Length;j++)
				{
					for(int k=0;k<columns.Length;k++)
						if (!IsInArray(arr,columns[k].key)) {arr[j]=GetColumn(columns[k].key); break;}
				}
				return arr;
			}
		}

		public bool IsInArray(Column[] arr, string key)
		{
			for(int i=0;i<arr.Length;i++)
				if(arr[i]!=null&&arr[i].key.Equals(key)) return true;
			return false;
		}


		public string _PrintDocsCol {get{return GetProp("coldpr");}	set{SetProp("coldpr",value);}}
		public string _PrintSchCol {get{return GetProp("colschpr");}	set{SetProp("colschpr",value);}}
		public string _PrintInvCol {get{return GetProp("colinvpr");}	set{SetProp("colinvpr",value);}}//28.11.2007

		public void Clear()
		{
			_IdDDF=_ProdavetsFlag=_PokupatelFlag=_GOFlag=_GPFlag=
				_DogovorFlag= _PrilFlag= _OtherParentFlag= _SchetFlag= _InvoiceFlag= _OtherChildFlag=
				_GOWeselFlag= _GPWeselFlag= _FactUslFlag=  _MrisSaleFlag=
				_SkladToFlag= _SkladFromFlag=_SignMeFlag=_Sign1Flag=_Sign0Flag=_SignEmlFlag=_SignNoEmlFlag =
				_TypeFlag = _DocNameFlag = _KolFlag=_SumFlag=_KolMrisFlag=_SumMrisFlag=_CurFlag=
				_EFFlag = _ImgDocFlag= _FOFlag =
				_NumberFlag="0";
			_idDoc="";
		}


		string WhereClauseAdd()
		{
			return WhereClauseAdd(true);
		}


		string WhereClauseAdd(bool fl)
		{
			_IdDDF="0";
			System.Text.StringBuilder sql=new System.Text.StringBuilder();
			string _text="";
			//КодДокумента
			if (_idDoc.Length>0)
			{
				sql.AppendFormat("{1}_КодДокумента ={0}",_idDoc,(sql.Length>0)?" AND ":" ");
				_IdDDF="1";
			}

			//ТипДокумента
			if (_TypeFlag.Length>0&&!_TypeFlag.Equals("0")&&_Type.Length>0)
			{
				sql.AppendFormat("{1}КодТипаДокумента ={0}",_Type,(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//ДатаДокумента
			if (_DateFrom.Length>0&&_DateTo.Length>0)
			{
				sql.AppendFormat("{2}(ДатаДокумента BETWEEN '{0}' AND '{1}')",_DateFrom,_DateTo,(sql.Length>0)?" AND ":" ");
				_IdDDF="1";
			}

			//НомерДокумента
			if (_NumberFlag.Length>0&&!_NumberFlag.Equals("0"))
			{
				sql.AppendFormat("{2}(НомерДокумента Like '{0}{1}%')",((_HowSearch.Equals("2"))?"%":""),_Number,(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//НазваниеДокумента
			if( _DocName.Length > 0 && !_DocNameFlag.Equals("0") )
			{
				sql.AppendFormat("{1}(НазваниеДокумента LIKE '%{0}%')",_DocName.Replace( ' ', '%' ),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//ВалютаДокумента
			if (_CurFlag.Length>0&&!_CurFlag.Equals("0"))
			{
				if (_Cur.Length>0)
					sql.AppendFormat("{2}(КодВалюты {1} {0})",_Cur,(_CurIn.Equals("2")?"<>":"="),(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(КодВалюты IS {0} NULL)",(_CurIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			#region Лица
			//Продавец
			if (_ProdavetsFlag.Length>0&&!_ProdavetsFlag.Equals("0"))
			{
				if (_Prodavets.Length>0)
					sql.AppendFormat("{2}(КодЛица1 {0} IN({1}) )",(_ProdavetsIn.Equals("2")?"NOT":""),_Prodavets,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(КодЛица1 IS {0} NULL)",(_ProdavetsIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Покупатель
			if (_PokupatelFlag.Length>0&&!_PokupatelFlag.Equals("0"))
			{
				if (_Pokupatel.Length>0)
					sql.AppendFormat("{2}(КодЛица2 {0} IN({1}) )",(_PokupatelIn.Equals("2")?"NOT":""),_Pokupatel,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(КодЛица2 IS {0} NULL)",(_PokupatelIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//ГО
			if (_GOFlag.Length>0&&!_GOFlag.Equals("0"))
			{
				if (_GO.Length>0)
					sql.AppendFormat("{2}(КодЛица3 {0} IN({1}) )",(_GOIn.Equals("2")?"NOT":""),_GO,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(КодЛица3 IS {0} NULL)",(_GOIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");

				_IdDDF="0";
			}

			//ГП
			if (_GPFlag.Length>0&&!_GPFlag.Equals("0"))
			{
				if (_GP.Length>0)
					sql.AppendFormat("{2}(КодЛица4 {0} IN({1}) )",(_GPIn.Equals("2")?"NOT":""),_GP,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(КодЛица4 IS {0} NULL)",(_GPIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");

				_IdDDF="0";
			}

			#endregion


			#region Связи
			//--------------------Основания---------------

			//Договор
			if (_DogovorFlag.Length>0&&!_DogovorFlag.Equals("0"))
			{
				if (_Dogovor.Length>0)
					sql.AppendFormat("{2}(EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаВытекающего=RL._КодДокумента AND КодДокументаОснования {0} IN({1})))",(_DogovorIn.Equals("2")?"NOT":""),_Dogovor,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}({0} EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаВытекающего=RL._КодДокумента AND КодПоляДокумента IN(707,584)))",(_DogovorIn.Equals("1")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Приложение
			if (_PrilFlag.Length>0&&!_PrilFlag.Equals("0"))
			{
				if (_Pril.Length>0)
					sql.AppendFormat("{2}(EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаВытекающего=RL._КодДокумента AND КодДокументаОснования {0} IN({1})))",(_PrilIn.Equals("2")?"NOT":""),_Pril,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}({0} EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаВытекающего=RL._КодДокумента AND КодПоляДокумента IN(708,585)))",(_PrilIn.Equals("1")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Другие

			if (_OtherParentFlag.Length>0&&!_OtherParentFlag.Equals("0"))
			{
				if (_OtherParent.Length>0)
					sql.AppendFormat("{2}(EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаВытекающего=RL._КодДокумента AND КодДокументаОснования {0} IN({1})))",(_OtherParentIn.Equals("2")?"NOT":""),_OtherParent,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}({0} EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаВытекающего=RL._КодДокумента AND КодПоляДокумента NOT IN(707,584,708,585)))",(_OtherParentIn.Equals("1")?"NOT":""),(sql.Length>0)?" AND ":" ");

				_IdDDF="0";
			}

			//--------------------Вытекающие------------

			//Фактура
			if (_SchetFlag.Length > 0 && !_SchetFlag.Equals("0"))
			{
				if (_Schet.Length>0)
					sql.AppendFormat("{2}(EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаОснования=RL._КодДокумента AND КодДокументаВытекающего {0} IN({1})))",(_SchetIn.Equals("2")?"NOT":""),_Schet,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}({0} EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаОснования=RL._КодДокумента AND КодПоляДокумента IN(791)))",(_SchetIn.Equals("1")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Инвойс

			if (_InvoiceFlag.Length>0&&!_InvoiceFlag.Equals("0"))
			{
				if (_Invoice.Length>0)
					sql.AppendFormat("{2}(EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаОснования=RL._КодДокумента AND КодДокументаВытекающего {0} IN({1})))",(_InvoiceIn.Equals("2")?"NOT":""),_Invoice,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}({0} EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаОснования=RL._КодДокумента AND КодПоляДокумента IN(791)))",(_InvoiceIn.Equals("1")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Другие
			if (_OtherChildFlag.Length>0&&!_OtherChildFlag.Equals("0"))
			{
				if (_OtherChild.Length>0)
					sql.AppendFormat("{2}(EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаОснования=RL._КодДокумента AND КодДокументаВытекающего {0} IN({1})))",(_OtherChildIn.Equals("2")?"NOT":""),_OtherChild,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}({0} EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаОснования=RL._КодДокумента AND КодПоляДокумента NOT IN(791)))",(_OtherChildIn.Equals("1")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			#endregion


			#region Транспортные узлы

			//пункт отправления

			if (_GOWeselFlag.Length>0&&!_GOWeselFlag.Equals("0"))
			{
				if (_GOWesel.Length>0)
					sql.AppendFormat("{2}(КодТУзла1 {0} IN({1}) )",(_GOWeselIn.Equals("2")?"NOT":""),_GOWesel,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(КодТУзла1 IS {0} NULL)",(_GOWeselIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//пункт назначения

			if (_GPWeselFlag.Length>0&&!_GPWeselFlag.Equals("0"))
			{
				if (_GPWesel.Length>0)
					sql.AppendFormat("{2}(КодТУзла2 {0} IN({1}) )",(_GPWeselIn.Equals("2")?"NOT":""),_GPWesel,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(КодТУзла2 IS {0} NULL)",(_GPWeselIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			#endregion


			#region ДвиженияНаСкладах
			_text=(fl)?MrisWhereClause():"";
			if (_text.Length>0)
			{
				sql.AppendFormat("{1}{0}",_text,(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			#endregion

			#region ОказанныеУслуги
			_text=(fl)?UslWhereClause():"";
			if (_text.Length>0)
			{
				sql.AppendFormat("{1}{0}",_text,(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}
			#endregion


			#region Дополнительно

			//Документ подписан/не подписан
			if (_Sign0Flag.Length>0&&!_Sign0Flag.Equals("0"))
			{
				sql.AppendFormat("{1}{0}EXISTS(SELECT * FROM ПодписиДокументов Sgn WHERE Sgn.КодИзображенияДокумента IS NULL AND Sgn.КодДокумента=RL.КодДокумента)",(_Sign0.Length==0||_Sign0.Equals("0"))?" NOT ":"",(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Документ подписан/не подписан мной
			if (_SignMeFlag.Length>0&&!_SignMeFlag.Equals("0"))
			{
				sql.AppendFormat("{1}{0}EXISTS(SELECT * FROM ПодписиДокументов Sgn WHERE Sgn.КодИзображенияДокумента IS NULL AND Sgn.КодДокумента=RL.КодДокумента AND @User IN(КодСотрудника,КодСотрудникаЗа))",(_SignMe.Length==0||_SignMe.Equals("0"))?" NOT ":"",(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Документ подписан сотрудником
			if (_SignEmlFlag.Length>0&&!_SignEmlFlag.Equals("0")&&_SignEml.Length>0)
			{
				sql.AppendFormat("{0}EXISTS(SELECT * FROM ПодписиДокументов Sgn WHERE Sgn.КодИзображенияДокумента IS NULL AND Sgn.КодДокумента=RL.КодДокумента AND {1} IN(КодСотрудника,КодСотрудникаЗа))",(sql.Length>0)?" AND ":" ",_SignEml);
				_IdDDF="0";
			}
			//Документ не подписан сотрудником
			if (_SignNoEmlFlag.Length>0&&!_SignNoEmlFlag.Equals("0")&&_SignNoEml.Length>0)
			{
				sql.AppendFormat("{0} NOT EXISTS(SELECT * FROM ПодписиДокументов Sgn WHERE Sgn.КодИзображенияДокумента IS NULL AND Sgn.КодДокумента=RL.КодДокумента AND {1} IN(КодСотрудника,КодСотрудникаЗа))",(sql.Length>0)?" AND ":" ",_SignNoEml);
				_IdDDF="0";
			}

			//Документ выполнен/не выполнен
			if (_Sign1Flag.Length>0&&!_Sign1Flag.Equals("0"))
			{
				sql.AppendFormat("{1}{0}EXISTS(SELECT * FROM ПодписиДокументов Sgn WHERE Sgn.КодИзображенияДокумента IS NULL AND Sgn.КодДокумента=RL.КодДокумента AND ТипПодписи>0)",(_Sign1.Length==0||_Sign1.Equals("0"))?" NOT ":"",(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Документ имеет/не имеет эл.форму
			if (_EFFlag.Length>0&&!_EFFlag.Equals("0"))
			{
				sql.AppendFormat("{1}(RL.КодДокумента IS {0} NULL)",(_EF.Length==0||_EF.Equals("0"))?"":" NOT ",(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Документ имеет/не имеет изображение
			if (_ImgDocFlag.Length>0&&!_ImgDocFlag.Equals("0"))
			{
				sql.AppendFormat("{1}(RL.КодИзображения IS {0} NULL)",(_ImgDoc.Length==0||_ImgDoc.Equals("0"))?"":" NOT ",(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			//Документ имеет/не имеет фин. операции
			if (_FOFlag.Length>0&&!_FOFlag.Equals("0"))
			{
				sql.AppendFormat("{1}{0}EXISTS(SELECT * FROM vwТранзакции Trn WHERE Trn.КодДокументаПодтверждения = RL._КодДокумента)",(_FO.Length==0||_FO.Equals("0"))?" NOT ":"",(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}

			#endregion

			return (sql.Length>0)?" WHERE "+sql.ToString():"";
		}


		string WhereClauseResourceAdd(bool where)
		{
			System.Text.StringBuilder sql=new System.Text.StringBuilder();
			//Ресурс
			if (_MrisSaleFlag.Length>0&&!_MrisSaleFlag.Equals("0"))
			{
				if (_MrisSale.Length>0)
					sql.AppendFormat("{2}(ДВС.КодРесурса {0} IN({1}) )",(_MrisSaleIn.Equals("2")?"NOT":""),_MrisSale,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(ДВС.КодРесурса IS {0} NULL)",(_MrisSaleIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
			}

			if (!where) return (sql.Length>0)?" AND "+sql.ToString():"";
			return (sql.Length>0)?" WHERE "+sql.ToString():"";
		}


		string WhereClauseUslResourceAdd(bool where)
		{
			System.Text.StringBuilder sql=new System.Text.StringBuilder();
			//Услуги
			if (_FactUslFlag.Length>0&&!_FactUslFlag.Equals("0"))
			{
				if (_FactUsl.Length>0)
					sql.AppendFormat("{2}(ДВС.КодРесурса {0} IN({1}) )",(_FactUslIn.Equals("2")?"NOT":""),_FactUsl,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(ДВС.КодРесурса IS {0} NULL)",(_FactUslIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
			}

			if (!where) return (sql.Length>0)?" AND "+sql.ToString():"";
			return (sql.Length>0)?" WHERE "+sql.ToString():"";
		}


		string UslWhereClause()
		{
			System.Text.StringBuilder sql=new System.Text.StringBuilder();
			bool f=false;

			sql.AppendFormat(" USL.КодДокумента=RL.КодДокумента");

			//Ресурс

			if (_FactUslFlag.Length>0&&!_FactUslFlag.Equals("0"))
			{
				f=true;
				if (_FactUsl.Length>0)
					sql.AppendFormat("{2}(КодРесурса {0} IN({1}) )",(_FactUslIn.Equals("2")?"NOT":""),_FactUsl,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1}(КодРесурса IS {0} NULL)",(_FactUslIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
			}

			//Количество
			if (_KolFlag.Length>0&&!_KolFlag.Equals("0"))
			{
				if (_KolFrom.Length>0)
				{
					f=true;
					sql.AppendFormat("{1}(Количество>={0})",KolFrom.ToString().Replace(',','.'),(sql.Length>0)?" AND ":" ");
				}

				if (_KolTo.Length>0)
				{
					f=true;
					sql.AppendFormat("{1}(Количество<={0})",KolTo.ToString().Replace(',','.'),(sql.Length>0)?" AND ":" ");
				}
			}

			//Сумма
			if (_SumFlag.Length>0&&!_SumFlag.Equals("0"))
			{
				if (_SumFrom.Length>0)
				{
					f=true;
					sql.AppendFormat("{1}(Всего>={0})",SumFrom.ToString().Replace(',','.'),(sql.Length>0)?" AND ":" ");
				}

				if (_SumTo.Length>0)
				{
					f=true;
					sql.AppendFormat("{1}(Всего<={0})",SumTo.ToString().Replace(',','.'),(sql.Length>0)?" AND ":" ");
				}
			}

			return (sql.Length>0&&f)?"EXISTS(SELECT * FROM vwОказанныеУслуги USL (nolock) WHERE " + sql.ToString() + ")":"";
		}


		string MrisWhereClause()
		{
			return MrisWhereClause("");
		}

		string MrisWhereClause(string tblName)
		{
			System.Text.StringBuilder sql=new System.Text.StringBuilder();
			bool f=false;

			sql.AppendFormat(" DV.КодДокумента=RL.КодДокумента");

			#region Склады
			//Склад отправления
			if (_SkladFromFlag.Length>0&&!_SkladFromFlag.Equals("0"))
			{
				f=true;
				if (_SkladFrom.Length>0)
					sql.AppendFormat("{2}({3}КодСкладаОтправителя {0} IN({1}) )",(_SkladFromIn.Equals("2")?"NOT":""),_SkladFrom,(sql.Length>0)?" AND ":" ",tblName);
				else
					sql.AppendFormat("{1}({2}КодСкладаОтправителя IS {0} NULL)",(_SkladFromIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ",tblName);
			}

			//Склад назначения
			if (_SkladToFlag.Length>0&&!_SkladToFlag.Equals("0"))
			{
				f=true;
				if (_SkladTo.Length>0)
					sql.AppendFormat("{2}({3}КодСкладаПолучателя {0} IN({1}) )",(_SkladToIn.Equals("2")?"NOT":""),_SkladTo,(sql.Length>0)?" AND ":" ",tblName);
				else
					sql.AppendFormat("{1}({2}КодСкладаПолучателя IS {0} NULL)",(_SkladToIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ",tblName);
			}

			#endregion

			//Ресурс
			if (_MrisSaleFlag.Length>0&&!_MrisSaleFlag.Equals("0"))
			{
					f=true;
				if (_MrisSale.Length>0)
					sql.AppendFormat("{2}({3}КодРесурса {0} IN({1}) )",(_MrisSaleIn.Equals("2")?"NOT":""),_MrisSale,(sql.Length>0)?" AND ":" ",tblName);
				else
					sql.AppendFormat("{1}({2}КодРесурса IS {0} NULL)",(_MrisSaleIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ",tblName);
			}


			//Количество
			if (_KolMrisFlag.Length>0&&!_KolMrisFlag.Equals("0"))
			{
				if (_KolMrisFrom.Length>0)
				{
					f=true;
					sql.AppendFormat("{1}({2}Количество>={0})",KolMrisFrom.ToString().Replace(',','.'),(sql.Length>0)?" AND ":" ",tblName);
				}

				if (_KolMrisTo.Length>0)
				{
					f=true;
					sql.AppendFormat("{1}({2}Количество<={0})",KolMrisTo.ToString().Replace(',','.'),(sql.Length>0)?" AND ":" ",tblName);
				}
			}

			//Сумма
			if (_SumMrisFlag.Length>0&&!_SumMrisFlag.Equals("0"))
			{
				if (_SumMrisFrom.Length>0)
				{
					f=true;
					sql.AppendFormat("{1}({2}Всего>={0})",SumMrisFrom.ToString().Replace(',','.'),(sql.Length>0)?" AND ":" ",tblName);
				}

				if (_SumMrisTo.Length>0)
				{
					f=true;
					sql.AppendFormat("{1}({2}Всего<={0})",SumMrisTo.ToString().Replace(',','.'),(sql.Length>0)?" AND ":" ",tblName);
				}
			}

			return (sql.Length>0&&f)?"EXISTS(SELECT * FROM vwДвиженияНаСкладах DV (nolock) WHERE " + sql.ToString() + ")":"";
		}


		string OrderByClauseAdd()
		{
			string res = "\nORDER BY ";
			if( _ColSort.Length == 0) res += "ДатаДокумента DESC ";
			else res += _ColSort;

			return res;
		}


		public string GetSqlClause( ref string where )
		{
			string sql = @"
DECLARE @User int
SET @User = ISNULL((SELECT КодСотрудника FROM Инвентаризация.dbo.Сотрудники WHERE LoginFull = SYSTEM_USER), 0)
SELECT * FROM vwДокументыРеализацииСписок RL";

			sql += where = WhereClauseAdd();
			sql += OrderByClauseAdd();
			//sql.Append(" OPTION(KEEPFIXED PLAN)");

			return sql;
		}


		public void Search(V3.Page page, TextWriter w,ref string _pageNum,ref string _itemsPerPage,ref string _pageCount, out string _sRes)
		{
			if (_pageNum.Length==0) _pageNum="1";
			if (_itemsPerPage.Length==0) _itemsPerPage="15";
			_sRes ="0";

			int pageNum = int.Parse( _pageNum );
			int itemsPerPage = int.Parse( _itemsPerPage );
			string _whereSQL = "";

			SqlConnection cn = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document );

			SqlCommand cm = new SqlCommand( GetSqlClause( ref _whereSQL ), cn );
			cm.CommandTimeout = 600;
			SqlDataReader r = null;

			if (_whereSQL.Length>0&&_IdDDF.Equals("0"))
				w.Write(@"<table><tr><td ><font color=red><<Установлен фильтр>></font></td><td><IMG src=""/styles/Detail.gif"" style=""cursor:hand;"" alt=""показать подробности фильтра"" onclick=""ShowFilterInfo(1)"" align=absMiddle>"+"&nbsp;&nbsp|&nbsp;&nbsp<A onclick=\"SetDefaultStyle(1,'vkl1',0);\" href=\"#\" ><IMG src=\"/styles/delete.gif\" border=0 align=absMiddle>Очистить фильтр</A></td></tr>");
			int index=(pageNum-1)*itemsPerPage;

			int i = 0, n = 0;
			try
			{
				cn.Open();
				r=cm.ExecuteReader();

				w.Write("<table id='tblSearch' class='grid8' onclick=ShowTab(0)>");

				bool fl=true;
				while (r.Read())
				{
					if(i>=index&&n<itemsPerPage)
					{
						if (fl) {Search_AddHeaderTR(w,r); fl=false;}
						Search_AddDataTR(page,w,r);
						n++;
					}
					i++;
				}
				if(!fl) Search_AddFooterTR(w);

				w.Write("</table>");
				//Math.Ceiling();
				_pageCount=((int)Math.Ceiling((double)i/(double)itemsPerPage)).ToString();

				_pageNum=(pageNum==0)?"1":pageNum.ToString();

				_itemsPerPage=itemsPerPage.ToString();
				_sRes = i.ToString();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (r!=null) r.Close();
				cn.Close();
			}
		}


		void Search_AddHeaderTR(TextWriter w, SqlDataReader r)
		{
			w.Write("<tr class='gridHeader'>");
			w.Write("<td><input type='checkbox' id='chkAll' name='dlchk' onclick=\"CheckAll(this.checked?1:0);\"></td>");
			for(int i=0; i<ColOrder.Length; i++)
				if (IsInArray(columns,ColOrder[i].key)&&IsInArray(ColVisible,ColOrder[i].key)) ColOrder[i].RenderDataCaption(w);
			w.Write("</tr>");
		}


		void Search_AddFooterTR(TextWriter w)
		{
			w.Write("<tr class='gridHeader'>");
			w.Write("<td");
			int j=0;
			for(int i=0; i<ColOrder.Length; i++)
				if (IsInArray(columns,ColOrder[i].key)&&IsInArray(ColVisible,ColOrder[i].key)) j++;
			w.Write(" colspan="+(j+1)+" align='right'>");

			w.Write("<table cellpadding='0' cellspacing='0'>");
			w.Write("<tr>");
			w.Write("<td valign='top' width='50%'><div id='divItog1'  onmousedown='Move(this);'  style='BACKGROUND-COLOR: lightgrey; DISPLAY:none; WIDTH: 600px; POSITION: absolute; HEIGHT: 150px'></div></td>");
			//w.Write("<td valign='top' ><div id='divItog2'  onmousedown='Move(this);'  style='BACKGROUND-COLOR: lightgrey; DISPLAY:none; WIDTH: 600px; POSITION: absolute; HEIGHT: 150px'></div></td>");
			w.Write("<td width='50%'>&nbsp;</td>");
			w.Write("<td noWrap><i>Итого по сумме</i></td>");
			w.Write("<td noWrap title='Суммовой анализ по контрагентам'>&nbsp;<a href='#' onclick=\"ShowItog(7);\"><img src='/styles/detail.gif' border=0></a></td>");
			w.Write("<td noWrap><i>Итого по количеству</i></td>");
			w.Write("<td noWrap title='Количественный анализ по контрагентам'>&nbsp;<a href='#' onclick=\"ShowItog(2);\"><img src='/styles/detail.gif' border=0></a></td>");
			w.Write("</tr>");
			w.Write("</table>");
			w.Write("</td>");
			w.Write("</tr>");
		}


		void Search_AddDataTR(V3.Page page, TextWriter w, SqlDataReader r)
		{
			string SchId = (!r["КодФактуры"].Equals(DBNull.Value)&&!r["КодФактуры"].ToString().Trim().Equals(""))?r["КодФактуры"].ToString():"-1";
			string InvId = (!r["КодИнвойса"].Equals(DBNull.Value)&&!r["КодИнвойса"].ToString().Trim().Equals(""))?r["КодИнвойса"].ToString():"-1";

			w.Write("<tr>");
			w.Write("<td align='center'>");
			w.Write("<input type='checkbox' id='{0}_{1}_{2}' name='dlchk' onclick=\"doSrvCmd('CheckDoc',{0},{1},{2},this.checked);\" {3}>",
				r["_КодДокумента"].ToString(), SchId, InvId,
				( GetCheckDocs( r[ "_КодДокумента" ].ToString(), SchId, InvId ) ? "checked" : "" ) );
			w.Write("</td>");
			for(int i=0; i<ColOrder.Length; i++)
			{
				if (IsInArray(columns,ColOrder[i].key)&&IsInArray(ColVisible,ColOrder[i].key))
				{
					ColOrder[i].RenderData(page,w,r);
				}
			}

			w.Write("</tr>");
		}


		/// <summary>
		/// Проверка наличия Id документов в коллекциях для печати
		/// </summary>
		/// <param name="DocId">Id документа</param>
		/// <param name="SchId">Id счета-фактуры</param>
		/// <param name="InvId">Id инвойса</param>
		/// <returns>Id всех документов (если они != -1) содержатся в соответствующих коллекциях</returns>
		private bool GetCheckDocs( string DocId, string SchId, string InvId )
		{
			StringCollection colDocs =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _PrintDocsCol );

			if( !colDocs.Contains( DocId ) ) return false;
			if( SchId != "-1" && ! Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _PrintSchCol ).Contains( SchId ) ) return false;
			if( InvId != "-1" && ! Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _PrintInvCol ).Contains( InvId ) ) return false;

			return true;
		}


		public void RefreshProductDetails(V3.Page page, string _id)
		{
			System.IO.StringWriter w=new StringWriter();
			RenderProductDetails(page, w,_id);
			page.JS.Write("document.all('div"+_id+"').innerHTML={0};",page.AddJSArg(w.ToString()));
		}
		void RenderProductDetails(V3.Page page, TextWriter w,string _id)
		{
			w.Write("<table class='grid8' width='100%' height='100%' cellpadding=0 cellspacing=0>");
			w.Write("<tr style='height=5px' class='gridHeader'>");
			w.Write("<td align='right'>");
			w.Write("<img src='/styles/cancel.gif' onclick=\"CloseDetails({0},'');\" border=0>",_id);
			w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
			w.Write("<td valign='top'>");
			V2.Docs.Doc d=new Doc(_id);
			if (d.Unavailable||d.DataUnavailable)
				w.Write("нет данных");
			else
				RenderProductDetails_Row(page,d,w);
			w.Write("</td>");
			w.Write("</tr>");
			w.Write("</table>");
		}

		void RenderProductDetails_Row(V3.Page page, V2.Docs.Doc d, TextWriter w)
		{
			string _Mris="";
			// накладная была откорректирована - табличная часть не редактируется
			bool corrected = false;

			switch(d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					V2.Docs.SCH.Nakladnaya nkl=new V2.Docs.SCH.Nakladnaya(d._ID);
					_Mris=nkl._MrisSales;
					corrected = nkl.IsCorrected;
					break;
				default: w.Write("нет данных"); return;
			}

			StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Mris);

			w.Write("<table width=100%>");
			w.Write("<tr class='gridHeader'>");
			w.Write("<td colspan=8 align='left'>");
			page.RenderLinkDoc(w,d._ID);
			w.Write(d.FullName);
			page.RenderLinkEnd(w);
			w.Write("<td");
			w.Write("</tr>");
			w.Write("<tr class='gridHeader'>");
			w.Write("<td><span style='width:150px'>Товар</span></td>");
			w.Write("<td noWrap>Кол-во</td>");
			w.Write("<td noWrap>Ед.изм.</td>");
			w.Write("<td noWrap>Цена без НДС</td>");
			w.Write("<td noWrap>%</td>");
			w.Write("<td noWrap>Сумма без НДС</td>");
			w.Write("<td noWrap>Сумма НДС</td>");
			w.Write("<td noWrap>Всего</td>");
			w.Write("</tr>");


			for(int i=0;i<col.Count;i++)
			{
				V2.Docs.MRIS.Sale mris=new V2.Docs.MRIS.Sale(col[i]);
				if (mris.Unavailable) continue;

				if (i==0)
				{
					if (mris._SkladFrom.Length>0&&!mris.SkladFrom.Unavailable)
					{
						w.Write("<tr>");
						w.Write("<td noWrap>Со склада:</td>");
						w.Write("<td colspan=7>");
						page.RenderLinkSklad(w,mris._SkladFrom);
						w.Write(mris.SkladFrom.Name);
						page.RenderLinkEnd(w);
						w.Write("</td>");
						w.Write("</tr>");
					}

					if (mris._SkladTo.Length>0&&!mris.SkladTo.Unavailable)
					{
						w.Write("<tr>");
						w.Write("<td noWrap>На склад:</td>");
						w.Write("<td colspan=7>");
						page.RenderLinkSklad(w,mris._SkladTo);
						w.Write(mris.SkladTo.Name);
						page.RenderLinkEnd(w);
						w.Write("</td>");
						w.Write("</tr>");
					}

				}
				w.Write("<tr>");
				w.Write("<td >");
				page.RenderLinkResource(w,mris._Resource);
				w.Write(mris._ResourceRus);
				page.RenderLinkEnd(w);
				w.Write("</td>");
				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,mris._Kolichestvo,3);
				w.Write( !corrected && ( mris._SkladFrom.Length > 0 || mris._SkladTo.Length > 0 ) ? string.Format(@"<input type=button title='наборы продукта' onclick=""doSrvCmd('DistribSale','{0}')"" style='BACKGROUND: url(/Styles/Detail.gif) buttonface no-repeat center center; WIDTH: 20px;HEIGHT:20px'>", mris._ID ) : "" );
				w.Write("</td>");
				w.Write("<td noWrap>");
				if (mris._Unit.Length>0&&!mris.Unit.Unavailable)
					w.Write(mris.Unit._SymbolRus);
				else
					w.Write("&nbsp;");
				w.Write("</td>");

				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,mris._CostOutNDS,2);
				w.Write("</td>");

				w.Write("<td noWrap>");
				if (mris._StavkaNDS.Length>0&&!mris.StavkaNDS.Unavailable)
					w.Write(mris.StavkaNDS._Name.TrimEnd( new char[]{' ', '%'} ));
				else
					w.Write("&nbsp;");
				w.Write("</td>");

				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,mris._SummaOutNDS,2);
				w.Write("</td>");

				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,mris._SummaNDS,2);
				w.Write("</td>");

				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,mris._Vsego,2);
				w.Write("</td>");

				w.Write("</tr>");

			}
			w.Write("</table>");
		}


		public void RefreshUslDetails(V3.Page page, string _id)
		{
			System.IO.StringWriter w=new StringWriter();
			RenderUslDetails(page,w,_id);
			page.JS.Write("document.all('divUsl"+_id+"').innerHTML={0};",page.AddJSArg(w.ToString()));
		}
		void RenderUslDetails(V3.Page page, TextWriter w,string _id)
		{
			w.Write("<table class='grid8' width='100%' height='100%' cellpadding=0 cellspacing=0>");
			w.Write("<tr style='height=5px' class='gridHeader'>");
			w.Write("<td align='right'>");
			w.Write("<img src='/styles/cancel.gif' onclick=\"CloseDetails({0},'Usl');\" border=0>",_id);
			w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
			w.Write("<td valign='top'>");
			V2.Docs.Doc d=new Doc(_id);
			if (d.Unavailable||d.DataUnavailable)
				w.Write("нет данных");
			else
				RenderUslDetails_Row(page,d,w);

			w.Write("</td>");
			w.Write("</tr>");
			w.Write("</table>");

		}

		public void RenderUslDetails_Row(V3.Page page, V2.Docs.Doc d, TextWriter w)
		{
			string _Usls="";
			switch(d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					V2.Docs.AKTS.AktUsl akt=new V2.Docs.AKTS.AktUsl(d._ID);
					_Usls=akt._Usls;
					break;
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					V2.Docs.SCH.Nakladnaya nkl=new V2.Docs.SCH.Nakladnaya(d._ID);
					_Usls=nkl._Usls;
					break;
				default: w.Write("нет данных"); return;
			}

			System.Collections.Specialized.StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);

			V2.Docs.USL.FactUsl usl=null;
			w.Write("<table width=100%>");
			w.Write("<tr class='gridHeader'>");
			w.Write("<td colspan=8 align='left'>");
			page.RenderLinkDoc(w,d._ID);
			w.Write(d.FullName);
			page.RenderLinkEnd(w);
			w.Write("<td");
			w.Write("</tr>");
			w.Write("<tr class='gridHeader'>");
			w.Write("<td><span style='width:150px'>Услуга</span></td>");
			w.Write("<td noWrap>Кол-во</td>");
			w.Write("<td noWrap>Ед.изм.</td>");
			w.Write("<td noWrap>Цена без НДС</td>");
			w.Write("<td noWrap>%</td>");
			w.Write("<td noWrap>Сумма без НДС</td>");
			w.Write("<td noWrap>Сумма НДС</td>");
			w.Write("<td noWrap>Всего</td>");
			w.Write("</tr>");

			DataTable dt=new DataTable();
			for(int i=0;i<col.Count;i++)
			{
				usl=new V2.Docs.USL.FactUsl(col[i]);
				if (usl.Unavailable) continue;
				w.Write("<tr>");
				w.Write("<td >");
				page.RenderLinkResource(w,usl._Resource);
				w.Write(usl._ResourceRus);
				page.RenderLinkEnd(w);
				w.Write("</td>");
				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,usl._Kolichestvo,0);
				w.Write("</td>");
				w.Write("<td noWrap>");
				if (usl._Unit.Length>0&&!usl.Unit.Unavailable)
					w.Write(usl.Unit._SymbolRus);
				else
					w.Write("&nbsp;");
				w.Write("</td>");

				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,usl._CostOutNDS,2);
				w.Write("</td>");

				w.Write("<td noWrap>");
				if (usl._StavkaNDS.Length>0&&!usl.StavkaNDS.Unavailable)
					w.Write(usl.StavkaNDS._Name.TrimEnd( new char[]{' ', '%'} ));
				else
					w.Write("&nbsp;");
				w.Write("</td>");

				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,usl._SummaOutNDS,2);
				w.Write("</td>");

				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,usl._SummaNDS,2);
				w.Write("</td>");

				w.Write("<td noWrap align='right'>");
				V3.Page.RenderNumber(w,usl._Vsego,2);
				w.Write("</td>");

				w.Write("</tr>");

				if (usl._Nabors.Length>0)
				{
					foreach(V2.Docs.USL.NaborUsl nabor in usl.Nabors)
					{

						w.Write("<tr>");
						w.Write("<td noWrap style='BACKGROUND-COLOR:white;' align='center'>");
						w.Write("<img src='/styles/InDoc.gif' title='перевыставлено исполнителем(набрано из)' border=0>");
						w.Write("</td>");
						w.Write("<td noWrap style='BACKGROUND-COLOR:white;' colspan=7>");
						if (nabor.MoveTo.Unavailable) //Если документ не доступен, то не доступна и позиция документа, поэтому выводим код позиции а не код документа
							w.Write("#"+nabor._MoveTo+" (код позиции документа)");
						else
						{
							page.RenderLinkDoc(w,nabor.MoveTo._Document);
							w.Write(nabor.MoveTo.Document.FullName);
							page.RenderLinkEnd(w);
						}
						w.Write("</td>");
						w.Write("</tr>");
					}
				}
				dt=usl.DtOUT();

				if (dt.Rows.Count>0)
				{
					V2.Docs.Doc moveFrom=null;
					for(int j=0; j<dt.Rows.Count;j++)
					{

						w.Write("<tr>");
						w.Write("<td noWrap style='BACKGROUND-COLOR:#ccff99;' align='center'>");
						w.Write("<img src='/styles/OutDoc.gif' title='перевыставлено заказчиком(набрано в)' border=0>");
						w.Write("</td>");
						w.Write("<td noWrap style='BACKGROUND-COLOR:#ccff99;' colspan=7>");
						moveFrom=new Doc(dt.Rows[i]["КодДокумента"].ToString());
						if (moveFrom.Unavailable) //Если документ не доступен, то не доступна и позиция документа, поэтому выводим код позиции а не код документа
							w.Write("#"+dt.Rows[i]["КодДокумента"].ToString()+" (код документа)");
						else
						{
							page.RenderLinkDoc(w,dt.Rows[i]["КодДокумента"].ToString());
							w.Write(moveFrom.FullName);
							page.RenderLinkEnd(w);
						}
						w.Write("</td>");
						w.Write("</tr>");
					}

				}
			}
			w.Write("</table>");


		}


		public void RenderFilterDetails(TextWriter w)
		{
			System.Collections.Specialized.StringCollection col=null;
			V2.Person p = null;
			V2.Docs.Doc d = null;
			V2.TRWesel ws = null;
			V2.Persons.Sklad2 mr = null;
			V2.Resources.Resource rs = null;
			Kesco.Lib.Web.Corporate.Employee eml = null;
			Kesco.Lib.Web.DocTypes.DocType dt = null;

			w.Write("<TABLE cellSpacing=\"0\" cellPadding=\"0\" width=\"100%\" border=\"0\"><TR class=\"Header\"><TD>Для данного отчета установлен фильтр по следующим параметрам:</TD></TR><TR><TD style=\"FONT-SIZE: 2pt\">&nbsp</TD></TR>");

			#region Код документа
			if (_idDoc.Length>0)
			{
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspКод документа: </font>");
				w.Write(_idDoc);
				w.Write("</TD></TR>");
			}
			#endregion

			#region Дата документа

			if (_DateFrom.Length>0&&_DateTo.Length>0)
			{
				DateTime fromDate =  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateFrom);
				DateTime toDate =  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo);
				w.Write("<TR><TD><font class=\"groupHeader\">&nbsp;Период: </font>");


				switch(_PeriodType)
				{
					case "1": w.Write("за "+ fromDate.ToString("dd.MM.yyyy г.")); break;
					case "2": w.Write("с "+ fromDate.ToString("dd.MM.yyyy г.")+" по "+toDate.ToString("dd.MM.yyyy г.")); break;
					case "3": w.Write("за "+ fromDate.ToString("MMMM yyyy г.")); break;
					case "4":
						w.Write("за ");
						int q=(int)Math.Ceiling((double)fromDate.Month/3d)+1;
						switch(q)
						{
							case 1: w.Write("I"); break;
							case 2: w.Write("II"); break;
							case 3: w.Write("III"); break;
							case 4: w.Write("IV"); break;
						}

						w.Write(" квартал " + fromDate.ToString("yyyy г."));

						break;
					case "5": w.Write("за "+ fromDate.ToString("yyyy г.")); break;
					default: w.Write("с "+ fromDate.ToString("dd.MM.yyyy г.")+" по "+toDate.ToString("dd.MM.yyyy г.")); break;
				}


			/*
				if (Period==0)
				{
					w.Write(toDate.ToString("dd.MM.yyyy"));
				}
				else if (Period==6)
				{
					w.Write("с "+ fromDate.ToString("dd.MM.yyyy")+" по "+toDate.ToString("dd.MM.yyyy"));
				}
				else if (Period >=28 && Period <=31)
				{
					monthName = DateTime.Now.ToString("MMMM");
					w.Write("за "+ monthName + "месяц "+fromDate.Year);
				}
				else if (Period >=88 && Period <=90)
				{
					string monthName = CultureInfo.CurrentCulture.DateTimeFormat.MonthNames (fromDate.Month);
					//w.Write("за "+ monthName + "месяц "+fromDate.Year);
				}
*/
				//w.Write("с "+  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateFrom).ToString("dd.MM.yyyy")+" по "+ Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo).ToString("dd.MM.yyyy"));
				w.Write("</TD></TR>");
			}
			#endregion

			#region Название документа

			if( _DocName.Length > 0 && _DocNameFlag.Length > 0 && !_DocNameFlag.Equals("0") )
			{
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspНазвание документа: </font>");
				w.Write(_DocName);
				w.Write("</TD></TR>");
			}

			#endregion

			#region Тип документа

			if (_Type.Length>0&&_TypeFlag.Length>0&&!_TypeFlag.Equals("0"))
			{
				dt = new Kesco.Lib.Web.DocTypes.DocType (_Type);
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspТип документа: </font>");
				w.Write(dt._Name);
				w.Write("</TD></TR>");
			}

			#endregion

			#region Номер
			if (_Number.Length>0&&_NumberFlag.Length>0&&!_NumberFlag.Equals("0"))
			{
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspНомер: </font>");
				switch (_HowSearch)
				{
					case "1": w.Write("начинается c: "+_Number); break;
					case "2": w.Write("содержит: "+_Number); break;
				}
				w.Write("</TD></TR>");
			}
			#endregion

			#region Лица
			//Продавец
			if (_Prodavets.Length>0&&_ProdavetsFlag.Length>0&&!_ProdavetsFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Prodavets);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspПродавцы: </font>");
				switch (_ProdavetsIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					p=new V2.Person(col[i]);
					if (p.Unavailable) continue;
					w.Write("<A href=\""+Settings.person_form+"?id="+p.ID+"\" target=_blank>"+p._Name+"; "+"</A>");
				};
				w.Write("</TD></TR>");
			}
			//Покупатель
			if (_Pokupatel.Length>0&&_PokupatelFlag.Length>0&&!_PokupatelFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Pokupatel);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspПокупатели: </font>");
				switch (_PokupatelIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					p=new V2.Person(col[i]);
					if (p.Unavailable) continue;
					w.Write("<A href=\""+Settings.person_form+"?id="+p.ID+"\" target=_blank>"+p._Name+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			//ГО
			if (_GO.Length>0&&_GOFlag.Length>0&&!_GOFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GO);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspГрузоотправители:</font>");
				switch (_GOIn)
				{
					case "1": w.Write(" равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					p=new V2.Person(col[i]);
					if (p.Unavailable) continue;
					w.Write("<A href=\""+Settings.person_form+"?id="+p.ID+"\" target=_blank>"+p._Name+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			//ГП
			if (_GP.Length>0&&_GPFlag.Length>0&&!_GPFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GP);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspГрузополучатели: </font>");
				switch (_GPIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					p=new V2.Person(col[i]);
					if (p.Unavailable) continue;
					w.Write("<A href=\""+Settings.person_form+"?id="+p.ID+"\" target=_blank>"+p._Name+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			#endregion

			#region Связи Основания
			//Договор
			if (_Dogovor.Length>0&&_DogovorFlag.Length>0&&!_DogovorFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Dogovor);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspДоговора: </font>");
				switch (_DogovorIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					d=new V2.Docs.Doc(col[i]);
					if (d.Unavailable) continue;
					w.Write("<A href=\"javascript:docView_show("+d._ID+")"+"\";"+">"+d.FullName+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			//Приложение
			if (_Pril.Length>0&&_PrilFlag.Length>0&&!_PrilFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Pril);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspПриложения: </font>");
				switch (_PrilIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};
				for(int i=0; i<col.Count;i++)
				{
					d=new V2.Docs.Doc(col[i]);
					if (d.Unavailable) continue;
					w.Write("<A href=\"javascript:docView_show("+d._ID+")"+"\";"+">"+d.FullName+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			//Другие
			if (_OtherParent.Length>0&&_OtherParentFlag.Length>0&&!_OtherParentFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_OtherParent);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspДругие документы: </font>");
				switch (_OtherParentIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};
				for(int i=0; i<col.Count;i++)
				{
					d=new V2.Docs.Doc(col[i]);
					if (d.Unavailable) continue;
					w.Write("<A href=\"javascript:docView_show("+d._ID+")"+"\";"+">"+d.FullName+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}

			#endregion

			#region Связи Вытекающие
			//Фактура
			if (_Schet.Length>0&&_SchetFlag.Length>0&&!_SchetFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Schet);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspСчет фактура: </font>");
				switch (_SchetIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};
				for(int i=0; i<col.Count;i++)
				{
					d=new V2.Docs.Doc(col[i]);
					if (d.Unavailable) continue;
					w.Write("<A href=\"javascript:docView_show("+d._ID+")"+"\";"+">"+d.FullName+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			//Инвойс
			if (_Invoice.Length>0&&_InvoiceFlag.Length>0&&!_InvoiceFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Invoice);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspИнвойс: </font>");
				switch (_InvoiceIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					d=new V2.Docs.Doc(col[i]);
					if (d.Unavailable) continue;
					w.Write("<A href=\"javascript:docView_show("+d._ID+")"+"\";"+">"+d.FullName+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			//Другие
			if (_OtherChild.Length>0&&_OtherChildFlag.Length>0&&!_OtherChildFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_OtherChild);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspДругие документы: </font>");
				switch (_OtherChildIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					d=new V2.Docs.Doc(col[i]);
					if (d.Unavailable) continue;
					w.Write("<A href=\"javascript:docView_show("+d._ID+")"+"\";"+">"+d.FullName+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}

			#endregion

			#region Транспортные узлы

			if (_GOWesel.Length>0&&_GOWeselFlag.Length>0&&!_GOWeselFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GOWesel);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspПункт отправления: </font>");
				switch (_GOWeselIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					ws=new V2.TRWesel(col[i]);
					if (ws.Unavailable) continue;
					w.Write("["+ws._ID.PadLeft(6,'0')+"] "+ws._Name + ((ws._RW.Length>0&&!ws.RW.Unavailable)?" ["+ws.RW._Name+"]":"")+"; ");
				}
				w.Write("</TD></TR>");
			}

			if (_GPWesel.Length>0&&_GPWeselFlag.Length>0&&!_GPWeselFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GPWesel);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspПункт назначения: </font>");
				switch (_GPWeselIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					ws=new V2.TRWesel(col[i]);
					if (ws.Unavailable) continue;
					w.Write("["+ws._ID.PadLeft(6,'0')+"] "+ws._Name + ((ws._RW.Length>0&&!ws.RW.Unavailable)?" ["+ws.RW._Name+"]":"")+"; ");
				}
				w.Write("</TD></TR>");
			}
			#endregion

			#region Склады
			if (_SkladFrom.Length>0&&_SkladFromFlag.Length>0&&!_SkladFromFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_SkladFrom);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspСклад отправления: </font>");
				switch (_SkladFromIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					mr=new V2.Persons.Sklad2(col[i]);
					if (mr.Unavailable) continue;
					w.Write("<A href=\""+Settings.store_form+"?id="+mr.ID+"\" target=_blank>"+mr._Name+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			if (_SkladTo.Length>0&&_SkladToFlag.Length>0&&!_SkladToFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_SkladTo);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspСклад назначения: </font>");
				switch (_SkladToIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					mr=new V2.Persons.Sklad2(col[i]);
					if (mr.Unavailable) continue;
					w.Write("<A href=\""+Settings.store_form+"?id="+mr.ID+"\" target=_blank>"+mr._Name+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}

			#endregion

			#region Ресурсы
			if (_MrisSale.Length>0&&_MrisSaleFlag.Length>0&&!_MrisSaleFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSale);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspПродукты: </font>");
				switch (_MrisSaleIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					rs = new V2.Resources.Resource(col[i]);
					if (rs.Unavailable) continue;
					w.Write("<A href=\""+Settings.store_form+"?id="+rs.ID+"\" target=_blank>"+rs._Name+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			#endregion

			#region Количество продуктов
			if (_KolMrisFlag.Length>0&&!_KolMrisFlag.Equals("0"))
			{
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspКоличество продуктов: </font>");
				if (_KolMrisFrom.Length>0) w.Write("Больше или равно: "+_KolMrisFrom+"  ");
				if (_KolMrisTo.Length>0) w.Write("Меньше или равно: "+_KolMrisTo);
				w.Write("</TD></TR>");
			}
			#endregion

			#region Услуга

			if (_FactUsl.Length>0&&_FactUslFlag.Length>0&&!_FactUslFlag.Equals("0"))
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_FactUsl);

				w.Write("<TR><TD><font class=\"groupHeader\">&nbspУслуги: </font>");
				switch (_FactUslIn)
				{
					case "1": w.Write("равно: "); break;
					case "2": w.Write("<Font color=\"red\">не равно</Font>: "); break;
				};

				for(int i=0; i<col.Count;i++)
				{
					rs = new V2.Resources.Resource(col[i]);
					if (rs.Unavailable) continue;
					w.Write("<A href=\""+Settings.resource_form+"?id="+rs.ID+"\" target=_blank>"+rs.Name+"; "+"</A>");
				}
				w.Write("</TD></TR>");
			}
			#endregion

			#region Количество услуг
			if (_KolFlag.Length>0&&!_KolFlag.Equals("0"))
			{
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspКоличество услуг: </font>");
				if (_KolFrom.Length>0) w.Write("Больше или равно: "+_KolFrom+"  ");
				if (_KolTo.Length>0) w.Write("Меньше или равно: "+_KolTo);
				w.Write("</TD></TR>");
			}
			#endregion

			#region Валюта
			if (_Cur.Length>0&&_CurFlag.Length>0&&!_CurFlag.Equals("0"))
			{
				rs = new V2.Resources.Currency(_Cur);
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspВалюта: </font>");
				switch (_CurIn)
				{
					case "1": w.Write("равна: "+rs._Name); break;
					case "2": w.Write("<Font color=\"red\">не равна</Font>: "+rs._Name); break;
				}
				w.Write("</TD></TR>");
			}
			#endregion

			#region Сумма продуктов
			if (_SumMrisFlag.Length>0&&!_SumMrisFlag.Equals("0"))
			{
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspСумма продуктов: </font>");
				if (_SumMrisFrom.Length>0) w.Write("Больше или равно: "+_SumMrisFrom+"  ");
				if (_SumMrisTo.Length>0) w.Write("Меньше или равно: "+_SumMrisTo);
				w.Write("</TD></TR>");
			}
			#endregion

			#region Сумма услуг
			if (_SumFlag.Length>0&&!_SumFlag.Equals("0"))
			{
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspСумма услуг: </font>");
				if (_SumFrom.Length>0) w.Write("Больше или равно: "+_SumFrom+"  ");
				if (_SumTo.Length>0) w.Write("Меньше или равно: "+_SumTo);
				w.Write("</TD></TR>");
			}
			#endregion

			#region Подписи
			if (!_Sign0Flag.Equals("0")&&_Sign0Flag.Length>0||!_SignMeFlag.Equals("0")&&_SignMeFlag.Length>0||!_SignEmlFlag.Equals("0")&&_SignEmlFlag.Length>0||!_SignNoEmlFlag.Equals("0")&&_SignNoEmlFlag.Length>0||!_Sign1Flag.Equals("0")&&_Sign1Flag.Length>0)
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspПодписи: </font>");

			if (_Sign0Flag.Length>0&&!_Sign0Flag.Equals("0"))
			{
				if (_Sign0.Length==0||_Sign0.Equals("0")) w.Write ("Документ <Font color=\"red\">не</Font> подписан; ");
				else w.Write ("Документ подписан; ");
			}
			if (_SignMeFlag.Length>0&&!_SignMeFlag.Equals("0"))
			{
				if (_SignMe.Length==0||_SignMe.Equals("0")) w.Write ("Документ мной <Font color=\"red\">не</Font> подписан; ");
				else w.Write("Документ мной подписан; ");
			}
			if (_SignEmlFlag.Length>0&&!_SignEmlFlag.Equals("0"))
			{
				eml = new Kesco.Lib.Web.Corporate.Employee (_SignEml);
                w.Write("Документ подписан сотрудником: " + eml.UserName(true) + "; ");
			}
			if (_SignNoEmlFlag.Length>0&&!_SignNoEmlFlag.Equals("0"))
			{
				eml = new Kesco.Lib.Web.Corporate.Employee (_SignNoEml);
                w.Write("Документ <Font color=\"red\">не</Font> подписан сотрудником: " + eml.UserName(true) + "; ");
			}
			if (_Sign1Flag.Length>0&&!_Sign1Flag.Equals("0"))
			{
				if (_Sign1.Length==0||_Sign1.Equals("0")) w.Write ("Документ <Font color=\"red\">не</Font> выполнен; ");
				else w.Write("Документ выполнен; ");
			}
			w.Write("</TD></TR>");

			#endregion

			#region Хранение
			if (!_EFFlag.Equals("0")&&_EFFlag.Length>0||!_ImgDocFlag.Equals("0")&&_ImgDocFlag.Length>0)
			{
				w.Write("<TR><TD><font class=\"groupHeader\">&nbspХранение данных: </font>");
				if (_EFFlag.Length>0&&!_EFFlag.Equals("0"))
				{
					if (_EF.Length==0||_EF.Equals("0")) w.Write("Документ <Font color=\"red\">не</Font> имеет электронную форму; ");
					else w.Write("Документ имеет электронную форму; ");
				}
			}
			if (_ImgDocFlag.Length>0&&!_ImgDocFlag.Equals("0"))
			{
				if (_ImgDoc.Length==0||_ImgDoc.Equals("0")) w.Write("Документ <Font color=\"red\">не</Font> имеет изображение; ");
				else w.Write("Документ имеет изображение; ");
			}
			#endregion

			#region Дополнительно - Фин. операции
			if (!_FOFlag.Equals("0")&&_FOFlag.Length>0)
			{
				if (_FO.Length==0||_FO.Equals("0")) w.Write("Документ <Font color=\"red\">не</Font> имеет фин. операций;");
				else w.Write("Документ имеет фин. операции;");
			}
			#endregion

			w.Write("<TR><TD style=\"FONT-SIZE: 2pt\">&nbsp</TD></TR>");
			w.Write("</TABLE>");
		}

		private void RenderHeaderDate( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w )
		{
			//page.JS.Write("document.all('rptHeader').innerHTML +=' на ' + Kesco_ClientToLocalTime('{0}','{1}');", DateTime.Now.ToUniversalTime().ToString( "yyyy-MM-dd HH:mm:ss" ), "dd.mm.yy hh:mi" );
		}


		public delegate void RenderItogDelegate(V3.Page page, TextWriter w, string sql);
		public void RefreshItog(V3.Page page, string sql, string header, bool img, bool headerDate, bool filterDetails, RenderItogDelegate renderItog)
		{
			System.IO.StringWriter wHeader = new StringWriter();
			System.IO.StringWriter wFilter=new StringWriter();
			System.IO.StringWriter wContent=new StringWriter();

			if (img) wHeader.Write("<IMG alt='' src='/styles/reports.gif' align=absmiddle>&nbsp;");
			wHeader.Write(header);
			if( headerDate ) RenderHeaderDate(page,wHeader);
			if( filterDetails ) RenderFilterDetails(wFilter);
			renderItog(page,wContent,sql);

			page.JS.Write("document.rptHeader={0};",page.AddJSArg(wHeader.ToString()));
			page.JS.Write("document.filterContent={0};",page.AddJSArg(wFilter.ToString()));
			page.JS.Write("document.prnContent={0};",page.AddJSArg(wContent.ToString()));
			page.JS.Write("Kesco.windowOpen('print.aspx', '_blank', null, 'filter');");
		}


		#region NewReports

		string eval0(Match m)
		{
			string s="";
			for(int i=0;i<m.Value.Length;i++) s+="&nbsp;";
			return	s;
		}


		void FillDtByQuery(DataTable dt,string sql)
		{
			FillDtByQuery(dt,sql, true);
		}

		void FillDtByQuery(DataTable dt,string sql, bool where)
		{
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(string.Format(sql, WhereClauseAdd(false), WhereClauseResourceAdd(where), WhereClauseUslResourceAdd(where)), dt);

			if (dt.Rows.Count==0)
				ShowException("Отсутствуют данные, удовлетворяющие условиям фильтрации");
		}


		void GetDogovorTextWithPerson2(string _id, ref string dogovorText)
		{
			if (_id.Length==0) return;

			V2.Docs.Dogovora.Dogovor d=new V2.Docs.Dogovora.Dogovor(_id);

			if (d.Unavailable) {dogovorText="#"+_id; return;}
			dogovorText = d.FullName;

			if (d.DataUnavailable) return;

			if (d._Person2.Length>0)
			{
				V2.Person p=d.Person2;
				if (p.Unavailable) return;
				dogovorText=p._Name +"; " + dogovorText;
			}
		}


		void GetDogovorText(string _id, ref string dogovorText)
		{
			if (_id.Length==0) return;

			V2.Docs.Dogovora.Dogovor d=new V2.Docs.Dogovora.Dogovor(_id);

			if (d.Unavailable) {dogovorText="#"+_id; return;}
			dogovorText = d.FullName;

			if (d.DataUnavailable) return;
		}


		#region Количественный анализ продаж по номенклатуре

		/// <summary>
		/// Количественный анализ продаж по номенклатуре
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog11(V3.Page page,string sql)
		{
			RefreshItog(page,sql,"Анализ продаж",true, true, true, new RenderItogDelegate(RenderItog11));
		}

		void RenderItog11(V3.Page page, TextWriter w,string sql)
		{
			DataTable dt=new DataTable("Full");
			DataView dv=new DataView();

			FillDtByQuery(dt,sql);
			dv.Table=dt;

			dv.Sort="КодЕдиницыИзмерения, РесурсРус";

			DataTable dtGroup=new DataTable("Group");
			dtGroup.Columns.Add("КодЕдиницыИзмерения");
			dtGroup.Columns.Add("Количество", typeof(Double));
			dtGroup.Columns.Add("Упаковано", typeof(Double));

			DataRow dr=null;
			string e="";
			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодЕдиницыИзмерения"].ToString().Equals(e)) continue;
				e=dv[i]["КодЕдиницыИзмерения"].ToString();
				dr=dtGroup.NewRow();
				dr[0]=e;
				dr[1]=dt.Compute("SUM(Количество)","КодЕдиницыИзмерения="+e);
				dr[2]=dt.Compute("SUM(Упаковано)","КодЕдиницыИзмерения="+e);
				dtGroup.Rows.Add(dr);
			}

			RenderTableBegin(w);

			#region Header
				RenderTrBeginHFR(w);
					RenderTdBeginFC(w,"width='300px'");
						w.Write("Ресурс");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Кол-во");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Ед.Изм.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("В уп.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Уп-ка");
					RenderTdEnd(w);
				RenderTrEnd(w);
			#endregion

			V2.Resources.Unit un=null;
			string _un="";
			double d;
			dv.Sort="РесурсРус";
			for(int i=0; i<dtGroup.Rows.Count;i++)
			{
				dr=dtGroup.Rows[i];

				#region Детализации группы
				dv.RowFilter="КодЕдиницыИзмерения="+dr[0].ToString();

				for(int j=0; j<dv.Count;j++)
				{
						un= new V2.Resources.Unit(dv[j]["КодЕдиницыИзмерения"].ToString());
						if (un.Unavailable) _un="&nbsp;";
						else _un=un._SymbolRus;

						RenderTrBeginFR(w);
							RenderTdBeginFC(w,"");
								w.Write(dv[j]["РесурсРус"]);
							RenderTdEnd(w);
							RenderTdBeginC(w," align='right' noWrap");
								d = (double)dv[j]["Количество"];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='center' noWrap");
								w.Write(_un);
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='right' noWrap");
								d = (double)dv[j]["Упаковано"];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='center' noWrap");
								un= new V2.Resources.Unit(dv[j]["КодУпаковки"].ToString());
								if (un.Unavailable) w.Write("&nbsp;");
								else w.Write(un._SymbolRus);
							RenderTdEnd(w);
						RenderTrEnd(w);
				}
				#endregion

				un= new V2.Resources.Unit(dr[0].ToString());
				if (un.Unavailable) _un="&nbsp;";
				else _un=un._SymbolRus;

				#region Промежуточные итоги
				RenderTrBeginHR(w);
					RenderTdBeginFC(w,"align='right'");
						w.Write("<b><i>Итого</i>:<b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
							d = (double)dr[1];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='center' noWrap");
						w.Write("<b>");
							w.Write(_un);
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
							d = (double)dr[2];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"");
						w.Write("&nbsp;");
					RenderTdEnd(w);

				RenderTrEnd(w);
				#endregion
			}

			RenderTableEnd(w);
		}

		#endregion


		#region Количественный анализ продаж по конрагентам
		/// <summary>
		/// Количественный анализ продаж по конрагентам
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog12(V3.Page page,string sql)
		{
			RefreshItog(page,sql,"Анализ продаж",true, true, true, new RenderItogDelegate(RenderItog12));
		}

		void RenderItog12(V3.Page page, TextWriter w,string sql)
		{
			DataTable dt=new DataTable("Full");
			DataView dv=new DataView();

			FillDtByQuery(dt,sql);
			dv.Table=dt;

			dv.Sort="КодЕдиницыИзмерения, Покупатель";

			DataTable dtGroup=new DataTable("Group");
			dtGroup.Columns.Add("КодЕдиницыИзмерения");
			dtGroup.Columns.Add("Количество", typeof(Double));
			dtGroup.Columns.Add("Упаковано", typeof(Double));

			DataRow dr=null;
			string e="";
			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодЕдиницыИзмерения"].ToString().Equals(e)) continue;
				e=dv[i]["КодЕдиницыИзмерения"].ToString();
				dr=dtGroup.NewRow();
				dr[0]=e;
				dr[1]=dt.Compute("SUM(Количество)","КодЕдиницыИзмерения="+e);
				dr[2]=dt.Compute("SUM(Упаковано)","КодЕдиницыИзмерения="+e);
				dtGroup.Rows.Add(dr);
			}

			RenderTableBegin(w);

			#region Header
				RenderTrBeginHFR(w);
					RenderTdBeginFC(w,"width='300px'");
						w.Write("Контрагент(Покупатель)");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Кол-во");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Ед.Изм.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("В уп.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Уп-ка");
					RenderTdEnd(w);
				RenderTrEnd(w);
			#endregion

			V2.Resources.Unit un=null;
			string _un="";
			double d;
			for(int i=0; i<dtGroup.Rows.Count;i++)
			{
				dr=dtGroup.Rows[i];

				#region Детализации группы
				dv.RowFilter="КодЕдиницыИзмерения="+dr[0].ToString();
				for(int j=0; j<dv.Count;j++)
				{
					un= new V2.Resources.Unit(dv[j]["КодЕдиницыИзмерения"].ToString());
					if (un.Unavailable) _un="&nbsp;";
					else _un=un._SymbolRus;

					RenderTrBeginFR(w);
						RenderTdBeginFC(w,"");
							w.Write(dv[j]["Покупатель"]);
						RenderTdEnd(w);
						RenderTdBeginC(w," align='right' noWrap");
						d = (double)dv[j]["Количество"];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
							w.Write(_un);
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
							d = (double)dv[j]["Упаковано"];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
							if (dv[j]["КодУпаковки"].Equals(System.DBNull.Value)) w.Write("&nbsp;");
							else
							{
								un= new V2.Resources.Unit(dv[j]["КодУпаковки"].ToString());
								if (un.Unavailable) w.Write("&nbsp;");
								else w.Write(un._SymbolRus);
							}
						RenderTdEnd(w);
					RenderTrEnd(w);
				}
				#endregion
				un= new V2.Resources.Unit(dr[0].ToString());
				if (un.Unavailable) _un="&nbsp;";
				else _un=un._SymbolRus;

				#region Промежуточные итоги
				RenderTrBeginHR(w);
					RenderTdBeginFC(w,"align='right'");
						w.Write("<b><i>Итого</i>:<b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
							d = (double)dr[1];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='center' noWrap");
						w.Write("<b>");
							w.Write(_un);
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
							d = (double)dr[2];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"");
						w.Write("&nbsp;");
					RenderTdEnd(w);

				RenderTrEnd(w);
				#endregion
			}

			RenderTableEnd(w);
		}

		#endregion


		#region Количественный анализ продаж по конрагентам и наменклатуре
		/// <summary>
		/// Количественный анализ продаж по конрагентам и наменклатуре
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog13(V3.Page page,string sql)
		{
			RefreshItog(page,sql,"Анализ продаж",true, true, true, new RenderItogDelegate(RenderItog13));
		}
		void RenderItog13(V3.Page page, TextWriter w,string sql)
		{
			DataTable dt=new DataTable("Full");
			DataView dv=new DataView();
			DataView dvGroup=new DataView();

			FillDtByQuery(dt,sql);
			dv.Table=dt;


			dv.Sort="КодЕдиницыИзмерения, Покупатель";
			DataRow dr=null;
			string e="";
			string p="";

			#region Group 0
			DataTable dtGroup0=new DataTable("Group0");
			dtGroup0.Columns.Add("КодЕдиницыИзмерения");
			dtGroup0.Columns.Add("Количество", typeof(Double));
			dtGroup0.Columns.Add("Упаковано", typeof(Double));

			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодЕдиницыИзмерения"].ToString().Equals(e)) continue;
				e=dv[i]["КодЕдиницыИзмерения"].ToString();
				dr=dtGroup0.NewRow();
				dr[0]=e;
				dr[1]=dt.Compute("SUM(Количество)","КодЕдиницыИзмерения="+ e);
				dr[2]=dt.Compute("SUM(Упаковано)","КодЕдиницыИзмерения="+ e);
				dtGroup0.Rows.Add(dr);
			}

			#endregion

			#region Group 1
			DataTable dtGroup1=new DataTable("Group1");
			dtGroup1.Columns.Add("КодЕдиницыИзмерения");
			dtGroup1.Columns.Add("КодПокупателя");
			dtGroup1.Columns.Add("Покупатель");
			dtGroup1.Columns.Add("Количество", typeof(Double));
			dtGroup1.Columns.Add("Упаковано", typeof(Double));


			e=""; p="";
			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодЕдиницыИзмерения"].ToString().Equals(e)&&dv[i]["КодПокупателя"].ToString().Equals(p)) continue;
				e=dv[i]["КодЕдиницыИзмерения"].ToString();
				p=dv[i]["КодПокупателя"].ToString();
				dr=dtGroup1.NewRow();
				dr[0]=e;
				dr[1]=p;
				dr[2]=dv[i]["Покупатель"].ToString();
				dr[3]=dt.Compute("SUM(Количество)","КодЕдиницыИзмерения="+ e + " AND КодПокупателя=" + p);
				dr[4]=dt.Compute("SUM(Упаковано)","КодЕдиницыИзмерения="+ e + " AND КодПокупателя=" + p);
				dtGroup1.Rows.Add(dr);
			}

			#endregion

			RenderTableBegin(w);

			#region Header
				RenderTrBeginHFR(w);
					RenderTdBeginFC(w,"width='300px'");
						w.Write("Контрагенты/Номенклатура");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Кол-во");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Ед.Изм.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("В уп.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Уп-ка");
					RenderTdEnd(w);
				RenderTrEnd(w);
			#endregion

			V2.Resources.Unit un=null;
			string _un="";
			double d;

			dvGroup.Table=dtGroup1;
			dvGroup.Sort="Покупатель";
			dv.Sort="РесурсРус";
			for(int i=0; i<dtGroup0.Rows.Count;i++)
			{

				dvGroup.RowFilter="КодЕдиницыИзмерения="+dtGroup0.Rows[i][0].ToString();

				for(int j=0; j<dvGroup.Count;j++)
				{
					un= new V2.Resources.Unit(dvGroup[j][0].ToString());
					if (un.Unavailable) _un="&nbsp;";
					else _un=un._SymbolRus;

					#region Промежуточные итоги
						RenderTrBeginHR(w);
							RenderTdBeginFC(w,"align='left'");
									w.Write(dvGroup[j][2]);
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='right' noWrap");
								d = (double)dvGroup[j][3];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='center' noWrap");
								w.Write(_un);
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='right' noWrap");
								d = (double)dvGroup[j][4];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							RenderTdEnd(w);
							RenderTdBeginC(w,"");
								w.Write("&nbsp;");
							RenderTdEnd(w);
						RenderTrEnd(w);
					#endregion

					dv.RowFilter="КодЕдиницыИзмерения="+dvGroup[j][0].ToString() +  "AND КодПокупателя=" + dvGroup[j][1].ToString();
					#region Детализация
					for(int k=0; k<dv.Count; k++)
					{

						RenderTrBeginFR(w);
							RenderTdBeginFC(w,"");
								w.Write(dv[k]["РесурсРус"]);
							RenderTdEnd(w);
							RenderTdBeginC(w," align='right' noWrap");
								d = (double)dv[k]["Количество"];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='center' noWrap");
								w.Write(_un);
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='right' noWrap");
								d = (double)dv[k]["Упаковано"];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='center' noWrap");
								un= new V2.Resources.Unit(dv[k]["КодУпаковки"].ToString());
								if (un.Unavailable) w.Write("&nbsp;");
								else w.Write(un._SymbolRus);
							RenderTdEnd(w);
						RenderTrEnd(w);
					}
					#endregion
				}

				dr=dtGroup0.Rows[i];
				#region Промежуточные итоги
					RenderTrBeginHR(w);
						RenderTdBeginFC(w,"align='right'");
							w.Write("<b><i>");
								w.Write("Итого");
							w.Write("</i></b>:");
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
							w.Write("<b>");
								d = (double)dr[1];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							w.Write("</b>");
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
							w.Write("<b>");
								w.Write(_un);
							w.Write("</b>");
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
							w.Write("<b>");
								d =(double)dr[2];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							w.Write("</b>");
						RenderTdEnd(w);
						RenderTdBeginC(w,"");
							w.Write("&nbsp;");
						RenderTdEnd(w);
					RenderTrEnd(w);
				#endregion

			}

			RenderTableEnd(w);
		}

		#endregion


		#region Количественный анализ продаж по договорам
		/// <summary>
		/// Количественный анализ продаж по договорам
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog14(V3.Page page,string sql)
		{
			RefreshItog(page,sql,"Анализ продаж",true, true, true, new RenderItogDelegate(RenderItog14));
		}
		void RenderItog14(V3.Page page, TextWriter w,string sql)
		{
			DataTable dt=new DataTable("Full");
			DataView dv=new DataView();
			DataView dvGroup=new DataView();

			FillDtByQuery(dt,sql);
			dv.Table=dt;


			dv.Sort="КодЕдиницыИзмерения, КодДоговора";
			DataRow dr=null;
			string e="";
			string p="";
			string pText="";

			#region Group 0
			DataTable dtGroup0=new DataTable("Group0");
			dtGroup0.Columns.Add("КодЕдиницыИзмерения");
			dtGroup0.Columns.Add("Количество", typeof(Double));
			dtGroup0.Columns.Add("Упаковано", typeof(Double));

			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодЕдиницыИзмерения"].ToString().Equals(e)) continue;
				e=dv[i]["КодЕдиницыИзмерения"].ToString();
				dr=dtGroup0.NewRow();
				dr[0]=e;
				dr[1]=dt.Compute("SUM(Количество)","КодЕдиницыИзмерения="+ e);
				dr[2]=dt.Compute("SUM(Упаковано)","КодЕдиницыИзмерения="+ e);
				dtGroup0.Rows.Add(dr);
			}

			#endregion

			#region Group 1
			DataTable dtGroup1=new DataTable("Group1");
			dtGroup1.Columns.Add("КодЕдиницыИзмерения");
			dtGroup1.Columns.Add("КодДоговора");
			dtGroup1.Columns.Add("Договор");
			dtGroup1.Columns.Add("Количество", typeof(Double));
			dtGroup1.Columns.Add("Упаковано", typeof(Double));


			e=""; p="";
			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодЕдиницыИзмерения"].ToString().Equals(e)&&dv[i]["КодДоговора"].ToString().Equals(p)) continue;
				e=dv[i]["КодЕдиницыИзмерения"].ToString();
				p=dv[i]["КодДоговора"].ToString();
				dr=dtGroup1.NewRow();
				dr[0]=e;
				dr[1]=p;
				GetDogovorTextWithPerson2(dv[i]["КодДоговора"].ToString(), ref pText);
				dr[2]=pText; pText="";
				dr[3]=dt.Compute("SUM(Количество)","КодЕдиницыИзмерения="+ e + " AND КодДоговора=" + p);
				dr[4]=dt.Compute("SUM(Упаковано)","КодЕдиницыИзмерения="+ e + " AND КодДоговора=" + p);
				dtGroup1.Rows.Add(dr);
			}

			#endregion

			RenderTableBegin(w);

			#region Header
				RenderTrBeginHFR(w);
					RenderTdBeginFC(w,"width='300px'");
						w.Write("Договор/Номенклатура");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Кол-во");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Ед.Изм.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("В уп.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Уп-ка");
					RenderTdEnd(w);
				RenderTrEnd(w);
			#endregion

			V2.Resources.Unit un=null;
			string _un="";
			double d;


			dvGroup.Table=dtGroup1;
			dvGroup.Sort="Договор";
			dv.Sort="РесурсРус";
			for(int i=0; i<dtGroup0.Rows.Count;i++)
			{

				dvGroup.RowFilter="КодЕдиницыИзмерения="+dtGroup0.Rows[i][0].ToString();

				for(int j=0; j<dvGroup.Count;j++)
				{
					un= new V2.Resources.Unit(dvGroup[j][0].ToString());
					if (un.Unavailable) _un="&nbsp;";
					else _un=un._SymbolRus;

					#region Промежуточные итоги
					RenderTrBeginHR(w);
						RenderTdBeginFC(w,"align='left'");
							w.Write(dvGroup[j][2]);
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
							d = (double)dvGroup[j][3];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
							w.Write(_un);
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
							d = (double)dvGroup[j][4];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"");
							w.Write("&nbsp;");
						RenderTdEnd(w);
					RenderTrEnd(w);
					#endregion

					dv.RowFilter="КодЕдиницыИзмерения="+dvGroup[j][0].ToString() +  "AND КодДоговора=" + dvGroup[j][1].ToString();
					#region Детализация
					for(int k=0; k<dv.Count; k++)
					{

						RenderTrBeginFR(w);
							RenderTdBeginFC(w,"");
								w.Write(dv[k]["РесурсРус"]);
							RenderTdEnd(w);
							RenderTdBeginC(w," align='right' noWrap");
								d = (double)dv[k]["Количество"];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='center' noWrap");
								w.Write(_un);
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='right' noWrap");
								d = (double)dv[k]["Упаковано"];
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							RenderTdEnd(w);
							RenderTdBeginC(w,"align='center' noWrap");
								un= new V2.Resources.Unit(dv[k]["КодУпаковки"].ToString());
								if (un.Unavailable) w.Write("&nbsp;");
								else w.Write(un._SymbolRus);
							RenderTdEnd(w);
						RenderTrEnd(w);
					}
					#endregion
				}

				dr=dtGroup0.Rows[i];
				#region Промежуточные итоги
				RenderTrBeginHR(w);
					RenderTdBeginFC(w,"align='right'");
						w.Write("<b><i>");
							w.Write("Итого");
						w.Write("</i></b>:");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
							d = (double)dr[1];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='center' noWrap");
						w.Write("<b>");
							w.Write(_un);
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
							d = (double)dr[2];
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"");
						w.Write("&nbsp;");
					RenderTdEnd(w);
				RenderTrEnd(w);
				#endregion

			}

			RenderTableEnd(w);
		}

		#endregion


		#region Количественный анализ продаж по договорам и гп
		/// <summary>
		/// Количественный анализ продаж по договорам и гп
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog15(V3.Page page,string sql)
		{
			RefreshItog(page,sql,"Анализ продаж",true, true, true, new RenderItogDelegate(RenderItog15));
		}
		void RenderItog15(V3.Page page, TextWriter w,string sql)
		{
			DataTable dt=new DataTable("Full");
			DataView dv=new DataView();
			DataView dvGroup=new DataView();

			FillDtByQuery(dt,sql);
			dv.Table=dt;


			dv.Sort="КодЕдиницыИзмерения, КодДоговора, ГП";
			DataRow dr=null;
			string e="";
			string p="";
			string pText="";

			#region Group 0
			DataTable dtGroup0=new DataTable("Group0");
			dtGroup0.Columns.Add("КодЕдиницыИзмерения");
			dtGroup0.Columns.Add("Количество", typeof(Double));
			dtGroup0.Columns.Add("Упаковано", typeof(Double));

			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодЕдиницыИзмерения"].ToString().Equals(e)) continue;
				e=dv[i]["КодЕдиницыИзмерения"].ToString();
				dr=dtGroup0.NewRow();
				dr[0]=e;
				dr[1]=dt.Compute("SUM(Количество)","КодЕдиницыИзмерения="+ e);
				dr[2]=dt.Compute("SUM(Упаковано)","КодЕдиницыИзмерения="+ e);
				dtGroup0.Rows.Add(dr);
			}

			#endregion

			#region Group 1
			DataTable dtGroup1=new DataTable("Group1");
			dtGroup1.Columns.Add("КодЕдиницыИзмерения");
			dtGroup1.Columns.Add("КодДоговора");
			dtGroup1.Columns.Add("Договор");
			dtGroup1.Columns.Add("Количество", typeof(Double));
			dtGroup1.Columns.Add("Упаковано", typeof(Double));


			e=""; p="";
			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодЕдиницыИзмерения"].ToString().Equals(e)&&dv[i]["КодДоговора"].ToString().Equals(p)) continue;
				e=dv[i]["КодЕдиницыИзмерения"].ToString();
				p=dv[i]["КодДоговора"].ToString();
				dr=dtGroup1.NewRow();
				dr[0]=e;
				dr[1]=p;
				GetDogovorText(dv[i]["КодДоговора"].ToString(), ref pText);
				dr[2]=pText + "[" + dv[i]["ГП"].ToString() +"]"; pText="";
				dr[3]=dt.Compute("SUM(Количество)","КодЕдиницыИзмерения="+ e + " AND КодДоговора=" + p);
				dr[4]=dt.Compute("SUM(Упаковано)","КодЕдиницыИзмерения="+ e + " AND КодДоговора=" + p);
				dtGroup1.Rows.Add(dr);
			}

			#endregion

			RenderTableBegin(w);

			#region Header
				RenderTrBeginHFR(w);
					RenderTdBeginFC(w,"width='300px'");
						w.Write("Договор[ГП]/Номенклатура");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Кол-во");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Ед.Изм.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("В уп.");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Уп-ка");
					RenderTdEnd(w);
				RenderTrEnd(w);
			#endregion

			V2.Resources.Unit un=null;
			string _un="";
			double d;


			dvGroup.Table=dtGroup1;
			dvGroup.Sort="Договор";
			dv.Sort="РесурсРус";
			for(int i=0; i<dtGroup0.Rows.Count;i++)
			{

				dvGroup.RowFilter="КодЕдиницыИзмерения="+dtGroup0.Rows[i][0].ToString();

				for(int j=0; j<dvGroup.Count;j++)
				{
					un= new V2.Resources.Unit(dvGroup[j][0].ToString());
					if (un.Unavailable) _un="&nbsp;";
					else _un=un._SymbolRus;

					#region Промежуточные итоги
					RenderTrBeginHR(w);
					RenderTdBeginFC(w,"align='left'");
					w.Write(dvGroup[j][2]);
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
					d = (double)dvGroup[j][3];
					w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
						new System.Text.RegularExpressions.MatchEvaluator(eval0)));
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='center' noWrap");
					w.Write(_un);
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
					d = (double)dvGroup[j][4];
					w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
						new System.Text.RegularExpressions.MatchEvaluator(eval0)));
					RenderTdEnd(w);
					RenderTdBeginC(w,"");
					w.Write("&nbsp;");
					RenderTdEnd(w);
					RenderTrEnd(w);
					#endregion

					dv.RowFilter="КодЕдиницыИзмерения="+dvGroup[j][0].ToString() +  "AND КодДоговора=" + dvGroup[j][1].ToString();
					#region Детализация
					for(int k=0; k<dv.Count; k++)
					{
						RenderTrBeginFR(w);
						RenderTdBeginFC(w,"");
						w.Write(dv[k]["РесурсРус"]);
						RenderTdEnd(w);
						RenderTdBeginC(w," align='right' noWrap");
						d = (double)dv[k]["Количество"];
						w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
							new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
						w.Write(_un);
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
						d = (double)dv[k]["Упаковано"];
						w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
							new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
						un= new V2.Resources.Unit(dv[k]["КодУпаковки"].ToString());
						if (un.Unavailable) w.Write("&nbsp;");
						else w.Write(un._SymbolRus);
						RenderTdEnd(w);
						RenderTrEnd(w);
					}
					#endregion
				}

				dr=dtGroup0.Rows[i];
				#region Промежуточные итоги
				RenderTrBeginHR(w);
				RenderTdBeginFC(w,"align='right'");
				w.Write("<b><i>");
				w.Write("Итого");
				w.Write("</i></b>:");
				RenderTdEnd(w);
				RenderTdBeginC(w,"align='right' noWrap");
				w.Write("<b>");
				d = (double)dr[1];
				w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf,nfi),"[,]?[0]*$",
					new System.Text.RegularExpressions.MatchEvaluator(eval0)));
				w.Write("</b>");
				RenderTdEnd(w);
				RenderTdBeginC(w,"align='center' noWrap");
				w.Write("<b>");
				w.Write(_un);
				w.Write("</b>");
				RenderTdEnd(w);
				RenderTdBeginC(w,"align='right' noWrap");
				w.Write("<b>");
				d = (double)dr[2];
				w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(nf+";-"+nf+";&nbsp;",nfi),"[,]?[0]*$",
					new System.Text.RegularExpressions.MatchEvaluator(eval0)));
				w.Write("</b>");
				RenderTdEnd(w);
				RenderTdBeginC(w,"");
				w.Write("&nbsp;");
				RenderTdEnd(w);
				RenderTrEnd(w);
				#endregion

			}

			RenderTableEnd(w);
		}

		#endregion


		#region Суммовой анализ продаж по номенклатуре
		/// <summary>
		/// Суммовой анализ продаж по номенклатуре
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog16(V3.Page page,string sql)
		{
			RefreshItog(page,sql,"Анализ продаж",true, true, true, new RenderItogDelegate(RenderItog16));
		}

		void RenderItog16(V3.Page page, TextWriter w,string sql)
		{

			DataTable dt=new DataTable("Full");
			DataView dv=new DataView();
			DataView dvGroup=new DataView();

			FillDtByQuery(dt,sql,false);
			dv.Table=dt;


			dv.Sort="Флаг, КодВалюты, РесурсРус";
			DataRow dr=null;
			string e="";
			string p="";


			#region Group 0
			DataTable dtGroup0=new DataTable("Group0");
			dtGroup0.Columns.Add("Флаг");
			dtGroup0.Columns.Add("КодВалюты");
			dtGroup0.Columns.Add("НДСТовары", typeof(Decimal));
			dtGroup0.Columns.Add("ВсегоТовары", typeof(Decimal));
			dtGroup0.Columns.Add("НДСУслуги", typeof(Decimal));
			dtGroup0.Columns.Add("ВсегоУслуги", typeof(Decimal));

			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодВалюты"].ToString().Equals(e)&&dv[i]["Флаг"].ToString().Equals(p)) continue;
				e=dv[i]["КодВалюты"].ToString();
				p=dv[i]["Флаг"].ToString();
				dr=dtGroup0.NewRow();
				dr[0]=p;
				dr[1]=e;
				dr[2]=dt.Compute("SUM(НДСТовары)","КодВалюты="+ e + " AND Флаг=1");
				dr[3]=dt.Compute("SUM(ВсегоТовары)","КодВалюты="+ e + " AND Флаг=1");
				dr[4]=dt.Compute("SUM(НДСУслуги)","КодВалюты="+ e + " AND Флаг=2");
				dr[5]=dt.Compute("SUM(ВсегоУслуги)","КодВалюты="+ e + " AND Флаг=2");
				dtGroup0.Rows.Add(dr);
			}
			#endregion

			RenderTableBegin(w);

			#region Header
				RenderTrBeginHFR(w);
					RenderTdBeginFC(w,"width='300px'");
						w.Write("Номенклатура");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Сумма");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("%");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("В том числе<br>НДС");
					RenderTdEnd(w);
					RenderTdBeginC(w,"noWrap");
						w.Write("Валюта");
					RenderTdEnd(w);
				RenderTrEnd(w);
			#endregion

			dvGroup.Table=dtGroup0;
			dvGroup.Sort="Флаг,КодВалюты";

			V2.Resources.Currency v=null;
			string _v="";
			decimal d;
			for(int i=0;i<dvGroup.Count;i++)
			{
				if (i==0||(i>0&&!dvGroup[i]["Флаг"].Equals(dvGroup[i-1]["Флаг"])))
				{
					RenderTrBeginHFR(w);
						RenderTdBeginFC(w,"colspan='5'");
							w.Write(dvGroup[i]["Флаг"].ToString().Equals("1")?"Товары":"Услуги");
						RenderTdEnd(w);
					RenderTrEnd(w);
				}

				v= new V2.Resources.Currency(dvGroup[i]["КодВалюты"].ToString());
				if (v.Unavailable||dvGroup[i]["КодВалюты"].ToString().Equals("0")) _v="у.е.";
				else _v=v._Name;

				dv.RowFilter="КодВалюты="+dvGroup[i]["КодВалюты"].ToString() + " AND Флаг="+dvGroup[i]["Флаг"].ToString();
				for(int j=0;j<dv.Count;j++)
				{

					RenderTrBeginR(w);
						RenderTdBeginFC(w,"align='left'");
							w.Write(dv[j]["РесурсРус"]);
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
						d = (decimal)(dvGroup[i]["Флаг"].ToString().Equals("1") ? dv[j]["ВсегоТовары"] : dv[j]["ВсегоУслуги"]);
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
							w.Write(dv[j]["СтавкаНДС"].ToString());
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
						d = (decimal)(dvGroup[i]["Флаг"].ToString().Equals("1") ? dv[j]["НДСТовары"] : dv[j]["НДСУслуги"]);
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"");
								w.Write(_v);
						RenderTdEnd(w);

					RenderTrEnd(w);
				}

				#region Промежуточные итоги
					RenderTrBeginHR(w);
						RenderTdBeginFC(w,"align='right'");
							w.Write("<b><i>Всего реализовано на</i>:<b>");
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
							w.Write("<b>");
							d = (decimal)(dvGroup[i]["Флаг"].ToString().Equals("1") ? dvGroup[i]["ВсегоТовары"] : dvGroup[i]["ВсегоУслуги"]);
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							w.Write("</b>");
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
							w.Write("&nbsp;");
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
							w.Write("<b>");
							d = (decimal)(dvGroup[i]["Флаг"].ToString().Equals("1") ? dvGroup[i]["НДСТовары"] : dvGroup[i]["НДСУслуги"]);
								w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
									new System.Text.RegularExpressions.MatchEvaluator(eval0)));
							w.Write("</b>");
						RenderTdEnd(w);
						RenderTdBeginC(w,"");
							w.Write("<b>");
								w.Write(_v);
							w.Write("</b>");
						RenderTdEnd(w);

					RenderTrEnd(w);
				#endregion
			}

			RenderTableEnd(w);
		}

		#endregion


		#region Суммовой анализ продаж по контрагентам
		/// <summary>
		/// Суммовой анализ продаж по контрагентам
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog17(V3.Page page,string sql)
		{
			RefreshItog(page,sql,"Анализ продаж",true, true, true, new RenderItogDelegate(RenderItog17));
		}
		void RenderItog17(V3.Page page, TextWriter w,string sql)
		{

			DataTable dt=new DataTable("Full");
			DataView dv=new DataView();
			DataView dvGroup=new DataView();

			FillDtByQuery(dt, sql, false);
			dv.Table=dt;


			dv.Sort="Флаг, КодВалюты, Покупатель";
			DataRow dr=null;
			string e="";
			string p="";


			#region Group 0
			DataTable dtGroup0=new DataTable("Group0");
			dtGroup0.Columns.Add("Флаг");
			dtGroup0.Columns.Add("КодВалюты");
			dtGroup0.Columns.Add("НДСТовары", typeof(Decimal));
			dtGroup0.Columns.Add("ВсегоТовары", typeof(Decimal));
			dtGroup0.Columns.Add("НДСУслуги", typeof(Decimal));
			dtGroup0.Columns.Add("ВсегоУслуги", typeof(Decimal));

			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодВалюты"].ToString().Equals(e)&&dv[i]["Флаг"].ToString().Equals(p)) continue;
				e=dv[i]["КодВалюты"].ToString();
				p=dv[i]["Флаг"].ToString();
				dr=dtGroup0.NewRow();
				dr[0]=p;
				dr[1]=e;
				dr[2]=dt.Compute("SUM(НДСТовары)","КодВалюты="+ e + " AND Флаг=1");
				dr[3]=dt.Compute("SUM(ВсегоТовары)","КодВалюты="+ e + " AND Флаг=1");
				dr[4]=dt.Compute("SUM(НДСУслуги)","КодВалюты="+ e + " AND Флаг=2");
				dr[5]=dt.Compute("SUM(ВсегоУслуги)","КодВалюты="+ e + " AND Флаг=2");
				dtGroup0.Rows.Add(dr);
			}
			#endregion

			RenderTableBegin(w);

			#region Header
			RenderTrBeginHFR(w);
				RenderTdBeginFC(w,"width='300px'");
					w.Write("Покупатель");
				RenderTdEnd(w);
				RenderTdBeginC(w,"noWrap");
					w.Write("Сумма");
				RenderTdEnd(w);
				RenderTdBeginC(w,"noWrap");
					w.Write("В том числе<br>НДС");
				RenderTdEnd(w);
				RenderTdBeginC(w,"noWrap");
					w.Write("Валюта");
				RenderTdEnd(w);
			RenderTrEnd(w);
			#endregion

			dvGroup.Table=dtGroup0;
			dvGroup.Sort="Флаг,КодВалюты";

			V2.Resources.Currency v=null;
			string _v="";
			decimal d;
			for(int i=0;i<dvGroup.Count;i++)
			{
				if (i==0||(i>0&&!dvGroup[i]["Флаг"].Equals(dvGroup[i-1]["Флаг"])))
				{
					RenderTrBeginHFR(w);
					RenderTdBeginFC(w,"colspan='5'");
					w.Write(dvGroup[i]["Флаг"].ToString().Equals("1")?"Товары":"Услуги");
					RenderTdEnd(w);
					RenderTrEnd(w);
				}

				v= new V2.Resources.Currency(dvGroup[i]["КодВалюты"].ToString());
				if (v.Unavailable||dvGroup[i]["КодВалюты"].ToString().Equals("0")) _v="у.е.";
				else _v=v._Name;

				dv.RowFilter="КодВалюты="+dvGroup[i]["КодВалюты"].ToString() + " AND Флаг="+dvGroup[i]["Флаг"].ToString();
				for(int j=0;j<dv.Count;j++)
				{
					RenderTrBeginR(w);
						RenderTdBeginFC(w,"align='left'");
							w.Write(dv[j]["Покупатель"]);
						RenderTdEnd(w);
							RenderTdBeginC(w,"align='right' noWrap");
							d = (decimal)(dvGroup[i]["Флаг"].ToString().Equals("1") ? dv[j]["ВсегоТовары"] : dv[j]["ВсегоУслуги"]);
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
						d = (decimal)(dvGroup[i]["Флаг"].ToString().Equals("1") ? dv[j]["НДСТовары"] : dv[j]["НДСУслуги"]);
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"");
							w.Write(_v);
						RenderTdEnd(w);
					RenderTrEnd(w);
				}

				#region Промежуточные итоги
				RenderTrBeginHR(w);
					RenderTdBeginFC(w,"align='right'");
						w.Write("<b><i>Всего реализовано на</i>:<b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
						d = (decimal)(dvGroup[i]["Флаг"].ToString().Equals("1") ? dvGroup[i]["ВсегоТовары"] : dvGroup[i]["ВсегоУслуги"]);
						w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
							new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
						d = (decimal)(dvGroup[i]["Флаг"].ToString().Equals("1") ? dvGroup[i]["НДСТовары"] : dvGroup[i]["НДСУслуги"]);
						w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
							new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"");
						w.Write("<b>");
							w.Write(_v);
						w.Write("</b>");
					RenderTdEnd(w);

				RenderTrEnd(w);
				#endregion


			}
			RenderTableEnd(w);
		}

		#endregion


		#region Суммовой анализ продаж по контрагентам и номенклатуре
		/// <summary>
		/// Суммовой анализ продаж по контрагентам и номенклатуре
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog18(V3.Page page,string sql)
		{
			RefreshItog(page,sql,"Анализ продаж",true, true, true, new RenderItogDelegate(RenderItog18));
		}
		void RenderItog18(V3.Page page, TextWriter w,string sql)
		{
			DataTable dt=new DataTable("Full");
			DataView dv=new DataView();
			DataView dvGroup0=new DataView();
			DataView dvGroup1=new DataView();

			FillDtByQuery(dt,sql);
			dv.Table=dt;


			dv.Sort="Флаг, КодВалюты, Покупатель";
			DataRow dr=null;
			string e="";
			string p="";
			string b="";


			#region Group 0
			DataTable dtGroup0=new DataTable("Group0");
			dtGroup0.Columns.Add("Флаг");
			dtGroup0.Columns.Add("КодВалюты");
			dtGroup0.Columns.Add("НДСТовары", typeof(Decimal));
			dtGroup0.Columns.Add("ВсегоТовары", typeof(Decimal));
			dtGroup0.Columns.Add("НДСУслуги", typeof(Decimal));
			dtGroup0.Columns.Add("ВсегоУслуги", typeof(Decimal));

			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодВалюты"].ToString().Equals(e)&&dv[i]["Флаг"].ToString().Equals(p)) continue;
				e=dv[i]["КодВалюты"].ToString();
				p=dv[i]["Флаг"].ToString();
				dr=dtGroup0.NewRow();
				dr[0]=p;
				dr[1]=e;
				dr[2]=dt.Compute("SUM(НДСТовары)","КодВалюты="+ e + " AND Флаг=1");
				dr[3]=dt.Compute("SUM(ВсегоТовары)","КодВалюты="+ e + " AND Флаг=1");
				dr[4]=dt.Compute("SUM(НДСУслуги)","КодВалюты="+ e + " AND Флаг=2");
				dr[5]=dt.Compute("SUM(ВсегоУслуги)","КодВалюты="+ e + " AND Флаг=2");
				dtGroup0.Rows.Add(dr);
			}
			#endregion

			#region Group 1
			DataTable dtGroup1=new DataTable("Group1");
			dtGroup1.Columns.Add("Флаг");
			dtGroup1.Columns.Add("КодВалюты");
			dtGroup1.Columns.Add("КодПокупателя");
			dtGroup1.Columns.Add("Покупатель");
			dtGroup1.Columns.Add("НДСТовары", typeof(Decimal));
			dtGroup1.Columns.Add("ВсегоТовары", typeof(Decimal));
			dtGroup1.Columns.Add("НДСУслуги", typeof(Decimal));
			dtGroup1.Columns.Add("ВсегоУслуги", typeof(Decimal));

			for(int i=0;i<dv.Count;i++)
			{
				if (dv[i]["КодВалюты"].ToString().Equals(e)&&
						dv[i]["Флаг"].ToString().Equals(p)&&
						dv[i]["КодПокупателя"].ToString().Equals(b)) continue;
				e=dv[i]["КодВалюты"].ToString();
				p=dv[i]["Флаг"].ToString();
				b=dv[i]["КодПокупателя"].ToString();
				dr=dtGroup1.NewRow();
				dr[0]=p;
				dr[1]=e;
				dr[2]=b;
				dr[3]=dv[i]["Покупатель"].ToString();
				dr[4]=dt.Compute("SUM(НДСТовары)","КодВалюты="+ e + " AND Флаг=1 AND КодПокупателя="+b);
				dr[5]=dt.Compute("SUM(ВсегоТовары)","КодВалюты="+ e + " AND Флаг=1 AND КодПокупателя="+b);
				dr[6]=dt.Compute("SUM(НДСУслуги)","КодВалюты="+ e + " AND Флаг=2 AND КодПокупателя="+b);
				dr[7]=dt.Compute("SUM(ВсегоУслуги)","КодВалюты="+ e + " AND Флаг=2 AND КодПокупателя="+b);
				dtGroup1.Rows.Add(dr);
			}
			#endregion


			RenderTableBegin(w);

			#region Header
			RenderTrBeginHFR(w);
				RenderTdBeginFC(w,"width='300px'");
					w.Write("Покупатель/Номенклатура");
				RenderTdEnd(w);
				RenderTdBeginC(w,"noWrap");
					w.Write("Сумма");
				RenderTdEnd(w);
				RenderTdBeginC(w,"noWrap");
					w.Write("%");
				RenderTdEnd(w);
				RenderTdBeginC(w,"noWrap");
					w.Write("В том числе<br>НДС");
				RenderTdEnd(w);
				RenderTdBeginC(w,"noWrap");
					w.Write("Валюта");
				RenderTdEnd(w);
			RenderTrEnd(w);
			#endregion

			dvGroup0.Table=dtGroup0;
			dvGroup0.Sort="Флаг,КодВалюты";

			dvGroup1.Table=dtGroup1;
			dvGroup1.Sort="Флаг,КодВалюты,Покупатель";


			V2.Resources.Currency v=null;
			string _v="";
			decimal d;
			for(int i=0;i<dvGroup0.Count;i++)
			{
				if (i==0||(i>0&&!dvGroup0[i]["Флаг"].Equals(dvGroup0[i-1]["Флаг"])))
				{
					RenderTrBeginHFR(w);
					RenderTdBeginFC(w,"colspan='5'");
					w.Write(dvGroup0[i]["Флаг"].ToString().Equals("1")?"Товары":"Услуги");
					RenderTdEnd(w);
					RenderTrEnd(w);
				}

				v= new V2.Resources.Currency(dvGroup0[i]["КодВалюты"].ToString());
				if (v.Unavailable||dvGroup0[i]["КодВалюты"].ToString().Equals("0")) _v="у.е.";
				else _v=v._Name;


				dvGroup1.RowFilter="КодВалюты="+dvGroup0[i]["КодВалюты"].ToString() +
									" AND Флаг="+dvGroup0[i]["Флаг"].ToString();

				for(int k=0; k<dvGroup1.Count;k++)
				{

					#region Итоги по покупателю
					RenderTrBeginHR(w);
						RenderTdBeginFC(w,"align='left'");
							w.Write(dvGroup1[k]["Покупатель"]);
						RenderTdEnd(w);
							RenderTdBeginC(w,"align='right' noWrap");
							d = (decimal)(dvGroup1[k]["Флаг"].ToString().Equals("1") ? dvGroup1[k]["ВсегоТовары"] : dvGroup1[k]["ВсегоУслуги"]);
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
							w.Write("&nbsp;");
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
						d = (decimal)(dvGroup1[k]["Флаг"].ToString().Equals("1") ? dvGroup1[k]["НДСТовары"] : dvGroup1[k]["НДСУслуги"]);
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"");
							w.Write(_v);
						RenderTdEnd(w);
					RenderTrEnd(w);
					#endregion

					dv.RowFilter="КодВалюты="+dvGroup1[k]["КодВалюты"].ToString() +
										" AND Флаг="+dvGroup1[k]["Флаг"].ToString() +
										" AND КодПокупателя="+dvGroup1[k]["КодПокупателя"].ToString();

					#region Детализация по номенклатуре
					for(int j=0;j<dv.Count;j++)
					{

						RenderTrBeginR(w);
						RenderTdBeginFC(w,"align='left'");
							w.Write(dv[j]["РесурсРус"]);
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");

						d = (decimal)(dvGroup1[k]["Флаг"].ToString().Equals("1") ? dv[j]["ВсегоТовары"] : dv[j]["ВсегоУслуги"]);
						w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
							new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='center' noWrap");
							w.Write(dv[j]["СтавкаНДС"].ToString());
						RenderTdEnd(w);
						RenderTdBeginC(w,"align='right' noWrap");
						d = (decimal)(dvGroup1[k]["Флаг"].ToString().Equals("1") ? dv[j]["НДСТовары"] : dv[j]["НДСУслуги"]);
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						RenderTdEnd(w);
							RenderTdBeginC(w,"");
								w.Write(_v);
							RenderTdEnd(w);
						RenderTrEnd(w);
					}
					#endregion
				}

				#region Промежуточные итоги
				RenderTrBeginHR(w);
					RenderTdBeginFC(w,"align='right'");
						w.Write("<b><i>Всего реализовано на</i>:<b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
						d = (decimal)(dvGroup0[i]["Флаг"].ToString().Equals("1") ? dvGroup0[i]["ВсегоТовары"] : dvGroup0[i]["ВсегоУслуги"]);
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"");
						w.Write("&nbsp;");
					RenderTdEnd(w);
					RenderTdBeginC(w,"align='right' noWrap");
						w.Write("<b>");
						d = (decimal)(dvGroup0[i]["Флаг"].ToString().Equals("1") ? dvGroup0[i]["НДСТовары"] : dvGroup0[i]["НДСУслуги"]);
							w.Write(System.Text.RegularExpressions.Regex.Replace(d.ToString(mf,nfi),"[,]?[0]*$",
								new System.Text.RegularExpressions.MatchEvaluator(eval0)));
						w.Write("</b>");
					RenderTdEnd(w);
					RenderTdBeginC(w,"");
					w.Write("<b>");
						w.Write(_v);
					w.Write("</b>");
					RenderTdEnd(w);

				RenderTrEnd(w);
				#endregion
			}

			RenderTableEnd(w);
		}


		#endregion


		#region Реестр транспортных расходов
		/// <summary>
		/// Реестр транспортных расходов
		/// </summary>
		/// <param name="page"></param>
		/// <param name="sql"></param>
		public void RefreshItog19(V3.Page page,string sql)
		{
			System.Text.StringBuilder sb=new System.Text.StringBuilder();
			RenderHeaderItogReestr(page,sb,sql);
			RefreshItog(page,sql,sb.ToString(), false, false,false, new RenderItogDelegate(RenderItog19));
		}

		public void RenderItog19(V3.Page page, TextWriter w,string sql)
		{
			DataTable dt=new DataTable();

			System.Text.StringBuilder sb=new System.Text.StringBuilder();
			sb.AppendFormat(sql,(UseDogovor)?" AND EXISTS(SELECT * FROM vwСвязиДокументов Дог WHERE КодДокументаОснования=@Dogovor AND Дог.КодДокументаВытекающего=ДВыт._КодДокумента AND КодПоляДокумента=442)":"");

			SqlCommand cmd = new SqlCommand( sb.ToString() );
			if( UseDogovor ) cmd.Parameters.Add("@Dogovor",_Dogovor);
			cmd.Parameters.Add("@DateFrom",(_DateFrom.Length==0)? Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today):_DateFrom);
			cmd.Parameters.Add("@DateTo",(_DateTo.Length==0)? Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today):_DateTo);
			cmd.Parameters.Add("@Prod",UseProdavets);
			cmd.Parameters.Add("@Pok",UsePokupatel);
			Env.Docs.Find( cmd, dt );

			w.Write("<table width='100%' cellpadding='0' cellspacing='0' style='BORDER:collapse;'>");

			w.Write("<tr class='GridHeader GridFirstRow GridRow'>");
			w.Write("<td class='GridFirstCell GridCell' width='300px'><b><nobr>Название работы (услуги)</nobr></b></td>");
			w.Write("<td class='GridCell'><b>Ед. изм.</b></td>");
			w.Write("<td class='GridCell'><b>Кол-во</b></td>");
			w.Write("<td class='GridCell'><b><nobr>Цена без НДС</nobr></b></td>");
			w.Write("<td class='GridCell'><b>Сумма</b></td>");
			w.Write("<td class='GridCell'><b>Валюта</b></td>");
			w.Write("</tr>");

			string _idSch="";
			string _idVal="";
			string _val="";
			V2.Resources.Currency val=null;

			for(int i=0; i<dt.Rows.Count;i++)
			{
				DataRow dr=dt.Rows[i];

				if (!_idSch.Equals(dr["КодСчета"].ToString()))
				{
					_idSch=dr["КодСчета"].ToString();

					w.Write("<tr class='GridRow'>");

					w.Write("<td class='GridFirstCell GridCell' colspan=4><b>");
					//page.RenderLinkDoc(w,dr["КодСчета"].ToString());
					w.Write(dr["Счет"]);
					//page.RenderLinkEnd(w);
					w.Write("<b></td>");

					w.Write("<td class='GridCell' align='right'><b>");
					V3.Page.RenderNumber(w,  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str((decimal)dt.Compute("SUM(Всего)","КодСчета="+_idSch), 2), 2);
					w.Write("</b></td>");

					w.Write("<td class='GridCell'><b>");
					if (dr["Курс"].Equals(System.DBNull.Value))
					{
						val=new V2.Resources.Currency(dr["КодВалюты"].ToString());
						if (val.Unavailable) _val=dr["КодВалюты"].ToString();
						else _val=val.CurrencySymbol;
					}
					else _val="у.е.";
					w.Write(_val);
					w.Write("</b></td>");

					w.Write("</tr>");
				}

				w.Write("<tr class='GridRow'>");
				w.Write("<td class='GridFirstCell GridCell'>&nbsp;&nbsp;");
				page.RenderLinkResource(w,dr["КодРесурса"].ToString());
				w.Write(dr["РесурсРус"]);
				page.RenderLinkEnd(w);
				w.Write("</td>");

				w.Write("<td class='GridCell' align='center'>");
				if (dr["КодЕдиницыИзмерения"].Equals(System.DBNull.Value)) w.Write("---");
				else w.Write(dr["Ед"]);

				w.Write("</td>");

				w.Write("<td class='GridCell' align='right'>");
				w.Write(dr["Количество"]);
				w.Write("</td>");

				w.Write("<td class='GridCell' align='right'>");
				V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str((decimal)dr["ЦенаБезНДС"], 2), 2);
				w.Write("</td>");

				w.Write("<td class='GridCell' align='right'>");
				V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str((decimal)dr["Всего"], 2), 2);
				w.Write("</td>");

				w.Write("<td class='GridCell'>");
				w.Write("&nbsp;</td>");

				w.Write("</tr>");

				if (i==dt.Rows.Count-1||i==0) _idVal=dr["КодВалюты"].ToString();
				else _idVal=dt.Rows[i-1]["КодВалюты"].ToString();

				if (i>0&&!dt.Rows[i-1]["КодВалюты"].Equals(dr["КодВалюты"])||i==dt.Rows.Count-1)
				{
					w.Write("<tr class='GridHeader GridRow'>");
					w.Write("<td class='GridFirstCell GridCell' colspan=4 align='right'><b>Итого перевыставлено транспортных расходов на сумму:</b>&nbsp;</td>");
					w.Write("<td class='GridCell' align='right'><b><nobr>");
					V3.Page.RenderNumber(w,  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str((decimal)dt.Compute("SUM(Всего)","КодВалюты="+_idVal), 2) ,2);
					w.Write("</nobr></b></td>");
					w.Write("<td class='GridCell' align='left'><b>"+_val+"</b></td>");
					w.Write("</tr>");
				}
			}
			w.Write("</table>");
			ReestrItogSign(w);
		}


		void ReestrItogSign(TextWriter w)
		{
			w.Write("<br>");
			w.Write("<br>");
			w.Write("<br>");
			w.Write("<br>");
			w.Write("<table width='100%'>");
			w.Write("<tr>");
			w.Write("<td width='50%'><b>От ");
			Person p=new Person(_Prodavets);
			if (!p.Unavailable)
			{
				Person.Card crd=p.GetCard( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo, DateTime.Today));
				if (crd!=null)
					w.Write(p.RusResident ? crd.NameRus : ( crd.NameLat.Length == 0 ? crd.NameRus : crd.NameLat ));
				else
					w.Write(p._Name);
			}
			w.Write("</b></td>");

			Hashtable htR=new Hashtable();
			GetPostEmlByPerson(p._ID,htR,1);
			Hashtable htB=new Hashtable();
			GetPostEmlByPerson(p._ID,htB,2);

			w.Write("<td><b>От ");
			p=new Person(_Pokupatel);
			if (!p.Unavailable)
			{
				Person.Card crd=p.GetCard( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo, DateTime.Today));
				if (crd!=null)
					w.Write( p.RusResident ? crd.NameRus : ( crd.NameLat.Length == 0 ? crd.NameRus : crd.NameLat ));
				else
					w.Write(p._Name);
			}
			w.Write("</b></td>");
			w.Write("</tr>");

			w.Write("<tr>");
			w.Write("<td noWrap><b>{0}</b> ________________/{1}/</td>",htR["post"].ToString(),htR["eml"].ToString());
			w.Write("<td></td>");
			w.Write("</tr>");
			w.Write("<tr>");
			w.Write("<td noWrap><b>Гл. бухгалтер</b> ________________/{0}/</td>",htB["eml"].ToString());
			w.Write("<td><b>Гл. бухгалтер</b></td>");
			w.Write("</tr>");
			w.Write("</table>");
		}


		void RenderHeaderItogReestr(V3.Page page, System.Text.StringBuilder sb,string sql)
		{
			Person p=null;
			Person.Card crd=null;

			sb.Append("<div align=center style='width:100%'>");
			sb.Append("<b>Реестр транспортных расходов (перевыставляемых от поставщиков услуг)<b>");
			sb.Append("<br>");

			if (UseProdavets.Length>0)
			{
				p=new Person(_Prodavets);
				if (!p.Unavailable)
				{
					crd=p.GetCard( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo,DateTime.Today));
					sb.Append(" от ");
					if (crd!=null)
						sb.Append( p.RusResident ? crd.NameRus : ( crd.NameLat.Length == 0 ? crd.NameRus : crd.NameLat ));
					else
						sb.Append(p._Name);
				}
			}

			if (UsePokupatel.Length>0)
			{
				p=new Person(_Pokupatel);
				if (!p.Unavailable)
				{
					crd=p.GetCard( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo,DateTime.Today));
					sb.Append(" на ");
					if (crd!=null)
						sb.Append( p.RusResident ? crd.NameRus : ( crd.NameLat.Length == 0 ? crd.NameRus : crd.NameLat ));
					else
						sb.Append(p._Name);
				}
				sb.Append("<br>");
			}

			if (UseDogovor)
			{
				Doc d=new Doc(_Dogovor);
				if (!d.Unavailable) sb.Append(d.FullName);
				sb.Append("<br>");
			}

			if(_DateFrom.Length==0||_DateTo.Length==0)
			{
				ShowException("Для формирования отчета необходимо указать период.");
				return;
			}
			sb.AppendFormat("за период с {0} по {1}",  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateFrom).ToString("dd.MM.yyyy г."), Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo).ToString("dd.MM.yyyy г."));

			sb.Append("</div>");
		}


		void GetPostEmlByPerson(string _p, Hashtable ht, int tSign)
		{
			ht["eml"]="";
			ht["post"]="";

			DataTable dt = new DataTable();
			string sql=@"
SELECT ИОФРус,Должность FROM Справочники.dbo.vwКарточкиФизЛиц ФизЛица INNER JOIN
(
	SELECT КодЛицаПотомка КодЛица,Описание Должность FROM Справочники.dbo.vwСвязиЛиц Связи
	WHERE КодЛицаРодителя=@КодЛица AND Параметр=@tSign AND КодТипаСвязиЛиц=1 AND @Дата BETWEEN От AND До
) X ON ФизЛица.КодЛица=X.КодЛица
WHERE @Дата BETWEEN От AND До ORDER BY ФИОРус";

			if( !_p.Equals("22018") )
				sql += " DESC";

			SqlCommand cmd = new SqlCommand( sql );
			cmd.Parameters.Add("@КодЛица",_p);
			cmd.Parameters.Add("@Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo,DateTime.Today));
			cmd.Parameters.Add("@tSign",tSign);

			Env.Persons.Find( cmd, dt );

			if (dt.Rows.Count>0)
			{
				ht["post"]=dt.Rows[0]["Должность"];
				ht["eml"]=dt.Rows[0]["ИОФРус"];
			}
			else
			{
				ht["post"]="";
				ht["eml"]="";
			}
		}


		void RenderDVOpenerLink(TextWriter w, string _id)
		{
			w.Write("<a href='#' onclick=\"Kesco.windowOpen('dvopener.ashx?id={0}','_blank',null, 'filter');\">", _id);
		}


		void RenderDVOpenerLinkEnd(TextWriter w)
		{
			w.Write("</a>");
		}


		void Itog20_RenderTRHeader(TextWriter w)
		{
				w.Write("<tr class='GridHeader GridFirstRow GridRow'>");
					w.Write("<td class='GridFirstCell GridCell'>");
						w.Write("Отгрузочные документы");
					w.Write("</td>");
					w.Write("<td class='GridCell'>");
						w.Write("Входящие счета-фактуры");
					w.Write("</td>");
					w.Write("<td class='GridCell'>");
						w.Write("Перевыставленные счета-фактуры и услуги");
					w.Write("</td>");
					w.Write("<td class='GridCell'>");
						w.Write("Сумма с НДС");
					w.Write("</td>");
					w.Write("<td class='GridCell'>");
						w.Write("Валюта");
					w.Write("</td>");
				w.Write("</tr>");
		}


		void Itog20_RenderDetailsSF(V3.Page page, TextWriter w, DataRow drSF, DataTable dtSF, DataTable dtRWR, DataTable dtRWK)
		{
			int rowspan=(int)dtSF.Compute("COUNT(КодПеревыставленногоСФ)","КодПеревыставленногоСФ="+drSF["КодПеревыставленногоСФ"].ToString())+1;

			w.Write("<tr class='GridRow'>");
				w.Write("<td class='GridFirstCell GridCell' rowspan={0} valign='top'>",rowspan);
					Itog20_RenderDetailsRWR(w, drSF, dtSF, dtRWR, dtRWK);
				w.Write("</td>");
				w.Write("<td class='GridCell' rowspan={0} valign='top'>",rowspan);
					Itog20_RenderDetailsSF0(w, drSF, dtSF);
				w.Write("</td>");
				w.Write("<td class='GridCell' align='left' valign='top'><b>");
					RenderDVOpenerLink(w,drSF["КодПеревыставленногоСФ"].ToString());
						w.Write(drSF["ПеревыставленныйСФ"]);
					RenderDVOpenerLinkEnd(w);
				w.Write("</b></td>");
				w.Write("<td class='GridCell' align='right' valign='top' noWrap><b>");
						V3.Page.RenderNumber(w,dtSF.Compute("SUM(ПеревыставленнаяСуммаСНДС)","КодПеревыставленногоСФ="+drSF["КодПеревыставленногоСФ"].ToString()).ToString(),2);
				w.Write("</b></td>");
				w.Write("<td class='GridCell' align='center' valign='top'><b>");
					w.Write(drSF["Валюта"]);
				w.Write("</b></td>");
			w.Write("</tr>");

			Itog20_RenderDetailsUsl(page, w,drSF,dtSF);
		}


		void Itog20_RenderDetailsUsl(V3.Page page, TextWriter w, DataRow drSF, DataTable dtSF)
		{
			DataView dv=new DataView();
			dv.Table=dtSF;
			dv.RowFilter="КодПеревыставленногоСФ="+drSF["КодПеревыставленногоСФ"].ToString();
			dv.Sort="Порядок";

			for(int i=0; i<dv.Count;i++)
			{
				w.Write("<tr class='GridRow'>");
					w.Write("<td align='left' class='GridCell' style='PADDING-LEFT:20px;' valign='top'>");
						page.RenderLinkResource(w,dv[i]["КодПеревыставленнойУслуги"].ToString());
							w.Write(dv[i]["ПеревыставленнаяУслуга"]);
						page.RenderLinkEnd(w);
					w.Write("</td>");
					w.Write("<td class='GridCell' align='right' valign='top' noWrap>");
							V3.Page.RenderNumber(w,dv[i]["ПеревыставленнаяСуммаСНДС"].ToString(),2);
					w.Write("</td>");
					w.Write("<td class='GridCell' align='center' valign='top'>");
						w.Write("&nbsp;");
					w.Write("</td>");
				w.Write("</tr>");
			}
		}


		void Itog20_RenderDetailsSF0(TextWriter w, DataRow drSF, DataTable dtSF)
		{
			DataView dv=new DataView();
			dv.Table=dtSF;
			dv.RowFilter="КодПеревыставленногоСФ="+drSF["КодПеревыставленногоСФ"].ToString();
			dv.Sort="Порядок";

			for(int i=0; i<dv.Count;i++)
			{
				if (i==0||!dv[i]["КодВходящегоСФ"].Equals(dv[i-1]["КодВходящегоСФ"]))
				{
					w.Write("<div>");
						RenderDVOpenerLink(w,dv[i]["КодВходящегоСФ"].ToString());
							w.Write(dv[i]["ВходящийСФ"]);
						RenderDVOpenerLinkEnd(w);
					w.Write("</div>");
				}
			}
		}


		void Itog20_RenderItogo(TextWriter w, DataTable dtSF)
		{
			w.Write("<tr class='gridHeader GridRow'>");
				w.Write("<td class='GridFirstCell GridCell' colspan=3 align='right'><b>");
					w.Write("Итого перевыставлено транспортных расходов на сумму:");
				w.Write("</b></td>");
				w.Write("<td class='GridCell' align='right' noWrap><b>");
					V3.Page.RenderNumber(w,dtSF.Compute("SUM(ПеревыставленнаяСуммаСНДС)","").ToString(),2);
				w.Write("</b></td>");
				w.Write("<td class='GridCell'><b>");
					w.Write(dtSF.Rows[0]["Валюта"]);
				w.Write("</b></td>");
			w.Write("</tr>");
		}


		void Itog20_RenderDetailsRWR(TextWriter w, DataRow drSF, DataTable dtSF, DataTable dtRWR, DataTable dtRWK)
		{
			DataView dv=new DataView();
			dv.Table=dtSF;
			dv.RowFilter="КодПеревыставленногоСФ="+drSF["КодПеревыставленногоСФ"].ToString() + " AND КодПеревыставленнойУслуги <> 44";
			dv.Sort="Порядок";

			Hashtable htRWR=new Hashtable();
			DataView dvRWR=new DataView();
			dvRWR.Table=dtRWR;

			for(int i=0; i<dv.Count;i++)
			{
				dvRWR.RowFilter="GUIDОказаннойУслугиИсходящей='" + dv[i]["GUIDОказаннойУслугиВходящей"].ToString() + "'";
				dvRWR.Sort="ЖДРеестр";
				for(int j=0; j<dvRWR.Count;j++)
				{

					if (!htRWR.ContainsKey(dvRWR[j]["КодЖДРеестра"]))
					{
						htRWR.Add(dvRWR[j]["КодЖДРеестра"],dvRWR[j]["ЖДРеестр"]);
					}
				}
			}

			if (htRWR.Count==0) {w.Write("&nbsp;"); return;}

			foreach(object key in htRWR.Keys)
			{
				w.Write("<div>");
					RenderDVOpenerLink(w,key.ToString());
						w.Write(htRWR[key]);
					RenderDVOpenerLinkEnd(w);
					Itog20_RenderDetailsRWK(w, dtRWK, key.ToString());
				w.Write("</div>");
			}
		}


		void Itog20_RenderDetailsRWK(TextWriter w, DataTable dtRWK, string _rwr)
		{
			DataView dv=new DataView();
			dv.Table=dtRWK;
			dv.RowFilter="КодЖДРеестра=" + _rwr;
			dv.Sort="ЖДКвитанция";

			for(int i=0; i<dv.Count; i++)
			{
				if (i==0||!dv[i]["КодЖДКвитанции"].Equals(dv[i-1]["КодЖДКвитанции"]))
				{
					w.Write("<div><span style='width:20px;'>&nbsp</span>");
						RenderDVOpenerLink(w,dv[i]["КодЖДКвитанции"].ToString());
							w.Write(dv[i]["ЖДКвитанция"]);
						RenderDVOpenerLinkEnd(w);
					w.Write("</div>");
				}
			}
		}


		public void RefreshItog20(V3.Page page,string sql)
		{
			System.Text.StringBuilder sb=new System.Text.StringBuilder();
			RenderHeaderItogReestr(page,sb,sql);

			RefreshItog(page,sql,sb.ToString(), false, false,false, new RenderItogDelegate(RenderItog20));
		}


		public void RenderItog20(V3.Page page, TextWriter w,string sql)
		{
			DataSet ds=new DataSet("Reestr");
			SqlDataAdapter da=null;

			try
			{
				da=new SqlDataAdapter(sql,Kesco.Lib.Web.Config.Settings.DS_document);
				da.SelectCommand.Parameters.Add("@DateFrom",(_DateFrom.Length==0)? Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today):_DateFrom);
				da.SelectCommand.Parameters.Add("@DateTo",(_DateTo.Length==0)? Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today):_DateTo);
				da.SelectCommand.Parameters.Add("@Prod",UseProdavets);
				da.SelectCommand.Parameters.Add("@Pok",UsePokupatel);

				da.Fill(ds);
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}

			if( ds.Tables.Count > 0 )
			{
				DataTable tab = ds.Tables[0];

				w.Write("<table cellpadding=0 cellspacing=0 width='100%'>");
				Itog20_RenderTRHeader(w);

				for(int i=0; i < tab.Rows.Count;i++)
				{
					DataRow dr = tab.Rows[i];
					if( ds.Tables.Count >= 3 && (i==0 || !dr["КодПеревыставленногоСФ"].Equals( tab.Rows[i-1]["КодПеревыставленногоСФ"] )) )
						Itog20_RenderDetailsSF( page, w, dr, ds.Tables[0], ds.Tables[1], ds.Tables[2] );
				}
				if( tab.Rows.Count > 0 )
					Itog20_RenderItogo( w, tab );

				w.Write("</table>");
			}

			ReestrItogSign(w);
		}

		#endregion

		#region Table element renderer
		void RenderTableBegin(TextWriter w)
		{
			w.Write("<table width='100%' style='BORDER-COLLAPSE:collapse;' cellpadding='1' cellspacing='0'>");
		}
		void RenderTableEnd(TextWriter w)
		{
			w.Write("</table>");
		}


		void RenderTrBeginHFR(TextWriter w)
		{
			RenderTrBegin(w,"GridHeader GridFirstRow GridRow");
		}
		void RenderTrBeginFR(TextWriter w)
		{
			RenderTrBegin(w,"GridFirstRow GridRow");
		}

		void RenderTrBeginHR(TextWriter w)
		{
			RenderTrBegin(w,"GridHeader GridRow");
		}
		void RenderTrBeginR(TextWriter w)
		{
			RenderTrBegin(w,"GridRow");
		}

		void RenderTrBegin(TextWriter w, string _class)
		{
			w.Write("<tr style='font-family:Lucida Console;' class='{0}'>", _class);
		}
		void RenderTrEnd(TextWriter w)
		{
			w.Write("</tr>");
		}


		void RenderTdBeginFC(TextWriter w,string _adv)
		{
			RenderTdBegin(w,"GridFirstCell GridCell",_adv);
		}
		void RenderTdBeginC(TextWriter w,string _adv)
		{
			RenderTdBegin(w,"GridCell",_adv);
		}
		void RenderTdBegin(TextWriter w, string _class, string _adv)
		{
			w.Write("<td class='{0}' {1}>", _class, _adv);
		}
		void RenderTdEnd(TextWriter w)
		{
			w.Write("</td>");
		}

		#endregion


		#endregion


		private bool UseDogovor
		{
			get
			{
				if (_Dogovor.Length==0||!_DogovorFlag.Equals("1")||!_DogovorIn.Equals("1")) return false;
				StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Dogovor);
				if (col.Count!=1) return false;
				return true;
			}
		}

		private string UseProdavets
		{
			get
			{
				if (_Prodavets.Length==0||!_ProdavetsFlag.Equals("1")||!_ProdavetsIn.Equals("1")) ShowException("Для формирования отчета необходимо указать продавца.");
				StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Prodavets);
				if (col.Count!=1) ShowException("Для формирования отчета необходимо указать только одного продавца.");
				return _Prodavets;
			}
		}
		private string UsePokupatel
		{
			get
			{
				if (_Pokupatel.Length==0||!_PokupatelFlag.Equals("1")||!_PokupatelIn.Equals("1")) ShowException("Для формирования отчета необходимо указать покупателя.");
				StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Pokupatel);
				if (col.Count!=1) ShowException("Для формирования отчета необходимо указать только одного покупателя.");
				return _Pokupatel;
			}
		}

		private void ShowException(string msg)
		{
			throw new Kesco.Lib.Log.DetailedException(msg,null,false);
		}


		static NumberFormatInfo nfi;
		static string nf="#,##0.000";
		static string mf="#,##0.00";

		static FilterMrisUsl()
		{
			nfi = (NumberFormatInfo)NumberFormatInfo.InvariantInfo.Clone();
			nfi.NumberDecimalSeparator=",";
			nfi.NumberGroupSeparator=" ";


			defaultMapping=new StringDictionary();

			defaultMapping.Add("MUColOrder","colord");
			defaultMapping.Add("MUColVisible","colvis");


			defaultMapping.Add("MUHowSearch","hows");
			defaultMapping.Add("MUNumber","num");

			defaultMapping.Add("MUDateFrom","dfr");
			defaultMapping.Add("MUDateTo","dto");
			defaultMapping.Add("MUPeriodType","ptype");


			defaultMapping.Add("MUProdavets","prod");
			defaultMapping.Add("MUPokupatel","pok");
			defaultMapping.Add("MUGO","go");
			defaultMapping.Add("MUGP","gp");

			defaultMapping.Add("MUDogovor","dog");
			defaultMapping.Add("MUPril","pril");
			defaultMapping.Add("MUOtherParent","othpar");

			defaultMapping.Add("MUOtherChild","sch");
			defaultMapping.Add("MUSchet","inv");
			defaultMapping.Add("MUInvoice","othcld");

			defaultMapping.Add("MUGOWesel","gow");
			defaultMapping.Add("MUGPWesel","gpw");

			defaultMapping.Add("MUMris","mris");
			defaultMapping.Add("MUUsl","usl");

			defaultMapping.Add("MUSkladTo","sklto");
			defaultMapping.Add("MUSkladFrom","sklfr");

			defaultMapping.Add("MUSignMe","sm");
			defaultMapping.Add("MUSign1","s1");
			defaultMapping.Add("MUSign0","s0");
			defaultMapping.Add("MUSignEml","se");
			defaultMapping.Add("MUSignNoEml","sne");

			defaultMapping.Add("MUType","tp");
			defaultMapping.Add("MUDocName","dn");
			defaultMapping.Add("MUKolFrom","kolfr");
			defaultMapping.Add("MUKolTo","kolto");
			defaultMapping.Add("MUSumFrom","sumfr");
			defaultMapping.Add("MUSumTo","sumto");

			defaultMapping.Add("MUCur","cur");

			defaultMapping.Add("MUEF","ef");
			defaultMapping.Add("MUImg","img");

			defaultMapping.Add("MUFO","fo");

			defaultMapping.Add("MUProdavetsIn","prodin");
			defaultMapping.Add("MUPokupatelIn","pokin");
			defaultMapping.Add("MUGOIn","goin");
			defaultMapping.Add("MUGPIn","gpin");

			defaultMapping.Add("MUDogovorIn","dogin");
			defaultMapping.Add("MUPrilIn","prilin");
			defaultMapping.Add("MUOtherParentIn","othparin");

			defaultMapping.Add("MUOtherChildIn","schin");
			defaultMapping.Add("MUSchetIn","invin");
			defaultMapping.Add("MUInvoiceIn","othcldin");

			defaultMapping.Add("MUGOWeselIn","gowin");
			defaultMapping.Add("MUGPWeselIn","gpwin");

			defaultMapping.Add("MUMrisIn","mrisin");
			defaultMapping.Add("MUUslIn","uslin");

			defaultMapping.Add("MUSkladToIn","skltoin");
			defaultMapping.Add("MUSkladFromIn","sklfrin");

			defaultMapping.Add("MUCurIn","curin");
		}


		public FilterMrisUsl():base("55","FilterMrisUsl")
		{
			Clear();
		}


		public static Column GetColumn(string key)
		{
			for(int i=0;i<columns.Length;i++)
				if(columns[i].key.Equals(key)) return columns[i];
			return null;
		}

		public static Column[] columns = new Column[]
		{
			new Column_IDDoc("_КодДокумента","Код"),
			new Column_EFDoc("КодДокумента","ЭФ"),
			new Column("ТипДокумента","Тип документа"),
			new Column("НазваниеДокумента","Название документа"),
			new Column("НомерДокумента","Номер"),
			new Column_Date("ДатаДокумента","Дата"),
			new Column_Person("КодЛица1","Продавец"),
			new Column_Person("КодЛица2","Покупатель"),
			new Column_IDDoc("КодДоговора","КодДоговора"),
			new Column_Doc("Договор","Договор","КодДоговора"),
			new Column_IDDoc("КодПриложения","КодПриложения"),
			new Column_Doc("Приложение","Приложение","КодПриложения"),
			new Column_IDDoc("КодФактуры","КодСФ"),
			new Column_DocFaktura("Фактура","Счет-фактура","КодФактуры"),

			new Column_IDDoc("КодИнвойса","КодИнвойса"),
			new Column_DocInvoice("Инвойс","Инвойс","КодИнвойса"),

			new Column_Person("КодЛица3","ГО"),
			new Column_Person("КодЛица4","ГП"),
			new Column_TRWesel("КодТУзла1","Пункт отправления"),
			new Column_TRWesel("КодТУзла2","Пункт назначения"),

			new Column_Number_Product("ВсегоТоваров","Товары"),
			new Column_Number_Usl("ВсегоУслуг","Услуги"),
			new Column_Number("Всего","Всего"),
			new Column_Currency("КодВалюты","Валюта","Курс"),
			new Column_Number("Курс","Курс",4)
		};
	}

}

