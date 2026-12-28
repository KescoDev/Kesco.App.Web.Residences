using System.IO;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Renderers.DocForm
{
	public class NumberDate : Renderer
	{
		public V3.DocPage2 DocPage2
		{
			get { return (V3.DocPage2) Page; }
		}

		private V3.Date date;

		public V3.Date Date
		{
			get { return date; }
		}


		public override void Render( System.IO.TextWriter w )
		{
			w.Write( "<tr>" );
			w.Write( "<td valign=\"top\">{0}:</td>", DocPage.rc4DocPage.GetString( "numberOfDocument" ) );
			w.Write( "<td>" );
			RenderDocDateNumberInlineTable( w );
			w.Write( "</td>" );
			w.Write( "</tr>" );
		}


		private void RenderDocDateNumberInlineTable( TextWriter w )
		{
			w.Write( "<table cellpadding=\"0\" cellspacing=\"0\" width=\"100%\">" );
			w.Write( "<tr>" );

			w.Write( "<td nowrap valign=\"top\" style=\"PADDING:0px;\" width=\"150px\">" );
			DocPage2.RenderNumber2( w );
			w.Write( "</td>" );

			w.Write( "<td nowrap valign=\"top\" width=\"50px\" align=\"right\">{0}:</td>", DocPage.rc4DocPage.GetString( "dateOfDocument" ) );

			w.Write( "<td valign=\"top\" id=\"{0}\">", date.ID );
			date.RenderContent( w );
			w.Write( "</td>" );

			w.Write( "</tr>" );
			w.Write( "</table>" );
		}


		public NumberDate()
		{
			date = new V3.Date();

			date.ID = "DateDoc";
			date.Binder = new V3.Binder( DocPage2.Doc, "_Date" );
			date.Validator = new V3.RequiredValidator();
			date.ReadOnly = !DocPage2.DocEditable;
			date.V3EV_Changed += new ChangedEventHandler( date_V3EV_Changed );

			date.Page = Page;
			Page.v3Controls.Add( date.ID, date );
		}


		private void date_V3EV_Changed( KescoControl sender, ChangedEventArgs e )
		{
			DocPage2.PostCommand( "RefreshView" );
		}
	}
}