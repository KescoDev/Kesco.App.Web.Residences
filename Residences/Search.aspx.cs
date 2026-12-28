using System;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Log;
using Microsoft.Web.UI.WebControls;


namespace RESIDENCES {
	public partial class Search : System.Web.UI.Page {

		static byte[] uSep = {0x1f};
		static byte[] rSep = {0x1e};

		string val = "";

		public bool multy = false;
		public bool srchMode = false;
		public string cnodes = "";
		public string cNodeCookie = "";
		public string cExpNodes = "";


		protected void Page_Load(object sender, System.EventArgs e) {
			if (Request.QueryString["residencesrchmode"] == "true" || Request.QueryString["residencesrchmode"] == "1")
				srchMode = true;

			if (Request.QueryString["return"] == "2" || Request.QueryString["return"] == "3")
				multy = true;

			if (multy)
				if (Request.QueryString["selectedid"] != null)
					cnodes = Request.QueryString["selectedid"];

			FillTree();

			if (tView.Nodes.Count == 0) {
				Kesco.Lib.Web.DataObjectModel.Web.V3.Page.Alert(null, "У Вас нет доступных мест хранения. \n Обратитесь к своему руководителю.");
				return;
			}
			System.Collections.Specialized.NameValueCollection nv = new System.Collections.Specialized.NameValueCollection();

			nv.Add("ResidenceTreeTempl", Request.QueryString["ResidenceTreeTempl"] == null ? "" : Request.QueryString["ResidenceTreeTempl"]);
			Env.DBM_Config.LoadParameters(Request.QueryString["clid"] == null ? 0 : int.Parse(Request.QueryString["clid"]), nv);

			val = (nv.Count == 1) ? nv.Get(0) : "";
			if (val != "") {
				cExpNodes = val;
				//ColTree(tView.Nodes, val);
				ExpTree(tView, tView.Nodes, val, "");
			}

			if (cnodes != "")
				CheckNodes(tView.Nodes, cnodes);

			tView.HoverStyle.CssText = "BACKGROUND-COLOR: transparent;COLOR: blue; TEXT-DECORATION: underline";

		}


		private bool ExpTree(TreeView trv, TreeNodeCollection nodes, string id, string SelectedId) {
			bool r = false;
			foreach (TreeNode nd in nodes) {
				if (System.Text.RegularExpressions.Regex.IsMatch(id, "(,|^)" + nd.ID + "(,|$)") || System.Text.RegularExpressions.Regex.IsMatch(SelectedId, nd.ID.ToString())) {
					nd.Expanded = true;
					if (System.Text.RegularExpressions.Regex.IsMatch(SelectedId, nd.ID.ToString()))
						trv.SelectedNodeIndex = nd.GetNodeIndex();
					r = true;
				}
				if (nd.Nodes.Count > 0)
					if (ExpTree(trv, nd.Nodes, id, SelectedId)) {
						nd.Expanded = true;
						r = true;
					}
			}
			return r;
		}


		private void CheckNodes(TreeNodeCollection nodes, string id) {
			foreach (TreeNode nd in nodes) {
				if (System.Text.RegularExpressions.Regex.Match(id, "(,|^)\\s{0,}" + nd.ID + "\\s{0,}(,|$)").Success) {
					nd.Checked = true;
					nd.ImageUrl = "/Styles/Ok.gif";
					if (cNodeCookie.Length == 0)
						cNodeCookie = nd.ID + System.Text.Encoding.ASCII.GetString(uSep) + System.Text.RegularExpressions.Regex.Replace(nd.Text, "[\"']", "\\\"");
					else
						cNodeCookie += System.Text.Encoding.ASCII.GetString(rSep) + nd.ID + System.Text.Encoding.ASCII.GetString(uSep) + System.Text.RegularExpressions.Regex.Replace(nd.Text, "[\"']", "\\\"");
				}
				if (nd.Nodes.Count > 0)
					CheckNodes(nd.Nodes, id);
			}
		}


		void FillTree() {
			SqlCommand cm = new SqlCommand(@"SELECT *  FROM Справочники..МестаХранения ORDER BY L");

			try {
                cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_person);
				cm.Connection.Open();

				DataTable dt = new DataTable();
				dt = FillDataTable(cm);

				trLoadChild(null, dt);
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
			finally {
				if (cm.Connection.State == ConnectionState.Open)
					cm.Connection.Close();
			}
		}


		private DataTable FillDataTable(SqlCommand cm) {
			DataTable dt = null;
			DataRow myDataRow;
			DataColumn myDataColumn;

			try {
				SqlDataReader dr = cm.ExecuteReader();

				//if (!(bool)dr.GetType().GetProperty("HasRows").GetValue(dr,null)) return null;

				dt = new DataTable(dr.GetSchemaTable().TableName);

				for (int i = 0; i < dr.FieldCount; i++) {
					myDataColumn = new DataColumn(dr.GetName(i), dr.GetFieldType(i));
					dt.Columns.Add(myDataColumn);
				}

				while (dr.Read()) {
					myDataRow = dt.NewRow();
					for (int i = 0; i < dr.FieldCount; i++)
						myDataRow[dr.GetName(i)] = dr.GetValue(i);
					dt.Rows.Add(myDataRow);
				}
				dr.Close();
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
			return dt;

		}


		private void trLoadChild(TreeNode node, DataTable dt) {
			try {
				if (dt == null || dt.Rows.Count == 0) return;
				TreeNode n;
				DataView dv = new DataView();
				dv.Table = dt;

				if (node != null)
					dv.RowFilter = "[Parent] = " + node.ID;
				else {
					string КодыМест = "";
					for (int i = 0; i < dt.Rows.Count; i++) {
						if (КодыМест.Length == 0)
							КодыМест += dt.Rows[i]["КодМестаХранения"].ToString();
						else
							КодыМест += ", " + dt.Rows[i]["КодМестаХранения"].ToString();
					}

					if (КодыМест.Length != 0)
						dv.RowFilter = "[Parent] NOT IN (" + КодыМест + ") OR [Parent] IS NULL";
					else
						dv.RowFilter = "[Parent] IS NULL";
				}


				dv.Sort = "L";
				for (int i = 0; i < dv.Count; i++) {
					n = new TreeNode();

					if (multy) n.CheckBox = true;
					n.Text = dv[i]["МестоХранения"].ToString();
					n.ID = dv[i]["КодМестаХранения"].ToString();
					
					n.ToolTip = dv[i]["МестоХранения"].ToString();

					if (node != null)
						node.Nodes.Add(n);
					else
						tView.Nodes.Add(n);
					if ((Int32) dv[i]["R"] - (Int32) dv[i]["L"] > 1) {
						n.Expanded = true;
						trLoadChild(n, dt);
						n.Expanded = false;
					}
				}
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
		}

		#region Web Form Designer generated code

		override protected void OnInit(EventArgs e) {
			InitializeComponent();
			base.OnInit(e);
		}


		private void InitializeComponent() {
			InitComp();
		}


		private void InitComp() {
			try {
				//string et_postbackEvent  = "javascript: Ret(getTreeNode(event.newTreeNodeIndex).findAttribute('ID'), getTreeNode(event.newTreeNodeIndex).getAttribute('text'));";
				//string et_postbackEvent  = "javascript: if (tView.clickedNodeIndex != null) kescoTree_NodeClick(getTreeNode(tView.clickedNodeIndex).findAttribute('ID'), getTreeNode(tView.clickedNodeIndex).getAttribute('text'));";
				string et_postbackEvent = "javascript: if (tView.clickedNodeIndex != null) kescoTree_NodeClick();";
				string et_ExpandEvent = "javascript: kescoTree_Expand(true);";
				string et_CollapseEvent = "javascript: kescoTree_Expand(false);";
				string et_CheckEvent = "javascript: kescoTree_CheckBoxClick();";

				//tv.Attributes["onselectedindexchange"] = et_postbackEvent;
				tView.Attributes["onclick"] = et_postbackEvent;
				tView.Attributes["onexpand"] = et_ExpandEvent;
				tView.Attributes["oncollapse"] = et_CollapseEvent;
				tView.Attributes["oncheck"] = et_CheckEvent;

				this.Load += new System.EventHandler(this.Page_Load);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
		}

		#endregion
	}
}