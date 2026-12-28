using System.IO;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class SkladRenderer : EntityRenderer
	{
		public override void RenderContent( TextWriter w, string _entity )
		{
			Sklad2 s = new Sklad2( _entity );

			if( s.Unavailable ) w.Write( "#" + _entity );
			else HttpUtility.HtmlEncode( s.Name, w );
		}


		public SkladRenderer()
		{
			url = Env.PersonsParameters[ "store_form" ];
		}
	}
}