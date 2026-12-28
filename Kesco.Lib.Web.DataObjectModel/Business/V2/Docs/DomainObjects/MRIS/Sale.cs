using System.Data;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.MRIS
{
	public class Sale : MRIS, V2.Docs.ITradePosition
	{
		public const string _tableName="vwДвиженияНаСкладах";
		public const string _pkName="КодДвиженияНаСкладе";


		public string _IDPos		{get{return _ID;}}
		public string _CostOutNDS	{get{return GetProp("costoutnds");} set{ SetProp("costoutnds",value);}}
		public string _StavkaNDS	{get{return GetProp("stavkands");} set{ SetProp("stavkands",value);}}
		public string _Aktsiz		{get{return GetProp("aktsiz");} set{ SetProp("aktsiz",value);}}
		public string _SummaNDS		{get{return GetProp("summands");} set{ SetProp("summands",value);}}
		public string _SummaOutNDS	{get{return GetProp("summaoutnds");} set{ SetProp("summaoutnds",value);}}
		public string _Vsego		{get{return GetProp("vsego");} set{ SetProp("vsego",value);}}


		public decimal CostOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_CostOutNDS);}}
		public StavkaNds StavkaNDS	{get{return _StavkaNDS.Length==0?null:new StavkaNds(_StavkaNDS);}}
		public decimal SummaNDS		{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaNDS);}}
		public decimal SummaOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaOutNDS);}}
		public decimal Vsego		{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Vsego);}}


		public void Recalc(Lib.Web.DataObjectModel.Web.V3.Page page, string oldValue, string inx, string name, string whatDo, int scale)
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

			int scaleKol = ( _Resource.Length > 0 ? Resource.GetScale4Unit(_Unit, 3) : 3 );

			double d_kol=(_Kolichestvo.Length>0&&!_Kolichestvo.Equals("0"))?Kolichestvo:1;
			_Kolichestvo= Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(d_kol, scaleKol);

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
						_costOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS/d_kol),4);
					_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_costOutNDS*d_kol),2);
					if (_StavkaNDS.Length!=0)_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);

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
								page.V3CS_Alert("В результате округления были слегка завышены налоги."); 
							}
							else
							{
								_vsego = _summaOutNDS +_summaNDS;
								page.V3CS_Alert("В результате округления была изменено значение Всего."); 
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
						page.V3CS_Alert("Округление прошло не удачно."); 
					}		
					break;
				case 81: // перерасчет обратно Всего
					_vsego= _summaOutNDS+_summaNDS;

					break;
				case 83: // принудительное задание Всего
					_vsego= Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego,2);
					break;
			}

			_CostOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_costOutNDS, scale * 2), scale * 2);
			_SummaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS, scale), scale);
			_SummaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS, scale), scale);
			_Vsego= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego, scale), scale);
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwДвиженияНаСкладах (nolock) WHERE КодДвиженияНаСкладе="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],MRIS.DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		protected override void RenderCmdTextSave(StringWriter w)
		{
			w.Write("\nDECLARE  @id int");

			if(New)
				RenderCmdTextInsert(w);
			else
			{
				w.Write("\nSET  @id={0}",_ID);
				RenderCmdTextUpdate(w);
			}
			w.Write("\n\nSELECT @id");
		}


		public override void RenderCmdTextDelete(StringWriter w)
		{
			w.Write("DELETE {0} WHERE КодДвиженияНаСкладе="+_ID, Sale._tableName);
		}

		protected override void RenderCmdTextInsert(StringWriter w)
		{
			RenderCmdTextInsert (w, Sale._tableName);
		}

		protected override void RenderCmdTextUpdate(StringWriter w)
		{
			RenderCmdTextUpdate(w, Sale._tableName,Sale._pkName);
		}

		protected override void RenderCmdTextInsertUpdateParameters(StringWriter w, ref int colpos, ref int n)
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			if (New) RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента",_Document);
			if(IsPropModified("ttr"))				RenderCmdTextParameter(w,ref colpos,ref n,	"ТипТранзакции",_TypeTransaction);

			if(IsPropModified("skladfrom"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСкладаОтправителя",_SkladFrom);
			if(IsPropModified("skladto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСкладаПолучателя",_SkladTo);

			if(IsPropModified("resource"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",_Resource);
			if(IsPropModified("resourcerus"))		RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсРус",_ResourceRus,"st");
			if(IsPropModified("resourcelat"))		RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсЛат",_ResourceLat,"st");
			if(IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",_Kolichestvo);
			if(IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",_Unit);
			if(IsPropModified("mcoef"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Коэффициент",_MCoef);

			if(IsPropModified("upk"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодУпаковки",_Upakovka);
			//if(IsPropModified("mbrutto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"МассаБрутто",_MBrutto);
			if(IsPropModified("costoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"ЦенаБезНДС",_CostOutNDS);
			if(IsPropModified("stavkands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтавкиНДС",_StavkaNDS);
			if(IsPropModified("aktsiz"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Акциз",_Aktsiz);
			if(IsPropModified("summands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(SummaNDS, 2), 2));
			if(IsPropModified("summaoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаБезНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(SummaOutNDS, 2), 2));
			if(IsPropModified("vsego"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Всего", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Vsego, 2), 2));
			if(IsPropModified("country"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтраныПроисхождения",_Country);
			if(IsPropModified("gtd"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодТаможеннойДекларации",_GTD);
			if(IsPropModified("shipment"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодОтправкиВагона",_Delivery);
		
			if (_Order.Length==0&&New)
			{
				V2.Docs.Doc d=new Doc(_Document);
				if (!d.Unavailable&&!d.DataUnavailable&&d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
				{
					V2.Docs.SCH.Nakladnaya ttn=new Nakladnaya(_Document);
					_Order=(ttn.MaxOrder_Mris+1).ToString();
					RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",_Order);
				}
			}

			RenderCmdTextParameter(w,ref colpos,ref n,	"ДатаДвижения", (_DateMove.Length > 0 ? _DateMove : Document._Date ), "dt" );
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee);	//добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");		//добавляем всегда

			if (New) n-=1;
			n-=2;
		}


		public Sale(string id):base(id)
		{
		}
	}
}
