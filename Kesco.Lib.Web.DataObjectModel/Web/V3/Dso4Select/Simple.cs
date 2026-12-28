using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Log;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select {
	public class Simple : IDso4Select {
		private string sqlQuery = "";
		private string connectionString = "";
		private string idColumn = "";
		private string nameColumn = "";
		private string searchColumn = "";
		private string detailsUrl = null;
		private string searchUrl = null;
	    private bool isStringId = false;

        public bool IsStringId {
            get { return isStringId; } 
            set { isStringId = value; }
        }

		public bool HasEnabledNotFixedOptions() {
			return false;
		}


		/// <summary>
		/// Sql запрос
		/// </summary>
		public string SqlQuery {
			get { return sqlQuery; }
			set { sqlQuery = value; }
		}

		/// <summary>
		/// Url формы элемента
		/// </summary>
		public string DetailsUrl {
			get { return detailsUrl; }
			set { detailsUrl = value; }
		}

		/// <summary>
		/// Url формы элемента
		/// </summary>
		public string SearchUrl {
			get { return searchUrl; }
			set { searchUrl = value; }
		}


		/// <summary>
		/// Строка подключения к MS SQL
		/// </summary>
		public string ConnectionString {
			get { return connectionString; }
			set { connectionString = value; }
		}


		public string IDColumn {
			get { return idColumn; }
			set { idColumn = value; }
		}

		public string NameColumn {
			get { return nameColumn; }
			set { nameColumn = value; }
		}

		public string SearchColumn {
			get { return searchColumn.Length == 0 ? nameColumn : searchColumn; }
			set { searchColumn = value; }
		}

		#region IDso4Select Members

		public void GetSettings(out string detailsUrl, out string advSearchUrl) {
			detailsUrl = this.detailsUrl;
			advSearchUrl = this.searchUrl;
		}


        public System.Data.DataTable GetData(string searchText, int maxRecords)
        {
            string sqlDeclare = "", sqlWhere = "";
            string sql = "SELECT TOP " + maxRecords + " * FROM (" + sqlQuery + ") T";
            searchText = searchText.Trim();
            SqlDataAdapter da = new SqlDataAdapter("", connectionString);

            if (searchText.Length > 0)
            {
                sqlDeclare = @"
SET @searchText = Инвентаризация.dbo.fn_ReplaceKeySymbols(Инвентаризация.dbo.fn_SplitWords(Инвентаризация.dbo.fn_ReplaceRusLat(@searchText)))
SET @searchText = RTRIM(LTRIM(@searchText))
WHILE CHARINDEX('  ',@searchText) > 0 SET @searchText = REPLACE(@searchText,'  ',' ')
SET @searchText=REPLACE(' ' + @searchText,' ','% ') + '%'
";

                SqlParameter p = new SqlParameter("@searchText", SqlDbType.NVarChar, searchText.Length + 20);
                p.Value = searchText;
                da.SelectCommand.Parameters.Add(p);

                if (searchColumn.Length > 0)
                    sqlWhere += " WHERE (' ' + " + SearchColumn + ") LIKE @searchText";
                else
                    sqlWhere += " WHERE (' ' + Инвентаризация.dbo.fn_SplitWords(Инвентаризация.dbo.fn_ReplaceRusLat(" + SearchColumn + "))) LIKE @searchText";
                
            }

            da.SelectCommand.CommandText = sqlDeclare + sql + sqlWhere + " ORDER BY 2";
            DataTable dt = new DataTable();

            try
            {
                da.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }
          
        }

		public System.Data.DataTable GetData(string id)
		{
		    int val = 0;
		    if (!int.TryParse(id, out val) || IsStringId)
		        id = "'" + id + "'";

			string sql = "SELECT * FROM (" + sqlQuery + ") T WHERE " + idColumn + "=" + id + " ORDER BY 2";

			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(sql, connectionString);

			try {
				da.Fill(dt);
				return dt;
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, da.SelectCommand);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
		}


		public string GetID(System.Data.DataRow row) {
			return row[idColumn].ToString();
		}


		public string GetName(System.Data.DataRow row) {
			return row.IsNull(nameColumn) ? "" : (string) row[nameColumn];
		}


		public void RenderHeader(System.IO.TextWriter w, ref int h) {}


		public void RenderCurrentItem(System.IO.TextWriter w, System.Data.DataRow row, ref int h) {
			w.Write("<TD>");
			HttpUtility.HtmlEncode(GetName(row), w);
			w.Write("</TD>");
		}


		public void SaveToUrl(ref string url) {}


		public void UseOrderBy(bool use) {}

        public void SetSearchText(string searchText)
        {
            
        }

        #endregion
    }
}