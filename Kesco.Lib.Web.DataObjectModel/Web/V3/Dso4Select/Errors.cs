using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.Config;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
    public class Errors : V2.Errors.DomainObjects.DSOErrors, IDso4Select
    {
        public void GetSettings(out string detailsUrl, out string advSearchUrl)
        {
            detailsUrl = Settings.error_form; 
            advSearchUrl = Settings.error_search;
        }

        public DataTable GetData(string searchText, int maxRecords)
        {
            this.startRecord = 0;
            this.maxRecords = maxRecords;

            this.SearchText.Text = searchText;
            this.SearchText.Enabled = (searchText.Length > 0);

            DataTable dt = new DataTable();
            Kesco.Lib.Web.DataObjectModel.Env.Errors.Find(GetSqlCommand().CommandText, dt);
            return dt;
        }


        public DataTable GetData(string id)
        {
            Errors dso = (Errors)Activator.CreateInstance(GetType());
            dso.IDs.Add(id);
            dso.IDs.Enabled = true;
            DataTable dt = new DataTable();
            Kesco.Lib.Web.DataObjectModel.Env.Errors.Find(dso.GetSqlCommand().CommandText, dt);

            return dt;
        }


        public void RenderHeader(System.IO.TextWriter w, ref int h)
        {
        }

        

        public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
        {
            w.Write("<td title='");
            HttpUtility.HtmlEncode(row["Задания"].ToString(), w);
            w.Write("'>");
            HttpUtility.HtmlEncode(GetName(row), w);
            w.Write("</td>");
        }


        protected override void RenderSqlOrderByClause()
        {
            w.WriteLine(" ORDER BY ДатаЗаявки");
        }


    }
}
