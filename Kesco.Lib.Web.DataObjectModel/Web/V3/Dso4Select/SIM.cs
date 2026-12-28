using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class SIM : V2.Corporate.DsoSIM, IDso4Select
	{
		public void GetSettings(out string detailsUrl, out string advSearchUrl)
		{
			detailsUrl = Kesco.Lib.Web.Config.Settings.equipment_form;
			advSearchUrl = "";
		}


		public DataTable GetData(string searchText, int maxRecords)
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;
			

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = (searchText.Length > 0);

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(this.GetSqlCommand().CommandText, dt);
			return dt;
		}


		public DataTable GetData(string id)
		{
			SIM dso = (SIM) Activator.CreateInstance(GetType());

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(dso.GetSqlCommand().CommandText, dt);

			return dt;
		}


		public void RenderHeader(System.IO.TextWriter w, ref int h)
		{}


		public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
		{
			w.Write("<td>");
			HttpUtility.HtmlEncode(GetName(row), w);
			w.Write("</td>");
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine(" ORDER BY НомерТелефона");
		}
	}
}