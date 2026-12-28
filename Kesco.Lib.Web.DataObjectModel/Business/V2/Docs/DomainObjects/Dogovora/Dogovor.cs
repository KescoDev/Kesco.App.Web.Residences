using System;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Collections.Specialized;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	public enum ValidAtStatuses
	{
		Valid,
		NotValid,
		NotValidYet,
		NotValidAlready,
		Undecidable
	}

	public enum PayerBankCommissions
	{
		Payer=0,
		HalfAndHalf=50,
		Recipient=100
	}

}
namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora
{
	/// <summary>
	/// Договор (класс также является базовым для приложения к договору)
	/// </summary>
	public class Dogovor : V2.Docs.Doc
	{
		/// <summary>
		/// Начало действия
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field ValidFromField			{get{return GetFieldByColumnName("Дата2");}}
		/// <summary>
		/// Окончание действия
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field ValidTillField			{get{return GetFieldByColumnName("Дата3");}}
		/// <summary>
		/// Валюта оплаты
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field ValyutaField			{get{return GetFieldByColumnName("КодРесурса2");}}
		/// <summary>
		/// Расчеты в у.е.
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field UEField					{get{return GetFieldByColumnName("Flag1");}}
		/// <summary>
		/// Формула
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field FormulaField			{get{return GetFieldByColumnName("Text100_3");}}
		/// <summary>
		/// Формула описание
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field FormulaDescrField		{get{return GetFieldByColumnName("Text300_2");}}
		/// <summary>
		/// Тип договора для печати в печатных документах Rus
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field NameRusField			{get{return GetFieldByColumnName("Text100_1");}}
		/// <summary>
		/// Тип договора для печати в печатных документах Lat
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field NameEngField			{get{return GetFieldByColumnName("Text100_2");}}
		/// <summary>
		/// Вид взаиморасчетов
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field VidVzaimoraschetovField	{get{return GetFieldByColumnName("Int1");}}
		/// <summary>
		/// Куратор
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field KuratorField			{get{return GetFieldByColumnName("КодСотрудника1");}}
		/// <summary>
		/// Сумма договора
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field SummaField				{get{return GetFieldByColumnName("Money1");}}

		public virtual Kesco.Lib.Web.DocTypes.Field Person1Field			{get{return GetFieldByColumnName("КодЛица1");}}
		public virtual Kesco.Lib.Web.DocTypes.Field Person2Field			{get{return GetFieldByColumnName("КодЛица2");}}
		public virtual Kesco.Lib.Web.DocTypes.Field Person3Field			{get{return GetFieldByColumnName("КодЛица3");}}
		public virtual Kesco.Lib.Web.DocTypes.Field Person4Field			{get{return GetFieldByColumnName("КодЛица4");}}

		public virtual Kesco.Lib.Web.DocTypes.Field Sklad1Field				{get{return GetFieldByColumnName("КодСклада1");}}
		public virtual Kesco.Lib.Web.DocTypes.Field Sklad2Field				{get{return GetFieldByColumnName("КодСклада2");}}
		public virtual Kesco.Lib.Web.DocTypes.Field Sklad3Field				{get{return GetFieldByColumnName("КодСклада3");}}
		public virtual Kesco.Lib.Web.DocTypes.Field Sklad4Field				{get{return GetFieldByColumnName("КодСклада4");}}

		public virtual Kesco.Lib.Web.DocTypes.Field EmplPerson1Field		{get{return GetFieldByColumnName("Text50_1");}}
		public virtual Kesco.Lib.Web.DocTypes.Field PostEmplPerson1Field	{get{return GetFieldByColumnName("Text50_2");}}
		public virtual Kesco.Lib.Web.DocTypes.Field EmplPerson2Field		{get{return GetFieldByColumnName("Text50_3");}}
		public virtual Kesco.Lib.Web.DocTypes.Field PostEmplPerson2Field	{get{return GetFieldByColumnName("Text50_4");}}

		public virtual Kesco.Lib.Web.DocTypes.Field BudgetLineField			{get{return GetFieldByColumnName("КодСтатьиБюджета");}}
		public virtual Kesco.Lib.Web.DocTypes.Field PriceListField			{get{return GetFieldByName("Прайс-лист");}}
		public virtual Kesco.Lib.Web.DocTypes.Field PayerBankCommissionsField	{get{return GetFieldByColumnName("Int6");}}

		/// <summary>
		/// Номер контракта пока не известен
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   NumberOptionsField	{get{return GetFieldByColumnName("Int7");}}


		public string _ValidFrom			{get{return ValidFromField==null?"":GetPropData(ValidFromField);}					set{SetProp(ValidFromField,value);}}
		public string _ValidTill			{get{return ValidTillField==null?"":GetPropData(ValidTillField);}					set{SetProp(ValidTillField,value);}}
		public string _ValidOn
		{
			get
			{
				if(_ValidTill.Length==0 || _ValidTill.Equals("20500101"))
					return _ValidTill;
				else
					return  Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_ValidTill).AddDays(-1d));
			}
			set
			{
				if(value==null || value.Length==0 || value.Equals("20500101"))
					_ValidTill=value;
				else
					_ValidTill= Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(value).AddDays(1d));
			}
		}

		//для приложения данные берем из договора
		public string _Valyuta
		{
			get
			{
				//if(_VidVzaimoraschetov.Length==0) return "";
				if(this is Prilozhenie && _VidVzaimoraschetov.Equals("0")) //Если это приложение и вид взаиморасчетов по договору то валюта берется из договора
				{
//					if(((Prilozhenie)this)._Dogovor.Length==0)
//						throw new Log.DetailedException("Отсутствует связь приложения с договором! Код приложения: "+this._ID,null,"",false);
//					else
//					{
//						if(((Prilozhenie)this).Dogovor.DataUnavailable)
//							throw new Exception("Попытка получить валюту у договора без электронной формы! Код договора: "+((Prilozhenie)this)._Dogovor);
						return ((Prilozhenie)this).Dogovor._Valyuta;
//					}
				}

				return ValyutaField==null?"":GetPropData(ValyutaField);
			}
			set
			{
				SetProp(ValyutaField,value);
			}
		}

		public string _VidVzaimoraschetov //всегда берётся из договора
		{
			get
			{
				if(this is Prilozhenie)
				{
					if(((Prilozhenie)this)._Dogovor.Length==0) //нет связи с договором
						throw new Log.DetailedException("Отсутствует связь приложения с договором! Код приложения: "+this._ID,null,false);
					else
					{
						if(((Prilozhenie)this).Dogovor.DataUnavailable)
							throw new Exception("Попытка получить вид взаиморасчета у договора без электронной формы! Код договора: "+((Prilozhenie)this)._Dogovor);

						return ((Prilozhenie)this).Dogovor._VidVzaimoraschetov;
					}
				}

				return VidVzaimoraschetovField==null?"":GetPropData(VidVzaimoraschetovField);
			}
			set
			{
				SetProp(VidVzaimoraschetovField,value);
			}
		}

		public string _UE
		{
			get
			{
				if(this is Prilozhenie && _VidVzaimoraschetov.Equals("0")) //если вид взаиморасчетов есть значит у договора есть эл.форма
				{
//					if(((Prilozhenie)this)._Dogovor.Length==0)
//						return "";
//					else
						return ((Prilozhenie)this).Dogovor._UE;
				}
				return UEField==null?"":GetPropData(UEField);
			}
			set
			{
				SetProp(UEField,"1".Equals(value)?"1":"0");
			}
		}

		public override string _BudgetLine
		{
			get
			{
				if(this is Prilozhenie)
				{
					if(((Prilozhenie)this)._Dogovor.Length==0)
						return "";
					else
						return ((Prilozhenie)this).Dogovor._BudgetLine;
				}

				return BudgetLineField==null?"":GetPropData(BudgetLineField);
			}
			set
			{
				SetProp(BudgetLineField,value);
			}
		}

//---------------------------------------------------------------
		public string _Formula				{get{return FormulaField==null?"":GetPropData(FormulaField);}						set{SetProp(FormulaField,value);}}
		public string _FormulaDescr			{get{return FormulaDescrField==null?"":GetPropData(FormulaDescrField);}				set{SetProp(FormulaDescrField,value);}}
		public string _NameRus				{get{return NameRusField==null?"":GetPropData(NameRusField);}						set{SetProp(NameRusField,value);}}
		public string _NameEng				{get{return NameEngField==null?"":GetPropData(NameEngField);}						set{SetProp(NameEngField,value);}}
		public string _Kurator				{get{return KuratorField==null?"":GetPropData(KuratorField);}						set{SetProp(KuratorField,value);}}
		public string _Summa				{get{return SummaField==null?"":GetPropData(SummaField);}							set{SetProp(SummaField,value);}}
        public string _EmplPerson1          {get{return EmplPerson1Field == null ? "" : GetPropData(EmplPerson1Field); }        set{SetProp(EmplPerson1Field, value);}}
		public string _EmplPerson2			{get{return EmplPerson2Field==null?"":GetPropData(EmplPerson2Field);}				set{SetProp(EmplPerson2Field,value);}}
        public string _Person1              {get{return Person1Field == null ? "" : GetPropData(Person1Field); }                set{SetProp(Person1Field, value);}}
        public string _Person2              {get {return Person2Field == null ? "" : GetPropData(Person2Field); }               set{SetProp(Person2Field, value);}}
        public string _Sklad1               {get { return Sklad1Field == null ? "" : GetPropData(Sklad1Field); }                set{SetProp(Sklad1Field, value);}}
        public string _Sklad2               {get { return Sklad2Field == null ? "" : GetPropData(Sklad2Field); }                set{SetProp(Sklad2Field, value);}}
        public string _PostEmplPerson1		{get{return PostEmplPerson1Field==null?"":GetPropData(PostEmplPerson1Field);}		set{SetProp(PostEmplPerson1Field,value);}}
		public string _PostEmplPerson2		{get{return PostEmplPerson2Field==null?"":GetPropData(PostEmplPerson2Field);}		set{SetProp(PostEmplPerson2Field,value);}}
		public string _PayerBankCommissions	{get{return PayerBankCommissionsField==null?"":GetPropData(PayerBankCommissionsField);}
			set
			{
				if(value==null || value.Length==0)
					SetProp(PayerBankCommissionsField,((int)PayerBankCommissions.Payer).ToString());
				else if(!(value.Equals(((int)PayerBankCommissions.Payer).ToString()) || value.Equals(((int)PayerBankCommissions.Recipient).ToString()) || value.Equals(((int)PayerBankCommissions.HalfAndHalf).ToString())))
					throw new Exception("Неверно указан плательщик банковских комиссий: "+value);
				else
					SetProp(PayerBankCommissionsField,value);
			}
		}


		/// <summary>
		/// Номер контракта пока не известен
		/// </summary>
		public string _NumberOptions		{get{return NumberOptionsField==null?"":GetPropData(NumberOptionsField);}			set{SetProp(NumberOptionsField,value);}}


		public bool UE {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_UE);}}
		public DateTime ValidFrom	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_ValidFrom);}}
		public DateTime ValidTill	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_ValidTill);}}
		public DateTime ValidOn		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_ValidOn);}}

		public string NameRus
		{
			get { return _NameRus.Trim().Length>0?_NameRus:this.Type.Name; }
		}

		public string NameEng
		{
			get { return _NameEng; }
		}

		public string NameRusFull
		{
			get
			{
				System.Text.StringBuilder b = new System.Text.StringBuilder();
				b.Append(NameRus);
				if (_Number.Length>0) b.Append(" № " + _Number);
				if (_Date.Length>0) b.Append(" от " + Date.ToString("dd.MM.yyyy"));

				return b.ToString();
			}
		}

		public string NameEngFull
		{
			get
			{
				System.Text.StringBuilder b = new System.Text.StringBuilder();
				b.Append(NameEng);
				if (_Number.Length>0) b.Append(" № " + _Number);
				if (_Date.Length>0) b.Append(" dd " + Date.ToString("dd.MM.yyyy"));

				return b.ToString();
			}
		}


		public string FormulaDescr
		{
			get { return this._FormulaDescr; }
		}

		public bool ValidTillUnlimited
		{
			get { return _ValidTill.Equals("20500101"); }
			set
			{
				if(value) _ValidTill="20500101";
				else _ValidTill="";
			}
		}
		public bool ValidTillUnlimitedForbidden
		{
			get
			{
				return ValidTillField.FieldType._ID!="51"; //IsRequired;
			}
		}

		
		public bool IsValidAt(DateTime date)
		{
			bool res;
			switch(GetValidAtStatus(date))
			{
				case ValidAtStatuses.Undecidable:
					throw new Exception("Некорректно указан срок действия договора (или приложения) с кодом "+_ID);
				case ValidAtStatuses.Valid:
					res = true;
					break;
				default:
					res = false;
					break;
			}
			return res;
		}


		public ValidAtStatuses GetValidAtStatus(DateTime date)
		{
			if( Type.ChildOf( Kesco.Lib.Web.DocTypes.DocType._Dogovor ) || Type.ChildOf( Kesco.Lib.Web.DocTypes.DocType._Prilozhenie ))
			{
				if(DataUnavailable) return ValidAtStatuses.NotValid;
				if(_ValidFrom.Length==0||_ValidTill.Length==0) return ValidAtStatuses.Undecidable;
				if(date<ValidFrom) return ValidAtStatuses.NotValidYet;
				if(!ValidTillUnlimited&&date>=ValidTill) return ValidAtStatuses.NotValidAlready;
			}
			return ValidAtStatuses.Valid;
		}

		public V2.Resources.Currency Valyuta	{get{return _Valyuta.Length==0?null:new V2.Resources.Currency(_Valyuta);}}
		public Kesco.Lib.Web.Corporate.Employee Kurator	{get{return _Kurator.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_Kurator);}}
		public PayerBankCommissions PayerBankCommissions
		{
			get{return _PayerBankCommissions.Length==0?PayerBankCommissions.Payer:(PayerBankCommissions)int.Parse(_PayerBankCommissions);}
			set{_PayerBankCommissions=((int)value).ToString();}
		}


		/// <summary>
		/// Прайс-лист
		/// </summary>
		public string _PriceList
		{
			get
			{
				if(PriceListField==null) return "";
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(PriceListField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				_SetBaseDocs(PriceListField._ID,value); // присваеваем пустую строку или единственное значение
			}
		}
		public V2.Docs.Dogovora.PriceList PriceList {get{return _PriceList.Length==0?null:new V2.Docs.Dogovora.PriceList(_PriceList);}}


		protected override Kesco.Lib.Web.DocTypes.DocType GetType4StructureRetrieving()
		{
			string _type= _Type;

			if(_type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie))
			{
				Prilozhenie prl = new Prilozhenie(_ID);
				if(prl._Dogovor.Length==0) throw new Exception("Приложение "+_ID+" не содержит ссылки на договор");
				_type = prl.Dogovor._Type;
			}
			return new Kesco.Lib.Web.DocTypes.DocType(_type);
		}


		/// <summary>
		/// возвращает последнее действующее приложение, если такого не найдено - договор, если он действует
		/// </summary>
		/// <returns></returns>
		public Dogovor GetActual(DateTime dt)
		{
			DsoDoc dso = new DsoDoc();
			dso.LinkedDoc.Add(ID,FOptItemFlags.DirectChildOf);
			dso.LinkedDoc.Enabled=true;

			dso.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie),FOptItemFlags.Equals);
			dso.Type.Enabled=true;

			dso.EForm.Exists.Enabled=true;

			DataTable tbl = new DataTable();
			//Env.Docs.Find(dso.CmdText + " OPTION (MAXDOP 1)",tbl);
            Env.Docs.Find(dso.CmdText, tbl);

			Dogovor d=null;
			Dogovor d0;

			//StringBuilder b=new StringBuilder();

			foreach(DataRow row in tbl.Rows)
			{
				d0=new Dogovor(row[0].ToString());
				d0.Populate(row,DefaultMapping);
			//	b.AppendFormat("{0} {1} {2} ",d0._ID,d0._ValidFrom,d0._ValidTill);
			//	b.AppendFormat("${0}${1}$ ",d0.IsValidAt(dt), (d!=null?d._ValidFrom:"???"));
				if(d0.IsValidAt(dt)&&(d==null||d.Date<d0.Date))
				{
					d=d0;
					//b.AppendFormat("\nset {0}",d._ID);
				}
			}
			//throw new Exception(b.ToString());

			if(d==null)
			{
				//if(!IsValidAt(dt)) return null;
				d=this;
			}

			return d;
		}


		public Dogovor(string id):base(id)
		{
		}

		#region Работа с формулой пересчета валюты оплаты в валюту взаиморасчетов
		public DataView GetListFormul()
		{
			DataTable dt=new DataTable();
			dt.Columns.Add("Формула",typeof(string));
			dt.Columns.Add("ФормулаНаименование",typeof(string));

			DataTable dt2=new DataTable();
			string sql="SELECT КодКлассификатораБукв,ВалютаРП FROM Валюты WHERE КодВалюты<>183 ORDER BY КодВалюты";
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find(sql,dt2);
			foreach (DataRow r in dt2.Rows)
				dt.Rows.Add(new object[]{"КурсЦБРФ("+r["КодКлассификатораБукв"]+",","Курс "+r["ВалютаРП"]+" в ЦБРФ"});

			DataView dv=new DataView(dt);
			return dv;
		}


		#region формулы

		private DateTime DatePayment=DateTime.MinValue,
						 DateTrade=DateTime.MinValue,
						 DatePredoplata=DateTime.MinValue,
						 DateUniversal=DateTime.MinValue;

		object Plus(object x,object y)
		{
			if(x is decimal)
				return (decimal)x+(decimal)y;
			else
				return (DateTime)x+TimeSpan.FromDays((double)(decimal)y);
		}

		object Minus(object x,object y)
		{
			if(x is decimal)
				return (decimal)x-(decimal)y;
			else
			{
				if((DateTime)x==DateTime.MinValue) return DateTime.MinValue;
				return (DateTime)x-TimeSpan.FromDays((double)(decimal)y);
			}
		}
		decimal Multiply(decimal x,decimal y){return x*y;}
		decimal Devide(decimal x,decimal y){return x/y;}
		decimal Percent(decimal val,decimal percent,decimal PlusMinus)
		{
			if(PlusMinus==1m)
				return val*(1+percent/100);
			else
				return val*(1-percent/100);
		}

		object MIN(params object []val)
		{
			System.Collections.ArrayList ar=new ArrayList(val);
			ar.Sort();
			return ar[0];
		}

		object MAX(params object []val)
		{
			System.Collections.ArrayList ar=new ArrayList(val);
			ar.Sort();
			return ar[ar.Count-1];
		}

		object AVG(params decimal []val)
		{
			if(val.Length==0) return 0m;
			decimal rez=0m;
			for(int i=0;i<val.Length;i++)
				rez+=val[i];

			return  rez/val.Length;
		}

		decimal КурсЦБРФ(string Valuta,DateTime Date)
		{
			if(DateUniversal!=DateTime.MinValue)
				Date=DateUniversal;

			if(Date==DateTime.MinValue)
				throw new Exception("Неврено указана дата в формуле расчета у.е.");

			Valuta=Valuta.ToUpper().Trim();
			V2.Resources.Currency cur=V2.Resources.Currency.GetCurrencyByName(Valuta);
			if(cur == null)
				throw new Exception("Неправильно записана валюта: "+Valuta);

			return cur.GetKursCbrf(Date);
		}

		private DateTime НачалоКвартала(DateTime Date)
		{
			switch (Date.Month)
			{
				case 1:
				case 2:
				case 3:
					return new DateTime(Date.Year,1,1);
				case 4:
				case 5:
				case 6:
					return new DateTime(Date.Year,4,1);
				case 7:
				case 8:
				case 9:
					return new DateTime(Date.Year,7,1);
				default:
					return new DateTime(Date.Year,10,1);
			}
		}

		private DateTime ДатаОплаты()
		{
			if(DatePayment==DateTime.MinValue && this.DateUniversal==DateTime.MinValue)
				throw new Exception("Не передана дата оплаты для определения коэффициента пересчета у.е.");
			return DatePayment;
		}

		private DateTime ДатаРеализации()
		{
			if(DateTrade==DateTime.MinValue && this.DateUniversal==DateTime.MinValue)
				throw new Exception("Не передана дата реализации для определения коэффициента пересчета у.е.");
			return DateTrade;
		}

		private DateTime ДатаСчета()
		{
			if(DatePredoplata==DateTime.MinValue && this.DateUniversal==DateTime.MinValue)
				throw new Exception("Не передана дата счета для определения коэффициента пересчета у.е.");
			return DatePredoplata;
		}

		private decimal Kotirovka(string s)
		{
			return 0m;
		}

		#endregion

		object Exec(string f)
		{
			object rez=null;
			int ind=f.IndexOf('(');

			string fName=f.Substring(0,ind);

			if(f[f.Length-1]!=')')
				throw new Exception("Нет закрывающей скобочки для функции "+fName);

			System.Reflection.MethodInfo mf=this.GetType().GetMethod(fName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.FlattenHierarchy);

			if (mf == null)
				mf=this.GetType().BaseType.GetMethod(fName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

			if(mf!=null)
			{
				ArrayList args=new ArrayList(); //10mf.GetParameters().Length
				string strArg=f.Substring(ind+1,f.Length-ind-2); //уберем первую и последнюю скобочки

				string p="";
				int index=0,colArg=0;

				for(int j=0;j<strArg.Length;j++)
				{
					char x=strArg[j];
					p+=x;
					if(x=='(') index++;
					if(x==')') index--;

					if(index==0 && (strArg[j]==',' || j==strArg.Length-1)) // (запятой разделяем аргументы функции) или конец строки аргументов
					{
						if(strArg[j]==',')
							p=p.Remove(p.Length-1,1);

						if(p.IndexOf('(')!=-1) //если аргумент содержит скобочку, значит это функция
							args.Add(Exec(p));
						else
						{
							if(System.Text.RegularExpressions.Regex.IsMatch(p,@"(^\d+(\,|\.)\d+$)|(^\d+(\,|\.)$)|(^(\,|\.)\d+$)|(^\d+$)"))
								args.Add(decimal.Parse(p.Replace('.',',')));
							else
								args.Add(p);
						}

						colArg++;
						p="";
					}

				}


//				if(colArg!=mf.GetParameters().Length)
//				{
//					throw new Exception("Неверное количество аргументов для функции "+fName+@".
//											Используется "+colArg+" вместо положенных "+mf.GetParameters().Length.ToString());
//				}

				try
				{
					if(mf.Name.Equals("MIN"))
						rez=MIN(args.ToArray());
					else if(mf.Name.Equals("MAX"))
						rez=MAX(args.ToArray());
					else if(mf.Name.Equals("AVG"))
						rez=AVG((decimal[])args.ToArray(typeof(decimal)));
					else
						rez=mf.Invoke(this,args.ToArray());
				}
				catch(Exception ex)
				{
					throw new Exception(ex.InnerException.Message);
				}
			}
			else
				throw new Exception("Неизвестная функция "+fName);

			return rez;
		}

		string DeleteBrackets(string x)
		{
			if(x.Length<2) return x;
			if(x[0]=='(' && x[x.Length-1]==')')
			{
				x=x.Substring(1,x.Length-2);
				if(x.Length>0 && x[0]=='(') x=DeleteBrackets(x);
			}
			return x;
		}

		string ReplacePercent(string f,string opName)
		{
			int ind=f.IndexOf('%');
			int endRight=ind+1;
			if(ind!=-1)
			{
				string rez="";

				//найдем левый операнд
				int index=0; //индекс скобочки
				int startLeft=0;
				for(int j=ind-1;j>0;j--)
				{
					if(f[j]=='(') index--;
					if(f[j]==')') index++;
					if(index==0)
					{
						if(j==0) //если дальше идти не куда
							startLeft=0;
						else
						{
							if(char.IsLetterOrDigit(f[j-1]) || f[j-1]=='.')
								while(j>0 && (char.IsLetterOrDigit(f[j-1]) || f[j-1]=='.'))
									j--;

							startLeft=j;
							break;
						}

					}
				}
				string Percent=f.Substring(startLeft,ind-startLeft);
				//---------------------------

				//найдем левый операнд до + или -
				if(!(f[startLeft-1]=='+' || f[startLeft-1]=='-'))
					throw new Exception("Ошибка в записи процента");

				char PlusMinus=f[startLeft-1]=='+'?'1':'0';
				ind=startLeft-1;
				startLeft=0;

				for(int j=ind-1;j>0;j--)
				{
					if(f[j]=='(') index--;
					if(f[j]==')') index++;
					if(index==0)
					{
						if(j==0) //если дальше идти не куда
							startLeft=0;
						else
						{
							if(char.IsLetterOrDigit(f[j-1]) || f[j-1]=='.')
								while(j>0 && (char.IsLetterOrDigit(f[j-1]) || f[j-1]=='.'))
									j--;

							startLeft=j;
							break;
						}

					}
				}
				string LeftOperand=f.Substring(startLeft,ind-startLeft);
				//--------------------


				string Func=opName+"("+DeleteBrackets(LeftOperand)+","+DeleteBrackets(Percent)+","+PlusMinus+")";

				rez=(startLeft>0?f.Substring(0,startLeft):"")+Func+((endRight==f.Length)?"":f.Substring(endRight,f.Length-endRight));

				if(rez.IndexOf('%')>0)
					rez=ReplacePercent(rez,opName);
				return rez;

			}
			else
				return f;
		}

		string ReplaceOperator(string f,string opName,char opSymbol)
		{
			int ind=f.IndexOf(opSymbol);
			if(ind>0)
			{
				string rez="";

				//найдем левый операнд
				int index=0; //индекс скобочки
				int startLeft=0;
				for(int j=ind-1;j>0;j--)
				{
					if(f[j]=='(') index--;
					if(f[j]==')') index++;
					if(index==0)
					{
						if(j==0) //если дальше идти не куда
							startLeft=0;
						else
						{
							if(char.IsLetterOrDigit(f[j-1]) || f[j-1]=='.')
								while(j>0 && (char.IsLetterOrDigit(f[j-1]) || f[j-1]=='.'))
									j--;

							startLeft=j;
							break;
						}

					}
				}


				string LeftOperand=f.Substring(startLeft,ind-startLeft);

				//Найдем правый операнд
				string RightOperand="";
				index=0;
				int endRight=ind;
				endRight++;
				if(endRight>=f.Length)
					throw new Exception("Ошибка в формуле.");

				if(f[endRight]=='(') //если выражение в скобках
				{
					do
					{
						if(f[endRight]=='(') index++;
						if(f[endRight]==')') index--;
						endRight++;
					}while(endRight<f.Length && index>0);

				}
				else if(char.IsLetter(f[endRight])) //если функция
				{
					while(endRight<f.Length	&& char.IsLetterOrDigit(f[endRight]))
						endRight++;
					//дошли до конца названия функции

					string fName=f.Substring(ind+1,endRight-ind-1);

					if(endRight==f.Length)
						throw new Exception("Неизвестная строковая константа: "+ fName);


					//теперь добавим аргументы функции
					if(f[endRight]=='(')
					{
						do
						{
							if(f[endRight]=='(') index++;
							if(f[endRight]==')') index--;
							endRight++;
						}while(endRight<f.Length && index>0);

					}

				}
				else if(char.IsDigit(f[endRight]) || f[endRight]=='.') //число
				{
					while(endRight<f.Length && (char.IsDigit(f[endRight]) || f[endRight]=='.'))
						endRight++;
				}


				RightOperand=f.Substring(ind+1,endRight-ind-1);

				//Выполним замену оператора функцией
				string Func=opName+"("+DeleteBrackets(LeftOperand)+","+DeleteBrackets(RightOperand)+")";

				rez=(startLeft>0?f.Substring(0,startLeft):"")+Func+((endRight==f.Length)?"":f.Substring(endRight,f.Length-endRight));

				if(rez.IndexOf(opSymbol)>0)
					rez=ReplaceOperator(rez,opName,opSymbol);

				return rez;
			}
			else
				return f;
		}


		private decimal _GetCoefUe2Valuta()
		{
//			if(_Formula.Trim().Length==0)
//			{
//				if(this._Valyuta.Equals("183"))
//					return 1m;
//				else
//				{
//					V2.Resources.Currency cur=new V2.Resources.Currency(this._Valyuta);
//					return cur.GetKursCbrf(Date);
//				}
//			}


			try
			{
				return decimal.Parse(_Formula.Replace('.',','));
			}
			catch{}

			string f=_Formula.Replace(" ","");
			f=f.Replace("ДатаОплаты","ДатаОплаты()");
			f=f.Replace("ДатаРеализации","ДатаРеализации()");
			f=f.Replace("ДатаСчета","ДатаСчета()");
			f=ReplacePercent(f,"Percent");
			f=ReplaceOperator(f,"Multiply",'*');
			f=ReplaceOperator(f,"Devide",'/');
			f=ReplaceOperator(f,"Minus",'-');
			f=ReplaceOperator(f,"Plus",'+');


			return  Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)Exec(f),8);

		}

		public bool ValidateFormula(string formula)
		{
			string f=formula.Replace(" ","");

			bool rez=true;
			try
			{
				f=f.Replace("ДатаОплаты","ДатаОплаты()");
				f=f.Replace("ДатаРеализации","ДатаРеализации()");
				f=f.Replace("ДатаСчета","ДатаСчета()");
				f=ReplacePercent(f,"Percent");
				f=ReplaceOperator(f,"Multiply",'*');
				f=ReplaceOperator(f,"Devide",'/');
				f=ReplaceOperator(f,"Minus",'-');
				f=ReplaceOperator(f,"Plus",'+');
				Exec(f);
			}
			catch
			{
				rez=false;
			}
			return rez;
		}

		public decimal GetCoefUe2Valuta(DateTime Date)
		{
			if (!UE) return 1M;
			this.DateUniversal=Date;
			return _GetCoefUe2Valuta();
		}
		public decimal GetCoefUe2Valuta(DateTime DatePayment,DateTime DateTrade)
		{
			if (!UE) return 1M;
			this.DatePayment=DatePayment;
			this.DateTrade=DateTrade;
			return _GetCoefUe2Valuta();
		}
		public decimal GetCoefUe2Valuta(DateTime DatePayment,DateTime DateTrade,DateTime DatePredoplata)
		{
			if (!UE) return 1M;
			this.DatePayment=DatePayment;
			this.DateTrade=DateTrade;
			this.DatePredoplata=DatePredoplata;
			return _GetCoefUe2Valuta();
		}

//		public void GetKursKratnostUE(DateTime Date,out decimal Kurs,out int Kratnost)
//		{
//			Kratnost=1;
//			Kurs=GetCoefUe2Valuta(Date);
//			while(Kurs<100000 && (Kurs-decimal.Truncate(Kurs)).ToString().TrimEnd('0').Length>6)
//			{
//				Kurs*=10;
//				Kratnost*=10;
//			}
//			Kurs= Kesco.Lib.Web.ConvertExtention.Convert.Round(Kurs,8);
//		}

		#endregion

		

	    public class Parameter : Entity
	    {
            static StringDictionary defaultMapping;
            public static StringDictionary DefaultMapping { get { return defaultMapping; } }

            /// <summary>
            /// Код документа
            /// </summary>
            public string _Doc { get { return GetProp("iddoc"); } set { SetProp("iddoc", value); } }
            public Dogovor Doc { get { return _Doc.Length == 0 ? null : new Dogovor(_Doc); } }

            public string _OsnType { get { return GetProp("osntype"); } set { SetProp("osntype", value); } }
            public DocTypes.DocType OsnType { get { return _OsnType.Length == 0 ? null : new DocTypes.DocType(_OsnType); } }

            public string _Autopay { get { return GetProp("autopay"); } set { SetProp("autopay", value); } }
            public string _SummaAbonPay { get { return GetProp("summa"); } set { SetProp("summa", value); } }

            public string _DayDoc { get { return GetProp("daydoc"); } set { SetProp("daydoc", value); } }
            public string _DayPay { get { return GetProp("daypay"); } set { SetProp("daypay", value); } }

            public string _KuratorSend { get { return GetProp("kuratorsend"); } set { SetProp("kuratorsend", value); } }

            public string _Template { get { return GetProp("template"); } set { SetProp("template", value); } }

            /// <summary>
            /// Изменил
            /// </summary>
            public string _Editor { get { return GetProp("editor"); } }
            public Kesco.Lib.Web.Corporate.Employee Editor { get { return _Editor.Length == 0 ? null : new Kesco.Lib.Web.Corporate.Employee(_Editor); } }

            /// <summary>
            /// Изменено
            /// </summary>
            public string _Edited { get { return GetProp("edited"); } }
            public DateTime Edited { get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Edited); } }

            public override void Load()
            {
                DataTable dt = new DataTable();
                Env.Docs.Find("SELECT * FROM ДокументыДоговораОказанияУслуг WHERE КодДокументаДоговораОказанияУслуг=" + _ID, dt);
                if (dt.Rows.Count == 1) Populate(dt.Rows[0], DefaultMapping);
                else props[strPropUnavailable] = strValTrue;
            }

            static Parameter()
			{
				defaultMapping=new StringDictionary();
                defaultMapping.Add("КодДокументаДоговораОказанияУслуг", "iddoc");
                defaultMapping.Add("КодТипаДокументаОснованияАвтооплаты", "osntype");
                defaultMapping.Add("Автооплата", "autopay");
                defaultMapping.Add("СуммаАбонентскойПлаты", "summa");

                defaultMapping.Add("ДеньМесяцаПолученияДокументов", "daydoc");
                defaultMapping.Add("ДеньМесяцаОплатыПоДоговору", "daypay");
                defaultMapping.Add("ОповещениеКуратора", "kuratorsend");
                defaultMapping.Add("ШаблонОписанияСлужебкиНаОплату", "template");
				defaultMapping.Add("Изменил","editor");
				defaultMapping.Add("Изменено","edited");
			}

            public Parameter(string id)
                : base(id, "Parameter", Env.Docs)
            {
                LongLiver = true;
            }
           
	    }

	    public class Position: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping{get{return defaultMapping;}}


			/// <summary>
			/// Код документа
			/// </summary>
			public string _Doc	{get{return GetProp("iddoc");} set{ SetProp("iddoc",value);}}
			public Dogovor Doc {get{return _Doc.Length==0?null:new Dogovor(_Doc);}}

			/// <summary>
			/// Ресурс
			/// </summary>
			public string _Resource		{get{return GetProp("resource");}set{ SetProp("resource",value);}}
			public Resources.Resource Resource {get{return _Resource.Length==0?null:new Resources.Resource(_Resource);}}

			/// <summary>
			/// Единица измерения
			/// </summary>
			public string _Unit	{get{return GetProp("unit");}set{ SetProp("unit",value);}}
			public Resources.Unit Unit {get{return _Unit.Length==0?null:new Resources.Unit(_Unit);}}

			/// <summary>
			/// Точность
			/// </summary>
			public string _Scale	{get{return GetProp("scale");}set{ SetProp("scale",value);}}
			public int Scale	{get {return _Scale.Length==0?0:int.Parse(_Scale);}}

			/// <summary>
			/// Количество
			/// </summary>
			public string _Kolichestvo	{get{return GetProp("kolichestvo");}set{ SetProp("kolichestvo",value);}}
			public double Kolichestvo	{get {return _Kolichestvo.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo);}}

			/// <summary>
			/// Цена
			/// </summary>
			public string _Cost	{get{return GetProp("cost");}set{ SetProp("cost",value);}}
			public decimal Cost	{get {return _Cost.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Cost);}}

			/// <summary>
			/// Формула Цены
			/// </summary>
			public string _PriceFormula	{get{return GetProp("priceFormula");}set{ SetProp("priceFormula",value);}}

			/// <summary>
			/// Формула Цены в XML
			/// </summary>
			public string _PriceFormulaXML	{get{return GetProp("priceFormulaXML");}set{ SetProp("priceFormulaXML",value);}}

			/// <summary>
			/// Тип опциона (продавца, покупателя)
			/// </summary>
			public string _OptionType {get{return GetProp("optionType");}set{ SetProp("optionType",value);}}

			/// <summary>
			/// Опцион
			/// </summary>
			public string _Option {get{return GetProp("option");}set{ SetProp("option",value);}}

			/// <summary>
			/// Скидка
			/// </summary>
			public string _Discount	{get{return GetProp("discount");}set{ SetProp("discount",value);}}

			/// <summary>
			/// Наценка
			/// </summary>
			public string _Premium	{get{return GetProp("premium");}set{ SetProp("premium",value);}}

			/// <summary>
			/// Сумма
			/// </summary>
			public string _Summa	{get{return GetProp("summa");}set{ SetProp("summa",value);}}
			public decimal Summa	{get {return ((_Summa.Length>0)?Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Summa):0);}}

			/// <summary>
			/// Ставка НДС
			/// </summary>
			public string _RateVAT		{get{return GetProp("rateVAT");}set{ SetProp("rateVAT",value);}}
			public V2.StavkaNds RateVAT {get{return _RateVAT.Length==0?null:new V2.StavkaNds(_RateVAT);}}

			/// <summary>
			/// Изменил
			/// </summary>
			public string _Editor		{get{return GetProp("editor");}}
			public Kesco.Lib.Web.Corporate.Employee Editor {get{return _Editor.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_Editor);}}

			/// <summary>
			/// Изменено
			/// </summary>
			public string _Edited		{get{return GetProp("edited");}}
			public DateTime Edited		{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Edited);}}

			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT p.* FROM vwПозицииДоговоров p INNER JOIN Справочники.dbo.Ресурсы r ON p.КодРесурса=r.КодРесурса WHERE КодПозицииДоговора="+_ID+" ORDER BY РесурсРус",dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			static Position()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодПозицииДоговора","id");
				defaultMapping.Add("КодДокумента","iddoc");

				defaultMapping.Add("КодРесурса","resource");
				defaultMapping.Add("Точность","scale");

				defaultMapping.Add("Количество","kolichestvo");
				defaultMapping.Add("КодЕдиницыИзмерения","unit");
				defaultMapping.Add("Сумма","summa");

				defaultMapping.Add("Цена","cost");
				defaultMapping.Add("ФормулаЦены","priceFormula");
				defaultMapping.Add("ФормулаЦеныXML","priceFormulaXML");
				defaultMapping.Add("ТипОпциона","optionType");
				defaultMapping.Add("Опцион","option");
				defaultMapping.Add("Скидка","discount");
				defaultMapping.Add("Наценка","premium");

				defaultMapping.Add("СтавкаНДС","rateVAT");
				defaultMapping.Add("Изменил","editor");
				defaultMapping.Add("Изменено","edited");
			}


			public Position(string id):base(id,"PosUslug",Kesco.Lib.Web.DataObjectModel.Env.Docs)
			{
			}

           


			public void Calc(string Name)
			{
				switch(Name)
				{
					case "Kolichestvo":
						if(this.Kolichestvo==0 && this.Summa>0)
						{
							this._Summa="0";
							break;
						}
						if(this.Kolichestvo==0 && this.Summa==0 && this.Cost==0)
						{
							break;
						}
						else
						{
							this._Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((this.Kolichestvo==0)?1:this.Kolichestvo, 0);
							this._Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Math.Round(this.Kolichestvo,this.Scale), Scale);

							if (this._Cost=="" && this.Summa>0)
								this._Cost= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round((decimal)((double)this.Summa/this.Kolichestvo),4), 4);

							if (this._Cost.Length>0)
								this._Summa= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round((decimal)((double)this.Cost*this.Kolichestvo), Doc.Valyuta.UnitScale), Doc.Valyuta.UnitScale);
						}

						break;
					case "Cost": //изменение продукта, изменение цены, изменение количества
						if(this.Cost==0)
						{
							this._Summa="0";
							break;
						}
						else if(this.Kolichestvo==0 && this.Summa>0 && this.Cost>0)
						{
							this._Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round(this.Summa/this.Cost, this.Scale), this.Scale);
							Calc("Kolichestvo");
							break;
						}
						else if(this.Kolichestvo>0 || this.Summa>0)
						{
							Calc("Kolichestvo");
							break;
						}
						else
							break;

					case "Summa"://изменение суммы и перерасчет
						if(this.Summa==0)
						{
							this._Cost="0";
							break;
						}
						if(this.Kolichestvo>0 && this.Summa>0)
						{
							this._Summa= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round(this.Summa, Doc.Valyuta.UnitScale), Doc.Valyuta.UnitScale);
							this._Cost= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round((decimal)((double)this.Summa/this.Kolichestvo), 4), 4);
						}
						else if(this.Kolichestvo>0 && this.Cost>0)
							Calc("Kolichestvo");
						else if(this.Kolichestvo==0 && this.Summa>0 && this.Cost>0)
							this._Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round(this.Summa/this.Cost, this.Scale), this.Scale);

						break;
				}

			}
		}

		#region Склады по договору
		public string _Stores {get{return GetProp("stores",new Kesco.Lib.Web.Entities.LoadDelegate(LoadStores));}}

	    private V2.Persons.Sklad2 store1;
        private V2.Persons.Sklad2 store2;
        public V2.Persons.Sklad2 Store1 { get { return LoadStore1(); } }
        public V2.Persons.Sklad2 Store2 { get { return LoadStore2(); } }

	    public V2.Persons.Sklad2[] Stores
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Stores);
				V2.Persons.Sklad2[] arr = new V2.Persons.Sklad2[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new V2.Persons.Sklad2(col[i]);
				return arr;
			}
		}

        private V2.Persons.Sklad2 LoadStore1()
        {
            if (_Sklad1.Length == 0) return null;
            if (store1 != null) return store1;
            DataTable dt = new DataTable();
            store1 = new V2.Persons.Sklad2(_Sklad1);
            return store1;
        }

        private V2.Persons.Sklad2 LoadStore2()
        {
            if (_Sklad2.Length == 0) return null;
            if (store2 != null) return store2;
            store2 = new V2.Persons.Sklad2(_Sklad2);
            return store2;
        }

		public void LoadStores()
		{
		    if (_ID.Length == 0)
		    {
		        props["stores"] = "";
		        return;
		    }
		    DataTable dt = new DataTable();
			Env.Persons.Find("SELECT КодСклада FROM vwСклады (nolock) WHERE КодДоговора="+_ID,dt);

			V2.Persons.Sklad2 pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
                if (dt.Rows[i]["КодСклада"].Equals(DBNull.Value)) continue;
				pos=new V2.Persons.Sklad2(dt.Rows[i]["КодСклада"].ToString());
				pos.Populate(dt.Rows[i],V2.Persons.Sklad2.DefaultMapping);
				col.Add(pos._ID);
			}

			props["stores"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		#endregion

		#region Приложения к договору

		public string _Prilozheniya	{get{return _GetSequelDocs(Prilozhenie._DogovorField);}}

		public Prilozhenie[] Prilozheniya
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Prilozheniya);
				Prilozhenie[] arr = new Prilozhenie[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Prilozhenie(col[i]);
				return arr;
			}
		}

		#endregion

        #region Позиции

        public string _Parameters
        {
            get { return GetProp("parameters", new Kesco.Lib.Web.Entities.LoadDelegate(LoadParameters)); }
            set { SetProp("parameters", value); }
        }

        public Parameter[] Parameters
        {
            get
            {
                StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Parameters);
                Parameter[] arr = new Parameter[col.Count];
                for (int i = 0; i < col.Count; i++) arr[i] = new Parameter(col[i]);
                return arr;
            }
        }


        public string _Positions
		{
            get { return GetProp("positions", new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions)); }
			set{SetProp("positions",value);}
		}

		public Position[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				Position[] arr = new Position[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new Position(col[i]);
				return arr;
			}
		}


        public void LoadParameters()
        {
            DataTable dt = new DataTable();
            Env.Docs.Find("SELECT * FROM ДокументыДоговораОказанияУслуг WHERE КодДокументаДоговораОказанияУслуг=" + _ID, dt);

            Parameter pos;
            StringCollection col = new StringCollection();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                pos = new Parameter(dt.Rows[i]["КодДокументаДоговораОказанияУслуг"].ToString());
                pos.Populate(dt.Rows[i], Parameter.DefaultMapping);
                col.Add(pos._ID);
            }

            props["parameters"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
        }



		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find("SELECT * FROM vwПозицииДоговоров WHERE КодДокумента="+_ID,dt);

			Position pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new Position(dt.Rows[i]["КодПозицииДоговора"].ToString());
				pos.Populate(dt.Rows[i],Position.DefaultMapping);
				col.Add(pos._ID);
			}

			props["positions"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

		    LoadParameters();

		}


		bool insPos=true, delPos=true;
		protected override void RenderCmdTextSavePositions(StringWriter w)
        {
            Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

            #region Positions
            StringCollection del = ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
			StringCollection ins = ConvertExtention.Convert.Str2Collection(_Positions);		 //inserted
			

			//удаление
			delPos=true;
			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSavePositionDelete(w,_pos);
			if(!delPos)
				w.Write(")\n");

			//добавление
			insPos=true;
			foreach(string _pos in ins)
				if(!del.Contains(_pos))
					RenderCmdTextSavePositionInsert(w,_pos,p._CurrentEmployee);

			//обновление
			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSavePositionUpdate(w,_pos);

            #endregion

		    RenderCmdTextSaveParameres(w, p._CurrentEmployee);
        }

        public void RenderCmdTextSaveParameres(StringWriter w, string _CurrentEmployee)
	    {
            #region Parameters

            var del = ConvertExtention.Convert.Str2Collection(props.ContainsKey("parameters") ? props["parameters"] : ""); //deleted (по аналогии с тригерами)
            var ins = ConvertExtention.Convert.Str2Collection(_Parameters);		 //inserted

            delPos = true;
            //удаление
            foreach (string _pos in del)
                if (!ins.Contains(_pos))
                    RenderCmdTextSaveParameterDelete(w, _pos);
            if (!delPos)
                w.Write(")\n");

            //добавление
            insPos = true;
            foreach (string _pos in ins)
                if (!del.Contains(_pos))
                    RenderCmdTextSaveParameterInsert(w, _pos, _CurrentEmployee);

            //обновление
            foreach (string _pos in ins)
                if (del.Contains(_pos)) RenderCmdTextSaveParameterUpdate(w, _pos);

            #endregion
	    }

	    //-----------------------------------------
        void RenderCmdTextSaveParameterInsert(StringWriter w, string _position, string _CurrentEmployee)
        {
            modifiedCounter++;
            if (insPos)
                w.Write("\nINSERT ДокументыДоговораОказанияУслуг(КодДокументаДоговораОказанияУслуг, КодТипаДокументаОснованияАвтооплаты, Автооплата, СуммаАбонентскойПлаты, ДеньМесяцаПолученияДокументов, ДеньМесяцаОплатыПоДоговору, ОповещениеКуратора, ШаблонОписанияСлужебкиНаОплату)\n");
            else
                w.Write("\n UNION \n");

            insPos = false;
            Parameter pos = new Parameter(_position);
            w.Write("SELECT {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}",
                _ID,
                pos._OsnType.Length==0? DocTypes.DocType._ActUSL: pos._OsnType,
                pos._Autopay.Length==0? "0": pos._Autopay,
                pos._SummaAbonPay.Length==0 ? "0": pos._SummaAbonPay.Replace(",","."),
                pos._DayDoc,
                pos._DayPay, 
                pos._KuratorSend.Length == 0 ?"0": pos._KuratorSend,
                GetSqlLiteral(pos._Template)
                );
        }

        void RenderCmdTextSaveParameterUpdate(StringWriter w, string _position)
        {
            int n = 0; int colpos = -1; int pos = w.GetStringBuilder().Length;

            w.Write("\nUPDATE ДокументыДоговораОказанияУслуг SET");
            RenderCmdTextSaveParameterInsertUpdateParameters(w, ref colpos, ref n, _position);
            w.Write("\nWHERE КодДокументаДоговораОказанияУслуг=" + _position);

            if (n == 0) w.GetStringBuilder().Length = pos; //отменяем чего записали
            else modifiedCounter += n;
        }

        void RenderCmdTextSaveParameterInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
        {
            Parameter pos = new Parameter(_position);
            Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

            if (pos.IsPropModified("osntype")) RenderCmdTextParameter(w, ref colpos, ref n, "КодТипаДокументаОснованияАвтооплаты", pos._OsnType);
            if (pos.IsPropModified("autopay")) RenderCmdTextParameter(w, ref colpos, ref n, "Автооплата", pos._Autopay);
            if (pos.IsPropModified("summa")) RenderCmdTextParameter(w, ref colpos, ref n, "СуммаАбонентскойПлаты", ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(pos._SummaAbonPay),2));

            if (pos.IsPropModified("daydoc")) RenderCmdTextParameter(w, ref colpos, ref n, "ДеньМесяцаПолученияДокументов", pos._DayDoc);
            if (pos.IsPropModified("daypay")) RenderCmdTextParameter(w, ref colpos, ref n, "ДеньМесяцаОплатыПоДоговору", pos._DayPay);

            if (pos.IsPropModified("kuratorsend")) RenderCmdTextParameter(w, ref colpos, ref n, "ОповещениеКуратора", pos._KuratorSend);
            if (pos.IsPropModified("template")) RenderCmdTextParameter(w, ref colpos, ref n, "ШаблонОписанияСлужебкиНаОплату", pos._Template, "st"); 
           
            RenderCmdTextParameter(w, ref colpos, ref n, "Изменил", p._CurrentEmployee); //добавляем всегда
            RenderCmdTextParameter(w, ref colpos, ref n, "Изменено", "GetUTCDate()");	   //добавляем всегда

            n -= 2;
        }

        void RenderCmdTextSaveParameterDelete(StringWriter w, string _position)
        {
            if (delPos)
                w.Write("\nDELETE ДокументыДоговораОказанияУслуг WHERE КодДокументаДоговораОказанияУслуг IN (" + _position);
            else
                w.Write("," + _position);

            delPos = false;
            modifiedCounter++;
        }

        //------------------------------------------
		void RenderCmdTextSavePositionInsert(StringWriter w, string _position, string _CurrentEmployee)
		{
			modifiedCounter++;
			if(insPos)
				w.Write("\nINSERT vwПозицииДоговоров(КодДокумента, КодРесурса, Точность, Количество, КодЕдиницыИзмерения, Цена,	ФормулаЦены, ФормулаЦеныXML, ТипОпциона, Опцион, Скидка, Наценка,	Сумма, СтавкаНДС, Изменил, Изменено)\n");
			else
				w.Write("\n UNION \n");

			insPos=false;
			Position pos = new Position(_position);
			w.Write("SELECT @id, {0}, {1}, {2}, {3}, {4},	{5}, {6}, {7}, {8}, {9}, {10},	{11}, {12}, {13}, GetUTCDate()",
				pos._Resource,
				pos._Scale.Length==0?"NULL":pos._Scale,
				pos._Kolichestvo.Length==0?"NULL":pos._Kolichestvo,
				pos._Unit.Length==0?"NULL":pos._Unit,
				pos._Cost.Length==0?"NULL":pos._Cost,

				Entity.GetSqlLiteral( pos._PriceFormula ),
				pos._PriceFormulaXML.Length == 0 ? "NULL" : Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( pos._PriceFormulaXML ),
				pos._OptionType.Length == 0 ? "NULL" : pos._OptionType,
				pos._Option.Length == 0 ? "NULL" : pos._Option,
				pos._Discount.Length == 0 ? "NULL" : pos._Discount,
				pos._Premium.Length == 0 ? "NULL" : pos._Premium,

				pos._Summa.Length == 0 ? "NULL" : pos._Summa,
				pos._RateVAT.Length == 0 ? "1" : pos._RateVAT,
				_CurrentEmployee );
		}


		void RenderCmdTextSavePositionUpdate(StringWriter w, string _position)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwПозицииДоговоров SET");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииДоговора="+_position);

			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}

        void RenderCmdTextSavePositionDelete(StringWriter w, string _position)
        {
            if (delPos)
                w.Write("\nDELETE vwПозицииДоговоров WHERE КодПозицииДоговора IN (" + _position);
            else
                w.Write("," + _position);

            delPos = false;
            modifiedCounter++;
        }

		void RenderCmdTextSavePositionInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			Position pos = new Position(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");

			if(pos.IsPropModified("resource"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",pos._Resource);
			if(pos.IsPropModified("scale"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Точность",pos._Scale);
			if(pos.IsPropModified("kolichestvo"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",pos._Kolichestvo);

			if(pos.IsPropModified("unit"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",pos._Unit);
			if(pos.IsPropModified("cost"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Цена",pos._Cost);

			if(pos.IsPropModified("priceFormula")) RenderCmdTextParameter(w, ref colpos, ref n, "ФормулаЦены", pos._PriceFormula, "st"); //ФормулаЦены
			if(pos.IsPropModified("priceFormulaXML")) RenderCmdTextParameter(w, ref colpos, ref n, "ФормулаЦеныXML", pos._PriceFormulaXML, "st"); //ФормулаЦеныXML
			if(pos.IsPropModified("optionType")) RenderCmdTextParameter(w, ref colpos, ref n, "ТипОпциона", pos._OptionType); //Тип опциона
			if(pos.IsPropModified("option")) RenderCmdTextParameter(w, ref colpos, ref n, "Опцион", pos._Option); //Опцион
			if(pos.IsPropModified("discount")) RenderCmdTextParameter(w,ref colpos, ref n, "Скидка", pos._Discount, "st"); //Скидка
			if(pos.IsPropModified("premium")) RenderCmdTextParameter(w,ref colpos, ref n, "Наценка", pos._Premium, "st"); //Премия

			if(pos.IsPropModified("summa"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Сумма",pos._Summa);
			if(pos.IsPropModified("rateVAT"))	RenderCmdTextParameter(w,ref colpos,ref n,	"СтавкаНДС",pos._RateVAT);

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n -= 3;
		}


		

		#endregion

		public bool IsTransactionsExists()
		{
			if(_ID.Length==0 || this.DataUnavailable)
				return false;
			string rez=Env.Docs.ExecuteScalar("IF EXISTS (SELECT * FROM vwТранзакции WHERE КодДокументаДоговора = "+_ID+") SELECT 1 ELSE SELECT 0");
			return rez.Equals("1");
		}


		public bool IsSignedPrilogenieExists()
		{
			if(_ID.Length==0)
				return false;
			string sql=@"IF EXISTS (SELECT *
						FROM vwСвязиДокументов
						WHERE КодДокументаОснования = {0}
						AND EXISTS (SELECT * FROM vwДокументы WHERE КодТипаДокумента = 2324
								AND vwДокументы.КодДокумента = vwСвязиДокументов.КодДокументаВытекающего
									AND EXISTS (SELECT * FROM vwПодписиДокументов WHERE vwПодписиДокументов.КодДокумента = vwДокументы.КодДокумента)))
						SELECT 1 ELSE SELECT 0";

			string rez=Env.Docs.ExecuteScalar(String.Format(sql,_ID));
			return rez.Equals("1");
		}


		public override void FillTransaction(Transaction tran)
		{
			if (tran._PersonBefore.Length >0 && tran._PersonAfter.Length >0) return;
			tran._PersonBefore=_Person2;
			tran._PersonAfter=_Person1;

			tran._BusinessProjectBefore=tran.PersonBefore._BProject;
			tran._BusinessProjectAfter=tran.PersonAfter._BProject;
		}


		#region TextHTML

		void BarCode(TextWriter w)
		{
			w.Write("<tr>");
			w.Write("<td align='right'>");
			w.Write("<img border=0 src='barcode.ashx?id="+_ID+"'>");
			w.Write("<span style='WIDTH:25px'>&nbsp;</span>");
			w.Write("</td>");
			w.Write("</tr>");
		}

		void RWHeader(TextWriter w)
		{
			w.Write("<tr><td style='FONT-SIZE: 12pt;FONT-WEIGHT: bold;TEXT-ALIGN: center;'>ПРОТОКОЛ</td></tr>");
			w.Write("<tr><td style='FONT-SIZE: 12pt;FONT-WEIGHT: bold;TEXT-ALIGN: center;'>согласования отпускных цен</td></tr>");
			w.Write("<tr><td style='FONT-SIZE: 12pt;FONT-WEIGHT: bold;TEXT-ALIGN: center;'>между {0} и {1}</td></tr>",Person1.GetShortName(_ValidFrom),Person2.GetShortName(_ValidFrom));
			w.Write("<tr><td style='FONT-SIZE: 12pt;FONT-WEIGHT: bold;TEXT-ALIGN: center;'>действует с {0}</td></tr>",ValidFrom.ToString("dd MMMM yyyy"));
			w.Write("<tr style='height:20px'><td></td></tr>");
			w.Write("<tr><td>{0}</td></tr>",Valyuta.Name);
		}

		void RWBody(TextWriter w)
		{
			bool OneUnit=true;
			string _unit="";
			foreach(Position p in this.Positions)
			{
				if(_unit.Length==0)
				{
					_unit=p.Unit.Name;
					continue;
				}
				if(!_unit.Equals(p.Unit.Name))
				{
					OneUnit=false;
					break;
				}
			}


			w.Write("<tr><td>");
			w.Write("<table cellpadding='0' cellspacing='0' style='FONT-SIZE: 12pt; WIDTH: 18cm; BORDER-COLLAPSE: collapse;' border=1>");

			w.Write("<tr style='FONT-SIZE: 12pt;FONT-WEIGHT: bold;TEXT-ALIGN: center;' >");
			w.Write("<td>Ассортимент продукции</td>");
			w.Write("<td>Свободная отпускная цена с НДС");
			if(OneUnit)
				w.Write("<br>за {0}",_unit);
			w.Write("</td>");
			w.Write("</tr>");

			decimal PriceNDS=0m;
			foreach(Position pos in this.Positions)
			{
				w.Write("<tr>");
				w.Write("<td>{0}</td>",pos.Resource.Name);

				w.Write("<td align='right'>");
				if(pos._Cost.Length>0 && pos._RateVAT.Length>0)
				{
					PriceNDS=pos.Cost*(1+ Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos.RateVAT._Value));
					Lib.Web.DataObjectModel.Web.V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(PriceNDS, Valyuta.UnitScale), Valyuta.UnitScale,2," ");
				}
				w.Write("</td>");
				w.Write("</tr>");
			}
			w.Write("</table>");
			w.Write("</td></tr>");
		}

		void Footer_Sign(TextWriter w)
		{
			w.Write("<tr><td>");
			w.Write("<table cellpadding=0 cellspacing=0 width='100%'>");
			//названия лиц
			w.Write("<tr>");
			w.Write("<td style='FONT-SIZE: 12pt;FONT-WEIGHT: bold;'>{0}:</td>",Person1Field.Name);
			w.Write("<td width='50px'></td>");
			w.Write("<td style='FONT-SIZE: 12pt;FONT-WEIGHT: bold;'>{0}:</td>",Person2Field.Name);
			w.Write("</tr>");


			w.Write("<tr>");
			if(_Person1.Length>0)
				w.Write("<td>{0}</td>",Person1.GetShortName(_ValidFrom));
			else
				w.Write("<td></td>");

			w.Write("<td></td>");
			if(_Person2.Length>0)
				w.Write("<td>{0}</td>",Person2.GetShortName(_ValidFrom));
			else
				w.Write("<td></td>");

			w.Write("</tr>");

			//ИОФ
			w.Write("<tr height='50px'>");
			w.Write("<td>_________________________{0}</td>",_EmplPerson1);
			w.Write("<td></td>");


			w.Write("<td>_________________________{0}</td>",_EmplPerson2);
			w.Write("</tr>");

			//место для даты
			w.Write("<tr height='30px'>");
			w.Write("<td>\"____\"_______________________20&nbsp;&nbsp;&nbsp;&nbsp;г.</td>");
			w.Write("<td></td>");
			w.Write("<td>\"____\"_______________________20&nbsp;&nbsp;&nbsp;&nbsp;г.</td>");
			w.Write("</tr>");

			w.Write("</table>");
			w.Write("</td></tr>");
		}
		public void RenderProtocol(TextWriter w)
		{
			//Проверка доступа
			if(	_Person1.Length==0 || Person1.Unavailable) {w.Write("Нет доступа к исполнителю договора."); return;}
			if(	_Person2.Length==0 || Person2.Unavailable)  {w.Write("Нет доступа к заказчику договора."); return;}
			if(	_Valyuta.Length==0)  {w.Write("Не указана валюта договора."); return;}
			if(	_Positions.Length==0)  {w.Write("Не заполенена табличная часть с ресурсами."); return;}

			w.Write("<table cellpadding='0' cellspacing='0' style= 'BORDER: white 1px solid; FONT-SIZE: 12pt; WIDTH: 18cm;  BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px' >");
			RWHeader(w);
			RWBody(w);
			w.Write("<tr style='height:100px'><td></td></tr>");
			Footer_Sign(w);
			w.Write("<tr style='height:20px'><td></td></tr>");
			BarCode(w);
			w.Write("</table>");

		}


		#endregion
	}
}
