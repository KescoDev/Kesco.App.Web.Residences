using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	/// <summary>
	/// Summary description for Select.
	/// </summary>
	public class Button:Control,ICliendCommandProcessor
	{
		V3.Page page = null;
		public new V3.Page Page
		{
			get
			{
				if(page==null) page = (V3.Page)System.Web.HttpContext.Current.Handler;
				return page;
			}
		}
		protected override void EnsureChildControls()
		{
			base.EnsureChildControls ();
			if(!Page.listeners.Contains(this)) Page.listeners.Add(this);
		}


		protected override void Render(HtmlTextWriter w)
		{
			int listenerIndex=Page.listeners.IndexOf(this);
			w.Write("<input type=\"button\" value=\"...\" onclick=\"doSrvCmd('Listener',{0},'click','',alert(v4state.Serialize()));\">",listenerIndex);
		}
		public void ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "click": OnClick(EventArgs.Empty); break;
			}
		}
	
		EventHandler click;
		public event EventHandler Click
		{
			add
			{
				click+=value;
			}
			remove
			{
				click-=value;
			}
		}
		protected virtual void OnClick(EventArgs e)
		{
			if(click!=null) click(this,e);
		}
	}
}
