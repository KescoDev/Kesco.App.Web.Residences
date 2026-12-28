using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DataObjectModel.Business.V2.BudgetLines;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using System.Linq;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	public abstract class SZ_ : Doc
	{
		private const string sDocLoadErrMsg =
			"Валюта добавляемого документа основания не совпадает с валютой службеной записки";

		public class InsertOsnovanieException : Exception
		{
			public InsertOsnovanieException(string sMessage) : base(sMessage)
			{
			}
		}

		/// <summary>
		/// Дата оплаты
		/// </summary>
		public abstract DocTypes.Field DataPlatezhaField
		{
			get;
		}

		/// <summary>
		/// Сумма
		/// </summary>
		public abstract DocTypes.Field SummaField
		{
			get;
		}
		/// <summary>
		/// валюта суммы
		/// </summary>
		public abstract DocTypes.Field ValyutaField
		{
			get;
		}
		/// <summary>
		/// валюта платежа
		/// </summary>
		public abstract DocTypes.Field ValyutaPlatezhaField
		{
			get;
		}

		/// <summary>
		/// тип конвертации в рубли
		/// </summary>
		public abstract DocTypes.Field ConvertTypeField
		{
			get;
		}
		/// <summary>
		/// курс конвертации в рубли
		/// </summary>
		public abstract DocTypes.Field ConvertKursField
		{
			get;
		}
		//лица и счета
		/// <summary>
		/// Плательщик
		/// </summary>
		public abstract DocTypes.Field PlatelschikField
		{
			get;
		}
		/// <summary>
		/// Получатель
		/// </summary>
		public abstract DocTypes.Field PoluchatelField
		{
			get;
		}
		public abstract DocTypes.Field PoluchatelRSField
		{
			get;
		}
		/// <summary>
		/// р/с банка (типа K или N)
		/// </summary>
		public abstract DocTypes.Field PoluchatelBankRSField
		{
			get;
		}

		/// <summary>
		/// Назначение платежа
		/// </summary>
		public abstract DocTypes.Field NaznacheniePlatezhaField
		{
			get;
		}
		/// <summary>
		/// Ставка НДС
		/// </summary>
		public abstract DocTypes.Field StavkaNDSField
		{
			get;
		}

		/// <summary>
		/// Договор
		/// </summary>
		public abstract DocTypes.Field DogovorField
		{
			get;
		}
		/// <summary>
		/// Документы-основания
		/// </summary>
		public abstract DocTypes.Field DokumentyOsnovaniyaField
		{
			get;
		}
		/// <summary>
		/// Паспорт сделки
		/// </summary>
		public abstract DocTypes.Field PasportSdelkiField
		{
			get;
		}

		/// <summary>
		/// Код заявки
		/// </summary>
		public abstract DocTypes.Field OrderCodeField
		{
			get;
		}

		public string _DataPlatezha
		{
			get
			{
				return GetPropData(DataPlatezhaField);
			}
			set
			{
				SetProp(DataPlatezhaField, value);
			}
		}

		public string _Summa
		{
			get
			{
				return GetPropData(SummaField);
			}
			set
			{
				SetProp(SummaField, value);
			}
		}

		public virtual string _Valyuta
		{
			get
			{
				return GetPropData(ValyutaField);
			}
			set
			{
				SetProp(ValyutaField, value);
			}
		}

		public virtual string _ValyutaPlatezha
		{
			get
			{
				return GetPropData(ValyutaPlatezhaField);
			}
			set
			{
				SetProp(ValyutaPlatezhaField, value);
			}
		}

		public string _ConvertType
		{
			get
			{
				return GetPropData(ConvertTypeField);
			}
			set
			{
				SetProp(ConvertTypeField, value);
			}
		}

		public string _ConvertKurs
		{
			get
			{
				return GetPropData(ConvertKursField);
			}
			set
			{
				SetProp(ConvertKursField, value);
			}
		}

		public string _Platelschik
		{
			get
			{
				return GetPropData(PlatelschikField);
			}
			set
			{
				SetProp(PlatelschikField, value);
			}
		}

		public string _Poluchatel
		{
			get
			{
				return GetPropData(PoluchatelField);
			}
			set
			{
				SetProp(PoluchatelField, value);
			}
		}

		public string _PoluchatelRS
		{
			get
			{
				return GetPropData(PoluchatelRSField);
			}
			set
			{
				SetProp(PoluchatelRSField, value);
			}
		}

		public string _PoluchatelBank
		{
			get
			{
				if (_PoluchatelRS.Length > 0)
					if (PoluchatelRS.Unavailable)
						return "";
					else if (PoluchatelRS.Hranitel == null)
						return "";
					else
						return PoluchatelRS.Hranitel._ID;
				else if (props.ContainsKey("@poluchatelBank"))
					return props["@poluchatelBank"];
				else
					return "";
			}
			set
			{
				props["@poluchatelBank"] = value;
			}
		}

		public string _PoluchatelBankRS
		{
			get
			{
				return GetPropData(PoluchatelBankRSField);
			}
			set
			{
				SetProp(PoluchatelBankRSField, value);
			}
		}

		public virtual string _OrderCode
		{
			get
			{
				return GetPropData(OrderCodeField);
			}
			set
			{
				SetProp(OrderCodeField, value);
			}
		}

		public string _KorBank
		{
			get
			{
				if (_PoluchatelBankRS.Length > 0)
				{
					if (PoluchatelBankRS.Unavailable)
						return "";
					if (PoluchatelBankRS._Hranitel.Length == 0 || PoluchatelBankRS.Hranitel.Unavailable)
						return "";
					return PoluchatelBankRS.Hranitel._ID;
				}

				if (props.ContainsKey("@korBank"))
					return props["@korBank"];
				return "";
			}
			set
			{
				props["@korBank"] = value;
			}
		}


		public string _NaznacheniePlatezha
		{
			get
			{
				return GetPropData(NaznacheniePlatezhaField);
			}
			set
			{
				SetProp(NaznacheniePlatezhaField, value);
			}
		}

		public string _StavkaNDS
		{
			get
			{
				return GetPropData(StavkaNDSField);
			}
			set
			{
				SetProp(StavkaNDSField, value);
			}
		}

		public string _Dogovor
		{
			get
			{
				if (DogovorField == null)
					return string.Empty;

				StringCollection col = ConvertExtention.Convert.Str2Collection(_GetBaseDocs(DogovorField._ID));
				return col.Count > 0 ? col[0] : "";
			}
			set
			{
				_SetBaseDocs(DogovorField._ID, value); // присваеваем пустую строку или единственное значение
			}
		}

		public string _PasportSdelki
		{
			get
			{
				if (PasportSdelkiField == null)
					return string.Empty;

				StringCollection col = ConvertExtention.Convert.Str2Collection(_GetBaseDocs(PasportSdelkiField._ID));
				return col.Count > 0 ? col[0] : "";
			}
			set
			{
				_SetBaseDocs(PasportSdelkiField._ID, value);
			}
		}

		public string _DokumentyOsnovaniya
		{
			get
			{
				return _GetBaseDocs(DokumentyOsnovaniyaField._ID);
			}
			set
			{
				_SetBaseDocs(DokumentyOsnovaniyaField._ID, value);
			}
		}

		public string _Prilozhenie
		{
			get
			{
				foreach (Doc doc in DokumentyOsnovaniya)
					if (doc._Type.Equals(DocTypes.DocType._DogovorPrilozhenie))
						return doc._ID;
				return "";
			}
		}


		public string _ValidationDocument
		{
			get
			{
				Dogovor d;

				if (_Dogovor.Length > 0)
				{
					//1. В этом случае обязательно должно быть явно указано приложение к договору
					//2. Вид взаиморасчетов в приложении - не может отличаться от вида взаиморасчетов в договоре
					if (Dogovor._VidVzaimoraschetov.Equals("1") && _Prilozhenie.Length > 0)
						return _Prilozhenie;

					//скрываем исключительную ситуацию
					else
					{
						d = Dogovor.GetActual(DataPlatezha);
						return d == null ? "" : d._ID; //возвращаем договор или его актуальное приложение
					}
				}

				//снова cкрываем исключительную ситуацию
				if (_Prilozhenie.Length > 0)
					return _Prilozhenie;
				//хотя можно было-бы найти договор, а затем у него актуальное приложение, если тип взаиморасчетов по договору


				//нет ни договора, ни приложения
				return "";
			}
		}

		public Prilozhenie Prilozhenie
		{
			get
			{
				string _prilozhenie = _Prilozhenie;
				return _prilozhenie.Length > 0 ? new Prilozhenie(_prilozhenie) : null;
			}
		}

		public void SwapPlatelshikPoluchatel()
		{
			string x = _Platelschik;
			_Platelschik = _Poluchatel;
			_Poluchatel = x;

			//сбрасываем
			_PoluchatelBank = "";
			_PoluchatelRS = "";
			if (PoluchatelBankRSField != null)
			{
				_KorBank = "";
				_PoluchatelBankRS = "";
			}

			if (DogovorField != null && _Dogovor.Length > 0)
			{
				int i = Dogovor.GetPersonIndex(_Poluchatel);
				if (i > 0)
					_PoluchatelRS = Dogovor.GetPropData("sklad" + i);
			}
		}


		public decimal Summa
		{
			get
			{
				return ConvertExtention.Convert.Str2Decimal(_Summa, 0);
			}
		}

		public decimal ConvertKurs
		{
			get
			{
				return ConvertExtention.Convert.Str2Decimal(_ConvertKurs, 0);
			}
		}

		public DateTime DataPlatezha
		{
			get
			{
				return ConvertExtention.Convert.Str2DateTime(_DataPlatezha, DateTime.Today);
			}
		}

		public StavkaNds StavkaNDS
		{
			get
			{
				return _StavkaNDS.Length == 0 ? null : new StavkaNds(_StavkaNDS);
			}
		}

		public Currency Valyuta
		{
			get
			{
				return _Valyuta.Length == 0 ? null : new Currency(_Valyuta);
			}
		}

		public Currency ValyutaPlatezha
		{
			get
			{
				return _ValyutaPlatezha.Length == 0 ? null : new Currency(_ValyutaPlatezha);
			}
		}

		public Person Platelschik
		{
			get
			{
				return _Platelschik.Length == 0 ? null : new Person(_Platelschik);
			}
		}

		public Person Poluchatel
		{
			get
			{
				return _Poluchatel.Length == 0 ? null : new Person(_Poluchatel);
			}
		}

		public Person PoluchatelBank
		{
			get
			{
				return _PoluchatelBank.Length == 0 ? null : new Person(_PoluchatelBank);
			}
		}

		public Person KorBank
		{
			get
			{
				return _KorBank.Length == 0 ? null : new Person(_KorBank);
			}
		}

		public Sklad2 PoluchatelRS
		{
			get
			{
				return _PoluchatelRS.Length == 0 ? null : new Sklad2(_PoluchatelRS);
			}
		}

		public Sklad2 PoluchatelBankRS
		{
			get
			{
				return _PoluchatelBankRS.Length == 0 ? null : new Sklad2(_PoluchatelBankRS);
			}
		}

		public Dogovor Dogovor
		{
			get
			{
				return _Dogovor.Length == 0 ? null : new Dogovor(_Dogovor);
			}
		}

		public Doc PasportSdelki
		{
			get
			{
				return _PasportSdelki.Length == 0 ? null : new Doc(_PasportSdelki);
			}
		}

		public Doc[] DokumentyOsnovaniya
		{
			get
			{
				StringCollection col = ConvertExtention.Convert.Str2Collection(_DokumentyOsnovaniya);
				Doc[] arr = new Doc[col.Count];
				for (int i = 0; i < arr.Length; i++)
					arr[i] = new Doc(col[i]);
				return arr;
			}
		}


		public DateTime DateForNds
		{
			get
			{
				var dataOsn = new[] { (!string.IsNullOrEmpty(_Date) ? Date : DateTime.Today), (!string.IsNullOrEmpty(_Date2) ? DataPlatezha : DateTime.Today) }.Max();

				if (_DokumentyOsnovaniya.Length == 0)
					return dataOsn;

				var osns = DokumentyOsnovaniya;

				foreach (var osnDoc in osns)
				{
					if (osnDoc.Unavailable)
						continue;

					if (osnDoc._Type != DocTypes.DocType._SchetPredoplata &&
					    osnDoc._Type != DocTypes.DocType._SchetFaktura &&
					    osnDoc._Type != DocTypes.DocType._ActUSL &&
					    osnDoc._Type != DocTypes.DocType._TTN &&
					    osnDoc._Type != DocTypes.DocType._Claim &&
					    osnDoc._Type != DocTypes.DocType._AktSverki)
						continue;

					if (osnDoc._Date.Length > 0 && osnDoc.Date < dataOsn)
						dataOsn = osnDoc.Date;
				}

				return dataOsn;
			}
		}

		public decimal GetRubleKurs(DateTime date)
		{
			return ConvertSummaToRUR(1.00m, date, 4);
		}

		public decimal ConvertSummaToRUR(decimal summa, DateTime date)
		{
			return ConvertSummaToRUR(summa, date, 2);
		}

		public decimal ConvertSummaToRUR(decimal summa, DateTime date, int scale)
		{
			try
			{
				if (_Valyuta.Length == 0)
					return summa;
				if (Valyuta._Oklt == "RUB")
					return summa;

				switch (_ConvertType)
				{
					case "0":
						return V2.Resources.Currency.MoneyConverter(this._Valyuta, DataObjectModel.Env.RusCurrencyID.ToString(), ConvertExtention.Convert.Decimal2Str(summa, scale), date == DateTime.MinValue ? DateTime.Now : date, scale); //summa * Valyuta.GetKursCbrf(date) * (1 + ConvertKurs / (decimal) 100);
					case "1":
						return V2.Resources.Currency.MoneyConverter(this._Valyuta, DataObjectModel.Env.RusCurrencyID.ToString(), ConvertExtention.Convert.Decimal2Str(summa, scale), date == DateTime.MinValue ? DateTime.Now : date.AddDays(-1), scale); //summa * Valyuta.GetKursCbrf(date.AddDays(-1)) * (1 + ConvertKurs / (decimal) 100);
					case "2":
						return summa * ConvertKurs;
					default:
						return summa;
				}
			}
			catch (Exception)
			{
			}
			return 0;
		}

		private void SetDocRelizLink(StringWriter w, string _relizDoc, string _field)
		{
			Faktura facturaDoc = FindFakturaByRezilDoc(_relizDoc);
			if (facturaDoc != null)
			{
				string[] osnovaniya = facturaDoc._Osnovanie.Split(',');
				foreach (string osnID in osnovaniya)
				{
					Doc parentDoc = new Doc(osnID);
					if ((parentDoc._Type == DocTypes.DocType._Claim || parentDoc._Type == DocTypes.DocType._ActUSL
						|| parentDoc._Type == DocTypes.DocType._TTN) && parentDoc._ID == _relizDoc)
					{
						RenderCmdTextInsertParentDoc(w, parentDoc._ID, _field);
						RenderCmdTextInsertParentDoc(w, facturaDoc._ID, string.Empty);
						RenderCmdTextDeleteParentDoc(w, facturaDoc._ID, _field);
					}
					else
						RenderCmdTextInsertParentDoc(w, _relizDoc, _field);
				}
			}
			else
				RenderCmdTextInsertParentDoc(w, _relizDoc, _field);
		}

		protected override void RenderCmdTextSaveBaseDocs(StringWriter w)
		{
			links2insert.Clear();

			if (!props.ContainsKey("baseDocsAll"))
				LoadBaseDocs();

			Match m;
			string _field;
			foreach (DictionaryEntry de in props)
			{
				m = Regex.Match((string)de.Key, "@baseDocs(\\d*)", RegexOptions.IgnoreCase);
				if (!m.Success)
					continue;

				_field = m.Groups[1].Value;
				// хардкодим коды полей основания
				// 74 -рублевая, 176 - валютная, 550 - не резиденту, 1116 - отгрузка/погрузка
				if (de.Key.Equals("@basedocs74") || de.Key.Equals("@basedocs176") || de.Key.Equals("@basedocs550") || de.Key.Equals("@basedocs1116"))
				{
					foreach (string _relizDoc in GetDeletedItems("baseDocs" + _field))
					{
						RenderCmdTextDeleteParentDoc(w, _relizDoc, _field);
						Doc facturaDoc = FindFakturaByRezilDoc(_relizDoc);
						if (facturaDoc != null)
							RenderCmdTextDeleteParentDoc(w, facturaDoc._ID, string.Empty);
					}
					foreach (string _relizDoc in GetInsertedItems("baseDocs" + _field))
					{
						Doc parentDoc = new Doc(_relizDoc);
						if (parentDoc._Type == DocTypes.DocType._Claim || parentDoc._Type == DocTypes.DocType._ActUSL
								    || parentDoc._Type == DocTypes.DocType._TTN)
							SetDocRelizLink(w, _relizDoc, _field);
						else
							RenderCmdTextInsertParentDoc(w, _relizDoc, _field);
					}
				}
				else
				{
					foreach (string _relizDoc in GetDeletedItems("baseDocs" + _field))
						RenderCmdTextDeleteParentDoc(w, _relizDoc, _field);
					foreach (string _relizDoc in GetInsertedItems("baseDocs" + _field))
						RenderCmdTextInsertParentDoc(w, _relizDoc, _field);
				}
			}
		}

		private static Faktura FindFakturaByRezilDoc(string _parent)
		{
			Doc doc = new Doc(_parent);
			StringCollection col = ConvertExtention.Convert.Str2Collection(doc._SequelDocsAll);
			for (int i = 0; i < col.Count; i++)
			{
				if (Business.V2.Docs.Doc.CreateConcrete(col[i]) is Faktura)
					return Business.V2.Docs.Doc.CreateConcrete(col[i]) as Faktura;
			}
			return null;
		}

		public decimal SummaToRUR(DateTime date)
		{
			return ConvertSummaToRUR(Summa, date);
		}

		/// <summary>
		/// Удалить данные документа основания
		/// </summary>
		/// <param name="sDocID">Код подгружаемого документа</param>
		public virtual string DeleteFromDoc(string sDocID)
		{
			string deletedDocs = string.Empty;
			try
			{
				deletedDocs = FillFromDoc(string.Empty, sDocID, false);
			}
			catch (InsertOsnovanieException)
			{
				// тупо перехватываем внутр. исключение
			}
			return deletedDocs;
		}

		/// <summary>
		/// Очистить данные формы
		/// </summary>
		public virtual void ClearForm()
		{
			_Platelschik = string.Empty;
			_Poluchatel = string.Empty;
			_PoluchatelRS = string.Empty;
			_OrderCode = string.Empty;
			_Dogovor = string.Empty;
			_Valyuta = string.Empty;
			_Summa = string.Empty;
			if (Positions.Count > 0)
				DeletePosition(Positions[0] as SZ_.Position, null);
		}

		/// <summary>
		/// Обработать данные документа основания
		/// </summary>
		/// <param name="sDocID">Код подгружаемого документа</param>
		/// <param name="bIsAdd">Данные добавляются?</param>
		public virtual string FillFromDoc(string addedDocs, string sDocID, bool bIsAdd)
		{
			if (sDocID.Length == 0)
				return addedDocs;

			Doc doc = new Doc(sDocID);
			if (doc.Unavailable || doc.DataUnavailable)
				return addedDocs;


			StringCollection addedDocsList = ConvertExtention.Convert.Str2Collection(addedDocs);

			// проверяем что документ ещё не грузили
			if (addedDocsList.Contains(sDocID))
				return addedDocs;

			addedDocsList.Add(sDocID);
			switch (doc._Type)
			{
				case DocTypes.DocType._SchetPredoplata:
					Predoplata predoplata = new Predoplata(sDocID);
					if (predoplata.Positions.Length != 0)
						AddSchet2SZ(predoplata, bIsAdd);
					break;
				case DocTypes.DocType._SchetFaktura:
					Faktura factura = new Faktura(sDocID);

					if (factura._Osnovanie.Length == 0)
						return ConvertExtention.Convert.Collection2Str(addedDocsList);

					StringCollection osnovaniya = ConvertExtention.Convert.Str2Collection(factura._Osnovanie);
					foreach (string osnID in osnovaniya)
					{
						if (addedDocsList.Contains(osnID))
							continue;

						Doc osnDoc = new Doc(osnID);
						LoadFakturaOsnovanie(osnDoc, bIsAdd);
						addedDocsList.Add(osnID);
					}
					break;
				default:
					LoadFakturaOsnovanie(doc, bIsAdd);
					break;
			}
			// удаляем дублирующиеся коды ставок НДС
			if (addedDocsList.Count != 0)
				ClearNDSDublicate();

			return ConvertExtention.Convert.Collection2Str(addedDocsList);
		}

		/// <summary>
		/// Обработать данные документов основания счета-фактуры
		/// </summary>
		/// <param name="doc">Код подгружаемого документа</param>
		/// <param name="bIsAdd">Данные добавляются?</param>
		private void LoadFakturaOsnovanie(Doc doc, bool bIsAdd)
		{
			switch (doc._Type)
			{
				case DocTypes.DocType._Claim:
					AddClaim2SZ(doc.ID.ToString(), bIsAdd);
					break;
				case DocTypes.DocType._ActUSL:
					AddAktUsl2SZ(doc.ID.ToString(), bIsAdd);
					break;
				case DocTypes.DocType._TTN:
					AddTTN2SZ(doc.ID.ToString(), bIsAdd);
					break;
			}
		}

		/// <summary>
		/// Удалить дублирующиеся коды ставок в таблице "Детали НДС"
		/// </summary>
		public void ClearNDSDublicate()
		{
			// группируем дубликаты
			Hashtable ndsList = new Hashtable();
			Position container = null;
			foreach (Position pos in Positions)
			{
				if (container == null)
					container = pos;
				if (pos._Nds.Length == 0)
					continue;
				if (!ndsList.ContainsKey(pos.Nds._Name))
					ndsList.Add(pos.Nds._Name, pos);
				else
				{
					Position updatedPos = (Position)ndsList[pos.Nds._Name];
					updatedPos._Sum = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(pos._Sum) + ConvertExtention.Convert.Str2Decimal(updatedPos._Sum), CurrencyScale);
					updatedPos._SumNds = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(pos._SumNds) + ConvertExtention.Convert.Str2Decimal(updatedPos._SumNds), CurrencyScale);
				}
			}

			if (container == null)
				return;

			// чистим массив с позициями
			DeletePosition(container, null);

			// забрасываем результат группировки
			foreach (string key in ndsList.Keys)
			{
				Position position = (Position)ndsList[key];
				if (ConvertExtention.Convert.Str2Decimal(position._Sum) > 0)
					AddPosition(position);
			}
		}

		/// <summary>
		/// Удалить дублирующиеся коды ставок в таблице "Статьи бюджета"
		/// </summary>
		public void ClearBudgetDublicate()
		{
			// группируем дубликаты
			Hashtable budgetList = new Hashtable();
			BudgetPosition container = null;
			foreach (BudgetPosition pos in BudgetPositions)
			{
				if (container == null)
					container = pos;
				if (!budgetList.ContainsKey(pos.Budget._Name))
					budgetList.Add(pos.Budget._Name, pos);
				else
				{
					BudgetPosition updatedPos = (BudgetPosition)budgetList[pos.Budget._Name];
					updatedPos._Sum = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(pos._Sum) + ConvertExtention.Convert.Str2Decimal(updatedPos._Sum), CurrencyScale);
				}
			}

			if (container == null)
				return;

			// чистим массив с позициями
			DeleteBudgetPosition(container, null);

			// забрасываем результат группировки
			foreach (string key in budgetList.Keys)
			{
				BudgetPosition position = (BudgetPosition)budgetList[key];
				if (ConvertExtention.Convert.Str2Decimal(position._Sum) > 0)
					AddBudgetPosition(position);
			}
		}

		/// <summary>
		/// Обновить данные в таблице "Детали ДНС"
		/// </summary>
		/// <param name="sNds">Код НДС</param>
		/// <param name="sSumNds">Сумма НДС</param>
		/// <param name="sSum">Сумма</param>
		private void DeletePositionFromNdsTable(string sNds, string sSumNds, string sSum)
		{
			for (int i = 0; i < Positions.Count; i++)
			{
				// ищем нужную позицую
				Position updatedPos = (Position)Positions[i];
				if (updatedPos._Nds == sNds)
				{
					// обновляем данные в табличной части
					updatedPos._SumNds = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(updatedPos._SumNds) - ConvertExtention.Convert.Str2Decimal(sSumNds), CurrencyScale);
					updatedPos._Sum = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(updatedPos._Sum) - ConvertExtention.Convert.Str2Decimal(sSum), CurrencyScale);
					// удаляем строку если сумма ндс пуста
					if (updatedPos._Sum == "0")
						DeletePosition(updatedPos, updatedPos);
					break;
				}
			}
		}

		/// <summary>
		/// Добавить позицию бюджета из общей коллекции
		/// </summary>
		/// <param name="pos">Добавляемая позиция</param>
		private void AddBudgetPosition(BudgetPosition pos)
		{
			StringCollection col = ConvertExtention.Convert.Str2Collection(_BudgetPositions);
			if (!col.Contains(pos._ID))
				col.Add(pos._ID);
			_BudgetPositions = ConvertExtention.Convert.Collection2Str(col);
		}

		/// <summary>
		/// Удалить позицию бюджета из общей коллекции
		/// </summary>
		/// <param name="container">Контейнер с коллекцией позиций</param>
		/// <param name="deletedPos">Удаляемая позиция</param>
		public void DeleteBudgetPosition(BudgetPosition container, BudgetPosition deletedPos)
		{
			if (container == null)
				return;

			StringCollection col = ConvertExtention.Convert.Str2Collection(_BudgetPositions);
			for (int j = col.Count - 1; j >= 0; j--)
				if (deletedPos == null || col[j].Equals(deletedPos._ID))
					col.RemoveAt(j);
			_BudgetPositions = ConvertExtention.Convert.Collection2Str(col);
		}

		public string _BudgetPositions
		{
			get
			{
				return GetProp("budgetpos", LoadBudgetPositions);
			}
			set
			{
				SetProp("budgetpos", value);
			}
		}

		/// <summary>
		/// Позиции таблицы "Статьи бюджета"
		/// </summary>
		public ArrayList BudgetPositions
		{
			get
			{
				StringCollection col = ConvertExtention.Convert.Str2Collection(_BudgetPositions);
				ArrayList arr = new ArrayList();
				foreach (string posID in col)
					arr.Add(new BudgetPosition(posID));

				return arr;
			}
		}

		public void LoadBudgetPositions()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT * FROM vwПозицииСлужебокПоБюджету WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt);

			BudgetPosition pos;

			StringCollection col = new StringCollection();
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				pos = new BudgetPosition(dt.Rows[i]["КодПозицииСлужебокПоБюджету"].ToString());
				pos.Populate(dt.Rows[i], Position.DefaultMapping);
				col.Add(pos._ID);
			}
			props["budgetpos"] = ConvertExtention.Convert.Collection2Str(col);
		}

		/// <summary>
		/// Добавить позицию НДС из общей коллекции
		/// </summary>
		/// <param name="pos">Добавляемая позиция</param>
		private void AddPosition(Position pos)
		{
			StringCollection col = ConvertExtention.Convert.Str2Collection(_Positions);
			if (!col.Contains(pos._ID))
				col.Add(pos._ID);
			_Positions = ConvertExtention.Convert.Collection2Str(col);
		}

		/// <summary>
		/// Удалить позицию НДС из общей коллекции
		/// </summary>
		/// <param name="container">Контейнер с коллекцией позиций</param>
		/// <param name="deletedPos">Удаляемая позиция</param>
		public void DeletePosition(Position container, Position deletedPos)
		{
			if (container == null)
				return;

			StringCollection col = ConvertExtention.Convert.Str2Collection(_Positions);
			for (int j = col.Count - 1; j >= 0; j--)
				if (deletedPos == null || col[j].Equals(deletedPos._ID))
					col.RemoveAt(j);
			_Positions = ConvertExtention.Convert.Collection2Str(col);
		}

		/// <summary>
		/// Получить данные позиций основанных на комбинации Mris и Vsls
		/// </summary>
		/// <param name="sDocID">Код документа</param>
		/// <returns>Искомые данные</returns>
		private ArrayList LoadMrisVslsPositions(string sDocID)
		{
			DataTable dt = new DataTable();
			// формируем запрос к бд
			StringBuilder sQuery = new StringBuilder();
			sQuery.Append(
				"SELECT X.КодСтавкиНДС, НДС.СтавкаНДС, НДС.Приоритет, SUM(СуммаСНДС), SUM(СуммаСНДС) - SUM(СуммаБезНДС) ");
			sQuery.Append("FROM ( ");
			sQuery.Append(
				string.Format(
					"SELECT КодДокумента, КодСтавкиНДС, СуммаБезНДС, Всего СуммаСНДС  FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента={0} ",
					sDocID));
			sQuery.Append("UNION ALL ");
			sQuery.Append(
				string.Format(
					"SELECT КодДокумента, КодСтавкиНДС, СуммаБезНДС, Всего СуммаСНДС  FROM vwОказанныеУслуги (nolock) WHERE КодДокумента={0} ",
					sDocID));
			sQuery.Append(") X INNER JOIN Справочники.dbo.СтавкиНДС НДС ON X.КодСтавкиНДС=НДС.КодСтавкиНДС ");
			sQuery.Append("GROUP BY X.КодСтавкиНДС,НДС.СтавкаНДС,НДС.Приоритет ");
			sQuery.Append("ORDER BY Приоритет");
			// извлекаем нужные данные
			Env.Docs.Find(sQuery.ToString(), dt);
			// формируем коллекцию позиций по полученным данным
			ArrayList docPositions = new ArrayList();
			int CurMaxOrder = MaxOrder + 1;
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				Position pos = new Position(GetNewID(), ID.ToString(),
							    (CurMaxOrder).ToString(), dt.Rows[i][3].ToString(),
							    dt.Rows[i][0].ToString(), dt.Rows[i][4].ToString(), true);
				docPositions.Add(pos);
				CurMaxOrder++;
			}

			return docPositions;
		}

		/// <summary>
		/// Инициализация данных контрагентов
		/// </summary>
		/// <param name="sPlatelschik">Код платильщика</param>
		/// <param name="sPoluchatel">Код получателя</param>
		/// <param name="sPoluchatelRS">Расчетный счет получателя</param>
		/// <param name="sDogovor">Код договора</param>
		/// <param name="sValyuta">Валюта документа</param>
		/// <param name="sSumma">Сумма документа</param>
		private void InitKontragentData(string sPlatelschik, string sPoluchatel, string sPoluchatelRS, string sDogovor,
						string sValyuta, string sSumma)
		{
			if (_Platelschik == string.Empty && sPlatelschik != string.Empty)
				_Platelschik = sPlatelschik;
			if (_Poluchatel == string.Empty && sPoluchatel != string.Empty)
				_Poluchatel = sPoluchatel;
			if (_PoluchatelRS == string.Empty && sPoluchatelRS != string.Empty)
				_PoluchatelRS = sPoluchatelRS;
			if (_Dogovor == string.Empty && sDogovor != string.Empty)
				_Dogovor = sDogovor;
			if (_Valyuta == string.Empty && sValyuta != string.Empty)
				_Valyuta = sValyuta;
			_Summa = sSumma;
		}



		/// <summary>
		/// Обработать данные счета
		/// </summary>
		/// <param name="doc">Объект с данными счета</param>
		/// <param name="bIsAdd">Данные добавляются?</param>
		private void AddSchet2SZ(Predoplata doc, bool bIsAdd)
		{
			// проверяем валидность валюты добавляемого документа по отношению к валюте основного документа
			if (_Valyuta != doc._Currency && _Valyuta != string.Empty)
				throw new InsertOsnovanieException(sDocLoadErrMsg);

			if (bIsAdd)
			{
				//устанавливаем плательщика и получателя
				InitKontragentData(doc._Pokupatel,
						   doc._Prodavets,
						   doc._ProdavetsRS,
						   doc._Dogovor,
						   doc._Currency,
						   ConvertExtention.Convert.Decimal2Str(((_Summa == string.Empty) ? 0 : ConvertExtention.Convert.Str2Decimal(_Summa)) + doc.VsegoAll, CurrencyScale));

				//инициализируем таблицу НДС
				int CurMaxOrder = MaxOrder + 1;
				foreach (Predoplata.Position pos in doc.Positions)
				{
					Position newPos = new Position(GetNewID(), ID.ToString(), (CurMaxOrder).ToString(),
								       ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(pos._SummaOutNDS) + ConvertExtention.Convert.Str2Decimal(pos._SummaNDS), CurrencyScale),
								       pos._StavkaNDS, pos._SummaNDS, true);
					AddPosition(newPos);
					CurMaxOrder++;
				}
			}
			else
			{
				// чистим данные удаляемого документа
				_Summa = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(_Summa) - doc.SummaOutNDSAll, CurrencyScale);
				foreach (Predoplata.Position pos in doc.Positions)
					DeletePositionFromNdsTable(pos._StavkaNDS, pos._SummaNDS,
								   ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(pos._SummaOutNDS) + ConvertExtention.Convert.Str2Decimal(pos._SummaNDS), CurrencyScale));
			}
		}

		/// <summary>
		/// Обработать данные жалобы
		/// </summary>
		/// <param name="sClaimID">Код жалобы</param>
		/// <param name="bIsAdd">Данные добавляются?</param>
		private void AddClaim2SZ(string sClaimID, bool bIsAdd)
		{
			Claim claim = new Claim(sClaimID);
			// проверяем валидность валюты добавляемого документа по отношению к валюте основного документа
			if (_Valyuta != claim._Currency && _Valyuta != string.Empty)
				throw new InsertOsnovanieException(sDocLoadErrMsg);

			string sZeroNdsCode = StavkaNds.FindCodeByName("0 %");
			if (bIsAdd)
			{
				//устанавливаем плательщика и получателя
				InitKontragentData(claim._Narushitel,
						   claim._Zayavitel,
						   claim._ZayavitelRS,
						   claim._Dogovor,
						   claim._Currency,
						   ConvertExtention.Convert.Decimal2Str(((_Summa == string.Empty) ? 0 : ConvertExtention.Convert.Str2Decimal(_Summa)) + claim.SummaOutNDSAll, CurrencyScale));

				//инициализируем таблицу НДС
				int CurMaxOrder = MaxOrder + 1;
				foreach (Claim.Position pos in claim.Positions)
				{
					Position newPos = new Position(GetNewID(), ID.ToString(),
								       (CurMaxOrder).ToString(), pos._SummaOutNDS,
								       sZeroNdsCode, "0", true);
					AddPosition(newPos);
					CurMaxOrder++;
				}
			}
			else
			{
				// чистим данные удаляемого документа
				_Summa = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(_Summa) - claim.SummaOutNDSAll, CurrencyScale);
				foreach (Claim.Position pos in claim.Positions)
					DeletePositionFromNdsTable(sZeroNdsCode, "0", pos._SummaOutNDS);
			}
		}

		/// <summary>
		/// Обработать данные акта услуг
		/// </summary>
		/// <param name="sAktUslID">Код акта услуг</param>
		/// <param name="bIsAdd">Данные добавляются?</param>
		private void AddAktUsl2SZ(string sAktUslID, bool bIsAdd)
		{
			AktUsl aktUsl = new AktUsl(sAktUslID);
			// проверяем валидность валюты добавляемого документа по отношению к валюте основного документа
			if (_Valyuta != aktUsl._Currency && _Valyuta != string.Empty)
				throw new InsertOsnovanieException(sDocLoadErrMsg);

			if (bIsAdd)
			{
				// устанавливаем плательщика и получателя
				InitKontragentData(aktUsl._Zakazchik,
						   aktUsl._Ispolnitel,
						   string.Empty,
						   aktUsl._Dogovor,
						   aktUsl._Currency,
						   ConvertExtention.Convert.Decimal2Str(((_Summa == string.Empty) ? 0 : ConvertExtention.Convert.Str2Decimal(_Summa)) + aktUsl.VsegoAll, CurrencyScale));

				// инициализируем таблицу НДС
				ArrayList docPositions = LoadMrisVslsPositions(aktUsl._ID);
				foreach (Position pos in docPositions)
					AddPosition(pos);
			}
			else
			{
				// чистим данные удаляемого документа
				_Summa = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(_Summa) - aktUsl.VsegoAll, CurrencyScale);
				ArrayList docPositions = LoadMrisVslsPositions(aktUsl._ID);
				foreach (Position pos in docPositions)
					DeletePositionFromNdsTable(pos._Nds, pos._SumNds, pos._Sum);
			}
		}

		/// <summary>
		/// Обработать данные ТТН
		/// </summary>
		/// <param name="sTtnID">Код ТТН</param>
		/// <param name="bIsAdd">Данные добавляются?</param>
		private void AddTTN2SZ(string sTtnID, bool bIsAdd)
		{
			Nakladnaya ttn = new Nakladnaya(sTtnID);
			// проверяем валидность валюты добавляемого документа по отношению к валюте основного документа
			if (_Valyuta != ttn._Currency && _Valyuta != string.Empty)
				throw new InsertOsnovanieException(sDocLoadErrMsg);

			if (bIsAdd)
			{
				// устанавливаем плательщика и получателя
				InitKontragentData(ttn._Platelschik,
						   ttn._Postavschik,
						   ttn._PostavschikBS,
						   ttn._Dogovor,
						   ttn._Currency,
						   ConvertExtention.Convert.Decimal2Str(((_Summa == string.Empty) ? 0 : ConvertExtention.Convert.Str2Decimal(_Summa)) + ttn.VsegoAll, CurrencyScale));

				// инициализируем таблицу НДС
				ArrayList docPositions = LoadMrisVslsPositions(ttn._ID);
				foreach (Position pos in docPositions)
					AddPosition(pos);

			}
			else
			{
				// чистим данные удаляемого документа
				_Summa = ConvertExtention.Convert.Decimal2Str(ConvertExtention.Convert.Str2Decimal(_Summa) - ttn.VsegoAll, CurrencyScale);
				ArrayList docPositions = LoadMrisVslsPositions(ttn._ID);
				foreach (Position pos in docPositions)
					DeletePositionFromNdsTable(pos._Nds, pos._SumNds, pos._Sum);
			}
		}

		public bool IsPrepayment
		{
			get
			{
				Doc doc;
				foreach (string _doc in ConvertExtention.Convert.Str2Collection(_DokumentyOsnovaniya))
				{
					doc = new Doc(_doc);
					if (doc._Type.Equals(DocTypes.DocType._SchetFaktura))
						return false;
					if (DocTypes.DocType._Realization.Contains(doc._Type))
						return false;
				}
				return true;
			}
		}

		public StringCollection _SchetFactura
		{
			get
			{
				StringCollection col = new StringCollection();

				Doc doc, doc0;


				foreach (string _doc in ConvertExtention.Convert.Str2Collection(_DokumentyOsnovaniya))
				{
					doc = new Doc(_doc);
					if (doc._Type.Equals(DocTypes.DocType._SchetFaktura))
						col.Add(doc._ID);
					if (DocTypes.DocType._Realization.Contains(doc._Type))
						foreach (string _doc0 in ConvertExtention.Convert.Str2Collection(doc._SequelDocsAll))
						{
							doc0 = new Doc(_doc0);
							if (doc0._Type.Equals(DocTypes.DocType._SchetFaktura))
								col.Add(doc0._ID);
						}
				}

				return col;
			}
		}


		public virtual string CalculateNaznacheniePlatezha()
		{
			var w = new StringWriter();
			var b = w.GetStringBuilder();
			int l;

			var col = ConvertExtention.Convert.Str2Collection(_DokumentyOsnovaniya);
			var prl = new StringCollection();
			var sch = new StringCollection();
			var schF = new StringCollection();
			var sogl = new StringCollection();
			var ttn = new StringCollection();
			Doc doc, doc0;

			foreach (var _doc in col)
			{
				doc = new Doc(_doc);

				switch (doc._Type)
				{
					case DocTypes.DocType._DogovorPrilozhenie: //приложение к договору
					case DocTypes.DocType._Prilozhenie: //приложение
						prl.Add(_doc);
						break;

					//счет-фактура

					case DocTypes.DocType._SchetFaktura:
					case DocTypes.DocType._Invoice:
						schF.Add(_doc);
						break;

					case DocTypes.DocType._InvoiceProforma:
					case DocTypes.DocType._SchetPredoplata:
						sch.Add(_doc);
						break;

					case DocTypes.DocType._ActUSL:
						foreach (string _doc0 in ConvertExtention.Convert.Str2Collection(doc._SequelDocsAll))
						{
							doc0 = new Doc(_doc0);
							if (doc0._Type.Equals(DocTypes.DocType._SchetFaktura))
								schF.Add(doc0._ID);
						}
						break;

					case DocTypes.DocType._TTN:
						foreach (string _doc0 in ConvertExtention.Convert.Str2Collection(doc._SequelDocsAll))
						{
							doc0 = new Doc(_doc0);
							if (doc0._Type.Equals(DocTypes.DocType._SchetFaktura))
								schF.Add(doc0._ID);
						}
						ttn.Add(_doc);
						break;

					case DocTypes.DocType._Soglashenie:
						sogl.Add(_doc);
						break;
					default:
						//остальные игнорируем
						break;
				}
			}
			if (_Dogovor.Length > 0 || prl.Count > 0 || sch.Count > 0 || schF.Count > 0 || sogl.Count > 0 || ttn.Count > 0)
				RenderDocumentsInNaznacheniePlatezha(w, _Dogovor, prl, sch, schF, sogl, ttn);
			l = b.Length;

			RenderStavkaNDSInNaznacheniePlatezha(w);
			if (l > 0 && b.Length > l)
				b.Insert(l, "; ");

			return w.ToString();
		}

		protected virtual void RenderDocumentsInNaznacheniePlatezha(StringWriter w, string _dogovor, StringCollection prl,
									    StringCollection sch, StringCollection schF, StringCollection sogl, StringCollection ttn)
		{
			//Payment of invoices No. 1 dated 17.11.2006,  No. 2 dated 17.11.2006  No.3 dated 17.11.2006  under Agreement on service rendering  No. 1 dated 01.01.2006  dated 01.01.2006 and under the enclosures  No. 1 dated 01.03.2006 and No. 2 dated 01.06.2006
			var naznach = "";
			Doc doc;
			int n, nn;
			var deal = false;
			if (_Dogovor.Length > 0 && !Dogovor.Unavailable)
				if (Dogovor._Type.Equals(DocTypes.DocType._DogovorDeal)
					|| (Dogovor._Type.Equals(DocTypes.DocType._DogovorKontrakt) && (Dogovor._NumberOptions.Length > 0 && !Dogovor._NumberOptions.Equals("0"))))
					deal = true;


			if (_dogovor.Length > 0 && Dogovor._Type == DocTypes.DocType._DogovorZaim)
				naznach += "Перечисление денежных средств";
			else
				naznach += "Оплата";

			//Счета
			nn = n = sch.Count;
			if (n > 0)
			{
				naznach += " по";
				naznach += n > 1 ? " счетам" : " счету";

				for (var i = 0; i < n; i++)
				{
					doc = new Doc(sch[i]);
					if (doc._Number.Length > 0)
						naznach += " №" + doc._Number;

					if (doc._Date.Length > 0)
						naznach += String.Format(" от {0}", doc.Date.ToString("dd.MM.yyyy"));

					if (i + 1 < n)
						naznach += ",";
				}
			}

			if (n > 0 && schF.Count > 0)
				naznach += " и";

			n = schF.Count;
			if (n > 0)
			{
				naznach += " по";

				naznach += n > 1 ? " счетам-фактурам" : " счету-фактуре";

				for (var i = 0; i < n; i++)
				{
					doc = new Doc(schF[i]);
					if (doc._Number.Length > 0)
						naznach += " №" + doc._Number;
					if (doc._Date.Length > 0)
						naznach += String.Format(" от {0}", doc.Date.ToString("dd.MM.yyyy"));

					if (i + 1 < n)
						naznach += ",";
				}
			}

			if ((_dogovor.Length > 0 && !deal) || prl.Count > 0)
			{
				if (n > 0)
					naznach += ", ";
				naznach += " по ";
			}

			//Договор
			if (_dogovor.Length > 0 && !deal)
			{
				doc = new Doc(_dogovor);

				switch (doc._Type)
				{
					case DocTypes.DocType._DogovorKontrakt:
						if (doc._Name.Length > 0)
						{
							naznach += doc._Name.ToLower().Replace("договор", "договору").Replace("контракт", "контракту");
						}
						else
						{
							naznach += "контракту";
						}

						break;
					case DocTypes.DocType._DogovorZaim:
						if (!doc.Unavailable && !doc.DataUnavailable && doc._Money3.Length > 0 && doc._Money3 == "0")
						{
							naznach += "договору займа";
						}
						else
						{
							naznach += "договору процентного займа";
						}
						break;

					default:
						naznach += (doc._Name.Length > 0 ? doc._Name : doc.Type.Name).ToLower().Replace("договор", "договору");
						break;
				}

				if (doc._Number.Length > 0)
					naznach += " №" + doc._Number;

				if (doc._Date.Length > 0)
					naznach += String.Format(" от {0}", doc.Date.ToString("dd.MM.yyyy"));
			}

			//Приложения
			n = prl.Count;
			if (n > 0)
			{
				//Оплата по договору, приложениям/приложению
				if (_dogovor.Length > 0 && !deal)
					naznach += ",";
				naznach += n > 1 ? " приложениям" : " приложению";

				for (var i = 0; i < n; i++)
				{
					doc = new Doc(prl[i]);
					if (doc._Number.Length > 0)
						naznach += " №" + doc._Number;

					if (doc._Date.Length > 0)
						naznach += String.Format(" от {0}", doc.Date.ToString("dd.MM.yyyy"));

					if (i + 1 < n)
						naznach += ",";
				}
			}

			//ТТН
			n = ttn.Count;
			if (n > 0)
			{
				//Оплата по ТТН
				if (_dogovor.Length > 0 && !deal)
					naznach += ",";
				naznach += n > 1 ? " по товарно-транспортным накладным" : " по товарно-транспортной накладной";

				for (var i = 0; i < n; i++)
				{
					doc = new Doc(ttn[i]);
					if (doc._Number.Length > 0)
						naznach += " №" + doc._Number;

					if (doc._Date.Length > 0)
						naznach += String.Format(" от {0}", doc.Date.ToString("dd.MM.yyyy"));

					if (i + 1 < n)
						naznach += ",";
				}
			}

			//Прочие документы-основания
			n = sogl.Count;

			if (n > 0)
			{
				if (prl.Count > 0 || _dogovor.Length > 0)
					naznach += " ,";
				naznach += n > 1 ? " по соглашениям:" : " по соглашению:";
				for (var i = 0; i < n; i++)
				{
					doc = new Doc(sogl[i]);
					if (doc._Number.Length > 0)
						naznach += " №" + doc._Number;

					if (doc._Date.Length > 0)
						naznach += String.Format(" от {0}", doc.Date.ToString("dd.MM.yyyy"));

					if (i + 1 < n)
						naznach += ",";
				}
			}

			w.Write(naznach.Replace("  ", " "));
		}

		protected virtual void RenderStavkaNDSInNaznacheniePlatezha(StringWriter w)
		{
			if (Positions.Count == 0 || _Summa.Length == 0)
				return;
			Position[] positions = (Position[])Positions.ToArray(typeof(Position));
			foreach (Position position in positions)
			{
				if (positions.Length > 0)
					w.WriteLine("");
				switch (position.Nds._Name)
				{
					case "не облагается":
						if (_Summa != null && _Summa.Length > 0)
							if (_Valyuta.Equals(Env._RusCurrency))
							{
								if (positions.Length > 1)
								{
									RenderNum(w, position._Sum);
									w.Write(" руб. ");

								}
								w.Write("НДС не облагается");
							}
							else if (_ConvertType.Equals("2") && _ConvertKurs.Length > 0)
							{
								if (positions.Length > 1)
								{
									RenderNum(w, (ConvertExtention.Convert.Str2Decimal(position._Sum) * ConvertExtention.Convert.Str2Decimal(_ConvertKurs)).ToString());
									w.Write(" руб. ");
								}
								w.Write("НДС не облагается");
							}

						break;
					case "0 %":
						if (_Summa != null && _Summa.Length > 0)
							if (_Valyuta.Equals(Env._RusCurrency))
							{
								if (positions.Length > 1)
								{
									RenderNum(w, position._Sum);
									w.Write(" руб. ");

								}
								w.Write("НДС 0%");
							}
							else if (_ConvertType.Equals("2") && _ConvertKurs.Length > 0)
							{
								if (positions.Length > 1)
								{
									RenderNum(w, (ConvertExtention.Convert.Str2Decimal(position._Sum) * ConvertExtention.Convert.Str2Decimal(_ConvertKurs)).ToString());
									w.Write(" руб. ");
								}
								w.Write("НДС 0%");
							}

						break;
					default:
						if (_Summa != null && _Summa.Length > 0)
							if (_Valyuta.Equals(Env._RusCurrency))
							{
								if (positions.Length > 1 || positions.Length == 1 && position._Sum != _Summa)
								{
									RenderNum(w, position._Sum);
									w.Write(" руб. - в т.ч. ");

								}
								w.Write("НДС {0}% ", position.Nds.ValueInPercent);

								var nds = ConvertExtention.Convert.Round(position.Sum * position.Nds.Value / (1 + position.Nds.Value), 2);
								if (nds != position.SumNds)
									position._SumNds = ConvertExtention.Convert.Decimal2Str(nds, 2);
								//RenderNum(w, position.Nds.GetNdsFromTotal(position._Sum));
								RenderNum(w, position._SumNds);
								w.Write(" руб.");
							}
							else if (_ConvertType.Equals("2") && _ConvertKurs.Length > 0)
							{
								if (positions.Length > 1)
								{
									RenderNum(w, (ConvertExtention.Convert.Str2Decimal(position._Sum) * ConvertExtention.Convert.Str2Decimal(_ConvertKurs)).ToString());
									w.Write(" руб. - в т.ч. ");
								}
								w.Write("НДС {0}% ", position.Nds.ValueInPercent);
								RenderNum(w, position.Nds.GetNdsFromTotal(
												ConvertExtention.Convert.Decimal2Str((ConvertExtention.Convert.Str2Decimal(position._Sum) * ConvertExtention.Convert.Str2Decimal(_ConvertKurs)), CurrencyScale)));
								w.Write(" руб.");
							}
						break;
				}
				if (position != positions[positions.Length - 1])
					w.Write(";");
			}
		}

		private void RenderNum(StringWriter w, string num)
		{
			decimal dec = decimal.Parse(num.Replace(".", ","));
			dec = Math.Round(dec, 2);
			w.Write(dec.ToString().Replace(" ", ""));
		}

		//Логика заполнения
		public void SetDogovor(string _dogovor, Prilozhenie p)
		{
			Dogovor d = null;
			if (p != null)
				_Dogovor = p._Dogovor;
			else
				_Dogovor = _dogovor;

			if (_Dogovor.Length > 0)
				d = Dogovor;

			if (p != null)
				SetValueField(p);
			else
				SetValueField(d);

			if (d == null || d.Unavailable || d.DataUnavailable)
				return;

			DsoDoc dso = new DsoDoc();
			dso.LinkedDoc.Add(int.Parse(_dogovor), FOptItemFlags.DirectChildOf);
			dso.LinkedDoc.Enabled = true;
			dso.Type.Add(int.Parse(DocTypes.DocType._PasportSdelki));
			dso.Type.Enabled = true;

			DataTable dt = new DataTable();
			module.Find(dso.CmdText, dt);
			if (dt.Rows.Count == 1)
				_PasportSdelki = dt.Rows[0][0].ToString();
		}

		private void SetValueField(Doc d)
		{
			if (d == null || d.Unavailable || d.DataUnavailable)
				return;

			//устанавливаем параметры, если они не установлены
			if (_Valyuta.Length == 0 && d._Resource2.Length > 0)
				_Valyuta = d._Resource2;
			if (_Platelschik.Length == 0)
				_Platelschik = d._Person2;
			if (_Poluchatel.Length == 0)
				_Poluchatel = d._Person1;
			if (_PoluchatelRS.Length == 0)
			{
				if (_Poluchatel.Equals(d._Person1))
					_PoluchatelRS = d._Sklad1;
				else if (_Poluchatel.Equals(d._Person2))
					_PoluchatelRS = d._Sklad2;
			}

		}

		private string dokumentyOsnovaniyaOld;

		public string DokumentyOsnovaniyaOld
		{
			get
			{
				return (dokumentyOsnovaniyaOld == null) ? string.Empty : dokumentyOsnovaniyaOld;
			}
			set
			{
				dokumentyOsnovaniyaOld = value;
			}
		}

		public SZ_(string id) :
			base(id)
		{
		}


		public string _Positions
		{
			get
			{
				return GetProp("pos", LoadPositions);
			}
			set
			{
				SetProp("pos", value);
			}
		}

		/// <summary>
		/// Позиции таблицы "Детали НДС"
		/// </summary>
		public ArrayList Positions
		{
			get
			{
				StringCollection col = ConvertExtention.Convert.Str2Collection(_Positions);
				ArrayList arr = new ArrayList();
				foreach (string posID in col)
					arr.Add(new Position(posID));

				return arr;
			}
		}

		public decimal PositionsSum
		{
			get
			{
				StringCollection col = ConvertExtention.Convert.Str2Collection(_Positions);

				decimal posSumm = 0;
				foreach (string posID in col)
				{
					Position pos = new Position(posID);
					posSumm += decimal.Parse(pos._Sum);
				}

				return posSumm;
			}
		}


		/// <summary>
		/// Максимальный индекс позиции
		/// </summary>
		public int MaxOrder
		{
			get
			{
				int all = 0;
				Position[] positions = (Position[])Positions.ToArray(typeof(Position));
				foreach (Position pos in positions)
					if (all < int.Parse(pos._Order))
						all = int.Parse(pos._Order);

				return all;
			}
		}

		/// <summary>
		/// Максимальный индекс позиции бюджета
		/// </summary>
		public int BudgetMaxOrder
		{
			get
			{
				int all = 0;
				BudgetPosition[] positions = (BudgetPosition[])BudgetPositions.ToArray(typeof(BudgetPosition));
				foreach (BudgetPosition pos in positions)
					if (all < int.Parse(pos._Order))
						all = int.Parse(pos._Order);

				return all;
			}
		}

		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT * FROM vwПозицииСлужебокНаОплату WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt);

			Position pos;

			StringCollection col = new StringCollection();
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				pos = new Position(dt.Rows[i]["КодПозицииСлужебокНаОплату"].ToString());
				pos.Populate(dt.Rows[i], Position.DefaultMapping);
				col.Add(pos._ID);
			}
			props["pos"] = ConvertExtention.Convert.Collection2Str(col);
		}


		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			base.RenderCmdTextSavePositions(w);
			RenderCmdTextSaveFiles(w);
			RenderCmdTextSaveFilesBudget(w);
		}

		protected void RenderCmdTextSaveFilesBudget(StringWriter w)
		{
			StringCollection del;
			StringCollection ins;

			del = ConvertExtention.Convert.Str2Collection(props.ContainsKey("budgetpos") ? props["budgetpos"] : ""); //deleted (по аналогии с тригерами)
			ins = ConvertExtention.Convert.Str2Collection(_BudgetPositions); //inserted

			BudgetPosition pos;
			ArrayList arr = new ArrayList();


			foreach (string _pos in del)
				if (!ins.Contains(_pos))
				{
					new Position(_pos).RenderCmdDelete(w);
					RenderCmdTextOnError(w);
					modifiedCounter++;
				}


			foreach (string _pos in ins)
			{
				pos = new BudgetPosition(_pos);
				if (del.Contains(_pos))
				{
					arr.Clear();
					pos.AppendUpdateParams(arr);
					if (arr.Count > 0)
					{
						RenderCmdTextUpdate(w, BudgetPosition.tableName, arr, new CmdParam(BudgetPosition.keyName, pos._ID));
						RenderCmdTextOnError(w);
						modifiedCounter++;
					}
				}
				else
				{
					new BudgetPosition(_pos).RenderCmdInsert(w);


					RenderCmdTextOnError(w);
					modifiedCounter++;
				}
			}
		}

		protected void RenderCmdTextSaveFiles(StringWriter w)
		{
			StringCollection del;
			StringCollection ins;

			del = ConvertExtention.Convert.Str2Collection(props.ContainsKey("pos") ? props["pos"] : ""); //deleted (по аналогии с тригерами)
			ins = ConvertExtention.Convert.Str2Collection(_Positions); //inserted

			Position pos;
			ArrayList arr = new ArrayList();


			foreach (string _pos in del)
				if (!ins.Contains(_pos))
				{
					new Position(_pos).RenderCmdDelete(w);
					RenderCmdTextOnError(w);
					modifiedCounter++;
				}


			foreach (string _pos in ins)
			{
				pos = new Position(_pos);
				if (del.Contains(_pos))
				{
					arr.Clear();
					pos.AppendUpdateParams(arr);
					if (arr.Count > 0)
					{
						RenderCmdTextUpdate(w, Position.tableName, arr, new CmdParam(Position.keyName, pos._ID));
						RenderCmdTextOnError(w);
						modifiedCounter++;
					}
				}
				else
				{
					new Position(_pos).RenderCmdInsert(w);


					RenderCmdTextOnError(w);
					modifiedCounter++;
				}
			}
		}


		public class Position : Entities.Entity
		{
			public const string tableName = "vwПозицииСлужебокНаОплату";
			public const string keyName = "КодПозицииСлужебокНаОплату";
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get
				{
					return defaultMapping;
				}
			}

			public Position(string id, string sDoc, string sOrder, string sSum, string sNds, string sSumNds, bool bLongLiver)
				: base(id, "szPayPos", Env.Docs)
			{
				LongLiver = bLongLiver;
				_Doc = sDoc;
				_Order = sOrder;
				_Sum = sSum;
				_Nds = sNds;
				_SumNds = sSumNds;
			}

			public string _Doc
			{
				get
				{
					return GetProp("doc");
				}
				set
				{
					SetProp("doc", value);
				}
			}

			public string _Order
			{
				get
				{
					return GetProp("order");
				}
				set
				{
					SetProp("order", value);
				}
			}

			public string _Sum
			{
				get
				{
					return GetProp("sum");
				}
				set
				{
					SetProp("sum", value);
				}
			}
			public decimal Sum
			{
				get
				{
					return ConvertExtention.Convert.Str2Decimal(_Sum);
				}
			}

			public string _Nds
			{
				get
				{
					return GetProp("nds");
				}
				set
				{
					SetProp("nds", value);
				}
			}

			public string _SumNds
			{
				get
				{
					return GetProp("sumnds");
				}
				set
				{
					SetProp("sumnds", value);
				}
			}
			public decimal SumNds
			{
				get
				{
					return ConvertExtention.Convert.Str2Decimal(_SumNds);
				}
			}

			public StavkaNds Nds
			{
				get
				{
					return _Nds.Length == 0 ? null : new StavkaNds(_Nds);
				}
			}


			public V2.Docs.Doc Doc
			{
				get
				{
					return _Doc.Length == 0 ? null : new V2.Docs.Doc(_Doc);
				}
			}

			public override void Load()
			{
				DataTable dt = new DataTable();
				Env.Docs.Find(string.Format("SELECT * FROM {0} WHERE {1}={2}", tableName, keyName, _ID), dt);
				if (dt.Rows.Count == 1)
					Populate(dt.Rows[0], DefaultMapping);
				else
					props["unavailable"] = "1";
			}


			public void RenderCmdDelete(StringWriter w)
			{
				w.Write("\nDELETE {0} WHERE {1}={2}", tableName, keyName, _ID);
			}

			public void RenderCmdInsert(StringWriter w)
			{
				ArrayList arr = new ArrayList();

				arr.Add(new CmdParam("КодДокумента", "@id")); //предполагается что вне документа не сохранятеся
				arr.Add(new CmdParam("Порядок", GetSqlLiteral(int.Parse(_Order))));
				arr.Add(new CmdParam("Сумма", GetSqlLiteral(ConvertExtention.Convert.Str2Decimal(_Sum, decimal.MaxValue))));
				arr.Add(new CmdParam("КодСтавкиНДС", GetSqlLiteral(_Nds.Length > 0 ? int.Parse(_Nds) : int.MaxValue)));
				arr.Add(new CmdParam("СуммаНДС", GetSqlLiteral(ConvertExtention.Convert.Str2Decimal(_SumNds, decimal.MaxValue))));

				if (arr.Count > 0)
					RenderCmdTextInsert(w, tableName, arr);
			}

			public void AppendUpdateParams(ArrayList arr)
			{
				if (IsPropModified("order"))
					arr.Add(new CmdParam("Порядок", GetSqlLiteral(int.Parse(_Order))));
				if (IsPropModified("sum"))
					arr.Add(new CmdParam("Сумма", GetSqlLiteral(ConvertExtention.Convert.Str2Decimal(_Sum, decimal.MaxValue))));
				if (IsPropModified("nds"))
					arr.Add(new CmdParam("КодСтавкиНДС", GetSqlLiteral(_Nds.Length > 0 ? int.Parse(_Nds) : int.MaxValue)));
				if (IsPropModified("sumnds"))
					arr.Add(new CmdParam("СуммаНДС", GetSqlLiteral(ConvertExtention.Convert.Str2Decimal(_SumNds, decimal.MaxValue))));
			}

			public void RenderCmdUpdate(StringWriter w)
			{
				ArrayList arr = new ArrayList();
				AppendUpdateParams(arr);

				if (arr.Count > 0)
					RenderCmdTextUpdate(w, tableName, arr,
							    new CmdParam(keyName, _ID));
			}

			static Position()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add(keyName, "id");
				defaultMapping.Add("КодДокумента", "doc");
				defaultMapping.Add("Порядок", "order");
				defaultMapping.Add("Сумма", "sum");
				defaultMapping.Add("КодСтавкиНДС", "nds");
				defaultMapping.Add("СуммаНДС", "sumnds");
				defaultMapping.Add("Изменил", "editor");
				defaultMapping.Add("Изменено", "edited");
			}

			public Position(string id) : base(id, "szPayPos", Env.Docs)
			{
			}
		}



	}
	public class BudgetPosition : Entities.Entity
	{
		public const string tableName = "vwПозицииСлужебокПоБюджету";
		public const string keyName = "КодПозицииСлужебокПоБюджету";
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get
			{
				return defaultMapping;
			}
		}

		public BudgetPosition(string id, string sDoc, string sOrder, string sSum, string sBudget, bool bLongLiver)
			: base(id, "szBudgetPos", Env.Docs)
		{
			LongLiver = bLongLiver;
			_Doc = sDoc;
			_Order = sOrder;
			_Sum = sSum;
			_Budget = sBudget;
		}

		public string _Doc
		{
			get
			{
				return GetProp("doc");
			}
			set
			{
				SetProp("doc", value);
			}
		}

		public string _Order
		{
			get
			{
				return GetProp("order");
			}
			set
			{
				SetProp("order", value);
			}
		}

		public string _Sum
		{
			get
			{
				return GetProp("sum");
			}
			set
			{
				SetProp("sum", value);
			}
		}

		public BudgetLine Budget
		{
			get
			{
				return _Budget.Length == 0 ? null : new BudgetLine(_Budget);
			}
		}

		public string _Budget
		{
			get
			{
				return GetProp("budget");
			}
			set
			{
				SetProp("budget", value);
			}
		}

		public V2.Docs.Doc Doc
		{
			get
			{
				return _Doc.Length == 0 ? null : new V2.Docs.Doc(_Doc);
			}
		}

		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find(string.Format("SELECT * FROM {0} WHERE {1}={2}", tableName, keyName, _ID), dt);
			if (dt.Rows.Count == 1)
				Populate(dt.Rows[0], DefaultMapping);
			else
				props["unavailable"] = "1";
		}

		public void RenderCmdDelete(StringWriter w)
		{
			w.Write("\nDELETE {0} WHERE {1}={2}", tableName, keyName, _ID);
		}

		public void RenderCmdInsert(StringWriter w)
		{
			ArrayList arr = new ArrayList();

			arr.Add(new CmdParam("КодДокумента", "@id")); //предполагается что вне документа не сохранятеся
			arr.Add(new CmdParam("Порядок", GetSqlLiteral(int.Parse(_Order))));
			arr.Add(new CmdParam("Сумма", GetSqlLiteral(ConvertExtention.Convert.Str2Decimal(_Sum, decimal.MaxValue))));
			arr.Add(new CmdParam("КодСтатьиБюджета", GetSqlLiteral(ConvertExtention.Convert.Str2Decimal(_Budget, decimal.MaxValue))));

			if (arr.Count > 0)
				RenderCmdTextInsert(w, tableName, arr);
		}

		public void AppendUpdateParams(ArrayList arr)
		{
			if (IsPropModified("order"))
				arr.Add(new CmdParam("Порядок", GetSqlLiteral(int.Parse(_Order))));

			if (IsPropModified("sum"))
				arr.Add(new CmdParam("Сумма", GetSqlLiteral(ConvertExtention.Convert.Str2Decimal(_Sum, decimal.MaxValue))));

			if (IsPropModified("budget"))
				arr.Add(new CmdParam("КодСтатьиБюджета", GetSqlLiteral(ConvertExtention.Convert.Str2Decimal(_Budget, decimal.MaxValue))));
		}

		public void RenderCmdUpdate(StringWriter w)
		{
			ArrayList arr = new ArrayList();
			AppendUpdateParams(arr);

			if (arr.Count > 0)
				RenderCmdTextUpdate(w, tableName, arr,
					new CmdParam(keyName, _ID));
		}

		static BudgetPosition()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add(keyName, "id");
			defaultMapping.Add("КодДокумента", "doc");
			defaultMapping.Add("Порядок", "order");
			defaultMapping.Add("Сумма", "sum");
			defaultMapping.Add("КодСтатьиБюджета", "budget");
			defaultMapping.Add("Изменил", "editor");
			defaultMapping.Add("Изменено", "edited");
		}

		public BudgetPosition(string id) : base(id, "szBudgetPos", Env.Docs)
		{
		}
	}
}