using System;
using System.Collections.Specialized;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora
{
	/// <summary>
	/// Summary description for PriceListPosition.
	/// </summary>
	public class PriceListPosition: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}
	
		public string _Document	{get{return GetProp("doc");} set{ SetProp("doc",value);}}		
		public string _Resource	{get{return GetProp("resource");} set{ SetProp("resource",value);}}		
		public string _Unit		{get{return GetProp("unit");} set{ SetProp("unit",value);}}		
		public string _Price	{get{return GetProp("price");} set{ SetProp("price",value);}}		
		public string _Order	{get{return GetProp("order");} set{ SetProp("order",value);}}		
		public string _Editor	{get{return GetProp("editor");} set{ SetProp("editor",value);}}		
		public string _Edited	{get{return GetProp("edited");} set{ SetProp("edited",value);}}		

			

		public V2.Resources.Resource	Resource	{get{return _Resource.Length>0?new V2.Resources.Resource(_Resource):null;}}	
		public V2.Resources.Unit		Unit		{get{return  _Unit.Length>0?new V2.Resources.Unit(_Unit):null;}}		
		



		static PriceListPosition()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодПозицииПрайсЛиста","id");
			defaultMapping.Add("КодДокумента","doc");
			defaultMapping.Add("КодРесурса","resource");
			defaultMapping.Add("КодЕдиницыИзмерения","unit");
			defaultMapping.Add("ЦенаБезНДС","price");				
			defaultMapping.Add("Порядок","order");				
			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}
		
		public PriceListPosition(string id):base(id,"PriceList.Position",Kesco.Lib.Web.DataObjectModel.Env.Docs)
		{
		}
	}
}

