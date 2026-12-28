using System.IO;
using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class ResourceRenderer : EntityRenderer
	{
		public override void Render( TextWriter w, string _value )
		{
			Entity = _value.Length == 0 ? null : new Business.V2.Resources.Resource( _value );
			Render( w );
		}


		public override void RenderContent( TextWriter w )
		{
			Business.V2.Resources.Resource rc = (Business.V2.Resources.Resource) Entity;
			if( rc == null ) return;
			if( rc.Unavailable ) w.Write( "#" + rc._ID );
			else HttpUtility.HtmlEncode( rc._Name, w );
		}


		public ResourceRenderer()
		{
			url = Env.ResourcesParameters[ "resource_form" ];
		}
	}
}