using System.Web;
using System.IO;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class UnitRenderer : EntityRenderer
	{
		public override void RenderContent( TextWriter w, string _entity )
		{
			Entity = _entity.Length == 0 ? null : new V2.Resources.Unit( _entity );
			V2.Resources.Unit rc = (V2.Resources.Unit) Entity;

			if( rc != null )
			{
				if( rc.Unavailable )
				{
					w.Write( "#" + rc._ID );
				}
				else
				{
					HttpUtility.HtmlEncode( rc._Name, w );
				}
			}
		}


		public override void RenderContent( TextWriter w )
		{
			V2.Resources.Unit u = (V2.Resources.Unit) Entity;
			if( u == null ) return;
			if( u.Unavailable ) w.Write( "#" + u._ID );
			else
			{
				w.Write( "<span title=\"" );
				HttpUtility.HtmlAttributeEncode( u.Name, w );
				w.Write( "\">" );

				HttpUtility.HtmlEncode( u._SymbolRus, w );
				w.Write( "</span>" );
			}
		}


		public UnitRenderer()
		{
		}
	}
}