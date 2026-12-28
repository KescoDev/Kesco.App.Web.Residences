using System;
using System.IO;
namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for DropDownList4Select.
	/// </summary>
	public class DropDownList4Select:Renderer
	{
		EntityRenderer entityRenderer;
		
		public virtual void RenderHeader(TextWriter w, ref int h)
		{
			
		}

		public virtual void RenderItem(TextWriter w, string _entity, ref int h)
		{
			w.Write("<td><nobr>");
			entityRenderer.SetLinkBanned(true);
			entityRenderer.Render(w,_entity);
			w.Write("</nobr></td>");
		}



		public DropDownList4Select(EntityRenderer entityRenderer)
		{
			this.entityRenderer=entityRenderer;
		}
	}
}
