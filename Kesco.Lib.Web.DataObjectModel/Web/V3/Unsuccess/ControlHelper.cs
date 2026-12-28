using System;
using System.Xml;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for ControlHelper.
	/// </summary>
	public class ControlHelper
	{
		string name;
		




		public string Name
		{
			get{return name;}
		}
		public virtual void ProcessRequest(XmlElement el)
		{
		
		}
		public virtual void  RenderClientCode(System.IO.TextWriter writer)
		{
		}
		public virtual void  RenderRefreshScript(System.IO.TextWriter writer)
		{
		}
		public ControlHelper(string name)
		{
			this.name=name;
		}
		public virtual void LoadState(XmlElement elData)
		{

		}
		public virtual void SaveState(XmlElement elData, XmlElement elView)
		{
		
		}
	}
}
