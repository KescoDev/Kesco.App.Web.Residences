using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Corporate;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.VKSL
{
	/// <summary>
	/// Summary description for AktVekseley.
	/// </summary>
	public class AktVekseley:Docs.AKTS.AktPriemoPeredachi
	{
	
		public override Kesco.Lib.Web.DocTypes.Field DogovorField	{get{return new Kesco.Lib.Web.DocTypes.Field("511");}}
		public override Kesco.Lib.Web.DocTypes.Field DokumentyOsnovaniyaField	{get{return null;}} 
		public override Kesco.Lib.Web.DocTypes.Field IspolnitelField	{get{return new Kesco.Lib.Web.DocTypes.Field("503");}}
		public override Kesco.Lib.Web.DocTypes.Field ZakazchikField	{get{return new Kesco.Lib.Web.DocTypes.Field("504");}}

		public Kesco.Lib.Web.DocTypes.Field   SotrudnikVDField {get{return new Kesco.Lib.Web.DocTypes.Field("761");}}
		public Kesco.Lib.Web.DocTypes.Field   SotrudnikVPField {get{return new Kesco.Lib.Web.DocTypes.Field("762");}}
		public Kesco.Lib.Web.DocTypes.Field   PodpisVDField {get{return new Kesco.Lib.Web.DocTypes.Field("505");}}
		public Kesco.Lib.Web.DocTypes.Field   PodpisVPField {get{return new Kesco.Lib.Web.DocTypes.Field("506");}}
		public Kesco.Lib.Web.DocTypes.Field   DolzhnostVDField {get{return new Kesco.Lib.Web.DocTypes.Field("507");}}
		public Kesco.Lib.Web.DocTypes.Field   DolzhnostVPField {get{return new Kesco.Lib.Web.DocTypes.Field("508");}}
		public Kesco.Lib.Web.DocTypes.Field   OperaciyaSeyfField {get{return new Kesco.Lib.Web.DocTypes.Field("512");}}
		public Kesco.Lib.Web.DocTypes.Field   IndossamentField {get{return new Kesco.Lib.Web.DocTypes.Field("513");}}
		public Kesco.Lib.Web.DocTypes.Field   PrimechaniyaField {get{return new Kesco.Lib.Web.DocTypes.Field("514");}}

		public string _SotrudnikVD		{get{return GetPropData(SotrudnikVDField);}	set{SetProp(SotrudnikVDField,value);}}
		public string _SotrudnikVP		{get{return GetPropData(SotrudnikVPField);}	set{SetProp(SotrudnikVPField,value);}}
		public string _PodpisVD			{get{return GetPropData(PodpisVDField);}	set{SetProp(PodpisVDField,value);}}
		public string _PodpisVP			{get{return GetPropData(PodpisVPField);}	set{SetProp(PodpisVPField,value);}}
		public string _DolzhnostVD		{get{return GetPropData(DolzhnostVDField);}	set{SetProp(DolzhnostVDField,value);}}
		public string _DolzhnostVP		{get{return GetPropData(DolzhnostVPField);}	set{SetProp(DolzhnostVPField,value);}}
		public string _Seyf				{get{return GetPropData(OperaciyaSeyfField);}	set{SetProp(OperaciyaSeyfField,value);}}
		public string _Indossament		{get{return GetPropData(IndossamentField);}	set{SetProp(IndossamentField,value);}}

		public V2.Person VekseleDatel			{get {return Ispolnitel;}}
		public V2.Person VekselePoluchatel		{get {return Zakazchik;}}
		public V2.Person SotrusnikVD			{get {return new V2.Person(_SotrudnikVD);}}
		public V2.Person SotrusnikVP			{get {return new V2.Person(_SotrudnikVP);}}

		#region Векселя

		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			int order=0;
			StringCollection del;
			StringCollection ins;
			
			//MRIS
			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("vekselset")?props["vekselset"]:"");	//deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_VekselSet);											//inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSaveVekselDelete(w,_pos);
			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSaveVekselUpdate(w,_pos, ref order);
				else RenderCmdTextSaveVekselInsert(w,_pos, ref order);
		}

		public Kesco.Lib.Web.DocTypes.Field   VekselSetField			{get{return new Kesco.Lib.Web.DocTypes.Field("897");}}  //Набор векселей

		public string _VekselSet {get{return GetProp("vekselset",new Kesco.Lib.Web.Entities.LoadDelegate(LoadVekselSet));}set{SetProp("vekselset",value);}}
		
		public  VKSL.VekselInAkt[] VekselSet
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_VekselSet);
				VKSL.VekselInAkt[] arr = new VKSL.VekselInAkt[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new VKSL.VekselInAkt(col[i]);
				return arr;
			}
		}

		public void LoadVekselSet()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwВекселяВАктах WHERE КодАкта="+_ID ,dt);
			
			VKSL.VekselInAkt vksl;
			StringCollection col=new StringCollection();
			
			for(int i=0;i<dt.Rows.Count;i++)
			{
				vksl=new VKSL.VekselInAkt(dt.Rows[i]["КодВекселяВАкте"].ToString());
				vksl.Populate(dt.Rows[i],VKSL.VekselInAkt.DefaultMapping);
				col.Add(vksl._ID);
				
			}	
			
			props["vekselset"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			
		}
	

		void RenderCmdTextSaveVekselInsert(StringWriter w, string _veksel, ref int order)
		{

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
			
			w.Write("\nINSERT vwВекселяВАктах(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveVekselInsertUpdateParameters(w,ref colpos, ref n, _veksel, ref order);
			w.Write(")");
			RenderCmdTextOnError(w); 
			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;

		}
		void RenderCmdTextSaveVekselUpdate(StringWriter w, string _veksel, ref int order)
		{
						

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
			
			w.Write("\nUPDATE vwВекселяВАктах SET");
			RenderCmdTextSaveVekselInsertUpdateParameters(w,ref colpos, ref n, _veksel, ref order);
			w.Write("\nWHERE КодВекселяВАкте="+_veksel);
			RenderCmdTextOnError(w); 
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;


		}

		void RenderCmdTextSaveVekselDelete(StringWriter w, string _veksel)
		{
			w.Write("\nDELETE vwВекселяВАктах WHERE КодВекселяВАкте="+_veksel);
			RenderCmdTextOnError(w); 
			modifiedCounter++;
		}

		void RenderCmdTextSaveVekselInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _veksel, ref int order)
		{
			order++;
			VKSL.VekselInAkt veksel = new VKSL.VekselInAkt(_veksel);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодАкта","@id");
			if(veksel.IsPropModified("veksel"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КодВекселя",veksel._Veksel);
			if(veksel.IsPropModified("summa"))	RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаЗаВексель",veksel._Summa);
			if(veksel.IsPropModified("order"))	RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",veksel._Order);

			
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}
	

		#endregion


		public AktVekseley(string id):base(id)
		{
			_Type = "2081";
		}
	}
}
