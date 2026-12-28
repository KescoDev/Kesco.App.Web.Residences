using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Entities;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter
{

	public class FilterDogovora: ConfigBasedEntity 
	{

		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}
		protected override StringDictionary GetDefaultMapping()
		{
			return defaultMapping;
		}
		

		public string _TypeFlag			{get{return GetProp("typeF");}		set{SetProp("typeF",value);}}
		public string _DateFlag			{get{return GetProp("dateF");}		set{SetProp("dateF",value);}}
		public string _PersonsFlag		{get{return GetProp("personsF");}	set{SetProp("personsF",value);}}
		public string _EFormFlag		{get{return GetProp("eformF");}		set{SetProp("eformF",value);}}
		public string _ImgFlag			{get{return GetProp("imgF");}		set{SetProp("imgF",value);}}
		public string _AdminSignFlag	{get{return GetProp("asignF");}		set{SetProp("asignF",value);}}
		public string _KuratorSignFlag	{get{return GetProp("ksignF");}		set{SetProp("ksignF",value);}}
		public string _FinalSignFlag	{get{return GetProp("fsignF");}		set{SetProp("fsignF",value);}}
		public string _ValidFlag		{get{return GetProp("validF");}		set{SetProp("validF",value);}}
		public string _Date0Flag		{get{return GetProp("dt0F");}		set{SetProp("dt0F",value);}}
		public string _Date1Flag		{get{return GetProp("dt1F");}		set{SetProp("dt1F",value);}}
		public string _KuratorFlag		{get{return GetProp("kurF");}		set{SetProp("kurF",value);}}


		public string _Type			{get{return GetProp("type");}		set{SetProp("type",value);}}
		public string _DateFrom		{get{return GetProp("dateFrom");}	set{SetProp("dateFrom",value);}}
		public string _DateTo		{get{return GetProp("dateTo");}		set{SetProp("dateTo",value);}}

		public string _Persons		{get{return GetProp("persons");}	set{SetProp("persons",value);}}
		public string _EForm		{get{return GetProp("eform");}		set{SetProp("eform",value);}}
		public string _Img			{get{return GetProp("img");}		set{SetProp("img",value);}}
		public string _AdminSign	{get{return GetProp("asign");}		set{SetProp("asign",value);}}
		public string _KuratorSign	{get{return GetProp("ksign");}		set{SetProp("ksign",value);}}
		public string _FinalSign	{get{return GetProp("fsign");}		set{SetProp("fsign",value);}}
		public string _Valid		{get{return GetProp("valid");}		set{SetProp("valid",value);}}

		public string _Date0From	{get{return GetProp("dt0From");}	set{SetProp("dt0From",value);}}
		public string _Date0To		{get{return GetProp("dt0To");}		set{SetProp("dt0To",value);}}
		public string _Date1From	{get{return GetProp("dt1From");}	set{SetProp("dt1From",value);}}
		public string _Date1To		{get{return GetProp("dt1To");}		set{SetProp("dt1To",value);}}
		
		public string _Kurator		{get{return GetProp("kur");}		set{SetProp("kur",value);}}
									 

		public bool TypeFlag		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_TypeFlag);}}
		public bool DateFlag		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_DateFlag);}}
		public bool PersonsFlag		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_PersonsFlag);}}
		public bool EFormFlag		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_EFormFlag);}}
		public bool ImgFlag			{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_ImgFlag);}}
		public bool AdminSignFlag	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_AdminSignFlag);}}
		public bool KuratorSignFlag	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_KuratorSignFlag);}}
		public bool FinalSignFlag	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_FinalSignFlag);}}
		public bool ValidFlag		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_ValidFlag);}}
		public bool Date0Flag		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_Date0Flag);}}
		public bool Date1Flag		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_Date1Flag);}}
		public bool KuratorFlag		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_KuratorFlag);}}


		public DateTime DateFrom	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateFrom,DateTime.Now);}}
		public DateTime DateTo		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo,DateTime.Now);}}
		public DateTime Date0From	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date0From,DateTime.Now);}}
		public DateTime Date0To		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date0To,DateTime.Now);}}
		public DateTime Date1From	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date1From,DateTime.Now);}}
		public DateTime Date1To		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date1To,DateTime.Now);}}
		
		public bool EForm			{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_EForm);}}
		public bool Img				{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_Img);}}
		public bool AdminSign		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_AdminSign);}}
		public bool KuratorSign		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_KuratorSign);}}
		public bool FinalSign		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_FinalSign);}}
		public bool Valid			{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_Valid);}}
	

		static FilterDogovora()
		{
			defaultMapping=new StringDictionary();
			
			//тип договора
			//датадоговора
			//контрагенты в договоре
			//изображение договора
			//подписан администратором
			//подписан куратором
			//работа завершена
			//срок договора 
			//дата начала действия
			//дата окончания действия
			//куратор

			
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
			defaultMapping.Add("MUKolFrom","kolfr");
			defaultMapping.Add("MUKolTo","kolto");
			defaultMapping.Add("MUSumFrom","sumfr");
			defaultMapping.Add("MUSumTo","sumto");

			defaultMapping.Add("MUCur","cur");
			defaultMapping.Add("MUShip","ship");

			defaultMapping.Add("MUEF","ef");
			defaultMapping.Add("MUImg","img");

		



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
			defaultMapping.Add("MUShipIn","shipin");
		}

		public FilterDogovora():base("57","FilterDogovora")
		{					
			
			
		}
	}
}
