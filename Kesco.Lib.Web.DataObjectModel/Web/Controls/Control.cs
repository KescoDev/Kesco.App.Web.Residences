/*
 * Базовый класс для наших контролов, реализует функциональность:
 * - частичное обновление контентета на клиенте
 * - обработка клиентских комманд
 * 
 *	конторл имеет идентификатор на сервере SID (это стандартный ClientID) и на клиенте CID (на клиенте
 *  идентификатор расширяется первым аргументом, это позволяет использовать один
 *  контрол для обслуживания списков, таблиц и т.п.) Для обращения к элементам DOM на клиенте надо использовать CID,
 *  для обращения с клиента на сервер соответственно SID
 *  при использовании вне таблиц, не рекомендуется параметры передавать, через аргумент args[0]
 *  
 *  
 * 
 * 
 * 
 * 
 */



using System;
using System.IO;
using W=System.Web.UI;
using System.Text;

namespace Kesco.Lib.Web.DataObjectModel.Web.Controls
{
	public class Control:W.Control
	{
		protected V3.Page page;
		string tagName=null;
		string[] args = new string[5];	//массив аргументов, которые с клиента передаются на сервер
										//непосредственно перед обработкой команды они перезаписываются значениями пришедшими с клиента


		public string Index
		{
			get{return args[0];}
			set{args[0]=value;}
		}
		
		public string TagName
		{
			get{return tagName;}
			set{tagName=value;}
		}
		
		public string SID {get{return ClientID;}}
		public string CID
		{
			get
			{
				return ClientID+ (args[0]==null||args[0].Length==0?"":"_"+args[0]);
			}
		}

		public string[] Args {get{return args;}}


		public string GetCommandReference(string name)
		{
			StringBuilder b = new StringBuilder();
			AppendCommandReference(b,name);
			return b.ToString();
		}
		public void AppendCommandReference(StringBuilder b, string name)
		{
			b.AppendFormat("doSrvCmd('{0}','{1}'",SID,name);
			for(int i=0;i<args.Length;i++) b.AppendFormat(",'{0}'",args[i]);
			b.Append(");");
		}


		
		public void DoWait()
		{
			
			StringWriter w0 = new StringWriter();
			W.HtmlTextWriter w = new W.HtmlTextWriter(w0);
			
			

			w.WriteBeginTag("div");

			w.AddStyleAttribute("position","relative");
			w.AddStyleAttribute("top","100px");
			w.AddStyleAttribute("left","120px");
			w.RenderBeginTag("div");

			w.RenderBeginTag("table");
			w.RenderBeginTag("tr");
			w.RenderBeginTag("td");
	
			
			w.AddAttribute("src","?_rc=icon&src=Loading.gif");
			w.AddAttribute("n","0");
			w.AddAttribute("onload","if(n==0){n++;"+GetCommandReference("WaitDone").Replace("doSrvCmd","doSrvCmdAsync")+"}");
			w.RenderBeginTag("img");
			w.RenderEndTag();
			
			w.RenderEndTag();//td

			w.RenderBeginTag("td");
			w.Write("Подождите, идет загрузка данных...");
			w.RenderEndTag();//td
			w.RenderEndTag();//tr
			w.RenderEndTag();//table
			
			w.RenderEndTag();//div 
			
			
			page.JS.Write("$('{0}').innerHTML='<div style=\"width:'+$('{0}').offsetWidth+'px;height:'+$('{0}').offsetHeight+'px;backgroundcolor:block;\">'+{1}+'</div>';",CID, page.AddJSArg(w0.ToString()));
		//	page.JS.Write("$('{0}').innerHTML={1};",CID, page.AddJSArg(w0.ToString()));



			//page.JS.Write("$('{0}').innerHTML={1};",CID,b.ToString());// GetCommandReference("WaitDone"));
		}
		public event EventHandler WaitDone;

		public void OnWaitDone(EventArgs e)
		{
			if(WaitDone!=null) WaitDone(this,e);
		}
		
		protected override void Render(W.HtmlTextWriter w)
		{
			if(tagName==null) base.Render(w);
			else
			{
				w.AddAttribute("id",ClientID);
				w.RenderBeginTag(tagName);
				RenderChildren(w);
				w.RenderEndTag();
			}
		}

		

		//обрабатывает команду пришедшую с клиента
		public virtual void ProcessCommand(string name)
		{
			switch(name)
			{
				case "WaitDone": OnWaitDone(EventArgs.Empty); break;
			}
		}
		

		public virtual void RefreshContent()
		{
			DataBind();
			StringWriter w = new StringWriter();
			RenderChildren(new W.HtmlTextWriter(w));
			page.JS.Write("$('{0}').innerHTML={1};",ClientID,page.AddJSArg(w.ToString()));
		}
		
		protected override void OnInit(EventArgs e)
		{
			page=this.Page as V3.Page;
			base.OnInit (e);
		}
	}
}
