using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DomainObjects.Shipment
{
	/// <summary>
	/// Summary description for RouteTelegram.
	/// </summary>
	public class RouteTelegram:Doc
	{


		// Продавец
		public Kesco.Lib.Web.DocTypes.Field   ProdavetsField			{get{return new Kesco.Lib.Web.DocTypes.Field("75");}} 
		public string _Prodavets	{get{return GetPropData(ProdavetsField);}		set{SetProp(ProdavetsField,value);}}
		public V2.Person Prodavets	{get{ return _Prodavets.Length==0?null:new V2.Person(_Prodavets);}}
		
		// Покупатель
		public Kesco.Lib.Web.DocTypes.Field   PokupatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("88");}}
		public string _Pokupatel	{get{return GetPropData(PokupatelField);}		set{SetProp(PokupatelField,value);}}
		public V2.Person Pokupatel	{get{ return _Pokupatel.Length==0?null:new V2.Person(_Pokupatel);}}

		// Грузоотправитель
		public Kesco.Lib.Web.DocTypes.Field   GOPersonField			{get{return new Kesco.Lib.Web.DocTypes.Field("770");}}
		public string _GOPerson	{get{return GetPropData(GOPersonField);}		set{SetProp(GOPersonField,value);}}
		public V2.Person GOPerson	{get{ return _GOPerson.Length==0?null:new V2.Person(_GOPerson);}}
		
		// Грузополучатель
		public Kesco.Lib.Web.DocTypes.Field   GPPersonField			{get{return new Kesco.Lib.Web.DocTypes.Field("769");}}
		public string _GPPerson	{get{return GetPropData(GPPersonField);}		set{SetProp(GPPersonField,value);}}
		public V2.Person GPPerson	{get{ return _GPPerson.Length==0?null:new V2.Person(_GPPerson);}}

		// Адрес грузополучателя
		public Kesco.Lib.Web.DocTypes.Field   GPAddressField			{get{return new Kesco.Lib.Web.DocTypes.Field("86");}}
		public string _GPAddress	{get{return GetPropData(GPAddressField);}		set{SetProp(GPAddressField,value);}}

		// Договор
		public Kesco.Lib.Web.DocTypes.Field   DogovorField			{get{return new Kesco.Lib.Web.DocTypes.Field("442");}}  // Договор 
		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(DogovorField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(DogovorField._ID);
				if(value.Length>0) AddBaseDoc(value,DogovorField._ID);
			}
		}

		public V2.Docs.Dogovora.Dogovor	Dogovor	 {get{ return _Dogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Dogovor);}}

		//Ресурс
		public Kesco.Lib.Web.DocTypes.Field   ResourceField  {get{return new Kesco.Lib.Web.DocTypes.Field("731");}}
		public string _Resource{get{return GetPropData(ResourceField);}	set{SetProp(ResourceField,value);}}
		public V2.Resources.Resource Resource {get{return _Resource.Length==0?null:new V2.Resources.Resource(_Resource);}}

		//Количество отгруженное
		public Kesco.Lib.Web.DocTypes.Field   KolichestvoSetField  {get{return new Kesco.Lib.Web.DocTypes.Field("732");}}
		public string _KolichestvoSet{get{return GetPropData(KolichestvoSetField);}	set{SetProp(KolichestvoSetField,value);}}
		public decimal KolichestvoSet {get{return _KolichestvoSet.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_KolichestvoSet);}}

		//Количество принятое
		public Kesco.Lib.Web.DocTypes.Field   KolichestvoGetField  {get{return new Kesco.Lib.Web.DocTypes.Field("732");}}
		public string _KolichestvoGet{get{return GetPropData(KolichestvoGetField);}	set{SetProp(KolichestvoGetField,value);}}
		public decimal KolichestvoGet {get{return _KolichestvoGet.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_KolichestvoGet);}}

		//Единица измерения
		public Kesco.Lib.Web.DocTypes.Field   UnitField  {get{return new Kesco.Lib.Web.DocTypes.Field("733");}}
		//public string _Unit{get{return GetPropData(UnitField);}	set{SetProp(UnitField,value);}} Определена в базовом классе
		public V2.Resources.Unit Unit {get{return _Unit.Length==0?null:new V2.Resources.Unit(_Unit);}}

		//ГТД
		public Kesco.Lib.Web.DocTypes.Field   GTDField  {get{return new Kesco.Lib.Web.DocTypes.Field("732");}}
		public string _GTD{get{return GetPropData(GTDField);}	set{SetProp(GTDField,value);}}

		public RouteTelegram(string id):base(id){this._Type="2159";}
	}
}
