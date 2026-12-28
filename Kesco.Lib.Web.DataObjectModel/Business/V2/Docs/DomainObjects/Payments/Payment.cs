using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Data;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Linq;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Payments
{
	public abstract class Payment : Doc
	{

		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikBankIdField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikByField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PoluchatelField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PoluchatelByField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikRSField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PoluchatelRSField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field PoluchatelRSTextField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikRSTextField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikINNField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PoluchatelINNField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field PoluchatelTextField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikTextField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field DatePayField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field DateGetField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field SummaField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field ValyutaField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field StavkaNDSField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field SummaNDSField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field KursPayField
		{
			get;
		}
		//		public abstract Kesco.Lib.Web.DocTypes.Field SummaUEPayField			{get;}
		//		public abstract Kesco.Lib.Web.DocTypes.Field SummaUEGetField			{get;}

		public abstract Kesco.Lib.Web.DocTypes.Field NaznachenieField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PrilozhenieField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field SchetField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field TradeField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field FakturaField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field InvoiceField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field SZField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field AkkredField
		{
			get;
		}

		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikBankNameField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PlatelschikBankOtdelenieField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PoluchatelBankNameField
		{
			get;
		}
		public abstract Kesco.Lib.Web.DocTypes.Field PoluchatelBankOtdelenieField
		{
			get;
		}


		public string _PlatelschikBankId
		{
			get
			{
				return GetPropData(PlatelschikBankIdField);
			}
			set
			{
				SetProp(PlatelschikBankIdField, value);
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
		public string _PlatelschikBy
		{
			get
			{
				return GetPropData(PlatelschikByField);
			}
			set
			{
				SetProp(PlatelschikByField, value);
			}
		}
		public string _PlatelschikByFlag
		{
			get
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str(!_PlatelschikBy.Equals(_Platelschik));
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
		public string _PoluchatelBy
		{
			get
			{
				return GetPropData(PoluchatelByField);
			}
			set
			{
				SetProp(PoluchatelByField, value);
			}
		}
		public string _PoluchatelByFlag
		{
			get
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str(!_PoluchatelBy.Equals(_Poluchatel));
			}
		}
		public string _PlatelschikRS
		{
			get
			{
				return GetPropData(PlatelschikRSField);
			}
			set
			{
				SetProp(PlatelschikRSField, value);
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

		public string _PlatelschikRSName
		{
			get
			{
				return PlatelschikTextField != null ? GetPropData(PlatelschikRSTextField) : "";
			}
			set
			{
				SetProp(PlatelschikRSTextField, value);
			}
		}
		public string _PoluchatelRSName
		{
			get
			{
				return PoluchatelRSTextField != null ? GetPropData(PoluchatelRSTextField) : "";
			}
			set
			{
				SetProp(PoluchatelRSTextField, value);
			}
		}

		public string _PlatelschikName
		{
			get
			{
				return PlatelschikTextField != null ? GetPropData(PlatelschikTextField) : "";
			}
			set
			{
				SetProp(PlatelschikTextField, value);
			}
		}
		public string _PoluchatelName
		{
			get
			{
				return PoluchatelTextField != null ? GetPropData(PoluchatelTextField) : "";
			}
			set
			{
				SetProp(PoluchatelTextField, value);
			}
		}


		public string _PoluchatelBankName
		{
			get
			{
				return PoluchatelBankNameField != null ? GetPropData(PoluchatelBankNameField) : "";
			}
			set
			{
				SetProp(PoluchatelBankNameField, value);
			}
		}
		public string _PoluchatelBankOtdelenie
		{
			get
			{
				return PoluchatelBankOtdelenieField != null ? GetPropData(PoluchatelBankOtdelenieField) : "";
			}
			set
			{
				SetProp(PoluchatelBankOtdelenieField, value);
			}
		}
		public string _PlatelschikBankName
		{
			get
			{
				return PlatelschikBankNameField != null ? GetPropData(PlatelschikBankNameField) : "";
			}
			set
			{
				SetProp(PlatelschikBankNameField, value);
			}
		}
		public string _PlatelschikBankOtdelenie
		{
			get
			{
				return PlatelschikBankOtdelenieField != null ? GetPropData(PlatelschikBankOtdelenieField) : "";
			}
			set
			{
				SetProp(PlatelschikBankOtdelenieField, value);
			}
		}

		public virtual string _TransactionPayer
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string _PlatelschikINN
		{
			get
			{
				return GetPropData(PlatelschikINNField);
			}
			set
			{
				SetProp(PlatelschikINNField, value);
			}
		}
		public string _PoluchatelINN
		{
			get
			{
				return GetPropData(PoluchatelINNField);
			}
			set
			{
				SetProp(PoluchatelINNField, value);
			}
		}

		//public abstract Kesco.Lib.Web.DocTypes.Field TransactionTypeField	{get;}
		//public string _TransactionType		{get{return GetPropData(TransactionTypeField);}		set{SetProp(TransactionTypeField,value);}}

		public string _SummReal
		{
			get
			{
				//				if (_TransactionPayer==null || _TransactionPayer.Equals("2"))
				//					return _Summa;
				//				else
				//				{
				//					if (_SummaGet.Length==0) _SummaGet = _Summa;
				//					return _SummaGet;
				//				}
				return _Summa;
			}
		}


		public string _KursPay
		{
			get
			{
				return KursPayField != null ? GetPropData(KursPayField) : "";
			}
			set
			{
				if (KursPayField != null)
					SetProp(KursPayField, value);
			}
		}
		//
		//		public string _SummaUEPay		{get{return SummaUEPayField!=null?GetPropData(SummaUEPayField):"";}		set{ if (SummaUEPayField!=null)SetProp(SummaUEPayField,value);}}
		//		public string _SummaUEGet		{get{return SummaUEGetField!=null?GetPropData(SummaUEGetField):"";}		set{ if (SummaUEGetField!=null)SetProp(SummaUEGetField,value);}}

		public string _PoluchatelBank
		{
			get
			{
				if (_PoluchatelRS.Length > 0)
					if (PoluchatelRS.Unavailable)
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

		public string _PlatelschikBank
		{
			get
			{
				if (_PlatelschikRS.Length > 0)
					if (PlatelschikRS.Unavailable)
						return "";
					else
						return PlatelschikRS.Hranitel._ID;
				else if (props.ContainsKey("@platelschikBank"))
					return props["@platelschikBank"];
				else
					return "";
			}
			set
			{
				props["@platelschikBank"] = value;
			}
		}


		public string _DatePay
		{
			get
			{
				return GetPropData(DatePayField);
			}
			set
			{
				SetProp(DatePayField, value);
			}
		}
		public string _DateGet
		{
			get
			{
				return (DateGetField == null ? "" : GetPropData(DateGetField));
			}
			set
			{
				if (DateGetField != null)
					SetProp(DateGetField, value);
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
		public virtual string _SummaGet
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
		public string _Valyuta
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
		public string _Naznachenie
		{
			get
			{
				return GetPropData(NaznachenieField);
			}
			set
			{
				SetProp(NaznachenieField, value);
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
		public string _SummaNDS
		{
			get
			{
				return GetPropData(SummaNDSField);
			}
			set
			{
				SetProp(SummaNDSField, value);
			}
		}


		public string _Akkreditiv
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(AkkredField._ID));
				return col.Count > 0 ? col[0] : "";
			}
			set
			{
				_SetBaseDocs(AkkredField._ID, value); // присваеваем пустую строку или единственное значение
			}
		}

		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(DogovorField._ID));
				return col.Count > 0 ? col[0] : "";
			}
			set
			{
				_SetBaseDocs(DogovorField._ID, value); // присваеваем пустую строку или единственное значение
			}
		}

		public string _Prilozhenie
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(PrilozhenieField._ID));
				return col.Count > 0 ? col[0] : "";
			}
			set
			{
				_SetBaseDocs(PrilozhenieField._ID, value); // присваеваем пустую строку или единственное значение
			}
		}

		//		public string _Schet
		//		{
		//			get
		//			{
		//				if (SchetField == null) return "";
		//				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(SchetField._ID));
		//				return col.Count>0?col[0]:"";
		//			}
		//			set
		//			{
		//				_SetBaseDocs(SchetField._ID,value); // присваеваем пустую строку или единственное значение
		//			}
		//		}

		public string _SZ
		{
			get
			{
				if (SZField == null)
					return "";
				return _GetBaseDocs(SZField._ID);
			}
			set
			{
				_SetBaseDocs(SZField._ID, value);
			}
		}

		public string _Scheta
		{
			get
			{
				if (SchetField == null)
					return "";
				return _GetBaseDocs(SchetField._ID);
			}
			set
			{
				_SetBaseDocs(SchetField._ID, value);
			}
		}

		public string _Trade
		{
			get
			{
				if (TradeField == null)
					return "";
				return _GetBaseDocs(TradeField._ID);
			}
			set
			{
				_SetBaseDocs(TradeField._ID, value);
			}
		}

		public string _Faktura
		{
			get
			{
				if (FakturaField == null)
					return "";
				return _GetBaseDocs(FakturaField._ID);
			}
			set
			{
				_SetBaseDocs(FakturaField._ID, value);
			}
		}

		public string _Invoice
		{
			get
			{
				if (InvoiceField == null)
					return "";
				return _GetBaseDocs(InvoiceField._ID);
			}
			set
			{
				_SetBaseDocs(InvoiceField._ID, value);
			}
		}


		public V2.Person Platelschik
		{
			get
			{
				return _Platelschik.Length == 0 ? null : new V2.Person(_Platelschik);
			}
		}
		public V2.Person PlatelschikBy
		{
			get
			{
				return _PlatelschikBy.Length == 0 ? null : new V2.Person(_PlatelschikBy);
			}
		}
		public bool PlatelschikByFlag
		{
			get
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_PlatelschikByFlag);
			}
		}
		public bool PoluchatelByFlag
		{
			get
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_PoluchatelByFlag);
			}
		}
		public V2.Person Poluchatel
		{
			get
			{
				return _Poluchatel.Length == 0 ? null : new V2.Person(_Poluchatel);
			}
		}
		public V2.Persons.Sklad2 PoluchatelRS
		{
			get
			{
				return _PoluchatelRS.Length == 0 ? null : new V2.Persons.Sklad2(_PoluchatelRS);
			}
		}
		public V2.Persons.Sklad2 PlatelschikRS
		{
			get
			{
				return _PlatelschikRS.Length == 0 ? null : new V2.Persons.Sklad2(_PlatelschikRS);
			}
		}
		public V2.Person PlatelschikBank
		{
			get
			{
				return _PlatelschikBank.Length == 0 ? null : new V2.Person(_PlatelschikBank);
			}
		}
		public V2.Person PoluchatelBank
		{
			get
			{
				return _PoluchatelBank.Length == 0 ? null : new V2.Person(_PoluchatelBank);
			}
		}

		public decimal Summa
		{
			get
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Summa, 0);
			}
			set
			{
				_Summa = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(value, CurrencyScale);
			}
		}
		public decimal SummaNDS
		{
			get
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaNDS, 0);
			}
		}
		public virtual DateTime DatePay
		{
			get
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DatePay, DateTime.Today);
			}
		}

		public V2.StavkaNds StavkaNDS
		{
			get
			{
				return _StavkaNDS.Length == 0 ? null : new V2.StavkaNds(_StavkaNDS);
			}
		}
		public V2.Resources.Currency Valyuta
		{
			get
			{
				return _Valyuta.Length == 0 ? null : new V2.Resources.Currency(_Valyuta);
			}
		}

		public V2.Docs.Dogovora.Dogovor Dogovor
		{
			get
			{
				return _Dogovor.Length == 0 ? null : new V2.Docs.Dogovora.Dogovor(_Dogovor);
			}
		}
		public V2.Docs.Dogovora.Prilozhenie Prilozhenie
		{
			get
			{
				return _Prilozhenie.Length == 0 ? null : new V2.Docs.Dogovora.Prilozhenie(_Prilozhenie);
			}
		}

		public V2.Docs.Payments.Akkreditiv Akkreditiv
		{
			get
			{
				return _Akkreditiv.Length == 0 ? null : new V2.Docs.Payments.Akkreditiv(_Akkreditiv);
			}
		}

		public DateTime DateForNds
		{
			get
			{
				var dataOsn = new[] { (!string.IsNullOrEmpty(_Date) ? Date : DateTime.Today), (!string.IsNullOrEmpty(_Date2) ? DatePay : DateTime.Today) }.Max();
				if (_Scheta.Length == 0 && _Trade.Length == 0 && _Faktura.Length == 0 && _Invoice.Length == 0)
					return dataOsn;

				

				var osns = Scheta;
				foreach (var osnDoc in osns)
				{
					if (osnDoc.Unavailable)
						continue;
					if (osnDoc._Date.Length > 0 && osnDoc.Date < dataOsn)
					{
						dataOsn = osnDoc.Date;						
					}
				}

				osns = Faktura;
				foreach (var osnDoc in osns)
				{
					if (osnDoc.Unavailable)
						continue;
					if (osnDoc._Date.Length > 0 && osnDoc.Date < dataOsn)
					{
						dataOsn = osnDoc.Date;						
					}
				}

				osns = Trade;
				foreach (var osnDoc in osns)
				{
					if (osnDoc.Unavailable)
						continue;
					if (osnDoc._Date.Length > 0 && osnDoc.Date < dataOsn)
					{
						dataOsn = osnDoc.Date;						
					}
				}

				osns = Invoice;
				foreach (var osnDoc in osns)
				{
					if (osnDoc.Unavailable)
						continue;
					if (osnDoc._Date.Length > 0 && osnDoc.Date < dataOsn)
					{
						dataOsn = osnDoc.Date;						
					}
				}

				return dataOsn;
			}
		}

		public Doc[] SZ
		{
			get
			{

				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_SZ);
				Doc[] arr = new Doc[col.Count];
				for (int i = 0; i < arr.Length; i++)
				{
					V2.Docs.Doc d = new Doc(col[i]);
					switch (d.Type._ID)
					{
						case ("2294"):
							arr[i] = new V2.Docs.SZ.SZ1_(col[i]);
							break;
						case ("2295"):
							arr[i] = new V2.Docs.SZ.SZ3_(col[i]);
							break;
						case ("2327"):
							arr[i] = new V2.Docs.SZ.SZ2_(col[i]);
							break;
						case ("2328"):
							arr[i] = new V2.Docs.SZ.SZ4_(col[i]);
							break;
						case ("2329"):
							arr[i] = new V2.Docs.SZ.SZ5_(col[i]);
							break;
						default:
							arr[i] = d;
							break;

					}
				}
				return arr;
			}
		}
		public Doc[] Scheta
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Scheta);
				Doc[] arr = new Doc[col.Count];
				for (int i = 0; i < arr.Length; i++)
				{
					V2.Docs.Doc d = new Doc(col[i]);
					switch (d.Type._ID)
					{
						case ("2070"):
							arr[i] = new V2.Docs.SCH.Faktura(col[i]);
							break;
						case ("2283"):
							arr[i] = new V2.Docs.SCH.Predoplata(col[i]);
							break;
						default:
							arr[i] = d;
							break;

					}
				}
				return arr;
			}
		}

		public Doc[] Trade
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Trade);
				Doc[] arr = new Doc[col.Count];
				for (int i = 0; i < arr.Length; i++)
				{
					V2.Docs.Doc d = new Doc(col[i]);
					switch (d.Type._ID)
					{
						case ("2145"):
							arr[i] = new Nakladnaya(col[i]);
							break;
						case ("2078"):
							arr[i] = new AktUsl(col[i]);
							break;
						case ("2176"):
							arr[i] = new Claim(col[i]);
							break;
						default:
							arr[i] = d;
							break;

					}
				}
				return arr;
			}
		}

		public Doc[] Invoice
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Invoice);
				Doc[] arr = new Doc[col.Count];
				for (int i = 0; i < arr.Length; i++)
				{
					V2.Docs.Doc d = new Doc(col[i]);
					switch (d.Type._ID)
					{
						case ("2071"):
							arr[i] = new InvoiceDocument(col[i]);
							break;
						default:
							arr[i] = d;
							break;

					}
				}
				return arr;
			}
		}

		public Doc[] Faktura
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Faktura);
				Doc[] arr = new Doc[col.Count];
				for (int i = 0; i < arr.Length; i++)
				{
					V2.Docs.Doc d = new Doc(col[i]);
					switch (d.Type._ID)
					{
						case ("2070"):
							arr[i] = new InvoiceDocument(col[i]);
							break;
						default:
							arr[i] = d;
							break;

					}
				}
				return arr;
			}
		}


		public bool CheckPersonInDogovor(V2.Person p)
		{
			bool ret = true;
			if (DogovorField != null && _Dogovor.Length > 0 && !Dogovor.DataUnavailable)
			{
				if (Dogovor._Person1.Length > 0 && Dogovor._Person2.Length > 0 &&
					p != null && !p.Unavailable && (!p._ID.Equals(Dogovor._Person1) && !p._ID.Equals(Dogovor._Person2)))
					ret = false;
			}
			return ret;
		}

		public bool CheckSkladInDogovor(V2.Persons.Sklad2 rs, int role)
		{
			bool ret = true;

			if (DogovorField != null && _Dogovor.Length > 0 && !Dogovor.DataUnavailable)
			{
				if (role == 1)
				{
					if ((Dogovor._Sklad1.Length > 0 && _Platelschik.Equals(Dogovor._Person1) && !Dogovor._Sklad1.Equals(rs._ID)) ||
						(Dogovor._Sklad2.Length > 0 && _Platelschik.Equals(Dogovor._Person2) && !Dogovor._Sklad2.Equals(rs._ID)))
						ret = false;
				}
				else if (role == 2)
				{
					if ((Dogovor._Sklad1.Length > 0 && _Poluchatel.Equals(Dogovor._Person1) && !Dogovor._Sklad1.Equals(rs._ID)) ||
						(Dogovor._Sklad2.Length > 0 && _Poluchatel.Equals(Dogovor._Person2) && !Dogovor._Sklad2.Equals(rs._ID)))
						ret = false;
				}
			}

			if (PrilozhenieField != null && _Prilozhenie.Length > 0 && !Prilozhenie.DataUnavailable)
			{
				if (role == 1)
				{
					if ((Prilozhenie._Sklad1.Length > 0 && _Platelschik.Equals(Prilozhenie._Person1) && !Prilozhenie._Sklad1.Equals(rs._ID)) ||
						(Prilozhenie._Sklad2.Length > 0 && _Platelschik.Equals(Prilozhenie._Person2) && !Prilozhenie._Sklad2.Equals(rs._ID)))
						ret = false;
				}
				else if (role == 2)
				{
					if ((Prilozhenie._Sklad1.Length > 0 && _Poluchatel.Equals(Prilozhenie._Person1) && !Prilozhenie._Sklad1.Equals(rs._ID)) ||
						(Prilozhenie._Sklad2.Length > 0 && _Poluchatel.Equals(Prilozhenie._Person2) && !Prilozhenie._Sklad2.Equals(rs._ID)))
						ret = false;
				}

			}



			return ret;
		}




		public bool MatchSZ(V2.Person p)
		{

			return SZField == null || _SZ.Length == 0 || SZ[0].GetPersonIndex(p._ID) > (SZ[0].DataUnavailable ? -1 : 0);
		}



		public void SwapPlatelshikPoluchatel()
		{
			string x = _Platelschik;
			_Platelschik = _PlatelschikBy = _Poluchatel;
			_Poluchatel = _PoluchatelBy = x;

			//сбрасываем
			string xx = _PlatelschikRS;
			_PlatelschikRS = _PoluchatelRS;
			_PoluchatelRS = xx;

			string inn = _PlatelschikINN;
			_PlatelschikINN = _PoluchatelINN;
			_PoluchatelINN = inn;

			//			if(PoluchatelBankRSField!=null)
			//			{
			//				_KorBank="";
			//				_PoluchatelBankRS="";
			//			}

			if (DogovorField != null && _Dogovor.Length > 0)
			{
				int i = Dogovor.GetPersonIndex(_Poluchatel);
				if (i > 0)
					_PoluchatelRS = Dogovor.GetPropData("sklad" + i);
				i = Dogovor.GetPersonIndex(_Platelschik);
				if (i > 0)
					_PlatelschikRS = Dogovor.GetPropData("sklad" + i);
			}
		}

		public bool isОплатаЗаПеревыставляемыеУслуги
		{
			get
			{
				bool _ret = false;
				if (_ID.Length == 0)
					return _ret;
				string q = @"SELECT LPP.КодДокументаВытекающего
						FROM vwСвязиДокументов LPP (nolock)
							INNER JOIN vwСвязиДокументов LSCH (nolock) ON LPP.КодДокументаОснования=LSCH.КодДокументаВытекающего
						WHERE LPP.КодПоляДокумента=494 AND LSCH.КодПоляДокумента=791
							AND EXISTS(SELECT * FROM vwОказанныеУслуги USL (nolock) WHERE USL.КодДокумента=LSCH.КодДокументаОснования AND USL.Агент1=1)
							AND LPP.КодДокументаВытекающего = " + _ID;
				System.Data.SqlClient.SqlCommand cm = new System.Data.SqlClient.SqlCommand(q, new System.Data.SqlClient.SqlConnection(Settings.DS_document));
				cm.Connection.Open();

				System.Data.SqlClient.SqlDataReader dr = null;
				try
				{
					dr = cm.ExecuteReader();
					_ret = dr.HasRows;
				}
				catch (Exception ex)
				{
					throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, cm);
				}
				finally
				{
					if (dr != null)
						dr.Close();
					cm.Connection.Close();
				}

				return _ret;
			}
		}

		public bool isОплатаЗаАгентскиеВознаграждение
		{
			get
			{
				bool _ret = false;
				if (_ID.Length == 0)
					return _ret;
				string q = @"SELECT LPP.КодДокументаВытекающего
						FROM vwСвязиДокументов LPP (nolock)
							INNER JOIN vwСвязиДокументов LSCH (nolock) ON LPP.КодДокументаОснования=LSCH.КодДокументаВытекающего
						WHERE LPP.КодПоляДокумента=494 AND LSCH.КодПоляДокумента=791
							AND EXISTS(SELECT * FROM vwОказанныеУслуги USL (nolock) WHERE USL.КодДокумента=LSCH.КодДокументаОснования AND USL.КодРесурса=4232)
							AND LPP.КодДокументаВытекающего = " + _ID;

				System.Data.SqlClient.SqlCommand cm = new System.Data.SqlClient.SqlCommand(q, new System.Data.SqlClient.SqlConnection(Settings.DS_document));
				cm.Connection.Open();

				System.Data.SqlClient.SqlDataReader dr = null;
				try
				{
					dr = cm.ExecuteReader();
					_ret = dr.HasRows;
				}
				catch (Exception ex)
				{
					throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, cm);
				}
				finally
				{
					if (dr != null)
						dr.Close();
					cm.Connection.Close();
				}

				return _ret;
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
				if (!ndsList.ContainsKey(pos.Nds._Name))
					ndsList.Add(pos.Nds._Name, pos);
				else
				{
					Position updatedPos = (Position)ndsList[pos.Nds._Name];
					updatedPos._Sum = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum) + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(updatedPos._Sum), CurrencyScale);
					updatedPos._SumNds = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._SumNds) + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(updatedPos._SumNds), CurrencyScale);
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
				if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(position._Sum) > 0)
					AddPosition(position);
			}
		}

		/// <summary>
		/// Добавить позицию НДС в общую коллекцию
		/// </summary>
		/// <param name="pos">Добавляемая позиция</param>
		private void AddPosition(Position pos)
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pos.Doc._Positions);
			if (!col.Contains(pos._ID))
				col.Add(pos._ID);
			pos.Doc._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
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

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(container.Doc._Positions);
			for (int j = col.Count - 1; j >= 0; j--)
				if (deletedPos == null || col[j].Equals(deletedPos._ID))
					col.RemoveAt(j);
			container.Doc._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		/// <summary>
		/// Удалить дублирующиеся коды ставок в таблице "Детали НДС"
		/// </summary>
		public void ClearBudgetDublicate()
		{
			// группируем дубликаты
			Hashtable List = new Hashtable();
			BudgetPosition container = null;
			foreach (BudgetPosition pos in BudgetPositions)
			{
				if (container == null)
					container = pos;
				if (!List.ContainsKey(pos.BLine._Name))
					List.Add(pos.BLine._Name, pos);
				else
				{
					BudgetPosition updatedPos = (BudgetPosition)List[pos.BLine._Name];
					updatedPos._Sum = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum) + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(updatedPos._Sum), CurrencyScale);
				}
			}

			if (container == null)
				return;

			// чистим массив с позициями
			DeleteBudgetPosition(container, null);

			// забрасываем результат группировки
			foreach (string key in List.Keys)
			{
				BudgetPosition position = (BudgetPosition)List[key];
				if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(position._Sum) > 0)
					AddBudgetPosition(position);
			}
		}

		/// <summary>
		/// Добавить позицию НДС в общую коллекцию
		/// </summary>
		/// <param name="pos">Добавляемая позиция</param>
		private void AddBudgetPosition(BudgetPosition pos)
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pos.Doc._BudgetPositions);
			if (!col.Contains(pos._ID))
				col.Add(pos._ID);
			pos.Doc._BudgetPositions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		/// <summary>
		/// Удалить позицию НДС из общей коллекции
		/// </summary>
		/// <param name="container">Контейнер с коллекцией позиций</param>
		/// <param name="deletedPos">Удаляемая позиция</param>
		public void DeleteBudgetPosition(BudgetPosition container, BudgetPosition deletedPos)
		{
			if (container == null)
				return;

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(container.Doc._BudgetPositions);
			for (int j = col.Count - 1; j >= 0; j--)
				if (deletedPos == null || col[j].Equals(deletedPos._ID))
					col.RemoveAt(j);
			container.Doc._BudgetPositions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		private void copyTranForSummaGet(Transaction tran)
		{
			if (_SummaGet != null && !_Summa.Equals(_SummaGet))
			{
				Transaction tran1 = new Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());

				tran1._Type = tran._Type;

				tran1._Date = _DateGet;
				tran1._Resource = tran1._Currency = _Valyuta;

				tran1._Quantity = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Summa - Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaGet), 0);

				if (_KursPay.Length == 0 || _KursPay.Equals("1"))
					tran1._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Summa - Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaGet), CurrencyScale);
				else
					tran1._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str((Summa - Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaGet)) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_KursPay), CurrencyScale);

				if (!tran1._Currency.Equals("0"))
					tran1.RecalcSummaRUR();
				else if (_Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
					tran1._SummRUB = tran1._Summ;
				else
				{
					decimal d = V2.Resources.Currency.MoneyConverter(_Valyuta, Kesco.Lib.Web.DataObjectModel.Env._RusCurrency, _Summa, Date, 2);
					if (d == -1)
					{
						if (Date > DateTime.Today)
							throw new Kesco.Lib.Log.DetailedException("Невозможно определить рублёвую сумму финоперации на дату " +
								(_Date.Length > 0 ? Date.ToString("dd.MM.yyyy") : "[не указана дата документа]"), null, false);
						else
							throw new Kesco.Lib.Log.LogicalException("Невозможно определить рублёвую сумму финоперации на дату " +
								(_Date.Length > 0 ? Date.ToString("dd.MM.yyyy") : "[не указана дата документа]"), "", System.Reflection.Assembly.GetExecutingAssembly().GetName());

					}

					else
						tran1._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, CurrencyScale);
				}

				tran._Quantity = _SummaGet;
				if (_KursPay.Length == 0 || _KursPay.Equals("1"))
					tran._Summ = _SummaGet;
				else
					tran._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaGet) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_KursPay), CurrencyScale);

				if (!tran._Currency.Equals("0"))
					tran.RecalcSummaRUR();
				else if (_Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
					tran._SummRUB = _Summa;
				else
				{
					decimal d = V2.Resources.Currency.MoneyConverter(_Valyuta, Kesco.Lib.Web.DataObjectModel.Env._RusCurrency, _Summa, Date, 2);
					if (d == -1)
					{
						if (Date > DateTime.Today)
							throw new Kesco.Lib.Log.DetailedException("Невозможно определить рублёвую сумму финоперации на дату " +
								(_Date.Length > 0 ? Date.ToString("dd.MM.yyyy") : "[не указана дата документа]"), null, false);
						else
							throw new Kesco.Lib.Log.LogicalException("Невозможно определить рублёвую сумму финоперации на дату " +
								(_Date.Length > 0 ? Date.ToString("dd.MM.yyyy") : "[не указана дата документа]"), "", System.Reflection.Assembly.GetExecutingAssembly().GetName());
					}
					else
						tran._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, CurrencyScale);
				}

				if (_TransactionPayer != null && _TransactionPayer.Equals("2")) //плательщик банку: получатель платежа
				{
					tran1._PersonAfter = tran._PersonAfter;
					tran1._PersonBefore = tran._PersonBefore;


					tran1._BusinessProjectBefore = tran._BusinessProjectAfter;
					tran1._DocDogovor = tran._DocDogovor;
					tran1._DocPrilozhenie = tran._DocPrilozhenie;
				}
				else
				{

					tran1._PersonAfter = tran1._PersonBefore = tran._PersonBefore;
					tran1._BusinessProjectBefore = tran._BusinessProjectBefore;
				}

				tran1._StoreBefore = tran._StoreBefore;
				tran1._StoreAfter = "-3"; //потери
				tran1._BusinessProjectAfter = "";
				tran1._Description = "Оплата за перевод банка по документу с кодом " + _ID;

				//документы
				tran1._DocOsnovaniye = tran._DocOsnovaniye;
				tran1._DocPodtverzhdenie = tran._DocPodtverzhdenie;
				tran1.Save();
			}
		}

		private void copyTranForDateGet(Transaction tran)
		{
			if (_DateGet.Length > 0 && !_DateGet.Equals(_DatePay))
			{
				Transaction tran1 = new Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());

				tran1._Type = tran._Type;

				tran1._Date = _DateGet;


				tran1._Quantity = tran._Quantity;
				tran1._Resource = tran._Resource;
				tran1._Currency = tran._Currency;


				if (_SummaGet != null && _SummaGet.Length > 0)
				{

					if (_KursPay.Length == 0 || _KursPay.Equals("1"))
						tran1._Summ = _SummaGet;
					else
						tran1._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaGet) / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_KursPay), CurrencyScale);

					if (!tran1._Currency.Equals("0"))
						tran1.RecalcSummaRUR();
					else if (_Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
						tran1._SummRUB = _SummaGet;
					else
					{
						decimal d = V2.Resources.Currency.MoneyConverter(_Valyuta, Kesco.Lib.Web.DataObjectModel.Env._RusCurrency, _SummaGet, Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateGet), 2);
						if (d == -1)
						{
							if (Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateGet) > DateTime.Today)
								throw new Kesco.Lib.Log.DetailedException("Невозможно определить рублёвую сумму финоперации на дату " +
									(_DateGet.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateGet).ToString("dd.MM.yyyy") : "[не указана дата документа]"), null, false);
							else
								throw new Kesco.Lib.Log.LogicalException("Невозможно определить рублёвую сумму финоперации на дату " +
									(_DateGet.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateGet).ToString("dd.MM.yyyy") : "[не указана дата документа]"), "", System.Reflection.Assembly.GetExecutingAssembly().GetName());
						}
						else
							tran1._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, CurrencyScale);
					}
				}
				else
				{
					tran1._Summ = tran._Summ;
					tran1._SummRUB = tran._SummRUB;
				}

				tran1._PersonAfter = tran._PersonAfter;
				tran1._StoreAfter = tran._StoreAfter;
				tran1._BusinessProjectAfter = tran._BusinessProjectAfter;


				tran1._Description = tran._Description;

				//документы
				tran1._DocOsnovaniye = tran._DocOsnovaniye;
				tran1._DocDogovor = tran._DocDogovor;
				tran1._DocPrilozhenie = tran._DocPrilozhenie;

				tran1._DocPodtverzhdenie = tran._DocPodtverzhdenie;


				tran._StoreAfter = "-1"; //деньги впути
				tran._PersonAfter = tran._PersonBefore;

				tran1._StoreBefore = "-1"; //деньги впути
				tran1._PersonBefore = tran._PersonBefore;

				tran._BusinessProjectAfter = tran._BusinessProjectBefore;
				tran1._BusinessProjectBefore = tran._BusinessProjectAfter;

				tran1.Save();

			}
		}


		#region FillTransaction
		public override void FillTransaction(Transaction tran)
		{
			//if(!Signed) throw new Exception(FullName +" не подписан");

			if (DataUnavailable)
				return;



			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._SZ);
			if (col.Count == 0 || col.Count == 1)
			{




				// КодТипаТранзакции
				if (tran._Type.Length == 0)
					tran._Type = Transactions.TransactionType._Oplata;
				#region commented
				//				if (_Dogovor.Length>0 && (Dogovor._Type.Equals("2313") || Dogovor._Type.Equals("2340")))
				//				{
				//					tran._Type = ""; //Для договоров займа и кредита
				//
				//					tran._Type = V2.Transactions.TransactionType._Zaim;
				//					if (System.Text.RegularExpressions.Regex.IsMatch(_Description,"процент", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || System.Text.RegularExpressions.Regex.IsMatch(_Description,"interest", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
				//						tran._Type = V2.Transactions.TransactionType._OplataProcent;
				//				}
				//
				//				if (_Dogovor.Length>0 && Dogovor._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorAgent))
				//				{
				//					if (System.Text.RegularExpressions.Regex.IsMatch(_Naznachenie,".*агентское вознаграждение.*",System.Text.RegularExpressions.RegexOptions.IgnoreCase) || isОплатаЗаАгентскиеВознаграждение)
				//						tran._Type = V2.Transactions.TransactionType._OplataAgentPremiya;
				//					else
				//						//if (isОплатаЗаПеревыставляемыеУслуги)
				//						tran._Type = V2.Transactions.TransactionType._OplataPerson1Agent;
				//				}
				#endregion
				// Дата
				tran._Date = DatePayField == null ? _Date : _DatePay; //в MOrder нет даты платежа

				tran._Resource = _Valyuta; // КодРесурса
				tran._Quantity = _Summa; // Количество

				if (_KursPay.Length == 0 || _KursPay.Equals("1"))
				{
					tran._Summ = _Summa; // Сумма
					tran._Currency = _Valyuta; // КодВалюты
				}
				else
				{
					tran._Currency = "0"; // КодВалюты
					tran._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Summa / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_KursPay), CurrencyScale); // Сумма
				}

				if (!tran._Currency.Equals("0"))
					tran.RecalcSummaRUR();
				else if (_Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
					tran._SummRUB = _Summa; // СуммаРуб
				else
				{
					decimal d = V2.Resources.Currency.MoneyConverter(_Valyuta, Kesco.Lib.Web.DataObjectModel.Env._RusCurrency, _Summa, Date, 2);
					if (d == -1)
					{
						if (Date > DateTime.Today)
							throw new Kesco.Lib.Log.DetailedException("Невозможно определить рублёвую сумму финоперации на дату " +
								(_Date.Length > 0 ? Date.ToString("dd.MM.yyyy") : "[не указана дата документа]"), null, false);
						else
							throw new Kesco.Lib.Log.LogicalException("Невозможно определить рублёвую сумму финоперации на дату " +
								(_Date.Length > 0 ? Date.ToString("dd.MM.yyyy") : "[не указана дата документа]"), "", System.Reflection.Assembly.GetExecutingAssembly().GetName());
					}
					else
						tran._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, CurrencyScale);
				}

				tran._PersonBefore = _PlatelschikBy; // КодЛицаДО
				tran._PersonAfter = _PoluchatelBy; // КодЛицаПОСЛЕ
				tran._StoreBefore = _PlatelschikRS; // КодХранителяДо
				tran._StoreAfter = _PoluchatelRS; // КодХранителяПосле

				// КодБизнесПроектаДО
				tran._BusinessProjectBefore = tran._PersonBefore.Length > 0 ? tran.PersonBefore._BProject : "";

				// КодБизнесПроектаПОСЛЕ
				tran._BusinessProjectAfter = tran._PersonAfter.Length > 0 ? tran.PersonAfter._BProject : "";

				// Примечание
				tran._Description = _Naznachenie + "\n" + _Description;

				//документы
				tran._DocOsnovaniye = _SZ; // КодДокументаОснования
				tran._DocDogovor = _Dogovor; // КодДокументаДоговора
				tran._DocPrilozhenie = _Prilozhenie; // КодДокументаПриложения
				tran._DocPodtverzhdenie = _ID; // КодДокументаПодтверждения

				if (_SummaGet != null && !_Summa.Equals(_SummaGet))
					copyTranForSummaGet(tran);
				else if (DateGetField != null && !_DateGet.Equals(_DatePay))
					copyTranForDateGet(tran);
			}
			else
			{
				V2.Docs.SZ.SZ_ SZ = null;
				Transactions.Transaction tt = new Transaction("-1");

				tt._Type = Transactions.TransactionType._Oplata;
				if (tran._Type.Length > 0)
					tt._Type = tran._Type;
				foreach (string s in col)
				{
					SZ = (V2.Docs.SZ.SZ_)V2.Docs.Doc.CreateConcrete(s);
					if (SZ.Unavailable)
						continue;
					#region commented
					//					if (_Dogovor.Length>0 && (Dogovor._Type.Equals("2313") || Dogovor._Type.Equals("2340")))
					//					{
					//						tt._Type = ""; //Для договоров займа и кредита
					//
					//						tt._Type = V2.Transactions.TransactionType._Zaim;
					//						if (System.Text.RegularExpressions.Regex.IsMatch(tt._Description,"процент", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || System.Text.RegularExpressions.Regex.IsMatch(tt._Description,"interest", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
					//							tt._Type = V2.Transactions.TransactionType._OplataProcent;
					//					}
					//
					//					if (_Dogovor.Length>0 && Dogovor._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorAgent))
					//					{
					//						if (System.Text.RegularExpressions.Regex.IsMatch(_Naznachenie,".*агентское вознаграждение.*",System.Text.RegularExpressions.RegexOptions.IgnoreCase) || isОплатаЗаАгентскиеВознаграждение)
					//							tt._Type = V2.Transactions.TransactionType._OplataAgentPremiya;
					//						else
					//							//if (isОплатаЗаПеревыставляемыеУслуги)
					//							tt._Type = V2.Transactions.TransactionType._OplataPerson1Agent;
					//					}
					#endregion
					tt._Date = DatePayField == null ? _Date : _DatePay; //в MOrder нет даты платежа

					tt._Resource = _Valyuta;
					tt._Quantity = _Summa;

					if (_KursPay.Length == 0 || _KursPay.Equals("1"))
					{
						tt._Summ = _Summa;
						tt._Currency = _Valyuta;
					}
					else
					{
						tt._Currency = "0";
						tt._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Summa / Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_KursPay), CurrencyScale);
					}


					if (!tt._Currency.Equals("0"))
						tt.RecalcSummaRUR();
					else if (_Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
						tt._SummRUB = _Summa;
					else
					{
						decimal d = V2.Resources.Currency.MoneyConverter(_Valyuta, Kesco.Lib.Web.DataObjectModel.Env._RusCurrency, _Summa, Date, 2);
						if (d == -1)
						{
							if (Date > DateTime.Today)
								throw new Kesco.Lib.Log.DetailedException("Невозможно определить рублёвую сумму финоперации на дату " +
									(_Date.Length > 0 ? Date.ToString("dd.MM.yyyy") : "[не указана дата документа]"), null, false);
							else
								throw new Kesco.Lib.Log.LogicalException("Невозможно определить рублёвую сумму финоперации на дату " +
									(_Date.Length > 0 ? Date.ToString("dd.MM.yyyy") : "[не указана дата документа]"), "", System.Reflection.Assembly.GetExecutingAssembly().GetName());
						}
						else
							tt._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, CurrencyScale);
					}

					tt._PersonBefore = _PlatelschikBy;
					tt._PersonAfter = _PoluchatelBy;
					tt._StoreBefore = _PlatelschikRS;
					tt._StoreAfter = _PoluchatelRS;
					tt._BusinessProjectBefore = tt._PersonBefore.Length > 0 ? tt.PersonBefore._BProject : "";
					tt._BusinessProjectAfter = tt._PersonAfter.Length > 0 ? tt.PersonAfter._BProject : "";

					tt._Description = SZ._NaznacheniePlatezha + "\n" + _Description;

					//документы
					tt._DocOsnovaniye = SZ._ID;
					tt._DocDogovor = _Dogovor;
					tt._DocPrilozhenie = _Prilozhenie;
					tt._DocPodtverzhdenie = _ID;

					if (_SummaGet != null && !_Summa.Equals(_SummaGet))
						copyTranForSummaGet(tt);
					else if (DateGetField != null && !_DateGet.Equals(_DatePay))
						copyTranForDateGet(tt);

					if (!SZ._ID.Equals(col[col.Count - 1]))
					{
						tt.Save();
						tt = new Transaction("-1");
						if (SZ._ID.Equals(col[col.Count - 2]))
							tt = tran;
					}
				}
			}
		}

		#endregion


		public Payment(string id) : base(id)
		{

		}

		public string _Positions
		{
			get
			{
				return GetProp("pos", new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));
			}
			set
			{
				SetProp("pos", value);
			}
		}

		/// <summary>
		/// Позиции таблицы "Детали НДС"
		/// </summary>
		///
		public Position[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				Position[] arr = new Position[col.Count];
				for (int i = 0; i < col.Count; i++)
					arr[i] = new Position(col[i]);
				return arr;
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
				foreach (Position pos in Positions)
					if (all < int.Parse(pos._Order))
						all = int.Parse(pos._Order);

				return all;
			}
		}

		/// <summary>
		/// Сумма НДС по документу
		/// </summary>
		public decimal SummaNDSTotal
		{
			get
			{
				decimal _ret = 0;
				foreach (Position pos in Positions)
					_ret += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._SumNds);
				return _ret;
			}
		}




		/// Сумма НДС по документу
		/// </summary>
		public decimal SummaSZTotal
		{
			get
			{
				decimal _ret = 0;
				foreach (V2.Docs.Doc d in SZ)
					_ret += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._Money1);
				return _ret;
			}
		}

		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT * FROM vwПозицииОплат WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt);

			Position pos;

			StringCollection col = new StringCollection();
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				pos = new Position(dt.Rows[i]["КодПозицииОплат"].ToString());
				pos.Populate(dt.Rows[i], Position.DefaultMapping);
				col.Add(pos._ID);
			}
			props["pos"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		public string _BudgetPositions
		{
			get
			{
				return GetProp("bpos", new Kesco.Lib.Web.Entities.LoadDelegate(LoadBudgetPositions));
			}
			set
			{
				SetProp("bpos", value);
			}
		}

		/// <summary>
		/// Позиции таблицы "Детали НДС"
		/// </summary>
		///
		public BudgetPosition[] BudgetPositions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_BudgetPositions);
				BudgetPosition[] arr = new BudgetPosition[col.Count];
				for (int i = 0; i < col.Count; i++)
					arr[i] = new BudgetPosition(col[i]);
				return arr;
			}
		}

		/// <summary>
		/// Максимальный индекс позиции
		/// </summary>
		public int MaxBudgetOrder
		{
			get
			{
				int all = 0;
				foreach (BudgetPosition pos in BudgetPositions)
					if (all < int.Parse(pos._Order))
						all = int.Parse(pos._Order);

				return all;
			}
		}

		/// <summary>
		/// Сумма Бюджетов по документу
		/// </summary>
		public decimal SummaBudgetTotal
		{
			get
			{
				decimal _ret = 0;
				foreach (BudgetPosition pos in BudgetPositions)
					_ret += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum);
				return _ret;
			}
		}

		public void LoadBudgetPositions()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT * FROM vwПозицииОплатПоБюджету WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt);

			BudgetPosition bpos;

			StringCollection col = new StringCollection();
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				bpos = new BudgetPosition(dt.Rows[i]["КодПозицииОплатПоБюджету"].ToString());
				bpos.Populate(dt.Rows[i], BudgetPosition.DefaultMapping);
				col.Add(bpos._ID);
			}
			props["bpos"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			base.RenderCmdTextSavePositions(w);
			RenderCmdTextSaveNDSPositions(w);
			RenderCmdTextSaveBudgetPositions(w);
		}

		protected void RenderCmdTextSaveBudgetPositions(StringWriter w)
		{
			StringCollection del;
			StringCollection ins;

			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("bpos") ? props["bpos"] : ""); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_BudgetPositions); //inserted

			BudgetPosition pos;
			ArrayList arr = new ArrayList();


			foreach (string _pos in del)
				if (!ins.Contains(_pos))
				{
					new BudgetPosition(_pos).RenderCmdDelete(w);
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

		protected void RenderCmdTextSaveNDSPositions(StringWriter w)
		{
			StringCollection del;
			StringCollection ins;

			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("pos") ? props["pos"] : ""); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions); //inserted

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


		public class Position : Kesco.Lib.Web.Entities.Entity
		{
			public const string tableName = "vwПозицииОплат";
			public const string keyName = "КодПозицииОплат";
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get
				{
					return defaultMapping;
				}
			}

			public Position(string id, string sDoc, string sOrder, string sSum, string sNds, string sSumNds, bool bLongLiver)
				: base(id, "PayPos", Env.Docs)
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

			public StavkaNds Nds
			{
				get
				{
					return _Nds.Length == 0 ? null : new StavkaNds(_Nds);
				}
			}


			public Payment Doc
			{
				get
				{
					return _Doc.Length == 0 ? null : new PP(_Doc);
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
				arr.Add(new CmdParam("Сумма", GetSqlLiteral(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Sum, decimal.MaxValue))));
				arr.Add(new CmdParam("КодСтавкиНДС", GetSqlLiteral(_Nds.Length > 0 ? int.Parse(_Nds) : int.MaxValue)));
				arr.Add(new CmdParam("СуммаНДС", GetSqlLiteral(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SumNds, decimal.MaxValue))));

				if (arr.Count > 0)
					RenderCmdTextInsert(w, tableName, arr);
			}

			public void AppendUpdateParams(ArrayList arr)
			{
				if (IsPropModified("order"))
					arr.Add(new CmdParam("Порядок", GetSqlLiteral(int.Parse(_Order))));
				if (IsPropModified("sum"))
					arr.Add(new CmdParam("Сумма", GetSqlLiteral(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Sum, decimal.MaxValue))));
				if (IsPropModified("nds"))
					arr.Add(new CmdParam("КодСтавкиНДС", GetSqlLiteral(_Nds.Length > 0 ? int.Parse(_Nds) : int.MaxValue)));
				if (IsPropModified("sumnds"))
					arr.Add(new CmdParam("СуммаНДС", GetSqlLiteral(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SumNds, decimal.MaxValue))));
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

			public Position(string id) : base(id, "PayPos", Env.Docs)
			{
			}
		}


		public class BudgetPosition : Kesco.Lib.Web.Entities.Entity
		{
			public const string tableName = "vwПозицииОплатПоБюджету";
			public const string keyName = "КодПозицииОплатПоБюджету";
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get
				{
					return defaultMapping;
				}
			}

			public BudgetPosition(string id, string sDoc, string sOrder, string sSum, string sBLine, bool bLongLiver)
				: base(id, "PayPosBudget", Env.Docs)
			{
				LongLiver = bLongLiver;
				_Doc = sDoc;
				_Order = sOrder;
				_Sum = sSum;
				_BLine = sBLine;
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

			public string _BLine
			{
				get
				{
					return GetProp("bline");
				}
				set
				{
					SetProp("bline", value);
				}
			}


			public BudgetLines.BudgetLine BLine
			{
				get
				{
					return _BLine.Length == 0 ? null : new BudgetLines.BudgetLine(_BLine);
				}
			}


			public Payment Doc
			{
				get
				{
					return _Doc.Length == 0 ? null : new PP(_Doc);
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
				arr.Add(new CmdParam("Сумма", GetSqlLiteral(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Sum, decimal.MaxValue))));
				arr.Add(new CmdParam("КодСтатьиБюджета", GetSqlLiteral(_BLine.Length > 0 ? int.Parse(_BLine) : int.MaxValue)));

				if (arr.Count > 0)
					RenderCmdTextInsert(w, tableName, arr);
			}

			public void AppendUpdateParams(ArrayList arr)
			{
				if (IsPropModified("order"))
					arr.Add(new CmdParam("Порядок", GetSqlLiteral(int.Parse(_Order))));
				if (IsPropModified("sum"))
					arr.Add(new CmdParam("Сумма", GetSqlLiteral(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Sum, decimal.MaxValue))));
				if (IsPropModified("bline"))
					arr.Add(new CmdParam("КодСтатьиБюджета", GetSqlLiteral(_BLine.Length > 0 ? int.Parse(_BLine) : int.MaxValue)));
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
				defaultMapping.Add("КодСтатьиБюджета", "bline");
				defaultMapping.Add("Изменил", "editor");
				defaultMapping.Add("Изменено", "edited");
			}

			public BudgetPosition(string id) : base(id, "PayPosBudget", Env.Docs)
			{
			}
		}

	}
}
