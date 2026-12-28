using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.IO;
using System.Xml;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Renderers.DocForm
{
	/// <summary>
	/// Summary description for DocFormRenderer.
	/// </summary>
	public class _Form:Renderer
	{
		protected ArrayList fields = new ArrayList();
		public ArrayList Fields	{get{return fields;}}
		
		public override void Render(TextWriter w)
		{
			w.Write("<table>");
			foreach(Renderer fld in fields) fld.Render(w);
			w.Write("</table>");
		}


		
	}
}
