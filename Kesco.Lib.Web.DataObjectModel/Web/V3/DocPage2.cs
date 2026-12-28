using System.IO;
using System.Web.UI;
using Kesco.Lib.Web.DataObjectModel.Web.V3.Renderers.DocForm;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class DocPage2 : DocPage
	{
		public Business.V2.Docs.Doc Doc
		{
			get { return doc; }
		}

		private _Form formRenderer;

		public _Form FormRenderer
		{
			get { return formRenderer; }
		}


		protected override void Render( HtmlTextWriter w )
		{
			w.Write( "<html>" );

			w.Write( "<head>" );
			// заголовок
			w.Write( "<title>" );
			RenderTitle( w );
			w.Write( "</title>" );

			// стили
			w.Write( "<style type=\"text/css\">" );
			w.Write( Styles.ToString() );
			w.Write( "\n</style>" );

			// скрипт

			w.Write( "</head>" );

			w.Write( "<body>" );

			RenderSigns( w );
			RenderHeader( w );
			formRenderer.Render( w );

			RenderMenu( w );
			RenderMessages( w );

			RenderClientCode( w );

			w.Write( "</body>" );

			w.Write( "</html>" );
		}


		public void PostCommand( string cmd, params string[] args )
		{
			V3_ProcessClientCommand( cmd );
		}


		public void RenderNumber2( TextWriter w )
		{
			this.RenderNumber( w );
		}


		public DocPage2()
		{
			formRenderer = new _Form();
		}
	}
}