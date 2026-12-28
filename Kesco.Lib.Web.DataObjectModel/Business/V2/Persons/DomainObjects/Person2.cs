using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Config;
using System.Linq;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	public class PersonType
	{
		public static readonly string _Juridical="1";
		public static readonly string _Natural="2";
	}


	public class Person: Kesco.Lib.Web.Entities.Entity
	{
		public abstract class Card: Kesco.Lib.Web.Entities.Entity
		{
			public string _Person		{get{return GetProp("person");}}
			public string _From			{get{return GetProp("from");}}
			public string _To			{get{return GetProp("to");}}
			public string _Form			{get{return GetProp("form");}}
			public string _Okonh		{get{return GetProp("okonh");}}
			public string _Okved		{get{return GetProp("okved");}}
			public string _Kpp			{get{return GetProp("kpp");}}
			public string _KodRW		{get{return GetProp("kodrw");}}
			public string _Address		{get{return GetProp("address");}}
			public string _AddressLat	{get{return GetProp("addressLat");}}
			public string _Editor		{get{return GetProp("editor");}}
			public string _Edited		{get{return GetProp("edited");}}

			public abstract string NameRus	{get;}
			public abstract string NameLat	{get;}
			public DateTime From		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_From,DateTime.MinValue);}}
			public DateTime To			{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_To,DateTime.MaxValue);}}


			public Person Person {get{return _Person.Length==0?null:new V2.Person(_Person);}}
			public PersonOrgPrForma  Form {get{return _Form.Length==0?null:new PersonOrgPrForma(_Form);}}

			public Card(string id, string prefix): base(id,prefix,Kesco.Lib.Web.DataObjectModel.Env.Persons)
			{
			}
		}


		public class CardJ:Card
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping
			{
				get{return defaultMapping;}
			}

			public string _NameRus		{get{return GetProp("nameRus");}}
			public string _NameRusRp	{get{return GetProp("nameRusRp");}}
			public string _NameLat		{get{return GetProp("nameLat");}}
			public string _FullName		{get{return GetProp("fullName");}}


			public override void Load() 
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwКарточкиЮрЛиц WHERE КодКарточкиЮрЛица="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}

			public override string NameRus	{get{return _NameRus;}}
			public override string NameLat	{get{return _NameLat;}}

			static CardJ()
			{
				defaultMapping=new StringDictionary();

				defaultMapping.Add("КодКарточкиЮрЛица","id");

				defaultMapping.Add("КраткоеНазваниеРус","nameRus");
				defaultMapping.Add("КраткоеНазваниеРусРП","nameRusRp");
				defaultMapping.Add("КраткоеНазваниеЛат","nameLat");
				defaultMapping.Add("ПолноеНазвание","fullName");

				defaultMapping.Add("КодЛица","person");
				defaultMapping.Add("От","from");
				defaultMapping.Add("До","to");
				defaultMapping.Add("КодОргПравФормы","form");
				defaultMapping.Add("ОКОНХ","okonh");
				defaultMapping.Add("ОКВЭД","okved");
				defaultMapping.Add("КПП","kpp");
				defaultMapping.Add("КодЖД","kodrw");
				defaultMapping.Add("АдресЮридический","address");
				defaultMapping.Add("АдресЮридическийЛат","addressLat");
				defaultMapping.Add("Изменил","editor");
				defaultMapping.Add("Изменено","edited");
			}


			public CardJ(string id):base(id,"PersonCardJ")
			{
			}
		}


		public class CardN:Card
		{
			static Regex spaceRemover = new Regex("^[ ]+|[ ]+$");
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping
			{
				get{return defaultMapping;}
			}

			public string _Name1Rus		{get{return GetProp("name1Rus");}}
			public string _Name2Rus		{get{return GetProp("name2Rus");}}
			public string _Name3Rus		{get{return GetProp("name3Rus");}}
			public string _FioRus		{get{return GetProp("fioRus");}}
			public string _IofRus		{get{return GetProp("iofRus");}}
			public string _Name1Lat		{get{return GetProp("name1Lat");}}
			public string _Name2Lat		{get{return GetProp("name2Lat");}}
			public string _Name3Lat		{get{return GetProp("name3Lat");}}
			public string _Sex			{get{return GetProp("sex");}}

			public string _IFLat
			{
				get
				{
					System.Text.StringBuilder sb=new StringBuilder() ;
					if (_Name2Lat.Length>0) sb.Append(_Name2Lat.Substring(0,1).ToUpper()+".");
					if (_Name1Lat.Length>0) sb.Append(_Name1Lat);

					return sb.ToString();
				}
			}

			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwКарточкиФизЛиц WHERE КодКарточкиФизЛица="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}

			/// <summary>
			/// Получение полного наименования лица
			/// Выводится ИП для физ. лиц, при такой ОП форме
			/// </summary>
			public override string NameRus
			{
				get
				{
					if( _Name1Rus.Length +_Name2Rus.Length + _Name3Rus.Length == 0 ) return "";

					string _form = (_Form.Equals(V2.PersonOrgPrForma._IChP) && !Form.Unavailable) ? Form._Name + " " : "";
					return _form + spaceRemover.Replace(_Name1Rus+" "+_Name2Rus+" "+_Name3Rus, "");
				}
			}

			public override string NameLat	{get{return spaceRemover.Replace(_Name1Lat+" "+_Name2Lat+" "+_Name3Lat,"");}}

			public bool Male
			{
				get
				{
					return Regex.IsMatch(_Sex,"^м$",RegexOptions.IgnoreCase);
				}
			}

			static CardN()
			{
				defaultMapping=new StringDictionary();

				defaultMapping.Add("КодКарточкиФизЛица","id");

				defaultMapping.Add("ФамилияРус","name1Rus");
				defaultMapping.Add("ИмяРус","name2Rus");
				defaultMapping.Add("ОтчествоРус","name3Rus");
				defaultMapping.Add("ФИОРус","fioRus");
				defaultMapping.Add("ИОФРус","iofRus");
				defaultMapping.Add("ФамилияЛат","name1Lat");
				defaultMapping.Add("ИмяЛат","name2Lat");
				defaultMapping.Add("ОтчествоЛат","name3Lat");
				defaultMapping.Add("Пол","sex");

				defaultMapping.Add("КодЛица","person");
				defaultMapping.Add("От","from");
				defaultMapping.Add("До","to");
				defaultMapping.Add("КодОргПравФормы","form");
				defaultMapping.Add("ОКОНХ","okonh");
				defaultMapping.Add("ОКВЭД","okved");
				defaultMapping.Add("КПП","kpp");
				defaultMapping.Add("КодЖД","kodrw");
				defaultMapping.Add("АдресЮридический","address");
				defaultMapping.Add("АдресЮридическийЛат","addressLat");
				defaultMapping.Add("Изменил","editor");
				defaultMapping.Add("Изменено","edited");
			}
			public CardN(string id):base(id,"PersonCardN")
			{
			}
		}

		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

		public string _Type			{get{return GetProp("type");}}
		public string _BProject		{get{return GetProp("bproject");}}
		public string _Checked		{get{return GetProp("checked");}}
		public string _Name			{get{return GetProp("name");}}
		public string _NameRL		{get{return GetProp("namerl");}}
		public string _Area			{get{return GetProp("area");}}
		public string _GosOrg		{get{return GetProp("gosorg");}}
		public string _Inn			{get{return GetProp("inn");}}
		public string _Ogrn			{get{return GetProp("ogrn");}}
		public string _Okpo			{get{return GetProp("okpo");}}
		public string _Bik			{get{return GetProp("bik");}}
		public string _Ks			{get{return GetProp("ks");}}
		public string _BikRkts		{get{return GetProp("bikrkts");}}
		public string _Swift		{get{return GetProp("swift");}}
		/// <summary>
		/// Дата начала
		/// </summary>
		public string _From			{get{return GetProp("from");}}
		/// <summary>
		/// Дата конца
		/// </summary>
		public string _To			{get{return GetProp("to");}}
		/// <summary>
		/// Дата начала
		/// </summary>
		public DateTime From		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_From,DateTime.MinValue);}}
		/// <summary>
		/// Дата конца
		/// </summary>
		public DateTime To			{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_To,DateTime.MaxValue);}}

		public string _BirthPlace	{get{return GetProp("birthplace");}}
		public string _Description	{get{return GetProp("description");}}
		public string _Editor		{get{return GetProp("editor");}}
		public string _Edited		{get{return GetProp("edited");}}

		private List<string> _sklads = new List<string>();

		public List<string> Sklads
		{
			get
			{
				_sklads = new List<string>();

				DataTable dt = new DataTable("Склады");
				Env.Persons.Find("SELECT КодСклада, КодРесурса FROM Справочники.dbo.vwСклады WHERE До IS NULL AND КодРаспорядителя =" + _ID + " ORDER BY Изменено DESC", dt);
				if (dt.Rows.Count > 0)
					_sklads = dt.AsEnumerable().Where(x => x.Field<int>("КодРесурса") == 183).Select(x=> x.Field<int>("КодСклада").ToString()).ToList();

				return _sklads;
			}
		}

		public bool CheckTemplateData
		{
			get
			{
				if (_Area.Length==0) return false;

				DataTable dt=new DataTable();
				Env.Persons.Find( "SELECT COUNT(*) Ext FROM Справочники.dbo.ФорматНомеровРегистрацииЛиц ФНРЛ WHERE КодТерритории=" + _Area, dt );
				if (dt.Rows.Count!=1) return false;

				return (dt.Rows[0][0].ToString().Equals("1"));
			}
		}


		public string _Employee	{get{if(!props.ContainsKey("employee"))	LoadEmployee(); return props["employee"];}}
		public string _Cards	{get{if(!props.ContainsKey("cards"))	LoadCards();	return props["cards"];}}

		public string _Rsp		{get{if(!props.ContainsKey("rsp"))		LoadRsp();		return props["rsp"];}}
		public string _AccLv	{get{if(!props.ContainsKey("acclv"))	LoadAccLv();	return props["acclv"];}}
		public string _AccItems {get{if(!props.ContainsKey("accitems"))	LoadAccItems();	return props["accitems"];}}

		public string _Parents {get{return GetProp("parents",new Kesco.Lib.Web.Entities.LoadDelegate(LoadParents));}set{SetProp("parents",value);}}

		public Person[] Parents
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Parents);
				Person[] arr = new Person[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Person(col[i]);
				return arr;
			}
		}


		public void LoadParents()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT КодЛицаРодителя FROM vwСвязиЛиц WHERE КодЛицаПотомка="+_ID,dt);

			string rez="";
			foreach(DataRow r in dt.Rows)
			{
				rez+=(rez.Length>0)?",":"";
				rez+=r[0].ToString();
			}
			props["parents"]=rez;
		}


		public bool HasBProject
		{
			get
			{
				return _BProject.Length==0?false:true;
			}
		}

		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwЛица (nolock) WHERE КодЛица="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		public void LoadCards()
		{
			switch(_Type)
			{
				case "1":	LoadCardsJ(); break;
				case "2":	LoadCardsN(); break;
				default : props["cards"]=""; break;
			}
		}

		public void LoadCardsJ()
		{
			CardJ crd;
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwКарточкиЮрЛиц WHERE КодЛица="+_ID+" ORDER BY От",dt);
			StringCollection col = new StringCollection();
			for(int i=0;i<dt.Rows.Count;i++)
			{
				crd = new CardJ(dt.Rows[i]["КодКарточкиЮрЛица"].ToString());
				crd.Populate(dt.Rows[i],CardJ.DefaultMapping);
				col.Add(crd._ID);
			}
			props["cards"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public void LoadCardsN()
		{
			CardN crd;
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwКарточкиФизЛиц WHERE КодЛица="+_ID+" ORDER BY От",dt);
			StringCollection col = new StringCollection();
			for(int i=0;i<dt.Rows.Count;i++)
			{
				crd = new CardN(dt.Rows[i]["КодКарточкиФизЛица"].ToString());
				crd.Populate(dt.Rows[i],CardN.DefaultMapping);
				col.Add(crd._ID);
			}
			props["cards"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public void LoadEmployee()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT * FROM Сотрудники WHERE КодЛица="+_ID,dt);

			if (dt.Rows.Count==0)
			{
				props["employee"]="";
				return;
			}

			Kesco.Lib.Web.Corporate.Employee empl = new Kesco.Lib.Web.Corporate.Employee(dt.Rows[0]["КодСотрудника"].ToString());
			empl.Populate(dt.Rows[0],Kesco.Lib.Web.Corporate.Employee.DefaultMapping);
			props["employee"]=empl._ID;
		}

		public void LoadRsp()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT КодСотрудника FROM vwЛица_Сотрудники (nolock) WHERE КодЛица="+_ID,dt);
			StringCollection col = new StringCollection();

			foreach(DataRow row in dt.Rows)
				col.Add(row["КодСотрудника"].ToString());

			props["rsp"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public void LoadAccLv()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT dbo.fn_Лица_УровеньДоступа("+_ID+")",dt);
			if (dt.Rows.Count==1) props["acclv"]=dt.Rows[0][0].ToString();
			else
			{
				//надо регистрировать ошибку
				props["acclv"]="0";
			}
		}


		public void LoadAccItems()
		{
			DataTable dt = new DataTable();

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(
					string.Format("SELECT * FROM dbo.ПунктыМенюЛиц WHERE ТипЛица={0} AND {1}<={2}",
					_Type,
					Checked?"MinДоступ_Проверено":"MinДоступ_НеПроверено",
					_AccLv)
				,dt);

			StringCollection col = new StringCollection();
			foreach(DataRow row in dt.Rows) col.Add(row["КодПунктаМенюЛиц"].ToString());
			props["accitems"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		public Card[] Cards
		{
			get
			{
				StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Cards);
				Card[] arr = new Card[col.Count];
				for(int i=0;i<col.Count;i++)
					switch(_Type)
					{
						case "1": arr[i]=new CardJ(col[i]); break;
						case "2": arr[i]=new CardN(col[i]);	break;
					}
				return arr;
			}
		}

		public Card GetCard(DateTime d)
		{
			Card[] arr = Cards;
			for(int i=0;i<arr.Length;i++)
				if (arr[i].From<=d&& arr[i].To>d) return arr[i];

			return null;
		}

		public Card GetCard(string d)
		{
			return GetCard( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(d, DateTime.Today) );
		}

		public bool Checked {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_Checked,false);}}

		public Kesco.Lib.Web.Corporate.Employee Employee {get{return _Employee.Length>0?new Kesco.Lib.Web.Corporate.Employee(_Employee):null;}}

		///<summary>необходимость наличия кор.счета.</summary>
		public bool KsRequired
		{
			get
			{
				return !Regex.IsMatch("1059,20255","^|,"+_ID+",|$");
			}
		}

		///<summary>резидент РФ</summary>
		public bool RusResident {get{return _Area.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusArea);}}
		///<summary>не резидент РФ</summary>
		public bool NotRusResident {get{return !RusResident;}}
		///<summary>представитель нерезидента РФ</summary>
		public bool NotRusResidentPredstavitel {get{return _Inn.Length>0&&Regex.IsMatch(_Inn,"^99"); }}


		public static void CheckAccess(int id, int buhId)
		{
			SqlCommand cm=new SqlCommand("sp_ПроверкаВозможностиЭкспортаЛицаВ1S");
			cm.CommandType=CommandType.StoredProcedure;
			try
			{
				cm.Parameters.Add("@КодЛица",id);
				cm.Parameters.Add("@КодБухгалтерии",buhId);
				cm.Connection=new SqlConnection(Settings.DS_person);
				cm.Connection.Open();
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (cm.Connection.State==ConnectionState.Open) cm.Connection.Close();
			}
		}


		public static String TryToGetHeadPost(int id)
		{
			String result = String.Empty;
			SqlCommand cm = new SqlCommand(@"
SELECT Описание FROM vwСвязиЛиц
WHERE (КодТипаСвязиЛиц = 1) AND (Параметр = 1) AND (КодЛицаРодителя = @КодЛицаРодителя)");
			try
			{
				cm.Parameters.Add("@КодЛицаРодителя",id);
				SqlConnection cn=new SqlConnection(Settings.DS_person);
				cn.Open();
				cm.Connection=cn;
				SqlDataReader reader = cm.ExecuteReader();
				if (reader.Read())
				{
					result = reader["Описание"].ToString();
				}
				if (reader.Read())
				{
					result = String.Empty;
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (cm.Connection.State==ConnectionState.Open) cm.Connection.Close();
			}

			return result;
		}

		public string GetContacts_TelFax()
		{
			string ret="";
			SqlCommand cm=new SqlCommand(@"
SELECT @SQL=@SQL + CASE WHEN @SQL!='' THEN ',' ELSE '' END+ Контакт FROM vwКонтакты
WHERE КодТипаКонтакта BETWEEN 20 AND 39 AND КодЛица=@ID");
			cm.Parameters.Add("@id",ID);
			cm.Parameters.Add("@SQL",SqlDbType.NVarChar,300);
			cm.Parameters["@SQL"].Direction=ParameterDirection.InputOutput;
			cm.Parameters["@SQL"].Value="";

			SqlConnection cn=new SqlConnection(Settings.DS_person);

			try
			{
				cn.Open();
				cm.Connection=cn;
				cm.ExecuteNonQuery();
				ret=cm.Parameters["@SQL"].Value.ToString();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (cn.State==ConnectionState.Open) cn.Close();
			}
			return ret;
		}


		public string GetContact_LastPostAdress()
		{
			string changeDate="";
			return GetContact_LastPostAdress(ref changeDate);
		}


		public string GetContact_LastPostAdress(ref string changeDate)
		{
			string ret="";
			SqlCommand cm=new SqlCommand(@"SELECT КодКонтакта, Контакт, Изменено FROM vwКонтакты WHERE КодТипаКонтакта = 13 AND КодЛица=@ID ORDER BY Изменено DESC", new SqlConnection(Settings.DS_person));
			cm.Parameters.Add("@id",ID);

			SqlDataReader dr= null;
			try
			{
				cm.Connection.Open();
				dr= cm.ExecuteReader();
				if (dr.Read())
				{
					ret=dr[1].ToString();
					changeDate =  Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str((DateTime)dr["Изменено"]);
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				dr.Close();
				if (cm.Connection.State==ConnectionState.Open) cm.Connection.Close();
			}

			return ret;
		}


		static Person()
		{
			defaultMapping=new StringDictionary();

			defaultMapping.Add("КодЛица","id");
			defaultMapping.Add("ТипЛица","type");
			defaultMapping.Add("КодБизнесПроекта","bproject");
			defaultMapping.Add("Проверено","checked");
			defaultMapping.Add("Кличка","name");
			defaultMapping.Add("КличкаRL","namerl");
			defaultMapping.Add("КодТерритории","area");
			defaultMapping.Add("ГосОрганизация","gosorg");
			defaultMapping.Add("ИНН","inn");
			defaultMapping.Add("ОГРН","ogrn");
			defaultMapping.Add("ОКПО","okpo");
			defaultMapping.Add("БИК","bik");
			defaultMapping.Add("КорСчет","ks");
			defaultMapping.Add("БИКРКЦ","bikrkts");
			defaultMapping.Add("SWIFT","swift");
			defaultMapping.Add("ДатаНачала","from");
			defaultMapping.Add("ДатаКонца","to");
			defaultMapping.Add("МестоРождения","birthplace");
			defaultMapping.Add("Примечание","description");
			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}


		public Person(string id):base(id,"Person",Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
		}

		/// <summary>
		/// Находит в базе по ИНН и возвращает объект "Лицо".
		/// </summary>
		/// <param name="INN">ИНН</param>
		/// <param name="exception">в случае нахождения более одного совпадающего ИНН - сообщение: найдено более одного объекта с указанным ИНН</param>
		/// <returns>объект "Лицо"</returns>
		public static Person GetPersonByINN(string INN, out string exception)
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwЛица (nolock) WHERE ИНН = '" + INN + "'", dt);

			if (dt.Rows.Count > 1)
				exception = "Найдено более одного лица с указанным ИНН.";
			else
				exception = "";

			if (dt.Rows.Count == 1)
				return new Person(dt.Rows[0]["КодЛица"].ToString());

			return null;
		}

		/// <summary>
		/// Находит в базе по БИК и возвращает объект "Лицо".
		/// </summary>
		/// <param name="BIK">БИК</param>
		/// <param name="exception">в случае нахождения более одного совпадающего БИК - сообщение: найдено более одного объекта с указанным БИК</param>
		/// <returns>объект "Банк"</returns>
		public static Person GetPersonByBIK(string BIK, out string exception)
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwЛица (nolock) WHERE БИК = '" + BIK + "'", dt);

			if (dt.Rows.Count > 1)
				exception = "Найдено более одного банка с указанным БИК.";
			else
				exception = "";

			if (dt.Rows.Count == 1)
				return new Person(dt.Rows[0]["КодЛица"].ToString());

			return null;
		}


		public string PersonNP_GetPostDatelPadeg(string _parent, string _date)
		{
			return PersonNP_GetPostDatelPadeg(_parent, _date, "3");
		}


		public string PersonNP_GetPostDatelPadeg(string _parent, string _date, string _signType)
		{
			string ret="";
			DataTable dt=new DataTable();
			SqlCommand cmd = new SqlCommand( @"
SELECT Описание
FROM vwСвязиЛиц
WHERE КодЛицаРодителя=@Parent
	AND КодЛицаПотомка = @Child
	AND (Параметр = @Параметр OR (@Параметр = 3 AND Параметр > 0) OR @Параметр = 4)
	AND @Date BETWEEN От AND До" );
			cmd.Parameters.Add("@Child",_ID);
			cmd.Parameters.Add("@Parent",_parent);
			cmd.Parameters.Add("@Параметр",_signType);
			cmd.Parameters.Add("@Date",_date);

			Env.Persons.Find( cmd, dt );

			if (dt.Rows.Count!=1) return "";

			cmd = new SqlCommand( @"
DECLARE @ДолжностьДательный nvarchar(300)
EXEC sp_ДолжностьВДательномПадеже  @ДолжностьИменительный, @ДолжностьДательный OUT
SELECT @ДолжностьДательный Доложность");
			cmd.Parameters.Add("@ДолжностьИменительный",dt.Rows[0][0].ToString());
			dt = new DataTable();
			Env.Persons.Find( cmd, dt );
			ret = dt.Rows[0][0].ToString();

			return ret;
		}


		public string PersonNP_GetPostDatelPadegHead(string _parent, string _date)
		{
			string ret="";
			DataTable dt=new DataTable();
			SqlCommand cmd = new SqlCommand( @"
SELECT Описание
FROM vwСвязиЛиц
WHERE Параметр=1 AND КодЛицаРодителя=@Parent
	AND КодЛицаПотомка =@Child
	AND @Date BETWEEN От AND До" );
			cmd.Parameters.Add("@Child",_ID);
			cmd.Parameters.Add("@Parent",_parent);
			cmd.Parameters.Add("@Date",_date);

			Env.Persons.Find( cmd, dt );

			if (dt.Rows.Count!=1) return "";

			cmd = new SqlCommand( @"
DECLARE @ДолжностьДательный nvarchar(300)
EXEC sp_ДолжностьВДательномПадеже  @ДолжностьИменительный, @ДолжностьДательный OUT
SELECT @ДолжностьДательный Доложность" );
			cmd.Parameters.Add("@ДолжностьИменительный",dt.Rows[0][0].ToString());
			dt = new DataTable();
			Env.Persons.Find( cmd, dt );
			ret = dt.Rows[0][0].ToString();

			return ret;
		}


		public static string GetPostDatelPadeg( string postImenPadeg )
		{
			string ret = "";
			SqlCommand cmd = new SqlCommand( @"
DECLARE @ДолжностьДательный nvarchar(300)
EXEC sp_ДолжностьВДательномПадеже @ДолжностьИменительный, @ДолжностьДательный OUT
SELECT @ДолжностьДательный Доложность" );
			cmd.Parameters.Add( "@ДолжностьИменительный", postImenPadeg );
			DataTable dt = new DataTable();
			Env.Persons.Find( cmd, dt );
			ret = dt.Rows[0][0].ToString();

			return ret;
		}


		public string PersonNP_GetPostImenPadeg(string _parent, string _date)
		{
			return PersonNP_GetPostImenPadeg(_parent, _date, 0);
		}


		public string PersonNP_GetPostImenPadeg(string _parent, string _date, int param)
		{
			string ret="";
			DataTable dt=new DataTable("Link");
			DataView dv=new DataView();
			if (param==0) param = 4;
			SqlCommand cmd = new SqlCommand( @"
SELECT Описание
FROM vwСвязиЛиц (nolock)
WHERE КодЛицаРодителя=@Parent
	AND КодЛицаПотомка =@Child
	AND От<=@Date AND @Date<До
	AND (Параметр = @Параметр OR (@Параметр = 3 AND Параметр > 0) OR @Параметр = 4)" );
			cmd.Parameters.Add("@Child",_ID);
			cmd.Parameters.Add("@Parent",_parent);
			cmd.Parameters.Add("@Параметр",param);
			cmd.Parameters.Add("@Date",_date);

			Env.Persons.Find( cmd, dt );

			if (dt.Rows.Count==0) return "";

			dv.Table=dt;

			dv.RowFilter="Описание LIKE 'дов%'";
			if (dv.Count==1) return dv[0][0].ToString();

			if (dt.Rows.Count!=1) return "";
			ret=dt.Rows[0][0].ToString();

			return ret;
		}


		public int PersonNP_GetPostsNumber( string _parent, string _date )
		{
			return PersonNP_GetPostsNumber( _parent, _date, 0 );
		}


		public int PersonNP_GetPostsNumber( string _parent, string _date, int param )
		{
			int res = 0;
			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand( @"
SELECT COUNT(*) FROM vwСвязиЛиц (nolock)
WHERE КодЛицаРодителя = @Parent
	AND КодЛицаПотомка = @Child
	AND От <= @Date AND @Date < До" + ( param > 0 ? " AND Параметр=" + param : "" ) );
			cmd.Parameters.Add( "@Child", _ID );
			cmd.Parameters.Add( "@Parent", _parent );
			cmd.Parameters.Add( "@Date", _date );

			Env.Persons.Find( cmd, dt );
			res = int.Parse( dt.Rows[0][0].ToString() );

			return res;
		}


		public string PersonNP_GetFIOImenPareg( DateTime d )
		{
			CardN crd= (CardN)GetCard(d);

			if( crd == null ) return _Name;
			if( crd._Name1Rus.Length == 0 ) return _Name;

			string ret = crd._Name1Rus;
			ret += ret.Length > 0 ? " " : "";
			ret += (crd._Name2Rus.Length > 0) ? (crd._Name2Rus.Substring(0,1).ToUpper() + ".") : "";
			ret += (crd._Name3Rus.Length > 0) ? (crd._Name3Rus.Substring(0,1).ToUpper() + ".") : "";

			return ret;
		}


		public string PersonNP_GetFIODadelPareg(DateTime d)
		{
			return PersonNP_GetFIODadelPareg(d,false);
		}


		public string PersonNP_GetFIODadelPareg( DateTime d, bool prefix )
		{
			CardN crd = (CardN)GetCard(d);

			if( crd == null ) return _Name;
			if( crd._Name1Rus.Length == 0 ) return _Name;

			string pref = "";

			if (prefix) pref = ((crd._Sex.ToLower().Equals("ж"))?"госпоже ":"господину ");
			string ret = "";

			DataTable dt=new DataTable();
			SqlCommand cmd = new SqlCommand( @"
DECLARE @ФамилияДательный nvarchar(300)
EXEC sp_ФамилияВДательномПадеже  @ФамилияИменительный,1, @ФамилияДательный OUT
SELECT @ФамилияДательный Фамилия" );
			cmd.Parameters.Add("@ФамилияИменительный",crd._Name1Rus);
			Env.Persons.Find( cmd, dt );

			ret=dt.Rows[0][0].ToString();
			ret+=ret.Length>0?" ":"";
			ret+=(crd._Name2Rus.Length>0)?(crd._Name2Rus.Substring(0,1).ToUpper()+"."):"";
			ret+=(crd._Name3Rus.Length>0)?(crd._Name3Rus.Substring(0,1).ToUpper()+"."):"";

			return pref + ret;
		}


		public string GetShortName(string _Date)
		{
			Card crd=GetCard(_Date.Length==0?DateTime.Today: Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date));
			if (crd==null)
				return this._Name;
			else
			{
				string _form=(crd._Form.Equals(V2.PersonOrgPrForma._IChP)&&!crd.Form.Unavailable)?crd.Form._ShortName+" ":"";
				return _form + ((crd.NameRus.Length==0)?crd.NameLat:crd.NameRus);
			}
		}

	}
}
