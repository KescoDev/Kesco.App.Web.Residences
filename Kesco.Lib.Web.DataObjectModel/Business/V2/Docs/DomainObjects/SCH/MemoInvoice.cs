using System.Collections.Specialized;
using System.Data;
using System.IO;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH
{
	public class MemoInvoice: Doc
	{
		public MemoInvoice(string id):base(id)
		{
			this._Type=Kesco.Lib.Web.DocTypes.DocType._MemoInvoice;
		}

		public class Position: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping{get{return defaultMapping;}}

			public string _MIN	{get{return GetProp("mIn");} set{ SetProp("mIn",value);}}
			public string _Resource	{get{return GetProp("resource");} set{ SetProp("resource",value);}}
			public string _ResourceText	{get{return GetProp("resourcetext");} set{ SetProp("resourcetext",value);}}
			public string _Kolichestvo	{get{return GetProp("kolichestvo");} set{ SetProp("kolichestvo",value);}}
			public string _Unit	{get{return GetProp("unit");} set{ SetProp("unit",value);}}
			public string _CostOutNDS	{get{return GetProp("cost");} set{ SetProp("cost",value);}}
			public string _StavkaNDS	{get{return GetProp("stavkands");} set{ SetProp("stavkands",value);}}
			public string _SummaOutNDS	{get{return GetProp("summaoutnds");} set{ SetProp("summaoutnds",value);}}
			public string _SummaNDS	{get{return GetProp("summands");} set{ SetProp("summands",value);}}
			public string _Vsego	{get{return GetProp("vsego");} set{ SetProp("vsego",value);}}

			public string _Order	{get{return GetProp("order");} set{ SetProp("order",value);}}

			public MemoInvoice MIN {get{return _MIN.Length==0?null:new MemoInvoice(_MIN);}}

			public Resources.Resource Resource {get{return _Resource.Length==0?null:new Resources.Resource(_Resource);}}
			public double Kolichestvo	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo);}}
			public Resources.Unit Unit {get{return _Unit.Length==0?null:new Resources.Unit(_Unit);}}
			public decimal CostOutNDS	 {get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_CostOutNDS);}}
			public StavkaNds StavkaNDS	 {get{return _StavkaNDS.Length==0?null:new StavkaNds(_StavkaNDS);}}
			public decimal SummaOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaOutNDS);}}
			public decimal SummaNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaNDS);}}
			public decimal Vsego	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Vsego);}}

			public int Order	 {get {return int.Parse(_Order);}}

			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииСлужебокНаИнвойс WHERE КодПозицииСлужебокНаИнвойс="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}

			static Position()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодПозицииСлужебокНаИнвойс","id");
				defaultMapping.Add("КодДокумента","mIn");
				defaultMapping.Add("КодРесурса","resource");
				defaultMapping.Add("Ресурс","resourcetext");
				defaultMapping.Add("Количество","kolichestvo");
				defaultMapping.Add("КодЕдиницыИзмерения","unit");
				defaultMapping.Add("Цена","cost");
				defaultMapping.Add("КодСтавкиНДС","stavkands");
				defaultMapping.Add("Порядок","order");
			}

			public Position(string id):base(id,"Position",Kesco.Lib.Web.DataObjectModel.Env.Docs)
			{
			}


			public void Recalc(string oldValue, string inx, string name, string whatDo)
			{
				/*
				 Элемент = 1 - поле Продукт
						   2 - поле Цена
						   3 - поле Количество
						   4 - поле Сумма
						   5 - поле НДС
						   8 - поле Всего
				 */

				if (whatDo.Equals("")) return;
				if (whatDo.Equals("2"))
				{
					switch(name)
					{
						case "Kolichestvo":		_Kolichestvo=oldValue; break;
						case "CostOutNDS":		_CostOutNDS=oldValue;break;
						case "StavkaNDS":		_StavkaNDS=oldValue;break;
						case "SummaOutNDS":		_SummaOutNDS=oldValue;break;
						case "SummaNDS":		_SummaNDS=oldValue;break;
						case "Vsego":			_Vsego=oldValue;break;
					}
					return;
				}

				double d_kol=(_Kolichestvo.Length>0)?Kolichestvo:1;
				decimal _costOutNDS = (_CostOutNDS.Length>0)?CostOutNDS:0;
				decimal _summaOutNDS = (_SummaOutNDS.Length>0)?SummaOutNDS:0;
				decimal _summaNDS = (_SummaNDS.Length>0)?SummaNDS:0;
				decimal _vsego = (_Vsego.Length>0)?Vsego:0;
				double _stavkaNDS = _StavkaNDS.Length > 0 ?  Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( StavkaNDS._Value ) : 0;

				switch(int.Parse(inx)*10+int.Parse(whatDo))
				{
					case 10:
					case 20:
					case 30: //изменение продукта, изменение цены, изменение количества

						if (_costOutNDS==0&&_summaOutNDS!=0)
							_costOutNDS=  Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS/d_kol),4);
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_costOutNDS*d_kol),2);
						if (_StavkaNDS.Length>0) _summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
						_vsego= _summaOutNDS+_summaNDS;
						break;

					case 40://изменение суммы и перерасчет
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS,2);

						_costOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS/d_kol),4);
						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS), 2);
						_vsego= _summaOutNDS+_summaNDS;
						break;
					case 41: // обратный перерасчет суммы
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_costOutNDS*d_kol),2);
						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS), 2);
						_vsego= _summaOutNDS+_summaNDS;

						break;
					case 43: //принудительное задание суммы
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS,2);
						break;
					case 50: // изменение НДС
						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS,2);
						_vsego= _summaOutNDS+_summaNDS;
						break;
					case 51: //перерасчет обратно НДС
						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
						_vsego= _summaOutNDS+_summaNDS;
						break;
					case 53: //принудительное задание ндс
						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS,2);
						break;

					case 60: // изменение Акциза
					case 61: // перерасчет обратно Акциза
					case 63: // принудительное задание Акциза
						break;

					case 70: // изменение ГСМ
					case 71: // перерасчет обратно ГСМ
					case 73: // принудительное задание ГСМ
						break;

					case 80: //изменение Всего и перерасчет
						decimal oldCost=0;
						_vsego= Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego,3);
						_costOutNDS=  Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_vsego/((1+_stavkaNDS) * d_kol)),4);
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_costOutNDS*d_kol),3);
						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);

						do
						{
							if(_summaOutNDS+_summaNDS<_vsego)
							{
								if( _stavkaNDS != 0 )
								{
									_summaNDS = _vsego-_summaOutNDS;
									//V3CS_Alert("В результате округления были слегка завышены налоги.");
								}
								else
								{
									_vsego = _summaOutNDS +_summaNDS;
									//V3CS_Alert("В результате округления была изменено значение Всего.");
								}
							}
							else if(_summaOutNDS+_summaNDS>_vsego)
							{
								oldCost = _costOutNDS;
								if (d_kol>100)
									_costOutNDS =_costOutNDS- Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal("0.0001");
								else if(d_kol<=100)
								{
									_summaOutNDS =_summaOutNDS- Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal("0.01");
									_costOutNDS =  Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS/d_kol),4);
								}
								_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_costOutNDS*d_kol),2);
								_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
							}
							else break;
						}
						while(_summaOutNDS+_summaNDS!=_vsego||_costOutNDS<= Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal("0.0001"));
						if ((oldCost==_costOutNDS||_costOutNDS<= Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal("0.0001"))&&_costOutNDS!=0)
						{
							if (_costOutNDS==0) _costOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal("0.0001");
							//V3CS_Alert("Округление прошло не удачно.");
						}
						break;
					case 81: // перерасчет обратно Всего
						_vsego= _summaOutNDS+_summaNDS;

						break;
					case 83: // принудительное задание Всего
						_vsego= Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego,2);
						break;
				}

				_CostOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_costOutNDS,4), 4);
				_SummaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS,2), 2);
				_SummaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS,2), 2);
				_Vsego= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego,2), 2);
			}
		}


		#region Позиции Служебки

		public string _Positions {get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));}set{SetProp("positions",value);}}

		public Kesco.Lib.Web.DocTypes.Field   PositionField	{get{return new Kesco.Lib.Web.DocTypes.Field("10022");}}  //Позиции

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

		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииСлужебокНаИнвойс WHERE КодДокумента="+_ID,dt);

			Position pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new Position(dt.Rows[i]["КодПозицииСлужебокНаИнвойс"].ToString());
				pos.Populate(dt.Rows[i],Position.DefaultMapping);
				col.Add(pos._ID);
			}

			props["positions"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		protected override void RenderCmdTextSavePositions(StringWriter w)
		{

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);		 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSavePositionDelete(w,_pos);
			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSavePositionUpdate(w,_pos);
				else RenderCmdTextSavePositionInsert(w,_pos);
		}


		void RenderCmdTextSavePositionInsert(StringWriter w, string _position)
		{

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwПозицииСлужебокНаИнвойс(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write(")");
			RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;

		}

		void RenderCmdTextSavePositionUpdate(StringWriter w, string _position)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwПозицииСлужебокНаИнвойс SET");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииСлужебокНаИнвойс="+_position);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}

		void RenderCmdTextSavePositionDelete(StringWriter w, string _position)
		{
			w.Write("\nDELETE vwПозицииСлужебокНаИнвойс WHERE КодПозицииСлужебокНаИнвойс="+_position);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		void RenderCmdTextSavePositionInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			Position pos = new Position(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");

			if(pos.IsPropModified("resource"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",pos._Resource);
			if(pos.IsPropModified("resourcetext"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Ресурс",pos._ResourceText,"st");
			if(pos.IsPropModified("kolichestvo"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",pos._Kolichestvo);
			if(pos.IsPropModified("unit"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",pos._Unit);
			if(pos.IsPropModified("cost"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Цена",pos._CostOutNDS);
			if(pos.IsPropModified("stavkands"))	 RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтавкиНДС",pos._StavkaNDS);
			if(pos.IsPropModified("order"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",pos._Order);

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}

		#endregion


		public Kesco.Lib.Web.DocTypes.Field   CurrencyField	{get{return new Kesco.Lib.Web.DocTypes.Field("10014");}}  //Валюта
		public string _Currency				{get{return GetPropData(CurrencyField);}		set{SetProp(CurrencyField,value);}}
		public override Resources.Currency Currency  {get{return _Currency.Length==0?null:new Resources.Currency(_Currency);}}

		public Kesco.Lib.Web.DocTypes.Field   SupplierField	{get{return new Kesco.Lib.Web.DocTypes.Field("10015");}}  //Поставщик
		public string _Supplier				{get{return GetPropData(SupplierField);}	set{SetProp(SupplierField,value);}}
		public V2.Person Supplier			{get{return _Supplier.Length==0?null:new V2.Person(_Supplier);}}

		public Kesco.Lib.Web.DocTypes.Field   SupplierRSField{get{return new Kesco.Lib.Web.DocTypes.Field("10016");}}  // р/с поставщика
		public string _SupplierRS			{get{return GetPropData(SupplierRSField);}		set{SetProp(SupplierRSField,value);}}
		public V2.Persons.Sklad2 SupplierRS	{get{return _SupplierRS.Length==0?null:new V2.Persons.Sklad2(_SupplierRS);}}

		public Kesco.Lib.Web.DocTypes.Field   PayerField		{get{return new Kesco.Lib.Web.DocTypes.Field("10017");}}  //Плательщик
		public string _Payer  				{get{return GetPropData(PayerField);}	set{SetProp(PayerField,value);}}
		public V2.Person Payer				{get{return _Payer.Length==0?null:new V2.Person(_Payer);}}

		public Kesco.Lib.Web.DocTypes.Field   DogovorField	{get{return new Kesco.Lib.Web.DocTypes.Field("10019");}}  //Договор
		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(DogovorField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(DogovorField._ID);
				if(value.Length>0) AddBaseDoc(value,DogovorField._ID);
			}
		}
		public V2.Docs.Dogovora.Dogovor	Dogovor	{get{return _Dogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Dogovor);}}

		public Kesco.Lib.Web.DocTypes.Field   PrilozhenieField	{get{return new Kesco.Lib.Web.DocTypes.Field("10023");}}  // Приложение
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


		public Kesco.Lib.Web.DocTypes.Field   GOPersonField  {get{return new Kesco.Lib.Web.DocTypes.Field("10020");}}	//consignor
		public string  _GOPerson {get{return GetPropData(GOPersonField);} set{SetProp(GOPersonField,value);}}
		public V2.Person  GOPerson  {get{return _GOPerson.Length==0?null:new V2.Person(_GOPerson);}}

		public Kesco.Lib.Web.DocTypes.Field   GPPersonField  {get{return new Kesco.Lib.Web.DocTypes.Field("10021");}}	//consignee
		public string _GPPerson {get{return GetPropData(GPPersonField);}  set{SetProp(GPPersonField,value);}}
		public V2.Person GPPerson {get{return _GPPerson.Length==0?null:new V2.Person(_GPPerson);}}


		#region Общие по позициям

		public void TotalPosition(ref decimal totalOutNDS, ref decimal totalNDS, ref decimal totalInvoice)
		{
			Position[] positions = Positions;

			foreach(Position pos in positions)
			{
				totalOutNDS +=  Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)pos.Kolichestvo * pos.CostOutNDS, 3);
				totalNDS	+=  Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)pos.Kolichestvo * pos.CostOutNDS *  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos.StavkaNDS._Value),2);
			}

			totalInvoice = totalOutNDS + totalNDS;

			return;
		}

		public int MaxOrder
		{
			get
			{
				int all=0;
				Position[] positions = Positions;
				foreach(Position pos in positions) if (all<pos.Order) all=pos.Order;
				return all;
			}
		}


		#endregion

		public void FillFromDoc(string idDoc)
		{
			if(idDoc==null || !System.Text.RegularExpressions.Regex.IsMatch(idDoc,"^\\d+$"))
				return;

			V2.Docs.Doc d=new Doc(idDoc);
			if(d.Unavailable || d.DataUnavailable)
				return;

			switch (d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._Dogovor:
					V2.Docs.Dogovora.Dogovor dgv=new V2.Docs.Dogovora.Dogovor(idDoc);
					this._Currency = dgv._Valyuta;
					this._Supplier=dgv._Person1;
					this._SupplierRS=dgv._Sklad1;
					this._Payer=dgv._Person2;
					this._Dogovor=idDoc;
					break;
				case Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie:
					V2.Docs.Dogovora.Prilozhenie prl=new V2.Docs.Dogovora.Prilozhenie(idDoc);
					this._Currency = prl._Valyuta;
					this._Supplier=prl._Person1;
					this._SupplierRS=prl._Sklad1;
					this._Payer=prl._Person2;
					this._Dogovor=prl._Dogovor;
					this._Prilozhenie=idDoc;
					break;
				case Kesco.Lib.Web.DocTypes.DocType._MemoInvoice:
					MemoInvoice mIn =new MemoInvoice(idDoc);
					this._Currency = mIn._Currency;
					this._Supplier=mIn._Supplier;
					this._SupplierRS=mIn._SupplierRS;
					this._Payer=mIn._Payer;
					this._Dogovor=mIn._Dogovor;
					this._Prilozhenie=mIn._Prilozhenie;
					this._GOPerson=mIn._GOPerson;
					this._GPPerson=mIn._GPPerson;
					this._Description=mIn._Description;

					System.Collections.Specialized.StringCollection colCopy= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(mIn._Positions);
					System.Collections.Specialized.StringCollection col=new System.Collections.Specialized.StringCollection();

					V2.Docs.SCH.MemoInvoice.Position posCopy;
					V2.Docs.SCH.MemoInvoice.Position pos;
					for(int i=0; i<colCopy.Count; i++)
					{
						posCopy=new V2.Docs.SCH.MemoInvoice.Position(colCopy[i]);
						if (posCopy==null||posCopy.Unavailable) continue;

						pos=new V2.Docs.SCH.MemoInvoice.Position( Kesco.Lib.Web.Entities.Entity.GetNewID());
						pos.LongLiver=true;
						pos._MIN 			= this._ID;
						pos._Resource		=posCopy._Resource;
						pos._ResourceText	=posCopy._ResourceText;
						pos._Kolichestvo	=posCopy._Kolichestvo;
						pos._Unit			=posCopy._Unit;
						pos._CostOutNDS		=posCopy._CostOutNDS;
						pos._StavkaNDS		=posCopy._StavkaNDS;
						pos._SummaNDS		=posCopy._SummaNDS;
						pos._SummaOutNDS	=posCopy._SummaOutNDS;
						pos._Vsego			=posCopy._Vsego;
						pos._Order			=posCopy._Order;

						col.Add(pos._ID);
					}

					this._Positions= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

					break;
			}

		}
	}
}
