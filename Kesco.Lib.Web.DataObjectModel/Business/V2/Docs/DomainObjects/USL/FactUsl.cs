using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.USL
{
	public class FactUsl: Kesco.Lib.Web.Entities.Entity, V2.Docs.ITradePosition
	{
		public const string _tableName="vwќказанные”слуги";
		public const string _pkName=" одќказанной”слуги";

		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}


		public string _Guid		{get{return GetProp("guid");} set{ SetProp("guid",value);}}
		public string _Document	{get{return GetProp("document");} set{ SetProp("document",value);}}
		/// <summary>
		///  од”часткаќтправки¬агона
		/// </summary>
		public string _Delivery	{get{return GetProp("ship");} set{ SetProp("ship",value);}}
		public string _DocumentType
		{
			get
			{
				if(!props.ContainsKey("idt"))
				{
					props["idt"]=(_Document.Length>0)?Document._Type:"";
				}
				return props["idt"];
			}
			set
			{
				props["idt"] = value;
			}
		}


		public string _IDPos		{get{return _ID;}}
		public string _Agent1		{get{return GetProp("agent1");} set{ SetProp("agent1",value);}}
		public string _Agent2		{get{return GetProp("agent2");} set{ SetProp("agent2",value);}}

		public string _Resource		{get{return GetProp("resource");} set{ SetProp("resource",value);}}
		public string _ResourceRus	{get{return GetProp("resourcerus");} set{ SetProp("resourcerus",value);}}
		public string _ResourceLat	{get{return GetProp("resourcelat");} set{ SetProp("resourcelat",value);}}
		public string _Kolichestvo	{get{return GetProp("kolichestvo");} set{ SetProp("kolichestvo",value);}}
		public string _Unit			{get{return GetProp("unit");} set{ SetProp("unit",value);}}
		public string _MCoef		{get{return GetProp("mcoef");} set{ SetProp("mcoef",value);}}
		public string _NumVagon		{get{return GetProp("numvagon");} set{ SetProp("numvagon",value);}}
		public string _DeliveryVagon{get{return GetProp("deliveryvagon");} set{ SetProp("deliveryvagon",value);}}
		/// <summary>
		///  одќтправки¬агона
		/// </summary>
		public string _DeliveryID	{get{return GetProp("deliveryid");} set{ SetProp("deliveryid",value);}}
		public string _IsRecalc		{get{return GetProp("isrecalc");} set{ SetProp("isrecalc",value);}}

		public string _UnitEx
		{
			get
			{
				string _ret = "";
				if (_Unit.Length>0&& _MCoef.Length>0)
					if (_Resource.Length>0)
					{
						V2.Resources.Resource r = new Resource(_Resource);
						if (r._Unit.Equals(_Unit))
							_ret = V2.Resources.Unit.SysIdOsnUnit;
						else
							foreach(V2.Resources.Resource.RcExUnit u in r.ExUnits)
								if (u._Coef.Equals(_MCoef) && u._Unit.Equals(_Unit))
									_ret = u._ID;
					}
				return _ret;
			}
			set
			{
				if (_Resource.Length>0)
				{
					V2.Resources.Resource r = new V2.Resources.Resource(_Resource);
					if (value.Equals(V2.Resources.Unit.SysIdOsnUnit))
					{
						_Unit = r._Unit;
						_MCoef = "1";
					}
					else
					{
						V2.Resources.Resource.RcExUnit rex = new V2.Resources.Resource.RcExUnit(value);
						_Unit = rex._Unit;
						_MCoef = rex._Coef;
					}
				}
			}
		}


		public string _CostOutNDS	{get{return GetProp("costoutnds");} set{ SetProp("costoutnds",value);}}
		public string _StavkaNDS	{get{return GetProp("stavkands");} set{ SetProp("stavkands",value);}}
		public string _SummaNDS		{get{return GetProp("summands");} set{ SetProp("summands",value);}}
		public string _SummaOutNDS	{get{return GetProp("summaoutnds");} set{ SetProp("summaoutnds",value);}}
		public string _Vsego		{get{return GetProp("vsego");} set{ SetProp("vsego",value);}}

		public string _Order		{get{return GetProp("order");} set{ SetProp("order",value);}}


		public Docs.Doc Document {get{return _Document.Length==0?null:new Docs.Doc(_Document);}}
		public Docs.Deliveries.DeliveryPosition Delivery {get{return _Delivery.Length==0 ? null : new Docs.Deliveries.DeliveryPosition(_Delivery);}}
		public Resources.Resource Resource {get{return _Resource.Length==0?null:new Resources.Resource(_Resource);}}


		public double Kolichestvo	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo);}}
		public Resources.Unit Unit {get{return _Unit.Length==0?null:new Resources.Unit(_Unit);}}
		public decimal CostOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_CostOutNDS);}}
		public StavkaNds StavkaNDS	 {get{return _StavkaNDS.Length==0?null:new StavkaNds(_StavkaNDS);}}
		public decimal SummaNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaNDS,0);}}
		public decimal SummaOutNDS	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_SummaOutNDS);}}
		public decimal Vsego	{get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Vsego);}}


		public int Order	{get {return int.Parse(_Order);}}

		public override void Load()
		{
			DataTable dt = new DataTable();

			if(!this.New)
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(@"
SELECT
	u. одќказанной”слуги
	,u. одƒокумента
	,u.јгент1
	,u.јгент2
	,u. од”часткаќтправки¬агона
	,u. од–есурса
	,u.–есурс–ус
	,u.–есурсЋат
	,u. оличество
	,u. од≈диницы»змерени€
	,u.÷енаЅезЌƒ—
	,u. од—тавкиЌƒ—
	,u.—уммаЌƒ—
	,u.—уммаЅезЌƒ—
	,u.¬сего
	,u.ѕор€док
	,u.»зменил
	,u.»зменено
	,u. оэффициент
	,CONVERT(varchar,o.Ќомер¬агона) + ISNULL(' [' + CONVERT(varchar, o.ƒатаќтправлени€, 104) + ']','') Ќомер¬агона
	, '' ќтправка¬агона
	,o. одќтправки¬агона
	,u.Guidќказанной”слуги
FROM vwќказанные”слуги u (nolock)
	LEFT JOIN  dbo.vwќтправка¬агонов”частки o on u. од”часткаќтправки¬агона=o. од”часткаќтправки¬агона
WHERE  одќказанной”слуги="+_ID,dt);
			}

			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		protected override void RenderCmdTextSave(StringWriter w)
		{
			w.Write("\nDECLARE @id int");

			if(New)
			{
				//if (_Nabors.Length>0) w.Write("\nBEGIN TRAN");

				RenderCmdTextInsert(w);
				RenderCmdTextSaveNabors(w);

				//if (_Nabors.Length>0) w.Write("\nCOMMIT TRAN");
			}
			else
			{
				w.Write("\nSET @id={0}",_ID);
				RenderCmdTextSaveNabors(w);
				RenderCmdTextUpdate(w);
			}

			w.Write( "\nSELECT @id" );
		}


		public override void RenderCmdTextDelete(StringWriter w)
		{
			w.Write("\nDELETE vwќказанные”слуги WHERE  одќказанной”слуги="+_ID);
		}

		protected override void RenderCmdTextInsert(StringWriter w)
		{
			RenderCmdTextInsert (w, FactUsl._tableName);
			if (_Nabors.Length>0) RenderCmdTextOnError(w);
		}

		protected override void RenderCmdTextUpdate(StringWriter w)
		{
			RenderCmdTextUpdate(w, FactUsl._tableName,FactUsl._pkName);
		}

		protected override void RenderCmdTextInsertUpdateParameters(StringWriter w, ref int colpos, ref int n)
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			if (New) RenderCmdTextParameter(w,ref colpos,ref n,	" одƒокумента",_Document);
			if(IsPropModified("agent1"))			RenderCmdTextParameter(w,ref colpos,ref n,	"јгент1",_Agent1);
			if(IsPropModified("agent2"))			RenderCmdTextParameter(w,ref colpos,ref n,	"јгент2",_Agent2);

			if(IsPropModified("resource"))			RenderCmdTextParameter(w,ref colpos,ref n,	" од–есурса",_Resource);
			if(IsPropModified("resourcerus"))		RenderCmdTextParameter(w,ref colpos,ref n,	"–есурс–ус",_ResourceRus,"st");
			if(IsPropModified("resource") || IsPropModified("resourcelat"))		RenderCmdTextParameter(w,ref colpos,ref n,	"–есурсЋат",_ResourceLat,"st");
			if(IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	" оличество",_Kolichestvo);
			if(IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	" од≈диницы»змерени€",_Unit);
			if(IsPropModified("mcoef"))				RenderCmdTextParameter(w,ref colpos,ref n,	" оэффициент",_MCoef);
			if(IsPropModified("costoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"÷енаЅезЌƒ—",_CostOutNDS);
			if(IsPropModified("stavkands"))			RenderCmdTextParameter(w,ref colpos,ref n,	" од—тавкиЌƒ—",_StavkaNDS);
			if(IsPropModified("summands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"—уммаЌƒ—", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(SummaNDS, 2), 2));
			if(IsPropModified("summaoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"—уммаЅезЌƒ—", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(SummaOutNDS, 2), 2));
			if(IsPropModified("vsego"))				RenderCmdTextParameter(w,ref colpos,ref n,	"¬сего", Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Vsego, 2), 2));

			if (_Order.Length==0&&New)
			{
				V2.Docs.Doc d=new Doc(_Document);
				if (!d.Unavailable&&!d.DataUnavailable&&d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
				{
					V2.Docs.SCH.Nakladnaya ttn=new V2.Docs.SCH.Nakladnaya(_Document);
					_Order=(ttn.MaxOrder_USL+1).ToString();
					RenderCmdTextParameter(w,ref colpos,ref n,	"ѕор€док",_Order);
				}
			}

			RenderCmdTextParameter(w,ref colpos,ref n,	"»зменил",p._CurrentEmployee);	//добавл€ем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"»зменено","GetUTCDate()");		//добавл€ем всегда

			if (New) n-=1;
			n-=2;
		}


		public DataTable DtOUT()
		{
			string _sql=@"
SELECT  одƒокумента, Ќ”. оличество, Ќ”.—умма FROM Ќаборы”слуг Ќ” (nolock) INNER JOIN vwќказанные”слуги ќ” (nolock) ON Ќ”.Guidќказанной”слуги»сход€щей=ќ”.Guidќказанной”слуги
WHERE Guidќказанной”слуги¬ход€щей=@ од”слуги ";

			DataTable dt=new DataTable();
			if( _Guid.Length > 0 )
			{
				SqlCommand cmd = new SqlCommand( _sql );
				cmd.Parameters.Add("@ од”слуги", _Guid );
				Env.Docs.Find( cmd, dt );
			}

			return dt;
		}


		public void RenderDetails(TextWriter w, int colspan1,int colspan2, string _w2,string _w3, bool advTD)
		{
			RenderDetails(w, "", colspan1,colspan2,0, _w2,_w3,advTD,false,0,false);
		}

		public void RenderDetails(TextWriter w, string _bc, int colspan1,int colspan2, int colspan3,   string _w2,string _w3, bool advTD,bool lastTD,int spaceSpan, bool space)
		{
			V3.Page page = V3.Page.GetFromContext();
			int scale=3;

			foreach(V2.Docs.USL.NaborUsl nabor in this.Nabors)
			{
				w.Write("<tr>");

				if (advTD)w.Write("<td colspan={0}>&nbsp;</td>",colspan1.ToString());

				w.Write("<td align='right' colspan={0} ",colspan2.ToString());
				if (_w2.Length>0) w.Write(" width='{0}'",_w2);
				if (_bc.Length>0) w.Write(" style='BACKGROUND-COLOR:{0};'",_bc);
				w.Write(">");

				if (nabor.MoveTo!=null && nabor.MoveTo.Unavailable) //≈сли документ не доступен, то не доступна и позици€ документа, поэтому выводим код позиции а не код документа
					w.Write("#"+nabor._MoveTo+" (код позиции документа)");
				else
				{
					if(nabor.MoveTo!=null)
					{
						page.RenderLinkDoc(w,nabor.MoveTo._Document);
						w.Write(nabor.MoveTo.Document.FullName);
						page.RenderLinkEnd(w);
					}
				}

				w.Write("</td>");

				w.Write("<td align='right' noWrap");
				if (_w2.Length>0) w.Write(" width='{0}'",_w2);
				if (_bc.Length>0) w.Write(" style='BACKGROUND-COLOR:{0};'",_bc);
				w.Write(">");

				V3.Page.RenderNumber(w, nabor._Kolichestvo,scale);
				w.Write("</td>");

				if (space)	w.Write("<td colspan={0}>&nbsp;</td>",spaceSpan.ToString());

				w.Write("<td align='right' noWrap");
				if (_w3.Length>0) w.Write(" width='{0}'",_w3);
				if (_bc.Length>0) w.Write(" style='BACKGROUND-COLOR:{0};'",_bc);
				w.Write("><nobr>");
				V3.Page.RenderNumber(w, nabor._Summa,2);
				w.Write("</nobr></td>");

				if(lastTD) w.Write("<td colspan={0}>&nbsp;</td>",colspan3.ToString());

				w.Write("</tr>");
			}
		}

		public void RenderDetailsOUT(TextWriter w, out int count, string _bc, int colspan1,int colspan2, int colspan3,   string _w2,string _w3, bool advTD,bool lastTD,int spaceSpan, bool space)
		{
			DataTable dt=DtOUT();

			count=dt.Rows.Count;

			if (count==0) return;

			V3.Page page=V3.Page.GetFromContext();
			int scale=3;

			for(int i=0; i<dt.Rows.Count;i++)
			{
				w.Write("<tr>");

				if (advTD)w.Write("<td colspan={0}>&nbsp;</td>",colspan1.ToString());

				w.Write("<td align='right' colspan={0} ",colspan2.ToString());
				if (_w2.Length>0) w.Write(" width='{0}'",_w2);
				if (_bc.Length>0) w.Write(" style='BACKGROUND-COLOR:{0};'",_bc);
				w.Write(">");

				V2.Docs.Doc moveFrom=new Doc(dt.Rows[i][" одƒокумента"].ToString());
				if (moveFrom.Unavailable) //≈сли документ не доступен, то не доступна и позици€ документа, поэтому выводим код позиции а не код документа
					w.Write("#"+dt.Rows[i][" одƒокумента"].ToString()+" (код документа)");
				else
				{
					page.RenderLinkDoc(w,moveFrom._ID);
					w.Write(moveFrom.FullName);
					page.RenderLinkEnd(w);
				}

				w.Write("</td>");

				w.Write("<td align='right' noWrap");
				if (_w2.Length>0) w.Write(" width='{0}'",_w2);
				if (_bc.Length>0) w.Write(" style='BACKGROUND-COLOR:{0};'",_bc);
				w.Write(">");

				V3.Page.RenderNumber(w, dt.Rows[i][" оличество"].ToString(),scale);
				w.Write("</td>");

				if (space)	w.Write("<td colspan={0}>&nbsp;</td>",spaceSpan.ToString());

				w.Write("<td align='right' noWrap");
				if (_w3.Length>0) w.Write(" width='{0}'",_w3);
				if (_bc.Length>0) w.Write(" style='BACKGROUND-COLOR:{0};'",_bc);
				w.Write("><nobr>");
				V3.Page.RenderNumber(w, dt.Rows[i]["—умма"].ToString(),2);
				w.Write("</nobr></td>");

				if(lastTD) w.Write("<td colspan={0}>&nbsp;</td>",colspan3.ToString());

				w.Write("</tr>");
			}
		}


		public void RenderNaborDetails(TextWriter w,int cp1,int cp2,int cp3)
		{
			RenderNaborDetails(w,cp1,cp2,cp3,true);
		}
		public void RenderNaborDetails(TextWriter w,int cp1,int cp2,int cp3, bool fl)
		{
			Lib.Web.DataObjectModel.Web.V3.Page page=Lib.Web.DataObjectModel.Web.V3.Page.GetFromContext();
			int scale=3;

			foreach(V2.Docs.USL.NaborUsl nabor in this.Nabors)
			{
				w.Write("<tr class='GridRow' style=\"BACKGROUND-COLOR: white\">");
				if (fl) w.Write("<td colspan={0} align='center'><img src='/styles/detail.gif' border=0></td>",cp1);
				w.Write("<td>");
				if(!fl)w.Write("<img src='/styles/detail.gif' border=0>");
				if (nabor.MoveTo.Unavailable) //≈сли документ не доступен, то не доступна и позици€ документа, поэтому выводим код позиции а не код документа
				{
					//w.Write("#"+nabor._MoveTo+" (код позиции документа)");
					w.Write("# недоступно (код позиции документа)");
				}
				else
				{
					page.RenderLinkDoc(w,nabor.MoveTo._Document);
					w.Write(nabor.MoveTo.Document.FullName);
					page.RenderLinkEnd(w);
				}
				w.Write("</td>");
				w.Write("<td align='center'><img src='/styles/ok.gif' border=0></td>");
				w.Write("<td align='center'>---</td>");
				w.Write("<td align='right' nowrap>");
					V3.Page.RenderNumber(w, nabor._Kolichestvo,scale);
				w.Write("</td>");
				w.Write("<td colspan={0}></td>",cp2);
				w.Write("<td align='right' nowrap>");
					V3.Page.RenderNumber(w, nabor._Summa,2);
				w.Write("</td>");
				w.Write("<td colspan={0}></td>",cp3);
				w.Write("</tr>");
			}
		}


		public void RenderNaborOutDetails(TextWriter w,int cp1,int cp2,int cp3)
		{
			RenderNaborOutDetails(w,cp1,cp2,cp3,true);
		}

		public void RenderNaborOutDetails(TextWriter w,int cp1,int cp2,int cp3, bool fl)
		{
			DataTable dt=DtOUT();

			if (dt.Rows.Count==0) return;

			Lib.Web.DataObjectModel.Web.V3.Page page=Lib.Web.DataObjectModel.Web.V3.Page.GetFromContext();
			int scale=3;

			for(int i=0; i<dt.Rows.Count;i++)
			{
				w.Write("<tr class='GridRow' style=\"BACKGROUND-COLOR: #ccff99\">");
					if(fl)w.Write("<td colspan={0} align='center'><img src='/styles/detail.gif' border=0></td>",cp1);
					w.Write("<td>");
						if(!fl)w.Write("<img src='/styles/detail.gif' border=0>");
						V2.Docs.Doc moveFrom=new Doc(dt.Rows[i][" одƒокумента"].ToString());
						if (moveFrom.Unavailable) //≈сли документ не доступен, то не доступна и позици€ документа, поэтому выводим код позиции а не код документа
							w.Write("#"+dt.Rows[i][" одƒокумента"].ToString()+" (код документа)");
						else
						{
							page.RenderLinkDoc(w,moveFrom._ID);
							w.Write(moveFrom.FullName);
							page.RenderLinkEnd(w);
						}

					w.Write("</td>");
					w.Write("<td align='center'>---</td>");
					w.Write("<td align='center'><img src='/styles/ok.gif' border=0></td>");
					w.Write("<td align='right' nowrap>");
						V3.Page.RenderNumber(w, dt.Rows[i][" оличество"].ToString(),scale);
					w.Write("</td>");
					w.Write("<td colspan={0}></td>",cp2);
					w.Write("<td align='right' nowrap>");
						V3.Page.RenderNumber(w, dt.Rows[i]["—умма"].ToString(),2);
					w.Write("</td>");
					w.Write("<td colspan={0}></td>",cp3);
				w.Write("</tr>");
			}
		}

		#region Ќаборы”слуг
		public string _Nabors {get{return GetProp("nabors",new Kesco.Lib.Web.Entities.LoadDelegate(LoadNabors));}set{SetProp("nabors",value);}}
		public NaborUsl[] Nabors
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Nabors);
				NaborUsl[] arr = new NaborUsl[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new NaborUsl(col[i]);
				return arr;
			}
		}
		public string _NaborsOriginal
		{
			get
			{
				return props.ContainsKey("nabors")?props["nabors"]:"";
			}
		}

		public void LoadNabors()
		{
			DataTable dt = new DataTable();
			if( _Guid.Length > 0 )
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM Ќаборы”слуг WHERE Guidќказанной”слуги»сход€щей='"+_Guid+"'",dt);

			NaborUsl n;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				n=new NaborUsl (dt.Rows[i][" одЌабора”слуг"].ToString());
				n.Populate(dt.Rows[i],NaborUsl.DefaultMapping);
				col.Add(n._ID);
			}

			props["nabors"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

		}

		public DataTable GetNabors()
		{
			DataTable dt = new DataTable();

			if(!this.New)
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(String.Format(@"
				select u. одќказанной”слуги,n.* from vwќказанные”слуги u
				inner join Ќаборы”слуг n on n.Guidќказанной”слуги»сход€щей=u.Guidќказанной”слуги
				where u. одƒокумента={0}",this.ID)
				,dt);
			}

			return dt;
		}
		#endregion

		static FactUsl()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add(" одќказанной”слуги","id");
			defaultMapping.Add(" одƒокумента","document");
			defaultMapping.Add(" од”часткаќтправки¬агона","ship");
			defaultMapping.Add("јгент1","agent1");
			defaultMapping.Add("јгент2","agent2");
			defaultMapping.Add(" од–есурса","resource");
			defaultMapping.Add("–есурс–ус","resourcerus");
			defaultMapping.Add("–есурсЋат","resourcelat");
			defaultMapping.Add(" оличество","kolichestvo");
			defaultMapping.Add(" од≈диницы»змерени€","unit");
			defaultMapping.Add(" оэффициент","mcoef");
			defaultMapping.Add("÷енаЅезЌƒ—","costoutnds");
			defaultMapping.Add(" од—тавкиЌƒ—","stavkands");
			defaultMapping.Add("—уммаЌƒ—","summands");
			defaultMapping.Add("—уммаЅезЌƒ—","summaoutnds");
			defaultMapping.Add("¬сего","vsego");
			defaultMapping.Add("ѕор€док","order");
			defaultMapping.Add("Ќомер¬агона","numvagon");
			defaultMapping.Add("ќтправка¬агона","deliveryvagon");
			defaultMapping.Add(" одќтправки¬агона","deliveryid");
			defaultMapping.Add("ѕеревыставлена","isrecalc");
			defaultMapping.Add("Guidќказанной”слуги","guid");
		}

		public FactUsl(string id):base(id,"FactUsl",Kesco.Lib.Web.DataObjectModel.Env.Docs)
		{
		}

		public FactUsl(System.Data.DataRow row) : base()
		{
			//this._ID = row[" од–есурса"];
			_ResourceRus = row["–есурс–ус"].ToString();
			_Kolichestvo = row[" оличество"].ToString();
			_Unit = row[" од≈диницы»змерени€"].ToString();
			_CostOutNDS = row["÷енаЅезЌƒ—"].ToString();
			_SummaOutNDS = row["—уммаЅезЌдс"].ToString();
			_SummaNDS = row["—уммаЌдс"].ToString();
			_Vsego = row["¬сего"].ToString();
		}

		/// <summary>
		///  онструктор услуги по GUID.
		/// —перва создаетс€ услуга с отрицательным Id, далее по GIUD заполн€ютс€ свойства и обновл€етс€ Id этого объекта
		/// </summary>
		/// <param name="guid">GUID оказанной услуги</param>
		public FactUsl( Guid guid ) : this( GetNewID() )
		{
			LoadFactUslFromGuid( guid );
		}

		/// <summary>
		/// «агрузка объекта по GUID
		/// </summary>
		/// <param name="guid">GUID оказанной услуги</param>
		private void LoadFactUslFromGuid( Guid guid )
		{
			const string PREFIX = "FactUsl";
			Hashtable contextDict = GetContextDict();
			string guidId = PREFIX + _ID;

			DataTable dt = new DataTable();

			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( @"
SELECT
	u. одќказанной”слуги
	,u. одƒокумента
	,u.јгент1
	,u.јгент2
	,u. од”часткаќтправки¬агона
	,u. од–есурса
	,u.–есурс–ус
	,u.–есурсЋат
	,u. оличество
	,u. од≈диницы»змерени€
	,u.÷енаЅезЌƒ—
	,u. од—тавкиЌƒ—
	,u.—уммаЌƒ—
	,u.—уммаЅезЌƒ—
	,u.¬сего
	,u.ѕор€док
	,u.»зменил
	,u.»зменено
	,u. оэффициент
	,уч.Ќомер¬агона
	,'' ќтправка¬агона
	,уч. одќтправки¬агона
	,u.Guidќказанной”слуги
FROM vwќказанные”слуги u (nolock)
	LEFT JOIN dbo.vwќтправка¬агонов”частки уч ON u. од”часткаќтправки¬агона = уч. од”часткаќтправки¬агона
WHERE Guidќказанной”слуги = '" + guid.ToString() + "'", dt );

			if( dt.Rows.Count == 1 )
			{
				Populate( dt.Rows[0], defaultMapping );

				//  опирование пропсов существующего объекта в контекст
				contextDict[ PREFIX + _ID ] = contextDict[ guidId ];
			}

			contextDict.Remove( guidId );
		}


		public string Recalc(Lib.Web.DataObjectModel.Web.V3.Page page, string oldValue, string inx, string name, string whatDo, int scale)
		{
			/*
			 Ёлемент = 1 - поле ѕродукт
					   2 - поле ÷ена
					   3 - поле  оличество
					   4 - поле —умма
					   5 - поле Ќƒ—
					   8 - поле ¬сего
			 */
			string res = "";

			if (whatDo.Equals("")) return "";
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
				return "";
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
				case 50: // изменение Ќƒ—
					_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
					_summaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS,2);
					_vsego= _summaOutNDS+_summaNDS;
					break;
				case 51: //перерасчет обратно Ќƒ—
					_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)((double)_summaOutNDS*_stavkaNDS),2);
					_vsego= _summaOutNDS+_summaNDS;
					break;
				case 53: //принудительное задание ндс
					_summaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS,2);
					break;

				case 60: // изменение јкциза
				case 61: // перерасчет обратно јкциза
				case 63: // принудительное задание јкциза
					break;

				case 70: // изменение √—ћ
				case 71: // перерасчет обратно √—ћ
				case 73: // принудительное задание √—ћ
					break;

				case 80: //изменение ¬сего и перерасчет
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

								if(page!=null)
									page.V3CS_Alert("¬ результате округлени€ были слегка завышены налоги.");
								else
									res = "¬ результате округлени€ были слегка завышены налоги.";
							}
							else
							{
								_vsego = _summaOutNDS +_summaNDS;
								if(page!=null)
									page.V3CS_Alert("¬ результате округлени€ была изменено значение ¬сего.");
								else
									res = "¬ результате округлени€ была изменено значение ¬сего.";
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
						if(page!=null)
							page.V3CS_Alert("ќкругление прошло не удачно.");
						else
							res = "ќкругление прошло не удачно.";
					}
					break;
				case 81: // перерасчет обратно ¬сего
					_vsego= _summaOutNDS+_summaNDS;

					break;
				case 83: // принудительное задание ¬сего
					_vsego= Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego,2);
					break;
			}

			_CostOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_costOutNDS, scale * 2), scale * 2);
			_SummaOutNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaOutNDS, scale), scale);
			_SummaNDS= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_summaNDS, scale), scale);
			_Vsego= Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( Kesco.Lib.Web.ConvertExtention.Convert.Round(_vsego, scale), scale);

			if( !IsPropModified( "vsego" ) && int.Parse(inx)*10+int.Parse(whatDo) == 81 )
				props.Add( "@vsego", props["vsego"] );

			return res;
		}

		public void Cancel()
		{
			if(props.Count>0)
			{
				DictionaryEntry[] arr = new DictionaryEntry[props.Count];
				props.CopyTo(arr,0);

				foreach(DictionaryEntry item in arr)
				{
					string prop = (string)item.Key;

					if(prop.StartsWith("@"))
					{
						props.Remove(prop);
					}
				}
			}
		}
		public void SaveLocal()
		{
			if(props.Count>0)
			{
				DictionaryEntry[] arr = new DictionaryEntry[props.Count];
				props.CopyTo(arr,0);

				foreach(DictionaryEntry item in arr)
				{
					string prop = (string)item.Key;
					string val  = (string)item.Value;

					if(prop.StartsWith("@"))
					{
						string np = prop.Remove(0,1);
						if(props.ContainsKey(np))
						{
							props[np] = val;
						}
						else
						{
							props.Add(np,val);
						}
					}
				}
			}
		}
		public override void Save()
		{
			if(this._Document.Length==0 || this._Document.Equals("0"))
			{
				SaveLocal();
			}
			else
			{
				base.Save();
			}
		}

		#region —охранение наборов

		void RenderCmdTextSaveNabors(StringWriter w)
		{
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_NaborsOriginal); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Nabors);	 //inserted

			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSaveNaborUpdate(w,_pos);
				else RenderCmdTextSaveNaborInsert(w,_pos);
		}

		void RenderCmdTextSaveNaborInsert(StringWriter w, string _Nabor)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT Ќаборы”слуг(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
			w.Write(")");
			if (_Nabors.Length>0&&New) RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;

		}
		void RenderCmdTextSaveNaborUpdate(StringWriter w, string _Nabor)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE Ќаборы”слуг SET");
			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
			w.Write("\nWHERE  одЌабора”слуг="+_Nabor);

			if(n==0) w.GetStringBuilder().Length=pos; //отмен€ем чего записали
			else modifiedCounter+=n;
		}


		void RenderCmdTextSaveNaborInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _Nabor)
		{

			USL.NaborUsl Nabor = new USL.NaborUsl (_Nabor);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			//RenderCmdTextParameter(w,ref colpos,ref n,	" одќказанной”слуги»сход€щей","@ID");
			RenderCmdTextParameter(w,ref colpos,ref n,	"Guidќказанной”слуги»сход€щей","@Guid","st");
			//if(Nabor.IsPropModified("moveto"))			RenderCmdTextParameter(w,ref colpos,ref n,	" одќказанной”слуги¬ход€щей",Nabor._MoveTo);
			if(Nabor.IsPropModified("moveto"))			RenderCmdTextParameter(w,ref colpos,ref n,	"Guidќказанной”слуги¬ход€щей",Nabor._MoveTo,"st");
			if(Nabor.IsPropModified("kol"))				RenderCmdTextParameter(w,ref colpos,ref n,	" оличество",Nabor._Kolichestvo);
			if(Nabor.IsPropModified("summa"))			RenderCmdTextParameter(w,ref colpos,ref n,	"—умма",Nabor._Summa);
			if(Nabor.IsPropModified("freekol"))			RenderCmdTextParameter(w,ref colpos,ref n,	"ѕроизвольное оличество",Nabor._FreeKol);

			RenderCmdTextParameter(w,ref colpos,ref n,	"»зменил",p._CurrentEmployee); //добавл€ем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"»зменено","GetUTCDate()");	   //добавл€ем всегда

			n-=3;
		}


		#region Old

//		void RenderCmdTextSaveNabors(StringWriter w)
//		{
//			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._NaborsOriginal); //deleted (по аналогии с тригерами)
//			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._Nabors);	 //inserted
//
//			foreach(string _pos in del)
//				if(!ins.Contains(_pos))
//					RenderCmdTextSaveNaborDelete(w,_pos);
//
//			foreach(string _pos in ins)
//				if(del.Contains(_pos)) RenderCmdTextSaveNaborUpdate(w,_pos);
//				else RenderCmdTextSaveNaborInsert(w,_pos);
//		}
//		void RenderCmdTextSaveNaborInsert(StringWriter w, string _Nabor)
//		{
//
//			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
//
//			w.Write("\nINSERT Ќаборы”слуг(");
//			colpos=w.GetStringBuilder().Length;
//			w.Write("\n)VALUES(");
//			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
//			w.Write(")");
//			RenderCmdTextOnError(w);
//
//			if(n>0)	modifiedCounter+=n;
//			else w.GetStringBuilder().Length=pos;
//
//		}
//		void RenderCmdTextSaveNaborUpdate(StringWriter w, string _Nabor)
//		{
//
//			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
//
//			w.Write("\nUPDATE Ќаборы”слуг SET");
//			RenderCmdTextSaveNaborInsertUpdateParameters(w,ref colpos, ref n, _Nabor);
//			w.Write("\nWHERE  одЌабора”слуг="+_Nabor);
//			RenderCmdTextOnError(w);
//			if(n==0) w.GetStringBuilder().Length=pos; //отмен€ем чего записали
//			else modifiedCounter+=n;
//		}
//
//		void RenderCmdTextSaveNaborDelete(StringWriter w, string _Nabor)
//		{
//
//			if (this._ID.Length>0)
//			{
//				w.Write("\nSET @moveID="+this._ID);
//				w.Write("\nDELETE Ќаборы”слуг WHERE  одќказанной”слуги»сход€щей=@moveID");
//			}
//			else
//				w.Write("\nDELETE Ќаборы WHERE  одЌабора”слуг="+_Nabor);
//			RenderCmdTextOnError(w);
//			modifiedCounter++;
//		}
//
//
//		void RenderCmdTextSaveNaborInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _Nabor)
//		{
//
//			NaborUsl Nabor = new NaborUsl (_Nabor);
//			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
//
//			RenderCmdTextParameter(w,ref colpos,ref n,	" одќказанной”слуги»сход€щей","@moveID");
//			if(Nabor.IsPropModified("moveto"))			RenderCmdTextParameter(w,ref colpos,ref n,	" одќказанной”слуги¬ход€щей",Nabor._MoveTo);
//			//if(Nabor.IsPropModified("movefrom"))		RenderCmdTextParameter(w,ref colpos,ref n,	" одƒвижени€—о—клада",Nabor._MoveFrom);
//			if(Nabor.IsPropModified("summa"))				RenderCmdTextParameter(w,ref colpos,ref n,	" оличество",Nabor._Summa);
//
//			RenderCmdTextParameter(w,ref colpos,ref n,	"»зменил",p._CurrentEmployee); //добавл€ем всегда
//			RenderCmdTextParameter(w,ref colpos,ref n,	"»зменено","GetUTCDate()");	   //добавл€ем всегда
//
//			n-=3;
//		}
//
		#endregion

		#endregion

	}

	public class NaborUsl: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}

		public string _Summa	{get{return GetProp("summa");} set{ SetProp("summa",value);}}
		public double Summa {get{return _Summa.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Summa);}}

		public string _Kolichestvo	{get{return GetProp("kol");} set{ SetProp("kol",value);}}
		public double Kolichestvo {get{return _Kolichestvo.Length==0?0:Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(_Kolichestvo);}}

		public string _FreeKol	{get{return GetProp("freekol");} set{ SetProp("freekol",value);}}
		public bool FreeKol {get{return _FreeKol.Length==0?false:Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_FreeKol);}}

		public string _MoveTo	{get{return GetProp("moveto");} set{ SetProp("moveto",value);}}
		public string _MoveToId	{get{return GetProp("movetoId", false);} set{ SetProp("movetoId",value);}}
		/// <summary>
		/// !!! »спользование конструктора с GUID-ом приводит к SQL запросу при каждом обращении
		/// </summary>
		public FactUsl MoveTo
		{
			get
			{
				if( _MoveToId.Length > 0 )
					return new FactUsl( _MoveToId );
				else if( _MoveTo.Length > 0 )
				{
					FactUsl fu = new FactUsl( new Guid( _MoveTo ) );
					_MoveToId = fu._ID;
					return fu;
				}
				else
					return null;
			}
		}

		public string _MoveFrom
		{
			get { return GetProp("movefrom"); }
			set { SetProp("movefrom",value); }
		}
		public FactUsl MoveFrom
		{
			get { return _MoveFrom.Length==0?null:new FactUsl(new Guid(_MoveFrom)); }
		}

		public NaborUsl(string id):base(id,"NaborUsl",Kesco.Lib.Web.DataObjectModel.Env.Docs){}
		static NaborUsl()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add(" одЌабора”слуг","id");
			defaultMapping.Add("—умма","summa");
			defaultMapping.Add(" оличество","kol");
			defaultMapping.Add("Guidќказанной”слуги¬ход€щей","moveto");
			defaultMapping.Add("Guidќказанной”слуги»сход€щей","movefrom");
			defaultMapping.Add("ѕроизвольное оличество","freekol");
		}
		public override void Load()
		{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM Ќаборы”слуг WHERE  одЌабора”слуг="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
		}

	}

}
