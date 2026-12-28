using System;
using System.Web.UI;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace Kesco.Lib.Web.DataObjectModel.Web.Controls
{
	/// <summary>
	/// Summary description for ImgButton.
	/// </summary>
	public class ImgButton:Button
	{
		bool disabled=false;
		string src;
		string title=string.Empty;
		

		public event EventHandler Click;

		public string Src
		{
			get{return src;}
			set{src=value;}
		}
		public string Title
		{
			get{return title;}
			set{title=value;}
		}
		public bool Disabled
		{
			get{return disabled;}
			set{disabled=value;}
		}
		
		protected override void Render(HtmlTextWriter w)
		{
		
		
			StringBuilder b = new StringBuilder();
			w.AddAttribute("type","image");
			
			w.AddAttribute("id",CID);
			if(disabled)
			{
				w.AddAttribute("disabled",null);
				w.AddAttribute("src",IconHandler.GetReference("Buttons.Disabled."+src));
				w.AddAttribute("tabindex","-1");
			}
			else
			{
				w.AddAttribute("src",IconHandler.GetReference("Buttons."+src));
				if(Click!=null)
				{
					b.Append("if(document.activeElement==this){");
					AppendCommandReference(b,"click");
					b.Append("}");
					w.AddAttribute("onclick",b.ToString());
				}
			}
			





			if(title.Length>0) w.AddAttribute("title",title,true);

			w.RenderBeginTag("input");
			w.RenderEndTag();
			//			onmouseover=OnPageNavMouseOver(); 
			//          onmouseout=OnPageNavMouseOut();  
		}
		
		
		public override void ProcessCommand(string name)
		{
			switch(name)
			{
				case "click":OnClick(EventArgs.Empty); break;
				default: base.ProcessCommand(name); break;
			}
		}

		protected virtual void OnClick(EventArgs e)
		{
			if(Click!=null) Click(this,EventArgs.Empty);
		}

	}
}
