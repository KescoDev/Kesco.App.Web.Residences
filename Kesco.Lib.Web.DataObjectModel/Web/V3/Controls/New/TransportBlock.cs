using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2; 



namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for TransportBlock.
	/// </summary>
	public class TransportBlock:Control,V4.ICliendCommandProcessor
	{
		public new V3.Page Page
		{
			get
			{
				if(page==null) page = (V3.Page)System.Web.HttpContext.Current.Handler;
				return page;
			}
		}

		V3.Page page = null;
		System.Web.UI.WebControls.Unit width = System.Web.UI.WebControls.Unit.Empty;
		public System.Web.UI.WebControls.Unit Width{get{return width;}set{width=value;}}


		String doverennost;
		String doverennostLabel;

		String voditel;
		String voditelLabel;

		String avtomobil;
		String avtomobilLabel;

		String avtomobilNomer;
		String avtomobilNomerLabel;

		String pritsepNomer;
		String pritsepNomerLabel;

		public String Doverennost {get{return doverennost;} set{doverennost=value;}}
		public String DoverennostLabel {get{return doverennostLabel;} set{doverennostLabel=value;}}
		public String Voditel {get{return voditel;} set{voditel=value;}}
		public String VoditelLabel {get{return voditelLabel;} set{voditelLabel=value;}}
		public String Avtomobil {get{return avtomobil;} set{avtomobil=value;}}
		public String AvtomobilLabel {get{return avtomobilLabel;} set{avtomobilLabel=value;}}
		public String AvtomobilNomer {get{return avtomobilNomer;} set{avtomobilNomer=value;}}
		public String AvtomobilNomerLabel {get{return avtomobilNomerLabel;} set{avtomobilNomerLabel=value;}}
		public String PritsepNomer {get{return pritsepNomer;} set{pritsepNomer=value;}}
		public String PritsepNomerLabel {get{return pritsepNomerLabel;} set{pritsepNomerLabel=value;}}


		bool readOnly=false;
		public bool ReadOnly
		{
			get{return readOnly;}	
			set
			{
				readOnly=value;
				Doverennost.ReadOnly=  
				Voditel.ReadOnly=
				Avtomobil.ReadOnly=
				AvtomobilNomer.ReadOnly=
				PritsepNomer.ReadOnly=readOnly;}
		}

		protected override void OnInit(EventArgs e)
		{
			if(!Page.listeners.Contains(this)) Page.listeners.Add(this);
			base.OnInit (e);

			#region doverennost
			doverennost=new String();
			doverennost.Width=new System.Web.UI.WebControls.Unit("100%");
			doverennost.Page=page;
			doverennost.ID="doverennost"+ID;			
			page.v3Controls.Add(doverennost.ID,doverennost);		
			#endregion
			#region doverennostLabel
			doverennostLabel=new String();
			doverennostLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			doverennostLabel.Page=page;
			doverennostLabel.ID="doverennostLabel"+ID;
			doverennostLabel.ReadOnly=true;			
			page.v3Controls.Add(doverennostLabel.ID,doverennostLabel);		
			#endregion
			#region voditel
			voditel=new String();
			voditel.Width=new System.Web.UI.WebControls.Unit("100%");
			voditel.Page=page;
			voditel.ID="voditel"+ID;			
			page.v3Controls.Add(voditel.ID,voditel);		
			#endregion
			#region voditelLabel
			voditelLabel=new String();
			voditelLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			voditelLabel.Page=page;
			voditelLabel.ID="voditelLabel"+ID;
			voditelLabel.ReadOnly=true;			
			page.v3Controls.Add(voditelLabel.ID,voditelLabel);		
			#endregion
			#region avtomobil
			avtomobil=new String();
			avtomobil.Width=new System.Web.UI.WebControls.Unit("100%");
			avtomobil.Page=page;
			avtomobil.ID="avtomobil"+ID;			
			page.v3Controls.Add(avtomobil.ID,avtomobil);		
			#endregion
			#region avtomobilLabel
			avtomobilLabel=new String();
			avtomobilLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			avtomobilLabel.Page=page;
			avtomobilLabel.ID="avtomobilLabel"+ID;
			avtomobilLabel.ReadOnly=true;			
			page.v3Controls.Add(avtomobilLabel.ID,avtomobilLabel);		
			#endregion
			#region avtomobilNomer
			avtomobilNomer=new String();
			avtomobilNomer.Width=new System.Web.UI.WebControls.Unit("100%");
			avtomobilNomer.Page=page;
			avtomobilNomer.ID="avtomobilNomer"+ID;			
			page.v3Controls.Add(avtomobilNomer.ID,avtomobilNomer);		
			#endregion
			#region avtomobilNomerLabel
			avtomobilNomerLabel=new String();
			avtomobilNomerLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			avtomobilNomerLabel.Page=page;
			avtomobilNomerLabel.ID="avtomobilNomerLabel"+ID;
			avtomobilNomerLabel.ReadOnly=true;			
			page.v3Controls.Add(avtomobilNomerLabel.ID,avtomobilNomerLabel);		
			#endregion
			#region pritsepNomer
			pritsepNomer=new String();
			pritsepNomer.Width=new System.Web.UI.WebControls.Unit("100%");
			pritsepNomer.Page=page;
			pritsepNomer.ID="pritsepNomer"+ID;			
			page.v3Controls.Add(pritsepNomer.ID,pritsepNomer);		
			#endregion
			#region pritsepNomerLabel
			pritsepNomerLabel=new String();
			pritsepNomerLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			pritsepNomerLabel.Page=page;
			pritsepNomerLabel.ID="pritsepNomerLabel"+ID;
			pritsepNomerLabel.ReadOnly=true;			
			page.v3Controls.Add(pritsepNomerLabel.ID,pritsepNomerLabel);		
			#endregion
		}

		int ListenerIndex
		{
			get
			{
				return Page.listeners.IndexOf(this);
			}
		}

		public bool Expanded
		{
			get
			{
				return Page.El.GetAttribute("L"+ListenerIndex).Equals("1");
			}
			set
			{
				Page.El.SetAttribute("L"+ListenerIndex,value?"1":"0");
			}
		}


		protected void RenderTableMain4Delegate(TextWriter w)
		{
			HtmlTextWriter hw = new HtmlTextWriter(w);
			RenderTableMain(hw);
		}
		protected override void Render(HtmlTextWriter w)
		{
			w.Write("<span id=\"{0}\">",ID);
			RenderTableMain(w);	
			w.Write("</span>");
		}
		protected void RenderTableMain(HtmlTextWriter w)
		{			
			w.Write("<table cellspacing=\"0\"  style=\"margin-top:5px;margin-bottom:2px;\" cellpadding=\"0\" border=\"0\"");
			if(width!=System.Web.UI.WebControls.Unit.Empty) w.Write(" width=\"{0}\"",width.ToString());
			w.Write(">");
			
			RenderFirstRow(w);
			RenderChildren(w);			

			w.Write("</table>"); 			
		}

		protected void RenderFirstRow(HtmlTextWriter w)
		{				
			w.Write("<tr>");
				w.Write("<td style=\"Padding:0px\">"); 
					w.Write("<span style=\"width:130px\"><i>Транспорт</i></span>"); 					
				w.Write("</td>");
			w.Write("<td>"); 
				RenderButton(w);
			w.Write("</td>");
				w.Write("<td width=\"100%\">"); 			
				w.Write("</td>");
			w.Write("</tr>");
		}
		protected override void RenderChildren(HtmlTextWriter w)
		{
			if (!Expanded&&!page.IsPrintVersion&&!this.ReadOnly) return;
			
			w.Write("<tr>"); 
				w.Write("<td>"); 
					doverennostLabel.Render(w); 
				w.Write("</td>");
				w.Write("<td></td>");
				w.Write("<td width=\"100%\">"); 
					doverennost.Render(w);
				w.Write("</td>");				
			w.Write("</tr>");
			w.Write("<tr>"); 
				w.Write("<td>"); 
					voditelLabel.Render(w); 
				w.Write("</td>");
				w.Write("<td></td>");
				w.Write("<td>"); 
					voditel.Render(w);
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>"); 
				w.Write("<td>"); 
					avtomobilLabel.Render(w); 
				w.Write("</td>");
				w.Write("<td></td>");
				w.Write("<td>"); 
					avtomobil.Render(w);
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>"); 
				w.Write("<td>"); 
					avtomobilNomerLabel.Render(w); 
				w.Write("</td>");
				w.Write("<td></td>");
				w.Write("<td>"); 
					avtomobilNomer.Render(w);
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>"); 
				w.Write("<td>"); 
					pritsepNomerLabel.Render(w); 
				w.Write("</td>");
				w.Write("<td></td>");
				w.Write("<td>"); 
					pritsepNomer.Render(w);
				w.Write("</td>");
			w.Write("</tr>");
		
		}
		
		protected void RenderButton(HtmlTextWriter w)
		{
			if(page.IsPrintVersion||this.ReadOnly) return;

			w.Write("<img ");
			w.Write(" tabindex=\"0\"");
			if(Expanded)
				w.Write(" src=\"?_rc=icon&src=DropDownPanelExpanded.gif\"");
			else
				w.Write(" src=\"?_rc=icon&src=DropDownPanelCollapsed.gif\"");
			w.Write(" onclick=\"if(document.activeElement==this)doSrvCmd('Listener','{0}','changed');\"",ListenerIndex);
			w.Write(" onkeydown=\"if(document.activeElement==this&&event.keyCode==32)checkbox_onclick('Listener','{0}','changed');\"",ListenerIndex);
			w.Write("/>");
		}

		public void ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "changed": 
					Expanded=!Expanded;
					Page.Refresh(ID,new RenderDelegate(RenderTableMain4Delegate));
					break;					
			}
		}
	}
}
