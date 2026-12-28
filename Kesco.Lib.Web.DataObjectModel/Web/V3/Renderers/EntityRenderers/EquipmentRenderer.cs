using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
    public class EquipmentRenderer: EntityRenderer
    {

        public override void RenderLink(TextWriter w, string _entity, string className, string title)
        {
            if (IsLinkRendering())
                w.Write(
                    "<a href=\"#\" {2} {3} onclick=\"Kesco.windowOpen('{0}?id={1}', '_blank', null, 'empl');\">",
                    url, _entity, className.Length > 0 ? className : "", title.Length > 0 ? title : "");
        }
        


		public override void RenderLinkEnd( TextWriter w )
		{
			if( IsLinkRendering() ) w.Write( "</a>" );
		}


        public EquipmentRenderer()
		{
			try
			{
                url = Env.CorporateParameters["equipment_form"];
			}
			catch
			{
				url = "";
			}
		}
    }
}
