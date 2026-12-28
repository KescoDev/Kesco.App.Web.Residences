using System.Web;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class EmployeeRenderer : EntityRenderer
	{
		public override void RenderContent( TextWriter w, string _entity )
		{
			Kesco.Lib.Web.Corporate.Employee empl = new Kesco.Lib.Web.Corporate.Employee( _entity );
			if( empl.Unavailable ) w.Write( "#" + _entity );
			else HttpUtility.HtmlEncode( empl.UserName(true), w );
		}

  

		public override void RenderLink(TextWriter w, string _entity)
		{
			if (IsLinkRendering())
				w.Write("<a href=\"#\" onclick=\"Kesco.windowOpen('{0}?employeeId={1}', '_blank', null, 'empl');\">", url, _entity);
		}


		public override void RenderLink(TextWriter w, string _entity, string tabIndex)
		{
			if (IsLinkRendering())
				w.Write("<a href=\"#\" onclick=\"Kesco.windowOpen('{0}?employeeId={1}', '_blank', null, 'empl');\" tabIndex={2}>", url, _entity, tabIndex);
		}

        public virtual void RenderLink(TextWriter w, string _entity, string tabIndex, string className, string title)
        {
            if (IsLinkRendering())
                w.Write("<a href=\"#\" onclick=\"Kesco.windowOpen('{0}?employeeId={1}', '_blank', null, 'empl');\" {2} {3} {4}>",
                    url, _entity, string.IsNullOrEmpty(tabIndex) ? "" : "tabIndex ='" + tabIndex + "'",
                    className,
                    string.IsNullOrEmpty(title) ? "" : "title=\"" + title + "\"");
        }

		public override void RenderLinkEnd( TextWriter w )
		{
			if( IsLinkRendering() ) w.Write( "</a>" );
		}


		public EmployeeRenderer()
		{
			try
			{
				url = Env.PersonsParameters[ "person_form" ];
			}
			catch
			{
				url = "";
			}
		}

	}
}