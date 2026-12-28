using System;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	/// <summary>
	/// Summary description for SZTransfer.
	/// </summary>
	public class SZTransfer:Doc
	{
		public SZTransfer(string id):base(id){this._Type="2348";}

	//Организация
	public Kesco.Lib.Web.DocTypes.Field   FirmField  {get{return new Kesco.Lib.Web.DocTypes.Field("1099");}}
	public string _Firm {get{return GetPropData(FirmField);}	set{SetProp(FirmField,value);}}
	public Person Firm {get{return _Firm.Length==0?null:new V2.Person(_Firm);}}

	//Склад отправителя
	public Kesco.Lib.Web.DocTypes.Field   GOSkladField  {get{return new Kesco.Lib.Web.DocTypes.Field("1100");}}
	public string _GOSklad{get{return GetPropData(GOSkladField);}	set{SetProp(GOSkladField,value);}}
	public V2.Persons.Sklad2 GOSklad {get{return _GOSklad.Length==0?null:new V2.Persons.Sklad2(_GOSklad);}}
	
	//Склад получателя
	public Kesco.Lib.Web.DocTypes.Field   GPSkladField  {get{return new Kesco.Lib.Web.DocTypes.Field("1101");}}
	public string _GPSklad{get{return GetPropData(GPSkladField);}	set{SetProp(GPSkladField,value);}}
	public V2.Persons.Sklad2 GPSklad {get{return _GPSklad.Length==0?null:new V2.Persons.Sklad2(_GPSklad);}}

	//Ресурс
	public Kesco.Lib.Web.DocTypes.Field   ResourceField  {get{return new Kesco.Lib.Web.DocTypes.Field("1102");}}
	public string _Resource{get{return GetPropData(ResourceField);}	set{SetProp(ResourceField,value);}}
	public V2.Resources.Resource Resource {get{return _Resource.Length==0?null:new V2.Resources.Resource(_Resource);}}

	//Количество
	public Kesco.Lib.Web.DocTypes.Field   KolichestvoField  {get{return new Kesco.Lib.Web.DocTypes.Field("1103");}}
	public string _Kolichestvo{get{return GetPropData(KolichestvoField);}	set{SetProp(KolichestvoField,value);}}
	public double Kolichestvo {get{return _Kolichestvo.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo);}}

	//Единица измерения
	public Kesco.Lib.Web.DocTypes.Field   UnitField  {get{return new Kesco.Lib.Web.DocTypes.Field("1104");}}
	//public string _Unit{get{return GetPropData(UnitField);}	set{SetProp(UnitField,value);}} Определена в базовом классе
	public V2.Resources.Unit Unit {get{return _Unit.Length==0?null:new V2.Resources.Unit(_Unit);}}

	//Месяц
	public Kesco.Lib.Web.DocTypes.Field   MonthField			{get{return new Kesco.Lib.Web.DocTypes.Field("1105");}}  //Месяц отгрузки
	public string _Month	{get{return GetPropData(MonthField);}		set{SetProp(MonthField,value);}}

	//Требуется доставка
	public Kesco.Lib.Web.DocTypes.Field   DostavkaField			{get{return new Kesco.Lib.Web.DocTypes.Field("1106");}}  //Месяц отгрузки
	public string _Dostavka	{get{return GetPropData(DostavkaField);}		set{SetProp(DostavkaField,value);}}
	public bool Dostavka {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_Dostavka);}}

	}
}
