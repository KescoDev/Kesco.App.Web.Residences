using System.IO;
using System.Data;
using System.Collections.Specialized;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DocTypes;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	public abstract class Pipe:Doc
	{
		public abstract Field OwnerField {get;} 
		public abstract Field MRISField	{get;}  
		public abstract Field SZField	{get;}

		public string _Owner		{get{return GetPropData(OwnerField);}	set{SetProp(OwnerField,value);}}
		public string _SkladFrom	{get{return Mris0._SkladFrom;}			set{Mris0._SkladFrom=value;}}
		public string _SkladTo		{get{return Mris0._SkladTo;}			set{Mris0._SkladTo=value;}}

		public string _GTD			{get{return Mris0._GTD;}				set{Mris0._GTD=value;}}
		public string _SZ			{get{return _GetBaseDocs(SZField._ID);}	set{_SetBaseDocs(SZField._ID,value);}}


		public string _Product
		{
			get{return Mris0._Resource;}
			set
			{
				if(value.Length>0)
				{
					V2.Resources.Resource rc = new V2.Resources.Resource(value);
					Mris0._Resource=rc._ID;
					Mris0._ResourceRus =  rc._Name;
					Mris0._ResourceLat = rc._NameLat;
				}
				else
				{
					Mris0._Resource="";
					Mris0._ResourceRus = "";
					Mris0._ResourceLat = "";
				}
			}
		}
		public string _Amount {get{return Mris0._Kolichestvo;} set{Mris0._Kolichestvo=value;}}
		public decimal Amount {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Amount,0);}}
		public V2.Persons.Sklad2 SkladTo {get{return new V2.Persons.Sklad2(_SkladTo);}}
		public V2.Persons.Sklad2 SkladFrom {get{return new V2.Persons.Sklad2(_SkladFrom);}}
		public string _Mris0	{
			get{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
				if(col.Count<1) InitMrisSales(col);
				
				return col[0];}
		}
		public MRIS.Sale Mris0	{get{return new MRIS.Sale(_Mris0);}}
		public string _MrisSales {get{return GetProp("mrissales",new Kesco.Lib.Web.Entities.LoadDelegate(LoadMrisSales));}set{SetProp("mrissales",value);}}
		public  MRIS.Sale[] MrisSales
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
				MRIS.Sale[] arr = new MRIS.Sale[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new MRIS.Sale(col[i]);
				return arr;
			}
		}

		public void LoadMrisSales()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента="+_ID + " ORDER BY Порядок",dt);

			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				MRIS.Sale sl=new MRIS.Sale(dt.Rows[i]["КодДвиженияНаСкладе"].ToString());
				sl.Populate(dt.Rows[i],MRIS.Sale.DefaultMapping);

				col.Add(sl._ID);
			}

			props["mrissales"]=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			InitMrisSales(col);
		}

		protected virtual void InitMrisSales(StringCollection col)
		{
			if(col==null||col.Count==0)
			{
				MRIS.Sale sl = new MRIS.Sale(Kesco.Lib.Web.Entities.Entity.GetNewID());
				col.Add(sl._ID);
				
			}
			else if(col.Count>1)
			{
				string s=col[0];
				col.Clear(); col.Add(s);
			}
			
			_MrisSales=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		#region Сохранение MRIS

		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			int order=0;

			//MRIS
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("mrissales")?props["mrissales"]:""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);	 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSaveMrisDelete(w,_pos);

			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSaveMrisUpdate(w,_pos, ref order);
				else RenderCmdTextSaveMrisInsert(w,_pos, ref order);
		}


		void RenderCmdTextSaveMrisInsert(StringWriter w, string _mris, ref int order)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwДвиженияНаСкладах(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveMrisInsertUpdateParameters(w,ref colpos, ref n, _mris, ref order);
			w.Write(")");

			w.Write("\nDECLARE @M{0} int",_mris.Replace("-","_"));
			w.Write(" SET @M{0}=SCOPE_IDENTITY()",_mris.Replace("-","_"));

			RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;
		}

		void RenderCmdTextSaveMrisUpdate(StringWriter w, string _mris, ref int order)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nSET @moveID="+_mris + " --UpdMris");

			w.Write("\nUPDATE vwДвиженияНаСкладах SET");
			RenderCmdTextSaveMrisInsertUpdateParameters(w,ref colpos, ref n, _mris, ref order);
			w.Write("\nWHERE КодДвиженияНаСкладе="+_mris);
			RenderCmdTextOnError(w); 
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}

		void RenderCmdTextSaveMrisDelete(StringWriter w, string _mris)
		{
			w.Write("\nDELETE vwДвиженияНаСкладах WHERE КодДвиженияНаСкладе="+_mris);
			RenderCmdTextOnError(w); 
			modifiedCounter++;
		}

		void RenderCmdTextSaveMrisInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _mris, ref int order)
		{
			order++;
			MRIS.Sale mris = new MRIS.Sale(_mris);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");
			if(mris.IsPropModified("ttr"))				RenderCmdTextParameter(w,ref colpos,ref n,	"ТипТранзакции",mris._TypeTransaction);

			if(mris.IsPropModified("skladfrom"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодСкладаОтправителя",mris._SkladFrom);
			if(mris.IsPropModified("skladto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСкладаПолучателя",mris._SkladTo);

			if(mris.IsPropModified("resource"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",mris._Resource);
			if(mris.IsPropModified("resourcerus"))		RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсРус",mris._ResourceRus,"st");
			if(mris.IsPropModified("resourcelat"))		RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсЛат",mris._ResourceLat,"st");
			if(mris.IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",mris._Kolichestvo);
			if(mris.IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",mris._Unit);
			if(mris.IsPropModified("costoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"ЦенаБезНДС",mris._CostOutNDS);
			if(mris.IsPropModified("stavkands"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтавкиНДС",mris._StavkaNDS);
			if(mris.IsPropModified("aktsiz"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Акциз",mris._Aktsiz);
			if(mris.IsPropModified("summands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.SummaNDS,2), CurrencyScale));
			if(mris.IsPropModified("summaoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаБезНДС", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.SummaOutNDS,2), CurrencyScale));
			if(mris.IsPropModified("vsego"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Всего", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(mris.Vsego,2), CurrencyScale));
			if(mris.IsPropModified("country"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтраныПроисхождения",mris._Country);
			if(mris.IsPropModified("gtd"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодТаможеннойДекларации",mris._GTD);
			if(!mris._Order.Equals(order.ToString()))	RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",order.ToString());

			RenderCmdTextParameter(w,ref colpos,ref n,	"ДатаДвижения", (mris._DateMove.Length > 0 ? mris._DateMove : this._Date ), "dt" );
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}

		#endregion


		public Pipe(string id):base(id)
		{
			if(New&&!props.ContainsKey("mrissales")&&!props.ContainsKey("@mrissales")) InitMrisSales(new StringCollection());
		}
		
	}
}
