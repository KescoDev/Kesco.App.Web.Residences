using System;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.VKSL
{
	/// <summary>
	/// Summary description for veksel.
	/// </summary>
	public class Veksel:Doc
	{
		enum SposobPogashenia
		{

		}

		public Kesco.Lib.Web.DocTypes.Field   EmitentField	 			{get{return new Kesco.Lib.Web.DocTypes.Field("495");}}  
		public Kesco.Lib.Web.DocTypes.Field   SeriaField	 			{get{return new Kesco.Lib.Web.DocTypes.Field("496");}}  
		public Kesco.Lib.Web.DocTypes.Field   NomerField	 			{get{return new Kesco.Lib.Web.DocTypes.Field("497");}}  
		public Kesco.Lib.Web.DocTypes.Field   NominalField	 			{get{return new Kesco.Lib.Web.DocTypes.Field("498");}}
		public Kesco.Lib.Web.DocTypes.Field   ValyutaField	 			{get{return new Kesco.Lib.Web.DocTypes.Field("499");}}
		public Kesco.Lib.Web.DocTypes.Field   SposobPogasheniaField	 	{get{return new Kesco.Lib.Web.DocTypes.Field("500");}}
		public Kesco.Lib.Web.DocTypes.Field   SrokPogasheniaField	 	{get{return new Kesco.Lib.Web.DocTypes.Field("501");}}
		public Kesco.Lib.Web.DocTypes.Field   SrokPredyavleniaField	 	{get{return new Kesco.Lib.Web.DocTypes.Field("502");}}


		public string _Emitent				{get{return GetPropData(EmitentField);}	set{SetProp(EmitentField,value);}}
		public string _Seria				{get{return GetPropData(SeriaField);}	set{SetProp(SeriaField,value);}}
		public string _Nomer				{get{return GetPropData(NomerField);}	set{SetProp(NomerField,value);}}
		public string _Nominal				{get{return GetPropData(NominalField);}	set{SetProp(NominalField,value);}}
		public string _Valyuta				{get{return GetPropData(ValyutaField);}	set{SetProp(ValyutaField,value);}}
		public string _SposobPogashenia		{get{return GetPropData(SposobPogasheniaField);}	set{SetProp(SposobPogasheniaField,value);}}
		public string _SrokPogashenia		{get{return GetPropData(SrokPogasheniaField);}	set{SetProp(SrokPogasheniaField,value);}}
		public string _SrokPredyavlenia		{get{return GetPropData(SrokPredyavleniaField);}	set{SetProp(SrokPredyavleniaField,value);}}


		public V2.Person Emitent				{get{ return _Emitent.Length==0?null:new V2.Person(_Emitent);}}
		public decimal Nominal					{get{ return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Nominal,0);}}
		public V2.Resources.Currency Valyuta	{get{ return _Valyuta.Length==0?null:new V2.Resources.Currency(_Valyuta);}}
		public DateTime SrokPogashenia			{get{ return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_SrokPogashenia);}}

		public Veksel(string id):base(id)
		{
			_Type = "2097";
	
		}
	}
}
