using System;
using System.Data;
using System.Web;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Employee : V2.Corporate.DsoEmployee, IDso4Select
	{
		public void GetSettings(out string detailsUrl, out string advSearchUrl)
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters["person_form"];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters["user_search"];
            
            
            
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
			Employee dso = (Employee) Activator.CreateInstance(GetType());

			dso.IDs.Add(id);
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(dso.GetSqlCommand().CommandText, dt);

			return dt;
		}


		public void RenderHeader(System.IO.TextWriter w, ref int h)
		{}


		public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
		{
			w.Write("<td nowrap>");
			HttpUtility.HtmlEncode(GetName(row), w);
			w.Write("</td>");
		}


		protected override void RenderSqlOrderByClause()
		{
			if (IsRusLocal)
				w.WriteLine(" ORDER BY Сотрудник");
			else
				w.WriteLine(" ORDER BY Employee");
		}
	}

}