using System;
using System.Web.UI;
using System.IO;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2; 

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public delegate string GetResourceDelegate();
	
	public class PersonBankProps:Control,V4.ICliendCommandProcessor
	{

		public new V3.Page Page
		{
			get
			{
				if(page==null) page = (V3.Page)System.Web.HttpContext.Current.Handler;
				return page;
			}
		}

		bool readOnly=false;
		public bool ReadOnly
		{
			get{return readOnly;}	
			set
			{
				readOnly=value;
				personOKPO.ReadOnly=personRSData.ReadOnly=true;
				personSelect.ReadOnly=personRS.ReadOnly=readOnly;
			}	
		}

		public GetResourceDelegate GetResource{get{return getResource;}set{getResource=value;}}
		GetResourceDelegate getResource=null;


		V3.Page page = null;
		System.Web.UI.WebControls.Unit width = System.Web.UI.WebControls.Unit.Empty;
		public System.Web.UI.WebControls.Unit Width{get{return width;}set{width=value;}}


		Control content;
		V3.Person personSelect;
		V3.String personLabel;
		V3.String personData;
		V3.String personDataLabel;
		
		V3.Sklad  personRS;
		V3.String personRSLabel;
		V3.String personRSData;
		V3.String personRSDataLabel;
		V3.String personOKPO;
		V3.String personOKPOLabel;


		public Control Content {get{return content;} set{content=value;}}
		public V3.Person PersonSelect {get{return personSelect;} set{personSelect=value;}}
		public V3.String PersonLabel {get{return personLabel;} set{personLabel=value;}}

		public V3.String PersonData {get{return personData;} set{personData=value;}}
		public V3.String PersonDataLabel {get{return personDataLabel;} set{personDataLabel=value;}}
		public V3.Sklad  PersonRS {get{return personRS;} set{personRS=value;}}
		public V3.String PersonRSLabel {get{return personRSLabel;} set{personRSLabel=value;}}
		public V3.String PersonRSData {get{return personRSData;} set{personRSData=value;}}
		public V3.String PersonRSDataLabel {get{return personRSDataLabel;} set{personRSDataLabel=value;}}
		
		public V3.String PersonOKPO {get{return personOKPO;} set{personOKPO=value;}}
		public V3.String PersonOKPOLabel {get{return personOKPOLabel;} set{personOKPOLabel=value;}}
		
		
		protected override void OnInit(EventArgs e)
		{
			if(!Page.listeners.Contains(this)) Page.listeners.Add(this);
			base.OnInit (e);
		
	
			#region PersonLabel
			personLabel=new String();
			personLabel.ReadOnly=true;
			personLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			personLabel.Page=page;
			personLabel.ID="personLabel"+ID;			
			page.v3Controls.Add(personLabel.ID,personLabel);		
			#endregion

			#region PersonSelect
			personSelect=new Person();
			personSelect.Width=new System.Web.UI.WebControls.Unit("100%");
			personSelect.Page=page;
			personSelect.ID="personSelect"+ID;			
			personSelect.V3EV_Changed+=new ChangedEventHandler(personSelect_V3EV_Changed);  
			page.v3Controls.Add(personSelect.ID,personSelect);		
			#endregion

			#region PersonDataLabel
			personDataLabel=new String();
			personDataLabel.ReadOnly=true;
			personDataLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			personDataLabel.Page=page;
			personDataLabel.ID="personDataLabel"+ID;					
			page.v3Controls.Add(personDataLabel.ID,personDataLabel);		
			#endregion
			
			#region PersonData
			personData=new String();
			personData.ReadOnly=true;	
			personData.Width=new System.Web.UI.WebControls.Unit("100%");
			personData.Page=page;
			personData.ID="personData"+ID;			
			page.v3Controls.Add(personData.ID,personData);		
			#endregion


			#region PersonOKPOLabel
			personOKPOLabel=new String();
			personOKPOLabel.ReadOnly=true;			
			personOKPOLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			personOKPOLabel.Page=page;
			personOKPOLabel.ID="personOKPOLabel"+ID;			
			page.v3Controls.Add(personOKPOLabel.ID,personOKPOLabel);		
			#endregion


			#region PersonOKPO
			personOKPO=new String();
			personOKPO.Width=new System.Web.UI.WebControls.Unit("100%");
			personOKPO.Page=page;
			personOKPO.ID="personOKPO"+ID;
			page.v3Controls.Add(personOKPO.ID,personOKPO);		
			#endregion
		




			#region PersonRSLabel
			personRSLabel=new String();
			personRSLabel.ReadOnly=true;
			personRSLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			personRSLabel.Page=page;
			personRSLabel.ID="personRSLabel"+ID;				
			page.v3Controls.Add(personRSLabel.ID,personRSLabel);		
			#endregion

			#region PersonRS
			personRS=new Sklad();
			personRS.Width=new System.Web.UI.WebControls.Unit("100%");
			personRS.Page=page;
			personRS.ID="personRS"+ID;			
			personRS.V3EV_Changed+=new ChangedEventHandler(personRS_V3EV_Changed); 
			personRS.V3EV_BeforeSearch+=new EventHandler(personRS_V3EV_BeforeSearch);
			page.v3Controls.Add(personRS.ID,personRS);		
			#endregion

			#region PersonRSDataLabel
			personRSDataLabel=new String();
			personRSDataLabel.ReadOnly=true;
			personRSDataLabel.Width=new System.Web.UI.WebControls.Unit("100%");
			personRSDataLabel.Page=page;
			personRSDataLabel.ID="personRSDataLabel"+ID;			
			page.v3Controls.Add(personRSDataLabel.ID,personRSDataLabel);		
			#endregion

			#region PersonRSData
			personRSData=new String();
			personRSData.Width=new System.Web.UI.WebControls.Unit("100%");
			personRSData.Page=page;
			personRSData.ID="personRSData"+ID;			
			page.v3Controls.Add(personRSData.ID,personRSData);		
			#endregion

			

			if (page.IsPrintVersion) Expanded=true;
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
					w.Write("<span style=\"width:130px\">"); 
					personLabel.Render(w);  
				w.Write("</span></td>");
				w.Write("<td>"); 
					RenderButton(w);
				w.Write("</td>");
				w.Write("<td width=\"100%\">"); 
					personSelect.Render(w);
				w.Write("</td>");
			w.Write("</tr>");
		}

		protected override void RenderChildren(HtmlTextWriter w)
		{
			if (!Expanded&&!page.IsPrintVersion&&!this.ReadOnly) return;
//			if (!Expanded&&!page.IsPrintVersion&&!getReadOnly()) return;
			
			w.Write("<tr id='content{0}'>",ID);
				w.Write("<td>&nbsp;</td>"); 
				w.Write("<td colspan=2>");
					w.Write("<table cellSpacing=0 cellPadding=0 border=0 width=\"100%\">");
						
			if (personSelect.Value.Length>0)   
			{
				w.Write("<tr>");
					w.Write("<td width=\"150px\">");
						personDataLabel.Render(w); 						
					w.Write("</td>");
					w.Write("<td >"); 								
						RenderContactButton(w);
						personData.Render(w);
					w.Write("</td>");							
				w.Write("</tr>");

				w.Write("<tr>");
					w.Write("<td width=\"150px\">");
						PersonOKPOLabel.Render(w); 						
					w.Write("</td>");
					w.Write("<td>"); 								
						PersonOKPO.Render(w);						
					w.Write("</td>");							
				w.Write("</tr>");


			}

			//Расчетный счет
			w.Write("<tr>");
			w.Write("<td width=\"150px\">");
			personRSLabel.Render(w); 
			w.Write("</td>");
			w.Write("<td>"); 								
			personRS.Render(w);
			w.Write("</td>");							
			w.Write("</tr>");

			if (personRS.Value.Length>0)
			{
				w.Write("<tr>");
					w.Write("<td width=\"150px\">");
						personRSDataLabel.Render(w); 
					w.Write("</td>");
					w.Write("<td >"); 								
						personRSData.Render(w);
					w.Write("</td>");							
				w.Write("</tr>");
			}
					w.Write("</table>");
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

		protected void RenderContactButton(HtmlTextWriter w)
		{
			if (page.IsPrintVersion||this.ReadOnly) return; 
			w.Write("&nbsp;<a href=\"#\" onclick=\"doSrvCmd('Listener','{1}','GetContact');\" id=\"knt{0}\"><img border=\"0\" src=\"/styles/contact.gif\"></a>&nbsp;",ID,ListenerIndex);
		
		}
		
	
		void GetContact(string dialogResult)
		{
			
			
			if (personSelect.Value.Length==0){page.V3CS_Alert("Для выбора контакта необходимо указать лицо!"); return;}
			if(dialogResult==null)
			{				

				//onclick=\"doSrvCmd('Listener',{0},'click','',alert(v4state.Serialize()));\">",listenerIndex);

				page.JS.Write("doSrvCmd('Listener','{0}','GetContact',Kesco.windowShowModalDialog('contact.aspx?personid={1}&inx={0}',null,{2}));",
					ListenerIndex,
					personSelect.Value,					
					page.AddJSArg(new V3.DialogWindowFeatures(600,130,true,true).ToString()));
				
				return;
			}


			if (dialogResult!=null&&dialogResult.Length>0)	
			{
				personData.Value="";
				V2.Person p= new Business.V2.Person(personSelect.Value);
				if (!p.Unavailable) 
				{
					personOKPO.Value=p._Okpo; 
					if (personRS.Value.Length==0)	personRS.TryFindSingleValue();

					V2.Person.Card crd=p.GetCard(DateTime.Today);
					if (crd!=null)
						personData.Value = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
				}

				personData.Value+=(personData.Value.Length>0?", "+dialogResult:"");
			}

			personRS.SetFocus();
			
		}

		
		public void ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "changed": 
					Expanded=!Expanded;
					Page.Refresh(ID,new RenderDelegate(RenderTableMain4Delegate));
					break;	
				case "GetContact": 	
					GetContact(page.ElCmd.HasAttribute("arg2")?page.ElCmd.GetAttribute("arg2"):null);
					//Page.Refresh(ID,new RenderDelegate(RenderTableMain4Delegate));
					break;	
			}
		}

	
		
		
		private void personSelect_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.NewValue.Equals(e.OldValue)) return;
			PersonSelect_InfoSet(e.NewValue, true);
		}

		public void PersonSelect_InfoSet(string v, bool fl)
		{
			PersonSelect_InfoSet(v,fl,false);
		}
		public void PersonSelect_InfoSet(string v, bool fl, bool rs)
		{
			personData.Value="";
			personOKPO.Value="";
			if (!rs) 
			{
				personRS.Value="";
				personRSData.Value="";
			}
			personSelect.Value = v;
	
			if (personSelect.Value.Length>0)
			{
				V2.Person p= new Business.V2.Person(personSelect.Value);
				if (!p.Unavailable) 
				{
					personOKPO.Value=p._Okpo; 
					if (personRS.Value.Length==0)	personRS.TryFindSingleValue();
		
					V2.Person.Card crd=p.GetCard(DateTime.Today);
					if (crd!=null)
						personData.Value = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
					Expanded=true;
				}
				
			}
			personData.RefreshRequired=true;
			if (fl)
			{
				Page.Refresh(ID,new RenderDelegate(RenderTableMain4Delegate));
				page.V3CS_SetFocus("knt"+ID);
			}
		}

	
		private void personRS_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			personRSData.Value="";
			if (personRS.Value.Length>0)
			{
				V2.Persons.Sklad2 s=new Business.V2.Persons.Sklad2(personRS.Value); 
				if (!s.Unavailable)
				{
					V2.Person p= s.Hranitel;
					if (!p.Unavailable) 
					{
						string _currency=getResource();
						if(_currency.Length==0)_currency=Kesco.Lib.Web.DataObjectModel.Env._RusCurrency; 
						personRSData.Value = "№" + s.Name + " в ";

						V2.Person.Card crd=p.GetCard(DateTime.Today);
						if (crd!=null)
							personRSData.Value += crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
						else
							personRSData.Value += p._Name;
				
						if (s.Filial.Length>0)	personRSData.Value+= " в " + s.Filial;
						if (p._Bik.Length>0&&_currency.Equals(_currency=Kesco.Lib.Web.DataObjectModel.Env._RusCurrency)) personRSData.Value+=", БИК " + p._Bik;
						if (p._Swift.Length>0&&_currency.Equals(_currency=Kesco.Lib.Web.DataObjectModel.Env._RusCurrency)) personRSData.Value+=", SWIFT " + p._Swift;
		
						if (p._Ks.Length>0) personRSData.Value+=", КС " + p._Ks;
					}
					if (personSelect.Value.Length==0) PersonSelect_InfoSet(s._Rasporyaditel,false,true);
				}
			}
			personRSData.RefreshRequired=true;
			Page.Refresh(ID,new RenderDelegate(RenderTableMain4Delegate));
		}

		private void personRS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			personRS.DataSource.Rasporyaditel.Clear();
			if (personSelect.Value.Length>0) 			
				personRS.DataSource.Rasporyaditel.Add(int.Parse(personSelect.Value));
			personRS.DataSource.Rasporyaditel.Enabled=personRS.DataSource.Rasporyaditel.Fixed=(personRS.DataSource.Rasporyaditel.Count>0);
			
			if(getResource!=null)
			{
				string _currency=getResource();
				if(_currency.Length>0)	
				{
					personRS.DataSource.Resource.Add(int.Parse(_currency));
					personRS.DataSource.Resource.Enabled=personRS.DataSource.Resource.Fixed=(personRS.DataSource.Resource.Count>0);
				}
			}
			
		}

		
	}
}
