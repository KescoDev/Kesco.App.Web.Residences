using System.Web;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class PlaceRenderer : EntityRenderer
	{
		public override void RenderContent( System.IO.TextWriter w, string _entity )
		{
			V2.Persons.Place pl = new V2.Persons.Place( _entity );
			if( pl.Unavailable ) w.Write( "#" + _entity );
			else HttpUtility.HtmlEncode( pl._Name, w );
		}
	}
}