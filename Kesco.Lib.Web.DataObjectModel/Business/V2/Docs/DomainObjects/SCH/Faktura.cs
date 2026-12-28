using System;
using System.Collections.Specialized;
using System.Data;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH
{
	public class Faktura: Doc
	{
		public Kesco.Lib.Web.DocTypes.Field   DateProvodkiField			{get{return new Kesco.Lib.Web.DocTypes.Field("96");}}  //Дата проводки
		public string _DateProvodki	{get{return GetPropData(DateProvodkiField);}		set{SetProp(DateProvodkiField,value);}}
		public DateTime DateProvodki	{get{ return _DateProvodki.Length==0?DateTime.Today:  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateProvodki);}}


		public Kesco.Lib.Web.DocTypes.Field   OsnovanieField			{get{return new Kesco.Lib.Web.DocTypes.Field("791");}}  // Основание
		public string _Osnovanie
		{
			get { return _GetBaseDoc(OsnovanieField._ID); }
			set
			{
				RemoveAllBaseDocs(OsnovanieField._ID);
				if(value.Length>0) AddBaseDoc(value,OsnovanieField._ID);
			}
		}

		public V2.Docs.Doc	Osnovanie	 {get{ return _Osnovanie.Length==0?null:new V2.Docs.Doc(_Osnovanie);}}


		#region Корректировки

		/// <summary>
		/// Поле документа "Документ корректирующий"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   CorrectingFlagField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1748" ); }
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
		public Kesco.Lib.Web.DocTypes.Field   CorrectingDocField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1746"); }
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
		public V2.Docs.SCH.Faktura CorrectingDoc
		{
			get { return _CorrectingDoc.Length == 0 ? null : new V2.Docs.SCH.Faktura(_CorrectingDoc); }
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

		#region Реальный поставщик

		/// <summary>Поле документа "Реальный поставщик"</summary>
		public Kesco.Lib.Web.DocTypes.Field   SupplierField
		{
			get{return new Kesco.Lib.Web.DocTypes.Field("1777");}
		}
		/// <summary>Код реального поставщика</summary>
		public string _Supplier
		{
			get{return GetPropData(SupplierField);}
			set{SetProp(SupplierField,value);}
		}
		/// <summary>Реальный поставщик</summary>
		public V2.Person Supplier
		{
			get{ return _Supplier.Length==0?null:new V2.Person(_Supplier);}
		}

		/// <summary>Поле документа "Название поставщика"</summary>
		public Kesco.Lib.Web.DocTypes.Field   SupplierNameField
		{
			get{return new Kesco.Lib.Web.DocTypes.Field("1778");}
		}
		/// <summary>Название поставщика</summary>
		public string _SupplierName
		{
			get{return GetPropData(SupplierNameField);}
			set{SetProp(SupplierNameField,value);}
		}

		/// <summary>Поле документа "ИНН поставщика"</summary>
		public Kesco.Lib.Web.DocTypes.Field   SupplierINNField
		{
			get{return new Kesco.Lib.Web.DocTypes.Field("1779");}
		}
		/// <summary>ИНН поставщика</summary>
		public string _SupplierINN
		{
			get{return GetPropData(SupplierINNField);}
			set{SetProp(SupplierINNField,value);}
		}

		/// <summary>Поле документа "КПП поставщика"</summary>
		public Kesco.Lib.Web.DocTypes.Field   SupplierKPPField
		{
			get{return new Kesco.Lib.Web.DocTypes.Field("1780");}
		}
		/// <summary>КПП поставщика</summary>
		public string _SupplierKPP
		{
			get{return GetPropData(SupplierKPPField);}
			set{SetProp(SupplierKPPField,value);}
		}

		/// <summary>Поле документа "Адрес поставщика"</summary>
		public Kesco.Lib.Web.DocTypes.Field   SupplierAddressField
		{
			get{return new Kesco.Lib.Web.DocTypes.Field("1781");}
		}
		/// <summary>Адрес поставщика</summary>
		public string _SupplierAddress
		{
			get{return GetPropData(SupplierAddressField);}
			set{SetProp(SupplierAddressField,value);}
		}

		#endregion

		#region Продавец
		public Kesco.Lib.Web.DocTypes.Field   ProdavetsField			{get{return new Kesco.Lib.Web.DocTypes.Field("75");}}  //Продавец
		public string _Prodavets	{get{return GetPropData(ProdavetsField);}		set{SetProp(ProdavetsField,value);}}
		public V2.Person Prodavets	{get{ return _Prodavets.Length==0?null:new V2.Person(_Prodavets);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsNameField			{get{return new Kesco.Lib.Web.DocTypes.Field("77");}}  //Продавец
		public string _ProdavetsName	{get{return GetPropData(ProdavetsNameField);}		set{SetProp(ProdavetsNameField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsINNField			{get{return new Kesco.Lib.Web.DocTypes.Field("79");}}  //Продавец
		public string _ProdavetsINN	{get{return GetPropData(ProdavetsINNField);}		set{SetProp(ProdavetsINNField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsKPPField			{get{return new Kesco.Lib.Web.DocTypes.Field("82");}}  //Продавец
		public string _ProdavetsKPP	{get{return GetPropData(ProdavetsKPPField);}		set{SetProp(ProdavetsKPPField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsAddressField			{get{return new Kesco.Lib.Web.DocTypes.Field("86");}}  //Продавец
		public string _ProdavetsAddress	{get{return GetPropData(ProdavetsAddressField);}		set{SetProp(ProdavetsAddressField,value);}}

		#endregion

		#region Покупатель
		public Kesco.Lib.Web.DocTypes.Field   PokupatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("88");}}  //Покупатель
		public string _Pokupatel	{get{return GetPropData(PokupatelField);}		set{SetProp(PokupatelField,value);}}
		public V2.Person Pokupatel	{get{ return _Pokupatel.Length==0?null:new V2.Person(_Pokupatel);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelNameField			{get{return new Kesco.Lib.Web.DocTypes.Field("89");}}  //Покупатель
		public string _PokupatelName	{get{return GetPropData(PokupatelNameField);}		set{SetProp(PokupatelNameField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelINNField			{get{return new Kesco.Lib.Web.DocTypes.Field("90");}}  //Покупатель
		public string _PokupatelINN	{get{return GetPropData(PokupatelINNField);}		set{SetProp(PokupatelINNField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelKPPField			{get{return new Kesco.Lib.Web.DocTypes.Field("91");}}  //Покупатель
		public string _PokupatelKPP	{get{return GetPropData(PokupatelKPPField);}		set{SetProp(PokupatelKPPField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelAddressField			{get{return new Kesco.Lib.Web.DocTypes.Field("92");}}  //Покупатель
		public string _PokupatelAddress	{get{return GetPropData(PokupatelAddressField);}		set{SetProp(PokupatelAddressField,value);}}
		#endregion

		#region Грузоотправитель
		public Kesco.Lib.Web.DocTypes.Field   GOPersonField			{get{return new Kesco.Lib.Web.DocTypes.Field("770");}}  //Продавец
		public string _GOPerson	{get{return GetPropData(GOPersonField);}		set{SetProp(GOPersonField,value);}}
		public V2.Person GOPerson	{get{ return _GOPerson.Length==0?null:new V2.Person(_GOPerson);}}

		public Kesco.Lib.Web.DocTypes.Field   GOPersonDataField			{get{return new Kesco.Lib.Web.DocTypes.Field("772");}}  //Продавец
		public string _GOPersonData	{get{return GetPropData(GOPersonDataField);}		set{SetProp(GOPersonDataField,value);}}

		#endregion

		#region Грузополучатель
		public Kesco.Lib.Web.DocTypes.Field   GPPersonField			{get{return new Kesco.Lib.Web.DocTypes.Field("769");}}  //Продавец
		public string _GPPerson	{get{return GetPropData(GPPersonField);}		set{SetProp(GPPersonField,value);}}
		public V2.Person GPPerson	{get{ return _GPPerson.Length==0?null:new V2.Person(_GPPerson);}}

		public Kesco.Lib.Web.DocTypes.Field   GPPersonDataField			{get{return new Kesco.Lib.Web.DocTypes.Field("771");}}  //Продавец
		public string _GPPersonData	{get{return GetPropData(GPPersonDataField);}		set{SetProp(GPPersonDataField,value);}}


		#endregion

		#region Договора
		public Kesco.Lib.Web.DocTypes.Field   DogovorField			{get{return new Kesco.Lib.Web.DocTypes.Field("442");}}  // Договор
		public string _Dogovor					{get{return _GetBaseDoc(DogovorField._ID);}		set	{_SetBaseDocs(DogovorField._ID,value);}}

		public V2.Docs.Dogovora.Dogovor	Dogovor	 {get{ return _Dogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Dogovor);}}


		public Kesco.Lib.Web.DocTypes.Field   DogovorTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("210");}}  // Договор
		public string _DogovorText	{get{return GetPropData(DogovorTextField);}		set{SetProp(DogovorTextField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PrilozhenieField {get{return new Kesco.Lib.Web.DocTypes.Field("94");}}  // Приложение
		public string _Prilozhenie
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(PrilozhenieField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(PrilozhenieField._ID);
				if(value.Length>0) AddBaseDoc(value,PrilozhenieField._ID);
			}
		}
		public V2.Docs.Dogovora.Prilozhenie 	Prilozhenie	 {get{ return _Prilozhenie.Length==0?null:new V2.Docs.Dogovora.Prilozhenie(_Prilozhenie);}}


		/// <summary>
		/// Поле документа "Коносамент"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   BillOfLadingField { get { return new Kesco.Lib.Web.DocTypes.Field( "1706" ); } }
		/// <summary>
		/// Id документа "Коносамент"
		/// </summary>
		public string _BillOfLading { get { return _GetBaseDocs( BillOfLadingField._ID ); }	set{_SetBaseDocs( BillOfLadingField._ID, value ); } }
		/// <summary>
		/// Коносамент
		/// </summary>
		public V2.Docs.Doc BillOfLading { get { return _BillOfLading.Length == 0 ? null : new V2.Docs.Doc( _BillOfLading ); } }

		#endregion

		public Kesco.Lib.Web.DocTypes.Field   PlatezhkiField	{get{return new Kesco.Lib.Web.DocTypes.Field("104");}}
		public string _Platezhki	{get{return _GetBaseDocs(PlatezhkiField._ID);}	set{_SetBaseDocs(PlatezhkiField._ID,value);}}
		public Doc[]	Platezhki
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Platezhki);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}


		public Kesco.Lib.Web.DocTypes.Field   SchetField	{get{return new Kesco.Lib.Web.DocTypes.Field("773");}}
		public string _Schets	{get{return _GetBaseDocs(SchetField._ID);}	set{_SetBaseDocs(SchetField._ID,value);}}
		public Doc[]	Schets
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Schets);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		#region Валюта
		public Kesco.Lib.Web.DocTypes.Field   CurrencyField			{get{return new Kesco.Lib.Web.DocTypes.Field("102");}}  //Валюта
		public string _Currency	{get{return GetPropData(CurrencyField);}		set{SetProp(CurrencyField,value);}}
		public override Resources.Currency Currency {get{return _Currency.Length==0?null:new Resources.Currency(_Currency);}}
		#endregion

		#region Подписи

		public Kesco.Lib.Web.DocTypes.Field   RukovoditelTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("415");}}  //Руководитель
		public string _RukovoditelText	{get{return GetPropData(RukovoditelTextField);}		set{SetProp(RukovoditelTextField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   BuhgalterTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("416");}}  //Бухгалтер
		public string _BuhgalterText	{get{return GetPropData(BuhgalterTextField);}		set{SetProp(BuhgalterTextField,value);}}
		#endregion

		#region Примечание
		public Kesco.Lib.Web.DocTypes.Field   PrimechanieField			{get{return new Kesco.Lib.Web.DocTypes.Field("103");}}  //Примечание
		public string _Primechanie	{get{return GetPropData(PrimechanieField);}		set{SetProp(PrimechanieField,value);}}
		#endregion

		/// <summary>
		/// Курс
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   KursField			{get{return new Kesco.Lib.Web.DocTypes.Field("1066");}}
		public string _Kurs	{get{return GetPropData(KursField);}		set{SetProp(KursField,value);}}
		//public Kesco.Lib.Web.DocTypes.Field   ScaleField			{get{return new Kesco.Lib.Web.DocTypes.Field("1067");}}  //кратность
		//public string _Scale {get{return GetPropData(ScaleField);}		set{SetProp(ScaleField,value);}}
		/// <summary>
		/// описание формулы
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   FormulaDescrField			{get{return new Kesco.Lib.Web.DocTypes.Field("1065");}}
		public string _FormulaDescr {get{return GetPropData(FormulaDescrField);}		set{SetProp(FormulaDescrField,value);}}

		public decimal VsegoAll
		{
			get
			{
				decimal all=0;
				return all;
			}
		}
		public decimal SummaNDSAll
		{
			get
			{
				decimal all=0;
				return all;
			}
		}

		public decimal SummaOutNDSAll
		{
			get
			{
				decimal all=0;
				return all;
			}
		}


		public DataTable GetFacturaPril()
		{
			DataTable dt = new DataTable();

			if(!this.New && !this.DataUnavailable)
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(string.Format(@"
DECLARE @fId int, @osnId int, @GO nvarchar(300), @GP nvarchar(300),@id int

SET @id = {0}
SET @fId = 791

SET @osnId=ISNULL((SELECT КодДокументаОснования FROM vwСвязиДокументов (nolock) WHERE КодДокументаВытекающего=@id AND КодПоляДокумента=@fId),0)

SELECT @GO=Text300_8, @GP=Text300_7 FROM vwДокументыДанные (nolock) WHERE КодДокумента=@id


SELECT Z.*, U.ЕдиницаРус Единица, @GO Грузоотправитель, @GP Грузополучатель
FROM (  SELECT КодОтправкиВагона, ДатаОтправления ДатаОтгрузки, НомерДокумента Накладная, НомерВагона Вагон, Количество, КодЕдиницыИзмерения

		FROM vwОтправкаВагоновУчастки X
		WHERE КодУчасткаОтправкиВагона IN(SELECT КодУчасткаОтправкиВагона FROM vwОказанныеУслуги (nolock) WHERE КодДокумента=@osnId)

		UNION
		SELECT КодОтправкиВагона, ДатаОтправления, НомерДокумента, НомерВагона, Количество, КодЕдиницыИзмерения
		FROM vwОтправкаВагоновУчастки X
		WHERE EXISTS(   SELECT 1
						FROM vwОтправкаВагоновУчастки Y
						WHERE Y.КодОтправкиВагона IN (SELECT КодОтправкиВагона FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента=@osnId)

						GROUP BY Y.КодОтправкиВагона
						HAVING X.КодОтправкиВагона=Y.КодОтправкиВагона AND X.ДатаОтправления=MAX(Y.ДатаОтправления))) Z
		INNER JOIN Справочники.dbo.ЕдиницыИзмерения U ON U.КодЕдиницыИзмерения=Z.КодЕдиницыИзмерения
ORDER BY Z.ДатаОтгрузки, Z.Накладная, Z.Вагон",this._ID),dt);
			}

			return dt;
		}


		public Faktura( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._SchetFaktura;
		}
	}
}
