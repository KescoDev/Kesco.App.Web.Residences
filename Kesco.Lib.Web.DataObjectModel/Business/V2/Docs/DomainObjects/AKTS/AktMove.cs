using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;
using Kesco.Lib.Web.Entities;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	/// <summary>
	/// Документ "Акт перемещения"
	/// </summary>
	public class AktMove: Doc
	{
		/// <summary>
		/// (Field) Тип перемещения
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field MovementType  { get { return new Kesco.Lib.Web.DocTypes.Field ("1708"); } }

		/// <summary>
		/// (string) Тип перемещения.
		/// 1 - Внутреннее перемещение.
		/// 2 - Отгрузка без передачи права собственности.
		/// </summary>
		public string _MovementType
		{
			get { return GetPropData(MovementType); }
			set { SetProp(MovementType,value); }
		}

		#region Организация
		public Kesco.Lib.Web.DocTypes.Field   OrganizationField			{get{return new Kesco.Lib.Web.DocTypes.Field("765");}}  //Организация
		public string _Organization	{get{return GetPropData(OrganizationField);}		set{SetProp(OrganizationField,value);}}
		public V2.Person Organization	{get{ return _Organization.Length==0?null:new V2.Person(_Organization);}}
		
		//Владелец ресурса дата
		public Kesco.Lib.Web.DocTypes.Field OrganizationDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1281");}}
		public string _OrganizationData {get{return GetPropData(OrganizationDataField);}	set{SetProp(OrganizationDataField,value);}}
		
		//Владелец ресурса окпо
		public Kesco.Lib.Web.DocTypes.Field OrganizationOKPOField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1283");}}
		public string _OrganizationOKPO {get{return GetPropData(OrganizationOKPOField);}	set{SetProp(OrganizationOKPOField,value);}}
		
		//Владелец ресурса расчетный счет
		public Kesco.Lib.Web.DocTypes.Field OrganizationRSField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1284");}}
		public string _OrganizationRS {get{return GetPropData(OrganizationRSField);}	set{SetProp(OrganizationRSField,value);}}
		public V2.Persons.Sklad2 OrganizationRS {get{return _OrganizationRS.Length==0?null:new V2.Persons.Sklad2(_OrganizationRS);}}

		//Владелец ресурса банковские реквизиты
		public Kesco.Lib.Web.DocTypes.Field OrganizationRSDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1285");}}
		public string _OrganizationRSData {get{return GetPropData(OrganizationRSDataField);}	set{SetProp(OrganizationRSDataField,value);}}

		
		#endregion

		#region Грузоотправитель
		public Kesco.Lib.Web.DocTypes.Field   GOField {get{return new Kesco.Lib.Web.DocTypes.Field("1286");}}  //ГО
		public string _GO	{get{return GetPropData(GOField);}		set{SetProp(GOField,value);}}
		public V2.Person GO	{get{ return _GO.Length==0?null:new V2.Person(_GO);}}

		//ГО дата
		public Kesco.Lib.Web.DocTypes.Field GODataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1287");}}
		public string _GOData {get{return GetPropData(GODataField);}	set{SetProp(GODataField,value);}}
		
		//ГО окпо
		public Kesco.Lib.Web.DocTypes.Field GOOKPOField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1304");}}
		public string _GOOKPO {get{return GetPropData(GOOKPOField);}	set{SetProp(GOOKPOField,value);}}
		
		//ГО расчетный счет
		public Kesco.Lib.Web.DocTypes.Field GORSField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1288");}}
		public string _GORS {get{return GetPropData(GORSField);}	set{SetProp(GORSField,value);}}
		public V2.Persons.Sklad2 GORS {get{return _GORS.Length==0?null:new V2.Persons.Sklad2(_GORS);}}

		//ГО банковские реквизиты
		public Kesco.Lib.Web.DocTypes.Field GORSDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1289");}}
		public string _GORSData {get{return GetPropData(GORSDataField);}	set{SetProp(GORSDataField,value);}}

		#endregion

		#region Грузополучатель
		public Kesco.Lib.Web.DocTypes.Field   GPField {get{return new Kesco.Lib.Web.DocTypes.Field("1290");}}  //ГП
		public string _GP	{get{return GetPropData(GPField);}		set{SetProp(GPField,value);}}
		public V2.Person GP	{get{ return _GP.Length==0?null:new V2.Person(_GP);}}

		//ГП дата
		public Kesco.Lib.Web.DocTypes.Field GPDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1291");}}
		public string _GPData {get{return GetPropData(GPDataField);}	set{SetProp(GPDataField,value);}}
		
		//ГП окпо
		public Kesco.Lib.Web.DocTypes.Field GPOKPOField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1305");}}
		public string _GPOKPO {get{return GetPropData(GPOKPOField);}	set{SetProp(GPOKPOField,value);}}
		
		//ГП расчетный счет
		public Kesco.Lib.Web.DocTypes.Field GPRSField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1292");}}
		public string _GPRS {get{return GetPropData(GPRSField);}	set{SetProp(GPRSField,value);}}
		public V2.Persons.Sklad2 GPRS {get{return _GPRS.Length==0?null:new V2.Persons.Sklad2(_GPRS);}}

		//ГП банковские реквизиты
		public Kesco.Lib.Web.DocTypes.Field GPRSDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1293");}}
		public string _GPRSData {get{return GetPropData(GPRSDataField);}	set{SetProp(GPRSDataField,value);}}
		#endregion

		#region Плательщик
		public Kesco.Lib.Web.DocTypes.Field   PlatelschikField			{get{return new Kesco.Lib.Web.DocTypes.Field("1307");}}  //Плательщик
		public string _Platelschik	{get{return GetPropData(PlatelschikField);}		set{SetProp(PlatelschikField,value);}}
		public V2.Person Platelschik	{get{ return _Platelschik.Length==0?null:new V2.Person(_Platelschik);}}
	
		
		//Плательщик дата
		public Kesco.Lib.Web.DocTypes.Field PlatelschikDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1295");}}
		public string _PlatelschikData {get{return GetPropData(PlatelschikDataField);}	set{SetProp(PlatelschikDataField,value);}}
		
		//Плательщик окпо
		public Kesco.Lib.Web.DocTypes.Field PlatelschikOKPOField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1306");}}
		public string _PlatelschikOKPO {get{return GetPropData(PlatelschikOKPOField);}	set{SetProp(PlatelschikOKPOField,value);}}
		
		//Плательщик расчетный счет
		public Kesco.Lib.Web.DocTypes.Field PlatelschikRSField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1296");}}
		public string _PlatelschikRS {get{return GetPropData(PlatelschikRSField);}	set{SetProp(PlatelschikRSField,value);}}
		public V2.Persons.Sklad2 PlatelschikRS {get{return _PlatelschikRS.Length==0?null:new V2.Persons.Sklad2(_PlatelschikRS);}}

		//Плательщик банковские реквизиты
		public Kesco.Lib.Web.DocTypes.Field PlatelschikRSDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1297");}}
		public string _PlatelschikRSData {get{return GetPropData(PlatelschikRSDataField);}	set{SetProp(PlatelschikRSDataField,value);}}
		#endregion
		
		#region ТранспортныйРаздел

		public Kesco.Lib.Web.DocTypes.Field   DoverennostField			{get{return new Kesco.Lib.Web.DocTypes.Field("1298");}}  //Doverennost
		public string _Doverennost	{get{return GetPropData(DoverennostField);}		set{SetProp(DoverennostField,value);}}
	
		public Kesco.Lib.Web.DocTypes.Field   VoditelField			{get{return new Kesco.Lib.Web.DocTypes.Field("1299");}}  //Voditel
		public string _Voditel	{get{return GetPropData(VoditelField);}		set{SetProp(VoditelField,value);}}
	
		public Kesco.Lib.Web.DocTypes.Field   AvtomobilField			{get{return new Kesco.Lib.Web.DocTypes.Field("1300");}}  //Avtomobil
		public string _Avtomobil	{get{return GetPropData(AvtomobilField);}		set{SetProp(AvtomobilField,value);}}
	
		public Kesco.Lib.Web.DocTypes.Field   AvtomobilNomerField			{get{return new Kesco.Lib.Web.DocTypes.Field("1301");}}  //AvtomobilNomer
		public string _AvtomobilNomer	{get{return GetPropData(AvtomobilNomerField);}		set{SetProp(AvtomobilNomerField,value);}}
	
		public Kesco.Lib.Web.DocTypes.Field   PritsepNomerField			{get{return new Kesco.Lib.Web.DocTypes.Field("1302");}}  //PritsepNomer
		public string _PritsepNomer	{get{return GetPropData(PritsepNomerField);}		set{SetProp(PritsepNomerField,value);}}
	
		#endregion
		
		#region Прайс-лист

        public DocTypes.Field PriceField { get { return new Kesco.Lib.Web.DocTypes.Field("1348"); } }  // Прайс-лист
		public string _Price
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(PriceField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(PriceField._ID);
				if(value.Length>0) AddBaseDoc(value,PriceField._ID);
			}
		}

		public Dogovora.PriceList Price {get{ return _Price.Length==0?null:new Dogovora.PriceList(_Price);}}

		#endregion

        /// <summary>
        ///  Поле заявка на приобретение МТР
        /// </summary>
        public DocTypes.Field MtrField { get { return new DocTypes.Field("1804"); } }  // Заявка на приобретение МТР

        /// <summary>
        ///  ID Заявка на приобретение МТР 
        /// </summary>
        public string _Mtr
        {
            get
            {
                StringCollection col = ConvertExtention.Convert.Str2Collection(_GetBaseDocs(MtrField._ID));
                return col.Count > 0 ? col[0] : "";
            }
            set
            {
                RemoveAllBaseDocs(MtrField._ID);
                if (value.Length > 0) AddBaseDoc(value, MtrField._ID);
            }
        }


		#region Склады
		public string _SkladFrom 
		{
			get
			{
				if(_Positions.Length>0)
					return Positions[0]._SkladFrom;
				else
					return "";
			}	
		}
		public V2.Persons.Sklad2 SkladFrom {get{return _SkladFrom.Length==0?null:new V2.Persons.Sklad2(_SkladFrom);}}

		public string _SkladTo 
		{
			get
			{
				if(_Positions.Length>0)
					return Positions[0]._SkladTo;
				else
					return "";
			}	
		}
		public V2.Persons.Sklad2 SkladTo {get{return _SkladTo.Length==0?null:new V2.Persons.Sklad2(_SkladTo);}}
		#endregion

		
		public string _Pos0	
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);

				if ( col.Count < 1 ) 
					InitPositions(col);
				
				return col[0];
			}
		}

		public MRIS.MRIS Pos0 { get { return new MRIS.MRIS(_Pos0); } }

		protected void InitPositions(StringCollection col)
		{			
			if ( col == null || col.Count == 0 )
			{
				MRIS.MRIS sl = new MRIS.MRIS(Kesco.Lib.Web.Entities.Entity.GetNewID());
				col.Add(sl._ID);
			}
			else if ( col.Count > 1 )
			{
				string s = col[0];
				col.Clear(); 
				col.Add(s);
			}
			
			_Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		#region Подписанты
		public Kesco.Lib.Web.DocTypes.Field SignRazreshilFioField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1381");}}
		public string _SignRazreshilFio {get{return GetPropData(SignRazreshilFioField);}	set{SetProp(SignRazreshilFioField,value);}}
		public Kesco.Lib.Web.DocTypes.Field SignRazreshilPostField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1382");}}
		public string _SignRazreshilPost {get{return GetPropData(SignRazreshilPostField);}	set{SetProp(SignRazreshilPostField,value);}}
	
		public Kesco.Lib.Web.DocTypes.Field SignBuhFioField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1612");}}
		public string _SignBuhFio {get{return GetPropData(SignBuhFioField);}	set{SetProp(SignBuhFioField,value);}}
		public Kesco.Lib.Web.DocTypes.Field SignBuhPostField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1613");}}
		public string _SignBuhPost {get{return GetPropData(SignBuhPostField);}	set{SetProp(SignBuhPostField,value);}}

		public Kesco.Lib.Web.DocTypes.Field SignOtpustilFioField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1614");}}
		public string _SignOtpustilFio {get{return GetPropData(SignOtpustilFioField);}	set{SetProp(SignOtpustilFioField,value);}}
		public Kesco.Lib.Web.DocTypes.Field SignOtpustilPostField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1615");}}
		public string _SignOtpustilPost {get{return GetPropData(SignOtpustilPostField);}	set{SetProp(SignOtpustilPostField,value);}}
		
		public Kesco.Lib.Web.DocTypes.Field SignPoluchilFioField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1616");}}
		public string _SignPoluchilFio {get{return GetPropData(SignPoluchilFioField);}	set{SetProp(SignPoluchilFioField,value);}}
		public Kesco.Lib.Web.DocTypes.Field SignPoluchilPostField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1617");}}
		public string _SignPoluchilPost {get{return GetPropData(SignPoluchilPostField);}	set{SetProp(SignPoluchilPostField,value);}}
		

		#endregion

		public void GetItogoKol(out string Kolichestvo,out string KolichestvoUpakovka)
		{
			Kolichestvo="";
			KolichestvoUpakovka="";
			double kol = 0d,
				kolUpakovka = 0d;
			string _Unit = "",
				_Upakovka = "";
			bool countUpakovka=true;
			bool countKol=true;

			foreach(MRIS.MRIS pos in Positions)
			{
				if(pos._Unit.Length==0 || pos._Kolichestvo.Length==0 || pos._Resource.Length==0 )// || pos._Upakovka.Length==0
					continue;

				_Unit=_Unit.Length==0?pos._Unit:_Unit;
				if(!_Unit.Equals(pos._Unit))
				{
					kol=0d;
					countKol=false;
				}
				
				if(countKol)
					kol+=pos.Kolichestvo;


				if(pos._Upakovka.Length==0) 
				{
					kolUpakovka=0d;
					countUpakovka=false;
				}

				if(countUpakovka)
				{
					_Upakovka=_Upakovka.Length==0?pos.Upakovka._Unit:_Upakovka;
					if(_Upakovka.Equals(pos.Upakovka._Unit))
						kolUpakovka+=pos.KolichestvoUpakovka;
					else
					{
						kolUpakovka=0d;
						countUpakovka=false;
					}
				}

				
			}
			if ( kol != 0d )
				Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(kol, 0);
			if ( kolUpakovka != 0d )
				KolichestvoUpakovka = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(kolUpakovka, 0);
		}

		public decimal GetItogoSumma()
		{
			if(this._Price.Length==0 || Price.Unavailable || Price.DataUnavailable) 
				return 0m;

			decimal rez=0m;
			foreach(MRIS.MRIS pos in Positions)
			{
				foreach(Dogovora.PriceListPosition pp in Price.Positions)
					if(pp._Resource.Equals(pos._Resource) && pos._Unit.Length>0 && pos._Kolichestvo.Length>0 )
					{
						rez+=Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pp._Price) *  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Kolichestvo) * System.Convert.ToDecimal(pp.Resource.ConvertionCoefficient(pp.Unit,pos.Unit));
						break;
					}
			}
			return rez;
		}

		
		#region Position
		public string _Positions
		{
			get { return GetProp("positions", new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions)); }
			set { SetProp("positions", value); }
		}

		public MRIS.MRIS[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				MRIS.MRIS[] arr = new MRIS.MRIS[col.Count];
				for ( int i = 0; i < col.Count; i++ )
					arr[i] = new MRIS.MRIS(col[i]);
				return arr;
			}
		}

		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента="+_ID,dt);
			
			MRIS.MRIS n;
			StringCollection col=new StringCollection();
			
			for(int i=0;i<dt.Rows.Count;i++)
			{
				n=new MRIS.MRIS (dt.Rows[i]["КодДвиженияНаСкладе"].ToString());
				n.Populate(dt.Rows[i],MRIS.MRIS.DefaultMapping);

				col.Add(n._ID);				
			}	
			
			props["positions"]=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}
		
		public void ReloadPositions()
		{
			props.Remove("positions");
			props.Remove("@positions");

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwДвиженияНаСкладах (nolock)  WHERE КодДокумента="+_ID,dt);
			
			MRIS.MRIS n;
			StringCollection col=new StringCollection();
			
			for(int i=0;i<dt.Rows.Count;i++)
			{
				n=new MRIS.MRIS (dt.Rows[i]["КодДвиженияНаСкладе"].ToString());
				//n.Populate(dt.Rows[i],MRIS.MRIS.DefaultMapping);
				
				n._Kolichestvo = GetCellValue(dt.Rows[i],"Количество");
				n._Unit = GetCellValue(dt.Rows[i],"КодЕдиницыИзмерения");
				n._Resource = GetCellValue(dt.Rows[i],"КодРесурса");
				n._Delivery = GetCellValue(dt.Rows[i],"КодОтправкиВагона");
				n._Upakovka = GetCellValue(dt.Rows[i],"КодУпаковки");

				col.Add(n._ID);				
			}	
			
			props["positions"]=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public void FillFromDoc(string idDoc)
		{
			if(idDoc==null || !System.Text.RegularExpressions.Regex.IsMatch(idDoc,"^\\d+$"))
				return;

			V2.Docs.Doc d=new Doc(idDoc);
			if(d.Unavailable || d.DataUnavailable)
				return;

			V2.Docs.MRIS.MRIS p;
			StringCollection col = new StringCollection(); 

			switch (d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._ActPPT:
					AktMove akt=new AktMove(idDoc);
					this._MovementType			= akt._MovementType;
					this._Date=akt._Date;
					this._Organization=akt._Organization;
					this._OrganizationData=akt._OrganizationData;
					this._OrganizationOKPO=akt._OrganizationOKPO;
					this._OrganizationRS=akt._OrganizationRS;
					this._OrganizationRSData=akt._OrganizationRSData;

					this._GO=akt._GO;
					this._GOData=akt._GOData;
					this._GOOKPO=akt._GOOKPO;
					this._GORS=akt._GORS;
					this._GORSData=akt._GORSData;
					
					this._GP=akt._GP;
					this._GPData=akt._GPData;
					this._GPOKPO=akt._GPOKPO;
					this._GPRS=akt._GPRS;
					this._GPRSData=akt._GPRSData;

					this._Platelschik=akt._Platelschik;
					this._PlatelschikData=akt._PlatelschikData;
					this._PlatelschikOKPO=akt._PlatelschikOKPO;
					this._PlatelschikRS=akt._PlatelschikRS;
					this._PlatelschikRSData=akt._PlatelschikRSData;

					this._Doverennost=akt._Doverennost;
					this._Voditel=akt._Voditel;
					this._Avtomobil=akt._Avtomobil;
					this._AvtomobilNomer=akt._AvtomobilNomer;
					this._PritsepNomer=akt._PritsepNomer;

					this._Price=akt._Price;

					this._SignRazreshilFio=akt._SignRazreshilFio;
					this._SignRazreshilPost=akt._SignRazreshilPost;
					this._SignBuhFio=akt._SignBuhFio;
					this._SignBuhPost=akt._SignBuhPost;
					this._SignOtpustilFio=akt._SignOtpustilFio;
					this._SignOtpustilPost=akt._SignOtpustilPost;
					this._SignPoluchilFio=akt._SignPoluchilFio;
					this._SignPoluchilPost=akt._SignPoluchilPost;

					foreach(MRIS.MRIS pos in akt.Positions)
					{
						p=new V2.Docs.MRIS.MRIS(Kesco.Lib.Web.Entities.Entity.GetNewID());
						p.LongLiver=true;
						p._SkladFrom=pos._SkladFrom;
						p._SkladTo=pos._SkladTo;
						p._Resource=pos._Resource;
						p._ResourceLat=pos._ResourceLat;
						p._ResourceRus=pos._ResourceRus;
						p._Unit=pos._Unit;
						p._Upakovka=pos._Upakovka;
						p._Kolichestvo=pos._Kolichestvo;
						p._Country=pos._Country;
						p._GTD=pos._GTD;
						p._MCoef=pos._MCoef;
						p._TypeTransaction=pos._TypeTransaction;
						p._Order=pos._Order;
						p._DocumentType=pos._DocumentType;
						p._Document=this._ID;

						col.Add(p._ID);
					}
					this._Positions=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
					break;

				case Kesco.Lib.Web.DocTypes.DocType._RWKvitanciya: 
					V2.Docs.Shipment.RWKvitanciya docRWK=new V2.Docs.Shipment.RWKvitanciya(idDoc);
					if(docRWK._SZ.Length==0 || docRWK.SZ.Unavailable)
					{
					}
					else
					{
						this._Organization=docRWK.SZ._Firm;

						foreach(V2.Docs.Deliveries.Delivery ship in docRWK.Deliveries)
						{
							
							p=new V2.Docs.MRIS.MRIS(Kesco.Lib.Web.Entities.Entity.GetNewID());
							p.LongLiver=true;
							p._Resource=ship._Resource;
							p._Unit=ship._Unit;
							p._Kolichestvo=ship._Kolichestvo;
							col.Add(p._ID);
						}
						this._Positions=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

					}
					break;
			}
		}

		public MRIS.MRIS FindPositionByID(string id)
		{
			MRIS.MRIS m = null;

			foreach(MRIS.MRIS mt in Positions)
			{
				if(mt._ID==id)
				{
					m = mt;
					break;
				}
			}
			return m;
		}

		public void CancelLastPostions()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._Positions);
			if(col.Count>0)
			{
				int last = col.Count-1;
				string s = col[last];
				
				if(int.Parse(s)<0)
				{
					col.RemoveAt(last);
				}
			}
			this._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public void FillPositionsByGuid(Guid guid, bool add)
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(string.Format( @"
SELECT ovv.*, res.РесурсРус, res.РесурсЛат FROM ОтправкаВагоновВыгрузка ovv
	INNER JOIN Справочники.dbo.Ресурсы res ON res.КодРесурса = ovv.КодРесурса
WHERE ovv.guid='{0}'",guid.ToString()),dt);
			
			MRIS.MRIS n;
			StringCollection col=new StringCollection();
			
			for(int i=0;i<dt.Rows.Count;i++)
			{
				DataRow row = dt.Rows[i];

				n = new MRIS.MRIS(Kesco.Lib.Web.Entities.Entity.GetNewID());
				n._Delivery = row["КодОтправкиВагона"].ToString();
				n._Resource = row["КодРесурса"].ToString();
				n._ResourceRus = row["РесурсРус"].ToString();
				n._ResourceLat = row["РесурсЛат"].ToString();
				n._Kolichestvo = row["Количество"].ToString();
				n._Unit = row["КодЕдиницыИзмерения"].ToString();
				n.LongLiver = true;

				col.Add(n._ID);
			}
			if ( add )
				this._Positions = this._Positions + "," + Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			else
			this._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			
			Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar(string.Format("DELETE FROM ОтправкаВагоновВыгрузка WHERE guid='{0}'",guid.ToString()));
		}

		#endregion

		public override void FillTransaction(Transaction tran)
		{

//			SqlCommand cm = new SqlCommand("sp_ТранзакцииПоДокументу_Ins_АктПеремещения");
//			cm.CommandType = CommandType.StoredProcedure;
//			cm.Parameters.Add("@КодДокумента", this._ID);
//			cm.Connection = new SqlConnection(Settings.DS_document);
//			try
//			{
//				cm.Connection.Open();
//				cm.ExecuteNonQuery();
//			}
//			catch ( Exception ex )
//			{
//				throw ex;
//			}
//			finally
//			{
//				cm.Connection.Close();
//			}

			#region C#-версия создания финопераций
			base.FillTransaction();

			StringCollection col=null;
			
			Transaction trn=new Transaction("-1");
			if(!DataUnavailable)
			{
				V2.Docs.MRIS.MRIS mrisTran=null;

				col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);

				if ( col.Count == 0 )
					return;

				if ( col.Count == 1 )
					trn = tran;

				for(int i=0;i<col.Count;i++) 
				{
					mrisTran=new MRIS.MRIS(col[i]);
					if ( mrisTran.Unavailable )
						continue;

					trn._Type=Transactions.TransactionType._Peremeschenie;
					trn._Date=_Date; 

					trn._DocPodtverzhdenie=_ID;
				    trn._DocOsnovaniye = _Mtr;

					trn._PersonBefore=_Organization; 
					trn._PersonAfter=_Organization;
					if ( !Organization.Unavailable )
						trn._BusinessProjectBefore =
							trn._BusinessProjectAfter = Organization._BProject;
					
					
					trn._Description=_Description;

					trn._Summ = "0";
					trn._SummRUB = "0";
					trn._Currency = "183";

					trn._StoreBefore=mrisTran._SkladFrom;
					trn._StoreAfter=mrisTran._SkladTo; 
					trn._Resource=mrisTran._Resource;

					trn._Quantity=Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(mrisTran.Kolichestvo / mrisTran.Resource.ConvertionCoefficient(mrisTran.Unit, mrisTran.Resource.Unit), 0);
					
									 
					if (i!=col.Count-1)
					{
						trn.Save();
						trn=new Transaction("-1");
						if ( i == col.Count - 2 )
							trn = tran;
					}
				}
			}
			#endregion
		}

		#region Сохранение позиций
		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			w.Write("\nDECLARE @moveID int");

			StringCollection del;
			StringCollection ins;
	
			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);	 //inserted			

			foreach(string _pos in del)
			{
				if(!ins.Contains(_pos))
				{
					RenderCmdTextSaveNaborDelete(w,"",_pos);
					RenderCmdTextSaveMoveDelete(w,_pos);
				}
			}
		
			if (ins.Count>0) RenderCmdTextSaveAktMove(w);

			foreach(string _pos in ins)
			{
				if(del.Contains(_pos)) RenderCmdTextSaveMoveUpdate(w,_pos);
				//else RenderCmdTextSaveMoveInsert(w,_pos);
				RenderCmdTextSaveNabors(w,_pos);
			}
		}
		private void RenderCmdTextSaveAktMove(TextWriter w)
		{
			StringBuilder str = new StringBuilder();
			foreach(MRIS.MRIS m in Positions)
			{
				if(m.ID<0)
				{		
					str.AppendFormat("SELECT {0},{1},{2},{3},{4},{5},	{6},{7},{8},{9},{10}, {11} UNION ALL ",
						"@id",
						m._SkladTo.Length > 0 ? m._SkladTo : "NULL",
						m._SkladFrom.Length > 0 ? m._SkladFrom : "NULL",
						m._Resource.Length > 0 ? m._Resource : "NULL",
						Entity.GetSqlLiteral(m._ResourceLat),
						Entity.GetSqlLiteral(m._ResourceRus),

						m._Kolichestvo.Length > 0 ? m._Kolichestvo.Replace(',','.') : "NULL",
						m._Unit.Length > 0 ? m._Unit : "NULL",
						V2.Transactions.TransactionType._Peremeschenie
						,m._Delivery.Length > 0 ? m._Delivery : "NULL"
						,m._Upakovka.Length > 0 ? m._Upakovka : "NULL"
						,m._DateMove.Length > 0 ? Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( m.DateMove ) : Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( this.Date )
						);
				}
			}
			if(str.Length>0)
			{
				w.Write(@"
INSERT vwДвиженияНаСкладах(
	КодДокумента,
	КодСкладаПолучателя,
	КодСкладаОтправителя,
	КодРесурса,
	РесурсЛат,
	РесурсРус,

	Количество,
	КодЕдиницыИзмерения,
	ТипТранзакции,
	КодОтправкиВагона,
	КодУпаковки,
	ДатаДвижения )"
					);

				w.Write(str.ToString().Substring(0,str.Length-10));
			}
		}


		void RenderCmdTextSaveMoveUpdate(StringWriter w, string _move)
		{
			int n=0; int colpos=-1; int pos = w.GetStringBuilder().Length;

			w.Write("\nSET @moveID=" + _move);

			w.Write("\nUPDATE vwДвиженияНаСкладах SET");
			RenderCmdTextSaveMoveInsertUpdateParameters(w,ref colpos, ref n, _move);
			w.Write("\nWHERE КодДвиженияНаСкладе="+_move);
			RenderCmdTextOnError(w); 
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}

		void RenderCmdTextSaveMoveDelete(StringWriter w, string _move)
		{
			w.Write("\nDELETE vwДвиженияНаСкладах WHERE КодДвиженияНаСкладе="+_move);
			RenderCmdTextOnError(w); 
			modifiedCounter++;
		}

		void RenderCmdTextSaveMoveInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _move)
		{
			MRIS.MRIS move = new MRIS.MRIS (_move);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");
			if(move.IsPropModified("skladto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСкладаПолучателя",move._SkladTo);
			if(move.IsPropModified("skladfrom"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодСкладаОтправителя",move._SkladFrom);
			if(move.IsPropModified("resource"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",move._Resource);
			if(move.IsPropModified("resourcerus"))		RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсРус",move._ResourceRus,"st");
			if(move.IsPropModified("resource") || move.IsPropModified("resourcelat"))		RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсЛат",move._ResourceLat,"st");
			if(move.IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",move._Kolichestvo.Replace(',','.'));
			if(move.IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",move._Unit);
			if(move.IsPropModified("upk"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодУпаковки",move._Upakovka);
			if(move.IsPropModified("ttr"))				RenderCmdTextParameter(w,ref colpos,ref n,	"ТипТранзакции",move._TypeTransaction);
			if(move.IsPropModified("gtd"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодТаможеннойДекларации",move._GTD);
			if(move.IsPropModified("country"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтраныПроисхождения",move._Country);
			if(move.IsPropModified("mcoef"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Коэффициент",move._MCoef);
			//if(move.IsPropModified("mbrutto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"МассаБрутто",move._MBrutto);
			if(move.IsPropModified("shipment"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодОтправкиВагона",move._Delivery);
			if (move.IsPropModified("datemove"))		RenderCmdTextParameter(w, ref colpos, ref n,"ДатаДвижения", (move._DateMove.Length > 0 ? move._DateMove : this._Date), "dt");

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}

		#endregion

		#region Работа с наборами
		void RenderCmdTextSaveNabors(StringWriter w,string _move)
		{
			StringCollection del;
			StringCollection ins;
	
			MRIS.MRIS move=new MRIS.MRIS(_move);
			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._NaborsOriginal); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._Nabors);	 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))				
					RenderCmdTextSaveNaborDelete(w,_pos);					
				
			foreach(string _pos in ins)			
				if ( del.Contains(_pos) )
					RenderCmdTextSaveNaborUpdate(w,_pos);
				else
					RenderCmdTextSaveNaborInsert(w,_pos);
		}

		void RenderCmdTextSaveNaborInsert(StringWriter w, string _Nabor)
		{

			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;
			
			w.Write("\nINSERT Наборы(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
			w.Write(")");
			RenderCmdTextOnError(w); 		

			if ( n > 0 )
				modifiedCounter += n;
			else
				w.GetStringBuilder().Length = pos;

		}

		void RenderCmdTextSaveNaborUpdate(StringWriter w, string _Nabor)
		{			

			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;
			
			w.Write("\nUPDATE Наборы SET");
			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
			w.Write("\nWHERE КодНабора="+_Nabor);
			RenderCmdTextOnError(w); 

			if ( n == 0 )
				w.GetStringBuilder().Length = pos; //отменяем чего записали
			else
				modifiedCounter += n;
		}

		void RenderCmdTextSaveNaborDelete(StringWriter w, string _Nabor)
		{
			RenderCmdTextSaveNaborDelete(w,_Nabor,"");
		}

		void RenderCmdTextSaveNaborDelete(StringWriter w, string _Nabor, string _move)
		{

			if (_move.Length>0)
			{
				w.Write("\nSET @moveID="+_move);
				w.Write("\nDELETE Наборы WHERE КодДвиженияСоСклада=@moveID");
			}
			else
				w.Write("\nDELETE Наборы WHERE КодНабора="+_Nabor);

			RenderCmdTextOnError(w); 
			modifiedCounter++;
		}

		void RenderCmdTextSaveNaborInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _Nabor)
		{	
			
			MRIS.Nabor Nabor = new MRIS.Nabor (_Nabor);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДвиженияСоСклада","@moveID");
			if ( Nabor.IsPropModified("moveto") )
				RenderCmdTextParameter(w, ref colpos, ref n, "КодДвиженияНаСклад",Nabor._MoveTo);

			//	if(Nabor.IsPropModified("movefrom"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодДвиженияСоСклада",Nabor._MoveFrom);
			if ( Nabor.IsPropModified("kol") )
				RenderCmdTextParameter(w, ref colpos, ref n, "Количество", Nabor._Kolichestvo);			
		
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}
	
		#endregion

		public AktMove(string id):base(id)
		{
			_Type=Kesco.Lib.Web.DocTypes.DocType._ActPPT;
		}
	}
}
