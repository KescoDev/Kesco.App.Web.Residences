using System.IO;
using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class ThemeRenderer : EntityRenderer
	{
		public override void RenderContent( TextWriter w, string _entity )
		{
			Business.V2.Persons.Theme t = new Business.V2.Persons.Theme( _entity );

			if( t.Unavailable ) w.Write( "#" + _entity );
			else
			{
				HttpUtility.HtmlEncode( t._Name, w );
			}
		}


		public ThemeRenderer()
		{
			url = Env.ThemesParameters[ "theme_form" ];
		}
	}
}