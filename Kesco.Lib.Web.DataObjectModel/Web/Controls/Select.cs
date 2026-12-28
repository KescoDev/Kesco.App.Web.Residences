using System;
using System.Web.UI;
using System.IO;
using System.Collections;
namespace Kesco.Lib.Web.DataObjectModel.Web.Controls
{
	/// <summary>
	/// 
	/// </summary>
	public class Select : Control
	{
		IEnumerable dataSource;
		public IEnumerable DataSource
		{
			get{return dataSource;}
			set{dataSource=value;}
		}


		protected override void RenderChildren(HtmlTextWriter w)
		{
			//информация о сервреной части контрола
			w.AddAttribute("sid",SID);	//server ID
			w.AddAttribute("argN",Args.Length.ToString()); //число аргументов
			for(int i=0;i<Args.Length;i++)w.AddAttribute("arg"+i,Args[i]); //сами аргументы
			
			w.AddAttribute("cellspacing","0");
			w.AddAttribute("cellpadding","0");
			w.AddAttribute("border","0");
			w.AddAttribute("onactivate","x_select_onactivate(this);");
			w.RenderBeginTag("table");

			w.RenderBeginTag("tr");

			w.AddAttribute("width","100px");
			w.AddStyleAttribute("background-color","white");
			
			w.AddStyleAttribute("border-left","1px solid");
			w.AddStyleAttribute("border-top","1px solid");
			w.AddStyleAttribute("border-bottom","1px solid");
			
			w.RenderBeginTag("td");
			
			w.AddAttribute("id","152cb56c-274d-43b0-85a3-4dfa04150633");
			w.AddAttribute("contentEditable","true");
			w.RenderBeginTag("div");

			w.AddAttribute("contentEditable","false");
			w.RenderBeginTag("a");

			w.Write("атэк-уфа");

			w.RenderEndTag();

			w.RenderEndTag();

			w.RenderEndTag();

			w.AddStyleAttribute("border-right","1px solid");
			w.AddStyleAttribute("border-top","1px solid");
			w.AddStyleAttribute("border-bottom","1px solid");

			w.RenderBeginTag("td");

			w.AddAttribute("id","55197d6f-8ced-45cd-abac-44fe788c8ced");
			w.AddAttribute("value","...");
			w.AddAttribute("type","button");

			w.AddAttribute("onclick","");
			w.AddStyleAttribute("font-size","8pt");
			w.AddStyleAttribute("width","20px");
			w.AddStyleAttribute("width","17px");
			w.RenderBeginTag("input");

			w.RenderEndTag();//input
			w.RenderEndTag();//td

			w.RenderEndTag();//tr

			w.RenderBeginTag("tr");
			w.AddAttribute("colspan","2");
			w.AddAttribute("id","66d7a160-ffd8-4963-aa31-cd637d6f812a");
			w.RenderBeginTag("td");
			w.RenderEndTag();
			w.RenderEndTag();

			w.RenderEndTag();
		}


		public void GetButtonOnClick()
		{
		}


		public override void ProcessCommand(string name)
		{
			switch(name)
			{
				case "DropDown":OnDropDown(EventArgs.Empty); break;
				default: base.ProcessCommand(name); break;
			}
		}


		void OnDropDown(EventArgs e)
		{
			StringWriter w = new StringWriter();
			RenderDropDown(new HtmlTextWriter(w));

			page.JS.Write("$('{0}').all('66d7a160-ffd8-4963-aa31-cd637d6f812a').innerHTML={1};",CID,page.AddJSArg(w.ToString()));
		}


		void RenderDropDown(HtmlTextWriter w)
		{
			DataBind();
			w.AddStyleAttribute("position","relative");
			w.AddStyleAttribute("top","-1");
			w.RenderBeginTag("div");

			w.AddStyleAttribute("position","absolute");
			w.RenderBeginTag("div");
			w.Write("'"+DateTime.Now.ToString()+"'");

			w.RenderBeginTag("table");

			if(dataSource!=null)
				foreach(object obj in dataSource)
				{
					//onmouseover=x_list_select(this.parentElement)
					//onmouseout=
					//onclick=

					w.RenderBeginTag("tr");

					w.RenderBeginTag("td");
					w.Write(Args[1]);
					w.RenderEndTag();
					w.RenderBeginTag("td");

					w.Write(obj.ToString());
					w.RenderEndTag();
					w.RenderEndTag();
				}
			w.RenderEndTag();
			w.RenderEndTag();
			w.RenderEndTag();
		}


		public Select()
		{
			TagName="span";
		}
	}
}

