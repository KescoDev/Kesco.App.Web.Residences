using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH
{
	public class Claim: Doc
	{
		public class Position: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping{get{return defaultMapping;}}

			public string _CLM	{get{return GetProp("clm");} set{ SetProp("clm",value);}}
			public string _Resource	{get{return GetProp("resource");} set{ SetProp("resource",value);}}
			public string _ResourceText	{get{return GetProp("resourcetext");} set{ SetProp("resourcetext",value);}}
//			public string _ResourceTextLat	{get{return GetProp("resourcetextlat");} set{ SetProp("resourcetextlat",value);}}
			public string _Kolichestvo	{get{return GetProp("kolichestvo");} set{ SetProp("kolichestvo",value);}}
			public string _Unit	{get{return GetProp("unit");} set{SetProp("unit",value);}}
			public string _MCoef{get{return GetProp("mcoef");} set{SetProp("mcoef",value);}}
			public string _CostOutNDS	{get{return GetProp("costoutnds");} set{ SetProp("costoutnds",value);}}
			public string _SummaOutNDS	{get{return GetProp("summaoutnds");} set{ SetProp("summaoutnds",value);}}
//			public string _StavkaNDS	{get{return GetProp("stavkands");} set{ SetProp("stavkands",value);}}
//			public string _SummaNDS		{get{return GetProp("summands");} set{ SetProp("summands",value);}}
//			public string _Vsego		{get{return GetProp("vsego");} set{ SetProp("vsego",value);}}

			
			public string _Order	{get{return GetProp("order");} set{ SetProp("order",value);}}


			public Claim CLM {get{return _CLM.Length==0?null:new Claim(_CLM);}}


			public Resources.Resource Resource {get{return _Resource.Length==0?null:new Resources.Resource(_Resource);}}
			public double Kolichestvo	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo);}}
			public Resources.Unit Unit {get{return _Unit.Length==0?null:new Resources.Unit(_Unit);}}
			public decimal CostOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_CostOutNDS);}}
			public decimal SummaOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaOutNDS);}}
//			public StavkaNds StavkaNDS	 {get{return _StavkaNDS.Length==0?null:new StavkaNds(_StavkaNDS);}}
//			public decimal SummaNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaNDS,0);}}
//			public decimal Vsego	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Vsego);}}

			public int Order	{get {return int.Parse(_Order);}}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииПретензий WHERE КодПозицииПретензии="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			static Position()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодПозицииПретензии","id");
				defaultMapping.Add("КодДокумента","clm");
				defaultMapping.Add("КодРесурса","resource");
				defaultMapping.Add("Ресурс","resourcetext");
//				defaultMapping.Add("РесурсЛат","resourcetextlat");
				defaultMapping.Add("Количество","kolichestvo");
				defaultMapping.Add("КодЕдиницыИзмерения","unit");
				defaultMapping.Add("Коэффициент","mcoef");
				defaultMapping.Add("ЦенаБезНДС","costoutnds");
				defaultMapping.Add("СуммаБезНДС","summaoutnds");
//				defaultMapping.Add("КодСтавкиНДС","stavkands");
//				defaultMapping.Add("СуммаНДС","summands");
//				defaultMapping.Add("Всего","vsego");
				defaultMapping.Add("Порядок","order");
			}

			public Position(string id):base(id,"Position",Kesco.Lib.Web.DataObjectModel.Env.Docs)
			{
			}

			public void Calc(string Name)
			{
				int ScaleKol=2,CurrencyScale=2;
				if(this._Resource.Length>0 && this._Unit.Length>0 )
					ScaleKol=this.Resource.GetScale4Unit(this._Unit,2);
				if(CLM._Currency.Length>0)
					CurrencyScale=CLM.Currency.UnitScale;

				this._Kolichestvo=(_Kolichestvo.Length>0&&!_Kolichestvo.Equals("0"))?_Kolichestvo:"1";

				this._CostOutNDS=_CostOutNDS.Length==0?"0":this._CostOutNDS;
				this._SummaOutNDS=_SummaOutNDS.Length==0?"0":this._SummaOutNDS;

				switch(Name)
				{
					case "Kolichestvo":
						if(this.Kolichestvo==0 && this.SummaOutNDS>0)
						{
							this._CostOutNDS="0";
							break;
						}
						if(this.Kolichestvo==0 && this.SummaOutNDS==0 && this.CostOutNDS==0)
						{
							break;
						}
						else
						{
							this._Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((this.Kolichestvo==0)?1:this.Kolichestvo, 0);
							this._Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(Math.Round(this.Kolichestvo,ScaleKol), 0);

							if (this.CostOutNDS==0m && this.SummaOutNDS>0)
								this._CostOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round((decimal)((double)this.SummaOutNDS/this.Kolichestvo), CurrencyScale * 2), CurrencyScale * 2);

							if (this.CostOutNDS>0)
								this._SummaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round((decimal)((double)this.CostOutNDS*this.Kolichestvo), CurrencyScale), CurrencyScale);
						}

						break;
					case "Cost": //изменение продукта, изменение цены, изменение количества
						if(this.CostOutNDS==0)
						{
							this._SummaOutNDS="";
							break;
						}
						else if(this.Kolichestvo==0 && this.SummaOutNDS>0 && this.CostOutNDS>0)
						{
							this._Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round(this.SummaOutNDS/this.CostOutNDS,ScaleKol), ScaleKol);
							Calc("Kolichestvo");
							break;
						}
						else if(this.Kolichestvo>0 || this.SummaOutNDS>0)
						{
							Calc("Kolichestvo");
							break;
						}
						else
							break;

					case "SummaOutNDS"://изменение суммы и перерасчет
						if(this.SummaOutNDS==0)
						{
							this._CostOutNDS="0";
							break;
						}
						if(this.Kolichestvo>0 && this.SummaOutNDS>0)
						{
							this._SummaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round(this.SummaOutNDS, CurrencyScale), CurrencyScale);
							this._CostOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round((decimal)((double)this.SummaOutNDS/this.Kolichestvo), CurrencyScale * 2), CurrencyScale * 2);
						}
						else if(this.Kolichestvo>0 && this.CostOutNDS>0)
							Calc("Kolichestvo");
						else if(this.Kolichestvo==0 && this.SummaOutNDS>0 && this.CostOutNDS>0)
							this._Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Math.Round(this.SummaOutNDS/this.CostOutNDS, ScaleKol), ScaleKol);

						break;
				}
			}

			public string Recalc(Lib.Web.DataObjectModel.Web.V3.Page page, string oldValue, string inx, string name, string whatDo, int scale)
			{
//				 Элемент = 1 - поле Продукт
//						   2 - поле Цена
//						   3 - поле Количество
//						   4 - поле Сумма
//						   5 - поле НДС
//						   8 - поле Всего
				string res = "";

				if (whatDo.Equals("")) return "";
				if (whatDo.Equals("2"))
				{
					switch(name)
					{
						case "Kolichestvo":		_Kolichestvo=oldValue;  break;
						case "CostOutNDS":		_CostOutNDS=oldValue;break;
						case "SummaOutNDS":		_SummaOutNDS=oldValue;break;
//						case "StavkaNDS":		_StavkaNDS=oldValue;break;
//						case "SummaNDS":		_SummaNDS=oldValue;break;
//						case "Vsego":			_Vsego=oldValue;break;
					}
					return "";
				}
				int scaleKol = ( _Resource.Length > 0 ? Resource.GetScale4Unit(_Unit, 3) : 3 );

				double d_kol=(_Kolichestvo.Length>0&&!_Kolichestvo.Equals("0"))?Kolichestvo:1;
				_Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(d_kol, scaleKol);

				decimal _costOutNDS = (_CostOutNDS.Length>0)?CostOutNDS:0;
				decimal _summaOutNDS = (_SummaOutNDS.Length>0)?SummaOutNDS:0;
//				decimal _summaNDS = (_SummaNDS.Length>0)?SummaNDS:0;
//				decimal _vsego = (_Vsego.Length>0)?Vsego:0;
//				double _stavkaNDS = _StavkaNDS.Length > 0 ?  Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( StavkaNDS._Value ) : 0;
				double _stavkaNDS = 0;


				switch(int.Parse(inx)*10+int.Parse(whatDo))
				{
					case 10:
					case 20:
					case 30: //изменение продукта, изменение цены, изменение количества

						if (_costOutNDS==0&&_summaOutNDS!=0)
							_costOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS/d_kol),4);
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_costOutNDS*d_kol),2);
//						if (_StavkaNDS.Length!=0)_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
//
//						_vsego= _summaOutNDS+_summaNDS;
						break;

					case 40://изменение суммы и перерасчет
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS,2);

						_costOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS/d_kol),4);
//						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS), 2);
//						_vsego= _summaOutNDS+_summaNDS;
						break;
					case 41: // обратный перерасчет суммы
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_costOutNDS*d_kol),2);
//						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS), 2);
//						_vsego= _summaOutNDS+_summaNDS;

						break;
					case 43: //принудительное задание суммы
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS,2);
						break;
					case 50: // изменение НДС
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS,2);
//						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
//						_vsego= _summaOutNDS+_summaNDS;
						break;
					case 51: //перерасчет обратно НДС
//						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
//						_vsego= _summaOutNDS+_summaNDS;
						break;
					case 53: //принудительное задание ндс
//						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS,2);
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
						_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_costOutNDS*d_kol),3);
//						_vsego= Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego,3);
//						_costOutNDS=  Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_vsego/((1+_stavkaNDS) * d_kol)),4);
//						_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);


/*						do
						{
							if(_summaOutNDS+_summaNDS<_vsego)
							{
								if( _stavkaNDS != 0 )
								{
									_summaNDS = _vsego-_summaOutNDS;

									if(page!=null)
										page.V3CS_Alert("В результате округления были слегка завышены налоги.");
									else
										res = "В результате округления были слегка завышены налоги.";
								}
								else
								{
									_vsego = _summaOutNDS +_summaNDS;
									if(page!=null)
										page.V3CS_Alert("В результате округления была изменено значение Всего.");
									else
										res = "В результате округления была изменено значение Всего.";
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
*/
						if ((oldCost==_costOutNDS||_costOutNDS<= Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal("0.0001"))&&_costOutNDS!=0)
						{
							if (_costOutNDS==0) _costOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal("0.0001");
							if(page!=null)
								page.V3CS_Alert("Округление прошло не удачно.");
							else
								res = "Округление прошло не удачно.";
						}
						break;
					case 81: // перерасчет обратно Всего
//						_vsego= _summaOutNDS+_summaNDS;

						break;
					case 83: // принудительное задание Всего
//						_vsego= Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego,2);
						break;
				}

				_CostOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_costOutNDS, scale * 2), scale * 2);
				_SummaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS, scale), scale);
//				_SummaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS, scale), scale);
//				_Vsego= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego, scale), scale);

				if( !IsPropModified( "vsego" ) && int.Parse(inx)*10+int.Parse(whatDo) == 81 )
					props.Add( "@vsego", props["vsego"] );

				return res;
			}
		}


		#region Претензии
		public string _Positions {get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));}set{SetProp("positions",value);}}

		public Kesco.Lib.Web.DocTypes.Field   PositionField			{get{return new Kesco.Lib.Web.DocTypes.Field("1359");}}  //Позиции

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
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииПретензий WHERE КодДокумента="+_ID,dt);

			Position pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new Position(dt.Rows[i]["КодПозицииПретензии"].ToString());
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

			w.Write("\nINSERT vwПозицииПретензий(");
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

			w.Write("\nUPDATE vwПозицииПретензий SET");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииПретензии="+_position);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}

		void RenderCmdTextSavePositionDelete(StringWriter w, string _position)
		{
			w.Write("\nDELETE vwПозицииПретензий WHERE КодПозицииПретензии="+_position);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		void RenderCmdTextSavePositionInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			Position pos = new Position(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");

			if(pos.IsPropModified("resource"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",pos._Resource);
			if(pos.IsPropModified("resourcetext"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Ресурс",pos._ResourceText,"st");
//			if(pos.IsPropModified("resourcetextlat"))	RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсЛат",pos._ResourceTextLat,"st");
			if(pos.IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",pos._Kolichestvo);
			if(pos.IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",pos._Unit);
			if(pos.IsPropModified("mcoef"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Коэффициент",pos._MCoef);
			if(pos.IsPropModified("costoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"ЦенаБезНДС", pos._CostOutNDS);
			if(pos.IsPropModified("summaoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаБезНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(pos.SummaOutNDS, CurrencyScale), CurrencyScale));
//			if(pos.IsPropModified("stavkands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтавкиНДС",pos._StavkaNDS);
//			if(pos.IsPropModified("summands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(pos.SummaNDS, CurrencyScale), CurrencyScale));
//			if(pos.IsPropModified("vsego"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Всего", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(pos.Vsego, CurrencyScale), CurrencyScale));
			if(pos.IsPropModified("order"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",pos._Order);

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee);	//добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");		//добавляем всегда

			n-=3;
		}
		#endregion


        /// <summary>
        /// Дата проводки
        /// </summary>
        public Kesco.Lib.Web.DocTypes.Field DateProvodkiField { get { return new Kesco.Lib.Web.DocTypes.Field("1784"); } }
        public string _DateProvodki { get { return GetPropData(DateProvodkiField); } set { SetProp(DateProvodkiField, value); } }
        public DateTime DateProvodki { get { return _DateProvodki.Length == 0 ? DateTime.Today : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateProvodki); } }



		public Kesco.Lib.Web.DocTypes.Field   CurrencyField			{get{return new Kesco.Lib.Web.DocTypes.Field("1357");}}  //Валюта
		public string _Currency	{get{return GetPropData(CurrencyField);}		set{SetProp(CurrencyField,value);}}
		public override Resources.Currency Currency {get{return _Currency.Length==0?null:new Resources.Currency(_Currency);}}


		public Kesco.Lib.Web.DocTypes.Field   ZayavitelField			{get{return new Kesco.Lib.Web.DocTypes.Field("1351");}}  //Заявитель
		public string _Zayavitel	{get{return GetPropData(ZayavitelField);}		set{SetProp(ZayavitelField,value);}}
		public V2.Person Zayavitel	{get{ return _Zayavitel.Length==0?null:new V2.Person(_Zayavitel);}}


		public Kesco.Lib.Web.DocTypes.Field   ZayavitelEmlField			{get{return new Kesco.Lib.Web.DocTypes.Field("1354");}}  //Заявитель
		public string _ZayavitelEml	{get{return GetPropData(ZayavitelEmlField);}		set{SetProp(ZayavitelEmlField,value);}}
		public V2.Person ZayavitelEml	{get{ return _ZayavitelEml.Length==0?null:new V2.Person(_ZayavitelEml);}}


		public Kesco.Lib.Web.DocTypes.Field   ZayavitelRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("1356");}}  //Заявитель
		public string _ZayavitelRS	{get{return GetPropData(ZayavitelRSField);}		set{SetProp(ZayavitelRSField,value);}}
		public V2.Persons.Sklad2 ZayavitelRS	{get{ return _ZayavitelRS.Length==0?null:new V2.Persons.Sklad2(_ZayavitelRS);}}


		public Kesco.Lib.Web.DocTypes.Field   NarushitelField			{get{return new Kesco.Lib.Web.DocTypes.Field("1352");}}  //Нарушитель
		public string _Narushitel	{get{return GetPropData(NarushitelField);}		set{SetProp(NarushitelField,value);}}
		public V2.Person Narushitel	{get{ return _Narushitel.Length==0?null:new V2.Person(_Narushitel);}}


		public Kesco.Lib.Web.DocTypes.Field   NarushitelEmlField			{get{return new Kesco.Lib.Web.DocTypes.Field("1355");}}  //Нарушитель
		public string _NarushitelEml	{get{return GetPropData(NarushitelEmlField);}		set{SetProp(NarushitelEmlField,value);}}
		public V2.Person NarushitelEml	{get{ return _NarushitelEml.Length==0?null:new V2.Person(_NarushitelEml);}}


		public Kesco.Lib.Web.DocTypes.Field   DogovorField			{get{return new Kesco.Lib.Web.DocTypes.Field("1353");}}  // Договор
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


		public Kesco.Lib.Web.DocTypes.Field   PrilozhenieField		{get{return new Kesco.Lib.Web.DocTypes.Field("1360");}}  // Приложение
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
		public V2.Docs.Dogovora.Prilozhenie Prilozhenie
		{
			get{ return _Prilozhenie.Length==0?null:new V2.Docs.Dogovora.Prilozhenie(_Prilozhenie);}
		}

		#region Счета, инвойс-проформы и платежные документы

		/// <summary>
		/// Поле документа "Счет, инвойс-проформа"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   SchetPredField { get { return new Kesco.Lib.Web.DocTypes.Field("1635"); } }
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
		public Kesco.Lib.Web.DocTypes.Field   PlatezhkiField { get { return new Kesco.Lib.Web.DocTypes.Field( "1636" ); } }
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

		public Kesco.Lib.Web.DocTypes.Field   KursField			{get{return new Kesco.Lib.Web.DocTypes.Field("1362");}}  //Курс
		public string _Kurs	{get{return GetPropData(KursField);}		set{SetProp(KursField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   FormulaDescrField			{get{return new Kesco.Lib.Web.DocTypes.Field("1361");}}  //описание формулы
		public string _FormulaDescr {get{return GetPropData(FormulaDescrField);}		set{SetProp(FormulaDescrField,value);}}


		#region Общие по позициям


		public decimal SummaOutNDSAll
		{
			get
			{
				decimal all=0;
				Position[] positions = Positions;
				foreach(Position pos in positions) all+=pos.SummaOutNDS;
				return all;
			}
		}

/*		public decimal SummaNDSAll
		{
			get
			{
				decimal all=0;
				Position[] positions = Positions;
				foreach(Position pos in positions) all+=pos.SummaNDS;
				return all;
			}
		}

		public decimal VsegoAll
		{
			get
			{
				decimal all=0;
				Position[] positions = Positions;
				foreach(Position pos in positions) all+=pos.Vsego;
				return all;
			}
		}
*/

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
					this._Zayavitel=dgv._Person1;
					this._ZayavitelRS=dgv._Sklad1;
					this._Narushitel=dgv._Person2;
					this._Dogovor=idDoc;
					break;
				case Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie:
					V2.Docs.Dogovora.Prilozhenie prl=new V2.Docs.Dogovora.Prilozhenie(idDoc);
					this._Currency = prl._Valyuta;
					this._Zayavitel=prl._Person1;
					this._ZayavitelRS=prl._Sklad1;
					this._Narushitel=prl._Person2;
					this._Dogovor=prl._Dogovor;
					this._Prilozhenie=idDoc;
					break;
				case Kesco.Lib.Web.DocTypes.DocType._Claim:
					Claim clm =new Claim(idDoc);
					this._Currency = clm._Currency;
					this._Zayavitel=clm._Zayavitel;
					this._ZayavitelRS=clm._ZayavitelRS;
					this._ZayavitelEml=clm._ZayavitelEml;
					this._Narushitel=clm._Narushitel;
					this._NarushitelEml=clm._NarushitelEml;
					this._Dogovor=clm._Dogovor;
					this._Prilozhenie=clm._Prilozhenie;
					break;
			}
		}


		public override void FillTransaction(V2.Transactions.Transaction tran)
		{
//			if (_DateProvodki.Length == 0)
//				throw new Kesco.Lib.Log.DetailedException("Ошибка создания фин. операций",
//					new Exception("Создание фин. операций по претензии невозможно, т.к. не указана дата подтверждения претензии"), false);

			if(DataUnavailable) return;

			StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
			if (col.Count==0) return;

			Position pos=null;
			V2.Transactions.Transaction trn=new V2.Transactions.Transaction( Kesco.Lib.Web.Entities.Entity.GetNewID());
			if (col.Count==1) trn=tran;
			for(int i=0;i<col.Count;i++)
			{
				pos=new Position(col[i]);
				if (pos.Unavailable) continue;

				trn._Type=Transactions.TransactionType._Fines;

				trn._Date=_Date;
//				trn._Date=_DateProvodki;

				trn._Currency = _Currency;
				if (_Dogovor.Length>0&&!Dogovor.Unavailable&&!Dogovor.DataUnavailable)
				{
					if (Dogovor._UE.Equals("1")) trn._Currency = "0";
					if (trn._Currency.Length==0) trn._Currency=Dogovor._Valyuta;
				}

				trn._PersonBefore=_Zayavitel;
				trn._PersonAfter=_Narushitel;
				trn._BusinessProjectBefore=trn._PersonBefore.Length>0?trn.PersonBefore._BProject:"";
				trn._BusinessProjectAfter=trn._PersonAfter.Length>0?trn.PersonAfter._BProject:"";

				trn._Description=_Description;

				//документы
				trn._DocDogovor=_Dogovor;
				trn._DocPrilozhenie=_Prilozhenie;

				trn._DocPodtverzhdenie=_ID;

				trn._Resource=pos._Resource;
				trn._Quantity=pos._Kolichestvo;
				trn._Summ=pos._SummaOutNDS;

				if (!trn._Currency.Equals("0"))
					trn.RecalcSummaRUR();
				else
				{
					trn._SummRUB =  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(trn._Summ.Length==0?"0":trn._Summ)
						*  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Kurs.Length==0?"1": _Kurs), 0);

					if (_Dogovor.Length>0&&!Dogovor.Unavailable&&!Dogovor.DataUnavailable)
						if (!Dogovor._Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
						{
							decimal d=V2.Resources.Currency.MoneyConverter(Dogovor._Valyuta,Kesco.Lib.Web.DataObjectModel.Env._RusCurrency,trn._SummRUB,trn.Date, 2);
							if(d==-1) throw new Exception("Невозможно определить рублёвую сумму акта для создания финоперации на дату " + (trn._Date.Length > 0? trn.Date.ToString("dd.MM.yyyy"):"[не указана дата документа]"));
							else trn._SummRUB= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, 0);
						}
				}

				if (i!=col.Count-1)
				{
					trn.Save();
					trn=new V2.Transactions.Transaction( Kesco.Lib.Web.Entities.Entity.GetNewID());
					if (i==col.Count-2) trn=tran;
				}
			}
		}

		#region TextHTML
		void Logotip_TD(StringBuilder sb)
		{
			sb.Append("<td><span id='REF1' contenteditable='false'>");
			if (_Zayavitel.Length>0)
				sb.Append("<img src='logotip.ashx?personid="+_Zayavitel+"'>");
			sb.Append("</span></td>");
		}


		void RW_Firm(StringBuilder sb)
		{
			sb.Append("<tr>");
			sb.Append("<td style='TEXT-INDENT: 20mm'>Просим Вас перечислить сумму штрафа по следующим реквизитам:</td>");
			sb.Append("</tr>");

			V2.Person.Card crd=Zayavitel.GetCard(_Date.Length>0?DateTime.Today:Date);
			string kpp="";
			if(crd!=null)
			{
				kpp=crd._Kpp;
			}

			sb.Append("<tr>");
			sb.Append("<td style='FONT-WEIGHT: bold; FONT-SIZE: 14px;TEXT-INDENT: 20mm;TEXT-DECORATION: underline'>Реквизиты&nbsp;");
			sb.Append(Zayavitel.GetShortName(_Date));
			sb.Append("</td>");
			sb.Append("</tr>");

			//ИНН, КПП
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE: 14px;TEXT-INDENT: 20mm;'>ИНН&nbsp;");
			sb.Append(Zayavitel._Inn);
			sb.Append(",  КПП&nbsp;");
			sb.Append(kpp);
			sb.Append("</td>");
			sb.Append("</tr>");

			//ОКПО, ОКВЭД
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE: 14px;TEXT-INDENT: 20mm;'>ОКПО&nbsp;");
			sb.Append(Zayavitel._Okpo);
			sb.Append(",   ОКВЭД");
			//sb.Append(Zayavitel.);
			sb.Append("</td>");
			sb.Append("</tr>");

			// Р/с
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE: 14px;TEXT-INDENT: 20mm;'>Р/с&nbsp;");
			sb.Append(Zayavitel._Rsp);
			sb.Append("</td>");
			sb.Append("</tr>");

			//К/с
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE: 14px;TEXT-INDENT: 20mm;'>К/с&nbsp;");
			sb.Append(Zayavitel._Ks);
			sb.Append(",  БИК&nbsp;&nbsp;");
			sb.Append(Zayavitel._Bik);
			sb.Append("</td>");
			sb.Append("</tr>");
		}


		void Adresat_TD(StringBuilder sb)
		{
			sb.Append("<td style='FONT-WEIGHT: bold; FONT-SIZE: 14px; WIDTH:40%'>");

			if (_NarushitelEml.Length>0)
				sb.Append(NarushitelEml.PersonNP_GetPostDatelPadeg(_Narushitel,_Date));
			sb.Append("&nbsp;");
			sb.Append(Narushitel.GetShortName(_Date));
			sb.Append("<br>");
			if (_NarushitelEml.Length>0)
				sb.Append(NarushitelEml.PersonNP_GetFIODadelPareg(Date));

			V2.Person.Card crd = Narushitel.GetCard(_Date.Length>0?DateTime.Today:Date);
			if (crd!=null)
			{
				sb.Append("<br>");
				sb.Append("Место нахождения: ");
				sb.Append(crd._Address);
			}

//			sb.Append("<td style='FONT-SIZE:14pt;FONT-WEIGHT: bold;'><span class='spnRQ' id='REF2' contenteditable='false'>");
//			if (_Ispolnitel.Length>0&&!Ispolnitel.Unavailable)
//			{
//				V2.Person.Card crd=Ispolnitel.GetCard(_Date.Length==0?DateTime.Today:Date);
//				if(crd!=null) sb.Append(crd.NameRus);
//			}
//			sb.Append("</span></td>");
//			sb.Append("</tr>");
//			sb.Append("<tr>");
//			sb.Append("<td style='FONT-SIZE:14pt;FONT-WEIGHT: bold;'><span class='spnRQ' id='REF3' contenteditable='false'>");
//			if (_IspolnitelEmployee.Length>0&&!IspolnitelEmployee.Unavailable
//				&&_Ispolnitel.Length>0&&_Date.Length>0)
//				sb.Append(IspolnitelEmployee.PersonNP_GetPostDatelPadeg(_Ispolnitel,_Date));
//			sb.Append("</span></td>");
//			sb.Append("</tr>");
//			sb.Append("<tr>");
//			sb.Append("<td style='FONT-SIZE:14pt;FONT-WEIGHT: bold;'><span class='spnRQ' id='REF5' contenteditable='false'>");
//			if (_IspolnitelEmployee.Length>0&&!IspolnitelEmployee.Unavailable)
//				sb.Append(IspolnitelEmployee.PersonNP_GetFIODadelPareg(_Date.Length==0?DateTime.Today:Date));
//			sb.Append("</span></td>");
			sb.Append("</td>");
		}


		void DateNumber_TD(StringBuilder sb)
		{
			sb.Append("<td valign='top' style='FONT-WEIGHT: bold; FONT-SIZE: 14px;'>Исх. №");
			sb.Append("<span align='center' style='WIDTH:30mm; BORDER-BOTTOM: black 1px solid;'>");
			sb.Append(this._Number);
			sb.Append("</span><br>");
			sb.Append("от ");
			sb.Append(this.Date.ToString("dd MMMM yyyy"));
			sb.Append("г.</td>");
		}


		void RWHeader(StringBuilder sb)
		{
			sb.Append("<tr>");
			sb.Append("<td>");
			sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
			sb.Append("<tr>");

			DateNumber_TD(sb);

			sb.Append("<td style='WIDTH:30%'>&nbsp;</td>");

			Adresat_TD(sb);
			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("</td>");
			sb.Append("</tr>");
		}


		void Footer_Sign(StringBuilder sb)
		{
			sb.Append("<tr>");
			sb.Append("<td>");
			sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
			sb.Append("<tr>");

			//Должность, организация

			sb.Append("<td style='width:10%'></td>");
			sb.Append("<td style='FONT-WEIGHT: bold; FONT-SIZE: 14px;width:30%;'>");
			sb.Append(ZayavitelEml.PersonNP_GetPostImenPadeg(_Zayavitel,_Date));
 			sb.Append("<br>");
			sb.Append(Zayavitel.GetShortName(_Date));
			sb.Append("</td>");

			sb.Append("<td style='width:30%'></td>");

			string iof="";
			V2.Person.CardN crd=(V2.Person.CardN)ZayavitelEml.GetCard(_Date.Length>0?DateTime.Today:Date);
			if (crd!=null)iof=crd._IofRus;
			else iof=ZayavitelEml._Name;

			sb.Append("<td style='FONT-WEIGHT: bold; FONT-SIZE: 14px;width:30%;'>");
			sb.Append(iof);
			sb.Append("</td>");

			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("</td>");
			sb.Append("</tr>");
		}


		void RW_Body1(StringBuilder sb)
		{
			sb.Append("<tr>");
			// Документ типа "Сделка" не должен отображаться на ПФ, а также контракт с номером, который "Пока не известен".
			if( Dogovor._Type != Kesco.Lib.Web.DocTypes.DocType._DogovorDeal && !( Dogovor._Type == Kesco.Lib.Web.DocTypes.DocType._DogovorKontrakt && Dogovor._Int7 != "" && Dogovor._Int7 != "0" ) )
			{
				sb.Append("<td style='TEXT-INDENT: 20mm'>В рамках ");
				sb.Append(Dogovor.NameRusFull.ToLower().Replace("договор ","договора "));
			}
			sb.Append("&nbsp;Вы обязаны уплатить нашей организации неустойку");
            /*			sb.Append("&nbsp;Вы обязаны уплатить нашей организации неустойку в размере ");
                        StringWriter w = new StringWriter(sb);
                        Kesco.Lib.Web.DataObjectModel.Web.V3.Page.RenderNumber(w,  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(VsegoAll),2,2," ");

                        sb.Append("&nbsp;&nbsp;(");
                        sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetNumberInWords((double)VsegoAll,2).ToLower().Trim());
                        sb.Append(")&nbsp;&nbsp;");
                        sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText((double)VsegoAll,_Currency));
            */
            sb.Append(".</td>");
			sb.Append("</tr>");
		}


		void RW_Body2(StringBuilder sb)
		{
			sb.Append("<tr>");
			sb.Append("<td style='TEXT-INDENT: 20mm'>При неполучении ответа на нашу претензию по истечении срока предусмотренного /п. ???/ договора, мы будем вынуждены обратиться с исковым заявлением в Арбитражный суд о принудительном взыскании с Вашей организации суммы штрафа, указанной в настоящей претензии. В случае несогласия со штрафом, указанным в настоящей претензии просим предоставить надлежащим образом заверенные копии документов ....");
			sb.Append("</td>");
			sb.Append("</tr>");
		}


		public string GetText()
		{
			//Проверка доступа
			if(	_Zayavitel.Length==0 || Zayavitel.Unavailable) return "Нет доступа к лицу заявителя.";
			if(	_Narushitel.Length==0 || Narushitel.Unavailable) return "Нет доступа к лицу нарушителя.";
			if(	_Dogovor.Length==0 || Dogovor.Unavailable) return "Нет доступа к договору.";

			string _sep="<tr><td>&nbsp;</td></tr>";

			StringBuilder sb=new StringBuilder();
			sb.Append("<div style='FONT-FAMILY: Times New Roman;'>");
			sb.Append("<table cellpadding='0' cellspacing='0' style='MARGIN-LEFT: 1cm; FONT-SIZE: 10pt; WIDTH: 18cm; BORDER-COLLAPSE: collapse;'>");

			Logotip_TD(sb);
			sb.Append(_sep);

			RWHeader(sb);
			sb.Append(_sep);

			//Претензия
			string name = "";

			if( _Name.Length > 0 ) name = _Name;
			else if( !Type.Unavailable ) name = Type.Name;
			else name = "ПРЕТЕНЗИЯ";

			sb.Append("<tr><td align='center' style='FONT-WEIGHT: bold; FONT-SIZE: 16px'>" + name.ToUpper() + "</td></tr>");
			sb.Append(_sep);

			//На сумму ... рублей
			sb.Append("<tr><td align='right' style='FONT-WEIGHT: bold; FONT-SIZE: 12px;'>На сумму&nbsp;&nbsp;");
            /*			StringWriter w = new StringWriter(sb);
                        Kesco.Lib.Web.DataObjectModel.Web.V3.Page.RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(VsegoAll),2,2," ");
                        sb.Append("&nbsp;&nbsp;");
                        sb.Append(Kesco.Lib.Web.DataObjectModel.NumberInWords.GetSeniorText((double)VsegoAll,_Currency).ToLower());
            */
            sb.Append("</td></tr>");

			sb.Append(_sep);
			RW_Body1(sb);
			sb.Append(_sep);
			sb.Append(_sep);
			sb.Append(_sep);
			sb.Append(_sep);

			RW_Firm(sb);
			RW_Body2(sb);

			sb.Append(_sep);
			sb.Append(_sep);
			sb.Append(_sep);
			sb.Append(_sep);
			sb.Append(_sep);

			Footer_Sign(sb);
			sb.Append("</table>");
			sb.Append("</div>");
			return sb.ToString();
		}
		#endregion

		public Claim(string id):base(id)
		{
			this._Type=Kesco.Lib.Web.DocTypes.DocType._Claim;
		}
	}
}
