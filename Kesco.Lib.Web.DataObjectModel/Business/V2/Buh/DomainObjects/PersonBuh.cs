using System.Collections.Specialized;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	/// <summary>
	/// Конфигурации 1С, подверженного бухгалтерскому учету.
	/// </summary>
	public class PersonBuh : Entities.Entity
	{
		public enum TypeConfiguration
		{
			Бухгалтерия = 0,
			Ресторан = 1
		}

		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get
			{
				return defaultMapping;
			}
		}


		public string _Name
		{
			get
			{
				return GetProp("name");
			}
			set
			{
				SetProp("name", value);
			}
		}
		public string _Server
		{
			get
			{
				return GetProp("s");
			}
			set
			{
				SetProp("s", value);
			}
		}
		public string _DBServer
		{
			get
			{
				return GetProp("dbs");
			}
			set
			{
				SetProp("dbs", value);
			}
		}
		public string _DataBase
		{
			get
			{
				return GetProp("d");
			}
			set
			{
				SetProp("d", value);
			}
		}
		public string _TypeConf
		{
			get
			{
				return GetProp("tcf");
			}
			set
			{
				SetProp("tcf", value);
			}
		}

		public string _TypeConfigurationLocal
		{
			get;set;
		}

		public string _ServerFood
		{
			get
			{
				return _TypeConf.Equals("1") ? _Server : "";

			}
		}
		public string _DBServerFood
		{
			get
			{
				return _TypeConf.Equals("1") ? _DBServer : "";
			}
		}
		public string _DataBaseFood
		{

			get
			{
				return _TypeConf.Equals("1") ? _DataBase : "";


			}
		}



		public override bool New
		{
			get
			{
				return _ID.Length == 0;
			}
		}


		public string _1sServer
		{
			get
			{
				return _Server;
			}
		}

		public string _1sDataBase
		{
			get
			{
				return _DataBase;
			}
		}

		public string Name
		{
			get
			{
				return _Name;
			}
		}

		public bool Is1CBuh
		{
			get
			{
				return _Server.Length > 0 && _DataBase.Length > 0;
			}
		}


		public bool Has1CFoodBuh
		{
			get
			{
				return _ServerFood.Length > 0 && _DataBaseFood.Length > 0;
			}
		}



		public string DBServerConnectionString
		{
			get
			{
				return (_DBServer.Length > 0 && _DataBase.Length > 0 ? string.Format("data source={0};initial catalog={1};integrated security=SSPI;Current Language=Russian;", _DBServer, _DataBase) : "");
			}
		}

		public string DBServerFoodConnectionString
		{
			get
			{
				return (_DBServerFood.Length > 0 && _DataBaseFood.Length > 0 ? string.Format("data source={0};initial catalog={1};integrated security=SSPI;Current Language=Russian;", _DBServerFood, _DataBaseFood) : "");
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT * FROM vwБазы1s WHERE КодЛица = " + _ID + " AND ТипКонфигурации = " + _TypeConfigurationLocal, dt);
			if (dt.Rows.Count == 1)
				Populate(dt.Rows[0], DefaultMapping);
			else
				props["unavailable"] = "1";
		}

		public static bool ExistsBuhByName(string _buhName)
		{
			bool ret = false;
			DataTable dt = new DataTable();
			Env.Buh.Find(string.Format("SELECT * FROM vwБазы1s WHERE Dbase = N'{0}'", _buhName), dt);
			if (dt.Rows.Count > 0)
				ret = true;

			return ret;
		}

		static PersonBuh()
		{
			defaultMapping = new StringDictionary
			{
				{ "КодЛица", "id" },
				{ "Бухгалтерия", "name" },
				{ "Dbase", "d" },			
				{ "Server", "s" },
				{ "DbServer", "dbs" },
				{ "ТипКонфигурации", "tcf" },

			};


		}
		public PersonBuh(string id, TypeConfiguration typeConf)
		{
			_TypeConfigurationLocal = ((int)typeConf).ToString();
			base.ConstuctorFill(id, "PersonBuh", Kesco.Lib.Web.DataObjectModel.Env.Buh);		
			
		}

		//public PersonBuh(string id) : base(id, "PersonBuh", Kesco.Lib.Web.DataObjectModel.Env.Buh)
		//{
		//}
	}
}