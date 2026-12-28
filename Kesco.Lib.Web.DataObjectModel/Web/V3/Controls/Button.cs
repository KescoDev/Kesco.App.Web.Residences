using System;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for Button.
	/// </summary>
	public class Button:KescoControl
	{
		public string text;

		public override void RenderContent(System.IO.TextWriter w)
		{
			w.Write("<input type=\"button\" value=\"{0}\" ",text);
			
			w.Write(" style=\"width:{0}; height:{1}; \"", this.Width, this.Height);
			w.Write("if(document.activeElement==this) onclick=\"doSrvCmd('V3EV_Control','{0}', 'click');\" ",ID);
				

			w.Write(">");
		}
		public event EventHandler Click;
		public override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "click": OnClick(new EventArgs()); break;
				default:base.V3_ProcessClientCommand (name); break;
			}
			
		}
		public virtual void OnClick(EventArgs e)
		{
			if(Click!=null) Click(this,e);
		}
		
		public Button()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
