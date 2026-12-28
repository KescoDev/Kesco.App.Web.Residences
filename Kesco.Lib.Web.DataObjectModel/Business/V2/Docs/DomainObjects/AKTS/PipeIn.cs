using System;
using System.IO;
using System.Data;
using System.Collections;
using System.Collections.Specialized;
using Kesco.Lib.Web.DocTypes;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	/// <summary>
	/// Акт слива в Трубу
	/// </summary>
	public class PipeIn:Pipe
	{
		public override Field OwnerField {get{return new Kesco.Lib.Web.DocTypes.Field("1118");}} 
		public override Field MRISField	{get{return new Kesco.Lib.Web.DocTypes.Field("1119");}}  
		public override Field SZField	{get{return new Kesco.Lib.Web.DocTypes.Field("1120");}}

	
	
		public string _NaborOut
		{
			get
			{
				if(_Mris0.Length==0) throw new Exception("_Mris0 должен был быть инициализирован");
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(Mris0._NaborsRashod);
				if(col.Count>0) return col[0];
				return "";
			}
		}
		public string GetDocument(MRIS.Nabor nb)
		{
			MRIS.MRIS m;
					
			if(!nb.New&&nb.Unavailable) throw new Exception("Набор "+nb._ID+" недоступен");
			if(nb._MoveTo.Length==0) throw new Exception("В наборе "+nb._ID+"  не указано исходное движение.");
			m=nb.MoveFrom;
			if(!m.New&&m.Unavailable) throw new Exception("Движение по складу "+m._ID+" недоступно");
			if(m._Document.Length==0) throw new Exception("В движении по складу "+m._ID+" не указан документ");
				
			return m._Document;
		}

		public string _PipeOut
		{
			get
			{
				if(_NaborOut.Length>0)			return GetDocument(new MRIS.Nabor(_NaborOut));
				return "";
			}
		}
		

		
		
		protected override void RenderCmdTextBeforeInsertUpdate(StringWriter w)
		{
			if(_Person1.Length==0 && _Person2.Length>0) _Person1=_Person2;
			if(_Person2.Length==0 && _Person1.Length>0) _Person2=_Person1;
			
			
			
			StringCollection col = new StringCollection();
			col.Add(_Mris0);
		
			_MrisSales=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			MRIS.Sale sl;
			
			sl = new V2.Docs.MRIS.Sale(_Mris0);
			sl._Unit=V2.Resources.Unit._Tonna;
			sl._TypeTransaction = V2.Transactions.TransactionType._Peremeschenie;
			




			base.RenderCmdTextBeforeInsertUpdate (w);
			w.Write("\nDECLARE @moveID int");
		}

		
		
		

		
		public PipeIn(string id):base(id)
		{
			
			

			_Type=Kesco.Lib.Web.DocTypes.DocType._PipeIn;
		}
	}
}
