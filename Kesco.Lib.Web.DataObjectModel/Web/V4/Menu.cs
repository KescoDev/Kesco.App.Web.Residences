using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	/// <summary>
	/// Summary description for Menu.
	/// </summary>
	public class Menu:Control,ICliendCommandProcessor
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
		
		
		protected override void Render(HtmlTextWriter w)
		{
			w.Write("<div id=\"{0}\"",ClientID);
			w.Write(" style=\"position:absolute;display:none;width:100;background-Color:menu; border: outset 3px gray\"");
			w.Write(">");
			w.Write("меню");
			w.Write("</div>");
		}



		
		public void ProcessClientCommand(string name)
		{
			XmlElement el=Page.ElCmd;
			
			switch(name)
			{
				case "move":
					//OnNodeMoved(new TreeNodeMovedEventArgs(
					//	el.GetAttribute("arg2"),
					//	el.GetAttribute("arg3"),
					//	el.GetAttribute("arg4").Equals("1")
					//	));
					break;
			}
		}
		


		public Menu()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
