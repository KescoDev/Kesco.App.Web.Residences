using System;
using System.Collections.Specialized;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	/// <summary>
	/// Summary description for AktPriemoPeredachi.
	/// </summary>
	public abstract class AktPriemoPeredachi:Doc
	{
		public abstract Kesco.Lib.Web.DocTypes.Field IspolnitelField	{get;} //Продавец
		public abstract Kesco.Lib.Web.DocTypes.Field ZakazchikField	{get;} //Покупатель
		public abstract Kesco.Lib.Web.DocTypes.Field DogovorField				{get;}  
		public abstract Kesco.Lib.Web.DocTypes.Field DokumentyOsnovaniyaField	{get;} 

		public string _Ispolnitel	{get{return GetPropData(IspolnitelField);}		set{SetProp(IspolnitelField,value);}}
		public string _Zakazchik	{get{return GetPropData(ZakazchikField);}		set{SetProp(ZakazchikField,value);}}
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

		public string _DokumentyOsnovaniya	{get{return _GetBaseDocs(DokumentyOsnovaniyaField._ID);}	set{_SetBaseDocs(DokumentyOsnovaniyaField._ID,value);}}

		public V2.Person Ispolnitel				{get{ return _Ispolnitel.Length==0?null:new V2.Person(_Ispolnitel);}}
		public V2.Person Zakazchik				{get{ return _Zakazchik.Length==0?null:new V2.Person(_Zakazchik);}}
		public V2.Docs.Dogovora.Dogovor Dogovor		{get{ return _Dogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Dogovor);}}
		public Doc[]	DokumentyOsnovaniya
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_DokumentyOsnovaniya);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}
	

		public AktPriemoPeredachi(string id):base(id){}
	}
}
