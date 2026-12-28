using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions
{
	public class Transaction: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get{return defaultMapping;}
		}

		/// <summary>
		/// Код типа транзакции
		/// </summary>
		public string _Type						{get{return GetProp("typeID");}				set{SetProp("typeID",value);}}
		public string _GroupType				{get{return GetProp("groupTypeID");}		set{SetProp("groupTypeID",value);}}

		/// <summary>
		/// Дата транзакции
		/// </summary>
		public string _Date						{get{return GetProp("date");}				set{SetProp("date",value);}}

		/// <summary>
		/// КодДокументаОснования
		/// </summary>
		public string _DocOsnovaniye			{get{return GetProp("docIDOsnovaniye");}	set{SetProp("docIDOsnovaniye",value);}}
		public string _DocZayavka				{get{return GetProp("docIDZayavka");}		set{SetProp("docIDZayavka",value);}}

		/// <summary>
		/// КодДокументаПодтверждения
		/// </summary>
		public string _DocPodtverzhdenie		{get{return GetProp("docIDPodtverzhdenie");}set{SetProp("docIDPodtverzhdenie",value);}}

		/// <summary>
		/// КодДокументаДоговора
		/// </summary>
		public string _DocDogovor				{get{return GetProp("docIDDogovor");}		set{SetProp("docIDDogovor",value);}}

		/// <summary>
		/// КодДокументаПриложения
		/// </summary>
		public string _DocPrilozhenie			{get{return GetProp("docIDPrilozhenie");}	set{SetProp("docIDPrilozhenie",value);}}

		/// <summary>
		/// КодЛицаДО
		/// </summary>
		public string _PersonBefore				{get{return GetProp("personIDBefore");}		set{SetProp("personIDBefore",value);}}

		/// <summary>
		/// КодЛицаПОСЛЕ
		/// </summary>
		public string _PersonAfter				{get{return GetProp("personIDAfter");}		set{SetProp("personIDAfter",value);}}

		public string _StoreBefore				{get{return GetProp("storeIDBefore");}		set{SetProp("storeIDBefore",value);}}

		public string _StoreAfter				{get{return GetProp("storeIDAfter");}		set{SetProp("storeIDAfter",value);}}

		/// <summary>
		/// КодХранителяДо
		/// </summary>
		public string _HranitelBefore
		{
			get
			{
				if (_StoreBefore.Length>0)
					if (StoreBefore.Unavailable) return "";
					else return StoreBefore._Hranitel;
				else if (props.ContainsKey("@hrB")) return props["@hrB"];
				else return "";
			}
			set
			{
				props["@hrB"]=value;
			}
		}

		/// <summary>
		/// КодХранителяПосле
		/// </summary>
		public string _HranitelAfter
		{
			get
			{
				if (_StoreAfter.Length>0)
					if (StoreAfter.Unavailable) return "";
					else return StoreAfter._Hranitel;
				else if (props.ContainsKey("@hrA")) return props["@hrA"];
				else return "";
			}
			set
			{
				props["@hrA"]=value;
			}
		}


		/// <summary>
		/// КодБизнесПроектаДО
		/// </summary>
		public string _BusinessProjectBefore	{get{return GetProp("bProjectIDBefore");}	set{SetProp("bProjectIDBefore",value);}}

		/// <summary>
		/// КодБизнесПроектаПОСЛЕ
		/// </summary>
		public string _BusinessProjectAfter		{get{return GetProp("bProjectIDAfter");}	set{SetProp("bProjectIDAfter",value);}}

		/// <summary>
		/// Рублёвая сумма транзакции
		/// </summary>
		public string _SummRUB					{get{return GetProp("summRUB");}			set{SetProp("summRUB",value);}}

		/// <summary>
		/// Код валюты транзакции
		/// </summary>
		public string _Currency					{get{return GetProp("currencyID");}			set{SetProp("currencyID",value);}}

		/// <summary>
		/// Сумма транзакции
		/// </summary>
		public string _Summ						{get{return GetProp("summ");}				set{SetProp("summ",value);}}

		/// <summary>
		/// Код ресурса транзакции
		/// </summary>
		public string _Resource					{get{return GetProp("resourceID");}			set{SetProp("resourceID",value);}}

		/// <summary>
		/// Количество транзакции
		/// </summary>
		public string _Quantity					{get{return GetProp("quantity");}			set{SetProp("quantity",value);}}

		/// <summary>
		/// Примечание
		/// </summary>
		public string _Description				{get{return GetProp("description");}		set{SetProp("description",value);}}
		
		public string _Editor					{get{return GetProp("editor");}	}
		public string _Edited					{get{return GetProp("edited");}	}


		public Int32 Type {get{return Int32.Parse(_Type);}}
		public DateTime Date {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date,DateTime.Now.ToUniversalTime());}}

		public V2.Docs.Doc DocOsnovaniye {get{return _DocOsnovaniye.Length==0?null:new V2.Docs.Doc(_DocOsnovaniye);}}
		public V2.Docs.Doc DocZayavka {get{return _DocZayavka.Length==0?null:new V2.Docs.Doc(_DocZayavka);}}
		public V2.Docs.Doc DocPodtverzhdenie {get{return _DocPodtverzhdenie.Length==0?null:new V2.Docs.Doc(_DocPodtverzhdenie);}}
		public V2.Docs.Dogovora.Dogovor DocDogovor {get{return _DocDogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_DocDogovor);}}
		public V2.Docs.Dogovora.Prilozhenie DocPrilozhenie {get{return _DocPrilozhenie.Length==0?null:new V2.Docs.Dogovora.Prilozhenie(_DocPrilozhenie);}}

		public V2.Person PersonBefore {get{return _PersonBefore.Length==0?null:new V2.Person(_PersonBefore);}}
		public V2.Person PersonAfter {get{return _PersonAfter.Length==0?null:new V2.Person(_PersonAfter);}}
		public V2.Person HranitelBefore {get{return _HranitelBefore.Length==0?null:new V2.Person(_HranitelBefore);}}
		public V2.Person HranitelAfter {get{return _HranitelAfter.Length==0?null:new V2.Person(_HranitelAfter);}}
		public V2.Persons.Sklad2 StoreBefore {get{return _StoreBefore.Length==0?null:new V2.Persons.Sklad2(_StoreBefore);}}
		public V2.Persons.Sklad2 StoreAfter {get{return _StoreAfter.Length==0?null:new V2.Persons.Sklad2(_StoreAfter);}}
		public V2.Persons.BizProject BusinessProjectBefore {get{return _BusinessProjectBefore.Length==0?null:new V2.Persons.BizProject(_BusinessProjectBefore);}}
		public V2.Persons.BizProject BusinessProjectAfter {get{return _BusinessProjectAfter.Length==0?null:new V2.Persons.BizProject(_BusinessProjectAfter);}}

		public Decimal SummRUB {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummRUB);}}
		public V2.Resources.Currency Currency {get{return _Currency.Length==0?null:new V2.Resources.Currency(_Currency);}}
		public Decimal Summ {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Summ);}}
		public V2.Resources.Resource Resource {get{return _Resource.Length==0?null:new V2.Resources.Resource(_Resource);}}
		public Decimal Quantity {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Quantity);}}
		public String Description {get{return _Description;}}

		public Kesco.Lib.Web.Corporate.Employee Editor {get{return _Editor.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_Editor);}}
		public DateTime Edited {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Edited,DateTime.Now.ToUniversalTime());}}

		/// <summary>
		/// Пересчитать рублёвую сумму транзакции в соответствии с валютой (кодом ресурса) и датой транзакции
		/// </summary>
		public void RecalcSummaRUR()
		{
			string valuta = _Currency;
			if ( _GroupType.Equals("1") )
				valuta = _Resource;

			if ( valuta.Length == 0 || _Summ.Length == 0 || _Date.Length == 0 )
			{
				_SummRUB = "";
				return;
			}

			if ( valuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency) )
			{
				_SummRUB = _Summ;
				return;
			}
			decimal d = V2.Resources.Currency.MoneyConverter(valuta, Kesco.Lib.Web.DataObjectModel.Env._RusCurrency, _Summ, Date, 2);
			if ( d == -1 )
			{

			    if (!RequiredKurs(int.Parse(valuta)))
			        _SummRUB = "0";
			    else
			    {
			        if (Date > DateTime.Today)
			            throw new Kesco.Lib.Log.DetailedException("Невозможно определить рублёвую сумму финоперации на дату " +
			                                                      (_Date.Length > 0
			                                                          ? Date.ToString("dd.MM.yyyy")
			                                                          : "[не указана дата документа]"), null, false);
			        else
			            throw new Kesco.Lib.Log.LogicalException("Невозможно определить рублёвую сумму финоперации на дату " +
			                                                     (_Date.Length > 0
			                                                         ? Date.ToString("dd.MM.yyyy")
			                                                         : "[не указана дата документа]"), "",
			                System.Reflection.Assembly.GetExecutingAssembly().GetName());
			    }
			}
			else _SummRUB =  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, 0);
		}

	    public bool RequiredKurs(int valuta)
	    {
	        bool fl = true;

	        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Валюты WHERE КодВалюты = @КодВалюты",
	            Kesco.Lib.Web.Config.Settings.DS_resource);
	        DataTable dt = new DataTable();

	        da.SelectCommand.Parameters.AddWithValue("@КодВалюты", valuta);
	        da.Fill(dt);

	        if (dt.Rows.Count == 1 && dt.Rows[0]["КодЦБРФ"].ToString() == "") fl = false;

	        return fl;
	    }

	    public bool Check4Duplicates()
		{
			return Check4Duplicates(_DocPodtverzhdenie);
		}

		public bool Check4Duplicates(string docid)
		{
			if (docid.Length==0) return false;
			string cmdText = "SELECT * FROM vwТранзакции WHERE КодДокументаПодтверждения="+docid+" AND КодТранзакции<>"+_ID;
			DataTable dt = new DataTable();
			module.Find(cmdText,dt);
			return dt.Rows.Count>0;
		}

		public void SwapPersonBeforeAfter()
		{
			string x=_PersonBefore;
			_PersonBefore=_PersonAfter;
			_PersonAfter=x;
			
			//сбрасываем
			x = _StoreBefore;
			_StoreBefore = _StoreAfter;
			_StoreAfter=x;

			x = _BusinessProjectBefore;
			_BusinessProjectBefore = _BusinessProjectAfter;
			_BusinessProjectAfter=x;

			if(_DocDogovor.Length>0)
			{
				int i=DocDogovor.GetPersonIndex(_PersonAfter);
				if(i>0) _StoreAfter=DocDogovor.GetPropData("sklad"+i);
				i=DocDogovor.GetPersonIndex(_PersonBefore);
				if(i>0) _StoreBefore=DocDogovor.GetPropData("sklad"+i);
			}
		}

		#region Load|Save

		public static void clearByDocPodtverzhdenie(string id)
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("DELETE FROM vwТранзакции WHERE КодДокументаПодтверждения="+id,dt);
		}

		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwТранзакции WHERE КодТранзакции="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		public override void Save()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(SaveCommandText,dt);
			if (dt.Rows.Count==1) ChangeID(dt.Rows[0][0].ToString());
		}


		protected override void RenderCmdTextInsert(StringWriter w)
		{
			int n=0;int colpos=-1;

			w.WriteLine("\nINSERT vwТранзакции(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n) VALUES (");
			RenderCmdTextInsertUpdateParameters(w,ref colpos,ref n);
			w.Write(")\nSET @id=@@IDENTITY");

			modifiedCounter+=n;
		}

		public void RenderSelectForInsert(StringWriter w)
		{
			int n=0;int colpos=-1;

			w.Write("\n SELECT ");
			colpos=w.GetStringBuilder().Length;
			RenderCmdTextInsertUpdateParameters(w,ref colpos,ref n);
			modifiedCounter+=n;
		}

		protected override void RenderCmdTextUpdate(StringWriter w)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwТранзакции SET");
			RenderCmdTextInsertUpdateParameters(w,ref colpos,ref n);
			w.Write("\nWHERE КодТранзакции=@id");

			if(n>0) modifiedCounter+=n;	
			else w.GetStringBuilder().Length=pos; //откатываем
		}


		protected override void RenderCmdTextInsertUpdateParameters(StringWriter w, ref int colpos, ref int n)
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			if(IsPropModified("typeID"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодТипаТранзакции",_Type);
			if(IsPropModified("date"))					RenderCmdTextParameter(w,ref colpos,ref n,	"Дата",_Date, "dt");

			if(IsPropModified("docIDOsnovaniye"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокументаОснования",_DocOsnovaniye);
//			if(IsPropModified("docIDZayavka"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокументаЗаявки",_DocZayavka);
			if(IsPropModified("docIDPodtverzhdenie"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокументаПодтверждения",_DocPodtverzhdenie);
			if(IsPropModified("docIDDogovor"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокументаДоговора",_DocDogovor);
			if(IsPropModified("docIDPrilozhenie"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокументаПриложения",_DocPrilozhenie);

			if(IsPropModified("personIDBefore"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодЛицаДО",_PersonBefore);
			if(IsPropModified("personIDAfter"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодЛицаПОСЛЕ",_PersonAfter);
			if(IsPropModified("storeIDBefore"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСкладаДО",_StoreBefore);
			if(IsPropModified("storeIDAfter"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСкладаПОСЛЕ",_StoreAfter);
			if(IsPropModified("bProjectIDBefore"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодБизнесПроектаДО",_BusinessProjectBefore);
			if(IsPropModified("bProjectIDAfter"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодБизнесПроектаПОСЛЕ",_BusinessProjectAfter);

			if(IsPropModified("summRUB"))				RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаРуб",_SummRUB);
			if(IsPropModified("currencyID"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодВалюты",_Currency);
			if(IsPropModified("summ"))					RenderCmdTextParameter(w,ref colpos,ref n,	"Сумма",_Summ);
			if(IsPropModified("resourceID"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",_Resource);
			if(IsPropModified("quantity"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",_Quantity);
			if(IsPropModified("description"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Примечание",_Description,"st");

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=2;
		}


		public override void Delete()
		{
			module.ExecuteScalar("DELETE FROM vwТранзакции WHERE КодТранзакции="+_ID);
		}

		#endregion

		public static string GetOstatokResource(string _Sklad,string _Resource,string _Unit, string _DateTo, bool IncludeSubRes,string _VidOstatkov)
		{
			string rez="";
			SqlCommand cm = new SqlCommand("sp_ОстатокНаСкладе");
			cm.Parameters.Add("@КодСклада",int.Parse(_Sklad));
			cm.Parameters.Add("@КодРесурса",int.Parse(_Resource));
			if(_Unit.Length>0)
				cm.Parameters.Add("@КодЕдиницыИзмерения",int.Parse(_Unit));
			else
				cm.Parameters.Add("@КодЕдиницыИзмерения",DBNull.Value);

			if(_DateTo.Length>0)
				cm.Parameters.Add("@ДатаДо", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateTo));
			else
				cm.Parameters.Add("@ДатаДо",DBNull.Value);

			SqlParameter vid_ost=cm.Parameters.Add("@ВидОстатка",SqlDbType.Int);
			if(_VidOstatkov.Equals("0"))
				vid_ost.Value=0;
			else if(_VidOstatkov.Equals("1"))
				vid_ost.Value=1;
			else
				vid_ost.Value=DBNull.Value;

			cm.Parameters.Add("@ВключатьПодчиенныеРесурсы",IncludeSubRes);
			SqlParameter ost=cm.Parameters.Add("@Остаток",SqlDbType.Float);
			ost.Direction=ParameterDirection.Output;

			cm.CommandType=CommandType.StoredProcedure;
			cm.Connection=new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
			try
			{
				cm.Connection.Open();
				cm.ExecuteNonQuery();
				rez= Kesco.Lib.Web.ConvertExtention.Convert.Object2Str(ost.Value);
			}
			catch(Exception ex)
			{
				throw new Log.DetailedException(ex.Message,ex,cm);
			}
			finally
			{
				cm.Connection.Close();
			}
			return rez;
		}


		static Transaction()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодТранзакции","id");
			defaultMapping.Add("КодТипаТранзакции","typeID");
			defaultMapping.Add("КодГруппыТиповТранзакций","groupTypeID");
			defaultMapping.Add("Дата","date");
			defaultMapping.Add("КодДокументаОснования","docIDOsnovaniye");
			//			defaultMapping.Add("КодДокументаЗаявки","docIDZayavka");
			defaultMapping.Add("КодДокументаПодтверждения","docIDPodtverzhdenie");
			defaultMapping.Add("КодДокументаДоговора","docIDDogovor");
			defaultMapping.Add("КодДокументаПриложения","docIDPrilozhenie");

			defaultMapping.Add("КодЛицаДО","personIDBefore");
			defaultMapping.Add("КодЛицаПОСЛЕ","personIDAfter");
			defaultMapping.Add("КодСкладаДО","storeIDBefore");
			defaultMapping.Add("КодСкладаПОСЛЕ","storeIDAfter");
			defaultMapping.Add("КодБизнесПроектаДО","bProjectIDBefore");
			defaultMapping.Add("КодБизнесПроектаПОСЛЕ","bProjectIDAfter");

			defaultMapping.Add("СуммаРуб","summRUB");
			defaultMapping.Add("КодВалюты","currencyID");
			defaultMapping.Add("Сумма","summ");
			defaultMapping.Add("КодРесурса","resourceID");
			defaultMapping.Add("Количество","quantity");
			defaultMapping.Add("Примечание","description");

			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}


		public Transaction(string id):base(id,"Transaction",Kesco.Lib.Web.DataObjectModel.Env.Docs)
		{
		}
	}

}
