using System.IO;
using System.Web;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class DocTypeRenderer : EntityRenderer
	{
		public override void RenderContent( TextWriter w, string _entity )
		{
			Kesco.Lib.Web.DocTypes.DocType t = new Kesco.Lib.Web.DocTypes.DocType( _entity );
			if( t.Unavailable ) w.Write( "#" + _entity );
			else HttpUtility.HtmlEncode( t._Name, w );
		}


		public override void RenderContent( TextWriter w )
		{
			base.RenderContent( w );
		}
	}
}