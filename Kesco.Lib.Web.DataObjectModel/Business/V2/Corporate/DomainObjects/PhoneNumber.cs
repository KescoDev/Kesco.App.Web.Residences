using System;
using System.Collections.Specialized;
using System.Data;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
    public class PhoneNumberContact
    {
        public string Icon
        {
            get;set;
        }
        public string Contact
        {
            get; set;
        }

        public int InDictionary
        {
            get; set;
        }
    }

    public class PhoneNumberType: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}
		
		public string _Name	{get{return GetProp("name");}}
		public string _Img	{get{return GetProp("img");}}

		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT * FROM ТипыТелефонныхНомеров WHERE КодТипаТелефонныхНомеров="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props["unavailable"]="1";
		}

		static PhoneNumberType()
		{
			defaultMapping=new StringDictionary();
		
			defaultMapping.Add("КодТипаТелефонныхНомеров","id");
			defaultMapping.Add("ТипТелефонныхНомеров","name");
			defaultMapping.Add("icon","img");
		}
		public PhoneNumberType(string id):base(id,"PhoneNumber",Kesco.Lib.Web.DataObjectModel.Env.Corporate){}
	}
	public class PhoneNumber: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

		
		public string _Name	{get{return GetProp("name");}}
		public string _Type	{get{return GetProp("type");}}
		

		public PhoneNumberType Type{get{return _Type.Length==0?null:new PhoneNumberType(_Type);}}
		
		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT * FROM vwТелефонныеНомера WHERE КодТелефонногоНомера="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props["unavailable"]="1";
		}
		
		static PhoneNumber()
		{
			defaultMapping=new StringDictionary();
		
			defaultMapping.Add("КодТелефонногоНомера","id");
			defaultMapping.Add("ТелефонныйНомер","name");
			defaultMapping.Add("КодТипаТелефонныхНомеров","type");
			//			defaultMapping.Add("Станция","station");
			//			defaultMapping.Add("ПортАТС","port");
			//			defaultMapping.Add("НомерРозетки","name3");
			//			defaultMapping.Add("КодЛицаЗаказчика","person");
			//			defaultMapping.Add("КодСотрудника","employee");
			//			defaultMapping.Add("Подключено","f1");
			//			defaultMapping.Add("ОписаниеАТС","f2");
			//			defaultMapping.Add("ВСправочнике","f3");
			//			defaultMapping.Add("Группа6","f4");
			//			defaultMapping.Add("БыстрыйНабор","f5");
			//			defaultMapping.Add("Примечания","f6");
			//			defaultMapping.Add("Изменил","editor");
			//			defaultMapping.Add("Изменено","edited");
		}
		public PhoneNumber(string id):base(id,"PhoneNumber",Kesco.Lib.Web.DataObjectModel.Env.Corporate){}

		public static DataTable Employee_PhoneNumbers(string idEmpl)
		{
			DataTable dt = new DataTable("PhoneNumbers");
            var da = new System.Data.SqlClient.SqlDataAdapter("sp_Сотрудники_Контакты", Kesco.Lib.Web.Config.Settings.DS_user);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@КодСотрудника", idEmpl);
            da.SelectCommand.Parameters.AddWithValue("@КодТелефоннойСтанцииЗвонящего", DBNull.Value);

            da.Fill(dt);

            return dt;
		}
	}
}
