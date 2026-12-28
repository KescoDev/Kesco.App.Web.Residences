using System.Web;
using System.IO;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class BProjectRenderer : EntityRenderer
	{
		public override void RenderContent( TextWriter w, string _entity )
		{
			V2.Persons.BizProject b = new V2.Persons.BizProject( _entity );

			if( b.Unavailable ) w.Write( "#" + _entity );
			else HttpUtility.HtmlEncode( b._Name, w );
		}


		public BProjectRenderer()
		{
			url = Env.BProjectParameters[ "bproject_search" ];
		}
	}
}