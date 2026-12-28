using System;
using System.IO;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for BaseDocs.
	/// </summary>
	public class MultiSelect:KescoControl
	{
		V3.Select select = null;
		public V3.Select Select
		{
			get{return select;}
			set{select=value;}
		}
		public override void RenderContent(TextWriter writer)
		{
			if (select!=null) select.RenderControl((System.Web.UI.HtmlTextWriter)writer);
			
		}


		public MultiSelect()
		{
		}

	}
}
