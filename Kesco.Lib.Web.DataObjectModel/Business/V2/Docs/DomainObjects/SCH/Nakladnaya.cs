using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Text;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.MRIS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.USL;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;
using Kesco.Lib.Web.Entities;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using Page = Kesco.Lib.Web.DataObjectModel.Web.V3.Page;
using Resource = Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.Resource;
using String = System.String;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH
{
	/// <summary>
	/// Товарно-транспортная накладная
	/// </summary>
	public class Nakladnaya : Doc
	{
		private string _skladFrom
		{
			get { return GetProp( "skladFrom" ); }
			set { SetProp( "skladFrom", value ); }
		}
		private string _skladTo
		{
			get { return GetProp( "skladTo" ); }
			set { SetProp( "skladTo", value ); }
		}

		#region CONST

		private const string _Msg_ЛицоНеДоступно = "<ns>лицо не доступно";
		private const string _Msg_ЛицоНеПроверено = "<ns>лицо не проверено";
		private const string _Msg_ЛицоНазвание = "<ns>у лица отсутствует краткое название";
		private const string _Msg_ЛицоАдрес = "<ns>не указан адрес";
		private const string _Msg_ЛицоАдресЮридический = "<ns>у лица отсутствует юридический адрес";
		private const string _Msg_ЛицоРеквизиты = "<ns>у лица отсутствует реквизиты на {0}";
		private const string _Msg_ЛицоОКПО = "<ns>у лица отсутствует окпо";
		private const string _Msg_ЛицоНеПоДоговору = "<ns>лицо не соответствует ни одному лицу в договоре";
		private const string _Msg_ЛицоНеПоПриложению = "<ns>лицо не соответствует ни одному лицу в приложении";

		private const string _Msg_СчетНеДоступен = "<ns>расчетный счет не доступен";
		private const string _Msg_СчетНеДействует = "<ns>расчетный счет не действует";
		private const string _Msg_СкладНеДействует = "<ns>склад не действует";
		private const string _Msg_СчетВалютаДокумента = "<ns>валюта банковского счета не соответствует валюте документа";
		private const string _Msg_СчетНеПоДоговору = "<ns>расчетный счет не соответствует счету в договоре";
		private const string _Msg_СчетНеПоПриложению = "<ns>расчетный счет не соответствует счету в приложении";
		private const string _Msg_СчетБанкНеПроверен = "<ns>банк не проверен";
		private const string _Msg_СчетРеквизитыБанка = "<ns>у банка отсутствует реквизиты на {0}";
		private const string _Msg_СчетНазваниеБанка = "<ns>у банка отсутствует краткое название";
		private const string _Msg_СчетПоставщика = "<ns>расчетный счет не соответствует поставщику";
		private const string _Msg_СчетПлательщика = "<ns>расчетный счет не соответствует плательщику";
		private const string _Msg_СчетГО = "<ns>расчетный счет не соответствует грузотправителю";
		private const string _Msg_СчетГП = "<ns>расчетный счет не соответствует грузополучателю";

		private const string _Msg_ДокументНеДоступен = "<ns>документ не доступен";
		private const string _Msg_ДокументНетЭФ = "<ns>документ не имеет эл. формы";

		private const string _Msg_ДоговорСрокДействия = "<ns>срок действия договора не соответствует дате накладной";
		private const string _Msg_ПриложениеВалюта = "<ns>валюта оплаты не соответствует валюте оплаты в приложении";
		private const string _Msg_СчетВалюта = "<ns>валюта оплаты не соответствует валюте оплаты в счете";

		private const string _Msg_УкажитеПриложение = "<ns>не указано приложение к договору";

		private const string NTF_DateBaseDoc = "<ns>дата основания должна быть меньше или равна дате текущего документа";

		#endregion

		public string PreRender_Postavschik()
		{
			StringBuilder sb = new StringBuilder();

			if (_Postavschik.Length == 0) return "";


			Person p = Postavschik;
			if (p.Unavailable)
			{
				sb.Append(_Msg_ЛицоНеДоступно);
				return sb.ToString();
			}

			if (!p.Checked) sb.Append(_Msg_ЛицоНеПроверено);
			if (((_PostavschikOKPO.Length == 0) || (p._Okpo.Length == 0)) && p.CheckTemplateData) sb.Append(_Msg_ЛицоОКПО);

			DateTime dt = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date, DateTime.Today );
			if( !p.Unavailable && (p.From > dt || p.To < dt ))
				sb.Append( "<ns>" + V3.DocPage.DocPage_GetResxValue("msgNotExistsOnDocDate") );

			Person.Card crd = p.GetCard(_Date.Length == 0 ? DateTime.Today : Date);

			if (crd != null)
			{
				if ((_PostavschikData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					sb.Append(_Msg_ЛицоНазвание);

				if (_PostavschikAddress.Length == 0)
					sb.Append(_Msg_ЛицоАдрес);
				if (crd._Address.Length == 0 && crd._AddressLat.Length == 0)
					sb.Append(_Msg_ЛицоАдресЮридический);
			}

			if( _Dogovor.Length > 0 && !Dogovor.Unavailable )
				if( Dogovor.GetPersonIndex( _Postavschik ) <= (Dogovor.DataUnavailable ? -1 : 0) )
					sb.Append(_Msg_ЛицоНеПоДоговору);

			if( _Prilozhenie.Length > 0 && !Prilozhenie.Unavailable )
				if( Prilozhenie.GetPersonIndex( _Postavschik ) <= (Prilozhenie.DataUnavailable ? -1 : 0) )
					sb.Append(_Msg_ЛицоНеПоПриложению);

			return sb.ToString();
		}

		public string PreRender_PostavschikBS()
		{
			StringBuilder sb = new StringBuilder();

			if (_PostavschikBS.Length == 0) return "";

			Sklad2 s = PostavschikBS;
			if (s.Unavailable)
			{
				sb.Append(_Msg_СчетНеДоступен);
				return sb.ToString();
			}

			if (_Currency.Length > 0 && !_Currency.Equals(s._Resource))
				sb.Append(_Msg_СчетВалютаДокумента);

			if (!s.IsActual(_Date.Length==0?DateTime.Today : Date)) sb.Append(_Msg_СчетНеДействует);

			if (_Dogovor.Length > 0 && !Dogovor.Unavailable && !Dogovor.DataUnavailable)
			{
				if ((_Postavschik.Equals(Dogovor._Person1) && !Dogovor._Sklad1.Equals(s._ID)) ||
					(_Postavschik.Equals(Dogovor._Person2) && !Dogovor._Sklad2.Equals(s._ID)))
					sb.Append(_Msg_СчетНеПоДоговору);
			}

			if (_Prilozhenie.Length > 0 && !Prilozhenie.Unavailable && !Prilozhenie.DataUnavailable)
			{
				if ((_Postavschik.Equals(Prilozhenie._Person1) && !Prilozhenie._Sklad1.Equals(s._ID)) ||
					(_Postavschik.Equals(Prilozhenie._Person2) && !Prilozhenie._Sklad2.Equals(s._ID)))
					sb.Append(_Msg_СчетНеПоПриложению);
			}

			Person p = s.Hranitel;
			Person.Card crd = p.GetCard(_Date.Length == 0 ? DateTime.Today : Date);

			if (!p.Checked) sb.Append(_Msg_СчетБанкНеПроверен);
			if (crd == null) sb.Append(string.Format(_Msg_СчетРеквизитыБанка, (_Date.Length == 0 ? DateTime.Today : Date).ToString("dd.MM.yyyy")));
			else
			{
				if ((_PostavschikBSData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					sb.Append(_Msg_СчетНазваниеБанка);
			}
			if (!_Postavschik.Equals(s._Rasporyaditel)) sb.Append(_Msg_СчетПоставщика);

			return sb.ToString();

		}

		public string PreRender_Platelschik()
		{
			StringBuilder sb = new StringBuilder();

			if (_Platelschik.Length == 0) return "";

			Person p = Platelschik;
			if (p.Unavailable)
			{
				sb.Append(_Msg_ЛицоНеДоступно);
				return sb.ToString();
			}

			if (!p.Checked) sb.Append(_Msg_ЛицоНеПроверено);
			if (((_PlatelschikOKPO.Length == 0) || (p._Okpo.Length == 0)) && p.CheckTemplateData) sb.Append(_Msg_ЛицоОКПО);

			DateTime dt = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date, DateTime.Today );
			if( !p.Unavailable && (p.From > dt || p.To < dt ))
				sb.Append( V3.DocPage.DocPage_GetResxValue("msgNotExistsOnDocDate") );

			Person.Card crd = p.GetCard(_Date.Length == 0 ? DateTime.Today : Date);

			if (crd != null)
			{
				if ((_PlatelschikData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					sb.Append(_Msg_ЛицоНазвание);

				if (_PlatelschikAddress.Length == 0)
					sb.Append(_Msg_ЛицоАдрес);
				if (crd._Address.Length == 0 && crd._AddressLat.Length == 0)
					sb.Append(_Msg_ЛицоАдресЮридический);
			}

			if( _Dogovor.Length > 0 && !Dogovor.Unavailable )
				if( Dogovor.GetPersonIndex( _Platelschik ) <= (Dogovor.DataUnavailable ? -1 : 0) )
					sb.Append(_Msg_ЛицоНеПоДоговору);

			if( _Prilozhenie.Length > 0 && !Prilozhenie.Unavailable )
				if( Prilozhenie.GetPersonIndex( _Platelschik ) <= (Prilozhenie.DataUnavailable ? -1 : 0) )
					sb.Append(_Msg_ЛицоНеПоПриложению);

			return sb.ToString();
		}

		public string PreRender_PlatelschikBS()
		{
			StringBuilder sb = new StringBuilder();

			if (_PlatelschikBS.Length == 0) return "";

			Sklad2 s = PlatelschikBS;
			if (s.Unavailable)
			{
				sb.Append(_Msg_СчетНеДоступен);
				return sb.ToString();
			}

			if (_Currency.Length > 0 && !_Currency.Equals(s._Resource))
				sb.Append(_Msg_СчетВалютаДокумента);

            if (!s.IsActual(_Date.Length == 0 ? DateTime.Today : Date)) sb.Append(_Msg_СчетНеДействует);


			Person p = s.Hranitel;
			Person.Card crd = p.GetCard(_Date.Length == 0 ? DateTime.Today : Date);

			if (!p.Checked) sb.Append(_Msg_СчетБанкНеПроверен);
			if (crd == null) sb.Append(string.Format(_Msg_СчетРеквизитыБанка, (_Date.Length == 0 ? DateTime.Today : Date).ToString("dd.MM.yyyy")));
			else
			{
				if ((_PlatelschikBSData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					sb.Append(_Msg_СчетНазваниеБанка);
			}
			if (!_Platelschik.Equals(s._Rasporyaditel)) sb.Append(_Msg_СчетПлательщика);


			return sb.ToString();
		}

		public string PreRender_GOPerson()
		{
			StringBuilder sb = new StringBuilder();

			if (_GOPerson.Length == 0) return "";

			Person p = GOPerson;
			if (p.Unavailable)
			{
				sb.Append(_Msg_ЛицоНеДоступно);
				return sb.ToString();
			}

			if (!p.Checked) sb.Append(_Msg_ЛицоНеПроверено);
			if (((_GOPersonOKPO.Length == 0) || (p._Okpo.Length == 0)) && p.CheckTemplateData) sb.Append(_Msg_ЛицоОКПО);

			DateTime dt = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date, DateTime.Today );
			if( !p.Unavailable && (p.From > dt || p.To < dt ))
				sb.Append( V3.DocPage.DocPage_GetResxValue("msgNotExistsOnDocDate") );

			Person.Card crd = p.GetCard(_Date.Length == 0 ? DateTime.Today : Date);

			if (crd != null)
			{
				if ((_GOPersonData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					sb.Append(_Msg_ЛицоНазвание);
			}

			return sb.ToString();
		}

		public string PreRender_GOPersonBS()
		{
			StringBuilder sb = new StringBuilder();

			if (_GOPersonBS.Length == 0) return "";

			Sklad2 s = GOPersonBS;
			if (s.Unavailable)
			{
				sb.Append(_Msg_СчетНеДоступен);
				return sb.ToString();
			}

			if (_Currency.Length > 0 && !_Currency.Equals(s._Resource))
				sb.Append(_Msg_СчетВалютаДокумента);

            if (!s.IsActual(_Date.Length == 0 ? DateTime.Today : Date)) sb.Append(_Msg_СчетНеДействует);

			Person p = s.Hranitel;
			Person.Card crd = p.GetCard(_Date.Length == 0 ? DateTime.Today : Date);

			if (!p.Checked) sb.Append(_Msg_СчетБанкНеПроверен);
			if (crd == null) sb.Append(string.Format(_Msg_СчетРеквизитыБанка, (_Date.Length == 0 ? DateTime.Today : Date).ToString("dd.MM.yyyy")));
			else
			{
				if ((_GOPersonBSData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					sb.Append(_Msg_СчетНазваниеБанка);
			}
			if (!_GOPerson.Equals(s._Rasporyaditel)) sb.Append(_Msg_СчетГО);

			return sb.ToString();
		}

		public string PreRender_GPPerson()
		{
			StringBuilder sb = new StringBuilder();

			if (_GPPerson.Length == 0) return "";

			Person p = GPPerson;
			if (p.Unavailable)
			{
				sb.Append(_Msg_ЛицоНеДоступно);
				return sb.ToString();
			}

			if (!p.Checked) sb.Append(_Msg_ЛицоНеПроверено);
			if (((_GPPersonOKPO.Length == 0) || (p._Okpo.Length == 0)) && p.CheckTemplateData) sb.Append(_Msg_ЛицоОКПО);

			DateTime dt = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date, DateTime.Today );
			if( !p.Unavailable && (p.From > dt || p.To < dt ))
				sb.Append( V3.DocPage.DocPage_GetResxValue("msgNotExistsOnDocDate") );

			Person.Card crd = p.GetCard(_Date.Length == 0 ? DateTime.Today : Date);

			if (crd != null)
			{
				if ((_GPPersonData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					sb.Append(_Msg_ЛицоНазвание);
			}

			return sb.ToString();
		}

		public string PreRender_GPPersonBS()
		{
			StringBuilder sb = new StringBuilder();

			if (_GPPersonBS.Length == 0) return "";

			Sklad2 s = GPPersonBS;
			if (s.Unavailable)
			{
				sb.Append(_Msg_СчетНеДоступен);
				return sb.ToString();
			}

			if (_Currency.Length > 0 && !_Currency.Equals(s._Resource))
				sb.Append(_Msg_СчетВалютаДокумента);

            if (!s.IsActual(_Date.Length == 0 ? DateTime.Today : Date)) sb.Append(_Msg_СчетНеДействует);

			Person p = s.Hranitel;
			Person.Card crd = p.GetCard(_Date.Length == 0 ? DateTime.Today : Date);

			if (!p.Checked) sb.Append(_Msg_СчетБанкНеПроверен);
			if (crd == null) sb.Append(string.Format(_Msg_СчетРеквизитыБанка, (_Date.Length == 0 ? DateTime.Today : Date).ToString("dd.MM.yyyy")));
			else
			{
				if ((_GPPersonBSData.Length == 0) || (crd.NameLat.Length == 0 && crd.NameRus.Length == 0))
					sb.Append(_Msg_СчетНазваниеБанка);
			}

			if (!_GPPerson.Equals(s._Rasporyaditel)) sb.Append(_Msg_СчетГП);

			return sb.ToString();
		}


		/// <summary>
		/// Проверка на то, что дата вытек.документа >= дате основания
		/// </summary>
		/// <param name="baseDoc">документ-основание</param>
		/// <returns>сообщение об ошибке, если дата основания больше даты ТТН</returns>
		private string ValidateBaseDocDate( V2.Docs.Doc baseDoc )
		{
			if (this._Date.Length > 0 && baseDoc != null && baseDoc._Date.Length > 0 && this.Date < baseDoc.Date)
				return NTF_DateBaseDoc;

			return "";
		}

		public string PreRender_Dogovor()
		{
			StringBuilder sb = new StringBuilder();

			if (_Dogovor.Length == 0) return "";

			Dogovor d = Dogovor;
			if (d.Unavailable)
			{
				sb.Append(_Msg_ДокументНеДоступен);
				return sb.ToString();
			}

			sb.Append(ValidateBaseDocDate(d));

			if (d.DataUnavailable)
			{
				sb.Append(_Msg_ДокументНетЭФ);
				return sb.ToString();
			}

			if (Dogovor.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
			{
				if (!Dogovor.IsValidAt(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date, DateTime.Today)))
					sb.Append(_Msg_ДоговорСрокДействия);
//				if (!d.SignedByRole(Role._АдминистраторДоговоров))
//					sb.Append( "<ns>" + Page.NTF_DogovorIsNotSignedByAdministrator );
			}

			return sb.ToString();
		}

		public string PreRender_Prilozhenie()
		{
			StringBuilder sb = new StringBuilder();
			if (_Dogovor.Length > 0 && !Dogovor.Unavailable && !Dogovor.DataUnavailable)
				if (Dogovor._VidVzaimoraschetov.Equals("1") && _Prilozhenie.Length == 0)
					sb.Append(_Msg_УкажитеПриложение);

			if (_Prilozhenie.Length == 0) return "";

			Prilozhenie d = Prilozhenie;
			if (d.Unavailable)
			{
				sb.Append(_Msg_ДокументНеДоступен);
				return sb.ToString();
			}

			sb.Append(ValidateBaseDocDate(d));

			if (!d.Type.HasForm) return sb.ToString();

			if (d.DataUnavailable)
			{
				sb.Append(_Msg_ДокументНетЭФ);
				return sb.ToString();

			}
			if (!d.Signed) sb.Append( "<ns>" + Page.NTF_DocIsNotSigned );

			if (_Currency.Length > 0 && !d._Valyuta.Equals(_Currency))
				sb.Append(_Msg_ПриложениеВалюта);

			return sb.ToString();
		}


		public string PreRender_SchetPred( V2.Docs.Doc d )
		{
			if( d == null ) return "";

			StringBuilder sb = new StringBuilder();

			if( d.Unavailable )
			{
				sb.Append( _Msg_ДокументНеДоступен );
				return sb.ToString();
			}

			sb.Append(ValidateBaseDocDate(d));

			if( d.DataUnavailable )
			{
				sb.Append( _Msg_ДокументНетЭФ );
				return sb.ToString();
			}
			if( !d.Signed ) sb.Append( "<ns>" + Page.NTF_DocIsNotSigned );

			if (_Currency.Length > 0 && d is V2.Docs.SCH.Predoplata && !(d as V2.Docs.SCH.Predoplata)._Currency.Equals(_Currency))
				sb.Append( _Msg_СчетВалюта );

			return sb.ToString();
		}


		public string PreRender_BaseDoc( V2.Docs.Doc d)
		{
			if (d==null) return "";

			StringBuilder sb = new StringBuilder();

			if (d.Unavailable)
			{
				sb.Append(_Msg_ДокументНеДоступен);
				return sb.ToString();
			}

			sb.Append(ValidateBaseDocDate(d));

			if (d.DataUnavailable)
			{
				sb.Append(_Msg_ДокументНетЭФ);
				return sb.ToString();

			}
			if (!d.Signed) sb.Append( "<ns>" + Page.NTF_DocIsNotSigned );

			return sb.ToString();
		}


		public Kesco.Lib.Web.DocTypes.Field DateProvodkiField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("758"); }
		} //Дата проводки
		public string _DateProvodki
		{
			get { return GetPropData(DateProvodkiField); }
			set { SetProp(DateProvodkiField, value); }
		}

		public DateTime DateProvodki
		{
			get { return _DateProvodki.Length == 0 ? DateTime.Today : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateProvodki); }
		}


		public string _nfKolichestvo
		{
			get { return "Kolichestvo"; }
		}

		public string _nfCostOutNDS
		{
			get { return "CostOutNDS"; }
		}

		public string _nfSummaOutNDS
		{
			get { return "SummaOutNDS"; }
		}

		public string _nfSummaNDS
		{
			get { return "SummaNDS"; }
		}

		public string _nfVsego
		{
			get { return "Vsego"; }
		}

		public string _nfStavkaNDS
		{
			get { return "StavkaNDS"; }
		}


		#region Корректировки

		/// <summary>
		/// Поле документа "Документ корректирующий"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field CorrectingFlagField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ( "1747" ); }
		}
		/// <summary>
		/// Документ корректирующий
		/// </summary>
		public string _CorrectingFlag
		{
			get { return GetPropData( CorrectingFlagField ); }
			set{ SetProp( CorrectingFlagField, value ); }
		}


		/// <summary>
		/// Поле "Корректируемый документ"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field CorrectingDocField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1744"); }
		}
		/// <summary>
		/// ID корректируемого документа
		/// </summary>
		public string _CorrectingDoc
		{
			get { return _GetBaseDoc( CorrectingDocField._ID ); }
			set { _SetBaseDocs( CorrectingDocField._ID, value ); }
		}
		/// <summary>
		/// Корректируемый документ (ТТН)
		/// </summary>
		public V2.Docs.SCH.Nakladnaya CorrectingDoc
		{
			get { return _CorrectingDoc.Length == 0 ? null : new V2.Docs.SCH.Nakladnaya(_CorrectingDoc); }
		}


		/// <summary>
		/// Документ откорректирован
		/// </summary>
		public bool IsCorrected
		{
			get { return !New && _GetSequelDocs( CorrectingDocField._ID ).Length > 0; }
		}
		/// <summary>
		/// Id корректирующего документа (ТТН)
		/// </summary>
		public string _CorrectingSequelDoc
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetSequelDocs( CorrectingDocField._ID ) );
				return ( col.Count > 0 ) ? col[0] : "";
			}
		}
		/// <summary>
		/// Корректирующий документ (ТТН)
		/// </summary>
		public Doc CorrectingSequelDoc
		{
			get { return ( _CorrectingSequelDoc.Length > 0 ) ? new Doc( _CorrectingSequelDoc ) : null; }
		}

		#endregion

		#region Склады
		public string _SkladFrom
		{
			get
			{
				_skladFrom = MrisSales.Length>0 ? MrisSales[0]._SkladFrom : _skladFrom;
				return _skladFrom;
			}
			set
			{
				_skladFrom = value;
			}
		}

		public string _SkladTo
		{
			get
			{
				_skladTo = MrisSales.Length>0 ? MrisSales[0]._SkladTo : _skladTo;
				return _skladTo;
			}
			set
			{
				_skladTo = value;
			}
		}

		public string _DateMove
		{
			get { return MrisSales.Length > 0 ? MrisSales[0]._DateMove : ""; }
		}
		#endregion

		#region Поставщик

		public Kesco.Lib.Web.DocTypes.Field PostavschikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("589"); }
		} //Поставщик
		public string _Postavschik
		{
			get { return GetPropData(PostavschikField); }
			set { SetProp(PostavschikField, value); }
		}

		public Person Postavschik
		{
			get { return _Postavschik.Length == 0 ? null : new Person(_Postavschik); }
		}

		public Kesco.Lib.Web.DocTypes.Field PostavschikDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("691"); }
		} //Реквизиты поставщика
		public string _PostavschikData
		{
			get { return GetPropData(PostavschikDataField); }
			set { SetProp(PostavschikDataField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PostavschikAddressField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("779"); }
		} //Реквизиты поставщика
		public string _PostavschikAddress
		{
			get { return GetPropData(PostavschikAddressField); }
			set { SetProp(PostavschikAddressField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PostavschikOKPOField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("695"); }
		} //ОКПО поставщика
		public string _PostavschikOKPO
		{
			get { return GetPropData(PostavschikOKPOField); }
			set { SetProp(PostavschikOKPOField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PostavschikBSField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("696"); }
		} //БС поставщика
		public string _PostavschikBS
		{
			get { return GetPropData(PostavschikBSField); }
			set { SetProp(PostavschikBSField, value); }
		}

		public Sklad2 PostavschikBS
		{
			get { return _PostavschikBS.Length == 0 ? null : new Sklad2(_PostavschikBS); }
		}

		public Kesco.Lib.Web.DocTypes.Field PostavschikBSDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("698"); }
		} //БС реквизиты поставщика
		public string _PostavschikBSData
		{
			get { return GetPropData(PostavschikBSDataField); }
			set { SetProp(PostavschikBSDataField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PostavschikSkladField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("724"); }
		} //Склад поставщика
		public string _PostavschikSklad
		{
			get { return GetPropData(PostavschikSkladField); }
			set { SetProp(PostavschikSkladField, value); }
		}

		public Sklad2 PostavschikSklad
		{
			get { return _PostavschikSklad.Length == 0 ? null : new Sklad2(_PostavschikSklad); }
		}


		#endregion

		#region Подписанты
		public Kesco.Lib.Web.DocTypes.Field SignSupervisorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("700"); }
		} //Подпись руководителя
		public string _SignSupervisor
		{
			get { return GetPropData(SignSupervisorField); }
			set { SetProp(SignSupervisorField, value); }
		}


		public Kesco.Lib.Web.DocTypes.Field SignSupervisorPostField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1604"); }
		} //Подпись руководителя
		public string _SignSupervisorPost
		{
			get { return GetPropData(SignSupervisorPostField); }
			set { SetProp(SignSupervisorPostField, value); }
		}


		public Kesco.Lib.Web.DocTypes.Field SignBuhgalterField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("701"); }
		} //Подпись бухгалтера
		public string _SignBuhgalter
		{
			get { return GetPropData(SignBuhgalterField); }
			set { SetProp(SignBuhgalterField, value); }
		}


		public Kesco.Lib.Web.DocTypes.Field SignBuhgalterPostField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1605"); }
		} //Подпись бухгалтера
		public string _SignBuhgalterPost
		{
			get { return GetPropData(SignBuhgalterPostField); }
			set { SetProp(SignBuhgalterPostField, value); }
		}


		public Kesco.Lib.Web.DocTypes.Field SignOtpustilField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1618"); }
		} //Подпись бухгалтера
		public string _SignOtpustil
		{
			get { return GetPropData(SignOtpustilField); }
			set { SetProp(SignOtpustilField, value); }
		}


		public Kesco.Lib.Web.DocTypes.Field SignOtpustilPostField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1619"); }
		} //Подпись бухгалтера
		public string _SignOtpustilPost
		{
			get { return GetPropData(SignOtpustilPostField); }
			set { SetProp(SignOtpustilPostField, value); }
		}


		#endregion

		#region Плательщик

		public Kesco.Lib.Web.DocTypes.Field PlatelschikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("590"); }
		} //Плательщик
		public string _Platelschik
		{
			get { return GetPropData(PlatelschikField); }
			set { SetProp(PlatelschikField, value); }
		}

		public Person Platelschik
		{
			get { return _Platelschik.Length == 0 ? null : new Person(_Platelschik); }
		}

		public Kesco.Lib.Web.DocTypes.Field PlatelschikDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("692"); }
		} //Реквизиты плательщика
		public string _PlatelschikData
		{
			get { return GetPropData(PlatelschikDataField); }
			set { SetProp(PlatelschikDataField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PlatelschikAddressField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("780"); }
		} //Реквизиты поставщика
		public string _PlatelschikAddress
		{
			get { return GetPropData(PlatelschikAddressField); }
			set { SetProp(PlatelschikAddressField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PlatelschikOKPOField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("702"); }
		} //ОКПО плательщика
		public string _PlatelschikOKPO
		{
			get { return GetPropData(PlatelschikOKPOField); }
			set { SetProp(PlatelschikOKPOField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PlatelschikBSField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("703"); }
		} //БС плательщика
		public string _PlatelschikBS
		{
			get { return GetPropData(PlatelschikBSField); }
			set { SetProp(PlatelschikBSField, value); }
		}

		public Sklad2 PlatelschikBS
		{
			get { return _PlatelschikBS.Length == 0 ? null : new Sklad2(_PlatelschikBS); }
		}

		public Kesco.Lib.Web.DocTypes.Field PlatelschikBSDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("704"); }
		} //БС реквизиты плательщика
		public string _PlatelschikBSData
		{
			get { return GetPropData(PlatelschikBSDataField); }
			set { SetProp(PlatelschikBSDataField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PlatelschikSkladField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("725"); }
		} //Склад плательщика
		public string _PlatelschikSklad
		{
			get { return GetPropData(PlatelschikSkladField); }
			set { SetProp(PlatelschikSkladField, value); }
		}

		public Sklad2 PlatelschikSklad
		{
			get { return _PlatelschikSklad.Length == 0 ? null : new Sklad2(_PlatelschikSklad); }
		}

		#endregion

		#region ГО

		public Kesco.Lib.Web.DocTypes.Field GOPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("689"); }
		} //ГО
		public string _GOPerson
		{
			get { return GetPropData(GOPersonField); }
			set { SetProp(GOPersonField, value); }
		}

		public Person GOPerson
		{
			get { return _GOPerson.Length == 0 ? null : new Person(_GOPerson); }
		}

		public Kesco.Lib.Web.DocTypes.Field GOPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("693"); }
		} //Реквизиты ГО
		public string _GOPersonData
		{
			get { return GetPropData(GOPersonDataField); }
			set { SetProp(GOPersonDataField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field GOPersonOKPOField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("710"); }
		} //ОКПО ГО
		public string _GOPersonOKPO
		{
			get { return GetPropData(GOPersonOKPOField); }
			set { SetProp(GOPersonOKPOField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field GOPersonBSField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("711"); }
		} //БС ГО
		public string _GOPersonBS
		{
			get { return GetPropData(GOPersonBSField); }
			set { SetProp(GOPersonBSField, value); }
		}

		public Sklad2 GOPersonBS
		{
			get { return _GOPersonBS.Length == 0 ? null : new Sklad2(_GOPersonBS); }
		}

		public Kesco.Lib.Web.DocTypes.Field GOPersonBSDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("713"); }
		} //БС реквизиты ГО
		public string _GOPersonBSData
		{
			get { return GetPropData(GOPersonBSDataField); }
			set { SetProp(GOPersonBSDataField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field GOPersonWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("715"); }
		} //Пункт отправления
		public string _GOPersonWesel
		{
			get { return GetPropData(GOPersonWeselField); }
			set { SetProp(GOPersonWeselField, value); }
		}

		public TRWesel GOPersonWesel
		{
			get { return _GOPersonWesel.Length == 0 ? null : new TRWesel(_GOPersonWesel); }
		}

		public Kesco.Lib.Web.DocTypes.Field GOPersonNoteField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("931"); }
		} //отметки ГО
		public string _GOPersonNote
		{
			get { return GetPropData(GOPersonNoteField); }
			set { SetProp(GOPersonNoteField, value); }
		}

		#endregion

		#region ГП

		public Kesco.Lib.Web.DocTypes.Field GPPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("690"); }
		} //ГП
		public string _GPPerson
		{
			get { return GetPropData(GPPersonField); }
			set { SetProp(GPPersonField, value); }
		}

		public Person GPPerson
		{
			get { return _GPPerson.Length == 0 ? null : new Person(_GPPerson); }
		}

		public Kesco.Lib.Web.DocTypes.Field GPPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("694"); }
		} //Реквизиты ГП
		public string _GPPersonData
		{
			get { return GetPropData(GPPersonDataField); }
			set { SetProp(GPPersonDataField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field GPPersonOKPOField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("716"); }
		} //ОКПО ГП
		public string _GPPersonOKPO
		{
			get { return GetPropData(GPPersonOKPOField); }
			set { SetProp(GPPersonOKPOField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field GPPersonBSField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("717"); }
		} //БС ГП
		public string _GPPersonBS
		{
			get { return GetPropData(GPPersonBSField); }
			set { SetProp(GPPersonBSField, value); }
		}

		public Sklad2 GPPersonBS
		{
			get { return _GPPersonBS.Length == 0 ? null : new Sklad2(_GPPersonBS); }
		}

		public Kesco.Lib.Web.DocTypes.Field GPPersonBSDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("719"); }
		} //БС реквизиты ГП
		public string _GPPersonBSData
		{
			get { return GetPropData(GPPersonBSDataField); }
			set { SetProp(GPPersonBSDataField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field GPPersonWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("721"); }
		} //Пункт отправления
		public string _GPPersonWesel
		{
			get { return GetPropData(GPPersonWeselField); }
			set { SetProp(GPPersonWeselField, value); }
		}

		public TRWesel GPPersonWesel
		{
			get { return _GPPersonWesel.Length == 0 ? null : new TRWesel(_GPPersonWesel); }
		}

		public Kesco.Lib.Web.DocTypes.Field GPPersonNoteField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("930"); }
		} //отметки ГП
		public string _GPPersonNote
		{
			get { return GetPropData(GPPersonNoteField); }
			set { SetProp(GPPersonNoteField, value); }
		}

		#endregion

		#region Договора

		public Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("707"); }
		} // Договор
		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(DogovorField._ID));
				return col.Count > 0 ? col[0] : "";
			}
			set
			{
				RemoveAllBaseDocs(DogovorField._ID);
				if (value.Length > 0) AddBaseDoc(value, DogovorField._ID);
			}
		}

		public Dogovor Dogovor
		{
			get { return _Dogovor.Length == 0 ? null : new Dogovor(_Dogovor); }
		}


		public Kesco.Lib.Web.DocTypes.Field PrilozhenieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("708"); }
		} // Приложение
		public string _Prilozhenie
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(PrilozhenieField._ID));
				return col.Count > 0 ? col[0] : "";
			}
			set
			{
				RemoveAllBaseDocs(PrilozhenieField._ID);
				if (value.Length > 0) AddBaseDoc(value, PrilozhenieField._ID);
			}
		}

		public Prilozhenie Prilozhenie
		{
			get { return _Prilozhenie.Length == 0 ? null : new Prilozhenie(_Prilozhenie); }
		}

		public Kesco.Lib.Web.DocTypes.Field DogovorTextField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("709"); }
		} // Документ основание
		public string _DogovorText
		{
			get { return GetPropData(DogovorTextField); }
			set { SetProp(DogovorTextField, value); }
		}

		#endregion

		#region Счета, инвойс-проформы и платежные документы

		/// <summary>
		/// Поле документа "Счет, инвойс-проформа"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field SchetPredField { get { return new Kesco.Lib.Web.DocTypes.Field ("1579"); } }
		/// <summary>
		/// Id документов "Счет, инвойс-проформа"
		/// </summary>
		public string _SchetPred
		{
			get{ return _GetBaseDocs( SchetPredField._ID ); }
			set{ _SetBaseDocs( SchetPredField._ID, value ); }
		}
		/// <summary>
		/// Массив счетов и/или инвойс-проформ
		/// </summary>
		public V2.Docs.Doc[] SchetPred
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_SchetPred);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}


		/// <summary>
		/// Поле документа "Платежные документы"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field PlatezhkiField { get { return new Kesco.Lib.Web.DocTypes.Field ( "1631" ); } }
		/// <summary>
		/// Id документов "Платежные документы"
		/// </summary>
		public string _Platezhki
		{
			get{ return _GetBaseDocs( PlatezhkiField._ID ); }
			set{ _SetBaseDocs( PlatezhkiField._ID, value ); }
		}
		/// <summary>
		/// Платежные документы
		/// </summary>
		public V2.Docs.Doc[] Platezhki
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Platezhki);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		#endregion

		#region Заявка на покупку, коносамент, аккредитив

		/// <summary>
		/// Поле документа "Заявка на покупку"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field ZvkBField { get { return new Kesco.Lib.Web.DocTypes.Field ( "1598" ); } }
		/// <summary>
		/// Id документа "Заявка на покупку"
		/// </summary>
		public string _ZvkB
		{
			get { return _GetBaseDoc( ZvkBField._ID ); }
			set { _SetBaseDocs( ZvkBField._ID, value ); }
		}
		/// <summary>
		/// Заявка на покупку
		/// </summary>
		public ZVK.ZVKBuy ZvkB
		{
			get { return _ZvkB.Length == 0 ? null : new ZVK.ZVKBuy( _ZvkB ); }
		}


		/// <summary>
		/// Поле документа "Аккредитив"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field AkkredField { get { return new Kesco.Lib.Web.DocTypes.Field ( "1707" ); } }
		/// <summary>
		/// Id документа "Аккредитив"
		/// </summary>
		public string _Akkred
		{
			get { return _GetBaseDoc( AkkredField._ID ); }
			set { _SetBaseDocs( AkkredField._ID, value ); }
		}
		/// <summary>
		/// Аккредитив
		/// </summary>
		public V2.Docs.Doc Akkred
		{
			get { return _Akkred.Length == 0 ? null : new V2.Docs.Doc( _Akkred ); }
		}


		/// <summary>
		/// Поле документа "Коносамент"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field BillOfLadingField { get { return new Kesco.Lib.Web.DocTypes.Field ( "1632" ); } }
		/// <summary>
		/// Id документа "Коносамент"
		/// </summary>
		public string _BillOfLading
		{
			get { return _GetBaseDoc( BillOfLadingField._ID ); }
			set { _SetBaseDocs( BillOfLadingField._ID, value ); }
		}
		/// <summary>
		/// Коносамент
		/// </summary>
		public V2.Docs.Doc BillOfLading
		{
			get { return _BillOfLading.Length == 0 ? null : new V2.Docs.Doc( _BillOfLading ); }
		}

		#endregion

		#region Валюта

		public Kesco.Lib.Web.DocTypes.Field CurrencyField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("722"); }
		} //Валюта
		public string _Currency
		{
			get { return GetPropData(CurrencyField); }
			set { SetProp(CurrencyField, value); }
		}

		public override Currency Currency
		{
			get { return _Currency.Length == 0 ? null : new Currency(_Currency); }
		}

		#endregion

		#region Примечание

		public Kesco.Lib.Web.DocTypes.Field PrimechanieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("723"); }
		} //Примечание
		public string _Primechanie
		{
			get { return GetPropData(PrimechanieField); }
			set { SetProp(PrimechanieField, value); }
		}

		#endregion

		#region ТранспортныйРаздел


		public Kesco.Lib.Web.DocTypes.Field DoverennostField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1270"); }
		} //Doverennost
		public string _Doverennost
		{
			get { return GetPropData(DoverennostField); }
			set { SetProp(DoverennostField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field VoditelField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1271"); }
		} //Voditel
		public string _Voditel
		{
			get { return GetPropData(VoditelField); }
			set { SetProp(VoditelField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field AvtomobilField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1272"); }
		} //Avtomobil
		public string _Avtomobil
		{
			get { return GetPropData(AvtomobilField); }
			set { SetProp(AvtomobilField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field AvtomobilNomerField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1273"); }
		} //AvtomobilNomer
		public string _AvtomobilNomer
		{
			get { return GetPropData(AvtomobilNomerField); }
			set { SetProp(AvtomobilNomerField, value); }
		}

		public Kesco.Lib.Web.DocTypes.Field PritsepNomerField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1274"); }
		} //PritsepNomer
		public string _PritsepNomer
		{
			get { return GetPropData(PritsepNomerField); }
			set { SetProp(PritsepNomerField, value); }
		}


		#region ТранспортнаяНакладная
		public Kesco.Lib.Web.DocTypes.Field TTNTrField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1584"); }
		} // Договор
		public string _TTNTr
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(TTNTrField._ID));
				return col.Count > 0 ? col[0] : "";
			}
			set
			{
				RemoveAllBaseDocs(TTNTrField._ID);
				if (value.Length > 0) AddBaseDoc(value, TTNTrField._ID);
			}
		}

		public Doc TTNTr
		{
			get { return _TTNTr.Length == 0 ? null : new Doc(_TTNTr); }
		}

		#endregion
		#endregion

		public Kesco.Lib.Web.DocTypes.Field KursField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1044"); }
		} //Курс
		public string _Kurs
		{
			get { return GetPropData(KursField); }
			set { SetProp(KursField, value); }
		}

		//public Kesco.Lib.Web.DocTypes.Field ScaleField			{get{return new Kesco.Lib.Web.DocTypes.Field ("1045");}}  //кратность
		//public string _Scale {get{return GetPropData(ScaleField);}		set{SetProp(ScaleField,value);}}

		public Kesco.Lib.Web.DocTypes.Field FormulaDescrField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("1064"); }
		} //описание формулы
		public string _FormulaDescr
		{
			get { return GetPropData(FormulaDescrField); }
			set { SetProp(FormulaDescrField, value); }
		}


		public double Kolichestvo_Mris
		{
			get
			{
				double all = 0;
				string _u = "";
				int i = 0;
				Sale[] sales = MrisSales;
				foreach (Sale sl in sales)
				{
					if (i > 0 && !_u.Equals(sl._Unit))
					{
						all = 0;
						break;
					}
					all += sl.Kolichestvo;
					_u = sl._Unit;
					i++;
				}
				return all;
			}
		}


		public string GetKolichestvoUpakovka()
		{
			if (this.New || this.DataUnavailable)
			{
				return "";
			}

			string sql = @"
SELECT  ЕД.ЕдиницаРус Упаковка, SUM(ROUND(ДНС.Количество/КоличествоЕдиницОсновных,2)) Количество
FROM vwДвиженияНаСкладах ДНС (nolock)
	INNER JOIN Справочники.dbo.ЕдиницыИзмеренияДополнительные ДЕД ON ДНС.КодУпаковки=ДЕД.КодЕдиницыИзмеренияДополнительной
		INNER JOIN Справочники.dbo.ЕдиницыИзмерения ЕД ON ДЕД.КодЕдиницыИзмерения=ЕД.КодЕдиницыИзмерения
WHERE КодДокумента=" + ID + @"
GROUP BY ДЕД.КодЕдиницыИзмерения, ЕД.ЕдиницаРус";

			DataTable dt = new DataTable();
			Env.Docs.Find(sql, dt);

			if (dt.Rows.Count != 1)
			{
				return "";
			}

			StringBuilder sb = new StringBuilder();
			StringWriter w = new StringWriter();
			sb.Append("[");
			Page.RenderNumber(w, dt.Rows[0]["Количество"].ToString(), 2);
			sb.Append(w.ToString());
			sb.Append(" ");
			sb.Append(dt.Rows[0]["Упаковка"].ToString());
			sb.Append("]");

			return sb.ToString();
		}

		public decimal VsegoAll_Mris
		{
			get
			{
				decimal all = 0;
				Sale[] sales = MrisSales;
				foreach (Sale sl in sales)
				{
					if  (sl._Vsego.Length==0) continue;
					all += sl.Vsego;
				}
				return all;
			}
		}

		public decimal VsegoAll_USL
		{
			get
			{
				decimal all = 0;
				FactUsl[] sales = Usls;
				foreach (FactUsl sl in sales) all += sl.Vsego;
				return all;
			}
		}

		public decimal VsegoAll
		{
			get { return VsegoAll_Mris + VsegoAll_USL; }
		}


		public decimal SummaNDSAll_Mris
		{
			get
			{
				decimal all = 0;
				Sale[] sales = MrisSales;
				foreach (Sale sl in sales)
				{
					if  (sl._SummaNDS.Length==0) continue;
					all += sl.SummaNDS;
				}
				return all;
			}
		}

		public decimal SummaNDSAll_USL
		{
			get
			{
				decimal all = 0;
				FactUsl[] sales = Usls;
				foreach (FactUsl sl in sales) all += sl.SummaNDS;
				return all;
			}
		}

		public decimal SummaNDSAll
		{
			get { return SummaNDSAll_Mris + SummaNDSAll_USL; }
		}


		public decimal SummaOutNDSAll_Mris
		{
			get
			{
				decimal all = 0;
				Sale[] sales = MrisSales;
				foreach (Sale sl in sales)
				{
					if  (sl._SummaOutNDS.Length==0) continue;
					all += sl.SummaOutNDS;
				}
				return all;
			}
		}

		public decimal SummaOutNDSAll_USL
		{
			get
			{
				decimal all = 0;
				FactUsl[] sales = Usls;
				foreach (FactUsl sl in sales) all += sl.SummaOutNDS;
				return all;
			}
		}

		public decimal SummaOutNDSAll
		{
			get { return SummaOutNDSAll_Mris + SummaOutNDSAll_USL; }
		}


		public int MaxOrder_Mris
		{
			get
			{
				int all = 0;
				Sale[] sales = MrisSales;
				foreach (Sale sl in sales)
				{
					if (sl._Order.Length == 0) all++;
					else if (all < sl.Order) all = sl.Order;
				}
				return all;
			}
		}

		public int MaxOrder_USL
		{
			get
			{
				int all = 0;
				FactUsl[] sales = Usls;
				foreach (FactUsl sl in sales)
				{
					if (sl._Order.Length == 0) all++;
					else if (all < sl.Order) all = sl.Order;
				}
				return all;
			}
		}


		protected override void RenderCmdTextBeforeInsertUpdate(StringWriter w)
		{
			base.RenderCmdTextBeforeInsertUpdate(w);

			#region Изменение связанных наборов

			w.Write("\nDECLARE @moveID int");

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("usls") ? props["usls"] : ""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls); //inserted

			foreach (string _pos in del)
				if (!ins.Contains(_pos))
				{
					RenderCmdTextSaveNaborUSLDelete(w, "", _pos);
					RenderCmdTextSaveUSLDelete(w, _pos);
				}

			foreach (string _pos in ins)
				RenderCmdTextBeforeInsertUpdateNaborsUsls(w, _pos);

			#endregion
		}

		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			int order = 0;

			//MRIS
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("mrissales") ? props["mrissales"] : ""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales); //inserted

			foreach (string _pos in del)
				if (!ins.Contains(_pos))
					RenderCmdTextSaveMrisDelete(w, _pos);

			RenderSaveMrisBulkInsert(w,ins);
			foreach (string _pos in ins)
				if (del.Contains(_pos)) RenderCmdTextSaveMrisUpdate(w, _pos, ref order);
				//else RenderCmdTextSaveMrisInsert(w, _pos, ref order);


			//FactUSL

			order = 0;

			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("usls") ? props["usls"] : ""); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls); //inserted


			foreach (string _pos in ins)
			{
				if (del.Contains(_pos))
				{
					w.Write("\nSET @moveID=" + _pos + " --UpdUsl");
					RenderCmdTextSaveNaborUSLs(w, _pos);
					RenderCmdTextSaveUSLUpdate(w, _pos, ref order);
				}
				else
				{
					RenderCmdTextSaveUSLInsert(w, _pos, ref order);
					RenderCmdTextSaveNaborUSLs(w, _pos);
				}
			}

		}

		private void RenderSaveMrisBulkInsert(StringWriter wr, StringCollection col)
		{
			StringWriter w=new StringWriter();

			int order = 0;
			bool fl=false;
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			foreach (string _pos in col)
			{
				Sale mris = new Sale(_pos);
				mris.LongLiver=true;

				if (!mris.New) continue;
				fl=true;
				if (order > 0) w.Write("\n UNION ALL \n");
				order++;
				if (mris._Order.Length==0) mris._Order=(MaxOrder_Mris+1).ToString();
				w.Write("SELECT @id, {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, GetUTCDate()",
					mris._TypeTransaction,
					mris._Delivery.Length > 0 ? mris._Delivery : "NULL",
					mris._SkladFrom.Length > 0 ? mris._SkladFrom : "NULL",
					mris._SkladTo.Length > 0 ? mris._SkladTo : "NULL",
					mris._DateMove.Length > 0 ? Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( mris.DateMove ) : Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( this.Date ),
					mris._Resource.Length > 0 ? mris._Resource: "NULL",
					Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( mris._ResourceRus ),
					Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( mris._ResourceLat ),
					mris._Kolichestvo.Length > 0 ? mris._Kolichestvo.Replace(',','.'): "NULL",
					mris._Unit.Length > 0 ? mris._Unit: "NULL",
					mris._Upakovka.Length > 0 ? mris._Upakovka : "NULL",
					mris._CostOutNDS.Length > 0 ? mris._CostOutNDS.Replace(',','.') : "NULL",
					mris._StavkaNDS.Length > 0 ? mris._StavkaNDS.Replace(',','.') : "NULL",
					mris._Aktsiz.Length > 0 ? mris._Aktsiz : "NULL",
					mris._SummaNDS.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.SummaNDS,2), 2) : "NULL",
					mris._SummaOutNDS.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.SummaOutNDS,2), 2) : "NULL",
					mris._Vsego.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.Vsego,2), 2) : "NULL",
					mris._Country.Length > 0 ? mris._Country : "NULL",
					mris._GTD.Length > 0 ? mris._GTD : "NULL",
					mris._Order,
					mris._MCoef.Length > 0 ? mris._MCoef:"1",
					p._CurrentEmployee
				);
			}
			if (fl)
			{
				wr.Write("\n\nINSERT vwДвиженияНаСкладах(КодДокумента, ТипТранзакции, КодОтправкиВагона, КодСкладаОтправителя, КодСкладаПолучателя, ДатаДвижения, КодРесурса, РесурсРус, РесурсЛат, Количество, КодЕдиницыИзмерения, КодУпаковки, ЦенаБезНДС, КодСтавкиНДС,Акциз, СуммаНДС, СуммаБезНДС, Всего, КодСтраныПроисхождения, КодТаможеннойДекларации, Порядок, Коэффициент, Изменил, Изменено)\n");
				wr.Write(w.ToString());
				wr.Write("\n");
				RenderCmdTextOnError(wr);
			}

		}


		public Kesco.Lib.Web.DocTypes.Field MonthResourceField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ( "1718" ); }
		}

		public string _MonthResource
		{
			get { return GetPropData( MonthResourceField ); }
			set { SetProp( MonthResourceField, value ); }
		}

		#region MRIS

		public Kesco.Lib.Web.DocTypes.Field MrisSaleField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("760"); }
		} //Товарная часть

		public string _MrisSales
		{
			get { return GetProp("mrissales", new Kesco.Lib.Web.Entities.LoadDelegate(LoadMrisSales)); }
			set { SetProp("mrissales", value); }
		}

		public Sale[] MrisSales
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
				Sale[] arr = new Sale[col.Count];
				for (int i = 0; i < col.Count; i++) arr[i] = new Sale(col[i]);
				return arr;
			}
		}

		public void LoadMrisSales()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find("SELECT * FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt);

			Sale sl;
			StringCollection col = new StringCollection();

			for (int i = 0; i < dt.Rows.Count; i++)
			{
				sl = new Sale(dt.Rows[i]["КодДвиженияНаСкладе"].ToString());
				sl.Populate(dt.Rows[i], Sale.DefaultMapping);
				col.Add(sl._ID);
			}

			props["mrissales"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public static DataTable GetMrisSales( string id )
		{
			DataTable dt = new DataTable();

			Env.Docs.Find( String.Format( @"
SELECT X.*, Ед.ЕдиницаРус, НДС.СтавкаНдс,
CONVERT(varchar, {0}) + '_' + CONVERT(varchar, X.КодРесурса) + '_' + CONVERT(varchar, X.КодСтавкиНДС) + '_' + REPLACE(REPLACE(CONVERT(varchar,ЦенаБезНДС), '.','_'),',','_') УникальныйКлюч  
FROM(
	SELECT
		КодРесурса
		,РесурсРус
		,РесурсЛат
		,SUM(ROUND(Количество,3)) Количество
		,КодЕдиницыИзмерения
		,ЦенаБезНдс
		,КодСтавкиНдс
		,SUM(ROUND(Всего/ISNULL(NULLIF(Количество,0),1),2)) ЦенаНдс
		,SUM(СуммаБезНдс) СуммаБезНдс
		,SUM(СуммаНдс) СуммаНдс
		,SUM(Всего) Всего
	FROM vwДвиженияНаСкладах (nolock)
	WHERE КодДокумента = {0}
	GROUP BY КодРесурса, РесурсРус, РесурсЛат, КодЕдиницыИзмерения, КодСтавкиНдс, ЦенаБезНдс
) X
	LEFT JOIN Справочники.dbo.ЕдиницыИзмерения Ед ON Ед.КодЕдиницыИзмерения = X.КодЕдиницыИзмерения
	LEFT JOIN Справочники.dbo.СтавкиНДС НДС ON НДС.КодСтавкиНДС = X.КодСтавкиНдс", id ), dt );

			return dt;
		}

		public void ReloadMrisSales()
		{
			props.Remove("mrissales");
			props.Remove("@mrissales");
			LoadMrisSales();
		}

		public MRIS.Sale FindPositionByID(string id)
		{
			MRIS.Sale m = null;

			foreach(MRIS.Sale mt in MrisSales)
			{
				if(mt._ID==id)
				{
					m = mt;
					break;
				}
			}
			return m;
		}

		private void RenderCmdTextSaveMrisInsert(StringWriter w, string _mris, ref int order)
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwДвиженияНаСкладах(");
			colpos = w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveMrisInsertUpdateParameters(w, ref colpos, ref n, _mris, ref order);
			w.Write(")");
			RenderCmdTextOnError(w);
			w.Write("\nSET @moveID=SCOPE_IDENTITY()");

			if (n > 0) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos;
		}

		private void RenderCmdTextSaveMrisUpdate(StringWriter w, string _mris, ref int order)
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write("\nSET @moveID=" + _mris + " --UpdMris");

			w.Write("\nUPDATE vwДвиженияНаСкладах SET");
			RenderCmdTextSaveMrisInsertUpdateParameters(w, ref colpos, ref n, _mris, ref order);
			w.Write("\nWHERE КодДвиженияНаСкладе=" + _mris);
			RenderCmdTextOnError(w);
			if (n == 0) w.GetStringBuilder().Length = pos; //отменяем чего записали
			else modifiedCounter += n;
		}

		private void RenderCmdTextSaveMrisDelete(StringWriter w, string _mris)
		{
			Sale sl = new Sale(_mris);
			w.Write("\n");
			sl.RenderCmdTextDelete(w);

			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		private void RenderCmdTextSaveMrisInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _mris, ref int order)
		{
			order++;
			Sale mris = new Sale(_mris);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w, ref colpos, ref n, "КодДокумента", "@id");
			if (mris.IsPropModified("ttr")) RenderCmdTextParameter(w, ref colpos, ref n, "ТипТранзакции", mris._TypeTransaction);

			if (mris.IsPropModified("skladfrom")) RenderCmdTextParameter(w, ref colpos, ref n, "КодСкладаОтправителя", mris._SkladFrom);
			if (mris.IsPropModified("skladto")) RenderCmdTextParameter(w, ref colpos, ref n, "КодСкладаПолучателя", mris._SkladTo);
			if (mris.IsPropModified("datemove")) RenderCmdTextParameter(w, ref colpos, ref n, "ДатаДвижения", Entity.GetSqlLiteral( mris.DateMove ) );

			if (mris.IsPropModified("resource")) RenderCmdTextParameter(w, ref colpos, ref n, "КодРесурса", mris._Resource);
			if (mris.IsPropModified("resourcerus")) RenderCmdTextParameter(w, ref colpos, ref n, "РесурсРус", mris._ResourceRus, "st");
			if (mris.IsPropModified("resource") || mris.IsPropModified("resourcelat")) RenderCmdTextParameter(w, ref colpos, ref n, "РесурсЛат", mris._ResourceLat, "st");
			if (mris.IsPropModified("kolichestvo")) RenderCmdTextParameter(w, ref colpos, ref n, "Количество", mris._Kolichestvo);
			if (mris.IsPropModified("unit")) RenderCmdTextParameter(w, ref colpos, ref n, "КодЕдиницыИзмерения", mris._Unit);
			if (mris.IsPropModified("mcoef")) RenderCmdTextParameter(w, ref colpos, ref n, "Коэффициент", mris._MCoef);

			if (mris.IsPropModified("upk")) RenderCmdTextParameter(w, ref colpos, ref n, "КодУпаковки", mris._Upakovka);
			//if(mris.IsPropModified("mbrutto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"МассаБрутто",mris._MBrutto);
			if (mris.IsPropModified("costoutnds")) RenderCmdTextParameter(w, ref colpos, ref n, "ЦенаБезНДС", mris._CostOutNDS);
			if (mris.IsPropModified("stavkands")) RenderCmdTextParameter(w, ref colpos, ref n, "КодСтавкиНДС", mris._StavkaNDS);
			if (mris.IsPropModified("aktsiz")) RenderCmdTextParameter(w, ref colpos, ref n, "Акциз", mris._Aktsiz);
			if (mris.IsPropModified("summands")) RenderCmdTextParameter(w, ref colpos, ref n, "СуммаНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.SummaNDS, 2), 2));
			if (mris.IsPropModified("summaoutnds")) RenderCmdTextParameter(w, ref colpos, ref n, "СуммаБезНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.SummaOutNDS, 2), 2));
			if (mris.IsPropModified("vsego")) RenderCmdTextParameter(w, ref colpos, ref n, "Всего", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.Vsego, 2), 2));
			if (mris.IsPropModified("country")) RenderCmdTextParameter(w, ref colpos, ref n, "КодСтраныПроисхождения", mris._Country);
			if (mris.IsPropModified("gtd")) RenderCmdTextParameter(w, ref colpos, ref n, "КодТаможеннойДекларации", mris._GTD);
			if (mris.IsPropModified("order")) RenderCmdTextParameter(w, ref colpos, ref n, "Порядок", mris._Order);
			if (mris.IsPropModified("shipment"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КодОтправкиВагона",mris._Delivery);

			RenderCmdTextParameter(w, ref colpos, ref n, "Изменил", p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w, ref colpos, ref n, "Изменено", "GetUTCDate()"); //добавляем всегда

			n -= 3;
		}


		public void MRIS_ClearNabors()
		{
			MRIS.MRIS mr;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
			for (int i = 0; i < col.Count; i++)
			{
				mr = new MRIS.MRIS(col[i]);
				mr._Nabors = "";
				mr.LongLiver = true;
			}
		}

		public void MRIS_ClearSkladFrom()
		{
			MRIS.MRIS mr;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
			for (int i = 0; i < col.Count; i++)
			{
				mr = new MRIS.MRIS(col[i]);
				mr._SkladFrom = "";
				mr.LongLiver = true;
			}
		}

		public void MRIS_ClearSkladTo()
		{
			MRIS.MRIS mr;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
			for (int i = 0; i < col.Count; i++)
			{
				mr = new MRIS.MRIS(col[i]);
				mr._SkladTo = "";
				mr.LongLiver = true;
			}
		}


		public DataTable GetResourceGroup()
		{
			DataTable dt = new DataTable();

			Env.Docs.Find(String.Format( @"
SELECT
	res.РесурсРус		Ресурс
	,SUM(d.Количество)	Количество
	,ei.ЕдиницаРус		ЕдиницаРус
	,SUM(d.ЦенаБезНДС)	ЦенаБезНДС
	,nds.СтавкаНДС		СтавкиНДС
	,SUM(d.СуммаНДС)	СуммаНДС
	,SUM(d.СуммаБезНДС)	СуммаБезНДС
	,SUM(d.Всего)		Всего
	,res.Точность		Точность
FROM vwДвиженияНаСкладах d (nolock)
	INNER JOIN Справочники.dbo.Ресурсы res (nolock) on res.КодРесурса=d.КодРесурса
	LEFT JOIN Справочники.dbo.СтавкиНДС nds on nds.КодСтавкиНДС=d.КодСтавкиНДС
	LEFT JOIN Справочники.dbo.ЕдиницыИзмерения ei on ei.КодЕдиницыИзмерения=d.КодЕдиницыИзмерения
WHERE КодДокумента={0}
GROUP BY res.РесурсРус,ei.ЕдиницаРус,nds.СтавкаНДС,res.Точность",this._ID),dt);

			return dt;
		}

		public void ReloadPositions()
		{
			props.Remove("mrissales");
			props.Remove("@mrissales");

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwДвиженияНаСкладах WHERE КодДокумента="+_ID,dt);

			Sale n;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				n=new Sale(dt.Rows[i]["КодДвиженияНаСкладе"].ToString());

				n._Kolichestvo = GetCellValue(dt.Rows[i],"Количество");
				n._Unit = GetCellValue(dt.Rows[i],"КодЕдиницыИзмерения");
				n._Resource = GetCellValue(dt.Rows[i],"КодРесурса");
				n._Delivery = GetCellValue(dt.Rows[i],"КодОтправкиВагона");
				n._Upakovka = GetCellValue(dt.Rows[i],"КодУпаковки");
				n._CostOutNDS = GetCellValue(dt.Rows[i],"ЦенаБезНДС");
				n._StavkaNDS = GetCellValue(dt.Rows[i],"КодСтавкиНДС");
				n._SummaNDS = GetCellValue(dt.Rows[i],"СуммаНДС");
				n._SummaOutNDS = GetCellValue(dt.Rows[i],"СуммаБезНДС");
				n._Vsego = GetCellValue(dt.Rows[i],"Всего");

				col.Add(n._ID);
			}

			props["mrissales"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		/// <summary>
		/// Отображение табличной части ТТН с ресурсами.
		/// Вынесено в V2, чтобы не переделывать подписанную и обычную страницу накладной
		/// </summary>
		/// <param name="IsResourceView">true - вывод строго движений без отправок</param>
		/// <param name="page">страница, на которую добавляется таблица</param>
		public void RenderMrisDetailsStatic( TextWriter w, bool IsResourceView, Lib.Web.DataObjectModel.Web.V3.DocPage page, Lib.Web.DataObjectModel.Web.V4.PagingBar pager )
		{
			w.Write(@"<table style='WIDTH:100%;BORDER-COLOR:gray;BORDER-COLLAPSE:collapse;' cellpadding=1 cellspacing=0 border=1>
				<tr style='TEXT-ALIGN:center;' class='GridFirstRow GridRow HG gridHeader'>
					<td class='GridFirstCell GridCell'>&nbsp;</td>" );
			if( !IsResourceView ) w.Write(@"
					<td class='GridCell'>Отправка</td>" );

            string countryField = @"<td class='GridCell' noWrap>Страна происхождения</td>";

            string gtdField = @"<td class='GridCell'>ТД</td>";


            bool showCountryField = false;
            bool showGTDField = false;
            foreach (var mrisSale in this.MrisSales)
            {
                if (!String.IsNullOrEmpty(mrisSale._Country))
                    showCountryField = true;

                if (!String.IsNullOrEmpty(mrisSale._GTD))
                    showGTDField = true;
            }

			w.Write(@"
					<td class='GridCell'>Продукт</td>
					<td class='GridCell' noWrap>Кол-во</td>
					<td class='GridCell'>Ед.</td>
					<td class='GridCell' noWrap>Цена без НДС</td>
					<td class='GridCell'>%</td>
					<td class='GridCell' noWrap>Сумма без НДС</td>
					<td class='GridCell' noWrap>Сумма НДС</td>
					<td class='GridCell'>Всего</td>
                    {0}
                    {1}
				</tr>",
                      showCountryField ? countryField : "",
                      showGTDField ? gtdField : "");

            
            

			NumberFormatInfo nfiDouble = (NumberFormatInfo)NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol="";
			nfiDouble.CurrencyDecimalDigits=0;

			int scale = this.CurrencyScale, maxScale = 4;

			pager.MaxPageNumber = (this.MrisSales.Length / pager.RowsPerPage) + ((this.MrisSales.Length % pager.RowsPerPage)==0 ? 0 : 1);
			pager.SetDisabled(false);

			int pg = pager.RowsPerPage;
			for(int i = pager.RowsPerPage*(pager.CurrentPageNumber-1); (i < this.MrisSales.Length) && pg!=0; i++,pg--)
			{
				V2.Docs.MRIS.Sale sl = this.MrisSales[i];
                
				if( sl._Resource.Length != 0 )
					nfiDouble.CurrencyDecimalDigits=sl.Resource.GetScale4Unit(sl._Unit,0);

				w.Write("<tr class=\"GridRow\">");

				w.Write("<td class='GridFirstCell GridCell HG'>");
				w.Write(@"<a href='#' onkeydown=""if(event.keyCode==13){");
				w.Write("event.returnValue=false;doSrvCmdAsync('EditPosition','{0}');",sl._ID);
				w.Write("}");
				w.Write(@""" onclick=""doSrvCmdAsync('EditPosition','{0}');""><IMG src=""/styles/editgray.gif"" tabindex='0' border=0/></a>",sl._ID);
				w.Write("</td>");

				if(!IsResourceView)
				{
					w.Write("<td class=\"GridCell\">");
					if(sl._Delivery.Length>0)
					{
						V2.Docs.Deliveries.Delivery dl = new V2.Docs.Deliveries.Delivery(sl._Delivery);

						page.RenderLinkDelivery(w,dl._ID);
						w.Write(dl._Delivery);
						page.RenderLinkEnd(w);
					}
					w.Write("</td>");
				}

				w.Write("<td class=\"GridCell\">");
				if(sl._Resource.Length>0)
				{
					page.RenderLinkResource(w, sl._Resource);
					w.Write(sl._ResourceRus);
					page.RenderLinkEnd(w);
				}
				else
					w.Write("&nbsp;");
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" noWrap align=\"right\">");
				w.Write("<table  style=\"WIDTH:100%\" cellpadiing=0 cellspacing=0 border=0>");
				w.Write("<tr class=\"\">");
				w.Write("<td style=\"WIDTH:100%; border-bottom: none;\" align=\"right\">");
				w.Write(sl._Kolichestvo.Length==0?"":sl.Kolichestvo.ToString("C",nfiDouble));
				w.Write("</td>");
				w.Write("<td style=\"border-bottom: none;\">");
				w.Write( !this.IsCorrected && ( sl._SkladFrom.Length > 0 || sl._SkladTo.Length > 0 ) ? string.Format(@"<a href='#' title='наборы продукта' onclick=""doSrvCmd('DistribSale','{0}');return false;""><img src=""/styles/detail.gif"" border=0></a>", sl._ID ) : "" );
				w.Write("</td>");
				w.Write("</tr>");
				w.Write("</table>");
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" align=\"center\">");
				w.Write(sl._Unit.Length==0?"":HttpUtility.HtmlEncode(sl.Unit._SymbolRus));
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" noWrap align=\"right\">");
				Lib.Web.DataObjectModel.Web.V3.Page.RenderNumber(w,sl._CostOutNDS,scale, maxScale, " ");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"center\">");
                
				var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sl.StavkaNDS._ValidAtFrom);
				var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sl.StavkaNDS._ValidAtTo);
				var docDate = _Date.Length > 0 ? Date : DateTime.Today;

		if (!(validatFrom <= docDate && validatTo > docDate))
					
                {
                    w.Write("<span style='COLOR: red' title='{0}'>",  V3.DocPage.MSG_NDS_ValidAt);
                    w.Write(sl.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
                    w.Write("</span>");
                }
                else
                {
                    w.Write(sl.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
                }
				
                
				
                w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				Lib.Web.DataObjectModel.Web.V3.Page.RenderNumber(w,sl._SummaOutNDS,scale, maxScale, " ");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				Lib.Web.DataObjectModel.Web.V3.Page.RenderNumber(w,sl._SummaNDS,scale, maxScale, " ");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				Lib.Web.DataObjectModel.Web.V3.Page.RenderNumber(w,sl._Vsego,scale, maxScale, " ");
				w.Write("</td>");

                if (showCountryField)
                if (!String.IsNullOrEmpty(sl._Country))
                {
                    w.Write("<td class=\"GridCell\" align=\"left\" noWrap>");
                    w.Write(sl.Country.Name);
                    w.Write("</td>");
                }
                else
                {
                    w.Write("<td class=\"GridCell\" align=\"left\" noWrap>");
                    w.Write("</td>");
                }

                if(showGTDField)
                if (!String.IsNullOrEmpty(sl._GTD))
                {
                    w.Write("<td class=\"GridCell\" align=\"left\" noWrap>");

                    w.Write(@"<a href='#' onkeydown=""if(event.keyCode==13){");
                    w.Write("event.returnValue=false;docView_show({0});", sl.GTD._Number);
                    w.Write("}");
                    w.Write(@""" onclick=""docView_show({0});"">{1} {2}</a>", sl.GTD.ID, sl.GTD._Number,
                        sl.GTD._Date.Length == 0 ? "" : " от " + sl.GTD.Date.ToString("dd.MM.yyyy") + "г.");
                    w.Write("</td>");
                }
                else
                {
                    w.Write("<td class=\"GridCell\" align=\"left\" noWrap>");
                    w.Write("</td>");
                }


				w.Write("</tr>");
			}

			w.Write("</table>");
		}

		#endregion

		#region FactUsl

		public void USL_ClearAgent1()
		{
			FactUsl us;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
			for (int i = 0; i < col.Count; i++)
			{
				us = new FactUsl(col[i]);
				us._Agent1 = "0";
				us.LongLiver = true;
			}
		}

		public void USL_ClearAgent2()
		{
			FactUsl us;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
			for (int i = 0; i < col.Count; i++)
			{
				us = new FactUsl(col[i]);
				us._Agent2 = "0";
				us.LongLiver = true;
			}
		}

		public Kesco.Lib.Web.DocTypes.Field UslField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ("792"); }
		} //Транспортная часть

		public string _Usls
		{
			get { return GetProp("usls", new Kesco.Lib.Web.Entities.LoadDelegate(LoadUsls)); }
			set { SetProp("usls", value); }
		}

		public FactUsl[] Usls
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
				FactUsl[] arr = new FactUsl[col.Count];
				for (int i = 0; i < col.Count; i++) arr[i] = new FactUsl(col[i]);
				return arr;
			}
		}

		public FactUsl[] UslsGroup
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
				FactUsl[] arr = new FactUsl[col.Count];

				for (int i = 0; i < col.Count; i++)
				{
					arr[i] = new FactUsl(col[i]);
				}

				return arr;
			}
		}

		public void LoadUsls()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find("SELECT * FROM vwОказанныеУслуги (nolock) WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt);

			FactUsl usl;
			StringCollection col = new StringCollection();

			for (int i = 0; i < dt.Rows.Count; i++)
			{
				usl = new FactUsl(dt.Rows[i]["КодОказаннойУслуги"].ToString());
				usl.Populate(dt.Rows[i], FactUsl.DefaultMapping);
				col.Add(usl._ID);
			}

			props["usls"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public void ReloadUsls()
		{
			props.Remove("usls");
			props.Remove("@usls");
			LoadUsls();
		}


		private void RenderCmdTextSaveUSLInsert(StringWriter w, string _usl, ref int order)
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwОказанныеУслуги(");
			colpos = w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveUSLInsertUpdateParameters(w, ref colpos, ref n, _usl, ref order);
			w.Write(")");
			RenderCmdTextOnError(w);
			w.Write("\nSET @moveID=SCOPE_IDENTITY() --I");
			if (n > 0) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos;

		}

		private void RenderCmdTextSaveUSLUpdate(StringWriter w, string _usl, ref int order)
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwОказанныеУслуги SET");
			RenderCmdTextSaveUSLInsertUpdateParameters(w, ref colpos, ref n, _usl, ref order);
			w.Write("\nWHERE КодОказаннойУслуги=" + _usl);
			RenderCmdTextOnError(w);
			if (n == 0) w.GetStringBuilder().Length = pos; //отменяем чего записали
			else modifiedCounter += n;


		}

		private void RenderCmdTextSaveUSLDelete(StringWriter w, string _usl)
		{
			FactUsl sl = new FactUsl(_usl);
			w.Write("\n");
			sl.RenderCmdTextDelete(w);

			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		private void RenderCmdTextSaveUSLInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _usl, ref int order)
		{
			order++;
			FactUsl usl = new FactUsl(_usl);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w, ref colpos, ref n, "КодДокумента", "@id");

			if (usl.IsPropModified("agent1")) RenderCmdTextParameter(w, ref colpos, ref n, "Агент1", usl._Agent1);
			if (usl.IsPropModified("agent2")) RenderCmdTextParameter(w, ref colpos, ref n, "Агент2", usl._Agent2);
			//if (usl.IsPropModified("mrissale")) RenderCmdTextParameter(w, ref colpos, ref n, "КодДвиженияНаСкладе", usl._MrisSale);

			if (usl.IsPropModified("resource")) RenderCmdTextParameter(w, ref colpos, ref n, "КодРесурса", usl._Resource);
			if (usl.IsPropModified("resourcerus")) RenderCmdTextParameter(w, ref colpos, ref n, "РесурсРус", usl._ResourceRus, "st");
			if (usl.IsPropModified("resource") || usl.IsPropModified("resourcelat")) RenderCmdTextParameter(w, ref colpos, ref n, "РесурсЛат", usl._ResourceLat, "st");
			if (usl.IsPropModified("kolichestvo")) RenderCmdTextParameter(w, ref colpos, ref n, "Количество", usl._Kolichestvo);
			if (usl.IsPropModified("unit")) RenderCmdTextParameter(w, ref colpos, ref n, "КодЕдиницыИзмерения", usl._Unit);
			if (usl.IsPropModified("mcoef")) RenderCmdTextParameter(w, ref colpos, ref n, "Коэффициент", usl._MCoef);
			if (usl.IsPropModified("costoutnds")) RenderCmdTextParameter(w, ref colpos, ref n, "ЦенаБезНДС", usl._CostOutNDS);
			if (usl.IsPropModified("stavkands")) RenderCmdTextParameter(w, ref colpos, ref n, "КодСтавкиНДС", usl._StavkaNDS);
			if (usl.IsPropModified("summands")) RenderCmdTextParameter(w, ref colpos, ref n, "СуммаНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.SummaNDS, CurrencyScale), CurrencyScale));
			if (usl.IsPropModified("summaoutnds")) RenderCmdTextParameter(w, ref colpos, ref n, "СуммаБезНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.SummaOutNDS, CurrencyScale), CurrencyScale));
			if (usl.IsPropModified("vsego")) RenderCmdTextParameter(w, ref colpos, ref n, "Всего", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(usl.Vsego, CurrencyScale), CurrencyScale));
			if (!usl._Order.Equals(order.ToString())) RenderCmdTextParameter(w, ref colpos, ref n, "Порядок", order.ToString());

			RenderCmdTextParameter(w, ref colpos, ref n, "Изменил", p._CurrentEmployee);	// добавляем всегда
			RenderCmdTextParameter(w, ref colpos, ref n, "Изменено", "GetUTCDate()");		// добавляем всегда

			n -= 3;
		}


		private void RenderCmdTextBeforeInsertUpdateNaborsUsls(StringWriter w, string _move)
		{
			FactUsl move = new FactUsl(_move);
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._NaborsOriginal);	//deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._Nabors);			//inserted

			foreach (string _pos in del)
				if (!ins.Contains(_pos))
				{
					w.Write("\nSET @moveID=" + _pos + " --DelNaborUsl");
					RenderCmdTextSaveNaborUSLDelete(w, _pos);
				}
		}

		private void RenderCmdTextSaveNaborUSLs(StringWriter w, string _move)
		{
			FactUsl move = new FactUsl(_move);
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._NaborsOriginal); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._Nabors); //inserted


			foreach (string _pos in ins)
				if (del.Contains(_pos)) RenderCmdTextSaveNaborUSLUpdate(w, _pos);
				else RenderCmdTextSaveNaborUSLInsert(w, _pos);
		}

		private void RenderCmdTextSaveNaborUSLInsert(StringWriter w, string _Nabor)
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT НаборыУслуг(");
			colpos = w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveNaborUSLInsertUpdateParameters(w, ref colpos, ref n, _Nabor);
			w.Write(")");
			RenderCmdTextOnError(w);

			if (n > 0) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos;
		}

		private void RenderCmdTextSaveNaborUSLUpdate(StringWriter w, string _Nabor)
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE НаборыУслуг SET");
			RenderCmdTextSaveNaborUSLInsertUpdateParameters(w, ref colpos, ref n, _Nabor);
			w.Write("\nWHERE КодНабораУслуг=" + _Nabor);
			RenderCmdTextOnError(w);
			if (n == 0) w.GetStringBuilder().Length = pos; //отменяем чего записали
			else modifiedCounter += n;
		}

		private void RenderCmdTextSaveNaborUSLDelete(StringWriter w, string _Nabor)
		{
			RenderCmdTextSaveNaborUSLDelete(w, _Nabor, "");
		}

		private void RenderCmdTextSaveNaborUSLDelete(StringWriter w, string _Nabor, string _move)
		{
			if (_move.Length > 0)
			{
				w.Write("\nSET @moveID=" + _move);
				w.Write("\nDELETE НаборыУслуг WHERE КодОказаннойУслугиИсходящей=@moveID");
			}
			else
				w.Write("\nDELETE НаборыУслуг WHERE КодНабораУслуг=" + _Nabor);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}


		private void RenderCmdTextSaveNaborUSLInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _Nabor)
		{
			NaborUsl Nabor = new NaborUsl(_Nabor);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w, ref colpos, ref n, "КодОказаннойУслугиИсходящей", "@moveID");
			if (Nabor.IsPropModified("moveto")) RenderCmdTextParameter(w, ref colpos, ref n, "КодОказаннойУслугиВходящей", Nabor._MoveTo);
			if (Nabor.IsPropModified("kol")) RenderCmdTextParameter(w, ref colpos, ref n, "Количество", Nabor._Kolichestvo);
			if (Nabor.IsPropModified("summa")) RenderCmdTextParameter(w, ref colpos, ref n, "Сумма", Nabor._Summa);
			if (Nabor.IsPropModified("freekol")) RenderCmdTextParameter(w, ref colpos, ref n, "ПроизвольноеКоличество", Nabor._FreeKol);
			RenderCmdTextParameter(w, ref colpos, ref n, "Изменил", p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w, ref colpos, ref n, "Изменено", "GetUTCDate()"); //добавляем всегда

			n -= 3;
		}


		public void USL_ClearNabors()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);
			for (int i = 0; i < col.Count; i++)
			{
				FactUsl us = new FactUsl(col[i]);
				us._Nabors = "";
				us.LongLiver = true;
			}
		}

		#endregion

		public void SetSkladsForAllMris(string sf, string st)
		{
			_SkladFrom =sf; _SkladTo = st;

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
			V2.Docs.MRIS.Sale slA;
			for(int i=0; i<col.Count;i++)
			{
				slA = new Sale(col[i]);
				if (!slA._SkladFrom.Equals(sf)) slA._SkladFrom=sf;
				if (!slA._SkladTo.Equals(st)) slA._SkladTo=st;
				slA._TypeTransaction=V2.Transactions.TransactionType._Realizatsiya;
				slA.LongLiver=true;
			}

			_MrisSales=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		public override void FillTransaction(Transaction tran)
		{
			FillTransaction( tran, false );
		}


		public override void FillTransaction(V2.Transactions.Transaction tran, bool correct)
		{
			if (DataUnavailable) return;

			Transaction trn = new Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());

			V2.Docs.SCH.Nakladnaya originalTTN = CorrectingDoc;

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
			StringCollection colU = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Usls);

			if (col.Count + colU.Count == 0) return;
			if (col.Count + colU.Count == 1 && !correct) trn = tran;

			// Удаление существующих транзакций для документа
			if (correct)
				V2.Transactions.Transaction.clearByDocPodtverzhdenie(_ID);

			trnCollection = new Hashtable();
			for (int i = 0; i < col.Count; i++)
			{
				Sale mrisTran = new Sale(col[i]);
				if (mrisTran.Unavailable) continue;

				trn._Type = TransactionType._Realizatsiya;
				trn._Date = DateProvodkiField == null ? _Date : _DateProvodki;

				trn._DocPodtverzhdenie = _ID;
				trn._DocDogovor = _Dogovor;
				trn._DocPrilozhenie = _Prilozhenie;

				trn._Currency = _Currency;
				if (_Dogovor.Length > 0 && !Dogovor.Unavailable && !Dogovor.DataUnavailable)
				{
					if (Dogovor._UE.Equals("1")) trn._Currency = "0";
					if (trn._Currency.Length == 0) trn._Currency = Dogovor._Valyuta;
				}

				trn._PersonBefore = _Postavschik;
				trn._PersonAfter = _Platelschik;
				if (trn._PersonBefore.Length > 0 && !trn.PersonBefore.Unavailable) trn._BusinessProjectBefore = trn.PersonBefore._BProject;
				if (trn._PersonAfter.Length > 0 && !trn.PersonAfter.Unavailable) trn._BusinessProjectAfter = trn.PersonAfter._BProject;

				trn._Description = _Description;

				trn._StoreBefore = mrisTran._SkladFrom;
				trn._StoreAfter = mrisTran._SkladTo;
				trn._Resource = mrisTran._Resource;

				trn._Quantity = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(mrisTran.Kolichestvo/mrisTran.Resource.ConvertionCoefficient(mrisTran.Unit, mrisTran.Resource.Unit), 0);

				if( originalTTN != null )
				{
					// создание фин. операций по оригинальной ТТН...
					originalTTN.FillTransaction( tran, true );

					// ... и расчет разницы для создания ФО по данному документу
					decimal originalVsego = 0m;
					// ищем оригинальную позицию (корректируемое движение на складе), которая соответствует текущей
					StringCollection originalCol = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(originalTTN._MrisSales);
					for (int j = 0; j < originalCol.Count; j++)
					{
						Sale originalMris = new Sale(originalCol[j]);
						if( originalMris._Resource == mrisTran._Resource && originalMris._Unit == mrisTran._Unit && originalMris._StavkaNDS == mrisTran._StavkaNDS )
						{
							originalVsego = originalMris.Vsego;
							break;
						}
					}
					trn._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(mrisTran.Vsego - originalVsego, 0);
				}
				else
					trn._Summ = mrisTran._Vsego;

				if (!trn._Currency.Equals("0"))
					trn.RecalcSummaRUR();
				else
				{
					trn._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(trn._Summ.Length == 0 ? "0" : trn._Summ)
						*Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Kurs.Length == 0 ? "1" : _Kurs), 0);

					if (_Dogovor.Length > 0 && !Dogovor.Unavailable && !Dogovor.DataUnavailable)
						if (!Dogovor._Valyuta.Equals(Env._RusCurrency))
						{
							decimal d = Currency.MoneyConverter(Dogovor._Valyuta, Env._RusCurrency, trn._SummRUB, trn.Date, 2);
							if (d == -1) throw new Exception("Невозможно определить рублёвую сумму ТТН для создания финоперации на дату " + (trn._Date.Length > 0? trn.Date.ToString("dd.MM.yyyy"):"[не указана дата документа]"));
							else trn._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, 0);
						}
				}

				if (i != col.Count - 1 || correct)
				{
					try
					{
						trn.Save();
					}
					catch( SqlException ex )
					{
						throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, "Ошибка произошла при создании фин. операций по документу: " + this.FullName );
					}

					//trnCollection.Add(trnCollection.Count, trn);
					trn = new Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());
					if (colU.Count == 0 && i == col.Count - 2 && !correct) trn = tran;
				}
				else if (colU.Count != 0)
				{
					try
					{
						trn.Save();
					}
					catch( SqlException ex )
					{
						throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, "Ошибка произошла при создании фин. операций по документу: " + this.FullName );
					}

					//trnCollection.Add(trnCollection.Count, trn);
					trn = new Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());
				}
			}

			if (colU.Count == 1) trn = tran;
			for (int i = 0; i < colU.Count; i++)
			{
				FactUsl uslTran = new FactUsl(colU[i]);
				if (uslTran.Unavailable) continue;

				if (!uslTran._Agent1.Equals("0"))
					trn._Type = TransactionType._Person1Agent;
				else if (uslTran._Resource.Equals(Resource._AgentPremiya))
					trn._Type = TransactionType._AgentPremiya;
				else
					trn._Type = TransactionType._Realizatsiya;

				trn._Date = DateProvodkiField == null ? _Date : _DateProvodki; //в MOrder нет даты платежа

				trn._Currency = _Currency;
				if (_Dogovor.Length > 0 && !Dogovor.Unavailable && !Dogovor.DataUnavailable)
				{
					if (Dogovor._UE.Equals("1")) trn._Currency = "0";
					if (trn._Currency.Length == 0) trn._Currency = Dogovor._Valyuta;
				}

				trn._PersonBefore = _Postavschik;
				trn._PersonAfter = _Platelschik;

				if (trn._PersonBefore.Length > 0 && !trn.PersonBefore.Unavailable) trn._BusinessProjectBefore = trn.PersonBefore._BProject;
				if (trn._PersonAfter.Length > 0 && !trn.PersonAfter.Unavailable) trn._BusinessProjectAfter = trn.PersonAfter._BProject;

				trn._Description = _Description;

				//документы
				trn._DocDogovor = _Dogovor;
				trn._DocPrilozhenie = _Prilozhenie;

				trn._DocPodtverzhdenie = _ID;

				trn._Resource = uslTran._Resource;
				trn._Quantity = uslTran._Kolichestvo;

				if( originalTTN != null )
				{
					decimal originalVsego = 0m;
					// ищем оригинальную позицию (корректируемое движение на складе), которая соответствует текущей
					StringCollection originalColU = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(originalTTN._Usls);
					for (int j = 0; j < originalColU.Count; j++)
					{
						FactUsl originalUsl = new FactUsl(originalColU[j]);
						if( originalUsl._Resource == uslTran._Resource && originalUsl._Unit == uslTran._Unit && originalUsl._StavkaNDS == uslTran._StavkaNDS )
						{
							originalVsego = originalUsl.Vsego;
							break;
						}
					}
					trn._Summ = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(uslTran.Vsego - originalVsego, 0);
				}
				else
					trn._Summ = uslTran._Vsego;

				if (!trn._Currency.Equals("0"))
					trn.RecalcSummaRUR();
				else
				{
					trn._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(trn._Summ.Length == 0 ? "0" : trn._Summ)
						*Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Kurs.Length == 0 ? "1" : _Kurs), 0);

					if (_Dogovor.Length > 0 && !Dogovor.Unavailable && !Dogovor.DataUnavailable)
						if (!Dogovor._Valyuta.Equals(Env._RusCurrency))
						{
							decimal d = Currency.MoneyConverter(Dogovor._Valyuta, Env._RusCurrency, trn._SummRUB, trn.Date, 2);
							if (d == -1) throw new Exception("Невозможно определить рублёвую сумму ТТН для создания финоперации на дату " + (trn._Date.Length > 0? trn.Date.ToString("dd.MM.yyyy"):"[не указана дата документа]"));
							else trn._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, 0);
						}
				}

				if (i != colU.Count - 1)
				{
					trn.Save();
					//trnCollection.Add(trnCollection.Count, trn);
					trn = new Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());
					if (i == colU.Count - 2) trn = tran;
				}
			}
		}


		public void CancelLastPostions()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._MrisSales);
			if(col.Count>0)
			{
				int last = col.Count-1;
				string s = col[last];

				if(int.Parse(s)<0)
				{
					col.RemoveAt(last);
				}
			}
			this._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		#region Методы, связанные с отправками

		/// <summary>
		/// Заполнение позиций ТТН на основании выгружаемых отправок
		/// Вызываетяс из диалога "AddSumm" - после выбора ставки НДС, стоимости и цены.
		/// </summary>
		/// <param name="guid">GUID, используемый при выгрузке</param>
		/// <param name="stavkaId">Код ставки НДС</param>
		/// <param name="price">стоимость</param>
		/// <param name="stavka">сумма НДС</param>
		public void FillPositionsByGuid(Guid guid,int stavkaId,decimal price,decimal stavka)
		{
			// Отправку нельзя выгрузить дважды в одну и ту же табличную часть
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(string.Format(@"
SELECT v.*,res.РесурсРус,res.РесурсЛат FROM ОтправкаВагоновВыгрузка v (nolock)
	INNER JOIN Справочники.dbo.Ресурсы res on v.КодРесурса = res.КодРесурса
WHERE guid='{0}'
	AND NOT EXISTS(SELECT * FROM vwДвиженияНаСкладах WHERE vwДвиженияНаСкладах.КодДокумента = {1}
					AND vwДвиженияНаСкладах.КодОтправкиВагона = v.КодОтправкиВагона )", guid.ToString(), this._ID), dt);

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._MrisSales);

			for(int i=0;i<dt.Rows.Count;i++)
			{
				DataRow row = dt.Rows[i];

				decimal kol = System.Convert.ToDecimal(row["Количество"]);
				decimal summaOutNDS = kol * price;
				decimal vsego = summaOutNDS * (1 + stavka);
				decimal summaNDS = vsego - summaOutNDS;

                V2.Docs.MRIS.Sale n = new MRIS.Sale(Kesco.Lib.Web.Entities.Entity.GetNewID());
				n._Delivery = row["КодОтправкиВагона"].ToString();
				n._Resource = row["КодРесурса"].ToString();
				n._ResourceRus = row["РесурсРус"].ToString();
				n._ResourceLat = row["РесурсЛат"].ToString();
				n._Kolichestvo = row["Количество"].ToString();
				n._Unit = row["КодЕдиницыИзмерения"].ToString();

				n._SummaNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(summaNDS, CurrencyScale).Replace(',','.');
				n._SummaOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(summaOutNDS, CurrencyScale).Replace(',','.');
				n._Vsego = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(vsego, CurrencyScale).Replace(',','.');
				n._CostOutNDS = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(price, CurrencyScale).Replace(',','.');
				n._TypeTransaction = V2.Transactions.TransactionType._Realizatsiya;
				n._StavkaNDS = stavkaId.ToString();

				n.LongLiver = true;

				col.Add(n._ID);
			}
			this._MrisSales = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ClearDeliveryTemporary( guid.ToString() );
		}


		/// <summary>
		/// Заполнение свойств документа реализации по переданным через временную таблицу отправкам.
		/// Заполняются ГО, ГП, их реквизиты и отметки, а также узлы отправления/назначения.
		/// </summary>
		/// <param name="guid">GUID, используемый при выгрузке отправок</param>
		public void FillPositionsByGuid( string guid )
		{
			StringDictionary values = new StringDictionary();
			GetGPersonsByGUID( guid, ref values );

			// Собственно обновление полей документа
			foreach( string column in values.Keys )
				if( values[ column ] != null && values[ column ] != "" )
					switch( column )
					{
						case "кодго":
							this._GOPerson = values[ column ];
							break;
						case "узелотправления":
							this._GOPersonWesel = values[ column ];
							break;
						case "отметкиго":
							this._GOPersonNote = values[ column ];
							break;
						case "реквизитыго":
							this._GOPersonData = values[ column ];
							break;
						case "кодгп":
							this._GPPerson = values[ column ];
							break;
						case "узелназначения":
							this._GPPersonWesel = values[ column ];
							break;
						case "отметкигп":
							this._GPPersonNote = values[ column ];
							break;
						case "реквизитыгп":
							this._GPPersonData = values[ column ];
							break;
					}
		}


		/// <summary>
		/// Запрос получения идентификаторов связанных движений на складах
		/// </summary>
		private string GetLinkedMRISIdsRequest = @"
IF object_id('tempdb..#ДвиженияПоУчасткам') IS NOT NULL DROP TABLE #ДвиженияПоУчасткам

CREATE TABLE #ДвиженияПоУчасткам (
	КодДвиженияНаСкладе int,
	НомерДокумента nvarchar(50),
	КодДокумента int
)

-- Добавление движений, связанных с отправками
INSERT #ДвиженияПоУчасткам( КодДвиженияНаСкладе, НомерДокумента )
SELECT
	vwДвиженияНаСкладах.КодДвиженияНаСкладе,
	vwОтправкаВагоновУчастки.НомерДокумента
FROM vwДвиженияНаСкладах
	INNER JOIN vwОтправкаВагоновУчастки ON vwОтправкаВагоновУчастки.КодОтправкиВагона = vwДвиженияНаСкладах.КодОтправкиВагона
WHERE vwДвиженияНаСкладах.КодОтправкиВагона IS NOT NULL AND vwДвиженияНаСкладах.КодДокумента = @docId

UPDATE #ДвиженияПоУчасткам SET КодДокумента = vwДокументы.КодДокумента
FROM #ДвиженияПоУчасткам
	INNER JOIN vwДокументы (nolock) ON КодТипаДокумента = 2144 AND vwДокументы.НомерДокумента = #ДвиженияПоУчасткам.НомерДокумента

-- Убираем неподходящие движения
DELETE FROM #ДвиженияПоУчасткам
WHERE ( #ДвиженияПоУчасткам.КодДокумента IS NOT NULL AND NOT EXISTS (
		SELECT * FROM vwДокументыДанные
		WHERE vwДокументыДанные.КодДокумента = #ДвиженияПоУчасткам.КодДокумента
			{0} )
	)

-- Движения, не связанные с отправками
INSERT #ДвиженияПоУчасткам( КодДвиженияНаСкладе )
SELECT КодДвиженияНаСкладе FROM vwДвиженияНаСкладах
WHERE КодОтправкиВагона IS NULL AND КодДокумента = @docId

SELECT DISTINCT КодДвиженияНаСкладе FROM #ДвиженияПоУчасткам

IF object_id('tempdb..#ДвиженияПоУчасткам') IS NOT NULL DROP TABLE #ДвиженияПоУчасткам";


		/// <summary>
		/// Получение идентификаторов движений на складах документа, связанных с отправками по переданным ГО/ГП и транспортным узлам,
		/// либо не связанных с отправками
		/// </summary>
		/// <param name="goPersonId">Id грузоотправителя</param>
		/// <param name="gpPersonId">Id грузополучателя</param>
		/// <param name="goWesselId">Id станции отправления</param>
		/// <param name="gpWesselId">Id станции назначения</param>
		/// <returns>коллекция Id движений на складах</returns>
		public StringCollection GetLinkedMRISIds( string goPersonId, string gpPersonId, string goWesselId, string gpWesselId )
		{
			string sSqlWhere = "";
			if( goPersonId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодЛица3 = @goPerson ";
			if( gpPersonId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодЛица4 = @gpPerson ";
			if( goWesselId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодТУзла1 = @goWessel ";
			if( gpWesselId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодТУзла2 = @gpWessel ";

			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand( String.Format( GetLinkedMRISIdsRequest, sSqlWhere ) );
			cmd.Parameters.Add( "@docId", this._ID );
			cmd.Parameters.Add( "@goPerson", goPersonId );
			cmd.Parameters.Add( "@gpPerson", gpPersonId );
			cmd.Parameters.Add( "@goWessel", goWesselId );
			cmd.Parameters.Add( "@gpWessel", gpWesselId );
			Env.Docs.Find( cmd, dt );

			StringCollection MRISs = new StringCollection();
			foreach( DataRow row in dt.Rows )
				MRISs.Add( row["коддвижениянаскладе"].ToString() );

			return MRISs;
		}


		/// <summary>
		/// Запрос на проверку соответствия отправок ГО/ГП и тр. узлам
		/// </summary>
		private string CheckDeliveryByPersonsRequest = @"
IF object_id('tempdb..#Накладные') IS NOT NULL DROP TABLE #Накладные

CREATE TABLE #Накладные ( НомерДокумента nvarchar(50), КодДокумента int )

-- Добавление номеров накладных, связанных с отправками
INSERT #Накладные( НомерДокумента )
SELECT НомерДокумента FROM vwОтправкаВагоновУчастки
WHERE КодОтправкиВагона = @deliveryId

UPDATE #Накладные SET КодДокумента = vwДокументы.КодДокумента
FROM #Накладные
	INNER JOIN vwДокументы (nolock) ON КодТипаДокумента = 2144 AND vwДокументы.НомерДокумента = #Накладные.НомерДокумента

SELECT CASE WHEN EXISTS (
	SELECT * FROM vwДокументыДанные
		INNER JOIN #Накладные ON #Накладные.КодДокумента = vwДокументыДанные.КодДокумента
	WHERE 1=1 {0}
) THEN 1 ELSE 0 END

IF object_id('tempdb..#Накладные') IS NOT NULL DROP TABLE #Накладные";


		/// <summary>
		/// Проверка соответствия отправки переданным ГО/ГП и тр. узлам
		/// </summary>
		/// <param name="deliveryId">Id отправки</param>
		/// <param name="goPersonId">Id грузоотправителя</param>
		/// <param name="gpPersonId">Id грузополучателя</param>
		/// <param name="goWesselId">Id станции отправления</param>
		/// <param name="gpWesselId">Id станции назначения</param>
		/// <returns>true - правильные лица; false - лица не соответствуют</returns>
		public bool CheckDeliveryByPersons( string deliveryId, string goPersonId, string gpPersonId, string goWesselId, string gpWesselId )
		{
			string sSqlWhere = "";
			if( goPersonId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодЛица3 = @goPerson ";
			if( gpPersonId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодЛица4 = @gpPerson ";
			if( goWesselId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодТУзла1 = @goWessel ";
			if( gpWesselId.Length > 0 ) sSqlWhere += "AND vwДокументыДанные.КодТУзла2 = @gpWessel ";

			DataTable dt = new DataTable();
			SqlCommand cmd = new SqlCommand( String.Format( CheckDeliveryByPersonsRequest, sSqlWhere ) );
			cmd.Parameters.Add( "@deliveryId", deliveryId );
			cmd.Parameters.Add( "@goPerson", goPersonId );
			cmd.Parameters.Add( "@gpPerson", gpPersonId );
			cmd.Parameters.Add( "@goWessel", goWesselId );
			cmd.Parameters.Add( "@gpWessel", gpWesselId );
			Env.Docs.Find( cmd, dt );

			if( dt.Rows.Count == 1 )
				return dt.Rows[ 0 ][ 0 ].ToString() == "1";
			else
				return false;
		}

		#endregion

		public Nakladnaya( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._TTN;
		}

	}
}