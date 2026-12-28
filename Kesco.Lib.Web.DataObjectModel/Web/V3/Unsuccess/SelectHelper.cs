using System;
using System.Xml;
using System.Text.RegularExpressions;
using System.IO;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for SelectHelper.
	/// </summary>
	public class SelectHelper: ControlHelper	
	{
		int id=int.MinValue;
		string text="";

	
		public int ID
		{
			get
			{
				return id;
			}
		}
		public string Text
		{
			get
			{
				return text;
			}
		}
	
		public bool IsUndefined
		{
			get
			{
				return id==int.MinValue;
			}
		}

		public event HelperDelegate SetValue;

		public void SrvSetEmpty()
		{
			this.id=int.MinValue;	
			this.text="";
		}
		public void SrvSetValue(int id, string text)
		{
			this.id=id;
			this.text=text;
		}
		public override void ProcessRequest(XmlElement el)
		{
			if(!Name.Equals(el.GetAttribute("arg0"))) return;

			switch(el.GetAttribute("name"))
			{
				case "SelectHelper_Changed": OnChanged(el); break;
				case "SelectHelper_SetValue": OnSetValue(el); break;
			}
		}
		
		


		public virtual void OnChanged(XmlElement el)
		{
			
		}
		public virtual void OnSetValue(XmlElement el)
		{
			string _id = el.GetAttribute("arg1");
			id = Regex.IsMatch(_id,"^\\d+$")?int.Parse(_id):int.MinValue;
			
			if (SetValue!=null) SetValue(el);

			el.SetAttribute("script","if(document.popup!=null)document.popup.hide();refresh();");
		}
		public override void RenderClientCode(System.IO.TextWriter writer)
		{
			writer.WriteLine("document.all('"+Name+"').onbeforedeactivate=function(){onBeforeDeactivate('"+Name+"')};");
			writer.WriteLine("document.all('"+Name+"').onkeydown=function(){onKeyDown('"+Name+"')};");
		}
		public override void RenderRefreshScript(System.IO.TextWriter writer)
		{
			writer.WriteLine("document.all('"+Name+"').value=elV.getAttribute('"+Name+"');");
		
		}
		protected void ShowPopup(XmlElement el)
		{
			string name = el.GetAttribute("arg0");
			string script = @"
var cnt = document.all('"+name+@"');
var popup=window.createPopup();
document.popup=popup;
document.popup_arr=new Array();
document.popup_arg='';
var doc=popup.document;
doc.body.style.backgroundColor = '#e4e4e4';
doc.body.style.border = 'solid black 1px';
doc.body.innerHTML=elC.getAttribute('popupContent');

for(i=0;i<doc.all.length;i++)
	if (doc.all[i].getAttribute('popup_cmd')!=null) 
	{
		document.popup_arr.push(doc.all[i].getAttribute('popup_cmd'));
		doc.all[i].onclick=function(){doSrvCmd('SelectHelper_SetValue','"+Name+@"',this.popup_cmd);};
		doc.all[i].onmouseout=function(){document.popup_arg='';document.popup_refresh();};
		doc.all[i].onmouseover=function(){document.popup_arg=this.popup_cmd;document.popup_refresh();};
		doc.all[i].style.cursor='default';
	}

document.popup_mvNext = function()
{
	var n=-1;
	for(var i=0;i<document.popup_arr.length;i++) if(document.popup_arr[i]==document.popup_arg) n=i;
	if (n==-1||n==document.popup_arr.length-1) n=0
	else n++;
	document.popup_arg=document.popup_arr[n]
	document.popup_refresh();
}
document.popup_mvPrev=function()
{
	var n=-1;
	for(var i=0;i<document.popup_arr.length;i++) if(document.popup_arr[i]==document.popup_arg) n=i;
	if (n==-1||n==0) n=document.popup_arr.length-1
	else n--;
	document.popup_arg=document.popup_arr[n]
	document.popup_refresh();
}
document.popup_refresh=function()
{
	var doc=document.popup.document;
	for(i=0;i<doc.all.length;i++)
		if (doc.all[i].getAttribute('popup_cmd')!=null)
			if(doc.all[i].getAttribute('popup_cmd')==document.popup_arg)
			{
				doc.all[i].style.backgroundColor = '#bbbbFF';
				doc.all[i].scrollIntoView(false);
			}
			else
			{
				doc.all[i].style.backgroundColor = '';
			}
}

popup.show(0, cnt.offsetHeight, Math.max(cnt.offsetWidth,400), 200 ,cnt);
event.returnValue=false;";

			
			
			el.SetAttribute("script",script);
		}



		public override void SaveState(XmlElement elData, XmlElement elView)
		{
			elView.SetAttribute(Name,IsUndefined?"":Text);
			elData.SetAttribute(Name,IsUndefined?"":ID.ToString());
		}
		public override void LoadState(XmlElement elData)
		{
			string _id = elData.GetAttribute(Name);
			id = Regex.IsMatch(_id,"^\\d+$")?int.Parse(_id):int.MinValue;
		}





		public SelectHelper(string name):base(name)
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
