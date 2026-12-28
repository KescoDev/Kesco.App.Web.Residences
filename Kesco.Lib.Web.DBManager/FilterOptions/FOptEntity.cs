using System.Data;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DBManager
{
	public abstract class FOptEntity : FOptInt
	{
		protected abstract void GetItemsTextByIDs(string ids, DataTable dt);


		protected override void RefreshItemsText()
		{
			DataTable dt = new DataTable();

			FOptItem item;
			int n = 0;
			string ids = "";

			for (int i = 0; i < items.Count; i++)
			{
				item = (FOptItem) items[i];
				if (!Regex.IsMatch(item.value, "^\\d+$")) continue;
				if (i > 0) ids += ",";
				ids += item.value;
				n++;
			}
			if (n == 0) return;

			GetItemsTextByIDs(ids, dt);

			DataView dv = new DataView(dt);
			for (int i = 0; i < items.Count; i++)
			{
				item = (FOptItem) items[i];
				if (!Regex.IsMatch(item.value, "^\\d+$")) continue;
				dv.RowFilter = dt.Columns[0].ColumnName + "=" + item.value;
				if (dv.Count != 1) item.txtValue = "#" + item.value;
				else item.txtValue = (string) dv[0].Row[1];
			}
		}


		protected override void RenderItemText()
		{
			ds.w.Write(curItem.txtValue);
		}


		public FOptEntity(DSO ds, string id) : base(ds, id)
		{
		}


	}
}