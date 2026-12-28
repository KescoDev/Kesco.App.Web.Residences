using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.Business.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries;

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Xml;

using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2._1s
{
	public class RSUri
	{
		string _id = "0";
		string buhId = "0";
		string type = "";
		string kind = "";
		string par1 = "";
		public bool food = false;




		public const string _ОтправкаВагонов = "IT_ОтправкаВагонов";
		public const string _ОтправкаВагоновУчастки = "IT_ОтправкаВагоновУчастки";

		public string getRealName(string name)
		{
			string _ret = name;
			switch (name)
			{
				case "ХозОперация":
				case "HozOperaciya":
					_ret = "ХозОперация";
					break;

				case "Документ":
				case "Document":
					_ret = "Документ";
					break;
				case "Справочник":
				case "Spravochnik":
					_ret = "Справочник";
					break;

				case "Валюты":
				case "Valyuti":
					_ret = "Валюты";
					break;
				case "КлассификаторСтранМира":
				case "Strani":
					_ret = "КлассификаторСтранМира";
					break;
				case "Номенклатура":
				case "Nomenklatura":
					_ret = "Номенклатура";
					break;
				case "КлассификаторЕдиницИзмерения":
				case "KEdiniciIzmereniya":
					_ret = "КлассификаторЕдиницИзмерения";
					break;
				case "ЕдиницыИзмерения":
				case "EdiniciIzmereniya":
					_ret = "ЕдиницыИзмерения";
					break;
				case "НоменклатурныеГруппы":
				case "NomenklaturnieGruppy":
					_ret = "НоменклатурныеГруппы";
					break;
				case "КодыПодакцизныхТоваров":
				case "PodakciznieTovary ":
					_ret = "КодыПодакцизныхТоваров";
					break;
				case "СтавкиАкциза":
				case "StavkiAkciza":
					_ret = "СтавкиАкциза";
					break;
				case "СтавкиНДС":
				case "StavkiNDS":
					_ret = "СтавкиНДС";
					break;
				case "ПодразделенияОрганизаций":
				case "Podrazdeleniya":
					_ret = "ПодразделенияОрганизаций";
					break;
				case "НомераГТД":
				case "GTD":
					_ret = "НомераГТД";
					break;

				case "Организации":
				case "Organizacii":
					_ret = "Организации";
					break;
				case "Контрагенты":
				case "Kontragenti":
					_ret = "Контрагенты";
					break;
				case "Банки":
				case "Banki":
					_ret = "Банки";
					break;
				case "ПодразделенияКомпании":
				case "PodrazdeleniyaKompanii":
					_ret = "ПодразделенияКомпании";
					break;

				case "Склады":
				case "Skladi":
					_ret = "Склады";
					break;
				case "СкладыКомпании":
				case "SkladiKompanii":
					_ret = "СкладыКомпании";
					break;
				case "БанковскиеСчета":
				case "BankovskieScheta":
					_ret = "БанковскиеСчета";
					break;

				case "ФизическиеЛица":
				case "FizLica":
					_ret = "ФизическиеЛица";
					break;
				case "Пользователи":
				case "Polzovateli":
					_ret = "Пользователи";
					break;
				case "Сотрудники":
				case "Sotrudniki":
					_ret = "Сотрудники";
					break;
				case "Процессинги":
				case "Processingi":
					_ret = "Процессинги";
					break;

				case "СтатьиЗатрат":
				case "StatiZatrat":
					_ret = "СтатьиЗатрат";
					break;
				case "СтатьиДвиженияДенежныхСредств":
				case "StatiDvizheniyaDenezhnihSredstv":
					_ret = "СтатьиДвиженияДенежныхСредств";
					break;

				case "ДоговорыВзаиморасчетов":
				case "DogovoriVzaimoraschetov":
					_ret = "ДоговорыВзаиморасчетов";
					break;
				case "ДоговорыВзаиморасчетов_Счета":
				case "DogovoriVzaimoraschetov_Scheta":
					_ret = "ДоговорыВзаиморасчетов_Счета";
					break;

				case "ДоговорыКонтрагентов":
				case "Dogovori":
					_ret = "ДоговорыКонтрагентов";
					break;
				case "ДоговорыКонтрагентов_Счета":
				case "Dogovori_Scheta":
					_ret = "ДоговорыКонтрагентов_Счета";
					break;
				case "ДоговорыКонтрагентов_Приложения":
				case "Dogovori_Prilozheniya":
					_ret = "ДоговорыКонтрагентов_Приложения";
					break;

				case "IT_ОтправкаВагонов":
				case "ОтправкаВагонов":
				case "OtpravkaVagonov":
					_ret = _ОтправкаВагонов;
					break;
				case "IT_ОтправкаВагоновУчастки":
				case "ОтправкаВагоновУчастки":
				case "OtpravkaVagonovUchastki":
					_ret = _ОтправкаВагоновУчастки;
					break;
			}
			return _ret;
		}


		public string Uri
		{
			get
			{
				return string.Format("{0}xml.ashx?buh={1}&t={2}&k={3}&p={4}&id={5}{6}", new object[] { Kesco.Lib.Web.DataObjectModel.Env._1s.UrlExport, buhId, type, kind, par1, _id, (food ? "&f=1" : "") });
			}
		}
		/// <summary>
		/// код объекта в справочнике ОУ (Рар_КодСправочникаОУ)
		/// </summary>
		public int ID
		{
			get
			{
				return int.Parse(_id);
			}
			set
			{
				_id = value.ToString();
			}
		}

		/// <summary>
		/// код объекта в справочнике ОУ (Рар_КодСправочникаОУ)
		/// </summary>
		public string _ID
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
			}
		}
		public int BuhID
		{
			get
			{
				return (buhId.Length > 0 ? int.Parse(buhId) : -1);
			}
			set
			{
				buhId = value.ToString();
			}
		}
		public string Type
		{
			get
			{
				return type;
			}
		}
		public string Kind
		{
			get
			{
				return kind;
			}
			set
			{
				kind = getRealName(value);
			}
		}

		public string Par1
		{
			get
			{
				return par1;
			}
			set
			{
				par1 = value;
			}
		}

		public RSUri(string uri)
		{
			Match m = Regex.Match(uri, @"buh=([^&]*)&t=(.*)&k=(.*)&p=(.*)&id=([^&]*)(&f=1)*");
			if (!m.Success)
				throw new Exception("URI is currupted.");
			this.buhId = m.Groups[1].Value;
			this.type = getRealName(m.Groups[2].Value);
			this.kind = getRealName(m.Groups[3].Value);
			this.par1 = m.Groups[4].Value;
			this._id = m.Groups[5].Value;
			if (m.Groups[6].Value.Length > 0)
				this.food = true;
		}


		public RSUri(int buhID, string type, string kind) : this(buhID.ToString(), type, kind, "", 0, false) { }
		public RSUri(int buhID, string type, string kind, int id) : this(buhID.ToString(), type, kind, "", id, false) { }
		public RSUri(int buhID, string type, string kind, int id, bool food) : this(buhID.ToString(), type, kind, "", id, food) { }
		public RSUri(int buhID, string type, string kind, string par1, int id) : this(buhID.ToString(), type, kind, par1, id, false) { }
		public RSUri(int buhID, string type, string kind, string par1, int id, bool food) : this(buhID.ToString(), type, kind, par1, id, food) { }
		public RSUri(string buhID, string type, string kind, int id, bool food) : this(buhID, type, kind, "", id, food) { }
		public RSUri(string buhID, string type, string kind, string par1, int id, bool food)
		{
			this.buhId = buhID;
			this.type = getRealName(type);
			this.kind = getRealName(kind);
			this.par1 = par1;
			this._id = id.ToString();
			this.food = food;
		}
	}


	public class RSEnum
	{
		string name;
		string value;

		public string Name
		{
			get
			{
				return name;
			}
		}
		public string Value
		{
			get
			{
				return value;
			}
		}
		public RSEnum(string name, string value)
		{
			this.name = name;
			this.value = value;
		}
	}


	public class _1sModule : MarshalByRefObject
	{
		private Dictionary<string, bool> _validatedItems
		{
			get; set;
		}

		private void ClearValidatedItems()
		{
			if (_validatedItems != null)
				_validatedItems.Clear();


		}

		protected string verBuh1S = Kesco.Lib.Web.Config.Settings.version_1s_buh;

		protected System.Collections.Specialized.NameValueCollection parameters;

		string urlExport;
		string url1s;
		public string trace_connection = "data source=TEST;initial catalog=Log1C;integrated security=SSPI;Current Language=Russian;";

		public bool existDocument(int docID, int direction)
		{
			bool _ret = false;

			V2.Docs.Doc d = new V2.Docs.Doc(docID.ToString());

			SqlCommand cm = new SqlCommand();
			cm.CommandText = @"SELECT DISTINCT Вид FROM [Бухгалтерия].[dbo].ХозОперации ХО
INNER JOIN [Бухгалтерия].[dbo].Типы1С Т ON ХО.КодТипа1С = Т.КодТипа1С
WHERE КодТипаДокумента = @type AND Роль = @role";
			cm.Parameters.Add("@type", d.Type.ID);
			cm.Parameters.Add("@role", direction);
			cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_Buh);
			SqlDataReader r = null;
			try
			{
				cm.Connection.Open();
				object o = cm.ExecuteScalar();
				if (o.Equals(DBNull.Value) || o == null)
					return _ret;

				int buhID = d.Person1.ID;
				if (direction != 1)
					buhID = d.Person2.ID;
				V2.PersonBuh buh = new V2.PersonBuh(buhID.ToString(), PersonBuh.TypeConfiguration.Бухгалтерия);


				cm = new SqlCommand("SELECT * FROM [" + buh._1sDataBase + "].dbo." + o.ToString() + " WHERE Код=" + docID.ToString(), new SqlConnection(buh.DBServerConnectionString));
				cm.Connection.Open();
				r = cm.ExecuteReader();

				_ret = r.HasRows;

			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, cm);
			}
			finally
			{
				if (r != null)
					r.Close();
				cm.Connection.Close();
			}
			return _ret;
		}


		public void SyncDocument(int docID, byte roleID, int hozOpID)
		{
			SyncDocument(docID, roleID, hozOpID, null);
		}

		public void SyncDocument(int docID, byte roleID, int hozOpID, XmlDocument extParameters)
		{


			V2.Docs.Doc doc = new V2.Docs.Doc(docID.ToString());
			string _person = doc.GetPersonByIndex(roleID);
			if (_person == null || _person.Length == 0)
				throw new Exception("Нет лица.");
			int buhID = int.Parse(_person);
			V2.Buh.HozOp h = new V2.Buh.HozOp(hozOpID.ToString());

			/*
			в URI:
				type - кодХозОперации
				kind - роль
				id - кодДокумента
			*/
			syncDocument(new RSUri(buhID, h._ID, roleID.ToString(), docID, h.IsFoodHO), extParameters);

		}

		public void syncDocument(RSUri uri)
		{
			syncDocument(uri, null);
		}

		public void syncDocument(RSUri uri, XmlDocument extParameters)
		{
			DataSet dsOUData = new DataSet();
			writeLog("НАЧАЛО", uri._ID, uri.BuhID.ToString());

			readOUStruct(uri, ref dsOUData);

			//V2.Context myContext = new V2.Context();

			V2.PersonBuh buhMain = new PersonBuh("0", PersonBuh.TypeConfiguration.Бухгалтерия);
			V2.PersonBuh buhTarget = new PersonBuh(uri.BuhID.ToString(), uri.food ? PersonBuh.TypeConfiguration.Ресторан: PersonBuh.TypeConfiguration.Бухгалтерия);

			XmlDocument rq = new XmlDocument(); //request
							    //XmlDocument rs = new XmlDocument(); //response;\


			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "SYNC");


			//создаем и загружаем в запрос элемент справочника или документ
			read1SStruct(rq, uri, extParameters, ref dsOUData);

			moderateData(ref rq);
			//naboryData(ref rq);
			setIDInTablePart(ref rq);
			//рекурсивно загружаем в запрос все недостающие элементы
			AppendAllMissingElements(rq);

			writeLog("Сформирован первичный XML", uri._ID, uri.BuhID.ToString());
			XmlNodeList list;

			list = rq.SelectNodes("Request/Справочник");
			if (list.Count != 0)
			{
				XmlDocument rqСправочник = new XmlDocument(); //request
				XmlDocument rsСправочник = new XmlDocument(); //response;


				rqСправочник.AppendChild(rqСправочник.CreateElement("Request"));
				rqСправочник.DocumentElement.SetAttribute("cmd", "SYNC");
				//rq.DocumentElement.InsertBefore(el,rq.DocumentElement.FirstChild);
				foreach (XmlNode xn in list)
				{
					rqСправочник.DocumentElement.AppendChild(rqСправочник.ImportNode(xn, true));
					//if (xn.Attributes["имя"].Value != "ДоговорыКонтрагентов")
					//	rqСправочник.DocumentElement.InsertBefore(rqСправочник.DocumentElement.LastChild,rqСправочник.DocumentElement.FirstChild);
				}


				SortXMLElements(ref rqСправочник);


				writeLog("Начало переноса справочников ", uri._ID, uri.BuhID.ToString(), rqСправочник.OuterXml);


				if (!uri.food)
				{
					rqСправочник.DocumentElement.SetAttribute("mainBase", "1");
					ProcessRequest(rqСправочник, rsСправочник, buhMain._1sServer, buhMain._1sDataBase);
					CheckResponse(rqСправочник, rsСправочник, buhMain._1sServer, buhMain._1sDataBase);

					//guid из ответа консолидирующей базы устанавливаем в запрос к указанной
					SetGuids(rqСправочник, rsСправочник);
					rqСправочник.DocumentElement.SetAttribute("mainBase", "0");
					//запрос к указанной базе
					ProcessRequest(rqСправочник, rsСправочник, buhTarget._1sServer, buhTarget._1sDataBase);
				}
				else
					ProcessRequest(rqСправочник, rsСправочник, buhTarget._ServerFood, buhTarget._DataBaseFood, verBuh1S);


				CheckResponse(rqСправочник, rsСправочник, (uri.food ? buhTarget._ServerFood : buhTarget._1sServer), (uri.food ? buhTarget._DataBaseFood : buhTarget._1sDataBase));

				writeLog("Конец переноса справочников ", uri._ID, uri.BuhID.ToString());

				//Сохраняем бухпараметры по договорам
				XmlNode dxn = rq.SelectSingleNode("Request/Справочник[@имя='ДоговорыКонтрагентов' or @имя='ДоговорыВзаиморасчетов']");
				if (dxn != null)
					saveDogovorParameters((XmlElement)dxn);
			}

			list = rq.SelectNodes("Request/Документ");
			if (list.Count != 0)
			{
				XmlDocument rqДокумент = new XmlDocument(); //request
				XmlDocument rsДокумент = new XmlDocument(); //response;


				rqДокумент.AppendChild(rqДокумент.CreateElement("Request"));
				rqДокумент.DocumentElement.SetAttribute("cmd", "DOCUMENT");
				foreach (XmlNode xn in list)
					rqДокумент.DocumentElement.AppendChild(rqДокумент.ImportNode(xn, true));

				writeLog("Начало переноса документа", uri._ID, uri.BuhID.ToString(), rqДокумент.OuterXml);
				//запрос к указанной базе
				//rqДокумент.DocumentElement.SetAttribute("mainBase","0");

				V2.Docs.Doc d = new V2.Docs.Doc(uri._ID);
				if (!Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._Persons).Contains(buhTarget._ID))
					throw new Kesco.Lib.Log.DetailedException("Исключительная ситуация переноса документа не в ту бухгалтерию №1!!! Срочно позвоните в службу поддержки.", null, rqДокумент.OuterXml);

				XmlNode x = rqДокумент.SelectSingleNode("Request/Документ/Реквизит[@имя='Организация']");
				if (x != null)
					if (!Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._Persons).Contains(x.Attributes["значение"].Value))
						throw new Kesco.Lib.Log.DetailedException("Исключительная ситуация переноса документа не в ту бухгалтерию №2!!! Срочно позвоните в службу поддержки.", null, rqДокумент.OuterXml);

				if (!uri.food)
					ProcessRequest(rqДокумент, rsДокумент, buhTarget._1sServer, buhTarget._1sDataBase);
				else
					ProcessRequest(rqДокумент, rsДокумент, buhTarget._ServerFood, buhTarget._DataBaseFood, verBuh1S);

				CheckResponse(rqДокумент, rsДокумент, (uri.food ? buhTarget._ServerFood : buhTarget._1sServer), (uri.food ? buhTarget._DataBaseFood : buhTarget._1sDataBase));

				writeLog("КОНЕЦ", uri._ID, uri.BuhID.ToString());
			}
		}


		void setIDInTablePart(ref XmlDocument rq)
		{

			XmlNode xn = rq.SelectSingleNode("Request/Документ");
			if (xn == null)
				return;
			XmlNodeList xnl = null;
			switch (xn.Attributes["имя"].Value)
			{
				case "РеализацияТоваровУслуг":
				case "ПеремещениеТоваров":

					XmlElement XEl = null;
					//Убить позднее ключи для АНИ ................

					xnl = xn.SelectNodes("ТабличнаяЧасть[@имя='Товары']/ROW/Реквизит[@имя='Номенклатура']");
					if (xnl == null)
						return;
					int i = 0;
					foreach (XmlNode a in xnl)
					{
						a.ParentNode.AppendChild(XEl = xn.OwnerDocument.CreateElement("Реквизит"));
						XEl.SetAttribute("имя", "КлючСтроки");
						XEl.SetAttribute("тип", "Число");
						XEl.SetAttribute("значение", i.ToString());
						i++;
					}
					//Убить позднее ^^^^^^^^^^^^^^^^
					break;
			}
		}

		void naboryData(ref XmlDocument rq)
		{

			XmlNode xn = rq.SelectSingleNode("Request/Документ");
			if (xn == null)
				return;
			XmlNodeList xnl = null;
			switch (xn.Attributes["имя"].Value)
			{
				case "РеализацияТоваровУслуг":
				case "ПеремещениеТоваров":

					XmlElement XEl = null;
					//Убить позднее ключи для АНИ
					xnl = xn.SelectNodes("ТабличнаяЧасть[@имя='Товары']/ROW/Реквизит[@имя='Номенклатура']");
					if (xnl == null)
						return;
					int i = 0;
					foreach (XmlNode a in xnl)
					{
						a.ParentNode.AppendChild(XEl = xn.OwnerDocument.CreateElement("Реквизит"));
						XEl.SetAttribute("имя", "КлючСтроки");
						XEl.SetAttribute("тип", "Число");
						XEl.SetAttribute("значение", i.ToString());
						i++;
					}
					//Убить позднее ^^^^^^^^^^^^^^^^

					string dd = "неопределено";
					XmlNode dn = xn.SelectSingleNode("Реквизит[@имя='Дата']");
					if (dn == null || dn.Attributes["значение"].Value.ToLower() == "неопределено")
						dn = xn.OwnerDocument.SelectSingleNode("Request/Документ/Реквизит[@имя='Дата']");
					dd = dn.Attributes["значение"].Value;
					//string dd = xn.SelectSingleNode("Реквизит[@имя='Дата']").Attributes["значение"].Value;
					//if (dd=="неопределено") dd = xn.OwnerDocument.SelectSingleNode("Request/Документ/Реквизит[@имя='Дата']").Attributes["значение"].Value;
					try
					{
						if (dd.Length == 0 || Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dd) < new DateTime(2008, 1, 1))
							return; //Неработает для документов до 01.08.2007
					}
					catch (Exception ex)
					{
						throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, "Немогу отпарсить " + dd);
					}

					xnl = xn.SelectNodes("ТабличнаяЧасть[@имя='Товары']/ROW/Реквизит[@имя='Номенклатура']");
					if (xnl == null)
						break;

					SqlCommand cm = new SqlCommand(@"
SELECT ДНС.КодДвиженияНаСкладе, Н.Количество, ДНС1.КодДокумента, ДНС.КодРесурса
FROM vwДвиженияНаСкладах ДНС (nolock)
	INNER JOIN Наборы Н (nolock) ON Н.КодДвиженияСоСклада=ДНС.КодДвиженияНаСкладе
	INNER JOIN vwДвиженияНаСкладах ДНС1 (nolock) ON Н.КодДвиженияНаСклад=ДНС1.КодДвиженияНаСкладе
WHERE ДНС.КодДокумента=@КодДокумента", new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
					cm.Parameters.Add("@КодДокумента", ((XmlElement)xn).GetAttribute("значение"));
					cm.Connection.Open();
					SqlDataReader dr = null;
					try
					{
						dr = cm.ExecuteReader();
						if (!dr.HasRows)
							break;

						XmlElement TRel = null;
						XmlElement Tel = null;
						xn.AppendChild(Tel = xn.OwnerDocument.CreateElement("ТабличнаяЧасть"));
						Tel.SetAttribute("имя", "IT_Партии");

						//для каждого набора, наборы и позиции
						while (dr.Read())
						{
							V2.Docs.Doc d = new V2.Docs.Doc(dr["КодДокумента"].ToString());

							if (d._Type != Kesco.Lib.Web.DocTypes.DocType._TTN && d._Type != Kesco.Lib.Web.DocTypes.DocType._Processing && d._Type != Kesco.Lib.Web.DocTypes.DocType._ActSkladToSklad)
								continue;

							Tel.AppendChild(TRel = Tel.OwnerDocument.CreateElement("ROW"));
							TRel.AppendChild(XEl = TRel.OwnerDocument.CreateElement("Реквизит"));
							XEl.SetAttribute("имя", "КлючСтроки");
							XEl.SetAttribute("тип", "Число");
							XEl.SetAttribute("значение", dr["КодДвиженияНаСкладе"].ToString());

							TRel.AppendChild(XEl = TRel.OwnerDocument.CreateElement("Реквизит"));
							XEl.SetAttribute("имя", "Количество");
							XEl.SetAttribute("тип", "Число");
							XEl.SetAttribute("значение", dr["Количество"].ToString());

							TRel.AppendChild(XEl = TRel.OwnerDocument.CreateElement("Реквизит"));
							XEl.SetAttribute("имя", "Процессинг");
							XEl.SetAttribute("тип", "Документ");
							XEl.SetAttribute("ключ", "Рар_КодДокументаОУ");
							XEl.SetAttribute("значение", dr["КодДокумента"].ToString());


							switch (d._Type)
							{
								case (Kesco.Lib.Web.DocTypes.DocType._TTN):
									XEl.SetAttribute("вид", "ПоступлениеТоваровУслуг");
									break;
								case (Kesco.Lib.Web.DocTypes.DocType._Processing):
									XEl.SetAttribute("ключ", "Рар_КодСправочникаОУ");
									XEl.SetAttribute("тип", "Справочник");
									XEl.SetAttribute("вид", "Процессинги");

									XEl.SetAttribute("uri", new RSUri(new RSUri(xn.Attributes["base"].Value).BuhID, "Справочник", "Процессинги", int.Parse(dr["КодДокумента"].ToString())).Uri);
									break;
								case (Kesco.Lib.Web.DocTypes.DocType._ActSkladToSklad):
									XEl.SetAttribute("вид", "ПеремещениеТоваров");
									break;
							}


							XmlNode xnn = xn.SelectSingleNode("ТабличнаяЧасть[@имя='Товары']/ROW/Реквизит[@имя='КлючСтроки' and @значение='" + dr["КодДвиженияНаСкладе"].ToString() + "']");
							if (xnn != null)
								continue; //там значение 0,1,2,3,4 ...


							/* serg:
							Если документ имеет несколько позиций с одним продуктом, то ВСЕ ключи ниже будут добавляться в первый элемент!!!
							Кроме того там уже есть ключ, полученный авто инкрементом (это те, которые надо убить, см. выше)

														xnn = xn.SelectSingleNode("ТабличнаяЧасть[@имя='Товары']/ROW/Реквизит[@имя='Номенклатура' and @значение='"+dr["КодРесурса"].ToString()+"']");
														if (xnn==null) continue;

														xnn.ParentNode.AppendChild(XEl = xn.OwnerDocument.CreateElement("Реквизит"));
														XEl.SetAttribute("имя","КлючСтроки");
														XEl.SetAttribute("тип","Число");
														XEl.SetAttribute("значение",dr["КодДвиженияНаСкладе"].ToString());
							*/


						}
					}
					finally
					{
						if (dr != null)
							dr.Close();
						cm.Connection.Close();
					}
					break;

					//					xnl = xn.SelectSingleNode("ТабличнаяЧасть[@имя='Товары']");
					//					if(xnl ==null) break;
					//					break;
			}

		}


		void moderateData(ref XmlDocument rq)
		{
			XmlNode xn = rq.SelectSingleNode("Request/Документ");
			if (xn == null)
				return;

			XmlNode xnl = null;
			switch (xn.Attributes["имя"].Value)
			{
				case "ПоступлениеТоваровУслуг":
					xnl = xn.SelectSingleNode("ТабличнаяЧасть[@имя='Услуги']");
					bool t = true;
					if (xnl != null)
					{

						while (t)
						{
							if (xnl.ChildNodes.Count == 0)
								t = false;
							foreach (XmlNode x in xnl.ChildNodes)
							{
								XmlNode xx = x.SelectSingleNode("Реквизит[@имя='Номенклатура']");
								if (xx == null || (xx != null && xx.Attributes["значение"].Value == "неопределено"))
								{
									x.ParentNode.RemoveChild(x);
									t = true;
									xnl = xn.SelectSingleNode("ТабличнаяЧасть[@имя='Услуги']");
									break;
								}
								t = false;
							}

						}
						if (xnl.ChildNodes.Count == 0)
							xnl.ParentNode.RemoveChild(xnl);
					}
					xnl = xn.SelectSingleNode("ТабличнаяЧасть[@имя='Товары']");
					if (xnl != null)
					{
						t = true;
						while (t)
						{
							if (xnl.ChildNodes.Count == 0)
								t = false;
							foreach (XmlNode x in xnl.ChildNodes)
							{
								XmlNode xx = x.SelectSingleNode("Реквизит[@имя='Номенклатура']");
								if (xx == null || (xx != null && xx.Attributes["значение"].Value == "неопределено"))
								{
									x.ParentNode.RemoveChild(x);
									t = true;
									xnl = xn.SelectSingleNode("ТабличнаяЧасть[@имя='Товары']");
									break;
								}
								t = false;
							}
						}
						if (xnl.ChildNodes.Count == 0)
							xnl.ParentNode.RemoveChild(xnl);
					}
					break;
			}
		}

		void read1SStruct(XmlDocument rq, RSUri uri, XmlDocument extParameters, ref DataSet dsValues)
		{
			XmlElement el = null;
			el = rq.CreateElement("Документ");
			rq.DocumentElement.AppendChild(el);
			rq.DocumentElement.InsertBefore(el, rq.DocumentElement.FirstChild); //вставляем в начало документа

			SqlCommand cmd = new SqlCommand(@"
SELECT Вид
FROM Бухгалтерия.dbo.ХозОперации ХО
INNER JOIN Бухгалтерия.dbo.Типы1с Т ON Т.КодТипа1С = ХО.КодТипа1СДокумента
WHERE КодХозОперации = @KodXO");
			cmd.Parameters.Add("@KodXO", int.Parse(uri.Type));

			SqlDataReader r = Env.Buh.GetReader(cmd);
			if (!r.HasRows)
				throw new Kesco.Lib.Log.DetailedException(String.Format("Хоз операция с кодом {0} не определена!", uri.Type), null, false);
			if (r.Read())
				el.SetAttribute("имя", r["Вид"].ToString());
			r.Close();

			el.SetAttribute("base", uri.Uri);
			el.SetAttribute("значение", uri.ID.ToString());
			el.SetAttribute("ключ", "Рар_КодДокументаОУ");
			el.SetAttribute("Рар_КодХозОперацииОУ", uri.Type);


			cmd = new SqlCommand(@"
SELECT ПХО.КодПоляХозОперации, П1С.Табличнаячасть1С, П1С.Поле1С, ПХО.Константа, С1С.Вид, С1С.Тип, С1С.ТипКлюча, С1С.Ключ, ПХО.КодХозОперации, ISNULL(ПОУ.ПолеОУ,'') ПолеОУ, ISNULL(ПОУ.ТабличнаяЧастьОУ,'') ТабличнаяЧастьОУ
FROM Бухгалтерия.dbo.ПоляХозОпераций ПХО
	INNER JOIN Бухгалтерия.dbo.Поля1С П1С ON ПХО.КодПоля1С = П1С.КодПоля1С
	INNER JOIN Бухгалтерия.dbo.Типы1С С1С ON COALESCE(ПХО.КодТипа1С,П1С.КодТипа1С) = С1С.КодТипа1С
	LEFT JOIN Бухгалтерия.dbo.ПоляОУ ПОУ ON ПХО.КодПоляОУ = ПОУ.КодПоляОУ
WHERE БухПараметр=0 AND ПХО.КодХозОперации = @KodXO ");
			cmd.Parameters.Add("@KodXO", int.Parse(uri.Type));

			DataTable dt = new DataTable();
			Env.Buh.Find(cmd, dt);

			DataView реквизиты = new DataView(dt, "Табличнаячасть1С='Реквизиты'", "Вид DESC", DataViewRowState.CurrentRows);

			for (int i = 0; i < реквизиты.Count; i++)
				appendDocumentElement(el, реквизиты[i].Row, uri.BuhID, uri.food, ref dsValues);


			XmlNodeList xnl;
			if (extParameters != null)
			{
				xnl = extParameters.SelectNodes("Документ/Реквизит");
				foreach (XmlNode xn in xnl)
					appendDocumentElement(el, xn.Attributes, uri.food);
			}

			DataView табличныеЧасти = new DataView(dt, "Табличнаячасть1С<>'Реквизиты'", "Табличнаячасть1С", DataViewRowState.CurrentRows);

			XmlElement TRel = null;
			for (int i = 0; i < табличныеЧасти.Count; i++)
			{
				if (i == 0 || табличныеЧасти[i]["Табличнаячасть1С"].ToString() != табличныеЧасти[i - 1]["Табличнаячасть1С"].ToString())
				{
					el.AppendChild(TRel = el.OwnerDocument.CreateElement("ТабличнаяЧасть"));
					TRel.SetAttribute("имя", табличныеЧасти[i]["Табличнаячасть1С"].ToString());
					TRel.AppendChild(TRel = TRel.OwnerDocument.CreateElement("ROW"));
				}
				appendDocumentElement(TRel, табличныеЧасти[i].Row, uri.BuhID, uri.food, ref dsValues);
			}


			//XmlNode xn;
			if (extParameters != null)
			{
				xnl = extParameters.SelectNodes("Документ/Таблица");
				if (xnl != null)
					foreach (XmlNode x in xnl)
					{
						XmlNodeList xn = el.OwnerDocument.SelectNodes("Request/Документ/ТабличнаяЧасть[@имя='" + x.Attributes["имя"].Value + "']/ROW");
						if (xn == null || xn.Count == 0)
						{
							el.AppendChild(TRel = el.OwnerDocument.CreateElement("ТабличнаяЧасть"));
							TRel.SetAttribute("имя", x.Attributes["имя"].Value);
							TRel.AppendChild(TRel = TRel.OwnerDocument.CreateElement("ROW"));

							foreach (XmlElement e in x.ChildNodes)
								appendDocumentElement(TRel, e.Attributes, uri.food);
						}
						else
						{
							foreach (XmlNode rExt in x.ChildNodes) //ROW из extParameters
							{
								if (rExt.Attributes.Count == 1) // Указан id табличной части в ROW
								{
									//XmlNode resource = el.OwnerDocument.SelectSingleNode("Request/Документ/ТабличнаяЧасть[@имя='"+ x.Attributes["имя"].Value+"']/ROW/Реквизит[@значение='"+rExt.Attributes["id"].Value+"']");
									XmlNode row = el.OwnerDocument.SelectSingleNode("Request/Документ/ТабличнаяЧасть[@имя='" + x.Attributes["имя"].Value + "']/ROW[@ID='" + rExt.Attributes["id"].Value + "']");
									if (row == null)
										continue;
									foreach (XmlNode bParams in rExt.ChildNodes)
										appendDocumentElement((XmlElement)row, bParams.Attributes, uri.food);
								}
								else if (rExt.Attributes.Count == 0)
									foreach (XmlNode nn in xn)
										foreach (XmlNode bParams in rExt.ChildNodes)
											appendDocumentElement((XmlElement)nn, bParams.Attributes, uri.food);
							}
						}
					}
			}

			excludes(el, uri);
		}


		private string findOUValue(int КодПоляХозОперации, ref DataSet dsOUData)
		{
			string _retval = "";
			foreach (DataTable dt in dsOUData.Tables)
			{
				if (dt.Columns[КодПоляХозОперации.ToString()] != null)
				{
					if (dt.Rows.Count > 1 || dt.Columns[0].ColumnName == "Код")
						foreach (DataRow r in dt.Rows)
							_retval += (_retval.Length > 0 ? ((char)30).ToString() : "") + r["Код"].ToString() + (char)31 + r[КодПоляХозОперации.ToString()].ToString();
					else if (dt.Rows.Count == 1)
						_retval = dt.Rows[0][КодПоляХозОперации.ToString()].ToString();
					break;
				}
			}
			return _retval;
		}

		void readOUStruct(RSUri uri, ref DataSet dsOUData)
		{
			V2.Docs.Doc doc = new V2.Docs.Doc(uri.ID.ToString());

			// Изврат с как бэ говорящей переменной...
			SqlConnection cnDocs = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
			SqlConnection cnBuh = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_Buh);
			string cnNick = cnDocs.DataSource.Equals(cnBuh.DataSource) ? "" : "[" + cnDocs.DataSource + "].";

			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand(@"
SELECT КодПоляХозОперации, ТабличнаяЧастьОУ, ПолеОУ, Фильтр, КодТипаДокумента FROM  Бухгалтерия.dbo.ПоляХозОпераций ПХО
	INNER JOIN Бухгалтерия.dbo.ПоляОУ ПОУ ON ПХО.КодПоляОУ = ПОУ.КодПоляОУ
WHERE КодХозОперации = @KodXO AND NOT EXISTS(SELECT * FROM " + cnNick + @"Документы.dbo.ТипыПолей ТП WHERE ТабличнаяЧастьОУ = 'vw'+ТипПоля)
ORDER BY ТабличнаяЧастьОУ");
			cmd.Parameters.Add("@KodXO", int.Parse(uri.Type));
			Env.Buh.Find(cmd, dt);

			//DataView dv = new DataView(dt,"ТабличнаяЧастьОУ<>'Договор' AND ТабличнаяЧастьОУ<>''","ТабличнаяЧастьОУ", DataViewRowState.CurrentRows);
			DataView dv = new DataView(dt, "ТабличнаяЧастьОУ<>''", "ТабличнаяЧастьОУ", DataViewRowState.CurrentRows);

			string tableName = "";
			string tableFilter = "";
			string sqlQuery = "";
			string sqlSubQuery = "";
			for (int i = 0; i < dv.Count; i++)
			{
				if (tableName != (string)dv[i]["ТабличнаяЧастьОУ"] || tableFilter != (dv[i]["Фильтр"] == DBNull.Value ? "" : (string)dv[i]["Фильтр"]))
				{
					if (i != 0)
						sqlQuery += " SELECT " + sqlSubQuery + " FROM " + tableName + " WHERE " + (dv[i - 1]["Фильтр"] != DBNull.Value ? dv[i - 1]["Фильтр"] : " КодДокумента=@КодДокумента ");
					tableName = (string)dv[i]["ТабличнаяЧастьОУ"];
					tableFilter = (dv[i]["Фильтр"] == DBNull.Value ? "" : (string)dv[i]["Фильтр"]);

					sqlSubQuery = "";
				}

				sqlSubQuery += (sqlSubQuery.Length > 0 ? ", " : "") + (string)dv[i]["ПолеОУ"] + " [" + dv[i]["КодПоляХозОперации"].ToString() + "]";
				if (i == dv.Count - 1)
					sqlQuery += " SELECT " + sqlSubQuery + " FROM " + tableName + " WHERE " + (dv[i]["Фильтр"] != DBNull.Value ? dv[i]["Фильтр"] : " КодДокумента=@КодДокумента ");
			}
			if (sqlQuery.Length == 0)
				return;

			dt = new DataTable();
			cmd = new SqlCommand(@"
SELECT КодПоляХозОперации, ТабличнаяЧастьОУ, ПолеОУ, Фильтр, ПОУ.КодТипаДокумента, ПД.КодТипаПоля, ПД.КолонкаТаблицы, sc.name КлючевоеПоле
FROM Бухгалтерия.dbo.ПоляХозОпераций ПХО
	INNER JOIN Бухгалтерия.dbo.ПоляОУ ПОУ ON ПХО.КодПоляОУ = ПОУ.КодПоляОУ
	INNER JOIN " + cnNick + @"Документы.dbo.ТипыПолей ТП ON ТабличнаяЧастьОУ = 'vw'+ТипПоля
	INNER JOIN " + cnNick + @"Документы.dbo.ПоляДокументов ПД ON ТП.КодТипаПоля = ПД.КодТипаПоля
	INNER JOIN Бухгалтерия.dbo.Хозоперации ХО ON ПД.КодТипаДокумента = ХО.КодТипаДокумента AND ХО.КодХозОперации = @KodXO
	INNER JOIN " + cnNick + @"Документы.dbo.sysobjects so ON so.name=ТабличнаяЧастьОУ
	INNER JOIN " + cnNick + @"Документы.dbo.syscolumns sc ON so.id=sc.id AND sc.colid =1
WHERE ПХО.КодХозОперации = @KodXO
ORDER BY ТабличнаяЧастьОУ, ФИЛЬТР");
			cmd.Parameters.Add("@KodXO", int.Parse(uri.Type));
			Env.Buh.Find(cmd, dt);

			tableName = "";
			sqlSubQuery = "";
			string filter = "";
			int tblCount = 0;
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				if (tableName != (string)dt.Rows[i]["ТабличнаяЧастьОУ"] || filter != (dt.Rows[i]["Фильтр"] == DBNull.Value ? "" : (string)dt.Rows[i]["Фильтр"]))
				{
					if (i != 0)
					{
						tblCount++;
						sqlQuery += " SELECT " + (filter == "" ? "[" + (string)dt.Rows[i - 1]["КлючевоеПоле"] + "] Код, " : "DISTINCT ") + sqlSubQuery + " FROM " + tableName + " WHERE " + (string)dt.Rows[i]["КолонкаТаблицы"] + "=@КодДокумента " + (filter == "" ? filter : " AND " + filter);
					}
					tableName = (string)dt.Rows[i]["ТабличнаяЧастьОУ"];
					filter = (dt.Rows[i]["Фильтр"] == DBNull.Value ? "" : (string)dt.Rows[i]["Фильтр"]);
					sqlSubQuery = "";
				}

				sqlSubQuery += (sqlSubQuery.Length > 0 ? ", " : "") + (string)dt.Rows[i]["ПолеОУ"] + " [" + dt.Rows[i]["КодПоляХозОперации"].ToString() + "]";
				if (i == dt.Rows.Count - 1)
				{
					tblCount++;
					sqlQuery += " SELECT " + (filter == "" ? "[" + (string)dt.Rows[i]["КлючевоеПоле"] + "] Код, " : "DISTINCT ") + sqlSubQuery + " FROM " + tableName + " WHERE " + (string)dt.Rows[i]["КолонкаТаблицы"] + "=@КодДокумента " + (filter == "" ? filter : " AND " + filter);
				}
			}

			SqlDataAdapter da = new SqlDataAdapter(sqlQuery, Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.Add("@КодДокумента", doc.ID);
			dsOUData = new DataSet();
			try
			{
				da.Fill(dsOUData);
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, da.SelectCommand);
			}
		}

		public int GetLineNumber(Exception ex)
		{
			var lineNumber = 0;
			const string lineSearch = ":line ";
			var index = ex.StackTrace.LastIndexOf(lineSearch);
			if (index != -1)
			{
				var lineNumberText = ex.StackTrace.Substring(index + lineSearch.Length);
				if (int.TryParse(lineNumberText, out lineNumber))
				{
				}
			}
			return lineNumber;
		}

		void excludes(XmlElement el, RSUri uri)
		{
			try
			{
				XmlNodeList xl = el.OwnerDocument.SelectNodes("Request//Реквизит[@имя='Номенклатура']");
				foreach (XmlNode l in xl)
				{
					if (l.Attributes["значение"] == null || l.Attributes["значение"].Value == "" || l.Attributes["значение"].Value.ToLower() == "неопределено")
						continue;

					V2.Resources.Resource r = new V2.Resources.Resource(l.Attributes["значение"].Value);

					XmlNode ei = l.ParentNode.SelectSingleNode("Реквизит[@имя='ЕдиницаИзмерения']");
					if (ei == null)
						continue;


					string id = "";
					string koeff = "1";
					string packingID = "";

					try
					{
						if (l.ParentNode != null && l.ParentNode.Attributes["ID"] != null)
						{
							id = l.ParentNode.Attributes["ID"].Value;

							//корневая услуга
							V2.Resources.Resource услуга = new V2.Resources.Resource("3");
							//корневой штраф
							V2.Resources.Resource штраф = new V2.Resources.Resource("6");


							if ((услуга.L < r.L && услуга.R > r.R) || (штраф.L < r.L && штраф.R > r.R))
							{
								V2.Docs.USL.FactUsl u = new V2.Docs.USL.FactUsl(id);
								koeff = u._MCoef;
							}
							else
							{
								V2.Docs.MRIS.MRIS m = new V2.Docs.MRIS.MRIS(id);
								koeff = m._MCoef;
								packingID = m._Upakovka;
							}
						}
					}
					catch (Exception ex)
					{


						var exx = new Kesco.Lib.Log.DetailedException($"Ошибка 1:" + ex.Message, ex);
						Logger.WriteEx(exx);
						throw exx;
					}

					if (!uri.food)
					{
						if (r._Unit.Equals(ei.Attributes["значение"].Value))
							continue;
						XmlNode cl = l.ParentNode.SelectSingleNode("Реквизит[@имя='Количество']");
						XmlNode cn = l.ParentNode.SelectSingleNode("Реквизит[@имя='Цена']");
						XmlNode sm = l.ParentNode.SelectSingleNode("Реквизит[@имя='Сумма']");
						//XmlNode smnds =  l.ParentNode.SelectSingleNode("Реквизит[@имя='СуммаНДС']");
						if (cl == null)
							continue;

						//cl.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(cl.Attributes["значение"].Value) /
						//	  Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(koeff)).Replace('.',',');

						cl.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(cl.Attributes["значение"].Value) * Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(koeff), 0).Replace('.', ',');
						ei.Attributes["значение"].Value = r._Unit;

						if (cn != null && sm != null)
						{

							//double dd=  ( Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(sm.Attributes["значение"].Value)- Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(smnds.Attributes["значение"].Value)) /  Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(cl.Attributes["значение"].Value);
							double dd = Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(sm.Attributes["значение"].Value) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(cl.Attributes["значение"].Value);
							cn.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Math.Round(dd, 2), 0).Replace('.', ',');
						}
					}
					else
					{

						V2.Resources.Unit u = new V2.Resources.Unit(ei.Attributes["значение"].Value);
						V2.Resources.Resource.RcExUnit eu = null;
						if (packingID.Length > 0)
							eu = new V2.Resources.Resource.RcExUnit(packingID);

						if (eu != null)
							koeff = eu._Coef;

						XmlNode cl = l.ParentNode.SelectSingleNode("Реквизит[@имя='Количество']");
						XmlNode cn = l.ParentNode.SelectSingleNode("Реквизит[@имя='Цена']");
						XmlNode sm = l.ParentNode.SelectSingleNode("Реквизит[@имя='Сумма']");
						XmlNode clb = l.ParentNode.SelectSingleNode("Реквизит[@имя='КоличествоБазовое']");

						try
						{

							try
							{
								if (!string.IsNullOrEmpty(r._Unit) && !r._Unit.Equals(ei.Attributes["значение"].Value) || eu != null)
								{
									try
									{
										if (eu != null && !string.IsNullOrEmpty(r._Unit) && r._Unit.Equals(ei.Attributes["значение"].Value))
										{
											if (clb != null && cl != null)
												cl.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(cl.Attributes["значение"].Value)
													/ Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(koeff), 0).Replace('.', ',');
										}
										else if (!string.IsNullOrEmpty(r._Unit) && !r._Unit.Equals(ei.Attributes["значение"].Value))
											clb.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(cl.Attributes["значение"].Value)
												* Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(koeff), 0).Replace('.', ',');
									}
									catch (Exception ex)
									{
										var exx = new Kesco.Lib.Log.DetailedException($"Ошибка 2_1_1:" + ex.Message, ex);
										Logger.WriteEx(exx);
										throw exx;
									}

									try
									{
										if (cn != null && sm != null)
										{
											double dd = Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(sm.Attributes["значение"].Value) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(cl.Attributes["значение"].Value);
											cn.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Math.Round(dd, 2), 0).Replace('.', ',');
											cn.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(dd, 2).Replace('.', ',');

										}
									}
									catch (Exception ex)
									{
										var exx = new Kesco.Lib.Log.DetailedException($"Ошибка 2_1_2:" + ex.Message, ex);
										Logger.WriteEx(exx);
										throw exx;
									}

								}
							}
							catch (Exception ex)
							{
								var exx = new Kesco.Lib.Log.DetailedException($"Ошибка 2_1:" + ex.Message, ex);
								Logger.WriteEx(exx);
								throw exx;
							}

							try
							{
								RSUri uu = new RSUri(ei.Attributes["uri"].Value);
								if (eu != null)
								{
									uu._ID = eu._ID;
									ei.Attributes["значение"].Value = r._ID + ":" + eu._ID + ":" + koeff;
									AddProperty((XmlElement)ei.ParentNode, "Коэффициент", "Число", koeff);
								}
								else
								{
									uu._ID = "-" + u._ID;
									uu.Par1 = r._ID + ":" + koeff;
									ei.Attributes["значение"].Value = "-" + r._ID + ":" + u._ID + ":" + koeff;
									AddProperty((XmlElement)ei.ParentNode, "Коэффициент", "Число", koeff);
								}
								ei.Attributes["uri"].Value = uu.Uri;
							}
							catch (Exception ex)
							{
								var exx = new Kesco.Lib.Log.DetailedException($"Ошибка 2_2:" + ex.Message, ex);
								Logger.WriteEx(exx);
							}

						}
						catch (Exception ex)
						{


							var exx = new Kesco.Lib.Log.DetailedException($"Ошибка 2:" + ex.Message, ex);
							Logger.WriteEx(exx);
							throw exx;
						}
					}
					//double coef = r.ConvertionCoefficient(new V2.Resources.Unit(ei.Attributes["значение"].Value), r.Unit);


				}
			}
			catch (Exception ex)
			{


				var exx = new Kesco.Lib.Log.DetailedException($"Ошибка 3:" + ex.Message, ex);
				Logger.WriteEx(exx);
				throw exx;
			}

			XmlNodeList xnl = el.OwnerDocument.SelectNodes("Request//Реквизит[@item]");

			if (xnl.Count == 0)
				return;

			string vl = "";
			string dt = el.OwnerDocument.SelectSingleNode("Request/Документ/Реквизит[@имя='Дата']").Attributes["значение"].Value;
			XmlNode nd = el.OwnerDocument.SelectSingleNode("Request/Документ/Реквизит[@имя='ВалютаДокумента']");
			decimal scale = 1;
			decimal curs = 1;

			try
			{

				if (nd != null)
					vl = nd.Attributes["значение"].Value;

				if (vl == "неопределено")
					return;


				if (dt != null && dt != "" && vl != "183" && vl != "-1")
				{
					V2.Resources.Currency cr = new V2.Resources.Currency(vl);
					cr.GetKursCbrf(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dt), out curs, out scale);
				}

			}
			catch (Exception ex)
			{
				var exx = new Kesco.Lib.Log.DetailedException("Блок 2:" + ex.Message, ex);
				Logger.WriteEx(exx);
				throw exx;
			}

			try
			{
				V2.Docs.Doc cntxt = new V2.Docs.Doc(el.OwnerDocument.FirstChild.FirstChild.Attributes["значение"].Value);

				//правка валюты документа для документов 2078, 2145

				switch (cntxt._Type)
				{
					case Kesco.Lib.Web.DocTypes.DocType._TTN:
						V2.Docs.SCH.Nakladnaya nakladnaya = new V2.Docs.SCH.Nakladnaya(cntxt._ID);
						if (nakladnaya._Kurs.Length > 0)
						{
							nd.Attributes["значение"].Value = "-1";
							nd.Attributes.Remove(nd.Attributes["uri"]);
						}
						break;

					case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
						V2.Docs.AKTS.AktUsl akt = new V2.Docs.AKTS.AktUsl(cntxt._ID);
						if (akt._Kurs.Length > 0)
						{
							nd.Attributes["значение"].Value = "-1";
							nd.Attributes.Remove(nd.Attributes["uri"]);
						}
						break;
				}


				foreach (XmlNode xx in xnl)
				{
					switch (xx.Attributes["item"].Value)
					{
						case "Договор":
							string u = ((XmlElement)xx).GetAttribute("uri");
							if (u.Length == 0)
								continue;
							RSUri ur = new RSUri(u);
							string buhID = ur.BuhID.ToString();
							((XmlElement)xx).SetAttribute("значение", getDogovorByParentDoc(cntxt._ID, ref ur));

							if (ur == null)
							{
								((XmlElement)xx).RemoveAttribute("uri");
								//continue;
							}
							else if (ur._ID == "")
							{
								//((XmlElement)xx).SetAttribute("ur", "");
								((XmlElement)xx).RemoveAttribute("uri");
								((XmlElement)xx).RemoveAttribute("вид");
								((XmlElement)xx).RemoveAttribute("ключ");
								((XmlElement)xx).SetAttribute("значение", "неопределено");
								continue;
							}

							string cntrgnt = "";
							XmlNode xn = el.OwnerDocument.SelectSingleNode("Request/Документ/Реквизит[@имя='Контрагент']");
							if (xn != null)
								cntrgnt = xn.Attributes["значение"].Value;
							else
							{
								if (!cntxt.Unavailable && !cntxt.DataUnavailable)
								{
									if (!cntxt._Person1.Equals(buhID) && cntxt._Person1.Length > 0)
										cntrgnt = cntxt._Person1;
									else if (!cntxt._Person2.Equals(buhID) && cntxt._Person2.Length > 0)
										cntrgnt = cntxt._Person2;
								}

								if (cntrgnt == "")
								{
									V2.Docs.Doc dd = new V2.Docs.Doc(((XmlElement)xx).GetAttribute("значение"));
									if (!dd.Unavailable && dd.Persons.Length == 2)
									{
										foreach (V2.Person pp in dd.Persons)
											if (!pp._ID.Equals(buhID))
												cntrgnt = pp._ID;

										if (cntrgnt == "")
											throw new Kesco.Lib.Log.DetailedException("Не найдены данные по контрагенту для переноса ДоговоровКонтрагентов", null, false);
									}
									else
										throw new Kesco.Lib.Log.DetailedException("Не найдены данные по контрагенту для переноса ДоговоровКонтрагентов", null, false);
								}

							}
							if (ur != null)
							{
								ur.Par1 = cntrgnt;
								((XmlElement)xx).SetAttribute("uri", ur.Uri);
							}
							if (cntrgnt.Length > 0)
								((XmlElement)xx).SetAttribute("поВладельцу", cntrgnt);
							break;
						case "КурсЦБ":
							((XmlElement)xx).SetAttribute("значение", curs.ToString());
							break;
						case "КратностьКурса":
							((XmlElement)xx).SetAttribute("значение", scale.ToString());

							break;
						case "СуммаВВалютеУчета":
							{
								decimal ss = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(cntxt._Money1) * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(curs.ToString());
								;
								switch (cntxt._Type)
								{
									case Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie:
										V2.Docs.Payments.PP pp = new V2.Docs.Payments.PP(cntxt._ID);
										decimal summa = pp.Summa;
										XmlNode s = xx.ParentNode.SelectSingleNode("Реквизит[@имя='СуммаПлатежа']");
										if (s != null)
											summa = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(s.Attributes["значение"].Value);
										if (pp._KursPay.Length > 0)
											ss = summa * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._KursPay);
										break;

									case Kesco.Lib.Web.DocTypes.DocType._TTN:
										V2.Docs.SCH.Nakladnaya nakladnaya = new V2.Docs.SCH.Nakladnaya(cntxt._ID);
										if (nakladnaya._Kurs.Length > 0)
											ss = nakladnaya.SummaNDSAll * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(nakladnaya._Kurs);
										break;

									case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
										V2.Docs.AKTS.AktUsl akt = new V2.Docs.AKTS.AktUsl(cntxt._ID);
										if (akt._Kurs.Length > 0)
											ss = akt.SummaNDSAll * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._Kurs);
										break;
								}

							((XmlElement)xx).SetAttribute("значение", ss.ToString());
							}
							break;
						case "СуммаВУЕ":
							{
								decimal ss = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(cntxt._Money1) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(curs.ToString());
								switch (cntxt._Type)
								{
									case Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie:
										V2.Docs.Payments.PP pp = new V2.Docs.Payments.PP(cntxt._ID);
										decimal summa = pp.Summa;
										XmlNode s = xx.ParentNode.SelectSingleNode("Реквизит[@имя='СуммаПлатежа']");
										if (s != null)
											summa = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(s.Attributes["значение"].Value);
										if (pp._KursPay.Length > 0)
											ss = summa / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._KursPay);
										break;

									case Kesco.Lib.Web.DocTypes.DocType._TTN:
										V2.Docs.SCH.Nakladnaya nakladnaya = new V2.Docs.SCH.Nakladnaya(cntxt._ID);
										if (nakladnaya._Kurs.Length > 0)
											ss = nakladnaya.SummaNDSAll / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(nakladnaya._Kurs);
										break;

									case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
										V2.Docs.AKTS.AktUsl akt = new V2.Docs.AKTS.AktUsl(cntxt._ID);
										if (akt._Kurs.Length > 0)
											ss = akt.SummaNDSAll / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._Kurs);
										break;
								}

							((XmlElement)xx).SetAttribute("значение", ss.ToString());
							}
							break;

						case "СуммаПоКурсуБанка":
							{
								if (cntxt._Type != "2339")
									return;
								V2.Docs.Payments.MOrder pp = new V2.Docs.Payments.MOrder(cntxt._ID);

								XmlNode xn1 = el.OwnerDocument.SelectSingleNode("Request//Реквизит[@имя='КурсВзаиморасчетов']");

								if (xn1 == null || xn1.Attributes["значение"].Value == "неопределено")
									throw new Kesco.Lib.Log.DetailedException("Невозможно определить курс банка", null, false);

								decimal dd = 0;
								if (pp._Valyuta.Equals("183"))
									dd = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._Summa) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(xn1.Attributes["значение"].Value);
								else
									dd = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._Summa) * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(xn1.Attributes["значение"].Value);
								((XmlElement)xx).SetAttribute("значение", dd.ToString());
							}
							break;
						case "КурсВалютыДоговора":
							{
								if (cntxt._Type == "2339")
								{
									V2.Docs.Payments.MOrder pp = new V2.Docs.Payments.MOrder(cntxt._ID);
									if (pp._Dogovor.Length > 0 && !pp.Dogovor.Unavailable && !pp.Dogovor.DataUnavailable)
										if ("183".Equals(pp._Valyuta) && pp.Dogovor._Valyuta != pp._Valyuta && !pp.Dogovor.UE)
										{
											V2.Resources.Currency dv = new V2.Resources.Currency(pp.Dogovor._Valyuta);
											dv.GetKursCbrf(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dt), out curs, out scale);//	curs =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._KursPay);
										}
								}
								else if (cntxt._Type == Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie)
								{
									V2.Docs.Payments.PP pp = new V2.Docs.Payments.PP(cntxt._ID);
									if (pp._Dogovor.Length > 0 && !pp.Dogovor.Unavailable && !pp.Dogovor.DataUnavailable)
										if ("183".Equals(pp._Valyuta) && pp.Dogovor._Valyuta != pp._Valyuta && !pp.Dogovor.UE)
										{
											V2.Resources.Currency dv = new V2.Resources.Currency(pp.Dogovor._Valyuta);
											dv.GetKursCbrf(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dt), out curs, out scale);//	curs =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._KursPay);
										}
								}

							((XmlElement)xx).SetAttribute("значение", curs.ToString());
								break;
							}
						case "Курс":
							{
								switch (cntxt._Type)
								{
									case Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie:
										V2.Docs.Payments.PP pp = new V2.Docs.Payments.PP(cntxt._ID);
										if (pp._KursPay.Length > 0)
											curs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._KursPay);
										break;

									case Kesco.Lib.Web.DocTypes.DocType._TTN:
										V2.Docs.SCH.Nakladnaya nakladnaya = new V2.Docs.SCH.Nakladnaya(cntxt._ID);
										if (nakladnaya._Kurs.Length > 0)
											curs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(nakladnaya._Kurs);
										break;

									case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
										V2.Docs.AKTS.AktUsl akt = new V2.Docs.AKTS.AktUsl(cntxt._ID);
										if (akt._Kurs.Length > 0)
											curs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._Kurs);
										break;
								}

							((XmlElement)xx).SetAttribute("значение", curs.ToString());

								break;
							}
						case "СуммаФинОперации":
							{
								V2.Docs.Payments.SWIFT pp = new V2.Docs.Payments.SWIFT(cntxt._ID);
								if (pp._SummaGet.Equals(pp._Summa))
									break;

								((XmlElement)xx).SetAttribute("значение", pp._SummReal);

								XmlNode d = el.OwnerDocument.SelectSingleNode("Request/Документ");
								d.AppendChild(el = el.OwnerDocument.CreateElement("ТабличнаяЧасть"));
								el.SetAttribute("имя", "Потери");
								el.AppendChild(el = el.OwnerDocument.CreateElement("Реквизит"));
								el.SetAttribute("имя", "Сумма");
								el.SetAttribute("тип", "Число");
								el.SetAttribute("значение", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(pp.Summa - Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._SummaGet), 0));
								break;
							}
					}
					xx.Attributes.Remove(xx.Attributes["item"]);
				}

				if (cntxt._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._Swift))
				{
					V2.Docs.Payments.SWIFT pp = new V2.Docs.Payments.SWIFT(cntxt._ID);
					if (!pp._SummaGet.Equals(pp._Summa) && pp._TransactionPayer.Length != 0)
					{
						if (pp.GetPersonByIndex(int.Parse(pp._TransactionPayer)).Equals(uri.BuhID.ToString()) && pp._TransactionPayer.Equals("1"))
						{
							XmlNode xnn = el.OwnerDocument.SelectSingleNode("Request//Реквизит[@имя='СуммаПлатежа']");
							if (xnn != null)
							{
								xnn.Attributes["значение"].Value = pp._SummaGet;
								xnn.ParentNode.ParentNode.AppendChild(el = (XmlElement)xnn.ParentNode.CloneNode(true));
								XmlNode xxx = el.SelectSingleNode("Реквизит[@имя='СуммаПлатежа']");
								xxx.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(pp.Summa - Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._SummaGet), 0);

							}
						}
						else if (pp.GetPersonByIndex(int.Parse(pp._TransactionPayer)).Equals(uri.BuhID.ToString()) && pp._TransactionPayer.Equals("2"))
						{
							XmlNode xnn = el.OwnerDocument.SelectSingleNode("Request//Реквизит[@имя='СуммаПлатежа']");
							if (xnn != null)
							{
								xnn.Attributes["значение"].Value = pp._SummaGet;
								xnn.ParentNode.ParentNode.AppendChild(el = (XmlElement)xnn.ParentNode.CloneNode(true));
								XmlNode xxx = el.SelectSingleNode("Реквизит[@имя='СуммаПлатежа']");
								xxx.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(pp.Summa - Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._SummaGet), 0);

							}
						}

						else if (!pp.GetPersonByIndex(int.Parse(pp._TransactionPayer)).Equals(uri.BuhID.ToString()) && pp._TransactionPayer.Equals("1"))
						{
							XmlNode xnn = el.OwnerDocument.SelectSingleNode("Request//Реквизит[@имя='СуммаПлатежа']");
							if (xnn != null)
								xnn.Attributes["значение"].Value = pp._SummaGet;
						}

						XmlNode nn = el.SelectSingleNode("Реквизит[@имя='СчетУчетаРасчетовПоАвансам']");
						if (nn != null)
							nn.Attributes["значение"].Value = "91.02";
						nn = el.SelectSingleNode("Реквизит[@имя='СчетУчетаРасчетовСКонтрагентом']");
						if (nn != null)
							nn.Attributes["значение"].Value = "91.02";

						nn = el.SelectSingleNode("Реквизит[@имя='СуммаВзаиморасчетов']");
						if (nn != null)
						{
							XmlNode xxx = el.SelectSingleNode("Реквизит[@имя='СуммаПлатежа']");
							if (xxx != null)
								nn.Attributes["значение"].Value = xxx.Attributes["значение"].Value;
						}

						nn = el.SelectSingleNode("Реквизит[@имя='СуммаНДС']");
						if (nn != null)
						{
							XmlNode xxx = el.SelectSingleNode("Реквизит[@имя='СуммаПлатежа']");
							if (xxx != null)
							{
								XmlNode ss = nn.ParentNode.ParentNode.FirstChild.SelectSingleNode("Реквизит[@имя='СуммаПлатежа']");
								XmlNode nds = nn.ParentNode.ParentNode.FirstChild.SelectSingleNode("Реквизит[@имя='СуммаНДС']");
								nn.Attributes["значение"].Value = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(xxx.Attributes["значение"].Value) * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(nds.Attributes["значение"].Value) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(ss.Attributes["значение"].Value), 0);
							}
						}

					}
				}
			}
			catch (Exception ex)
			{
				var exx = new Kesco.Lib.Log.DetailedException("Блок 3:" + ex.Message, ex);
				Logger.WriteEx(exx);
				throw exx;
			}

		}

		private bool exportedDocumentAsDogovor(string docid, string vladelec, string buhid, string type)
		{
			bool _ret = false;
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
			SqlCommand cm = cn.CreateCommand();
			cm.CommandText = string.Format("SELECT 1 FROM БухПараметрыДоговоров WHERE КодДокумента={0} AND КодЛицаКонтрагента={1} AND КодБухгалтерии={2} AND ТипБазы={3}", docid, vladelec, buhid, type);
			SqlDataReader dr = null;
			try
			{
				cm.Connection.Open();
				dr = cm.ExecuteReader();
				_ret = dr.HasRows;
			}
			catch (Exception ex)
			{
				throw new Log.DetailedException("Ошибка определения наличия документа как договор", ex, "");
			}
			finally
			{
				dr.Close();
				if (cn.State == ConnectionState.Open)
					cn.Close();
			}
			return _ret;
		}


		private string getDogovorByParentDoc(string parentDocID, ref RSUri uri)
		{
			string _ret = "";
			V2.Docs.Doc pDoc = new V2.Docs.Doc(parentDocID);
			if (pDoc.Unavailable)
				return _ret;

			string dog = "";
			string pril = "";
			string sch = "";

			foreach (string chId in Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pDoc._BaseDocsAll))
			{
				V2.Docs.Doc chDoc = new V2.Docs.Doc(chId);
				// приложения и договора, а также счета, которые проходят как основания-договора
				if (!chDoc.Unavailable && chDoc.Type._BuhDir == "5")
				{
					Kesco.Lib.Web.DocTypes.DocType PrilT = new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._Prilozhenie);
					Kesco.Lib.Web.DocTypes.DocType SchetT = new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata);
					Kesco.Lib.Web.DocTypes.DocType InvProT = new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._InvoiceProforma);

					if (PrilT.L <= chDoc.Type.L && chDoc.Type.R <= PrilT.R)
						pril += (pril.Length > 0 ? "," : "") + chId;
					else if ((SchetT.L <= chDoc.Type.L && chDoc.Type.R <= SchetT.R) || (InvProT.L <= chDoc.Type.L && chDoc.Type.R <= InvProT.R))
						sch += (sch.Length > 0 ? "," : "") + chId;
					else
						dog += (dog.Length > 0 ? "," : "") + chId;
				}
			}

			if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(dog).Count == 1)
				_ret = dog;
			else if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(dog).Count > 1)
			{
				foreach (V2.Docs.Doc.Link l in pDoc.BaseDocsLinks)
					foreach (string ss in Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(dog))
						if (l._Base == ss && l._Field.Length > 0)
							_ret = ss;
			}

			if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(dog).Count == 0 && sch.Length > 0)
			{
				if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch).Count > 1)
				{
					foreach (string schId in Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch))
						if (existДоговор(uri.BuhID.ToString(), schId, uri.food))
							_ret = schId;
				}
				else
					_ret = sch;

				V2.PersonBuh b = new PersonBuh(uri.BuhID.ToString(), uri.food ? PersonBuh.TypeConfiguration.Ресторан: PersonBuh.TypeConfiguration.Бухгалтерия);
				if (_ret.Length == 0)
					throw new Log.DetailedException("Перенесите один из счетов в бухгалтерию " + b.Name + " как договор с контрагентом " + (pDoc._Person1.Equals(uri.BuhID.ToString()) ? pDoc.Person2._Name : pDoc.Person1._Name), null, false);

				if (!exportedDocumentAsDogovor(_ret, pDoc._Person1.Equals(uri.BuhID.ToString()) ? pDoc._Person2 : pDoc._Person1, uri.BuhID.ToString(), uri.food ? "1" : "0"))
				{
					V2.Docs.Doc d = new V2.Docs.Doc(_ret);

					throw new Log.DetailedException("Перенесите документ " + d.FullName + " в бухгалтерию " + b.Name + " как договор с контрагентом " + (pDoc._Person1.Equals(uri.BuhID.ToString()) ? pDoc.Person2._Name : pDoc.Person1._Name), null, false);
				}
				uri.Kind += "_Счета";
			}
			else if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(dog).Count == 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pril).Count == 1)
			{
				_ret = pril;
				uri.Kind += "_Приложения";
			}
			else if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(dog).Count == 1 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pril).Count == 1 && (new V2.Docs.Dogovora.Dogovor(dog))._VidVzaimoraschetov == "1")
			{
				_ret = pril;
				uri.Kind += "_Приложения";
			}
			else if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(dog).Count == 1 && sch.Length > 0 && (new V2.Docs.Dogovora.Dogovor(dog))._VidVzaimoraschetov == "2")
			{
				if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch).Count > 1)
				{
					foreach (string schId in Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sch))
						if (existДоговор(uri.BuhID.ToString(), schId, uri.food))
							_ret = schId;
				}
				else
					_ret = sch;

				if (!exportedDocumentAsDogovor(_ret, pDoc._Person1.Equals(uri.BuhID.ToString()) ? pDoc._Person2 : pDoc._Person1, uri.BuhID.ToString(), uri.food ? "1" : "0"))
				{
					V2.Docs.Doc d = new V2.Docs.Doc(_ret);
					V2.PersonBuh b = new PersonBuh(uri.BuhID.ToString(),uri.food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);

					throw new Log.DetailedException("Перенесите документ " + d.FullName + " в бухгалтерию " + b.Name + " как договор с контрагентом " + (pDoc._Person1.Equals(uri.BuhID.ToString()) ? pDoc.Person2._Name : pDoc.Person1._Name), null, false);
				}
				uri.Kind += "_Счета";
			}
			uri._ID = _ret;

			if (_ret.Length > 0)
			{
				if (existДоговор(uri.BuhID.ToString(), _ret, uri.food))
					uri = null;
			}
			return _ret;
		}


		void appendDocumentElement(XmlElement elParent, XmlAttributeCollection col, bool food)
		{
			appendDocumentElement(elParent, col["Поле1С"].Value, col["Тип"].Value, col["Вид"].Value, col["Ключ"].Value, col["Значение"].Value, int.Parse(col["КодХозОперации"].Value), int.Parse(col["buhID"].Value), "", food);
		}

		void appendDocumentElement(XmlElement elParent, DataRow dr, int buhID, bool food, ref DataSet dsValues)
		{
			string Значение = "";

			Значение = findOUValue((int)dr["КодПоляХозОперации"], ref dsValues);
			string[] vals = Значение.Split((char)30);
			//Значение = vals[0];
			if (Значение == "" && dr["Константа"].ToString() != "")
				Значение = dr["Константа"].ToString();
			//(


			if (elParent.Name != "ROW")
			{
				if (Значение.Split((char)31).Length == 2)
					Значение = Значение.Split((char)31)[1];
				if (Значение.Split((char)31).Length > 2)
					throw new Log.DetailedException("Невозможно присвоить в шапку 1С документа значение из табличной части документа ОУ если в табличной части более одной записи", null, "");
				appendDocumentElement(elParent, (string)dr["Поле1С"], (string)dr["Тип"], (string)dr["Вид"], (string)dr["Ключ"], Значение, (int)dr["КодХозОперации"], buhID, (string)dr["ТабличнаяЧастьОУ"] == "" ? (string)dr["ПолеОУ"] : "", food);
			}
			else
			{
				if (elParent.ParentNode.ChildNodes.Count == 1)
					for (int i = 0; i < vals.Length; i++)
					{

						if (vals.Length == 1 && vals[0].Split((char)31).Length == 1)
						{
							appendDocumentElement((XmlElement)elParent.ParentNode.ChildNodes[i], (string)dr["Поле1С"], (string)dr["Тип"], (string)dr["Вид"], (string)dr["Ключ"], Значение, (int)dr["КодХозОперации"], buhID, (string)dr["ТабличнаяЧастьОУ"] == "" ? (string)dr["ПолеОУ"] : "", food);
							continue;
						}
						if (elParent.ParentNode.ChildNodes[i] == null)
						//							elParent.ParentNode.AppendChild(elParent.CloneNode(false)); // создали новую позицию в таблице клонированием
						{
							elParent.ParentNode.AppendChild(elParent.Clone()); // создали новую позицию в таблице клонированием
							elParent.ParentNode.LastChild.RemoveChild(elParent.ParentNode.LastChild.LastChild);
						}
			((XmlElement)elParent.ParentNode.ChildNodes[i]).SetAttribute("ID", vals[i].Split((char)31)[0]);

						appendDocumentElement((XmlElement)elParent.ParentNode.ChildNodes[i], (string)dr["Поле1С"], (string)dr["Тип"], (string)dr["Вид"], (string)dr["Ключ"], vals[i].Split((char)31)[1], (int)dr["КодХозОперации"], buhID, (string)dr["ТабличнаяЧастьОУ"] == "" ? (string)dr["ПолеОУ"] : "", food);
					}
				else
					foreach (XmlNode xn in elParent.ParentNode.ChildNodes)
					{
						if (vals.Length == 1 && vals[0].Split((char)31).Length == 1)
						{
							appendDocumentElement((XmlElement)xn, (string)dr["Поле1С"], (string)dr["Тип"], (string)dr["Вид"], (string)dr["Ключ"], Значение, (int)dr["КодХозОперации"], buhID, (string)dr["ТабличнаяЧастьОУ"] == "" ? (string)dr["ПолеОУ"] : "", food);
							continue;
						}
						int i = 0;
						for (i = 0; i < vals.Length; i++)
						{
							if (vals[i].Split((char)31)[0] == ((XmlElement)xn).GetAttribute("ID"))
							{
								appendDocumentElement((XmlElement)xn, (string)dr["Поле1С"], (string)dr["Тип"], (string)dr["Вид"], (string)dr["Ключ"], vals[i].Split((char)31)[1], (int)dr["КодХозОперации"], buhID, (string)dr["ТабличнаяЧастьОУ"] == "" ? (string)dr["ПолеОУ"] : "", food);
								i = 999;
							}
						}
						if (i < 999)
							appendDocumentElement((XmlElement)xn, (string)dr["Поле1С"], (string)dr["Тип"], (string)dr["Вид"], (string)dr["Ключ"], "", (int)dr["КодХозОперации"], buhID, (string)dr["ТабличнаяЧастьОУ"] == "" ? (string)dr["ПолеОУ"] : "", food);
					}

			}
		}

		void appendDocumentElement(XmlElement elParent, string Поле1С, string Тип, string Вид, string Ключ, string Значение, int КодХозОперации,
									int buhID, string ПолеОУ, bool food)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));

			el.SetAttribute("имя", Поле1С);
			el.SetAttribute("тип", Тип);
			el.SetAttribute("значение", Значение);


			if (ПолеОУ.Length > 0)
				el.SetAttribute("item", ПолеОУ);  //Для вычисляемых полей


			switch (Тип)
			{
				case "Документ":
					el.SetAttribute("вид", Вид);
					el.SetAttribute("ключ", Ключ);
					break;
				case "Справочник":
					RSUri ur = new RSUri(buhID, Тип, Вид, 0, food);
					el.SetAttribute("вид", Вид);
					el.SetAttribute("ключ", Ключ);
					if (Вид == "Валюты" && Значение == "")
						Значение = "183";
					if (Вид == "ДоговорыКонтрагентов" || Вид == "ДоговорыВзаиморасчетов")
						el.SetAttribute("uri", ur.Uri);
					if (Значение == "")
						break;
					ur._ID = Значение;
					el.SetAttribute("значение", Значение);


					if (ur.Kind == "Организации" || ur.Kind == "ТипыЦенНоменклатуры" || lastVersionItem(ur.BuhID, ur.Kind, ur._ID, food))
						break;
					else if (ur.Kind == "ПодразделенияОрганизаций")
						el.SetAttribute("поВладельцу", ur.BuhID.ToString());
					el.SetAttribute("uri", ur.Uri);
					break;
				case "Дата":
					string val = "";
					if (Поле1С == "Дата")
					{
						V2.Buh.HozOp ho = new V2.Buh.HozOp(КодХозОперации.ToString());
						val = ho._VremyaUcheta.PadLeft(2, '0');
					}
					if (Значение.Length != 0)
					{
						el.SetAttribute("значение", DateTime.Parse(el.GetAttribute("значение")).ToString("yyyyMMdd"));
						if (val.Length != 0)
							el.SetAttribute("значение", el.GetAttribute("значение") + val + "0000");
					}

					break;
				case "Булево":
					if (!Значение.ToLower().Equals("ложь") && !Значение.ToLower().Equals("истина"))
						el.SetAttribute("значение", Значение.Equals("0") ? "Ложь" : "Истина");
					break;
				case "ПланСчетов":
				case "Перечисление":
					if (Вид == "СтавкиНДС")
						if (Значение != "1")
							el.SetAttribute("значение", "НДС" + ((int)Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(new V2.StavkaNds(Значение).ValueInPercent)).ToString());
						else
							el.SetAttribute("значение", "БезНДС");

					el.SetAttribute("вид", Вид);
					break;

			}

			if (Значение.Length == 0)
				el.SetAttribute("значение", "неопределено");
		}


		bool lastVersionItem(int buhID, string dirName, string itemID, bool food)
		{
			bool _ret = false;
			bool _historyRet;
			if (_validatedItems == null)
				_validatedItems = new Dictionary<string, bool>();

			V2.PersonBuh buh = new PersonBuh(buhID.ToString(), food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);
			SqlCommand cm = new SqlCommand();
			cm.CommandText = @"Бухгалтерия.dbo.sp_1s_ValidateItem";
			cm.CommandType = CommandType.StoredProcedure;
			cm.Parameters.Add("@DBase", (food ? buh._DataBaseFood : buh._1sDataBase));
			cm.Parameters.Add("@ServerName", (food ? buh._DBServerFood : buh._DBServer));
			cm.Parameters.Add("@Вид1c", dirName);
			cm.Parameters.Add("@КодОУ", itemID);
			SqlParameter p = new SqlParameter("@RETURN_VALUE", _ret);
			p.Direction = ParameterDirection.ReturnValue;
			cm.Parameters.Add(p);
			cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_Buh);
			try
			{
				string dicKey = String.Format("{0}{1}{2}{3}", (food ? buh._DataBaseFood : buh._1sDataBase), (food ? buh._DBServerFood : buh._DBServer), dirName, itemID);
				if (_validatedItems.TryGetValue(dicKey, out _historyRet))
					return Convert.ToBoolean(_historyRet);

				cm.Connection.Open();
				cm.ExecuteNonQuery();
				_ret = ((int)cm.Parameters["@RETURN_VALUE"].Value == 1);
				_validatedItems.Add(dicKey, _ret);
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, cm);
			}
			finally
			{
				cm.Connection.Close();
			}
			return _ret;
		}


		public string UrlExport
		{
			get
			{
				return urlExport;
			}
		}
		public string Url1s
		{
			get
			{
				return url1s;
			}
		}

		public void SetGuids(XmlDocument request, XmlDocument response)
		{
			foreach (XmlAttribute g in response.SelectNodes("//@guid"))
				((XmlElement)request.SelectSingleNode(
					"//Справочник[@base='" + g.OwnerElement.GetAttribute("base") + "']"
					)).SetAttribute("guid", g.Value);
		}

		static HttpWebRequest TestRequest(string url)
		{
			HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
			webRequest.Timeout = 5000;
			webRequest.Credentials = CredentialCache.DefaultCredentials;
			webRequest.ContentType = "text/html;charset=\"utf-8\"";
			webRequest.Method = "GET";

			return webRequest;
		}

		public static string GetProxyUrl(string server)
		{
			var originalProxyServer = ConfigurationManager.AppSettings["URI_proxy1s"];
			var _useProxyServerHttps = ConfigurationManager.AppSettings["URI_proxy1s_https"];
			var useProxyServerHttps = string.IsNullOrEmpty(_useProxyServerHttps) ? true : Convert.ToBoolean(ConfigurationManager.AppSettings["URI_proxy1s_https"]);
			var _url1s = "";
			var _host = string.Join(".", server, Settings.domain);

			try
			{
				var uri1s = new UriBuilder
				{
					Scheme = useProxyServerHttps ? Uri.UriSchemeHttps : Uri.UriSchemeHttp,
					Host = _host,
					Path = "1s/"
				};
				_url1s = uri1s.Uri.ToString();
			}
			catch (Exception ex)
			{
				Logger.WriteEx(new DetailedException($"{DateTime.Now} Не удалось c первого раза сформировать проверочный URL для сервера {_host}", ex));
			}

			//Logger.WriteEx(new DetailedException($"{DateTime.Now} Из базы proxy1s: " + _url1s, null)); //!!!!!!!

			HttpWebRequest webRequest = TestRequest(_url1s);
			//ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | (SecurityProtocolType)768 | (SecurityProtocolType)3072 | (SecurityProtocolType)12288;

			try
			{
				var webResponse = (HttpWebResponse)webRequest.GetResponse();
				var responseString = new StreamReader(webResponse.GetResponseStream()).ReadToEnd();
				if (responseString != "OK")
					throw new Exception($"Приложение \"Менеджер com-соединений\", адрес которого - [{_url1s}], сформирован из базы данных, вернуло неправильный ответ: {responseString}");
			}
			catch (Exception ex)
			{
				var lex = new LogicalException($"Не работает приложение \"Менеджер com-соединений\" адрес которого сформирован из базы данных, недоступен адрес [{_url1s}]", $"{_url1s} вернул ошибку: {ex.Message} ", System.Reflection.Assembly.GetExecutingAssembly().GetName());

				if (string.IsNullOrEmpty(originalProxyServer))
				{
					Logger.WriteEx(new LogicalException("Не указан параметр URI_Proxy1s для вызова приложения \"Менеджер com-соединений\"", "", System.Reflection.Assembly.GetExecutingAssembly().GetName()));
					throw lex;
				}

				if (originalProxyServer == server)
					throw lex;
				else
					Logger.WriteEx(lex);

				_host = string.Join(".", originalProxyServer, Settings.domain);
				try
				{
					var uri1s = new UriBuilder
					{
						Scheme = useProxyServerHttps ? Uri.UriSchemeHttps : Uri.UriSchemeHttp,
						Host = _host,
						Path = "1s/"
					};
					_url1s = uri1s.Uri.ToString();
				}
				catch (Exception tex)
				{
					Logger.WriteEx(new DetailedException($"Не удалось из конфигурационного файла сформировать проверочный URL для сервера {_host}", tex));
				}

				//Logger.WriteEx(new DetailedException($"{DateTime.Now} Оригинальный proxy1s: " + _url1s, null)); //!!!!!!!
				webRequest = TestRequest(_url1s);
				//ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | (SecurityProtocolType)768 | (SecurityProtocolType)3072 | (SecurityProtocolType)12288;
				var responseString = "";
				try
				{
					var webResponse = (HttpWebResponse)webRequest.GetResponse();
					responseString = new StreamReader(webResponse.GetResponseStream()).ReadToEnd();
				}
				catch (Exception ex0)
				{
					throw new LogicalException($"Невозможно выполнить запрос к приложению \"Менеджер com-соединений\" адрес которого сформировн из конфигурационого файла, недоступен адрес [{_url1s}]",
									ex0.Message,
									System.Reflection.Assembly.GetExecutingAssembly().GetName(),
									Priority.ExternalError);
				}
				if (responseString != "OK")
					throw new Exception($"Приложение \"Менеджер com-соединений, адрес которого - [{_url1s}], сформировн из конфигурационого файла, вернуло неправильный ответ:  {responseString}");
			}
			finally
			{
				if (webRequest != null)
				{
					webRequest.Abort();
					webRequest = null;
				}
			}

			return _url1s;
		}

		void ProcessRequest2Proxy1s(XmlDocument request, XmlDocument response, string server, string database, string ver1s)
		{
			StringWriter w = new StringWriter();
			int tOut = 1000 * 60 * 15; // 15 минут
			var conf_time = System.Configuration.ConfigurationManager.AppSettings["RequestTimeOutMinutes"];
			if (!string.IsNullOrEmpty(conf_time))
				tOut = 1000 * 60 * int.Parse(conf_time);

			DateTime timer = DateTime.Now;

			var _url1s = GetProxyUrl(server);

			string url = string.Format("{0}{1}/{2}/{3}/go.ashx", _url1s, ver1s, server, database);

			HttpWebRequest rq = (HttpWebRequest)System.Net.HttpWebRequest.Create(url);
			rq.Credentials = CredentialCache.DefaultCredentials;
			rq.Method = "POST";
			rq.Timeout = tOut;
			rq.ReadWriteTimeout = tOut;

			using (System.IO.Stream stream = rq.GetRequestStream())
			{
				request.Save(stream);

				w.WriteLine("HTTP запрос:");
				request.Save(w);
				w.Write("\n\n");
			}

			try
			{
				using (System.IO.Stream stream = rq.GetResponse().GetResponseStream())
				{
					response.Load(stream);
				}
			}
			catch (System.Net.WebException ex)
			{
				if (ex == null)
					throw new Log.DetailedException("Пустая ошибка!!", null, w.ToString());
				//--------------------------------------------------------
				if (ex.Response == null)
					throw new Log.DetailedException(
					    ex.Message + " --> Пустой ex.Response; Начало выполнения:" +
					    timer.ToString("dd.MM.yyyy HH:mm:ss") + " -> Возникла ошибка:" +
					    DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), null, w.ToString());

				//--------------------------------------------------------
				string s = string.Format("{0} вернул ошибку (status: {1})", url,
				    ((System.Net.HttpWebResponse)ex.Response).StatusCode);
				using (System.IO.Stream stream = ex.Response.GetResponseStream())
				{
					using (System.IO.StreamReader reader = new System.IO.StreamReader(stream))
					{
						string txt = reader.ReadToEnd();

						w.WriteLine("HTTP ответ:");
						w.Write(txt);
						w.Write("\n\n");

						w.WriteLine("Время выполнения HTTP-запроса (MSK):");
						w.Write(timer.ToString("dd.MM.yyyy HH:mm:ss") + " - " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
						w.Write("\n\n");

						System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(txt,
						    "<title>(.+)</title>",
						    System.Text.RegularExpressions.RegexOptions.Singleline |
						    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

						
						if (m.Success)
							throw new Log.DetailedException(s + ": " + m.Groups[1].Value, null, w.ToString());
					}
				}

				//--------------------------------------------------------
				throw new Log.DetailedException(s, null, w.ToString());

			}
			catch (Exception ex)
			{
				throw new Log.DetailedException(ex.Message, ex);
			}
			finally
			{
				if (rq != null)
				{
					rq.Abort();
					rq = null;
				}

				ClearValidatedItems();
			}
		}

		public void writeLog(string process, string objID, string buhID)
		{
			writeLog(process, objID, buhID, "");
		}

		public void writeLog(string process, string objID, string buhID, string text)
		{
			return;
			/*
			if (System.Web.HttpContext.Current ==null || System.Web.HttpContext.Current.Request.QueryString["trace"]==null) return;

			SqlConnection c = new SqlConnection(trace_connection);
			SqlCommand cmd= c.CreateCommand();
			cmd.CommandText = string.Format(@"INSERT Table1(IDBase, data, object, name, process, rarkod, err)VALUES('{2}', getutcdate(), 'TRACE', 'ОУ', '{0}', '{1}', '{3}')", process, objID, buhID, text);
			try
			{
				cmd.Connection.Open();
				cmd.ExecuteNonQuery();
			}
			catch(Exception ex)
			{
			}
			finally
			{
				if (c.State == ConnectionState.Open) c.Close();
			}
			*/
		}


		public void ProcessRequest(XmlDocument request, XmlDocument response, string server, string database)
		{
			ProcessRequest(request, response, server, database, verBuh1S);

		}

		public void ProcessRequest(XmlDocument request, XmlDocument response, string server, string database, string ver1s)
		{
			ProcessRequest2Proxy1s(request, response, server, database, ver1s);
		}


		public void CheckResponse(XmlDocument request, XmlDocument response, string server, string database)
		{
			ClearValidatedItems();

			XmlElement res = (XmlElement)response.SelectSingleNode("Response/Result");
			if (res == null)
				throw new Exception("Result element not found.");
			var statusError = res.GetAttribute("status");
			if (!"0".Equals(statusError))
			{
				var sendMail = !"12".Equals(statusError);
				throw new Log.DetailedException(res.GetAttribute("error"), null,
				    response.OuterXml + " сервер=" + server + " База=" + database + " Пользователь=" +
				    System.Security.Principal.WindowsIdentity.GetCurrent().Name + " Request=" + request.OuterXml, sendMail);
			}
		}


		public XmlDocument GetMainBaseRequest(XmlDocument rq)
		{
			XmlDocument rq0 = new XmlDocument();
			rq0.AppendChild(rq0.CreateElement("Request"));
			rq0.DocumentElement.SetAttribute("cmd", "SYNC");
			//rq0.DocumentElement.SetAttribute("mainBase","0");
			rq0.DocumentElement.SetAttribute("mainBase", "1");

			//В главную базу переносятся только элементы справочников
			foreach (XmlElement el in rq.SelectNodes("Request/Справочник"))
				rq0.DocumentElement.AppendChild(rq0.ImportNode(el, true));

			return rq0;
		}
		public void AppendAllMissingElements(XmlDocument request)
		{
			XmlNodeList list = null;

			bool b = true;
			while (b)
			{
				b = false;
				list = request.SelectNodes("//@uri");
				foreach (XmlAttribute uriAtr in list)
				{
					XmlNodeList xnl = request.SelectNodes("//@base[.='" + uriAtr.Value + "']");
					if (xnl.Count == 0)
					{

						AppendElement(request, new RSUri(uriAtr.Value), uriAtr.OwnerElement);

						b = true;
					}
				}
			}
		}


		private void SortXMLElements(ref XmlDocument rq)
		{

			XmlNode xn = rq.SelectSingleNode("Request/Справочник[@имя='ДоговорыКонтрагентов' or @имя='ДоговорыВзаиморасчетов']");
			if (xn != null)
				rq.DocumentElement.InsertAfter(xn, rq.DocumentElement.LastChild); //переносим договора в самый низ

			XmlNodeList xnl = rq.SelectNodes("Request/Справочник/Реквизит[@uri]");
			int cnt = xnl.Count;
			if (rq.SelectNodes("Request/Справочник").Count == 2 && cnt == 1)
			{
				if (xnl[0].Equals(rq.DocumentElement.FirstChild))
					rq.DocumentElement.InsertAfter(rq.DocumentElement.FirstChild, rq.DocumentElement.LastChild); //переносим все справочники у которых есть ссылка на подчиненный объект в конец
			}
			else
				foreach (XmlNode xa in xnl)
				{
					if (xa.ParentNode.SelectSingleNode("Реквизит[@имя='Рар_КодСправочникаОУ' and @значение<0]") != null)
					{
						XmlNode prnt = xa.ParentNode.SelectSingleNode("Реквизит[@имя='Родитель' and @значение<0 and @uri]");
						XmlNode cNode = xa.ParentNode;
						while (prnt != null)
						{

							XmlNode pNode = xa.OwnerDocument.SelectSingleNode("Request/Справочник/Реквизит[@имя='Рар_КодСправочникаОУ' and @значение='" + prnt.Attributes["значение"].Value + "']");
							if (pNode != null)
							{
								rq.DocumentElement.InsertBefore(pNode.ParentNode, cNode);
								prnt = pNode.ParentNode.SelectSingleNode("Реквизит[@имя='Родитель' and @значение<0 and @uri]");
								cNode = pNode.ParentNode;
							}


						}
						continue; // исключение для папок елементов в древовидной структуре (папки - елементы с отрицательным значением)
					}
					rq.DocumentElement.InsertBefore(xa.ParentNode, rq.DocumentElement.LastChild); //переносим все справочники у которых есть ссылка на подчиненный объект в конец
				}


			xnl = rq.SelectNodes("Request/Справочник[@имя='Контрагенты']"); // переносим контрагентов в самый верх
			if (xnl != null)
				foreach (XmlNode xx in xnl)
					rq.DocumentElement.InsertBefore(xx, rq.DocumentElement.FirstChild);

			xnl = rq.SelectNodes("Request/Справочник[@имя='ЕдиницыИзмерения']"); // переносим в низ
			if (xnl != null)
			{

				//foreach(XmlNode xx in xnl)
				int nCount = xnl.Count;
				for (int i = 0; i < nCount; i++)
				{
					XmlNode lc = rq.DocumentElement.LastChild;
					rq.DocumentElement.InsertBefore(xnl[i], lc);
				}
			}
			//


		}


		public void AppendElement(XmlDocument request, RSUri uri)
		{
			AppendElement(request, uri, null);
		}


		public void AppendElement(XmlDocument request, RSUri uri, XmlElement xn)
		{
			XmlElement el = null;


			switch (uri.Type)
			{
				case "ХозОперация":
					SchemeProcessor p = new SchemeProcessor();
					//p.Process(request.DocumentElement,GetResource("PokupkaNefti.xml"),uri.BuhID, new string[]{uri.ID.ToString()});
					p.Process(request.DocumentElement, Kesco.Lib.Web.DataObjectModel.Env.Buh.GetXmlSchemaFromDB(int.Parse(uri.Kind)), uri.BuhID, new string[] { uri.ID.ToString() });
					break;

				case "Документ":

					el = request.CreateElement("Документ");
					request.DocumentElement.InsertBefore(el, request.DocumentElement.FirstChild); //вставляем в начало документа


					el.SetAttribute("base", uri.Uri);
					el.SetAttribute("имя", uri.Kind);
					el.SetAttribute("Рар_КодДокументаОУ", uri.ID.ToString());
					FillElement_Документ(request.DocumentElement, uri);
					break;


				case "Справочник":
					el = request.CreateElement("Справочник");
					request.DocumentElement.AppendChild(el);
					request.DocumentElement.InsertBefore(el, request.DocumentElement.FirstChild); //вставляем в начало документа

					el.SetAttribute("base", uri.Uri);
					el.SetAttribute("имя", uri.Kind);
					el.SetAttribute("значение", uri._ID);
					el.SetAttribute("типЭлемента", "Элемент");
					el.SetAttribute("ключ", "Рар_КодСправочникаОУ");
					if (xn != null)
						el.SetAttribute("ключ", xn.GetAttribute("ключ"));

					switch (uri.Kind)
					{
						case "Валюты":
							FillElement_Справочник_Валюты(el, uri);
							break;
						case "КлассификаторСтранМира":
							FillElement_Справочник_КлассификаторСтранМира(el, uri);
							break;
						case "Номенклатура":
							FillElement_Справочник_Номенклатура(el, uri);
							break;
						case "КлассификаторЕдиницИзмерения":
							FillElement_Справочник_КлассификаторЕдиницИзмерения(el, uri);
							break;
						case "ЕдиницыИзмерения":
							FillElement_Справочник_ЕдиницыИзмерения(el, uri);
							break;
						case "НоменклатурныеГруппы":
							FillElement_Справочник_НоменклатурныеГруппы(el, uri);
							break;
						case "КодыПодакцизныхТоваров":
							FillElement_Справочник_КодыПодакцизныхТоваров(el, uri);
							break;
						case "СтавкиАкциза":
							FillElement_Справочник_СтавкиАкциза(el, uri);
							break;
						case "СтавкиНДС":
							FillElement_Справочник_СтавкиНДС(el, uri);
							break;
						case "ПодразделенияОрганизаций":
							FillElement_Справочник_ПодразделенияОрганизаций(el, uri);
							break;
						case "НомераГТД":
							FillElement_Справочник_НомераГТД(el, uri);
							break;


						case "Организации":
							FillElement_Справочник_Организации(el, uri);
							break;
						case "Контрагенты":
							FillElement_Справочник_Контрагенты(el, uri);
							break;
						case "Банки":
							FillElement_Справочник_Банки(el, uri);
							break;
						case "ПодразделенияКомпании":
							FillElement_Справочник_ПодразделенияКомпании(el, uri);
							break;

						case "Склады":
							FillElement_Справочник_Склады(el, uri);
							break;
						case "СкладыКомпании":
							FillElement_Справочник_СкладыКомпании(el, uri);
							break;
						case "БанковскиеСчета":
							FillElement_Справочник_БанковскиеСчета(el, uri);
							break;

						case "ФизическиеЛица":
							FillElement_Справочник_ФизическиеЛица(el, uri);
							break;
						case "Пользователи":
							FillElement_Справочник_Пользователи(el, uri);
							break;
						case "Сотрудники":
							FillElement_Справочник_Сотрудники(el, uri);
							break;
						case "Процессинги":
							FillElement_Справочник_Процессинги(el, uri);
							break;
						case "ОсновныеСредства":
							FillElement_Справочник_ОсновныеСредства(el, uri);
							break;

						case "СтатьиЗатрат":
							FillElement_Справочник_СтатьиЗатрат(el, uri);
							break;
						case "СтатьиДвиженияДенежныхСредств":
							FillElement_Справочник_СтатьиДвиженияДенежныхСредств(el, uri);
							break;

						case "ДоговорыВзаиморасчетов":
							FillElement_Справочник_ДоговорыВзаиморасчетов(el, uri);
							break;
						case "ДоговорыВзаиморасчетов_Счета":
							FillElement_Справочник_ДоговорыВзаиморасчетов_Счета(el, uri);
							break;

						case "ДоговорыКонтрагентов":
							FillElement_Справочник_ДоговорыКонтрагентов(el, uri);
							break;
						case "ДоговорыКонтрагентов_Счета":
							FillElement_Справочник_ДоговорыКонтрагентов_Счета(el, uri);
							break;
						case "ДоговорыКонтрагентов_Приложения":
							FillElement_Справочник_ДоговорыКонтрагентов_Приложения(el, uri);
							break;

						case RSUri._ОтправкаВагонов:
							FillElement_Справочник_ОтправкаВагонов(el, uri);
							break;
						case RSUri._ОтправкаВагоновУчастки:
							FillElement_Справочник_ОтправкаВагоновУчастки(el, uri);
							break;

							//default:
							//	if (uri.Kind.Length>0)
							//		throw new Exception("Проверьте правильность написания имени справочника -->" + uri.Kind);
							//	break;

					}
					break;
				default:
					if (uri.Type.Length > 0)
						throw new Exception("Проверьте правильность написания типа объекта 1С -->" + uri.Type);
					break;
			}
		}


		public XmlDocument GetDocXml(RSUri uri, XmlDocument extParameters)
		{

			DataSet dsOUData = new DataSet();
			string _outerString = "";

			readOUStruct(uri, ref dsOUData);


			V2.PersonBuh buhMain = new V2.PersonBuh("0", PersonBuh.TypeConfiguration.Бухгалтерия);
			V2.PersonBuh buhTarget = new V2.PersonBuh(uri.BuhID.ToString(), PersonBuh.TypeConfiguration.Бухгалтерия);

			XmlDocument rq = new XmlDocument(); //request
							    //XmlDocument rs = new XmlDocument(); //response;


			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "SYNC");


			//создаем и загружаем в запрос элемент справочника или документ
			read1SStruct(rq, uri, extParameters, ref dsOUData);

			//moderateData(ref rq);
			//naboryData(ref rq);
			setIDInTablePart(ref rq);
			//рекурсивно загружаем в запрос все недостающие элементы
			AppendAllMissingElements(rq);

			_outerString = rq.OuterXml;


			XmlNodeList list;

			list = rq.SelectNodes("Request/Справочник");
			if (list.Count != 0)
			{
				XmlDocument rqСправочник = new XmlDocument(); //request
				XmlDocument rsСправочник = new XmlDocument(); //response;


				rqСправочник.AppendChild(rqСправочник.CreateElement("Request"));
				rqСправочник.DocumentElement.SetAttribute("cmd", "SYNC");
				foreach (XmlNode xn in list)
				{
					//XmlNodeList xnl =xn.SelectNodes("Реквизит");

					//if (xnl.Count>0)
					rqСправочник.DocumentElement.AppendChild(rqСправочник.ImportNode(xn, true));
					//if (xn.Attributes["имя"].Value != "ДоговорыКонтрагентов")
					//	rqСправочник.DocumentElement.InsertBefore(rqСправочник.DocumentElement.LastChild,rqСправочник.DocumentElement.FirstChild);
				}
				SortXMLElements(ref rqСправочник);
				_outerString += rqСправочник.OuterXml;

				if (!uri.food)
				{
					rqСправочник.DocumentElement.SetAttribute("mainBase", "1");
					try
					{
						ProcessRequest(rqСправочник, rsСправочник, buhMain._1sServer, buhMain._1sDataBase);
						CheckResponse(rqСправочник, rsСправочник, buhMain._1sServer, buhMain._1sDataBase);
					}
					catch (Exception ex)
					{
						XmlDocument dd = new XmlDocument();
						dd.LoadXml("<XMLKI>" + _outerString + "</XMLKI>");
						dd.DocumentElement.SetAttribute("err", ex.Message);
						return dd;
					}
					//guid из ответа консолидирующей базы устанавливаем в запрос к указанной
					SetGuids(rqСправочник, rsСправочник);

					_outerString += rqСправочник.OuterXml;
				}
			}

			list = rq.SelectNodes("Request/Документ");
			if (list.Count != 0)
			{
				XmlDocument rqДокумент = new XmlDocument(); //request

				rqДокумент.AppendChild(rqДокумент.CreateElement("Request"));
				rqДокумент.DocumentElement.SetAttribute("cmd", "DOCUMENT");
				foreach (XmlNode xn in list)
					rqДокумент.DocumentElement.AppendChild(rqДокумент.ImportNode(xn, true));

				_outerString += rqДокумент.OuterXml;
			}

			XmlDocument d1 = new XmlDocument();
			d1.LoadXml("<XMLKI>" + _outerString + "</XMLKI>");
			//d1.LoadXml(_outerString);

			return d1;
		}

		public XmlDocument GetXml(RSUri uri)
		{
			XmlDocument doc = new XmlDocument();
			//doc.AppendChild(doc.CreateElement("Root"));

			doc.AppendChild(doc.CreateElement("Request"));
			doc.DocumentElement.SetAttribute("cmd", "SYNC");


			AppendElement(doc, uri);

			return doc;
		}
		public XmlDocument GetXmlFull(RSUri uri)
		{
			XmlDocument doc = new XmlDocument();
			//doc.AppendChild(doc.CreateElement("Root"));

			V2.PersonBuh buhTarget = new PersonBuh(uri.BuhID.ToString(), uri.food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);

			try
			{
				bool b = buhTarget.Is1CBuh;
			}
			catch
			{
				throw new Exception("Недоступны базы данных 1С.");
			}


			if (buhTarget.Unavailable)
				throw new Exception("Недоступны базы данных 1С.");

			doc.AppendChild(doc.CreateElement("Request"));
			doc.DocumentElement.SetAttribute("cmd", "SYNC");

			AppendElement(doc, uri);
			AppendAllMissingElements(doc);

			return doc;
		}


		public string getREALName(string URName)
		{
			string _ret = URName;
			switch (URName)
			{
				case "СкладыКомпании":
					_ret = "Склады";
					break;
			}
			return _ret;
		}

		public XmlDocument GetMainFromUR(XmlDocument rq)
		{
			XmlDocument rq0 = new XmlDocument();
			rq0.AppendChild(rq0.CreateElement("Request"));
			rq0.DocumentElement.SetAttribute("cmd", "SYNC");
			//rq0.DocumentElement.SetAttribute("mainBase","0");
			rq0.DocumentElement.SetAttribute("mainBase", "1");

			//В главную базу переносятся только элементы справочников
			foreach (XmlElement el in rq.SelectNodes("Request/Справочник"))
			{
				RSUri ur = new RSUri(el.GetAttribute("base"));
				ur.Kind = getREALName(ur.Kind);
				AppendElement(rq0, ur, rq0.DocumentElement);
			}


			return rq0;
		}


		public void Sync(RSUri uri)
		{
			if (uri.BuhID == -1)
				throw new Log.DetailedException("Укажите id бухгалтерии или используйте другой метод", null, "");

			V2.PersonBuh buhTarget = new PersonBuh(uri.BuhID.ToString(), uri.food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);

			if (!buhTarget.Is1CBuh)
				throw new Exception("Недоступны базы данных 1С.");

			if (buhTarget.Unavailable)
				throw new Exception("Недоступны базы данных 1С.");

			Sync(uri, (uri.food ? buhTarget._ServerFood : buhTarget._1sServer), (uri.food ? buhTarget._DataBaseFood : buhTarget._1sDataBase));
		}

		public void Sync(RSUri uri, string targetServer, string targetDBase)
		{
			StringCollection colType = new StringCollection();
			colType.Add("справочник");
			colType.Add("spravochnik");

			ClearValidatedItems();

			if (colType.Contains(uri.Type.ToLower()) && PersonBuh.ExistsBuhByName(targetDBase) && lastVersionItem(uri.BuhID, uri.Kind, uri._ID, uri.food))
				return;
						
			V2.PersonBuh buhMain = new PersonBuh("0",  uri.food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);
			XmlDocument rq0;                                        //request to main base;

			XmlDocument rq = new XmlDocument(); //request
			XmlDocument rs = new XmlDocument(); //response;

			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "SYNC");

			//создаем и загружаем в запрос элемент справочника или документ
			AppendElement(rq, uri);
			
			//рекурсивно загружаем в запрос все недостающие элементы
			AppendAllMissingElements(rq);

			if (!uri.food)
			{
				rq.DocumentElement.SetAttribute("mainBase", "1");

				//запрос к консолидирующей базе
				rq0 = GetMainBaseRequest(rq);
				ProcessRequest(rq0, rs, buhMain._1sServer, buhMain._1sDataBase);
				CheckResponse(rq0, rs, buhMain._1sServer, buhMain._1sDataBase);
				//guid из ответа консолидирующей базы устанавливаем в запрос к указанной
				SetGuids(rq, rs);

				//запрос к указанной базе
				rq.DocumentElement.SetAttribute("mainBase", "0");
				ProcessRequest(rq, rs, targetServer, targetDBase);
			}
			else
				ProcessRequest(rq, rs, targetServer, targetDBase, verBuh1S);

			CheckResponse(rq, rs, targetServer, targetDBase);

			//Сохраняем бухпараметры по договорам
			XmlNode dxn = rq.SelectSingleNode("Request/Справочник[@имя='ДоговорыКонтрагентов' or @имя='ДоговорыВзаиморасчетов']");
			if (dxn != null)
				saveDogovorParameters((XmlElement)dxn);


			//Добавляем ресурс в организацию
			XmlNodeList x = rq.SelectNodes("Request/Справочник[@имя='Номенклатура']");
			if (x.Count > 0)
				appendResourceToPerson(x, uri.BuhID.ToString());

		}

		public void Sync(int buhID, XmlDocument extData, bool food)
		{
			V2.PersonBuh buhMain = new PersonBuh("0",food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);
			V2.PersonBuh buhTarget = new PersonBuh(buhID.ToString(),food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);

			try
			{
				bool b = buhTarget.Is1CBuh || buhMain.Is1CBuh;
			}
			catch
			{
				throw new Exception("Недоступны базы данных 1С.");
			}


			if (buhMain.Unavailable || buhTarget.Unavailable)
				throw new Exception("Недоступны базы данных 1С.");

			XmlDocument rq0;                                        //request to main base;
			XmlDocument rq = new XmlDocument(); //request
			XmlDocument rs = new XmlDocument(); //response;

			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "SYNC");
			rq.DocumentElement.SetAttribute("mainBase", "0");

			//rqСправочник.DocumentElement.AppendChild(rqСправочник.ImportNode(xn,true));
			rq.DocumentElement.AppendChild(rq.ImportNode(extData.DocumentElement, true));


			//создаем и загружаем в запрос элемент справочника или документ
			//AppendElement(rq,uri);

			//рекурсивно загружаем в запрос все недостающие элементы
			AppendAllMissingElements(rq);

			//запрос к консолидирующей базе
			if (!food)
			{
				rq0 = GetMainBaseRequest(rq);
				ProcessRequest(rq0, rs, buhMain._1sServer, buhMain._1sDataBase);
				CheckResponse(rq0, rs, buhMain._1sServer, buhMain._1sDataBase);
				if (buhTarget.ID == buhMain.ID)
					return;
				//guid из ответа консолидирующей базы устанавливаем в запрос к указанной
				SetGuids(rq, rs);
				//запрос к указанной базе
				ProcessRequest(rq, rs, buhTarget._1sServer, buhTarget._1sDataBase);
				CheckResponse(rq, rs, buhTarget._1sServer, buhTarget._1sDataBase);
			}
			else
			{
				ProcessRequest(rq, rs, buhTarget._ServerFood, buhTarget._DataBaseFood, verBuh1S);
				CheckResponse(rq, rs, buhTarget._ServerFood, buhTarget._DataBaseFood);
			}
		}


		public void Sync_Справочник_Валюты(int buhID, int id)
		{
			Sync_Справочник_Валюты(buhID, id, false);
		}
		public void Sync_Справочник_Валюты(int buhID, int id, bool food)
		{
			Sync(new RSUri(buhID, "Справочник", "Валюты", id, food));
		}
		public void Sync_Справочник_Номенклатура(int buhID, int id)
		{
			Sync_Справочник_Номенклатура(buhID, id, false);
		}
		public void Sync_Справочник_Номенклатура(int buhID, int id, bool food)
		{
			Sync(new RSUri(buhID, "Справочник", "Номенклатура", id, food));
		}

		public void Sync_Справочник_КлассификаторЕдиницИзмерения(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "КлассификаторЕдиницИзмерения", id));
		}
		public void Sync_Справочник_НоменклатурныеГруппы(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "НоменклатурныеГруппы", id));
		}
		public void Sync_Справочник_КодыПодакцизныхТоваров(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "Рар_КодыПодакцизныхТоваров", id));
		}
		public void Sync_Справочник_СтавкиАкциза(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "СтавкиАкциза", id));
		}
		public void Sync_Справочник_Организации(int buhID, int id)
		{
			throw new Exception("Справочник 'Организации' не синхронизируется");
			//Sync(new RSUri(buhID,"Справочник","Организации",id));
		}
		public void Sync_Справочник_Контрагенты(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "Контрагенты", id));
		}

		public void Sync_Справочник_Контрагенты(int buhID, int id, bool food)
		{
			Sync(new RSUri(buhID, "Справочник", "Контрагенты", id, food));
		}
		public void Sync_Справочник_Банки(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "Банки", id));
		}
		public void Sync_Справочник_Склады(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "Склады", id));
		}
		public void Sync_Справочник_СкладыКомпании(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "СкладыКомпании", id, true));
		}
		public void Sync_Справочник_БанковскиеСчета(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "БанковскиеСчета", id));
		}
		public void Sync_Справочник_КлассификаторСтранМира(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "КлассификаторСтранМира", id));
		}
		public void Sync_Справочник_ОсновныеСредства(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "ОсновныеСредства", id));
		}
		public void Sync_Справочник_ФизическиеЛица(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "ФизическиеЛица", id));
		}
		public void Sync_Справочник_Пользователи(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "Пользователи", id));
		}
		public void Sync_Справочник_Сотрудники(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "Сотрудники", id, true));
		}
		public void Sync_Справочник_СтатьиЗатрат(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "СтатьиЗатрат", id));
		}
		public void Sync_Справочник_СтатьиДвиженияДенежныхСредств(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "СтатьиДвиженияДенежныхСредств", id));
		}
		public void Sync_Справочник_ДоговорыКонтрагентов(int buhID, int personID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "ДоговорыКонтрагентов", personID.ToString(), id));
		}

		public void Sync_Справочник_ДоговорыВзаиморасчетов(int buhID, int personID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "ДоговорыВзаиморасчетов", personID.ToString(), id, true));
		}

		public void Sync_Справочник_Процессинги(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "Процессинги", id));
		}

		public void Sync_Справочник_ПодразделенияКомпании(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "ПодразделенияКомпании", id, true));
		}

		public void Sync_Справочник_СтавкиНДС(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "СтавкиНДС", id, true));
		}

		public void Sync_Справочник_ЕдиницыИзмерения(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", "ЕдиницыИзмерения", id, true));
		}


		public void Sync_Справочник_ОтправкаВагонов(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", RSUri._ОтправкаВагонов, id));
		}

		public void Sync_Справочник_ОтправкаВагоновУчастки(int buhID, int id)
		{
			Sync(new RSUri(buhID, "Справочник", RSUri._ОтправкаВагоновУчастки, id));
		}


		

		public void Sync_InfoBaseUsers(string _1sDB, string _1sServer, string _1sDBServer)
		{
			var ntName = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToLower();
			//if (!ntName.Equals(Settings.powerUser.ToLower()))
			//	throw new Exception("Нет прав для синхронизации пользователей!!");

			XmlDocument rq = new XmlDocument(); //request
			XmlDocument rs = new XmlDocument(); //response;

			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "SYNCLOGINS");
			rq.DocumentElement.SetAttribute("server", _1sDBServer);

			ProcessRequest(rq, rs, _1sServer, _1sDB);
			CheckResponse(rq, rs, _1sServer, _1sDB);

		}

		public void Receivables(int buhID, string iCatalog, string dSource, string debetaccs, string excludePersons)
		{
			if (!System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToLower().Equals(Settings.powerUser.ToLower()))
				throw new Exception("Нет прав для получения данных дебиторской задолженности");

			XmlDocument rq = new XmlDocument(); //request
			XmlDocument rs = new XmlDocument(); //response;

			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "RECEIVABLES");
			rq.DocumentElement.SetAttribute("icatalog", iCatalog);
			rq.DocumentElement.SetAttribute("dsource", dSource);
			rq.DocumentElement.SetAttribute("debetacc", debetaccs);
			rq.DocumentElement.SetAttribute("excludepersons", excludePersons);

			V2.PersonBuh buh = new PersonBuh(buhID.ToString(), PersonBuh.TypeConfiguration.Бухгалтерия);

			if (buh.Unavailable)
				throw new LogicalException(string.Format("Ошибка создания объекта бухгалтерии {0}", buhID), "Вызов метода _1sModule.Receivables", System.Reflection.Assembly.GetExecutingAssembly().GetName());

			var buh_Server = buh._1sServer;
			var buh_DataBase = buh._1sDataBase;

			ProcessRequest(rq, rs, buh_Server, buh_DataBase);
			CheckResponse(rq, rs, buh_Server, buh_DataBase);
		}

		public void Trace(string dbase, string typeConf, string server, string dbServer)
		{
			//Проверка прав
			if (!System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToLower().Equals(Settings.powerUser.ToLower()))
				throw new Exception("Нет прав строить view'шки");

			XmlDocument rq = new XmlDocument(); //request
			XmlDocument rs = new XmlDocument(); //response;

			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "TRACE");			
			rq.DocumentElement.SetAttribute("server", dbServer);
			rq.DocumentElement.SetAttribute("typeConf", typeConf);

			ProcessRequest(rq, rs, server, dbase);
			CheckResponse(rq, rs, server, dbase);
		}


		public void Replicate(int buhID, string mode, string path)
		{

			XmlDocument rq = new XmlDocument(); //request
			XmlDocument rs = new XmlDocument(); //response;

			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "REPLICATE");
			rq.DocumentElement.SetAttribute("mode", mode);
			if (path.Length != 0)
				rq.DocumentElement.SetAttribute("path", path);

			//V2.Context myContext = new V2.Context();
			V2.PersonBuh buh = new PersonBuh(buhID.ToString(), PersonBuh.TypeConfiguration.Бухгалтерия);

			ProcessRequest(rq, rs, buh._1sServer, buh._1sDataBase);
			CheckResponse(rq, rs, buh._1sServer, buh._1sDataBase);
		}

		public void RestartIIS()
		{
		}


		public void DeleteDirectoryElement(int buhID, string kind, int oldKey, int newKey)
		{
			DeleteDirectoryElement(buhID, kind, oldKey, newKey, "", false);
		}

		public void DeleteDirectoryElement(int buhID, string kind, int oldKey, int newKey, string contragetID, bool food)
		{
			//Проверка прав
			//if(!System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToLower().Equals(
			//	Settings.powerUser.ToLower()))
			//	throw new Exception("Нет прав удалять элемены справочников");

			//V2.Context myContext = new V2.Context();

			V2.PersonBuh buhMain = new PersonBuh("0",food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);
			V2.PersonBuh buhTarget = new PersonBuh(buhID.ToString(),food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);

			XmlElement el;
			XmlDocument rq = new XmlDocument(); //request
			XmlDocument rs = new XmlDocument(); //response;

			rq.AppendChild(rq.CreateElement("Request"));
			rq.DocumentElement.SetAttribute("cmd", "SYNC");

			//добавляем элемент с пометкой на удаление
			el = rq.CreateElement("Справочник");
			el.SetAttribute("cmd", "SetDeleteMark");
			el.SetAttribute("имя", kind);
			el.SetAttribute("ключ", "Рар_КодСправочникаОУ");
			el.SetAttribute("значение", oldKey.ToString());
			if (contragetID.Length > 0)
				el.SetAttribute("поВладельцу", contragetID);
			el.SetAttribute("base", new RSUri(buhID, "Справочник", kind, oldKey).Uri);
			rq.DocumentElement.AppendChild(el);

			if (!food)
			{
				if (newKey > 0)
				{
					//создаем и загружаем в запрос начальный элемент
					el = rq.CreateElement("Справочник");
					rq.DocumentElement.InsertBefore(el, rq.DocumentElement.FirstChild); //вставляем в начало документа

					el.SetAttribute("имя", "_ОбъектыИзОУ");

					AddProperty(el, "СтарыйОбъект", new RSUri(buhID, "Справочник", kind, oldKey));
					AddProperty(el, "НовыйОбъект", new RSUri(buhID, "Справочник", kind, newKey));


					//рекурсивно загружаем в запрос все недостающие элементы
					AppendAllMissingElements(rq);


					//запрос к консолидирующей базе
					rq.DocumentElement.SetAttribute("mainBase", "1");
					ProcessRequest(rq, rs, buhMain._1sServer, buhMain._1sDataBase);
					CheckResponse(rq, rs, buhMain._1sServer, buhMain._1sDataBase);

					//guid из ответа консолидирующей базы устанавливаем в запрос к указанной
					SetGuids(rq, rs);
				}
			}

			//запрос к указанной базе
			rq.DocumentElement.SetAttribute("mainBase", "0");
			ProcessRequest(rq, rs, food ? buhTarget._ServerFood : buhTarget._Server, food ? buhTarget._DataBaseFood : buhTarget._DataBase);
			CheckResponse(rq, rs, food ? buhTarget._ServerFood : buhTarget._Server, food ? buhTarget._DataBaseFood : buhTarget._DataBase);
		}

		public void DeleteDocumentElement(int buhID, string kind, int oldKey, int newKey)
		{
			DeleteDocumentElement(buhID, kind, oldKey, newKey, false);
		}

		public void DeleteDocumentElement(int buhID, string kind, int oldKey, int newKey, bool food)
		{
			int n = 0;
			V2.PersonBuh buhTarget = null;
			XmlDocument rq;
			XmlDocument rs;
			if (food)
			{
				rq = new XmlDocument(); //request
				rs = new XmlDocument(); //response;
				buhTarget = new PersonBuh(buhID.ToString(),food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);

				rq.AppendChild(rq.CreateElement("Request"));
				rq.DocumentElement.SetAttribute("cmd", "SYNC");

				//добавляем элемент с пометкой на удаление
				addDelDocEl(ref rq, new RSUri(buhTarget.ID, "Документ", kind, oldKey, true));


				//throw new Exception(rq.InnerXml);
				//rq.DocumentElement.SetAttribute("mainBase","0");
				//w.Write("\n\n"+rq.OuterXml);
				ProcessRequest(rq, rs, buhTarget._ServerFood, buhTarget._DataBaseFood);
				CheckResponse(rq, rs, buhTarget._ServerFood, buhTarget._DataBaseFood);
				return;
			}

			DataTable dt = new DataTable();
			Env.Buh.Find("EXEC sp_1s_СписокЭкспортированДокумент @КодДокумента=" + oldKey.ToString() + ",@КодБухгалтерии=" + buhID, dt);

			foreach (DataRow dr in dt.Rows)
			{
				if ((int)dr["cnt"] == 0 || (buhID != 0 && buhID != (int)dr["КодБухгалтерии"]) || (kind != "" && kind != (string)dr["Вид"]))
					continue;
				rq = new XmlDocument(); //request
				rs = new XmlDocument(); //response;
				buhTarget = new PersonBuh(dr["КодБухгалтерии"].ToString(),food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);

				rq.AppendChild(rq.CreateElement("Request"));
				rq.DocumentElement.SetAttribute("cmd", "SYNC");

				//добавляем элемент с пометкой на удаление
				addDelDocEl(ref rq, new RSUri(buhTarget.ID, "Документ", (string)dr["Вид"], oldKey));

				if (newKey > 0)
				{
					DataTable dt1 = new DataTable();
					Env.Buh.Find("EXEC sp_1s_СписокЭкспортированДокумент @КодДокумента=" + newKey.ToString() + ",@КодБухгалтерии=" + buhID, dt1);

					if (dt1.Rows.Count == 0 || dt1.Select("Вид='" + (string)dr["Вид"] + "' AND cnt=1").Length == 0)
						throw new Exception("Невозможно заменить '" + (string)dr["Вид"] + "' #" + oldKey.ToString() + " на " + (string)dr["Вид"] + " с #" + newKey.ToString() + " (документ #" + newKey.ToString() + " непроведён в базу 1С бухгалтерии " + (string)dr["Бухгалтерия"] + ")");
					//создаем и загружаем в запрос начальный элемент
					XmlElement el;
					el = rq.CreateElement("Документ");
					rq.DocumentElement.InsertBefore(el, rq.DocumentElement.FirstChild); //вставляем в начало документа

					el.SetAttribute("имя", "_ОбъектыИзОУ");

					AddProperty(el, "СтарыйОбъект", new RSUri(buhTarget.ID, "Документ", (string)dr["Вид"], oldKey));
					AddProperty(el, "НовыйОбъект", new RSUri(buhTarget.ID, "Документ", (string)dr["Вид"], newKey));
				}

				rq.DocumentElement.SetAttribute("mainBase", "0");
				//w.Write("\n\n"+rq.OuterXml);
				ProcessRequest(rq, rs, buhTarget._1sServer, buhTarget._1sDataBase);
				CheckResponse(rq, rs, buhTarget._1sServer, buhTarget._1sDataBase);
				n++;
			}

			if (n == 0)
				throw new Kesco.Lib.Log.DetailedException("Документы в бухгалтерии(ях) не найдены.", null, false);
		}


		private void addDelDocEl(ref XmlDocument rq, RSUri uri)
		{
			XmlElement el;
			rq.DocumentElement.AppendChild(el = rq.CreateElement("Документ"));
			el.SetAttribute("cmd", "SetDeleteMark");
			el.SetAttribute("имя", uri.Kind);
			el.SetAttribute("ключ", "Рар_КодДокументаОУ");
			el.SetAttribute("значение", uri.ID.ToString());
			el.SetAttribute("base", uri.Uri);
		}


		void FillElement_Справочник_Валюты(XmlElement el, RSUri uri)
		{
			V2.Resources.Currency cur = new V2.Resources.Currency(uri.ID.ToString());
			if (cur._ID == "-1")
			{
				el.SetAttribute("значение", "-1");
				el.SetAttribute("ключ", "Код");
				el.SetAttribute("типЭлемента", "Элемент");
				AddProperty(el, "Код", "-1");
				AddProperty(el, "Рар_КодСправочникаОУ", cur._ID);
				AddProperty(el, "Наименование", "УЕ");
				AddProperty(el, "НаименованиеПолное", "УЕ");
				AddProperty(el, "Рар_Изменено", "Дата", "20000101000000");
				return;
			}

			try
			{
				if (cur.Unavailable || cur.CurrencyUnavailable)
					throw new Kesco.Lib.Log.DetailedException("Валюта с кодом " + cur._ID + " не найдена", null, false);
				Kesco.Lib.Web.DataObjectModel.Env.Resources.ПроверкаВозможностиЭкспортаРесурсаВ1S(uri.ID, uri.BuhID);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.Ресурсы, uri.ID, Buh.Справочники1С.Валюты, uri.BuhID))
					return;
				el.SetAttribute("error", ex.Message);
				return;
			}

			el.SetAttribute("значение", cur._Okdg);
			el.SetAttribute("ключ", "Код");
			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Код", cur._Okdg);
			AddProperty(el, "Рар_КодСправочникаОУ", cur._ID);
			AddProperty(el, "Наименование", cur._Oklt);
			AddProperty(el, "НаименованиеПолное", cur._Name);
			AddProperty(el, "ПараметрыПрописиНаРусском",
				string.Format("{0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}", new object[]
				{
					cur._Senior1,cur._Senior2,cur._Senior5,cur.Male?"м":"ж",
					cur._Junior1,cur._Junior2,cur._Junior5,"ж",	//возможно надо добавить поле в таблицу
					cur._UnitScale
				})
				);      //end of AddProperty

			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(cur._Edited).ToString("yyyyMMddHHmmss"));
		}

		void FillElement_Справочник_Номенклатура(XmlElement el, RSUri uri)
		{
			V2.Resources.Resource rc = new V2.Resources.Resource(Math.Abs(uri.ID).ToString());
			try
			{
				if (rc.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Не найдена номенклатура с кодом" + rc._ID, null, false);
				Kesco.Lib.Web.DataObjectModel.Env.Resources.ПроверкаВозможностиЭкспортаРесурсаВ1S(Math.Abs(uri.ID), uri.BuhID);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.Ресурсы, uri.ID, Buh.Справочники1С.Номенклатура, uri.BuhID))
					return;
				el.SetAttribute("error", ex.Message);
				return;
			}

			//корневая услуга
			V2.Resources.Resource услуга = new V2.Resources.Resource("3");
			//корневой штраф
			V2.Resources.Resource штраф = new V2.Resources.Resource("6");


			if (uri.ID < 0) //(rc.Row.R-rc.Row.L >1) кто это сюда добавил?
			{
				el.SetAttribute("типЭлемента", "Группа");

				AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
				AddProperty(el, "Наименование", rc._Name);

				if (rc.Parent != null)
					AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "Номенклатура", -rc.Parent.ID, uri.food));
				else
					AddProperty(el, "Родитель");
			}
			else
			{
				el.SetAttribute("типЭлемента", "Элемент");
				AddProperty(el, "Рар_КодСправочникаОУ", rc.ID);
				AddProperty(el, "Наименование", rc._Name);
				AddProperty(el, "НаименованиеПолное", rc._Name);
				AddProperty(el, "IT_НаименованиеЛат", rc._NameLat);

				//В общем наши константы - для услуг код
				//								 00005, для всего остального код 00020.
				//Тип кода Строка

				StringCollection col = new StringCollection();
				rc.GetAllParent(col);

				if (uri.food)
				{
					string НоменклатурныеГруппы = rc.GetResourceTypeByCategory("3");

					if (НоменклатурныеГруппы.Length > 0)
						AddProperty(el, "НоменклатурнаяГруппа", "Справочник", "НоменклатурныеГруппы", НоменклатурныеГруппы, "Код");


					string ТипНоменклатуры = rc.GetResourceTypeByCategory("2");

					if (ТипНоменклатуры.Length == 0)
						ТипНоменклатуры = "00013";

					AddProperty(el, "ТипНоменклатуры", "Справочник", "ТипыНоменклатуры", ТипНоменклатуры, "Код");

				}

				if (!uri.food)
				{

					AddProperty(el, "Услуга", (rc.L >= услуга.L && rc.R <= услуга.R) || (rc.L >= штраф.L && rc.R <= штраф.R));

					string AktsizGroup = rc.GetResourceTypeByCategory("1");
					if (AktsizGroup.Length == 0)
					{
						AddProperty(el, "СтавкаАкциза", "Справочник", "СтавкиАкциза", "1", "Код");      //ставка акциза с кодом 1, но такой нет
						AddProperty(el, "КодПодакцизногоТовара");
					}
					else
					{
						AddProperty(el, "СтавкаАкциза", new RSUri(uri.BuhID, "Справочник", "СтавкиАкциза", int.Parse(AktsizGroup), uri.food));
						AddProperty(el, "КодПодакцизногоТовара", new RSUri(uri.BuhID, "Справочник", "КодыПодакцизныхТоваров", int.Parse(AktsizGroup), uri.food));
					}
				}

				if (rc._Parent.Length > 0)
					AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "Номенклатура", -rc.Parent.ID, uri.food));
				else
					AddProperty(el, "Родитель");

				if (rc.Unit != null)
					AddProperty(el, "БазоваяЕдиницаИзмерения", new RSUri(uri.BuhID, "Справочник", "КлассификаторЕдиницИзмерения", rc.Unit.ID, uri.food));
				else
					AddProperty(el, "БазоваяЕдиницаИзмерения");
			}
			if (rc._Edited.Length > 0)
				AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(rc._Edited).ToString("yyyyMMddHHmmss"));
		}

		void FillElement_Справочник_КлассификаторЕдиницИзмерения(XmlElement el, RSUri uri)
		{
			V2.Resources.Unit unit = new V2.Resources.Unit(uri.ID.ToString());
			try
			{
				if (unit.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Не найдена единица измерения", null, false);
				Kesco.Lib.Web.DataObjectModel.Env.Resources.ПроверкаВозможностиЭкспортаЕдиницыИзмеренияВ1S(uri.ID, uri.BuhID);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.ЕдиницыИзмерения, uri.ID, Buh.Справочники1С.КлассификаторЕдиницИзмерения, uri.BuhID))
					return;
				el.SetAttribute("error", ex.Message);
				return;
			}

			//V2.Context myContext = new V2.Context();

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Код", unit.ID.ToString().PadLeft(3, '0'));
			AddProperty(el, "Рар_КодСправочникаОУ", unit.ID);
			AddProperty(el, "Наименование", unit.SymbolRus);
			AddProperty(el, "НаименованиеПолное", unit.Name);
			AddProperty(el, "Рар_Изменено", "Дата", "20010101000000");
		}

		void FillElement_Справочник_ЕдиницыИзмерения(XmlElement el, RSUri uri)
		{
			//V2.Context myContext = new V2.Context();
			el.SetAttribute("типЭлемента", "Элемент");
			if (uri.ID > 0)
			{
				V2.Resources.Resource.RcExUnit u = new V2.Resources.Resource.RcExUnit(uri._ID);
				//V2.Resources.Unit unit = new V2.Resources.Unit(uri.ID.ToString());
				if (u.Unavailable)
				{
					el.SetAttribute("error", "Единица (" + uri.ID + ") не найдена");
					return;
				}
				AddProperty(el, "Наименование", u.Unit._Name);

				if (u._Resource.Length > 0)
				{
					AddProperty(el, "Владелец", new RSUri(uri.BuhID, "Справочник", "Номенклатура", u.Resource.ID, true));
					AddProperty(el, "ЕдиницаПоКлассификатору", new RSUri(uri.BuhID, "Справочник", "КлассификаторЕдиницИзмерения", u.Resource.Unit.ID, true));
					AddProperty(el, "Коэффициент", "Число", (u._Coef.Length > 0 ? u._Coef : "неопределено"));
					AddProperty(el, "Вес", "Число", (u._WeightGross.Length > 0 ? u._WeightGross : "неопределено"));
				}

				//AddProperty(el,"Рар_КодСправочникаОУ",u.ID);
				AddProperty(el, "Рар_КодСправочникаОУ", u._Resource + ":" + u._ID + ":" + u._Coef);
				el.SetAttribute("поВладельцу", u._Resource);
				el.Attributes["значение"].Value = u._Resource + ":" + u._ID + ":" + u._Coef;
			}
			else
			{
				V2.Resources.Unit unit = new V2.Resources.Unit(Math.Abs(uri.ID).ToString());
				if (unit.Unavailable)
				{
					el.SetAttribute("error", "Единица (" + uri.ID + ") не найдена");
					return;
				}


				AddProperty(el, "Наименование", unit._Name);


				string koef = "1";
				if (uri.Par1.Length > 0)
				{
					koef = uri.Par1.Split(':')[1];
					AddProperty(el, "Владелец", new RSUri(uri.BuhID, "Справочник", "Номенклатура", int.Parse(uri.Par1.Split(':')[0]), true));
					AddProperty(el, "ЕдиницаПоКлассификатору", new RSUri(uri.BuhID, "Справочник", "КлассификаторЕдиницИзмерения", Math.Abs(uri.ID), true));
					AddProperty(el, "Коэффициент", "Число", koef);
					AddProperty(el, "Вес", "Число", "0");
				}
				AddProperty(el, "Рар_КодСправочникаОУ", "-" + uri.Par1.Split(':')[0] + ":" + unit._ID + ":" + koef);
				el.Attributes["значение"].Value = "-" + uri.Par1.Split(':')[0] + ":" + unit._ID + ":" + koef;
				el.SetAttribute("поВладельцу", uri.Par1.Split(':')[0]);
			}
			AddProperty(el, "Рар_Изменено", "Дата", "20010101000000");
		}

		void FillElement_Справочник_КодыПодакцизныхТоваров(XmlElement el, RSUri uri)
		{
			V2.Resources.AktsizGroup ag = new V2.Resources.AktsizGroup(uri.ID.ToString());
			try
			{
				if (ag.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Не найден " + uri._ID, null, false);
				Kesco.Lib.Web.DataObjectModel.Env.Resources.ПроверкаВозможностиЭкспортаВидаПодакцизногоТовараВ1S(uri.ID, uri.BuhID);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.ВидыПодакцизныхТоваров, uri.ID, Buh.Справочники1С.КодыПодакцизныхТоваров, uri.BuhID))
					return;
				el.SetAttribute("error", "Ошибка при переносе Вид Подакцизного Товара (" + uri.ID + "): " + ex.Message);
				return;
			}

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Код", ag.ID);
			AddProperty(el, "Рар_КодСправочникаОУ", ag.ID);
			AddProperty(el, "Наименование", ag._Name);
		}

		void FillElement_Справочник_СтавкиАкциза(XmlElement el, RSUri uri)
		{
			V2.Resources.AktsizGroup ag = new V2.Resources.AktsizGroup(uri.ID.ToString());
			try
			{
				if (ag.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Не найден " + uri._ID, null, false);
				Kesco.Lib.Web.DataObjectModel.Env.Resources.ПроверкаВозможностиЭкспортаВидаПодакцизногоТовараВ1S(uri.ID, uri.BuhID);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.ВидыПодакцизныхТоваров, uri.ID, Buh.Справочники1С.СтавкиАкциза, uri.BuhID))
					return;
				el.SetAttribute("error", "Ошибка при переносе Вид Подакцизного Товара (" + uri.ID + "): " + ex.Message);
				return;
			}

			el.SetAttribute("типЭлемента", "Элемент");
			//Код автоинкремент
			AddProperty(el, "Рар_КодСправочникаОУ", ag.ID);
			AddProperty(el, "Наименование", ag._Name);

			//Сюда исчо регистр ставок акцизов
			XmlElement reg, row;
			XmlDocument doc = el.OwnerDocument;
			doc.DocumentElement.AppendChild(reg = doc.CreateElement("РегистрСведений"));
			el.OwnerDocument.DocumentElement.InsertAfter(reg, el);


			reg.SetAttribute("имя", "Рар_СтавкиАкциза");
			reg.SetAttribute("ключИзмерение", "СтавкаАкциза");

			reg.SetAttribute("тип", "Справочник");
			reg.SetAttribute("вид", "СтавкиАкциза");
			reg.SetAttribute("значение", uri.ID.ToString());
			reg.SetAttribute("ключ", "Рар_КодСправочникаОУ");

			V2.Resources.AktsizGroup.Rate[] rates = ag.Rates;
			foreach (V2.Resources.AktsizGroup.Rate rate in rates)
			{
				reg.AppendChild(row = el.OwnerDocument.CreateElement("Row"));
				AddProperty(row, "Период", rate.ValidFrom);
				AddProperty(row, "Ставка", rate.Value);
			}
		}


		void FillElement_Справочник_Организации(XmlElement el, RSUri uri)
		{
			throw new Exception("Справочник 'Организации' не синхронизируется");
		}


		void FillElement_Справочник_СтавкиНДС(XmlElement el, RSUri uri)
		{
			V2.StavkaNds s = new StavkaNds(uri._ID);
			if (s.Unavailable)
			{
				el.SetAttribute("error", "Ставка НДС (" + uri.ID + ") ненайдена");
				return;
			}

			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Ставка", s.ValueInPercent);
			AddProperty(el, "Наименование", s._Name);
			AddProperty(el, "Рар_Изменено", "Дата", "20000101000000");
		}

		void FillElement_Справочник_ПодразделенияКомпании(XmlElement el, RSUri uri)
		{

			V2.PersonSubDivision psd = new V2.PersonSubDivision(Math.Abs(uri.ID).ToString());

			if (psd.Unavailable)
			{
				el.SetAttribute("error", "Подразделение компании (" + uri.ID + ") ненайдено");
				return;
			}

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", psd.ID);
			AddProperty(el, "Наименование", psd._Name);

			AddProperty(el, "Организация", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
			AddProperty(el, "РежимПроведенияПоПартиям", new RSEnum("РежимыПроведенияПартий", "ПервичнымиДокументамиДопроведение"));
			AddProperty(el, "УстановкаЦенДокументамиПоступления", "Булево", "ЛОЖЬ");
			AddProperty(el, "ПереоценкаРозницаПоПриходу", "Булево", "ЛОЖЬ");
			AddProperty(el, "ПереоценкаРозницаПоРасходу", "Булево", "ЛОЖЬ");

			if (psd._Parent.Length > 0)
				AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "ПодразделенияКомпании", psd.Parent.ID, uri.food));
			else
				AddProperty(el, "Родитель");


			if (psd._Edited.Length > 0)
				AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(psd._Edited).ToString("yyyyMMddHHmmss"));
		}


		void FillElement_Справочник_ОтправкаВагоновУчастки(XmlElement el, RSUri uri)
		{
			DeliveryPosition dlPos = new DeliveryPosition(uri.ID.ToString());

			if (dlPos.Unavailable)
				throw new Kesco.Lib.Log.DetailedException("Участок отправка с кодом " + dlPos._ID + " не найден", null, false);

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", dlPos.ID);
			AddProperty(el, "Наименование", dlPos._NumDoc + " от " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dlPos._DateDep).ToString("dd.MM.yyyy"));
			AddProperty(el, "Владелец", new RSUri(uri.BuhID, "Справочник", RSUri._ОтправкаВагонов, int.Parse(dlPos._DeliveryId)));
			AddProperty(el, "НомерДокумента", dlPos._NumDoc);
			AddProperty(el, "НомерВагона", dlPos._NumVagon);
			AddProperty(el, "ДатаОтправления", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dlPos._DateDep).ToString("yyyyMMddHHmmss"));
			AddProperty(el, "Номенклатура", new RSUri(uri.BuhID, "Справочник", "Номенклатура", int.Parse(dlPos._Resource)));
			AddProperty(el, "Количество", "Число", (dlPos._Kolichestvo.Length > 0 ? dlPos._Kolichestvo : "неопределено"));
			AddProperty(el, "ЕдиницаИзмерения", new RSUri(uri.BuhID, "Справочник", "КлассификаторЕдиницИзмерения", int.Parse(dlPos._Unit)));
			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dlPos._Changed).ToString("yyyyMMddHHmmss"));



		}
		void FillElement_Справочник_ОтправкаВагонов(XmlElement el, RSUri uri)
		{
			Delivery dl = new Delivery(uri.ID.ToString());

			if (dl.Unavailable)
				throw new Kesco.Lib.Log.DetailedException("Отправка с кодом " + dl._ID + " не найдена", null, false);

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", dl.ID);
			AddProperty(el, "Наименование", dl._Delivery);
			AddProperty(el, "НомерВагона", dl._NumVagon);
			AddProperty(el, "ДатаОтправления", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dl._DateDep).ToString("yyyyMMddHHmmss"));
			AddProperty(el, "Номенклатура", new RSUri(uri.BuhID, "Справочник", "Номенклатура", int.Parse(dl._Resource)));
			AddProperty(el, "Количество", "Число", (dl._Kolichestvo.Length > 0 ? dl._Kolichestvo : "неопределено"));
			AddProperty(el, "ЕдиницаИзмерения", new RSUri(uri.BuhID, "Справочник", "КлассификаторЕдиницИзмерения", int.Parse(dl._Unit)));
			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dl._Changed).ToString("yyyyMMddHHmmss"));

			DeliveryPosition[] positions = dl.Positions;
			XmlDocument doc = el.OwnerDocument;

			XmlElement elPos = null;
			RSUri uriPos = null;

			XmlNode dxn = null;

			foreach (DeliveryPosition pos in positions)
			{
				dxn = doc.SelectSingleNode("Request/Справочник[@имя='" + RSUri._ОтправкаВагоновУчастки + "' and @значение='" + pos._ID + "']");
				if (dxn != null)
				{
					dxn = null;
					continue;
				}
				doc.DocumentElement.AppendChild(elPos = doc.CreateElement("Справочник"));
				el.OwnerDocument.DocumentElement.InsertAfter(elPos, el);
				uriPos = new RSUri(uri.BuhID, "Справочник", RSUri._ОтправкаВагоновУчастки, pos.ID);
				elPos.SetAttribute("base", uriPos.Uri);
				elPos.SetAttribute("имя", RSUri._ОтправкаВагоновУчастки);
				elPos.SetAttribute("значение", pos._ID);
				elPos.SetAttribute("типЭлемента", "Элемент");
				elPos.SetAttribute("ключ", "Рар_КодСправочникаОУ");
				FillElement_Справочник_ОтправкаВагоновУчастки(elPos, uriPos);

			}


			//			XmlElement reg,row;
			//			XmlDocument doc = el.OwnerDocument;
			//			doc.DocumentElement.AppendChild(reg=doc.CreateElement("РегистрСведений"));
			//			el.OwnerDocument.DocumentElement.InsertAfter(reg,el);
			//
			//
			//			reg.SetAttribute("имя","ОтправкаВагоновУчастки");
			//			reg.SetAttribute("ключИзмерение","Объект");
			//
			//			reg.SetAttribute("тип","Справочник");
			//			reg.SetAttribute("вид","ОтправкаВагонов");
			//			reg.SetAttribute("значение",uri.ID.ToString());
			//			reg.SetAttribute("ключ","Рар_КодСправочникаОУ");
			//
			//			DeliveryPosition[] positions = dl.Positions;
			//			foreach(DeliveryPosition pos in positions)
			//			{
			//				if (pos.Unavailable) continue;
			//				reg.AppendChild(row=el.OwnerDocument.CreateElement("Row"));
			//				AddProperty(row,"КодУчасткаОтправкиВагона", pos._ID);
			//				AddProperty(row,"НомерДокумента", pos._NumDoc);
			//				AddProperty(row,"ДатаОтправления", "Дата",  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(pos._DateDep).ToString("yyyyMMddHHmmss"));
			//			}

		}

		void FillElement_Справочник_Контрагенты(XmlElement el, RSUri uri)
		{
			V2.Person p = new V2.Person(uri.ID.ToString());
			V2.Person.Card card = p.GetCard(DateTime.Now);
			try
			{
				if (p.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Лицо с кодом " + p._ID + " не найдено", null, false);
				if (card == null)
					throw new Kesco.Lib.Log.DetailedException("По лицу " + p._Name + "[" + uri.ID + "] нет актуальных данных.", null, false);
				V2.Person.CheckAccess(uri.ID, uri.BuhID);
			}
			catch (Exception ex)
			{
				var checkexp = true;
				var context = System.Web.HttpContext.Current;
				if (context != null)
				{
					var request = System.Web.HttpContext.Current.Request;
					if (request != null && (request.QueryString["nocheck"] ?? "0") == "1")
						checkexp = false;
				}
				if (checkexp)
					Logger.WriteEx(ex);

				if (checkexp && CancelFill(el, Buh.СправочникиОУ.Лица, uri.ID, Buh.Справочники1С.Контрагенты, uri.BuhID))
					return;
				el.SetAttribute("error", "Ошибка экспорта контрагента (" + uri.ID + "): " + ex.Message);
				return;
			}

			string fullName;
			string address;
			string addressF;
			string addressFChangeDate = "";
			string kpp = "";

			if (card is V2.Person.CardJ)
			{
				V2.Person.CardJ cardJ = (V2.Person.CardJ)card;

				fullName = (cardJ._NameRus == "") ? cardJ._NameLat : (cardJ._FullName.Length > 0 ? cardJ._FullName : cardJ._NameRus);

				kpp = cardJ._Kpp;
				address = (cardJ._Address == "") ? cardJ._AddressLat : cardJ._Address;
			}
			else
			{
				V2.Person.CardN cardN = (V2.Person.CardN)card;

				fullName = cardN.NameRus.Length > 0 ? cardN.NameRus : cardN.NameLat;
				kpp = cardN._Kpp;
				address = (cardN._Address == "") ? cardN._AddressLat : cardN._Address;
			}

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Наименование", p._Name);
			AddProperty(el, "НаименованиеПолное", fullName);
			AddProperty(el, "ИНН", p._Inn);
			AddProperty(el, "КодПоОКПО", p._Okpo);
			AddProperty(el, "КПП", kpp);

			if (!uri.food)
			{
				if (card is V2.Person.CardJ)
					AddProperty(el, "ЮрФизЛицо", new RSEnum("ЮрФизЛицо", "ЮрЛицо"));
				else
					AddProperty(el, "ЮрФизЛицо", new RSEnum("ЮрФизЛицо", "ФизЛицо"));


				if (address != null)
				{
					//Добавляем данные в регистры сведений
					XmlElement reg, row;
					XmlDocument doc = el.OwnerDocument;
					doc.DocumentElement.AppendChild(reg = doc.CreateElement("РегистрСведений"));
					el.OwnerDocument.DocumentElement.InsertAfter(reg, el);


					reg.SetAttribute("имя", "КонтактнаяИнформация");
					reg.SetAttribute("ключИзмерение", "Объект");

					reg.SetAttribute("тип", "Справочник");
					reg.SetAttribute("вид", "Контрагенты");
					reg.SetAttribute("значение", uri.ID.ToString());
					reg.SetAttribute("ключ", "Рар_КодСправочникаОУ");


					reg.AppendChild(row = el.OwnerDocument.CreateElement("Row"));
					AddProperty(row, "Тип", new RSEnum("ТипыКонтактнойИнформации", "Адрес"));
					AddProperty(row, "Вид", "Справочник", "ВидыКонтактнойИнформации", "00010", "Код");

					AddProperty(row, "Представление", address);
				}

				addressF = p.GetContact_LastPostAdress(ref addressFChangeDate);

				XmlElement regK, rowK;
				XmlDocument docK = el.OwnerDocument;
				docK.DocumentElement.AppendChild(regK = docK.CreateElement("РегистрСведений"));
				el.OwnerDocument.DocumentElement.InsertAfter(regK, el);


				regK.SetAttribute("имя", "КонтактнаяИнформация");
				regK.SetAttribute("ключИзмерение", "Объект");

				regK.SetAttribute("тип", "Справочник");
				regK.SetAttribute("вид", "Контрагенты");
				regK.SetAttribute("значение", uri.ID.ToString());
				regK.SetAttribute("ключ", "Рар_КодСправочникаОУ");


				regK.AppendChild(rowK = el.OwnerDocument.CreateElement("Row"));
				AddProperty(rowK, "Тип", new RSEnum("ТипыКонтактнойИнформации", "Адрес"));
				AddProperty(rowK, "Вид", "Справочник", "ВидыКонтактнойИнформации", "00008", "Код");

				AddProperty(rowK, "Представление", (addressF.Length > 0) ? addressF : "");
			}

			object maxChange = Kesco.Lib.Web.ConvertExtention.Convert.GetMaxValue(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(p._Edited),
													 Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime((card._Edited.Length == 0) ? p._Edited : card._Edited),
													 Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime((addressFChangeDate.Length == 0) ? p._Edited : addressFChangeDate));
			AddProperty(el, "Рар_Изменено", "Дата", ((DateTime)maxChange).ToString("yyyyMMddHHmmss"));

		}

		void FillElement_Справочник_Банки(XmlElement el, RSUri uri)
		{
			V2.Person p = new V2.Person(uri.ID.ToString());
			V2.Person.Card card = p.GetCard(DateTime.Now);

			V2.Person.CardJ cardJ;

			try
			{
				if (p.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Лицо с кодом " + p._ID + " не найдено", null, false);
				if (p._Bik.Length == 0 && p._Swift.Length == 0)
					throw new Kesco.Lib.Log.DetailedException("Лицо с кодом " + p._ID + " не является банком.", null, false);
				if (card == null)
					throw new Kesco.Lib.Log.DetailedException("По лицу " + p._Name + "[" + uri.ID + "] нет актуальных данных.", null, false);
				if (card is V2.Person.CardN)
					throw new Kesco.Lib.Log.DetailedException("Для экспорта физ.лиц используйте FillElement_Справочник_[ФизическиеЛица][Контрагенты] ", null, false);
				cardJ = (V2.Person.CardJ)card;

				V2.Person.CheckAccess(uri.ID, uri.BuhID);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.Лица, uri.ID, Buh.Справочники1С.Банки, uri.BuhID))
					return;
				el.SetAttribute("error", "Ошибка экспорта банка (" + uri.ID + "): " + ex.Message);
				return;
			}

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Код", (p._Bik.Length == 0) ? p._Swift : p._Bik);

			AddProperty(el, "Наименование", cardJ._NameRus.Length == 0 ? cardJ._NameLat : cardJ._NameRus);
			AddProperty(el, "КоррСчет", p._Ks);
			AddProperty(el, "Адрес", ((cardJ._Address == "") ? cardJ._AddressLat : cardJ._Address));
			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(p._Edited) > Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(card._Edited) ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(p._Edited).ToString("yyyyMMddHHmmss") : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(card._Edited).ToString("yyyyMMddHHmmss"));
		}

		void FillElement_Справочник_ФизическиеЛица(XmlElement el, RSUri uri)
		{
			V2.Person p = new V2.Person(uri.ID.ToString());
			V2.Person.Card card = p.GetCard(DateTime.Now);
			V2.Person.CardN cardN;

			try
			{
				if (p.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Лицо с кодом " + p._ID + " не найдено", null, false);
				if (card == null)
					throw new Kesco.Lib.Log.DetailedException("По лицу " + p._Name + "[" + uri.ID + "] нет актуальных данных.", null, false);
				if (card is V2.Person.CardJ)
					throw new Exception("Для экспорта юр.лиц используйте FillElement_Справочник_[Организации][Контрагенты][Банки]");

				cardN = (V2.Person.CardN)card;

				V2.Person.CheckAccess(uri.ID, uri.BuhID);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.Лица, uri.ID, Buh.Справочники1С.ФизическиеЛица, uri.BuhID))
					return;
				el.SetAttribute("error", "Ошибка экспорта физ. лица (" + uri.ID + "): " + ex.Message);
				return;
			}

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Наименование", p._Name);
			AddProperty(el, "ИНН", p._Inn);
			AddProperty(el, "Пол", new RSEnum("ПолФизическихЛиц", cardN.Male ? "Мужской" : "Женский"));

			Kesco.Lib.Web.Corporate.Employee empl = p.Employee;

			XmlElement reg, row;
			XmlDocument doc = el.OwnerDocument;

			if (empl != null)
			{
				if (empl._PfrNum.Length > 0)
					AddProperty(el, "СтраховойНомерПФР", empl._PfrNum);
				if (empl._LoginFull.Length > 0)
				{
					doc.DocumentElement.AppendChild(reg = doc.CreateElement("СинхронизацияФизическихЛиц"));
					el.OwnerDocument.DocumentElement.InsertAfter(reg, el);

					reg.SetAttribute("КодОУ", uri.ID.ToString());
					reg.SetAttribute("Login", empl._LoginFull);
				}
			}
			if (p._BirthPlace.Length > 0)
				AddProperty(el, "МестоРождения", "1," + p._BirthPlace);
			if (p._From.Length > 0)
				AddProperty(el, "ДатаРождения", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(p._From));


			//Добавляем данные в регистры сведений

			doc.DocumentElement.AppendChild(reg = doc.CreateElement("РегистрСведений"));
			el.OwnerDocument.DocumentElement.InsertAfter(reg, el);


			reg.SetAttribute("имя", "ФИОФизЛиц");
			reg.SetAttribute("ключИзмерение", "ФизЛицо");

			reg.SetAttribute("тип", "Справочник");
			reg.SetAttribute("вид", "ФизическиеЛица");
			reg.SetAttribute("значение", uri.ID.ToString());
			reg.SetAttribute("ключ", "Рар_КодСправочникаОУ");

			string maxEditedCard = "";
			foreach (V2.Person.Card cr in p.Cards)
			{
				cardN = (V2.Person.CardN)cr;
				if (maxEditedCard.Length == 0 || Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(maxEditedCard) < Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(cr._Edited))
					maxEditedCard = cr._Edited;
				reg.AppendChild(row = el.OwnerDocument.CreateElement("Row"));

				AddProperty(row, "Период", cardN.From);
				AddProperty(row, "Фамилия", (cardN._Name1Rus.Length > 0) ? cardN._Name1Rus : cardN._Name1Lat);
				AddProperty(row, "Имя", (cardN._Name2Rus != "") ? cardN._Name2Rus : cardN._Name2Lat);
				AddProperty(row, "Отчество", (cardN._Name3Rus != "") ? cardN._Name3Rus : cardN._Name3Lat);
			}

			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(p._Edited) < Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(maxEditedCard) ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(maxEditedCard).ToString("yyyyMMddHHmmss") : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(p._Edited).ToString("yyyyMMddHHmmss"));
		}


		void FillElement_Справочник_Склады(XmlElement el, RSUri uri)
		{

			V2.Persons.Sklad2 s;
			try
			{
				V2.Persons.Sklad2.CheckAccess(uri.ID, uri.BuhID);
				s = new V2.Persons.Sklad2(uri.ID.ToString());
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.Склады, uri.ID, Buh.Справочники1С.Склады, uri.BuhID))
					return;
				el.SetAttribute("error", ex.Message);
				return;
			}

			if (uri.ID < -100)
			{
				V2.Persons.Place p = new V2.Persons.Place(Math.Abs(uri.ID).ToString());
				el.SetAttribute("типЭлемента", "Группа");

				AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
				AddProperty(el, "Наименование", p._Name);

				if (p._Parent.Length > 0)
					AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "Склады", -int.Parse(p._Parent)));
				else
					AddProperty(el, "Родитель");


				if (p._Edited.Length > 0)
					AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(p._Edited).ToString("yyyyMMddHHmmss"));
			}
			else
			{
				try
				{
					if (s._Resource.Length == 0)
						throw new Kesco.Lib.Log.DetailedException("Не указан ресурс склада", null, false);
					if (!s._Resource.Equals(V2.Resources.Resource._Producty) && !s.Resource.ChildOf(V2.Resources.Resource._Producty))
						throw new Kesco.Lib.Log.DetailedException("Данный склад не является продуктовым", null, false);
				}
				catch (Exception ex)
				{
					Kesco.Lib.Log.Logger.WriteEx(ex);

					el.SetAttribute("error", ex.Message);
					return;
				}

				if (s._Place.Length > 0)
					AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "Склады", -s.Place.ID));
				el.SetAttribute("типЭлемента", "Элемент");
				AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
				AddProperty(el, "Наименование", s.Name);
				AddProperty(el, "ВидСклада", new RSEnum("ВидыСкладов", "Оптовый"));
				if (s._Hranitel.Length == 0 && uri.ID < 0)
					AddProperty(el, "Хранитель", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
				else if (uri.BuhID == s.Hranitel.ID)
					AddProperty(el, "Хранитель", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
				else if (s.Hranitel._Type == "1")
					AddProperty(el, "Хранитель", new RSUri(uri.BuhID, "Справочник", "Контрагенты", s.Hranitel.ID));
				else
					AddProperty(el, "Хранитель", new RSUri(uri.BuhID, "Справочник", "ФизическиеЛица", s.Hranitel.ID));

				AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(s._Edited).ToString("yyyyMMddHHmmss"));
			}
		}

		void FillElement_Справочник_СкладыКомпании(XmlElement el, RSUri uri)
		{
			V2.Persons.Sklad2 s;
			try
			{
				s = new V2.Persons.Sklad2(uri.ID.ToString());
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.Склады, uri.ID, Buh.Справочники1С.СкладыКомпании, uri.BuhID))
					return;
				el.SetAttribute("error", ex.Message);
				return;
			}

			if (uri.ID < -100)
			{
				V2.Persons.Place p = new V2.Persons.Place(Math.Abs(uri.ID).ToString());
				el.SetAttribute("типЭлемента", "Группа");

				AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
				AddProperty(el, "Наименование", p._Name);

				if (p._Parent.Length > 0)
					AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "СкладыКомпании", -int.Parse(p._Parent), uri.food));
				else
					AddProperty(el, "Родитель");


				if (p._Edited.Length > 0)
					AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(p._Edited).ToString("yyyyMMddHHmmss"));
			}
			else
			{
				try
				{
					if (s._Resource.Length == 0)
						throw new Kesco.Lib.Log.DetailedException("Не указан ресурс склада", null, false);
					if (!s._Resource.Equals(V2.Resources.Resource._Producty) && !s.Resource.ChildOf(V2.Resources.Resource._Producty))
						throw new Kesco.Lib.Log.DetailedException("Данный склад не является продуктовым", null, false);
				}
				catch (Exception ex)
				{
					Kesco.Lib.Log.Logger.WriteEx(ex);

					el.SetAttribute("error", ex.Message);
					return;
				}
				AddProperty(el, "Организация", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
				if (s._PSD.Length > 0)
					AddProperty(el, "Подразделение", new RSUri(uri.BuhID, "Справочник", "ПодразделенияКомпании", s.PSD.ID, uri.food));
				else
					AddProperty(el, "Подразделение", "Справочник", "ПодразделенияКомпании", "00001", "Код");

				if (s._Place.Length > 0)
					AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "СкладыКомпании", -s.Place.ID, uri.food));
				el.SetAttribute("типЭлемента", "Элемент");
				AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
				AddProperty(el, "Наименование", s.Name);
				//AddProperty(el,"ВидСклада",new RSEnum("ВидыСкладов","Обычный"));

				AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(s._Edited).ToString("yyyyMMddHHmmss"));
			}
		}

		void FillElement_Справочник_БанковскиеСчета(XmlElement el, RSUri uri)
		{
			V2.Persons.Sklad2 s = new V2.Persons.Sklad2(uri.ID.ToString());
			try
			{
				if (s.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Склад с кодом " + s._ID + " не найден.", null, false);
				V2.Persons.Sklad2.CheckAccess(uri.ID, uri.BuhID);

				if (s._Resource.Length == 0)
					throw new Kesco.Lib.Log.DetailedException("Не указан ресурс склада", null, false);
				if (s._Type.Length == 0)
					throw new Kesco.Lib.Log.DetailedException("Не указан тип склада", null, false);
				if (!s.Resource.ChildOf(V2.Resources.Resource._Money))
					throw new Kesco.Lib.Log.DetailedException("Данный склад не является банковским счетом", null, false);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				if (CancelFill(el, Buh.СправочникиОУ.Склады, uri.ID, Buh.Справочники1С.БанковскиеСчета, uri.BuhID))
					return;
				el.SetAttribute("error", ex.Message);
				return;
			}

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Код", uri.ID);
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Наименование", s.Hranitel._Name + " " + s.Type._Name);
			if (s._Rasporyaditel.Length == 0 && uri.ID < 0)
				AddProperty(el, "Владелец", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
			else if (uri.BuhID == s.Rasporyaditel.ID)
				AddProperty(el, "Владелец", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
			else
				AddProperty(el, "Владелец", new RSUri(uri.BuhID, "Справочник", "Контрагенты", s.Rasporyaditel.ID));

			AddProperty(el, "Банк", new RSUri(uri.BuhID, "Справочник", "Банки", s.Hranitel.ID));
			AddProperty(el, "ВалютаДенежныхСредств", new RSUri(uri.BuhID, "Справочник", "Валюты", s.Resource.ID));
			AddProperty(el, "НомерСчета", s.Name);
			AddProperty(el, "ВидСчета", "Расчетный");

			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(s._Edited).ToString("yyyyMMddHHmmss"));
		}

		void FillElement_Справочник_КлассификаторСтранМира(XmlElement el, RSUri uri)
		{
			Area _area = new Area(uri.ID);
			if (_area.IsUnavailable)
			{
				Kesco.Lib.Log.Logger.WriteEx(new LogicalException("Территория не существует", "Территория с кодом " + Math.Abs(uri.ID) + " не существует", System.Reflection.Assembly.GetExecutingAssembly().GetName()));

				el.SetAttribute("error", "Данная территория с кодом " + Math.Abs(uri.ID) + " не существует");
				return;
			}
			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Код", _area.OKSM);
			AddProperty(el, "Наименование", _area.Name);

		}

		void FillElement_Справочник_ОсновныеСредства(XmlElement el, RSUri uri)
		{
			V2.Corporate.Equipment _spr = new V2.Corporate.Equipment(uri.ID.ToString());
			if (_spr.Unavailable)
			{
				Kesco.Lib.Log.Logger.WriteEx(new LogicalException("Оборудование не существует", "Оборудование с кодом " + Math.Abs(uri.ID) + " не существует", System.Reflection.Assembly.GetExecutingAssembly().GetName()));

				el.SetAttribute("error", "Оборудование с кодом " + Math.Abs(uri.ID) + " не существует");
				return;
			}
			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Наименование", _spr._TypeEquipment + ", " + _spr._ModelEquipment);
			AddProperty(el, "НаименованиеПолное", _spr._TypeEquipment + ", " + _spr._ModelEquipment);
			AddProperty(el, "ЗаводскойНомер", _spr._SN);

			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_spr._Edited).ToString("yyyyMMddHHmmss"));
		}

		void FillElement_Справочник_Пользователи(XmlElement el, RSUri uri)
		{
			//if (uri.food) return;
			Kesco.Lib.Web.Corporate.Employee empl = new Kesco.Lib.Web.Corporate.Employee(uri.ID.ToString());

			if (empl.Unavailable)
			{
				Kesco.Lib.Log.Logger.WriteEx(new LogicalException("Сотрудник недоступен", "Ошибка экспорта пользователя: сотрудник #" + uri.ID.ToString() + " недоступен", System.Reflection.Assembly.GetExecutingAssembly().GetName()));

				if (CancelFill(el, Buh.СправочникиОУ.Сотрудники, uri.ID, Buh.Справочники1С.Пользователи, uri.BuhID))
					return;
				el.SetAttribute("error", "Ошибка экспорта пользователя (" + uri.ID + "): сотрудник " + uri.ID.ToString() + " недоступен");
				return;
			}
			el.SetAttribute("типЭлемента", "Элемент");

			el.SetAttribute("ключ", "Рар_КодСправочникаОУ");

			el.SetAttribute("значение", uri._ID);

			AddProperty(el, "Код", empl._Name + " [" + empl._Login + "]"); //Рарус ресторан использует указанное имя для создания временных файлов, в которых не допускается обратный слеш. 
										       //AddProperty(el,"Код",(uri.food?uri._ID: empl._Name+" ["+empl._LoginFull+"]"));

			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Наименование", empl._NameFull);

			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(empl._Edited).ToString("yyyyMMddHHmmss"));
		}

		void FillElement_Справочник_Сотрудники(XmlElement el, RSUri uri)
		{
			Kesco.Lib.Web.Corporate.Employee empl = new Kesco.Lib.Web.Corporate.Employee(uri.ID.ToString());

			if (empl.Unavailable)
			{
				Kesco.Lib.Log.Logger.WriteEx(new LogicalException("Сотрудник недоступен", "Ошибка экспорта сотрудника: сотрудник #" + uri.ID.ToString() + " недоступен", System.Reflection.Assembly.GetExecutingAssembly().GetName()));

				el.SetAttribute("error", "Ошибка экспорта сотрудника (" + uri.ID + "): сотрудник " + uri.ID.ToString() + " недоступен");
				return;
			}

			el.SetAttribute("типЭлемента", "Элемент");
			el.SetAttribute("ключ", "Код");

			el.SetAttribute("значение", uri._ID);


			AddProperty(el, "Код", uri._ID);

			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Наименование", empl._NameFull);


			AddProperty(el, "Организация", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
			AddProperty(el, "Подразделение", "Справочник", "ПодразделенияКомпании", "00001", "Код");
			AddProperty(el, "Должность", "Справочник", "Должности", "00000001", "Код");

			AddProperty(el, "Рар_Изменено", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(empl._Edited).ToString("yyyyMMddHHmmss"));
		}


		void FillElement_Справочник_СтатьиЗатрат(XmlElement el, RSUri uri)
		{
			SqlDataReader r = null;
			SqlCommand cm = new SqlCommand();
			cm.CommandText = @"
SELECT * FROM СтатьиЗатрат s
			LEFT JOIN ВидыРасходовНУ v ON s.КодВидаРасходовНУ = v.КодВидаРасходовНУ
WHERE КодСтатьиЗатрат =@ID
SELECT * FROM СтатьиЗатрат s
			LEFT JOIN ВидыРасходовНУ v ON s.КодВидаРасходовНУ = v.КодВидаРасходовНУ
WHERE КодСтатьиЗатрат =55
";
			cm.Parameters.Add("@ID", Math.Abs(uri.ID));
			cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_person);
			try
			{
				cm.Connection.Open();
				r = cm.ExecuteReader();
				if (!r.Read())
				{
					Kesco.Lib.Log.Logger.WriteEx(new LogicalException("СтатьяЗатрат не существует", "СтатьяЗатрат с кодом " + Math.Abs(uri.ID) + " не существует", System.Reflection.Assembly.GetExecutingAssembly().GetName()));

					el.SetAttribute("error", "СтатьяЗатрат с кодом " + Math.Abs(uri.ID) + " не существует");
					return;
				}
				if (uri.ID < 0)
				{
					el.SetAttribute("типЭлемента", "Группа");

					AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
					AddProperty(el, "Наименование", (string)r["СтатьяЗатрат"]);

					if (r.IsDBNull(r.GetOrdinal("Parent")))
						AddProperty(el, "Родитель");
					else
						AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "СтатьиЗатрат", -(int)r["Parent"]));
				}
				else
				{
					el.SetAttribute("типЭлемента", "Элемент");

					AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
					AddProperty(el, "Наименование", (string)r["СтатьяЗатрат"]);
					//AddProperty(el,"Родитель",new RSUri(uri.BuhID,"Справочник","СтатьиЗатрат",-uri.ID));
					if (r["Parent"] != DBNull.Value)
						AddProperty(el, "Родитель", new RSUri(uri.BuhID, "Справочник", "СтатьиЗатрат", -(int)r["Parent"]));
					else
						AddProperty(el, "Родитель");
					if (r.IsDBNull(r.GetOrdinal("Название1С")))
						AddProperty(el, "ВидРасходовНУ");
					else
						AddProperty(el, "ВидРасходовНУ", new RSEnum("ВидыРасходовНУ", (string)r["Название1С"]));
					int L = (int)r["L"];
					int R = (int)r["R"];
					string envd = "РасходыОтносятсяКнеЕНВД";
					if (r.NextResult() && r.Read())
						if (L >= (int)r["L"] && R <= (int)r["R"])
							envd = "РасходыОтносятсяКЕНВД";

					AddProperty(el, "ОтнесениеРасходовКДеятельностиЕНВД", new RSEnum("ОтнесениеРасходовКДеятельностиЕНВД", envd));
				}

				AddProperty(el, "Рар_Изменено", "Дата", ((DateTime)r["Изменено"]).ToString("yyyyMMddHHmmss"));
			}
			finally
			{
				if (r != null)
					r.Close();
				cm.Connection.Close();
			}
		}


		void FillElement_Справочник_СтатьиДвиженияДенежныхСредств(XmlElement el, RSUri uri)
		{
			SqlDataReader r = null;
			SqlCommand cm = new SqlCommand();
			cm.CommandText = @"
SELECT * FROM СтатьиДвиженияДенежныхСредств s
LEFT JOIN ВидыДвиженийДенежныхСредств v
ON s.КодВидаДвиженияДенежныхСредств = v.КодВидаДвиженияДенежныхСредств
WHERE КодСтатьиДвиженияДенежныхСредств =@ID
";
			cm.Parameters.Add("@ID", uri.ID);
			cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_person);
			try
			{
				cm.Connection.Open();
				r = cm.ExecuteReader();
				if (!r.Read())
				{
					Kesco.Lib.Log.Logger.WriteEx(new LogicalException("СтатьяДвиженияДенежныхСредств не существует", "СтатьяДвиженияДенежныхСредств с кодом " + Math.Abs(uri.ID) + " не существует", System.Reflection.Assembly.GetExecutingAssembly().GetName()));

					el.SetAttribute("error", "СтатьяДвиженияДенежныхСредств с кодом " + Math.Abs(uri.ID) + " не существует");
					return;
				}
				el.SetAttribute("типЭлемента", "Элемент");
				AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
				AddProperty(el, "ВидДвиженияДенежныхСредств", new RSEnum("ВидыДвиженийДенежныхСредств", (string)r["Название1С"]));
				AddProperty(el, "Наименование", (string)r["СтатьяДвиженияДенежныхСредств"]);
				AddProperty(el, "Рар_Изменено", "Дата", ((DateTime)r["Изменено"]).ToString("yyyyMMddHHmmss"));
			}
			finally
			{
				if (r != null)
					r.Close();
				cm.Connection.Close();
			}
		}

		private bool existДоговор(string buhID, string dogID)
		{
			return existДоговор(buhID, dogID, false);
		}

		private bool existДоговор(string buhID, string dogID, bool food)
		{
			return existДоговор(buhID, dogID, food, null);
		}

		private bool existДоговор(string buhID, string dogID, bool food, string dt)
		{
			V2.PersonBuh buhTarget = new PersonBuh(buhID, food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);
			bool _ret = false;
			//SqlConnection conn_buh= new SqlConnection("data source="+buhTarget._1sServer+";initial catalog="+buhTarget._1sDataBase+";integrated security=SSPI;Current Language=Russian;");
			SqlConnection conn_buh = new SqlConnection(food ? buhTarget.DBServerFoodConnectionString : buhTarget.DBServerConnectionString);
			SqlCommand cm = new SqlCommand("SELECT 1 FROM [{0}].dbo.{1} WHERE Код=" + dogID + " {2}", conn_buh);
			cm.CommandText = string.Format(cm.CommandText, (food ? buhTarget._DataBaseFood : buhTarget._1sDataBase), (food ? "ДоговорыВзаиморасчетов" : "ДоговорыКонтрагентов"), (dt != null ? " AND FLOOR(CONVERT(float,Изменено)) = FLOOR(CONVERT(float,CONVERT(datetime,'" + dt + "')))" : ""));
			cm.Connection.Open();
			SqlDataReader dr = null;
			try
			{
				dr = cm.ExecuteReader();
				_ret = dr.HasRows;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				if (dr != null)
					dr.Close();
				cm.Connection.Close();
			}

			return _ret;
		}

		void appendResourceToPerson(XmlNodeList x, string person)
		{
			string sql = "";
			foreach (XmlNode n in x)
			{
				int r = int.Parse(n.SelectSingleNode("Реквизит[@имя='Рар_КодСправочникаОУ']").Attributes["значение"].Value);
				if (r < 0)
					continue;
				if (sql.Length == 0)
					sql = "DECLARE @tt int";
				sql += @"
					IF NOT EXISTS(SELECT * FROM РесурсыЛица WHERE КодЛица = {0} AND КодРесурса={1})
						BEGIN
							SELECT @tt = Точность FROM Ресурсы WHERE КодРесурса={1}
							INSERT РесурсыЛица(КодРесурса, КодЛица, Точность) VALUES ({1}, {0}, @tt)
						END
			";

				sql = string.Format(sql, person, r);

			}
			if (sql.Length == 0)
				return;

			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_resource);
			SqlCommand cm = cn.CreateCommand();
			cm.CommandText = sql;
			cn.Open();
			try
			{
				cm.ExecuteNonQuery();
			}
			finally
			{
				cn.Close();
			}
		}

		void saveDogovorParameters(XmlElement el)
		{
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);

			SqlCommand cm = new SqlCommand();
			string _value = "";
			bool food = false;
			V2.PersonBuh buh = null;
			XmlNode _node = null;

			try
			{
				cm.Connection = cn;
				cn.Open();

				cm.CommandText = @"
				DELETE FROM БухПараметрыДоговоров WHERE КодДокумента=@doc AND КодБухгалтерии=@buh AND КодЛицаКонтрагента=@person AND ТипБазы=@type
				INSERT БухПараметрыДоговоров(КодДокумента, КодБухгалтерии, КодЛицаКонтрагента, ТипБазы, ИмяБазы, ТипДоговора, КодВалютыОплаты, ВзаиморасчетыУЕ, ФормулаУЕ)
				VALUES(@doc, @buh, @person, @type, @DBase, @dogType, @valuta, @ue, @formula)";

				

				if (el.Attributes["имя"] != null)
				{
					_value = el.Attributes["имя"].Value;
					food = _value.Equals("ДоговорыВзаиморасчетов") ? true : false;
				}
				else
					throw new Exception("Не удалось получить аттрибут [имя]");

				if (el.Attributes["поОрганизации"] != null)
				{
					_value = el.Attributes["поОрганизации"].Value;
					buh = new PersonBuh(_value, food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);
					if (buh == null || buh.Unavailable)
						throw new Exception("Не удалось создать объект [PersonBuh]");
				}
				else
					throw new Exception("Не удалось получить аттрибут [поОрганизации]");

				_node = el.SelectSingleNode("Реквизит[@имя='Рар_КодСправочникаОУ']");
				if (_node != null)
				{
					if (_node.Attributes["значение"] != null)
					{
						_value = _node.Attributes["значение"].Value;
						cm.Parameters.AddWithValue("@doc", _value);
					}
					else
						throw new Exception("Не удалось получить аттрибут [Рар_КодСправочникаОУ.значение]");
				}
				else
					throw new Exception("Не удалось получить реквизит Рар_КодСправочникаОУ");

				cm.Parameters.AddWithValue("@buh", buh._ID);

				if (el.Attributes["поВладельцу"] != null)
				{
					_value = el.Attributes["поВладельцу"].Value;
					cm.Parameters.AddWithValue("@person", _value);
				}
				else
					throw new Exception("Не удалось получить аттрибут [поВладельцу]");

				cm.Parameters.AddWithValue("@type", food ? 1 : 0);
				cm.Parameters.AddWithValue("@DBase", food ? buh._DataBaseFood : buh._DataBase);


				_node = el.SelectSingleNode("Реквизит[@имя='ВалютаВзаиморасчетов']");
				if (_node != null)
				{
					if (_node.Attributes["значение"] != null)
					{
						_value = _node.Attributes["значение"].Value;
						cm.Parameters.AddWithValue("@valuta", _value);
					}
					else
						throw new Exception("Не удалось получить аттрибут [ВалютаВзаиморасчетов.значение]");
				}
				else
					throw new Exception("Не удалось получить реквизит [ВалютаВзаиморасчетов]");


				_node = el.SelectSingleNode("Реквизит[@имя='ВидДоговора']");
				if (_node != null)
				{
					if (_node.Attributes["значение"] != null)
					{
						_value = _node.Attributes["значение"].Value;
						cm.Parameters.AddWithValue("@dogtype", _value);
					}
					else
						throw new Exception("Не удалось получить аттрибут [ВидДоговора.значение]");
				}
				else
					throw new Exception("Не удалось получить реквизит [ВидДоговора]");


				cm.Parameters.AddWithValue("@ue", "0");
				_node = el.SelectSingleNode("Реквизит[@имя='РасчетыВУсловныхЕдиницах']");
				if (_node != null)
				{
					if (_node.Attributes["значение"] != null)
					{
						_value = _node.Attributes["значение"].Value;
						cm.Parameters["@ue"].Value = _value.Equals("False") ? "0" : "1";
					}
					else
						throw new Exception("Не удалось получить аттрибут [РасчетыВУсловныхЕдиницах.значение]");
				}


				cm.Parameters.AddWithValue("@formula", "");
				_node = el.SelectSingleNode("Реквизит[@имя='IT_ФормулаРасчетаУЕ']");
				if (_node != null)
				{
					if (_node.Attributes["значение"] != null)
					{
						_value = _node.Attributes["значение"].Value;
						cm.Parameters["@formula"].Value = _value;
					}
					else
						throw new Exception("Не удалось получить аттрибут [IT_ФормулаРасчетаУЕ.значение]");
				}

				cm.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException("Ошибка сохранения параметров договоров", ex, cm, el.InnerXml));
			}
			finally
			{
				cn.Close();
			}

		}

		void FillElement_Справочник_ДоговорыВзаиморасчетов(XmlElement el, RSUri uri)
		{

			FillElement_Справочник_ДоговорыКонтрагентов(el, uri);

		}

		void FillElement_Справочник_ДоговорыКонтрагентов(XmlElement el, RSUri uri)
		{		

			V2.PersonBuh buhTarget = new PersonBuh(uri.BuhID.ToString(), uri.food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);
			if (!buhTarget.Is1CBuh && !buhTarget.Has1CFoodBuh)
				throw new Kesco.Lib.Log.DetailedException("Выгрузка в 1С не возможна!", null, false);
			//-------------------------------------------
			V2.Docs.Dogovora.Dogovor doc = new V2.Docs.Dogovora.Dogovor(uri.ID.ToString());

			if (uri.food)
			{
				AddProperty(el, "ДатаНачала", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._Date).ToString("yyyyMMddHHmmss"));

				//				if(s._PSD.Length>0)
				//					AddProperty(el,"Подразделение", new RSUri(uri.BuhID,"Справочник","ПодразделенияКомпании",s.PSD.ID,uri.food));
				//				else
				AddProperty(el, "Подразделение", "Справочник", "ПодразделенияКомпании", "00001", "Код");
				AddProperty(el, "ВидОплаты", new RSEnum("ВидыОплаты", "ПроизвольнаяОплата"));
				AddProperty(el, "СпособЗакрытияСделок", new RSEnum("СпособЗакрытияСделок", "ПоРасчетнымДокументам"));
			}

			el.SetAttribute("имя", (uri.food ? "ДоговорыВзаиморасчетов" : "ДоговорыКонтрагентов"));

			el.SetAttribute("поОрганизации", uri.BuhID.ToString());
			el.SetAttribute("типЭлемента", "Элемент");
			//Код автоинкремент
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Организация", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
			if (!uri.food)
			{
				AddProperty(el, "ВедениеВзаиморасчетов", new RSEnum("ВедениеВзаиморасчетовПоДоговорам", "ПоДоговоруВЦелом")); //!!!
				AddProperty(el, "ТипЦен", "Справочник", "ТипыЦенНоменклатуры", "000000001", "Код"); //?
			}
			AddProperty(el, "РасчетыВУсловныхЕдиницах", doc.UE);

			AddProperty(el, "IT_ФормулаРасчетаУЕ", doc._Formula);

			if (doc.Unavailable)
				throw new Kesco.Lib.Log.DetailedException("Договор с кодом " + Math.Abs(uri.ID) + " не существует или не имеет параметров", null, false);
			else if (doc.DataUnavailable)
			{
				if (!existДоговор(uri.BuhID.ToString(), uri._ID, uri.food))
					throw new Kesco.Lib.Log.DetailedException("Договор №" + uri._ID + " не найден в бухгалтерии " + buhTarget.Name, null, false);
			}
			else
			{
				if (doc._Person1 != uri.BuhID.ToString() && doc._Person2 != uri.BuhID.ToString() && doc._Person3 != uri.BuhID.ToString() && doc._Person4 != uri.BuhID.ToString() && doc._Person5 != uri.BuhID.ToString() && doc._Person6 != uri.BuhID.ToString())
					throw new Kesco.Lib.Log.DetailedException("Ни по одному из лиц в договоре не ведется бухгалтерский учет!", null, false);
				if (doc._Resource2.Length == 0)
					throw new Kesco.Lib.Log.DetailedException("Не указана валюта в договоре. Выгрузка в 1С не возможна!" + doc._ID, null, false);

				bool Person1IsBuh = doc._Person1.Equals(uri.BuhID.ToString());
				string KontragentID = Person1IsBuh ? doc._Person2 : doc._Person1;

				el.SetAttribute("поВладельцу", KontragentID);

				string VidDogovora = ""; //Споставщиком, Спокупателем, Прочее


				if (!uri.food)
				{
					if (doc._Type.Equals("2307") || doc._Type.Equals("2301")) //агентирования, комиссии
						VidDogovora = Person1IsBuh ? "СКомиссионером" : "СКомитентом";
					else if (doc._Type.Equals("2312") || doc._Type.Equals("2313") || doc._Type.Equals("2340") || doc._Type.Equals("2342") || doc._Type.Equals("2341") || doc._Type.Equals("2344"))
						VidDogovora = "Прочее";
					else
						VidDogovora = Person1IsBuh ? "СПокупателем" : "СПоставщиком";

					AddProperty(el, "ВидДоговора", new RSEnum("ВидыДоговоровКонтрагентов", VidDogovora)); //Споставщиком, Спокупателем, Прочее
				}
				else
				{
					if (doc._Type.Equals("2307") || doc._Type.Equals("2301")) //агентирования, комиссии
						VidDogovora = "Комиссия";
					else if (doc._Type.Equals("2312") || doc._Type.Equals("2313") || doc._Type.Equals("2340") || doc._Type.Equals("2342") || doc._Type.Equals("2341") || doc._Type.Equals("2344"))
						VidDogovora = "Прочее";
					else
						VidDogovora = Person1IsBuh ? "Продажа" : "Покупка";

					AddProperty(el, "ВидДоговора", new RSEnum("ВидыДоговоров", VidDogovora)); //Споставщиком, Спокупателем, Прочее
				}
				AddProperty(el, "Владелец", new RSUri(uri.BuhID, "Справочник", "Контрагенты", int.Parse(KontragentID), uri.food));  //uri.Par1 - ID контрагента для договора
				if (!doc.UE)
					AddProperty(el, "ВалютаВзаиморасчетов", new RSUri(uri.BuhID, "Справочник", "Валюты", int.Parse(doc._Resource2), uri.food)); //!!!
				else
					AddProperty(el, "ВалютаВзаиморасчетов", new RSUri(uri.BuhID, "Справочник", "Валюты", int.Parse("-1"), uri.food)); //!!!
			}

			AddProperty(el, "Наименование", doc.FullName);
			AddProperty(el, "Комментарий", doc.Description);
			AddProperty(el, "Рар_Изменено", "Дата", doc._DataEdited.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._Edited) < Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._DataEdited) ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._DataEdited).ToString("yyyyMMddHHmmss") : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._Edited).ToString("yyyyMMddHHmmss"));
		}


		void FillElement_Справочник_ДоговорыКонтрагентов_Приложения(XmlElement el, RSUri uri)
		{
			
			V2.PersonBuh buhTarget = new PersonBuh(uri.BuhID.ToString(), uri.food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);
			if (!buhTarget.Is1CBuh)
				throw new Exception("Выгрузка в 1С не возможна!");
			//-------------------------------------------
			V2.Docs.Dogovora.Prilozhenie doc = new V2.Docs.Dogovora.Prilozhenie(uri.ID.ToString());

			el.SetAttribute("имя", "ДоговорыКонтрагентов");
			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "ТипЦен", "Справочник", "ТипыЦенНоменклатуры", "000000001", "Код"); //?
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Организация", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
			AddProperty(el, "ВедениеВзаиморасчетов", new RSEnum("ВедениеВзаиморасчетовПоДоговорам", "ПоДоговоруВЦелом")); //!!!

			AddProperty(el, "РасчетыВУсловныхЕдиницах", doc.UE);
			AddProperty(el, "IT_ФормулаРасчетаУЕ", doc._Formula);

			if (doc.Unavailable)
				throw new Kesco.Lib.Log.DetailedException("Договор приложение с кодом " + Math.Abs(uri.ID) + " не существует или не имеет параметров", null, false);
			else if (doc.DataUnavailable)
			{
				if (!existДоговор(uri.BuhID.ToString(), uri._ID))
					throw new Kesco.Lib.Log.DetailedException("Договор приложение №" + uri._ID + " не найден в бухгалтерии " + buhTarget.Name, null, false);
			}
			else
			{

				if (doc._Person1 != uri.BuhID.ToString() && doc._Person2 != uri.BuhID.ToString() && doc._Person3 != uri.BuhID.ToString() && doc._Person4 != uri.BuhID.ToString() && doc._Person5 != uri.BuhID.ToString() && doc._Person6 != uri.BuhID.ToString())
					throw new Kesco.Lib.Log.DetailedException("Ни по одному из лиц в договоре не ведется бухгалтерский учет!", null, false);
				if (doc._Resource2.Length == 0)
					throw new Kesco.Lib.Log.DetailedException("Не указана валюта в договоре. Выгрузка в 1С не возможна!", null, false);

				bool Person1IsBuh = doc._Person1.Equals(uri.BuhID.ToString());
				string KontragentID = Person1IsBuh ? doc._Person2 : doc._Person1;

				el.SetAttribute("поВладельцу", KontragentID);

				//Код автоинкремент

				string VidDogovora = ""; //Споставщиком, Спокупателем, Прочее
				if (doc.Dogovor._Type.Equals("2307") || doc.Dogovor._Type.Equals("2301")) //агентирования, комиссии
					VidDogovora = Person1IsBuh ? "СКомиссионером" : "СКомитентом";
				else if (doc._Type.Equals("2312") || doc._Type.Equals("2313") || doc._Type.Equals("2340") || doc._Type.Equals("2342") || doc._Type.Equals("2341") || doc._Type.Equals("2344"))
					VidDogovora = "Прочее";
				else
					VidDogovora = Person1IsBuh ? "СПокупателем" : "СПоставщиком";


				AddProperty(el, "ВидДоговора", new RSEnum("ВидыДоговоровКонтрагентов", VidDogovora)); //Споставщиком, Спокупателем, Прочее

				AddProperty(el, "Владелец", new RSUri(uri.BuhID, "Справочник", "Контрагенты", int.Parse(KontragentID)));  //uri.Par1 - ID контрагента для договора
				if (!doc.UE)
					AddProperty(el, "ВалютаВзаиморасчетов", new RSUri(uri.BuhID, "Справочник", "Валюты", int.Parse(doc._Resource2))); //!!!
				else
					AddProperty(el, "ВалютаВзаиморасчетов", new RSUri(uri.BuhID, "Справочник", "Валюты", int.Parse("-1"))); //!!!

			}

			AddProperty(el, "Наименование", doc.FullName);
			AddProperty(el, "Комментарий", doc.Description);
			AddProperty(el, "Рар_Изменено", "Дата", doc._DataEdited.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._Edited) < Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._DataEdited) ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._DataEdited).ToString("yyyyMMddHHmmss") : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._Edited).ToString("yyyyMMddHHmmss"));

		}


		void FillElement_Справочник_ДоговорыВзаиморасчетов_Счета(XmlElement el, RSUri uri)
		{
			FillElement_Справочник_ДоговорыКонтрагентов_Счета(el, uri);
		}

		void FillElement_Справочник_ДоговорыКонтрагентов_Счета(XmlElement el, RSUri uri)
		{

			V2.Resources.Currency cur = null;
			V2.Docs.Doc d = new V2.Docs.Doc(uri.ID.ToString());

			//el.SetAttribute("имя","ДоговорыКонтрагентов");
			el.SetAttribute("имя", (uri.food ? "ДоговорыВзаиморасчетов" : "ДоговорыКонтрагентов"));

			el.SetAttribute("типЭлемента", "Элемент");
			el.SetAttribute("поОрганизации", uri.BuhID.ToString());

			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Организация", "Справочник", "Организации", uri.BuhID.ToString(), "Код");
			if (!uri.food)
			{
				AddProperty(el, "ВедениеВзаиморасчетов", new RSEnum("ВедениеВзаиморасчетовПоДоговорам", "ПоДоговоруВЦелом")); //!!!
				AddProperty(el, "ТипЦен", "Справочник", "ТипыЦенНоменклатуры", "000000001", "Код"); //?
			}

			if (uri.food)
			{
				AddProperty(el, "ДатаНачала", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(d._Date).ToString("yyyyMMddHHmmss"));

				//				if(s._PSD.Length>0)
				//					AddProperty(el,"Подразделение", new RSUri(uri.BuhID,"Справочник","ПодразделенияКомпании",s.PSD.ID,uri.food));
				//				else
				AddProperty(el, "Подразделение", "Справочник", "ПодразделенияКомпании", "00001", "Код");
				AddProperty(el, "ВидОплаты", new RSEnum("ВидыОплаты", "ПроизвольнаяОплата"));
				AddProperty(el, "СпособЗакрытияСделок", new RSEnum("СпособЗакрытияСделок", "ПоРасчетнымДокументам"));
			}

			if (d.Unavailable)
				throw new Kesco.Lib.Log.DetailedException("Договор счёт с кодом " + Math.Abs(uri.ID) + " не существует или не имеет параметров", null, false);
			else if (d.DataUnavailable)
			{
				XmlNode xn = el.OwnerDocument.SelectSingleNode("Request/Документ");
				if (xn == null)
					throw new Kesco.Lib.Log.DetailedException("Договор счёт с кодом " + Math.Abs(uri.ID) + " не существует или не имеет параметров", null, false);
				V2.PersonBuh buhTarget = new PersonBuh(uri.BuhID.ToString(), uri.food ? PersonBuh.TypeConfiguration.Ресторан : PersonBuh.TypeConfiguration.Бухгалтерия);

				if (!existДоговор(uri.BuhID.ToString(), uri._ID, uri.food))
					throw new Kesco.Lib.Log.DetailedException("Для переноса в 1с документа №" + xn.Attributes["значение"].Value + " в бухгалтерию " + buhTarget.Name + ", перенесите счет №" + Math.Abs(uri.ID) + " как договор.", null, false);


				V2.Docs.Doc d1 = new V2.Docs.Doc(xn.Attributes["значение"].Value);
				AddProperty(el, "ВалютаВзаиморасчетов", new RSUri(uri.BuhID, "Справочник", "Валюты", (d1._Resource2.Length > 0 ? int.Parse(d1._Resource2) : int.Parse(d1._Resource1)), uri.food)); //!!!

				bool pay = (d1._Type.Equals("2066") || d1._Type.Equals("2259") || d1._Type.Equals("2339"));

				bool Person1IsBuh = d1._Person1.Equals(uri.BuhID.ToString());
				string KontragentID1 = Person1IsBuh ? d1._Person2 : d1._Person1;
				el.SetAttribute("поВладельцу", KontragentID1);

				AddProperty(el, "Владелец", new RSUri(int.Parse(uri.BuhID.ToString()), "Справочник", "Контрагенты", int.Parse(KontragentID1), uri.food));  //uri.Par1 - ID контрагента для договора

				string VidDogovora = "";
				if (!uri.food)
				{
					VidDogovora = Person1IsBuh & pay || !Person1IsBuh & !pay ? "СПоставщиком" : "СПокупателем";
					AddProperty(el, "ВидДоговора", new RSEnum("ВидыДоговоровКонтрагентов", VidDogovora)); //Споставщиком, Спокупателем, Прочее
				}
				else
				{
					VidDogovora = Person1IsBuh & pay || !Person1IsBuh & !pay ? "Покупка" : "Продажа";
					AddProperty(el, "ВидДоговора", new RSEnum("ВидыДоговоров", VidDogovora)); //Споставщиком, Спокупателем, Прочее
				}


			}
			else
			{

				SetDataByID(d, ref cur);

				if (cur == null || cur.Unavailable)
					throw new Kesco.Lib.Log.DetailedException("Не указана валюта в договор-счете. Выгрузка в 1С не возможна!", null, false);

				bool Person1IsBuh = d._Person1.Equals(uri.BuhID.ToString());
				string KontragentID = Person1IsBuh ? d._Person2 : d._Person1;

				el.SetAttribute("поВладельцу", KontragentID);

				//Код автоинкремент

				string VidDogovora = "";
				if (!uri.food)
				{
					VidDogovora = Person1IsBuh ? "СПокупателем" : "СПоставщиком";

					AddProperty(el, "ВидДоговора", new RSEnum("ВидыДоговоровКонтрагентов", VidDogovora)); //Споставщиком, Спокупателем, Прочее
				}
				else
				{
					VidDogovora = Person1IsBuh ? "Продажа" : "Покупка";
					AddProperty(el, "ВидДоговора", new RSEnum("ВидыДоговоров", VidDogovora)); //Споставщиком, Спокупателем, Прочее
				}


				AddProperty(el, "Владелец", new RSUri(uri.BuhID, "Справочник", "Контрагенты", int.Parse(KontragentID), uri.food));  //uri.Par1 - ID контрагента для договора
				AddProperty(el, "ВалютаВзаиморасчетов", new RSUri(uri.BuhID, "Справочник", "Валюты", cur.ID, uri.food)); //!!!
			}

			AddProperty(el, "Наименование", d.FullName);
			AddProperty(el, "Комментарий", d.Description);
			AddProperty(el, "Рар_Изменено", "Дата", d._DataEdited.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(d._Edited) < Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(d._DataEdited) ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(d._DataEdited).ToString("yyyyMMddHHmmss") : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(d._Edited).ToString("yyyyMMddHHmmss"));
		}

		void SetDataByID(V2.Docs.Doc d, ref V2.Resources.Currency cur)
		{
			switch (d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata:
					V2.Docs.SCH.Predoplata dP = new V2.Docs.SCH.Predoplata(d._ID);
					cur = dP.Currency;
					break;
				case Kesco.Lib.Web.DocTypes.DocType._SchetFaktura:
					V2.Docs.SCH.Faktura dF = new V2.Docs.SCH.Faktura(d._ID);
					cur = dF.Currency;
					break;
				default:
					throw new Exception("Перенос типа документа №" + d._Type + " не реализован.");
			}
		}

		//V2.Docs.SCH.Predoplata sch = new V2.Docs.SCH.Predoplata(uri.ID.ToString());


		void FillElement_Документ(XmlElement el, RSUri uri)
		{
			//XmlDocument schema = GetDocumentSchema(0,0);
		}


		void FillElement_Справочник_НоменклатурныеГруппы(XmlElement el, RSUri uri)
		{
			//throw new Exception("Номенклатурные группы не переносим");
			/*
			V2.Context myContext = new V2.Context();
			V2.Resources.NmnGroup ng = new V2.Resources.NmnGroup(myContext,uri.ID);

			el.SetAttribute("типЭлемента","Элемент");
			AddProperty(el,"Код",ng.ID.ToString().PadLeft(3,'0'));
			AddProperty(el,"Рар_КодСправочникаОУ",ng.ID);
			AddProperty(el,"Наименование",ng.Name);
			*/
		}

		void FillElement_Справочник_ПодразделенияОрганизаций(XmlElement el, RSUri uri)
		{
			el.SetAttribute("поВладельцу", uri.BuhID.ToString());
			//throw new Exception("Номенклатурные группы не переносим");
			/*
			V2.Context myContext = new V2.Context();
			V2.Resources.NmnGroup ng = new V2.Resources.NmnGroup(myContext,uri.ID);

			el.SetAttribute("типЭлемента","Элемент");
			AddProperty(el,"Код",ng.ID.ToString().PadLeft(3,'0'));
			AddProperty(el,"Рар_КодСправочникаОУ",ng.ID);
			AddProperty(el,"Наименование",ng.Name);
			*/
		}

		void FillElement_Справочник_НомераГТД(XmlElement el, RSUri uri)
		{
			//throw new Exception("Номенклатурные группы не переносим");
			//GTDCheckAccess(uri.ID,uri.BuhID);


			SqlDataReader r = null;
			SqlCommand cm = new SqlCommand();
			//cm.CommandText = @"SELECT КодДокумента, НомерДокумента, Описание FROM vwТаможенныеДекларации WHERE КодДокумента = @ID";
			cm.CommandText = @"SELECT КодДокумента, НомерДокумента, Описание FROM vwДокументы WHERE КодТипаДокумента=2343 AND КодДокумента = @ID";
			cm.Parameters.Add("@ID", Math.Abs(uri.ID));
			cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
			try
			{
				cm.Connection.Open();
				r = cm.ExecuteReader();
				if (!r.Read())
					throw new Kesco.Lib.Log.DetailedException("ГТД с кодом " + Math.Abs(uri.ID) + " не существует", null, false);

				el.SetAttribute("типЭлемента", "Элемент");
				AddProperty(el, "Код", r["НомерДокумента"].ToString());
				AddProperty(el, "Комментарий", r["Описание"].ToString());
				AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			}
			finally
			{
				if (r != null)
					r.Close();
				cm.Connection.Close();
			}
		}


		void FillElement_Справочник_Процессинги(XmlElement el, RSUri uri)
		{
			V2.Docs.Processing.Prc prc = new V2.Docs.Processing.Prc(uri.ID.ToString());
			if (prc.Unavailable)
				if (CancelFill(el, Buh.СправочникиОУ.Процессинги, uri.ID, Buh.Справочники1С.Процессинги, uri.BuhID))
					return;
				else
					throw new Kesco.Lib.Log.DetailedException("Процессинг с кодом " + prc._ID + " недоступен.", null, false);

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Рар_КодСправочникаОУ", uri.ID);
			AddProperty(el, "Дата", prc._Month);
			AddProperty(el, "Наименование", "Процессинг №" + prc._Number + " " + prc.Zavod._Name);
			AddProperty(el, "Комментарий", prc.Description);
		}

		public XmlDocument makeGTDDirXMLData(string docID, string buhID, string номер)
		{
			XmlDocument doc = new XmlDocument();
			XmlElement el;
			doc.AppendChild(el = doc.CreateElement("Справочник"));

			el.SetAttribute("base", new RSUri(int.Parse(buhID), "Справочник", "Процессинги", int.Parse(docID)).Uri);
			el.SetAttribute("имя", "НомераГТД");
			el.SetAttribute("значение", docID);
			el.SetAttribute("ключ", "Рар_КодСправочникаОУ");

			el.SetAttribute("типЭлемента", "Элемент");
			AddProperty(el, "Код", номер);
			AddProperty(el, "Рар_КодСправочникаОУ", docID);
			return doc;
		}


		public XmlDocument makeProcessingDirXMLData(string docID, string buhID, DateTime дата)
		{
			V2.Docs.Doc dd = new V2.Docs.Doc(docID);
			XmlDocument doc = new XmlDocument();
			XmlElement el;
			doc.AppendChild(el = doc.CreateElement("Справочник"));

			el.SetAttribute("base", new RSUri(int.Parse(buhID), "Справочник", "Процессинги", int.Parse(docID)).Uri);
			el.SetAttribute("имя", "Процессинги");
			el.SetAttribute("значение", docID.ToString());
			el.SetAttribute("ключ", "Рар_КодСправочникаОУ");
			el.SetAttribute("типЭлемента", "Элемент");

			AddProperty(el, "Дата", дата.ToString("yyyyMMdd"));
			AddProperty(el, "Рар_КодСправочникаОУ", docID);
			AddProperty(el, "Наименование", dd.FullName);
			return doc;
		}

		public XmlDocument makeDogDirXMLData(string docID, string vid, string valyuta, string kontragent, string buhID, bool ue, string formula)
		{
			return makeDogDirXMLData(docID, vid, valyuta, kontragent, buhID, ue, formula, false, DateTime.Now);
		}

		public XmlDocument makeDogDirXMLData(string docID, string vid, string valyuta, string kontragent, string buhID, bool ue, string formula, bool food, DateTime dt)
		{
			V2.Docs.Doc dd = new V2.Docs.Doc(docID);
			XmlDocument doc = new XmlDocument();
			XmlElement el;
			doc.AppendChild(el = doc.CreateElement("Справочник"));
			int valyuta_int = -1;
			int kontragent_int = 0;
			int buhID_int = 0;
			int docID_int = 0;

			try
			{
				if (!ue)
					valyuta_int = int.Parse(valyuta);

				kontragent_int = int.Parse(kontragent);
				buhID_int = int.Parse(buhID);
				docID_int = int.Parse(docID);
			}
			catch (Exception ex)
			{
				Logger.WriteEx(new DetailedException("makeDogDirXMLData: Ошибка приведения параметров к int", ex, $"valyuta:[{valyuta}]; kontragent:[{kontragent}]; buhID:[{buhID}]; docID:[{docID}]"));
				throw ex;
			}

			el.SetAttribute("base", new RSUri(buhID_int, "Справочник", (food ? "ДоговорыВзаиморасчетов" : "ДоговорыКонтрагентов"), docID_int, food).Uri);
			el.SetAttribute("имя", (food ? "ДоговорыВзаиморасчетов" : "ДоговорыКонтрагентов"));
			el.SetAttribute("значение", docID.ToString());
			el.SetAttribute("ключ", "Рар_КодСправочникаОУ");
			el.SetAttribute("поВладельцу", kontragent);
			el.SetAttribute("поОрганизации", buhID);
			el.SetAttribute("типЭлемента", "Элемент");
			//Код автоинкремент
			AddProperty(el, "Рар_КодСправочникаОУ", docID);
			AddProperty(el, "Рар_Изменено", "Дата", dt.ToString("yyyyMMddHHmmss"));

			if (food)
			{
				AddProperty(el, "ДатаНачала", "Дата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dd._Date).ToString("yyyyMMddHHmmss"));

				AddProperty(el, "Подразделение", "Справочник", "ПодразделенияКомпании", "00001", "Код");
				AddProperty(el, "ВидОплаты", new RSEnum("ВидыОплаты", "ПроизвольнаяОплата"));
				AddProperty(el, "СпособЗакрытияСделок", new RSEnum("СпособЗакрытияСделок", "ПоРасчетнымДокументам"));
			}

			AddProperty(el, "Организация", "Справочник", "Организации", buhID, "Код");

			if (!food)
			{
				AddProperty(el, "ВедениеВзаиморасчетов", new RSEnum("ВедениеВзаиморасчетовПоДоговорам", "ПоДоговоруВЦелом")); //!!!
				AddProperty(el, "ТипЦен", "Справочник", "ТипыЦенНоменклатуры", "000000001", "Код"); //?
			}


			AddProperty(el, "ВидДоговора", new RSEnum(food ? "ВидыДоговоров" : "ВидыДоговоровКонтрагентов", vid)); //Споставщиком, Спокупателем, Прочее

			AddProperty(el, "Владелец", new RSUri(buhID_int, "Справочник", "Контрагенты", kontragent_int, food));  //uri.Par1 - ID контрагента для договора
			if (!ue)
				AddProperty(el, "ВалютаВзаиморасчетов", new RSUri(buhID_int, "Справочник", "Валюты", valyuta_int, food)); //!!!
			else
				AddProperty(el, "ВалютаВзаиморасчетов", new RSUri(buhID_int, "Справочник", "Валюты", -1, food)); //!!!

			AddProperty(el, "Наименование", dd.FullName);
			AddProperty(el, "Комментарий", dd.Description);
			AddProperty(el, "РасчетыВУсловныхЕдиницах", ue);
			AddProperty(el, "IT_ФормулаРасчетаУЕ", formula);

			return doc;
		}


		void GTDCheckAccess(int id, int buhID)
		{
			SqlCommand cm = new SqlCommand("sp_ПроверкаВозможностиЭкспортаНомераГТДВ1S");
			cm.CommandType = CommandType.StoredProcedure;
			try
			{
				cm.Parameters.Add("@КодСклада", id);
				cm.Parameters.Add("@КодБухгалтерии", buhID);
				cm.Connection = new SqlConnection(Settings.DS_document);
				cm.Connection.Open();
				cm.ExecuteNonQuery();

			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				if (cm.Connection.State == ConnectionState.Open)
					cm.Connection.Close();
			}
		}


		bool CancelFill(XmlElement el, Buh.СправочникиОУ справочникОУ, int кодОУ, Buh.Справочники1С справочник1С, int buhID)
		{
			//DSBuh.ЭкспортированоDataTable dt = new DSBuh.ЭкспортированоDataTable();
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Buh.FillЭкспортировано(dt, справочникОУ, кодОУ, справочник1С);
			DataView dv = new DataView(dt);
			dv.RowFilter = "cnt>0 AND КодЛица=" + buhID;
			if (dv.Count != 1)
				return false; //Экспорт нужен, но невозможен

			//Экспорт не нужен
			el.RemoveAttribute("имя");
			el.RemoveAttribute("значение");
			el.RemoveAttribute("ключ");
			el.SetAttribute("nosync", "true");
			return true;
		}


		void AddProperty(XmlElement elParent, string name, DateTime value)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", "Дата");
			el.SetAttribute("значение", value.ToString("yyyyMMdd"));
		}

		void AddProperty(XmlElement elParent, string name, string type, string value)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", type);
			el.SetAttribute("значение", value);
		}

		void AddProperty(XmlElement elParent, string name, string value)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", "Строка");
			el.SetAttribute("значение", value);
		}
		void AddProperty(XmlElement elParent, string name, int value)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", "Число");
			el.SetAttribute("значение", value.ToString());
		}

		void AddProperty(XmlElement elParent, string name, decimal value)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", "Число");
			el.SetAttribute("значение", value.ToString());
		}


		void AddProperty(XmlElement elParent, string name, RSUri value)
		{

			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", value.Type);
			el.SetAttribute("вид", value.Kind);
			el.SetAttribute("значение", value.ID.ToString());
			el.SetAttribute("ключ", "Рар_КодСправочникаОУ");
			if (!lastVersionItem(value.BuhID, value.Kind, value._ID, value.food))
				el.SetAttribute("uri", value.Uri);
		}

		void AddProperty(XmlElement elParent, string name)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("значение", "неопределено");
		}

		void AddProperty(XmlElement elParent, string name, bool value)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", "Булево");
			el.SetAttribute("значение", value.ToString());
		}
		void AddProperty(XmlElement elParent, string name, RSEnum value)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", "Перечисление");
			el.SetAttribute("вид", value.Name);
			el.SetAttribute("значение", value.Value);
		}

		void AddProperty(XmlElement elParent, string name, string type, string kind, string value, string key)
		{
			XmlElement el;
			elParent.AppendChild(el = elParent.OwnerDocument.CreateElement("Реквизит"));
			el.SetAttribute("имя", name);
			el.SetAttribute("тип", type);
			el.SetAttribute("вид", kind);
			el.SetAttribute("значение", value);
			el.SetAttribute("ключ", key);
		}


		public System.Collections.Specialized.NameValueCollection GetParameters()
		{
			return parameters;
		}

		public _1sModule() : this(Settings.export1s, Settings.proxy1s)
		{
			parameters = new System.Collections.Specialized.NameValueCollection();
			parameters.Add("creationTime", DateTime.Now.ToString());
			parameters.Add("appDomain", AppDomain.CurrentDomain.FriendlyName);
			parameters.Add("host", System.Net.Dns.GetHostName());

		}
		/// <summary>
		/// Конструктор для локальной активации
		/// </summary>
		/// <param name="urlExport">адрес сайта экспорт, где находится HTTP интерфейс к этому модулю</param>
		/// <param name="url1s">адрес proxy для 1C</param>
		public _1sModule(string urlExport, string url1s)
		{

			this.urlExport = urlExport;
			this.url1s = url1s;
		}
	}



	public class Dictionary1S : Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get
			{
				return defaultMapping;
			}
		}

		string _type;

		public string _Kod
		{
			get
			{
				return GetProp("ouid");
			}
		}
		public string _Name
		{
			get
			{
				return GetProp("name");
			}
		}


		public override void Load()
		{

			Types1S t = new Types1S(_type);
			DataTable dt = new DataTable();
			module.Find("SELECT Код, Название FROM " + t._Vid + " WHERE Код=" + _ID, dt);
			if (dt.Rows.Count == 1)
				Populate(dt.Rows[0], DefaultMapping);
			else
				props["unavailable"] = "1";
		}

		public Dictionary1S(string id, string type, string buhID) : base(id, type + "_Dictionary1S", new V2.Buh.BuhModule(new PersonBuh(buhID, PersonBuh.TypeConfiguration.Бухгалтерия).DBServerConnectionString))
		{

			_type = type;

			defaultMapping = new StringDictionary();
			defaultMapping.Add("Код", "ouid");
			defaultMapping.Add("Название", "name");
		}
	}

	public class Types1S : Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get
			{
				return defaultMapping;
			}
		}

		public string _Vid
		{
			get
			{
				return GetProp("vid");
			}
		}

		public override void Load()
		{

			DataTable dt = new DataTable();
			module.Find("SELECT Вид FROM Типы1с WHERE КодТипа1с=" + _ID, dt);
			if (dt.Rows.Count == 1)
				Populate(dt.Rows[0], DefaultMapping);
			else
				props["unavailable"] = "1";
		}


		public Types1S(string id) : base(id, "Types1S", Kesco.Lib.Web.DataObjectModel.Env.Buh)
		{

			defaultMapping = new StringDictionary();
			defaultMapping.Add("Вид", "vid");
			Load();
		}
	}

}

