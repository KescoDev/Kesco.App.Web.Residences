using System.Web.UI;
using Page = Kesco.Lib.Web.DataObjectModel.Web.V3.Page;


namespace Kesco.Lib.Web.DataObjectModel.Web.Handlers
{
	public class SamplePage : Page
	{
		private V3.Employee empl1;
		private V3.Employee empl2;


		protected override void V3_Init()
		{
			base.V3_Init();

			empl1 = new V3.Employee();
			empl1.ID = "empl1";
			empl1.Width = new System.Web.UI.WebControls.Unit( "200px" );
			Controls.Add( empl1 );
			v3Controls.Add( empl1.ID, empl1 );

			empl2 = new V3.Employee();
			empl2.ID = "empl2";
			empl2.Width = new System.Web.UI.WebControls.Unit( "200px" );
			Controls.Add( empl2 );
			v3Controls.Add( empl2.ID, empl2 );
		}


		protected override void Render( System.Web.UI.HtmlTextWriter writer )
		{
			base.Render2( writer );
		}


		public override void RenderBody( System.IO.TextWriter w )
		{
			HtmlTextWriter htw = new HtmlTextWriter( w );
			empl1.RenderControl( htw );
			empl2.RenderControl( htw );
		}


		public SamplePage()
		{
		}
	}
}