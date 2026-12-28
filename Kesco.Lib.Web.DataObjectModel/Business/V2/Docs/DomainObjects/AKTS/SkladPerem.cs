using System;
using System.Xml;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	/// <summary>
	/// Summary description for перемещение между складами.
	/// </summary>
	public class SkladPerem:Doc
	{
		public SkladPerem(string id):base(id){this._Type="2297";}

		
/*		
КодПоляДокумента	ПолеДокумента
765		Организация
1281	Реквизиты организации
1283	ОКПО организации
1284	Р/C организации
1285	Банковские реквизиты организации

1286	Грузоотправитель
1287	Реквизиты грузоотправителя
1304	ОКПО грузоотправителя
1288	Р/С грузотправителя
1289	Банковские реквизиты грузоотправителя

1290	Грузополучатель
1291	Реквизиты грузополучателя
1305	ОКПО грузополучателя
1292	Р/C грузополучателя
1293	Банковские реквизиты грузополучателя

1294	Плательщик
1295	Реквизиты плательщика
1306	ОКПО плательщика
1296	Р/С плательщика
1297	Банковские реквизиты плательщика

825		ДвиженияНаСкладах

1298	Доверенность
1299	Водитель
1300	Автомобиль
1301	Номер автомобиля
1302	Номер прицепа
*/
		

		#region ResourceOwner
		/*		
		КодПоляДокумента	ПолеДокумента
		765		Организация
		1281	Реквизиты организации
		1283	ОКПО организации
		1284	Р/C организации
		1285	Банковские реквизиты организации
		*/

		//Владелец ресурса
		public Kesco.Lib.Web.DocTypes.Field ResourceOwnerField  {get{return new Kesco.Lib.Web.DocTypes.Field ("765");}}
		public string _ResourceOwner {get{return GetPropData(ResourceOwnerField);}	set{SetProp(ResourceOwnerField,value);}}
		public Person ResourceOwner {get{return _ResourceOwner.Length==0?null:new V2.Person(_ResourceOwner);}}

		//Владелец ресурса дата
		public Kesco.Lib.Web.DocTypes.Field ResourceOwnerDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1281");}}
		public string _ResourceOwnerData {get{return GetPropData(ResourceOwnerDataField);}	set{SetProp(ResourceOwnerDataField,value);}}
		
		//Владелец ресурса окпо
		public Kesco.Lib.Web.DocTypes.Field ResourceOwnerOKPOField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1283");}}
		public string _ResourceOwnerOKPO {get{return GetPropData(ResourceOwnerOKPOField);}	set{SetProp(ResourceOwnerOKPOField,value);}}
		
		//Владелец ресурса расчетный счет
		public Kesco.Lib.Web.DocTypes.Field ResourceOwnerRSField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1284");}}
		public string _ResourceOwnerRS {get{return GetPropData(ResourceOwnerRSField);}	set{SetProp(ResourceOwnerRSField,value);}}
		public V2.Persons.Sklad2 ResourceOwnerRS {get{return _ResourceOwnerRS.Length==0?null:new V2.Persons.Sklad2(_ResourceOwnerRS);}}

		//Владелец ресурса банковские реквизиты
		public Kesco.Lib.Web.DocTypes.Field ResourceOwnerRSDataField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1285");}}
		public string _ResourceOwnerRSData {get{return GetPropData(ResourceOwnerRSDataField);}	set{SetProp(ResourceOwnerRSDataField,value);}}
		#endregion
	

		#region плательщик
		/*
		1294	Плательщик
1295	Реквизиты плательщика
1306	ОКПО плательщика
1296	Р/С плательщика
1297	Банковские реквизиты плательщика 
		
		

		
		*/
		public Kesco.Lib.Web.DocTypes.Field PLField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1307");}}
		public string _PL {get{return GetPropData(PLField);}	set{SetProp(PLField,value);}}
		public Person PL {get{return _PL.Length==0?null:new V2.Person(_PL);}}
		#endregion

	
	
		#region ГО	
		/*		
		КодПоляДокумента	ПолеДокумента
		1286	Грузоотправитель
		1287	Реквизиты грузоотправителя
		1304	ОКПО грузоотправителя
		1288	Р/С грузотправителя
		1289	Банковские реквизиты грузоотправителя
		*/
		//ГО
		public Kesco.Lib.Web.DocTypes.Field GOField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1286");}}
		public string _GO {get{return GetPropData(GOField);}	set{SetProp(GOField,value);}}
		public Person GO {get{return _GO.Length==0?null:new V2.Person(_GO);}}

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

		#region ГП

		/*
		 1290	Грузополучатель
1291	Реквизиты грузополучателя
1305	ОКПО грузополучателя
1292	Р/C грузополучателя
1293	Банковские реквизиты грузополучателя
		*/
		//ГП
		public Kesco.Lib.Web.DocTypes.Field GPField  {get{return new Kesco.Lib.Web.DocTypes.Field ("1290");}}
		public string _GP {get{return GetPropData(GPField);}	set{SetProp(GPField,value);}}
		public Person GP {get{return _GP.Length==0?null:new V2.Person(_GP);}}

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

		public string _SkladFrom 
		{
			get{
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


		#region Служебка
		public Kesco.Lib.Web.DocTypes.Field   SzField			{get{return new Kesco.Lib.Web.DocTypes.Field("100011");}}  // Служебка
		public string _Sz	{get{return _GetBaseDocs(SzField._ID);}	set{_SetBaseDocs(SzField._ID,value);}}
		public Doc[]	Sz
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Sz);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}
		#endregion

//		//Договор
//		public Kesco.Lib.Web.DocTypes.Field DogovorField   {get{return new Kesco.Lib.Web.DocTypes.Field ("768");}}
//		public string _Dogovor{get{return GetPropData(DogovorField);}	set{SetProp(DogovorField,value);}}
//		public V2.Docs.Dogovora.Dogovor Dogovor {get{return _Dogovor.Length==0?null:new V2.Docs.Dogovora.Dogovor(_Dogovor);}}

		public string _Positions {get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));}set{SetProp("positions",value);}}
		public MRIS.MRIS[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				MRIS.MRIS[] arr = new MRIS.MRIS[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new MRIS.MRIS(col[i]);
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

		public void FillFromDoc(string idDoc)
		{
			if(idDoc==null || !System.Text.RegularExpressions.Regex.IsMatch(idDoc,"^\\d+$"))
				return;

			V2.Docs.Doc d=new Doc(idDoc);
			if(d.Unavailable || d.DataUnavailable)
				return;


			switch (d._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._RWKvitanciya: 
					V2.Docs.Shipment.RWKvitanciya docRWK=new V2.Docs.Shipment.RWKvitanciya(idDoc);
					if(docRWK._SZ.Length==0 || docRWK.SZ.Unavailable)
					{
					}
					else
					{
						this._ResourceOwner=docRWK.SZ._Firm;

						V2.Docs.MRIS.MRIS p;
						StringCollection col = new StringCollection(); 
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


		


		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			w.Write("\nDECLARE @moveID int");

			StringCollection del;
			StringCollection ins;
	
			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);	 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
				{
					RenderCmdTextSaveNaborDelete(w,"",_pos);
					RenderCmdTextSaveMoveDelete(w,_pos);
				}
			foreach(string _pos in ins)
			{
				if(del.Contains(_pos)) RenderCmdTextSaveMoveUpdate(w,_pos);
				else RenderCmdTextSaveMoveInsert(w,_pos);
				RenderCmdTextSaveNabors(w,_pos);
			}
		}

		void RenderCmdTextSaveMoveInsert(StringWriter w, string _move)
		{

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
			
			w.Write("\nINSERT vwДвиженияНаСкладах(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveMoveInsertUpdateParameters(w,ref colpos, ref n, _move);
			w.Write(")");
			RenderCmdTextOnError(w); 
			w.Write("\nSET @moveID=SCOPE_IDENTITY()");

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;

		}
		void RenderCmdTextSaveMoveUpdate(StringWriter w, string _move)
		{
			w.Write("\nSET @moveID="+_move);

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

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
			if(move._Resource.Length>0)
				if(move.IsPropModified("resource"))		RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсРус",move.Resource._Name,"st");
			if(move.IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",move._Kolichestvo);
			if(move.IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",move._Unit);
			if(move.IsPropModified("ttr"))				RenderCmdTextParameter(w,ref colpos,ref n,	"ТипТранзакции",move._TypeTransaction);
			if(move.IsPropModified("gtd"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодТаможеннойДекларации",move._GTD);

			RenderCmdTextParameter(w,ref colpos,ref n,	"ДатаДвижения", (move._DateMove.Length > 0 ? move._DateMove : this._Date ), "dt" );
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}


		void RenderCmdTextSaveNabors(StringWriter w,string _move)
		{
			MRIS.MRIS move=new MRIS.MRIS(_move);
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._NaborsOriginal); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(move._Nabors);	 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSaveNaborDelete(w,_pos);
				
			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSaveNaborUpdate(w,_pos);
				else RenderCmdTextSaveNaborInsert(w,_pos);
		}


		void RenderCmdTextSaveNaborInsert(StringWriter w, string _Nabor)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
			
			w.Write("\nINSERT Наборы(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
			w.Write(")");
			RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;
		}


		void RenderCmdTextSaveNaborUpdate(StringWriter w, string _Nabor)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
			
			w.Write("\nUPDATE Наборы SET");
			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
			w.Write("\nWHERE КодНабора="+_Nabor);
			RenderCmdTextOnError(w); 
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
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
			if(Nabor.IsPropModified("moveto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДвиженияНаСклад",Nabor._MoveTo);
		//	if(Nabor.IsPropModified("movefrom"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодДвиженияСоСклада",Nabor._MoveFrom);
			if(Nabor.IsPropModified("kol"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",Nabor._Kolichestvo);			
		
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}
	

	}
}
