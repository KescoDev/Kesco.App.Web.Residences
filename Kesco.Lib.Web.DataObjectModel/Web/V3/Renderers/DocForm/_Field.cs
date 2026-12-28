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
	/// Summary description for DocFieldRenderer.
	/// </summary>
	public class _Field:Renderer
	{
		string name;
		string desc;
		protected KescoControl control;
		public V3.DocPage2 DocPage2 {get{return (V3.DocPage2)Page;}}


		public override void Render(TextWriter w)
		{
			w.Write("<tr>");
			
			w.Write("<td");
			if(desc!=null&&desc.Length>0) w.Write(" title=\"{0}\"",desc);
			if(!control.Height.IsEmpty) w.Write(" valign=\"top\"");
			w.Write(" nowrap>{0}:</td>",name);


			w.Write("<td id=\"{0}\" width=\"100%\">",control.ID);
			control.RenderContent(w);
			w.Write("</td>");
			w.Write("</tr>");
		}
		public _Field(string name, string desc, KescoControl control)
		{
			this.name=name;
			this.desc=desc;
			this.control = control;
		}
		public _Field(Kesco.Lib.Web.DocTypes.Field fld, KescoControl control):
			this (fld.ToString("name",null), fld._Description, control)
		{
		}
	}
}
