using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
    public class SIMPost : V2.Corporate.DsoSIMPost, IDso4Select
    {
        public void GetSettings(out string detailsUrl, out string advSearchUrl)
        {
            detailsUrl = "";
            advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters["postphone_search"];
        }


        public DataTable GetData(string searchText, int maxRecords)
        {
            this.startRecord = 0;
            this.maxRecords = maxRecords;

            this.SearchText.Text = searchText;
            this.SearchText.Enabled = (searchText.Length > 0);

            DataTable dt = new DataTable();
            Env.Corporate.Find(this.GetSqlCommand().CommandText, dt);
            return dt;
        }


        public DataTable GetData(string id)
        {
            SIMPost dso = (SIMPost)Activator.CreateInstance(GetType());

            dso.IDs.Add(id);
            dso.IDs.Enabled = true;

            DataTable dt = new DataTable();
            Env.Corporate.Find(dso.GetSqlCommand().CommandText, dt);

            return dt;
        }



        public void RenderHeader(System.IO.TextWriter w, ref int h)
        {
            w.Write("<td>");
            w.Write("Компания");
            w.Write("</td>");
            w.Write("<td>");
            w.Write("Должность");
            w.Write("</td>");
            w.Write("<td>");
            w.Write("Сотрудник");
            w.Write("</td>");
            w.Write("<td>");
            w.Write("SIM номер");
            w.Write("</td>");
        }


        public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
        {
            w.Write("<td>");
            HttpUtility.HtmlEncode((string)row["Компания"], w);
            w.Write("</td>");
            w.Write("<td>");
            HttpUtility.HtmlEncode((string)row["Должность"], w);
            w.Write("</td>");
            w.Write("<td>");
            HttpUtility.HtmlEncode((string)row["Сотрудник"], w);
            w.Write("</td>");
            w.Write("<td>");
            HttpUtility.HtmlEncode((string)row["SIMКартаНомер"], w);
            w.Write("</td>");
        }

        protected override void RenderSqlOrderByClause()
        {
            w.WriteLine(" ORDER BY Компания, L");
        }
    }
}
