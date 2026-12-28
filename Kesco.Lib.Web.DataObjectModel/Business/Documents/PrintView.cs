using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Config;


namespace Kesco.Lib.Web.DataObjectModel.Business.Documents
{
	public class PrintView
	{
		string name;
		string url;

		public string Name
		{
			get
			{
				return name;
			}
		}
		public string Url
		{
			get
			{
				return url;
			}
		}
		public string GetUrlWithID(int id)
		{
			return Regex.Replace(Url,"(?<a>(\\?|&)id=)[^&]{0,}(?<b>&|$)","${a}"+id+"${b}",RegexOptions.IgnoreCase);
		}

		public static PrintView[] GetPrintViews(DocumentType type)
		{
			string query = "SELECT * FROM ѕечатные‘ормы WHERE  од“ипаƒокумента="+type.ID;
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(query,Settings.DS_document);
			try
			{
				da.Fill(dt);
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}

			PrintView[] P = new PrintView[dt.Rows.Count];
			for(int i=0;i<dt.Rows.Count;i++)
			{
				P[i]=new PrintView();
				P[i].Fill(dt.Rows[i]);
			}
			return P;
		}

		void Fill(DataRow row)
		{
			name=(string)row["ѕечатна€‘орма"];
			url=(string)row["URL"];
		}


	}
}
