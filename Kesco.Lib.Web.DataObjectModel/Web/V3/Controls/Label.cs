using System;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class Label : KescoControl
	{
		public override void V3_SaveState()
		{
			if( Visible )
			{
				if( master != null && master.RefreshRequired )
					refreshRequered = true;

				if( refreshRequered && !Page.Request.HttpMethod.Equals( "GET" ) )
					Page.JS0.Write( "document.all('{0}').innerHTML={1};", ID, Page.AddJSArg( GetContent() ) );
			}
		}


		public override void V3_LoadState()
		{
		}


		public override void RenderContent( System.IO.TextWriter w )
		{
			OnPreRender( new EventArgs() );
			RenderValueText( w );
			RenderNtf( w );
		}
	}
}