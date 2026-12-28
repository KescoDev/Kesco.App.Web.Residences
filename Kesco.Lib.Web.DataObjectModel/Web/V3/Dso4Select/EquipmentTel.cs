using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class EquipmentTel : V2.Corporate.DsoEquipmentTel, IDso4Select
	{
		public void GetSettings(out string detailsUrl, out string advSearchUrl)
		{
			detailsUrl = Config.Settings.equipment_form;
			advSearchUrl = string.IsNullOrEmpty(Config.Settings.equipment_finder) ? "/inventoryv3/default/finder.aspx" : Config.Settings.equipment_finder;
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
			EquipmentTel dso = (EquipmentTel)Activator.CreateInstance(GetType());

			dso.IDs.Add(id);
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(dso.GetSqlCommand().CommandText, dt);

			return dt;
		}



		public void RenderHeader(System.IO.TextWriter w, ref int h)
		{
		}


		public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
		{
			w.Write("<td>");
			HttpUtility.HtmlEncode(row["МодельОборудования"].ToString() + "; " + row["РасположениеPath"].ToString() + " SN:" + row["SN"].ToString(), w);
			w.Write("</td>");
			w.Write("<td>");
			w.Write(row["КодОборудованияПодключения"].Equals(System.DBNull.Value) ? "&nbsp;" : row["КодОборудованияПодключения"].ToString());
			w.Write("</td>");

		}


	}
}