using System;
using System.Web.UI.WebControls;

namespace Kesco.Lib.Web.DataObjectModel.Web.Controls
{
	public class GridColumn
	{
		System.Web.UI.Control cell;
		System.Web.UI.Control headerCell;
		string caption;

		public string Caption
		{
			get{return caption;}
			set{caption=value;}
		}
		public System.Web.UI.Control Cell
		{
			get{return cell;}
			set{cell=value;}
		}
		public System.Web.UI.Control HeaderCell
		{
			get{return headerCell;}
			set{headerCell=value;}
		}

		
		public GridColumn(string caption, System.Web.UI.Control cell)
		{
			this.caption= caption;
			this.cell=cell;
		}
	}
}
