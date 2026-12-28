using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	public class OTG:Doc
	{
		//Организация
		public Kesco.Lib.Web.DocTypes.Field   FirmField  {get{return new Kesco.Lib.Web.DocTypes.Field("738");}}
		public string _Firm
		{
			get { return GetPropData(FirmField); }
			set { SetProp(FirmField,value); }
		}
		public Person Firm
		{
			get { return _Firm.Length==0?null:new V2.Person(_Firm); }
		}

		//Резерв ДО
		public Kesco.Lib.Web.DocTypes.Field   ReserveDateField  {get{return new Kesco.Lib.Web.DocTypes.Field("727");}}
		public string _ReserveDate
		{
			get { return GetPropData(ReserveDateField); }
			set { SetProp(ReserveDateField,value); }
		}
		public DateTime ReserveDate {get{return _ReserveDate.Length==0?DateTime.MinValue: Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_ReserveDate);}}

		//Место хранения отправителя
		public Kesco.Lib.Web.DocTypes.Field   SenderPlaceField  {get{return new Kesco.Lib.Web.DocTypes.Field("728");}}
		public string _SenderPlace{get{return GetPropData(SenderPlaceField);}	set{SetProp(SenderPlaceField,value);}}
		public V2.Persons.Place SenderPlace{get{return _SenderPlace.Length==0?null: new V2.Persons.Place(_SenderPlace);}}

		//Склад получателя
		public Kesco.Lib.Web.DocTypes.Field   RecipientSkladField  {get{return new Kesco.Lib.Web.DocTypes.Field("730");}}
		public string _RecipientSklad{get{return GetPropData(RecipientSkladField);}	set{SetProp(RecipientSkladField,value);}}
		public V2.Persons.Sklad2 RecipientSklad {get{return _RecipientSklad.Length==0?null:new V2.Persons.Sklad2(_RecipientSklad);}}

		//Ресурс
		public Kesco.Lib.Web.DocTypes.Field   ResourceField  {get{return new Kesco.Lib.Web.DocTypes.Field("731");}}
		public string _Resource{get{return GetPropData(ResourceField);}	set{SetProp(ResourceField,value);}}
		public V2.Resources.Resource Resource {get{return _Resource.Length==0?null:new V2.Resources.Resource(_Resource);}}

		//Количество
		public Kesco.Lib.Web.DocTypes.Field   AmountField  {get{return new Kesco.Lib.Web.DocTypes.Field("732");}}
		public string _Amount{get{return GetPropData(AmountField);}	set{SetProp(AmountField,value);}}
		public double Amount {get{return _Amount.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Amount);}}

		//Единица измерения
		public Kesco.Lib.Web.DocTypes.Field   UnitField  {get{return new Kesco.Lib.Web.DocTypes.Field("733");}}
		//public string _Unit{get{return GetPropData(UnitField);}	set{SetProp(UnitField,value);}} Определена в базовом классе
		public V2.Resources.Unit Unit {get{return _Unit.Length==0?null:new V2.Resources.Unit(_Unit);}}

		//Валюта
		public Kesco.Lib.Web.DocTypes.Field   CurrencyField  {get{return new Kesco.Lib.Web.DocTypes.Field("734");}}
		public string _Currency{get{return GetPropData(CurrencyField);}	set{SetProp(CurrencyField,value);}}
		public override V2.Resources.Currency Currency {get{return _Currency.Length==0?null:new V2.Resources.Currency(_Currency);}}

		//Цена транспорт
		public Kesco.Lib.Web.DocTypes.Field   TransportPriceField  {get{return new Kesco.Lib.Web.DocTypes.Field("735");}}
		public string _TransportPrice{get{return GetPropData(TransportPriceField);}	set{SetProp(TransportPriceField,value);}}
		public decimal TransportPrice {get{return _TransportPrice.Length==0?0:decimal.Parse(_TransportPrice);}}

		//Цена транспорт
		public Kesco.Lib.Web.DocTypes.Field   TransportIncludedField   {get{return new Kesco.Lib.Web.DocTypes.Field("1114");}}
		public string _TransportIncluded {get{return GetPropData(TransportIncludedField);}	set{SetProp(TransportIncludedField,value);}}
		public bool TransportIncluded {get{return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_TransportIncluded);}}


		//Ставка НДС
		public Kesco.Lib.Web.DocTypes.Field   RateVATField  {get{return new Kesco.Lib.Web.DocTypes.Field("736");}}
		//public string _RateVAT{get{return GetPropData(RateVATField);}	set{SetProp(RateVATField,value);}} Определена в базовом классе
		public V2.StavkaNds RateVAT {get{return _RateVAT.Length==0?null:new V2.StavkaNds(_RateVAT);}}

//		//Позиция заявки на покупку
//		теперь в классе doc
		public Kesco.Lib.Web.DocTypes.Field   PosZvkBuyField  {get{return new Kesco.Lib.Web.DocTypes.Field("737");}}
//		public string _PosZvkBuy{get{return GetPropData(PosZvkBuyField);}	set{SetProp(PosZvkBuyField,value);}}
//		public V2.Docs.ZVK.ZVKBuy.Position ClaimPosition {get{return _PosZvkBuy.Length==0?null:new V2.Docs.ZVK.ZVKBuy.Position(_PosZvkBuy);}}


		//Покупатель
		public Kesco.Lib.Web.DocTypes.Field   BuyerField   {get{return new Kesco.Lib.Web.DocTypes.Field("739");}}
		public string _Buyer {get{return GetPropData(BuyerField);}	set{SetProp(BuyerField,value);}}
		public Person Buyer {get{return _Buyer.Length==0?null:new Person(_Buyer);}}

		//Договор поставки
		public Kesco.Lib.Web.DocTypes.Field   SupplyAgreementField   {get{return new Kesco.Lib.Web.DocTypes.Field("740");}}
		public string _SupplyAgreement
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(SupplyAgreementField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				_SetBaseDocs(SupplyAgreementField._ID,value); // присваеваем пустую строку или единственное значение
			}
		}

		public V2.Docs.Dogovora.Dogovor SupplyAgreement {get{return _SupplyAgreement.Length==0?null:new V2.Docs.Dogovora.Dogovor(_SupplyAgreement);}}

		//Приложение к договору поставки
		public Kesco.Lib.Web.DocTypes.Field   AgreementAppendixField   {get{return new Kesco.Lib.Web.DocTypes.Field("741");}}
		public string _AgreementAppendix
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(AgreementAppendixField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				_SetBaseDocs(AgreementAppendixField._ID,value); // присваеваем пустую строку или единственное значение
			}
		}
		public V2.Docs.Dogovora.Dogovor AgreementAppendix {get{return _AgreementAppendix.Length==0?null:new V2.Docs.Dogovora.Dogovor(_AgreementAppendix);}}

//		public string _AgreementAppendix	{get{return _GetBaseDocs(AgreementAppendixField._ID);}	set{_SetBaseDocs(AgreementAppendixField._ID,value);}}
//		public Doc[] AgreementAppendix
//		{
//			get
//			{
//				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_AgreementAppendix);
//				Doc[] arr = new Doc[col.Count];
//				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
//				return arr;
//			}
//		}


//		//Базис поставки
		public Kesco.Lib.Web.DocTypes.Field   BazisPostavkiField   {get{return new Kesco.Lib.Web.DocTypes.Field("742");}}
		public new string _BazisPostavki {get{return GetPropData(BazisPostavkiField);}	set{SetProp(BazisPostavkiField,value);}}
//		public V2.BazisPostavki BazisPostavki {get{return _BazisPostavki.Length==0?null:new V2.BazisPostavki(_BazisPostavki);}}

		//Грузополучатель
		public Kesco.Lib.Web.DocTypes.Field   GPPersonField   {get{return new Kesco.Lib.Web.DocTypes.Field("743");}}
		public string _GPPerson {get{return GetPropData(GPPersonField);}	set{SetProp(GPPersonField,value);}}
		public Person GPPerson{get{return _GPPerson.Length==0?null:new Person(_GPPerson);}}

		//Пункт назначения
		public Kesco.Lib.Web.DocTypes.Field   GPPersonWeselField   {get{return new Kesco.Lib.Web.DocTypes.Field("744");}}
		public string _GPPersonWesel {get{return GetPropData(GPPersonWeselField);}	set{SetProp(GPPersonWeselField,value);}}
		public V2.TRWesel GPPersonWesel {get{return _GPPersonWesel.Length==0?null:new V2.TRWesel(_GPPersonWesel);}}

		//Особые отметки
		public Kesco.Lib.Web.DocTypes.Field   SpecialNotesField   {get{return new Kesco.Lib.Web.DocTypes.Field("745");}}
		public string _SpecialNotes {get{return GetPropData(SpecialNotesField);}	set{SetProp(SpecialNotesField,value);}}

		//ГП Адрес
		public Kesco.Lib.Web.DocTypes.Field   GPPersonDataField   {get{return new Kesco.Lib.Web.DocTypes.Field("781");}}
		public string _GPPersonData {get{return GetPropData(GPPersonDataField);}	set{SetProp(GPPersonDataField,value);}}

		//Цена ресурса
		public Kesco.Lib.Web.DocTypes.Field   ResourcePriceField   {get{return new Kesco.Lib.Web.DocTypes.Field("746");}}
		public string _ResourcePrice {get{return GetPropData(ResourcePriceField);}	set{SetProp(ResourcePriceField,value);}}

		//Отгрузка по предоплате
		public Kesco.Lib.Web.DocTypes.Field   OtgruzkaPoPredoplateField   {get{return new Kesco.Lib.Web.DocTypes.Field("1115");}}
		public string _OtgruzkaPoPredoplate {get{return GetPropData(OtgruzkaPoPredoplateField);}	set{SetProp(OtgruzkaPoPredoplateField,value);}}
		public bool OtgruzkaPoPredoplate {get{return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_OtgruzkaPoPredoplate);}set{_OtgruzkaPoPredoplate= Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str(value);}}

//		//Документы подтверждающие оплату
//		public Kesco.Lib.Web.DocTypes.Field   PaymentDocumentsField   {get{return new Kesco.Lib.Web.DocTypes.Field("747");}}
//		public string _PaymentDocuments	{get{return _GetBaseDocs(PaymentDocumentsField._ID);}	set{_SetBaseDocs(PaymentDocumentsField._ID,value);}}
//		public Doc[] PaymentDocuments
//		{
//			get
//			{
//				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PaymentDocuments);
//				Doc[] arr = new Doc[col.Count];
//				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
//				return arr;
//			}
//		}


		public void FillFromDoc(string idDoc)
		{
			if(idDoc==null || !System.Text.RegularExpressions.Regex.IsMatch(idDoc,"^\\d+$"))
				return;

			V2.Docs.Doc d=new Doc(idDoc);
			if(d.Unavailable || d.DataUnavailable)
				return;


			switch (d._Type)
			{
				//Служебка на отгрузку
				case Kesco.Lib.Web.DocTypes.DocType._SZ_OTG:
				V2.Docs.SZ.OTG doc = new V2.Docs.SZ.OTG(idDoc);
				this._Description=doc._Description;
				this._Firm=doc._Firm;
				this._ReserveDate=doc._ReserveDate;
				this._SenderPlace=doc._SenderPlace;
				this._RecipientSklad=doc._RecipientSklad;
				this._Resource=doc._Resource;
				this._Amount=doc._Amount;
				this._Unit=doc._Unit;
				this._Currency=doc._Currency;
				this._TransportPrice=doc._TransportPrice;
				this._RateVAT=doc._RateVAT;
				this._PosZvkBuy=doc._PosZvkBuy;
				this._Buyer=doc._Buyer;
				this._SupplyAgreement=doc._SupplyAgreement;
				this._AgreementAppendix=doc._AgreementAppendix;
				this._BazisPostavki=doc._BazisPostavki;
				this._GPPerson=doc._GPPerson;
				this._GPPersonWesel=doc._GPPersonWesel;
				this._SpecialNotes=doc._SpecialNotes;
				this._GPPersonData=doc._GPPersonData;
				this._ResourcePrice=doc._ResourcePrice;
//				this._Positions=doc._Positions;
				break;

				//Заявка на покупку
				case Kesco.Lib.Web.DocTypes.DocType._ZVKBuy:
				V2.Docs.ZVK.ZVKBuy docZVK=new V2.Docs.ZVK.ZVKBuy(idDoc);
				this._Firm=docZVK._Prodavets;
				this._Buyer=docZVK._Pokupatel;

				this._SupplyAgreement=docZVK._Dogovor;
				this._AgreementAppendix=docZVK._Prilozhenie;
				this._BazisPostavki=docZVK._BazisPostavki;
				if(docZVK.Positions.Length==1)
				{
					this._PosZvkBuy=docZVK.Positions[0]._ID;
					this._Resource=this.PosZvkBuy._Resource;
					this._Unit=this.PosZvkBuy._Unit;
					this._ResourcePrice=this.PosZvkBuy._Cost;
					this._Amount=this.PosZvkBuy._Kolichestvo;
					this._Currency=this.PosZvkBuy._Currency;
					this._GPPersonWesel=this.PosZvkBuy._GPTRWesel;
					this._GPPerson=this.PosZvkBuy._GPPerson;

					if(this.PosZvkBuy._GPAddress.Length>0)
						this._GPPersonData=this.PosZvkBuy.GPAddress._Name;
					else if(this._GPPerson.Length>0)
					{
						V2.Person.Card crd=this.GPPerson.GetCard(docZVK._Date);
						this._GPPersonData=crd._Address;
					}

					this._SpecialNotes=this.PosZvkBuy._Notes;
				}
				break;
			}
		}


		public override bool ExistsLinkedDocs(string docType)
		{
			string SQL="if exists({0}) select 1 else select 0";

			switch(docType)
			{
				case Kesco.Lib.Web.DocTypes.DocType._ZVKShipment:
					SQL=String.Format(SQL,"SELECT * FROM vwПозицииЗаявокНаОтгрузку WHERE КодСлужебкиНаОтгрузку=@КодСлужебкиНаОтгрузку");
				break;

				case Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata:
					SQL=String.Format(SQL,"SELECT * FROM vwПозицииСчетовНаПредоплату WHERE КодСлужебкиНаОтгрузку=@КодСлужебкиНаОтгрузку");
				break;

				default:
					return base.ExistsLinkedDocs(docType);
			}

			bool rez=false;
			SqlConnection conn=new SqlConnection();
			SqlCommand cm=new SqlCommand(SQL,conn);
			cm.Parameters.Add("@КодСлужебкиНаОтгрузку",this.ID);
			try
			{
				conn.ConnectionString=Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString;
				cm.Connection=conn;
				conn.Open();
				object x=cm.ExecuteScalar();
				if(x!=null)
					rez=x.ToString().Equals("1");
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				conn.Close();
				conn.Dispose();
			}
			return rez;
		}

		public override V2.Docs.Doc[] GetLinkedDocs(string docType)
		{
			V2.Docs.Doc []rez=null;
			string SQL="";

			switch(docType)
			{
				case Kesco.Lib.Web.DocTypes.DocType._ZVKShipment:
					SQL="SELECT DISTINCT КодДокумента КодДокумента FROM vwПозицииЗаявокНаОтгрузку WHERE КодСлужебкиНаОтгрузку=@КодСлужебкиНаОтгрузку";
				break;

				case Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata:
					SQL="SELECT DISTINCT КодДокумента FROM vwПозицииСчетовНаПредоплату WHERE КодСлужебкиНаОтгрузку=@КодСлужебкиНаОтгрузку";
				break;

				default:
					return base.GetLinkedDocs(docType);
			}

			DataTable dt=new DataTable("dt");
			SqlCommand cmd = new SqlCommand( SQL );
			cmd.Parameters.Add("@КодСлужебкиНаОтгрузку",this.ID);
			Env.Docs.Find( cmd, dt );

			rez=new V2.Docs.Doc[dt.Rows.Count];
			int i=0;
			foreach(DataRow r in dt.Rows)
			{
				rez[i]=Doc.CreateConcrete(r[0].ToString());
				i++;
			}

			return rez;
		}

		#region Для формы поиска служебных записок на отгрузку

		public DataTable GetSchetaNaPredoplatu()
		{
			string SQL=@"
SELECT
	SUM(sch.Всего) AS Всего,
	res.КодРесурса as КодВалюты,
	val.ЕдиницаРус Валюта
FROM vwПозицииСчетовНаПредоплату sch
	INNER JOIN vwДокументыДанные doc ON doc.КодДокумента=sch.КодДокумента
	INNER JOIN Справочники.dbo.Ресурсы res ON doc.КодРесурса1=res.КодРесурса
	INNER JOIN Справочники.dbo.ЕдиницыИзмерения val ON val.КодЕдиницыИзмерения=res.КодЕдиницыИзмерения
WHERE sch.КодСлужебкиНаОтгрузку = @КодСлужебкиНаОтгрузку
GROUP BY res.КодРесурса,val.ЕдиницаРус";

			DataTable dt=new DataTable("dt");
			SqlCommand cmd = new SqlCommand( SQL );
			cmd.Parameters.Add("@КодСлужебкиНаОтгрузку",this.ID);
			Env.Docs.Find( cmd, dt );

			return dt;
		}


		public DataTable GetZayavlenoKOtgruzke()
		{
			string SQL=@"
SELECT
	SUM(Z.Количество) AS Количество,
	Z.КодРесурса,
	res.РесурсРус as Ресурс,
	Z.КодЕдиницыИзмерения,
	ed.ЕдиницаРус as ЕдиницаИзмерения
FROM vwПозицииЗаявокНаОтгрузку Z
	INNER JOIN Справочники.dbo.Ресурсы res ON Z.КодРесурса=res.КодРесурса
	INNER JOIN Справочники.dbo.ЕдиницыИзмерения ed ON Z.КодЕдиницыИзмерения=ed.КодЕдиницыИзмерения
WHERE Z.КодСлужебкиНаОтгрузку=@КодСлужебкиНаОтгрузку
GROUP BY Z.КодРесурса,res.РесурсРус, Z.КодЕдиницыИзмерения,ed.ЕдиницаРус
ORDER BY res.РесурсРус";

			DataTable dt=new DataTable("dt");
			SqlCommand cmd = new SqlCommand( SQL );
			cmd.Parameters.Add("@КодСлужебкиНаОтгрузку",this.ID);
			Env.Docs.Find( cmd, dt );

			return dt;
		}

		#endregion

		#region Движения по складам
//		public string _Positions {get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));}set{SetProp("positions",value);}}
//
//		public Position[] Positions
//		{
//			get
//			{
//				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
//				Position[] arr = new Position[col.Count];
//				for(int i=0;i<col.Count;i++) arr[i] = new Position(col[i]);
//				return arr;
//			}
//		}
//
//		public void LoadPositions()
//		{
//			DataTable dt = new DataTable();
//			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM НаборыПланируемые WHERE КодДокумента="+_ID,dt);
//
//			Position pos;
//			StringCollection col=new StringCollection();
//
//			for(int i=0;i<dt.Rows.Count;i++)
//			{
//				pos=new Position(dt.Rows[i]["КодНабораПланируемого"].ToString());
//				pos.Populate(dt.Rows[i],Position.DefaultMapping);
//				col.Add(pos._ID);
//
//			}
//
//			props["positions"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
//
//		}
//
//
//		protected override void RenderCmdTextSavePositions(StringWriter w)
//		{
//
//			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
//			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);		 //inserted
//
//			foreach(string _pos in del)
//				if(!ins.Contains(_pos))
//					RenderCmdTextSavePositionDelete(w,_pos);
//			foreach(string _pos in ins)
//				if(del.Contains(_pos)) RenderCmdTextSavePositionUpdate(w,_pos);
//				else RenderCmdTextSavePositionInsert(w,_pos);
//		}
//
//
//		void RenderCmdTextSavePositionInsert(StringWriter w, string _position)
//		{
//
//			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
//
//			w.Write("\nINSERT НаборыПланируемые(");
//			colpos=w.GetStringBuilder().Length;
//			w.Write("\n)VALUES(");
//			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
//			w.Write(")");
//
//			if(n>0)	modifiedCounter+=n;
//			else w.GetStringBuilder().Length=pos;
//
//		}
//		void RenderCmdTextSavePositionUpdate(StringWriter w, string _position)
//		{
//
//
//			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
//
//			w.Write("\nUPDATE НаборыПланируемые SET");
//			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
//			w.Write("\nWHERE КодНабораПланируемого="+_position);
//
//			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
//			else modifiedCounter+=n;
//
//
//		}
//
//		void RenderCmdTextSavePositionInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
//		{
//			Position pos = new Position(_position);
//			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
//
//
//			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");
//
//			if(pos.IsPropModified("sklad"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КодСклада",pos._Sklad);
//			if(pos.IsPropModified("ttr"))	RenderCmdTextParameter(w,ref colpos,ref n,	"ТипТранзакции",pos._TypeTransaction);
//			if(pos.IsPropModified("kol"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",pos._Kolichestvo);
//
//			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
//			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда
//
//			n-=3;
//		}
//		void RenderCmdTextSavePositionDelete(StringWriter w, string _position)
//		{
//			w.Write("\nDELETE НаборыПланируемые WHERE КодНабораПланируемого="+_position);
//			modifiedCounter++;
//		}
//

		#endregion

		#region наборы планируемые
//		public class Position: Kesco.Lib.Web.Entities.Entity
//		{
//			static StringDictionary defaultMapping;
//			public static StringDictionary DefaultMapping{get{return defaultMapping;}}
//
//
//			//Код служебки на отгрузку
//			public string _Doc	{get{return GetProp("iddoc");} set{ SetProp("iddoc",value);}}
//			public OTG Doc {get{return _Doc.Length==0?null:new OTG(_Doc);}}
//
//			//КодСклада
//			public string _Sklad		{get{return GetProp("sklad");}set{ SetProp("sklad",value);}}
//			public V2.Persons.Sklad2 Sklad {get{return _Sklad.Length==0?null:new V2.Persons.Sklad2(_Sklad);}}
//
//			//ТипТранзакции
//			public string _TypeTransaction		{get{return GetProp("ttr");}set{ SetProp("ttr",value);}}
//			public MRIS.TypeTransaction TypeTransaction {get{return _TypeTransaction.Length==0?null:new MRIS.TypeTransaction(_TypeTransaction);}}
//
//			//количество
//			public string _Kolichestvo	{get{return GetProp("kol");}set{ SetProp("kol",value);}}
//			public double Kolichestvo	{get {return _Kolichestvo.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo);}}
//
//
//			public override void Load()
//			{
//				DataTable dt = new DataTable();
//				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM НаборыПланируемые WHERE КодНабораПланируемого="+_ID,dt);
//				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
//				else props[ strPropUnavailable ] = strValTrue;
//
//			}
//
//
//			static Position()
//			{
//				defaultMapping=new StringDictionary();
//				defaultMapping.Add("КодНабораПланируемого","id");
//				defaultMapping.Add("КодДокумента","iddoc");
//				defaultMapping.Add("КодСклада","sklad");
//				defaultMapping.Add("ТипТранзакции","ttr");
//				defaultMapping.Add("Количество","kol");
//			}
//			public Position(string id):base(id,"PosOTG",Kesco.Lib.Web.DataObjectModel.Env.Docs)
//			{
//
//			}
//		}
//

		#endregion

		public OTG(string id):base(id)
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._SZ_OTG;
		}
	}
}
