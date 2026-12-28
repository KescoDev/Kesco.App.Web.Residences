using System;
using System.Xml;
using System.Collections;
using System.Text;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public delegate void HelperDelegate(XmlElement el);
	public class Helper
	{
		System.Web.HttpContext context;
		ArrayList controls;
		XmlElement elCmd;
		XmlElement elData;
		XmlElement elView;

		public event HelperDelegate ClientRequest;
		public event HelperDelegate SaveState;
		public event HelperDelegate LoadState;
		
		void AssignEls(XmlDocument doc)
		{
			
			elView = (XmlElement)doc.SelectSingleNode("Form/View");
			if (elView==null) doc.DocumentElement.AppendChild(elView=doc.CreateElement("View"));
				
			elData = (XmlElement)doc.SelectSingleNode("Form/Data");
			if (elData==null) doc.DocumentElement.AppendChild(elData=doc.CreateElement("Data"));

			elCmd =	(XmlElement)doc.SelectSingleNode("Form/Command");
		
		}
		
		public XmlElement ElCmd
		{
			get
			{
				return elCmd;
			}
		}
		public XmlElement ElData
		{
			get
			{
				return elData;
			}
		}
		public XmlElement ElView
		{
			get 
			{
				return elView;
			}
		}
		



		public System.Web.HttpContext HTTPContext
		{
			get
			{
				return context;
			}
		}

		public ArrayList Controls
		{
			get
			{
				return controls;
			}
		}


		public Helper(System.Web.HttpContext context)
		{
			this.context=context;
			controls=new ArrayList();
		}

		protected virtual void OnClientRequest(XmlElement el)
		{
			switch(elCmd.GetAttribute("name"))
			{
				default: if(ClientRequest!=null) ClientRequest(el); break;
			}
		}
		
		protected virtual void OnSaveState()
		{
			if(SaveState!=null) SaveState(ElData);

			//foreach(IKescoControl ctrl in controls) ctrl.SaveState(ElData,ElView);

			
		}
		void OnLoadState()
		{
			//foreach(IKescoControl ctrl in controls) ctrl.LoadState(ElData);
			
			if(LoadState!=null) LoadState(elData);
		}

		public void ProcessClientRequest()
		{
			XmlDocument doc = new XmlDocument();
			doc.Load(context.Request.InputStream);
			AssignEls(doc);
			
			if (ElCmd!=null)
				try
				{
					OnLoadState();
					
					//foreach(IKescoControl ctrl in controls) ctrl.ProcessRequest(ElCmd);

					switch(elCmd.GetAttribute("name"))
					{
						default: OnClientRequest(ElCmd); break;
					}
					
					OnSaveState();
				}
				catch(Exception ex)
				{
					Alert(elCmd,ex.Message);
				}

			doc.Save(context.Response.OutputStream);
			context.Response.End();
		}
		
		
		#region Set
		public bool Set(string key, string value)
		{
			elData.SetAttribute(key,value);
			return true;
		}
		public bool Set(string key, bool value)
		{
			elData.SetAttribute(key,value.ToString());
			return true;
		}
		public bool Set(string key, int value)
		{
			elData.SetAttribute(key,value.ToString());
			return true;
		}

		#endregion

		#region Get
		public int GetInt32(string key)
		{
			return int.Parse(elData.GetAttribute(key));
			
		}

		public string GetString(string key)
		{
			return elData.GetAttribute(key);
		}
		#endregion

		
	
		public string GetClientCode()
		{
			XmlDocument doc = new XmlDocument();
			doc.AppendChild(elData=doc.CreateElement("Form"));
			AssignEls(doc);
			
			OnSaveState();

						
			System.IO.StringWriter w = new System.IO.StringWriter();
			

			w.WriteLine("<xml id=\"frmXml\">"+doc.OuterXml+"</xml>"+@"
<script language=""javascript"">
<!--

var commandId = 0;	
var el=null;
var elC;
var elV;
var elD;
function assignELs()
{
	elV=frmXml.selectSingleNode('Form/View');
	elD=frmXml.selectSingleNode('Form/Data');
	elC=frmXml.selectSingleNode('Form/Command[@id=""'+commandId+'""]');
}
assignELs();

function doSrvCmd(cmd,arg)
{
	commandId++;
	//var el;
	var http = new ActiveXObject(""Msxml2.XMLHTTP"");
	http.open(""POST"", """+context.Request.Url+@""", false);

	var list=frmXml.selectNodes('//Command');	
	for(var i=list.length-1;i>=0;i--) list[i].parentNode.removeChild(list[i]);
	
	el = frmXml.documentElement;
	
	if (arguments.length>0) //добавл€ем серверную команду с произвольным числом параметров
	{
		frmXml.documentElement.appendChild(el=frmXml.createElement('Command'));
		
		el.setAttribute('name',cmd);
		el.setAttribute('id',commandId);
		for(var i=1;i<arguments.length;i++) el.setAttribute('arg'+(i-1),arguments[i]);
	}



	http.send(frmXml.xml);
	if(http.status!=200) 
	{
		alert(""—ервер вернул:\n""+http.status+"" ""+http.statusText);
		return;
	}
	
	if(!frmXml.loadXML(http.responseText))
	{
		alert('Ќиасилил.');
		window.opener=this;
		window.close();
	};
	assignELs();

	el=frmXml.selectSingleNode('//Command[@id=""'+commandId+'""]');
	
	if (elC!=null) window.execScript(elC.getAttribute('script'));
}
");
			//foreach(KescoControl ctrl in controls) ctrl.RenderClientCode(w);
		
			w.WriteLine("-->");
			w.WriteLine("</script>");

			return w.ToString();
		}

		
		public string GetRefreshScript()
		{
			
			return "";
		}


















		
		public void ShowModalDialog(string url, string successScript)
		{
			ShowModalDialog(elCmd,url,successScript);
		}
		
		public void Alert(string message)
		{
			Alert(elCmd,message);
		}
		public void AlertAndNavigate(string message, string url)
		{
			AlertAndNavigate(elCmd,message,url);
		}
		public void Navigate(string url)		
		{
			Navigate(elCmd,url);
		}
	

		#region Static
		
		public static void Alert(XmlElement el, string message)
		{
			el.SetAttribute("message",message);
			el.SetAttribute("script","var el=frmXml.selectSingleNode('//Command');if(el!=null)alert(el.getAttribute('message'));");
		}
		public static void AlertAndNavigate(XmlElement el, string message, string url)
		{
			el.SetAttribute("message",message);
			el.SetAttribute("url",url);
			el.SetAttribute("script","var el=frmXml.selectSingleNode('//Command');if(el!=null){alert(el.getAttribute('message'));kescoWindow_navigate(el.getAttribute('url'));}");
		
		}
		
		public static void DialogClose(XmlElement el, bool success)
		{
			DialogClose(el,success?"true":"false");
		}
		public static void DialogClose(XmlElement el, string returnValue)
		{
			el.SetAttribute("script","window.opener=this;window.returnValue="+returnValue+";window.close();");
		}

		public static void ShowModalDialog(XmlElement el, string url, string successScript)
		{
			el.SetAttribute("url",url);

			string script = @"
var el=frmXml.selectSingleNode('//Command');
if(el!=null)
{
	var result=Kesco.windowShowModalDialog(el.getAttribute('url'));
	if (result>0) {"+successScript+@"}
}";
			el.SetAttribute("script",script);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="el"></param>
		/// <param name="rez">0</param>
		/// <param name="val"></param>
		/// <param name="parentaction">1</param>
		public static void DialogClose(XmlElement el, int rez, string val, int parentAction)
		{
			el.SetAttribute("script",string.Format(@"
document.cookie='DlgRez={0};domain={3};path=/';
document.cookie='RetVal={1};domain={3};path=/';
document.cookie='ParentAction={2};domain={3};path=/';
window.opener=this;window.close();",rez,val,parentAction,Kesco.Lib.Web.Config.Settings.domain));

		}
		
		
		
		
		public static void DialogOpen(XmlElement el)
		{
		
		}

		public static void Reload(XmlElement el)
		{
			Navigate(el,"document.location.href");
		}
		public static void Navigate(XmlElement el, string url)
		{
			el.SetAttribute("script","kescoWindow_navigate("+url+");");
		}
		
		
		#endregion
	}

}