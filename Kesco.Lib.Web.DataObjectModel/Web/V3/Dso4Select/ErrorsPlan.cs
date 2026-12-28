using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web;
using Kesco.Lib.Web.Config;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
    public class ErrorsPlan : Kesco.Lib.Web.DataObjectModel.Business.V2.Errors.DomainObjects.DSOErrorsPlan, IDso4Select
    {

        public void GetSettings(out string detailsUrl, out string advSearchUrl)
        {
            detailsUrl = Settings.error_form; 
            advSearchUrl = "";
        }

        public DataTable GetData(string searchText, int maxRecords)
        {
            this.startRecord = 0;
            this.maxRecords = maxRecords;

            this.SearchText.Text = searchText;
            this.SearchText.Enabled = (searchText.Length > 0);

            DataTable dt = new DataTable();
            Kesco.Lib.Web.DataObjectModel.Env.Errors.Find(this.GetSqlCommand().CommandText, dt);
            return dt;
        }


        public DataTable GetData(string id)
        {
            ErrorsPlan dso = (ErrorsPlan)Activator.CreateInstance(GetType());

            dso.IDs.Add(id);
            dso.IDs.Enabled = true;

            DataTable dt = new DataTable();
            Kesco.Lib.Web.DataObjectModel.Env.Errors.Find(dso.GetSqlCommand().CommandText, dt);

            return dt;
        }


        public void RenderHeader(System.IO.TextWriter w, ref int h)
        {
            w.Write("<td colspan=2 align='center'>Заявка</td>");
            w.Write("<td noWrap align='center'>Начало работ</td>");
        }


        public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
        {
            w.Write("<td>");
                w.Write(@"<img src='\styles\{0}'>", row["Пиктограмма"]);
            w.Write("</td>");
            
            w.Write("<td title='");
                HttpUtility.HtmlEncode(row["Описание"].ToString(), w);
            w.Write("'>");
                HttpUtility.HtmlEncode(row["КодЗаявки"].ToString(), w);    
            w.Write("</td>");

            w.Write("<td align='center' title='");
            HttpUtility.HtmlEncode(row["Описание"].ToString(), w);
            w.Write("'>");
            HttpUtility.HtmlEncode(((DateTime)row["От"]).ToString("dd.MM.yyyy"), w);
            w.Write("</td>");
        }


        protected override void RenderSqlOrderByClause()
        {
            w.WriteLine(" ORDER BY До");
        }


    }
}
