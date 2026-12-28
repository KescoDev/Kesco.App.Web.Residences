using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Web.Services;
using Kesco.Lib.Log;


namespace RESIDENCES {
	/// <summary>
	/// Summary description for srv.
	/// </summary>
	public class srv : System.Web.Services.WebService {
		public srv() {
			//CODEGEN: This call is required by the ASP.NET Web Services Designer
			InitializeComponent();
		}

		#region Component Designer generated code

		//Required by the Web Services Designer 
		private IContainer components = null;


		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {}


		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose(bool disposing) {
			if (disposing && components != null) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#endregion

		[WebMethod]
		public string GetCaption(int id) {
			string _retval = "";
			SqlCommand cm = new SqlCommand("SELECT Справочники.dbo.fn_Tree_МестаХранения_FullPath(@ID,1)");
			cm.Parameters.Add("@ID", id);
			try {
                cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_person);
				cm.Connection.Open();
				SqlDataReader dr = cm.ExecuteReader();

				if (dr.Read())
					_retval = dr.GetString(0);

			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
			finally {
				cm.Connection.Close();
			}
			return _retval;
		}


		[WebMethod]
		public string Search(string searchText, string searchParams) {
			int index = 0;
			int count = 25;
            return Kesco.Lib.Web.DataObjectModel.Env.Persons.FindМестаХранения(searchText, searchParams, ref index, ref count).OuterXml;
		}
	}
}