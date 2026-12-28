using System.Data;
using System.IO;
using System.Collections.Specialized;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	/// <summary>
	/// Акт списания В'Ф'ВФВПВ'П'  ВПВ'П'В'Ф'ВФ
	/// ФВПВ'П'Ф'
	/// </summary>
	public class AktSpisaniya:Doc
	{
		
		public Kesco.Lib.Web.DocTypes.Field OwnerField {get{return new Kesco.Lib.Web.DocTypes.Field("1435");}} 
		public Kesco.Lib.Web.DocTypes.Field MRISField {get{return new Kesco.Lib.Web.DocTypes.Field("1436");}}  
		
		public string _Owner     {get{return GetPropData(OwnerField);} set{SetProp(OwnerField,value);}}
		
		public string _Positions {get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));}set{SetProp("positions",value);}}
		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента="+_ID,dt);
			
			MRIS.Sale n;
			StringCollection col=new StringCollection();
			
			for(int i=0;i<dt.Rows.Count;i++)
			{
				n=new MRIS.Sale (dt.Rows[i]["КодДвиженияНаСкладе"].ToString());
				n.Populate(dt.Rows[i],MRIS.Sale.DefaultMapping);
				col.Add(n._ID);
			}

			props["positions"]=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		public MRIS.Sale[] Positions 
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				MRIS.Sale[] positions = new V2.Docs.MRIS.Sale[col.Count];
				for(int i=0;i<positions.Length;i++) positions[i]=new V2.Docs.MRIS.Sale(col[i]);
				return positions;
			}
		}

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


		protected override void RenderCmdTextBeforeInsertUpdate(StringWriter w)
		{
			if(_Person1.Length==0 && _Person2.Length>0) _Person1=_Person2;
			if(_Person2.Length==0 && _Person1.Length>0) _Person2=_Person1;
		}


		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			w.Write("\nDECLARE @moveID int");

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);	 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSaveMoveDelete(w,_pos);

			foreach(string _pos in ins)
			{
				if(del.Contains(_pos)) RenderCmdTextSaveMoveUpdate(w,_pos);
				else RenderCmdTextSaveMoveInsert(w,_pos);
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
			
			if(move.IsPropModified("resource"))			RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсРус",move.Resource._Name,"st");
			if(move.IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",move._Kolichestvo);
			if(move.IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",move._Unit);
			if(move.IsPropModified("ttr"))				RenderCmdTextParameter(w,ref colpos,ref n,	"ТипТранзакции",move._TypeTransaction);
			if(move.IsPropModified("gtd"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодТаможеннойДекларации",move._GTD);

			RenderCmdTextParameter(w,ref colpos,ref n,	"ДатаДвижения", (move._DateMove.Length > 0 ? move._DateMove : this._Date ), "dt" );
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}


		public override void FillTransaction(V2.Transactions.Transaction tran)
		{
			base.FillTransaction ();

			V2.Transactions.Transaction trn=new V2.Transactions.Transaction("-1");
			if(!DataUnavailable)
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);

				if (col.Count==0) return;
				if (col.Count==1) trn=tran;

				for(int i=0;i<col.Count;i++) 
				{
					V2.Docs.MRIS.MRIS mrisTran = new V2.Docs.MRIS.MRIS(col[i]);
					if (mrisTran.Unavailable) continue;

					trn._Type=Transactions.TransactionType._Peremeschenie;
					trn._Date=_Date; 

					trn._DocPodtverzhdenie=_ID;

					trn._PersonBefore=_Owner; 
					trn._PersonAfter=_Owner;
					V2.Person p = new Person(_Owner);
					if (!p.Unavailable) trn._BusinessProjectBefore=p._BProject;

					trn._Description=_Description;

					trn._Summ = "0";
					trn._SummRUB = "0";
					trn._Currency = "183";

					trn._StoreBefore=mrisTran._SkladFrom;
					trn._StoreAfter="-3";
					trn._Resource=mrisTran._Resource;

					trn._Quantity=Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(mrisTran.Kolichestvo / mrisTran.Resource.ConvertionCoefficient(mrisTran.Unit, mrisTran.Resource.Unit), 0);

					if (i!=col.Count-1)
					{
						trn.Save();
						trn=new V2.Transactions.Transaction("-1");
						if (i==col.Count-2) trn=tran;
					}
				}
			}
		}


		public AktSpisaniya(string id):base(id)
		{
			_Type=Kesco.Lib.Web.DocTypes.DocType._AktSpisaniya;
		}
	}
}
