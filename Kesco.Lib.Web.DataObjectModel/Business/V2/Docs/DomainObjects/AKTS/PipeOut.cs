using System;
using System.IO;
using System.Data;
using System.Collections;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DocTypes;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	
	/// <summary>
	/// Маршрутная телеграмма
	/// </summary>
	public class PipeOut:Pipe
	{
		public override Field OwnerField {get{return new Kesco.Lib.Web.DocTypes.Field("1072");}} 
		public override Field MRISField {get{return new Kesco.Lib.Web.DocTypes.Field("1083");}} 
		public override Field SZField {get{return new Kesco.Lib.Web.DocTypes.Field("1084");}}

		
		
		public string _NaborOut
		{
			get
			{
				if(_Mris0.Length==0) throw new Exception("_Mris0 должен был быть инициализирован");
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(Mris0._Nabors);
				if(col.Count>0) return col[0];
				return "";
			}
			set
			{
				if(_Mris0.Length==0) throw new Exception("_Mris0 должен был быть инициализирован");
				Mris0._Nabors=value;			
			}
		}
		public string _NaborLoss
		{
			get
			{
				if(_Mris1.Length==0) throw new Exception("_Mris1 должен был быть инициализирован");
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(Mris1._Nabors);
				if(col.Count>0) return col[0];
				return "";
			}
			set
			{
				if(_Mris1.Length==0) throw new Exception("_Mris1 должен был быть инициализирован");
				Mris1._Nabors=value;			
			}
		}



		public MRIS.Nabor NaborOut {get{return new MRIS.Nabor(_NaborOut);}}
		public MRIS.Nabor NaborLoss {get{return new MRIS.Nabor(_NaborLoss);}}


		public string GetDocument(MRIS.Nabor nb)
		{
			MRIS.MRIS m;
					
			if(!nb.New&&nb.Unavailable) throw new Exception("Набор "+nb._ID+" недоступен");
			if(nb._MoveTo.Length==0) throw new Exception("В наборе "+nb._ID+"  не указано исходное движение.");
			m=nb.MoveTo;
			if(!m.New&&m.Unavailable) throw new Exception("Движение по складу "+m._ID+" недоступно");
			if(m._Document.Length==0) throw new Exception("В движении по складу "+m._ID+" не указан документ");
				
			return m._Document;
		}
		public string _PipeIn
		{
			get
			{
				if(_NaborOut.Length>0)			return GetDocument(new MRIS.Nabor(_NaborOut));
				else if(_NaborLoss.Length>0)	return GetDocument(new MRIS.Nabor(_NaborLoss));
				return ""; 
			}
			set
			{
				if(value.Length==0)
				{
					_NaborOut="";
					_NaborLoss="";
				}
				else
				{
					if(!value.Equals(_PipeIn))
					{
						PipeIn pipeIn = new PipeIn(value);
					
						MRIS.Nabor nb = new MRIS.Nabor(Kesco.Lib.Web.Entities.Entity.GetNewID());
						nb._MoveFrom=_Mris0;
						nb._MoveTo=pipeIn._Mris0;
						nb._Kolichestvo="0";
						_NaborOut  = nb._ID;


						nb = new MRIS.Nabor(Kesco.Lib.Web.Entities.Entity.GetNewID());
						nb._MoveFrom=_Mris1;
						nb._MoveTo=pipeIn._Mris0;
						nb._Kolichestvo="0";
						_NaborLoss  = nb._ID;
					}



				}
			}
		}


		public PipeIn PipeIn {get{return new PipeIn(_PipeIn);}}
		
		public string _Loss		{get{return Mris1._Kolichestvo;} set{Mris1._Kolichestvo=value;}}
		public decimal Loss {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Loss,0);}}
	
		
		public string _Mris1 {
			get{StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_MrisSales);
				if(col.Count<2) InitMrisSales(col);
				return col[1];}}
		public MRIS.Sale Mris1  {get {return new MRIS.Sale(_Mris1);}}
		
		
		protected override void RenderCmdTextBeforeInsertUpdate(StringWriter w)
		{
			if(_Person1.Length==0 && _Person2.Length>0) _Person1=_Person2;
			if(_Person2.Length==0 && _Person1.Length>0) _Person2=_Person1;
			
			
			StringCollection col = new StringCollection();
			col.Add(_Mris0);
			col.Add(_Mris1);
			_MrisSales=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			MRIS.Sale m0 = new V2.Docs.MRIS.Sale(_Mris0);
			MRIS.Sale m1 = new V2.Docs.MRIS.Sale(_Mris1);
			
			m1._SkladFrom		= m0._SkladFrom;
			m1._Resource		= m0._Resource;
			m1._ResourceRus		= m0._ResourceRus;
			m1._ResourceLat		= m0._ResourceLat;
			m1._GTD				= m0._GTD;
			m1._Unit			= m0._Unit				= V2.Resources.Unit._Tonna;
			m1._TypeTransaction	= m0._TypeTransaction	= V2.Transactions.TransactionType._Peremeschenie;
			

			
		

			base.RenderCmdTextBeforeInsertUpdate (w);
			w.Write("\nDECLARE @moveID int");
		}

		
		
		public void FillFromPipeIn(string _pipeIn)
		{
			PipeIn pipeIn = new PipeIn(_pipeIn);
			if(pipeIn.New||pipeIn.Unavailable||pipeIn.DataUnavailable) return;

			
			_Owner=pipeIn._Owner;		//владелец
			_Product=pipeIn._Product;	//продукт
			_SkladFrom=pipeIn._SkladTo;	//склад труба


			_PipeIn = _pipeIn;			//акт слива

			_SZ=pipeIn._SZ;				//служебки
			_GTD=pipeIn._GTD;			//ГТД
		}

		protected override void InitMrisSales(StringCollection col)
		{
			MRIS.Sale m;
			MRIS.Sale m0=null;
			MRIS.Sale m1=null;
			if(col!=null)
			{
				foreach(string _m in col)
				{
					m = new V2.Docs.MRIS.Sale(_m);
					if(m._SkladTo.Equals(V2.Persons.Sklad2._Poteri))
					{
						if(m1==null) m1=m;
					}
					else
					{
						if(m0==null) m0=m;
					}
				}
			}else col = new StringCollection();

			if(m0==null)
			{
				m0=new MRIS.Sale(Kesco.Lib.Web.Entities.Entity.GetNewID());
			}
			if(m1==null)
			{
				m1=new MRIS.Sale(Kesco.Lib.Web.Entities.Entity.GetNewID());
				m1._SkladTo=V2.Persons.Sklad2._Poteri;
			}
			

			col.Clear();
			col.Add(m0._ID);
			col.Add(m1._ID);
			_MrisSales=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

	


		#region SaveNabors

		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			base.RenderCmdTextSavePositions (w);
			RenderCmdTextSaveNabors(w);
		}

		

	
		void RenderCmdTextSaveNabors(StringWriter w)
		{	
			string n0_new = _NaborOut;
			StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(Mris0._NaborsOriginal);
			string n0_old =	col.Count==0?"":col[0];
			string n1_new = _NaborLoss;
			col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(Mris1._NaborsOriginal);
			string n1_old =	col.Count==0?"":col[0];
			
			if(n0_new.Length==0&&n0_old.Length>0) RenderNaborDelete(w,n0_old);
			else if(n0_new.Length>0&&n0_old.Length==0) RenderNaborInsert(w,_Mris0,_Amount);
			else if(n0_new.Length>0&&n0_old.Length>0) RenderNaborUpdate(w,n0_old,_Mris0,_Amount);


			if(n1_new.Length==0&&n1_old.Length>0) RenderNaborDelete(w,n1_old);
			else if(n1_new.Length>0&&n1_old.Length==0) RenderNaborInsert(w,_Mris1,_Loss);
			else if(n1_new.Length>0&&n1_old.Length>0) RenderNaborUpdate(w,n1_old,_Mris1,_Loss);

		}

		void RenderNaborInsert(StringWriter w, string _mrisIn, string _amount)
		{
			if(_mrisIn[0]=='-') _mrisIn="@M"+_mrisIn.Replace('-','_');
			
			w.Write("\nINSERT Наборы(КодДвиженияНаСклад,КодДвиженияСоСклада,Количество,Изменил,Изменено)");
		    w.Write("\nVALUES ({0},{1},{2},",PipeIn._Mris0,_mrisIn,_amount);	
			w.Write("262,GetUtcDate())");

			RenderCmdTextOnError(w);
		}
		void RenderNaborUpdate(StringWriter w,string _nabor,string _mrisIn, string _amount)
		{
			if(_mrisIn[0]=='-') _mrisIn="@M"+_mrisIn.Replace('-','_');
			
			w.Write("\nUPDATE Наборы SET");
			w.Write(" КодДвиженияНаСклад={0},",PipeIn._Mris0);
			w.Write(" КодДвиженияСоСклада={0},",_mrisIn);
			w.Write(" Количество={0},",_amount);
			w.Write(" Изменил={0},",262);
			w.Write(" Изменено=GetUtcDate()");
			w.Write(" WHERE КодНабора={0}",_nabor);
			
			RenderCmdTextOnError(w);
			
		}
		void RenderNaborDelete(StringWriter w,string _nabor)
		{
			w.Write("\nDELETE Наборы WHERE КодНабора={0}",_nabor);
			RenderCmdTextOnError(w);
		}
		#endregion




		public PipeOut(string id):base(id)
		{
			_Type=Kesco.Lib.Web.DocTypes.DocType._PipeOut;
		}
	}
}
