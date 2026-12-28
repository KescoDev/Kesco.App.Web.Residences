using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora
{
	public class PriceList:Doc
	{
		public virtual Kesco.Lib.Web.DocTypes.Field OrganizationField			{get{return new Kesco.Lib.Web.DocTypes.Field("1231");}}	
		public virtual Kesco.Lib.Web.DocTypes.Field DateFromField				{get{return new Kesco.Lib.Web.DocTypes.Field("1230");}}	
		public virtual Kesco.Lib.Web.DocTypes.Field ValutaField				{get{return new Kesco.Lib.Web.DocTypes.Field("1232");}}	
		public virtual Kesco.Lib.Web.DocTypes.Field PositionsField				{get{return new Kesco.Lib.Web.DocTypes.Field("1233");}}	

		public string _Organization			{get{return GetPropData(OrganizationField);}		set{SetProp(OrganizationField,value);}}
		public string _DateFrom				{get{return GetPropData(DateFromField);}			set{SetProp(DateFromField,value);}}
		public string _Valuta				{get{return GetPropData(ValutaField);}				set{SetProp(ValutaField,value);}}
		public string _Positions			{get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));} set{SetProp("positions",value);}}

		

		public DateTime	DateFrom			{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateFrom);}}
		public V2.Person Organization		{get{return _Organization.Length==0?null:new Person(_Organization);}}
		public V2.Resources.Currency Valuta	{get{return _Valuta.Length==0?null:new V2.Resources.Currency(_Valuta);}}
		public PriceListPosition[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				PriceListPosition[] arr = new PriceListPosition[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i] = new PriceListPosition(col[i]);
				return arr;
			
			}
		
		}

		public class cc:IComparer
		{

			public int Compare(object x, object y)
			{
				PriceListPosition px = x as PriceListPosition;
				PriceListPosition py = y as PriceListPosition;


				if(px.ID<0 && py.ID<0) return -1*(py.ID-px.ID);
				else if(px.ID<0) return -1;//p1
				else if(py.ID<0) return -1;	else 
				return string.Compare(px.Resource._Name,py.Resource._Name,true);
			}
		}


		public IEnumerator GetEnumerator4PositionsOrderedByResourceName()
		{
			
			ArrayList list = new ArrayList();
			foreach(PriceListPosition pos in Positions) list.Add(pos);
			list.Sort(new cc());
			return list.GetEnumerator();
		}
		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT vwПозицииПрайсЛистов.* FROM vwПозицииПрайсЛистов LEFT JOIN Справочники.dbo.Ресурсы r ON r.КодРесурса = vwПозицииПрайсЛистов.КодРесурса WHERE КодДокумента="+_ID+" ORDER BY РесурсРус",dt);
			
			PriceListPosition pos;
			StringCollection col=new StringCollection();
			
			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new PriceListPosition(dt.Rows[i]["КодПозицииПрайсЛиста"].ToString());
				pos.Populate(dt.Rows[i],PriceListPosition.DefaultMapping);
				col.Add(pos._ID);
			}	
			
			props["positions"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		int posOrder=0;
		protected override void RenderCmdTextSavePositions(System.IO.StringWriter w)
		{
			base.RenderCmdTextSavePositions (w);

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
			
			w.Write("\nINSERT vwПозицииПрайсЛистов(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write(")");
			
			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;

		}
		void RenderCmdTextSavePositionUpdate(StringWriter w, string _position)
		{
						

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
			
			w.Write("\nUPDATE vwПозицииПрайсЛистов SET");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииПрайсЛиста="+_position);
			
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;


		}

		void RenderCmdTextSavePositionInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			PriceListPosition pos = new PriceListPosition(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			
			pos._Order = posOrder.ToString(); posOrder++;
		
			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");

		
			if(pos.IsPropModified("resource"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",pos._Resource);
			if(pos.IsPropModified("unit"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",pos._Unit);
			if(pos.IsPropModified("price"))	RenderCmdTextParameter(w,ref colpos,ref n,	"ЦенаБезНДС",pos._Price);
			if(pos.IsPropModified("order"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",pos._Order);

			



			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}
		void RenderCmdTextSavePositionDelete(StringWriter w, string _position)
		{
			w.Write("\nDELETE vwПозицииПрайсЛистов WHERE КодПозицииПрайсЛиста="+_position);
			modifiedCounter++;
		}


		public PriceList(string id):base(id)
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._PriceList;
		}

	}
}
