using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
    public class ContractSim : V2.Corporate.DsoContractSim, IDso4Select
    {
        public void GetSettings(out string detailsUrl, out string advSearchUrl)
        {
            detailsUrl = "runatserver";
            advSearchUrl = "";
        }

        public DataTable GetData(string searchText, int maxRecords)
        {
            this.startRecord = 0;
            this.maxRecords = maxRecords;
            this.SearchText.Text = searchText;
            this.SearchText.Enabled = true;

            DataTable dt = new DataTable();
            Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(this, dt);
            return dt;
        }

        public DataTable GetData(string id)
        {
            ContractSim dso = (ContractSim)Activator.CreateInstance(GetType());

            dso.IDs.Add(id);
            dso.IDs.Enabled = true;

            DataTable dt = new DataTable();
            Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(dso.GetSqlCommand().CommandText, dt);

            return dt;
        }

        public void RenderHeader(System.IO.TextWriter w, ref int h)
        {
            h += 18;
            w.Write("<td nowrap>Компания</td>");
            w.Write("<td nowrap>Договор</td>");
        }


        public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
        {
            w.Write("<td nowrap>");
            HttpUtility.HtmlEncode((string)row["Заказчик"], w);
            w.Write("</td>");

            w.Write("<td nowrap>");
            HttpUtility.HtmlEncode((string)row["НомерДоговора"], w);
            w.Write("</td>");
        }


        protected override void RenderSqlOrderByClause()
        {
            w.WriteLine(" ORDER BY Заказчик, НомерДоговора");
        }
    }
}
