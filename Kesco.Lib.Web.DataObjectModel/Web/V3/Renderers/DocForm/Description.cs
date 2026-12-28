using System;
using System.IO;
using Controls1=Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Renderers.DocForm
{
	/// <summary>
	/// Summary description for Description.
	/// </summary>
	public class Description:V3.Renderer
	{
		public V3.DocPage2 DocPage2 {get{return (V3.DocPage2)Page;}}
		String desc;

		public override void Render(System.IO.TextWriter w)
		{
			w.Write("<tr>");
			
			w.Write("<td");
			w.Write(" valign=\"top\"");
			w.Write(" nowrap>{0}:</td>",DocPage.rc4DocPage.GetString("descriptionCaption"));


			w.Write("<td id=\"{0}\" width=\"100%\">",desc.ID);
			desc.RenderContent(w);
			w.Write("</td>");
			w.Write("</tr>");
			
		}

		
		public Description():base()
		{
			desc = new V3.String();
			desc.ID="DocDescr";
			desc.Width=new System.Web.UI.WebControls.Unit("100%");
			desc.Height=new System.Web.UI.WebControls.Unit("45px");
			desc.MultiLine=true;
			desc.ReadOnly=!DocPage2.DocEditable;
			desc.Binder=new V3.Binder(DocPage2.Doc,"_Description");
			desc.Page=page2;
			Page.v3Controls.Add(desc.ID,desc);
		}
	}
}
