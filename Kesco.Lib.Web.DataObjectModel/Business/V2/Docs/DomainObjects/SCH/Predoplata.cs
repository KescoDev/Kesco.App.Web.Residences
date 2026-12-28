using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH
{
	public class Predoplata:Doc
	{
		public class Position: Kesco.Lib.Web.Entities.Entity, V2.Docs.ITradePosition
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping{get{return defaultMapping;}}

			public string _IDPos		{get{return _ID;}}
			public string _SCH	{get{return GetProp("sch");} set{ SetProp("sch",value);}}
			public string _OTG	{get{return GetProp("otg");} set{ SetProp("otg",value);}}
			public string _Resource	{get{return GetProp("resource");} set{ SetProp("resource",value);}}
			public string _ResourceText	{get{return GetProp("resourcetext");} set{ SetProp("resourcetext",value);}}
			public string _ResourceTextLat	{get{return GetProp("resourcetextlat");} set{ SetProp("resourcetextlat",value);}}
			public string _Kolichestvo	{get{return GetProp("kolichestvo");} set{ SetProp("kolichestvo",value);}}
			public string _Unit	{get{return GetProp("unit");} set{ SetProp("unit",value);}}
			public string _MCoef	{get{return GetProp("mcoef");} set{ SetProp("mcoef",value);}}
			public string _CostOutNDS	{get{return GetProp("costoutnds");} set{ SetProp("costoutnds",value);}}
			public string _StavkaNDS	{get{return GetProp("stavkands");} set{ SetProp("stavkands",value);}}
			public string _SummaNDS	{get{return GetProp("summands");} set{ SetProp("summands",value);}}
			public string _SummaOutNDS	{get{return GetProp("summaoutnds");} set{ SetProp("summaoutnds",value);}}
			public string _Vsego	{get{return GetProp("vsego");} set{ SetProp("vsego",value);}}
			public string _Order	{get{return GetProp("order");} set{ SetProp("order",value);}}


			public Predoplata SCH {get{return _SCH.Length==0?null:new Predoplata(_SCH);}}
			public Invoice.InvoiceProformaDocument ProF {get{return _SCH.Length==0?null:new Invoice.InvoiceProformaDocument(_SCH);}}

			public SZ.OTG  OTG {get{return _OTG.Length==0?null:new SZ.OTG(_OTG);}}

			public Resources.Resource Resource {get{return _Resource.Length==0?null:new Resources.Resource(_Resource);}}
			public double Kolichestvo	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo);}}
			public Resources.Unit Unit {get{return _Unit.Length==0?null:new Resources.Unit(_Unit);}}
			public decimal CostOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_CostOutNDS);}}
			public StavkaNds StavkaNDS	 {get{return _StavkaNDS.Length==0?null:new StavkaNds(_StavkaNDS);}}
			public decimal SummaNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaNDS);}}
			public decimal SummaOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaOutNDS);}}
			public decimal Vsego	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Vsego);}}
			public int Order	{get {return int.Parse(_Order);}}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииСчетовНаПредоплату WHERE КодПозицииСчетаНаПредоплату="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			static Position()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодПозицииСчетаНаПредоплату","id");
				defaultMapping.Add("КодДокумента","sch");
				defaultMapping.Add("КодСлужебкиНаОтгрузку","otg");

				defaultMapping.Add("КодРесурса","resource");
				defaultMapping.Add("Ресурс","resourcetext");
				defaultMapping.Add("РесурсЛат","resourcetextlat");
				defaultMapping.Add("Количество","kolichestvo");
				defaultMapping.Add("КодЕдиницыИзмерения","unit");
				defaultMapping.Add("Коэффициент","mcoef");

				defaultMapping.Add("ЦенаБезНДС","costoutnds");

				defaultMapping.Add("КодСтавкиНДС","stavkands");

				defaultMapping.Add("СуммаНДС","summands");
				defaultMapping.Add("СуммаБезНДС","summaoutnds");

				defaultMapping.Add("Всего","vsego");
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
						case "Kolichestvo":		_Kolichestvo=oldValue;  break;
						case "CostOutNDS":		_CostOutNDS=oldValue;break;
						case "StavkaNDS":		_StavkaNDS=oldValue;break;
						case "SummaOutNDS":		_SummaOutNDS=oldValue;break;
						case "SummaNDS":		_SummaNDS=oldValue;break;
						case "Vsego":			_Vsego=oldValue;break;
					}
					return;
				}

				double d_kol=(_Kolichestvo.Length>0&&!_Kolichestvo.Equals("0"))?Kolichestvo:1;
				_Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(d_kol, 0);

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

				_CostOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_costOutNDS, 4), 4);
				_SummaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS, 2), 2);
				_SummaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS, 2), 2);
				_Vsego= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego, 2), 2);

			}
		}


		#region ПозицииСчетовНаПредоплату
		public string _Positions {get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));}set{SetProp("positions",value);}}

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
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииСчетовНаПредоплату WHERE КодДокумента="+_ID,dt);

			Position pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new Position(dt.Rows[i]["КодПозицииСчетаНаПредоплату"].ToString());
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

			w.Write("\nINSERT vwПозицииСчетовНаПредоплату(");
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

			w.Write("\nUPDATE vwПозицииСчетовНаПредоплату SET");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииСчетаНаПредоплату="+_position);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}

		void RenderCmdTextSavePositionDelete(StringWriter w, string _position)
		{
			w.Write("\nDELETE vwПозицииСчетовНаПредоплату WHERE КодПозицииСчетаНаПредоплату="+_position);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		void RenderCmdTextSavePositionInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			Position pos = new Position(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");

			if(pos.IsPropModified("otg"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСлужебкиНаОтгрузку",pos._OTG);
			if(pos.IsPropModified("resource"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",pos._Resource);
			if(pos.IsPropModified("resourcetext"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Ресурс",pos._ResourceText,"st");
			if(pos.IsPropModified("resourcetextlat"))	RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсЛат",pos._ResourceTextLat,"st");
			if(pos.IsPropModified("kolichestvo"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",pos._Kolichestvo);
			if(pos.IsPropModified("unit"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",pos._Unit);
			if(pos.IsPropModified("mcoef"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Коэффициент",pos._MCoef);
			if(pos.IsPropModified("costoutnds"))	RenderCmdTextParameter(w,ref colpos,ref n,	"ЦенаБезНДС",pos._CostOutNDS);
			if(pos.IsPropModified("stavkands"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтавкиНДС",pos._StavkaNDS);
			if(pos.IsPropModified("summands"))		RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(pos.SummaNDS,2), 2));
			if(pos.IsPropModified("summaoutnds"))	RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаБезНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(pos.SummaOutNDS,2), 2));
			if(pos.IsPropModified("vsego"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Всего", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(pos.Vsego,2), 2));
			if(pos.IsPropModified("order"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",pos._Order);

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee);	//добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");		//добавляем всегда

			n-=3;
		}


		#endregion


		#region Продавец
		public Kesco.Lib.Web.DocTypes.Field   ProdavetsField			{get{return new Kesco.Lib.Web.DocTypes.Field("107");}}  //Продавец
		public string _Prodavets	{get{return GetPropData(ProdavetsField);}		set{SetProp(ProdavetsField,value);}}
		public V2.Person Prodavets	{get{ return _Prodavets.Length==0?null:new V2.Person(_Prodavets);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsNameField			{get{return new Kesco.Lib.Web.DocTypes.Field("108");}}  //Продавец
		public string _ProdavetsName	{get{return GetPropData(ProdavetsNameField);}		set{SetProp(ProdavetsNameField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsINNField			{get{return new Kesco.Lib.Web.DocTypes.Field("109");}}  //Продавец
		public string _ProdavetsINN	{get{return GetPropData(ProdavetsINNField);}		set{SetProp(ProdavetsINNField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsKPPField			{get{return new Kesco.Lib.Web.DocTypes.Field("110");}}  //Продавец
		public string _ProdavetsKPP	{get{return GetPropData(ProdavetsKPPField);}		set{SetProp(ProdavetsKPPField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsAddressField			{get{return new Kesco.Lib.Web.DocTypes.Field("111");}}  //Продавец
		public string _ProdavetsAddress	{get{return GetPropData(ProdavetsAddressField);}		set{SetProp(ProdavetsAddressField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsKontactField			{get{return new Kesco.Lib.Web.DocTypes.Field("112");}}  //Продавец
		public string _ProdavetsKontact	{get{return GetPropData(ProdavetsKontactField);}		set{SetProp(ProdavetsKontactField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsBankField			{get{return new Kesco.Lib.Web.DocTypes.Field("763");}}  //Продавец
		public string _ProdavetsBank	{get{return GetPropData(ProdavetsBankField);}		set{SetProp(ProdavetsBankField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   ProdavetsBIKField			{get{return new Kesco.Lib.Web.DocTypes.Field("132");}}  //Продавец
		public string _ProdavetsBIK	{get{return GetPropData(ProdavetsBIKField);}		set{SetProp(ProdavetsBIKField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsKSField			{get{return new Kesco.Lib.Web.DocTypes.Field("135");}}  //Продавец
		public string _ProdavetsKS	{get{return GetPropData(ProdavetsKSField);}		set{SetProp(ProdavetsKSField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsRSSkladField			{get{return new Kesco.Lib.Web.DocTypes.Field("410");}}  //Продавец
		public string _ProdavetsRSSklad	{get{return GetPropData(ProdavetsRSSkladField);}		set{SetProp(ProdavetsRSSkladField,value);}}
		public V2.Persons.Sklad2 ProdavetsRSSklad	{get{ return _ProdavetsRSSklad.Length==0?null:new V2.Persons.Sklad2(_ProdavetsRSSklad);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("134");}}  //Продавец
		public string _ProdavetsRS	{get{return GetPropData(ProdavetsRSField);}		set{SetProp(ProdavetsRSField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   ProdavetsFilialField			{get{return new Kesco.Lib.Web.DocTypes.Field("133");}}  //Продавец
		public string _ProdavetsFilial	{get{return GetPropData(ProdavetsFilialField);}		set{SetProp(ProdavetsFilialField,value);}}
		#endregion


		#region Покупатель
		public Kesco.Lib.Web.DocTypes.Field   PokupatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("113");}}  //Покупатель
		public string _Pokupatel	{get{return GetPropData(PokupatelField);}		set{SetProp(PokupatelField,value);}}
		public V2.Person Pokupatel	{get{ return _Pokupatel.Length==0?null:new V2.Person(_Pokupatel);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelNameField			{get{return new Kesco.Lib.Web.DocTypes.Field("114");}}  //Покупатель
		public string _PokupatelName	{get{return GetPropData(PokupatelNameField);}		set{SetProp(PokupatelNameField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelINNField			{get{return new Kesco.Lib.Web.DocTypes.Field("115");}}  //Покупатель
		public string _PokupatelINN	{get{return GetPropData(PokupatelINNField);}		set{SetProp(PokupatelINNField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelKPPField			{get{return new Kesco.Lib.Web.DocTypes.Field("116");}}  //Покупатель
		public string _PokupatelKPP	{get{return GetPropData(PokupatelKPPField);}		set{SetProp(PokupatelKPPField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelAddressField			{get{return new Kesco.Lib.Web.DocTypes.Field("117");}}  //Покупатель
		public string _PokupatelAddress	{get{return GetPropData(PokupatelAddressField);}		set{SetProp(PokupatelAddressField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelKontactField			{get{return new Kesco.Lib.Web.DocTypes.Field("118");}}  //Покупатель
		public string _PokupatelKontact	{get{return GetPropData(PokupatelKontactField);}		set{SetProp(PokupatelKontactField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   PokupatelBankField			{get{return new Kesco.Lib.Web.DocTypes.Field("764");}}  //Покупатель
		public string _PokupatelBank	{get{return GetPropData(PokupatelBankField);}		set{SetProp(PokupatelBankField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelBIKField			{get{return new Kesco.Lib.Web.DocTypes.Field("136");}}  //Покупатель
		public string _PokupatelBIK	{get{return GetPropData(PokupatelBIKField);}		set{SetProp(PokupatelBIKField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelKSField			{get{return new Kesco.Lib.Web.DocTypes.Field("139");}}  //Покупатель
		public string _PokupatelKS	{get{return GetPropData(PokupatelKSField);}		set{SetProp(PokupatelKSField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelRSSkladField			{get{return new Kesco.Lib.Web.DocTypes.Field("411");}}  //Покупатель
		public string _PokupatelRSSklad	{get{return GetPropData(PokupatelRSSkladField);}		set{SetProp(PokupatelRSSkladField,value);}}
		public V2.Persons.Sklad2 PokupatelRSSklad	{get{ return _PokupatelRSSklad.Length==0?null:new V2.Persons.Sklad2(_PokupatelRSSklad);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("138");}}  //Покупатель
		public string _PokupatelRS	{get{return GetPropData(PokupatelRSField);}		set{SetProp(PokupatelRSField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PokupatelFilialField			{get{return new Kesco.Lib.Web.DocTypes.Field("137");}}  //Покупатель
		public string _PokupatelFilial	{get{return GetPropData(PokupatelFilialField);}		set{SetProp(PokupatelFilialField,value);}}
		#endregion


		#region Договора
		public Kesco.Lib.Web.DocTypes.Field   DogovorField			{get{return new Kesco.Lib.Web.DocTypes.Field("119");}}  // Договор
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

		public V2.Docs.Dogovora.Dogovor	Dogovor	 {get{ return _Dogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Dogovor);}}

		public Kesco.Lib.Web.DocTypes.Field   DogovorTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("120");}}  // Договор
		public string _DogovorText	{get{return GetPropData(DogovorTextField);}		set{SetProp(DogovorTextField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PrilozhenieField		{get{return new Kesco.Lib.Web.DocTypes.Field("417");}}  // Приложение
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

		#endregion


		#region Валюта
		public Kesco.Lib.Web.DocTypes.Field   CurrencyField			{get{return new Kesco.Lib.Web.DocTypes.Field("127");}}  //Валюта
		public string _Currency	{get{return GetPropData(CurrencyField);}		set{SetProp(CurrencyField,value);}}
		public override Resources.Currency Currency {get{return _Currency.Length==0?null:new Resources.Currency(_Currency);}}
		#endregion


		#region Подписи

		public Kesco.Lib.Web.DocTypes.Field   RukovoditelTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("413");}}  //Руководитель
		public string _RukovoditelText	{get{return GetPropData(RukovoditelTextField);}		set{SetProp(RukovoditelTextField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   BuhgalterTextField			{get{return new Kesco.Lib.Web.DocTypes.Field("414");}}  //Бухгалтер
		public string _BuhgalterText	{get{return GetPropData(BuhgalterTextField);}		set{SetProp(BuhgalterTextField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   BuhgalterTextAccountField			{get{return new Kesco.Lib.Web.DocTypes.Field("1503");}}  //Бухгалтер по расчету
		public string _BuhgalterTextAccount	{get{return GetPropData(BuhgalterTextAccountField);}		set{SetProp(BuhgalterTextAccountField,value);}}

		#endregion


		#region заявки на покупку
		public Kesco.Lib.Web.DocTypes.Field   ZvkBField	{get{return new Kesco.Lib.Web.DocTypes.Field("1568");}}  // документ основание заявка на покупку
		public string _ZvkB	{get{return _GetBaseDocs(ZvkBField._ID);}	set{_SetBaseDocs(ZvkBField._ID,value);}}
		public Doc[] ZvkB
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ZvkB);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		#endregion

		#region Общие по позициям

		public decimal VsegoAll
		{
			get
			{
				decimal all=0;
				Position[] positions = Positions;
				foreach(Position pos in positions)
				{
					if (pos._Vsego.Length==0) continue;
					all+=pos.Vsego;
				}
				return all;
			}
		}
		public decimal SummaNDSAll
		{
			get
			{
				decimal all=0;
				Position[] positions = Positions;
				foreach(Position pos in positions)
				{
					if (pos._SummaNDS.Length==0) continue;
					all+=pos.SummaNDS;
				}
				return all;
			}
		}

		public decimal SummaOutNDSAll
		{
			get
			{
				decimal all=0;
				Position[] positions = Positions;
				foreach(Position pos in positions)
				{
					if (pos._SummaOutNDS.Length==0) continue;
					all+=pos.SummaOutNDS;
				}
				return all;
			}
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

		#region Примечание
		public Kesco.Lib.Web.DocTypes.Field   PrimechanieField			{get{return new Kesco.Lib.Web.DocTypes.Field("128");}}  //Примечание
		public string _Primechanie	{get{return GetPropData(PrimechanieField);}		set{SetProp(PrimechanieField,value);}}
		#endregion


		#region Срок действия счета
		public Kesco.Lib.Web.DocTypes.Field   SrokField					{get{return new Kesco.Lib.Web.DocTypes.Field("1077");}}
		public string _Srok				{get{return GetPropData(SrokField);}		set{SetProp(SrokField,value);}}
		#endregion

		#region Срок поставки

		public Kesco.Lib.Web.DocTypes.Field   SrokPostavkiField			{get{return new Kesco.Lib.Web.DocTypes.Field("1597");}}  //Срок поставки
		public string _SrokPostavki	{get{return GetPropData(SrokPostavkiField);}		set{SetProp(SrokPostavkiField,value);}}
		public DateTime SrokPostavki
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _SrokPostavki, DateTime.MinValue ); }
		}

		#endregion

		#region Процент предоплаты
		public Kesco.Lib.Web.DocTypes.Field   PrePayPercentField					{get{return new Kesco.Lib.Web.DocTypes.Field("1643");}}
		public string _PrePayPercent				{get{return GetPropData(PrePayPercentField);}		set{SetProp(PrePayPercentField,value);}}
		#endregion

		#region Срок оплаты со дня поставки
		public Kesco.Lib.Web.DocTypes.Field   PrePaySrokField					{get{return new Kesco.Lib.Web.DocTypes.Field("1645");}}
		public string _PrePaySrok				{get{return GetPropData(PrePaySrokField);}		set{SetProp(PrePaySrokField,value);}}
		#endregion

		public Kesco.Lib.Web.DocTypes.Field   KursField			{get{return new Kesco.Lib.Web.DocTypes.Field("1069");}}  //Курс
		public string _Kurs	{get{return GetPropData(KursField);}		set{SetProp(KursField,value);}}


		//public Kesco.Lib.Web.DocTypes.Field   ScaleField			{get{return new Kesco.Lib.Web.DocTypes.Field("1070");}}  //кратность
		//public string _Scale {get{return GetPropData(ScaleField);}		set{SetProp(ScaleField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   FormulaDescrField			{get{return new Kesco.Lib.Web.DocTypes.Field("1068");}}  //описание формулы
		public string _FormulaDescr {get{return GetPropData(FormulaDescrField);}		set{SetProp(FormulaDescrField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   PositionField			{get{return new Kesco.Lib.Web.DocTypes.Field("443");}}  //Позиции


		public Predoplata( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata;
		}
	}
}
