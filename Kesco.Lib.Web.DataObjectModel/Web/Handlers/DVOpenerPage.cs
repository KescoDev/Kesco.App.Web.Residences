using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Web.Handlers
{
	public class DVOpenerPage:V3.Page 
	{
		public override void RenderTitle(TextWriter w)
		{
			w.Write("Открываем архив документов...");
		}


		protected override void Render(System.Web.UI.HtmlTextWriter w)
		{
			base.Render2 (w);
			w.Write("<LINK href=\"/STYLES/styles.css\" type=text/css rel=stylesheet >");
		}


		public override void RenderBody(TextWriter w)
		{
			w.Write("<table width='100%' height='100%' style='BACKGROUND-COLOR:white'>");
			w.Write("<tr>");
					w.Write("<td width='35%' align='right' valign='middle' noWrap>");
						w.Write("<img src=\"?_rc=icon&src=Loading.gif\"/>");
					w.Write("</td>");
					w.Write("<td width='65%' align='left' valign='middle' noWrap>");
						w.Write("<b>Подождите!!! Открывается архив документов ...</b>");
					w.Write("</td>");
				w.Write("</tr>");
			w.Write("</table>");
		}


		protected override void V3_Init()
		{
			base.V3_Init ();

			if (Request.QueryString["id"]!=null)
				OpenDoc(Request.QueryString["id"],new System.Threading.ThreadStart(MyClose));
			else 
				MyClose();
		}


		void MyClose()
		{
			V3CS_Close(false);
		}
	}
}
