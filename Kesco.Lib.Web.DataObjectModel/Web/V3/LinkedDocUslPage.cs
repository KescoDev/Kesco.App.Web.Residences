using System;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class LinkedDocUslPage:V3.Page
	{
		int MrisId
		{
			get { return GetQueryStringIntParameter( "MrisId" ); }
		}

		protected override void V3_Init()
		{
			base.V3_Init ();

			if (MrisId==0) throw new Exception("Не указан код документа.\n Параметр MrisId указан не корректно.");
		}


		protected override void Render(System.Web.UI.HtmlTextWriter w)
		{
			Page page=V3.Page.GetFromContext();
			w.Write("<base target='_self'>");
			w.Write("<title>Услуги</title>");

			w.Write("<style type=\"text/css\">");
			w.Write(Styles.ToString());
			w.Write("\n</style>");


			w.Write("<table class='grid8' cellpadding='0px' cellspacing='0px'>");
				w.Write("<tr class='gridHeader'>");
				w.Write("<td align='center'>Документ выполненных работ, услуг</td>");
				w.Write("<td align='center'>Услуга</td>");
				w.Write("<td align='center'>Сумма с НДС</td>");
				w.Write("</tr>");
				//GetDocsUsl(w,page, MrisId);
			w.Write("</table><br><br><br>");

			w.Write("<div align='center' style='WIDTH:100%'>");
			w.Write("<input type='button' style='BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btCancel' value='  Закрыть' onclick='if(document.activeElement==this) window.close();'>");
			w.Write("</div>");

			RenderClientCode(w);
		}

        /*
        void GetDocsUsl(System.Web.UI.HtmlTextWriter w, Kesco.Lib.Web.DataObjectModel.Web.V3.Page page, int id)
        {

            V2.Docs.MRIS.MRIS mris=new Kesco.Business.V2.Docs.MRIS.MRIS(id.ToString());

            if (mris.Unavailable) return;

            DataTable dt=mris.GetDocsUsl();

                V2.Docs.Doc d=null;
                decimal sum=0M;
                for(int i=0; i<dt.Rows.Count;i++)
                {

                    w.Write("<tr>");
                        w.Write("<td>");
                            if (!dt.Rows[i]["КодДокумента"].ToString().Equals(""))
                            {
                                d=new Kesco.Business.V2.Docs.Doc(dt.Rows[i]["КодДокумента"].ToString());
                                if (!d.Unavailable)
                                {
                                    page.RenderLinkDoc(w,dt.Rows[i]["КодДокумента"].ToString());
                                    w.Write(d.FullName);
                                    page.RenderLinkEnd(w);
                                }
                                else
                                    w.Write("<i>Документ с кодом #{0} не доступен</i>",dt.Rows[i]["КодДокумента"].ToString());

                            }
                            else
                                w.Write("<i>Не удалось получить код документа</i>");
                        w.Write("</td>");
                        w.Write("<td>");
                            if (!dt.Rows[i]["КодРесурса"].ToString().Equals(""))
                            {
                                page.RenderLinkResource(w,dt.Rows[i]["КодРесурса"].ToString());
                                w.Write(dt.Rows[i]["РесурсРус"].ToString());
                                page.RenderLinkEnd(w);
                            }
                        w.Write("</td>");
                        w.Write("<td align='right'>");
                                RenderNumber(w,dt.Rows[i]["Всего"].ToString(),2);
                        w.Write("</td>");
                    w.Write("</tr>");
                    sum+= Kesco.Lib.Web.ConvertExtention.Convert.Round((decimal)dt.Rows[i]["Всего"],2);
                }

                w.Write("<tr>");
                w.Write("<td colspan=2 align='right'><i>Итого по оказанным услугам</i>:</td>");
                w.Write("<td align='right'>");
                RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(sum),2);
                w.Write("</td>");
                w.Write("<tr/>");

        }*/

        public LinkedDocUslPage()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
