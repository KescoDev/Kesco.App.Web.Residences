using System;
using System.Data;
using System.IO;
using System.Collections.Specialized;
using Kesco.Lib.Web.DocTypes;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	/// <summary>
	/// Акт сверки В'Ф'ВФВПВ'П'  ВПВ'П'В'Ф'ВФ
	/// ФВПВ'П'Ф'
	/// </summary>
	public class AktSverki:Doc
	{

		public Kesco.Lib.Web.DocTypes.Field Person1Field {get{return new Kesco.Lib.Web.DocTypes.Field("1123");}}
		public Kesco.Lib.Web.DocTypes.Field Person2Field {get{return new Kesco.Lib.Web.DocTypes.Field("1124");}}

		public Kesco.Lib.Web.DocTypes.Field PeriodSField {get{return new Kesco.Lib.Web.DocTypes.Field("1121");}}
		public Kesco.Lib.Web.DocTypes.Field PeriodPoField {get{return new Kesco.Lib.Web.DocTypes.Field("1122");}}

		public Kesco.Lib.Web.DocTypes.Field DogovorField	{get{return new Kesco.Lib.Web.DocTypes.Field("1125");}}
		public Kesco.Lib.Web.DocTypes.Field PrilozhenieField	{get{return new Kesco.Lib.Web.DocTypes.Field("1160");}}

		public Kesco.Lib.Web.DocTypes.Field SaldoINField {get{return new Kesco.Lib.Web.DocTypes.Field("1126");}}
		public Kesco.Lib.Web.DocTypes.Field SaldoOutField {get{return new Kesco.Lib.Web.DocTypes.Field("1127");}}
		public Kesco.Lib.Web.DocTypes.Field ASaldoINField {get{return new Kesco.Lib.Web.DocTypes.Field("1128");}}
		public Kesco.Lib.Web.DocTypes.Field ASaldoOutField {get{return new Kesco.Lib.Web.DocTypes.Field("1129");}}

		public Kesco.Lib.Web.DocTypes.Field AgentZachetField {get{return new Kesco.Lib.Web.DocTypes.Field("1515");}}



		public Kesco.Lib.Web.DocTypes.Field   Person1Sign1TextField			{get{return new Kesco.Lib.Web.DocTypes.Field("1735");}}  
		public Kesco.Lib.Web.DocTypes.Field   Person1Sign2TextField			{get{return new Kesco.Lib.Web.DocTypes.Field("1736");}}  
		public Kesco.Lib.Web.DocTypes.Field   Person2Sign1TextField			{get{return new Kesco.Lib.Web.DocTypes.Field("1737");}}  
		public Kesco.Lib.Web.DocTypes.Field   Person2Sign2TextField			{get{return new Kesco.Lib.Web.DocTypes.Field("1738");}}  
		
		public string _Person1Sign1Text	{get{return GetPropData(Person1Sign1TextField);} set{SetProp(Person1Sign1TextField,value);}}
		public string _Person1Sign2Text	{get{return GetPropData(Person1Sign2TextField);} set{SetProp(Person1Sign2TextField,value);}}
		public string _Person2Sign1Text	{get{return GetPropData(Person2Sign1TextField);} set{SetProp(Person2Sign1TextField,value);}}
		public string _Person2Sign2Text	{get{return GetPropData(Person2Sign2TextField);} set{SetProp(Person2Sign2TextField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   Person1Sign1PostField			{get{return new Kesco.Lib.Web.DocTypes.Field("1739");}}  
		public Kesco.Lib.Web.DocTypes.Field   Person1Sign2PostField			{get{return new Kesco.Lib.Web.DocTypes.Field("1740");}}  
		public Kesco.Lib.Web.DocTypes.Field   Person2Sign1PostField			{get{return new Kesco.Lib.Web.DocTypes.Field("1741");}}  
		public Kesco.Lib.Web.DocTypes.Field   Person2Sign2PostField			{get{return new Kesco.Lib.Web.DocTypes.Field("1742");}}  

	
		public string _Person1Sign1Post	{get{return GetPropData(Person1Sign1PostField);} set{SetProp(Person1Sign1PostField,value);}}
		public string _Person1Sign2Post	{get{return GetPropData(Person1Sign2PostField);} set{SetProp(Person1Sign2PostField,value);}}
		public string _Person2Sign1Post	{get{return GetPropData(Person2Sign1PostField);} set{SetProp(Person2Sign1PostField,value);}}
		public string _Person2Sign2Post	{get{return GetPropData(Person2Sign2PostField);} set{SetProp(Person2Sign2PostField,value);}}

		
		public string _PersonL     {get{return GetPropData(Person1Field);} set{SetProp(Person1Field,value);}}
		public string _PersonR     {get{return GetPropData(Person2Field);} set{SetProp(Person2Field,value);}}

		public string _PeriodS     {get{return GetPropData(PeriodSField);} set{SetProp(PeriodSField,value);}}
		public string _PeriodPo     {get{return GetPropData(PeriodPoField);} set{SetProp(PeriodPoField,value);}}

		public string _SaldoIN      {get{return GetPropData(SaldoINField);} set{SetProp(SaldoINField,value);}}
		public string _SaldoOut     {get{return GetPropData(SaldoOutField);} set{SetProp(SaldoOutField,value);}}
		public string _ASaldoIN     {get{return GetPropData(ASaldoINField);} set{SetProp(ASaldoINField,value);}}
		public string _ASaldoOut    {get{return GetPropData(ASaldoOutField);} set{SetProp(ASaldoOutField,value);}}

		public string _AgentZachet  {get{return GetPropData(AgentZachetField);} set{SetProp(AgentZachetField,value);}}


		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(DogovorField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				_SetBaseDocs(DogovorField._ID,value); // присваеваем пустую строку или единственное значение
			}
		}

		public string _Prilozhenie
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(PrilozhenieField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				_SetBaseDocs(PrilozhenieField._ID,value); // присваеваем пустую строку или единственное значение
			}
		}

		public V2.Person PersonL	{get{ return _Person1.Length==0?null:new V2.Person(_Person1);}}
		public V2.Person PersonR	{get{ return _Person2.Length==0?null:new V2.Person(_Person2);}}

		public V2.Docs.Dogovora.Dogovor Dogovor		{get{ return _Dogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Dogovor);}}
		public V2.Docs.Dogovora.Prilozhenie Prilozhenie		{get{ return _Prilozhenie.Length==0?null:new V2.Docs.Dogovora.Prilozhenie(_Prilozhenie);}}

		public AktSverki(string id):base(id)
		{
			_Type=Kesco.Lib.Web.DocTypes.DocType._AktSverki;
		}
	}
}
