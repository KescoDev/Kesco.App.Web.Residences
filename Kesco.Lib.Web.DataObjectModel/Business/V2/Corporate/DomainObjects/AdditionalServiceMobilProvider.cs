using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
    public class AdditionalServiceMobilProvider : Kesco.Lib.Web.Entities.Entity
    {
        static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

        public string _Name { get { return GetProp("name"); } }
        public string _CostInclude { get { return GetProp("costinclude"); } }
        public string _CostDay { get { return GetProp("costday"); } }
        public string _CostMonth { get { return GetProp("costmonth"); } }


        public override void Load()
        {
            DataTable dt = new DataTable();
            Env.Corporate.Find("SELECT * FROM ТипыДопУслугСотОператора WHERE КодТипаДопУслугиСотОператора='" + _ID + "'", dt);
            if (dt.Rows.Count == 1) Populate(dt.Rows[0], DefaultMapping);
            else props[strPropUnavailable] = strValTrue;
        }


        static AdditionalServiceMobilProvider()
		{
			defaultMapping=new StringDictionary();
            defaultMapping.Add("КодТипаДопУслугиСотОператора", "id");
            defaultMapping.Add("ДопУслугаСотОператора", "name");
            defaultMapping.Add("СтоимостьВключения", "costinclude");
            defaultMapping.Add("СтоимостьВдень", "costday");
            defaultMapping.Add("СтоимостьВмесяц", "costmonth");
			
		}


        public AdditionalServiceMobilProvider(string id)
            : base(id, "ASMO", Kesco.Lib.Web.DataObjectModel.Env.Corporate)
		{
		
		}

    }
}
