using System;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.Config;

namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	/// <summary>
	/// Summary description for BProject.
	/// </summary>
	public class BProject:Base
	{
		
		string name;
		
		#region Accessors
		public string Name
		{
			get
			{
				LoadIfDelayed();
				return name;
			}
		}
		#endregion

		#region Constructors

		public BProject(int id):base(id)
		{
			connectionString=Settings.DS_person;
		}
		
		#endregion

		public string GetLink(string text)
		{
			if (ID==0) return text;
			return "<A href=\""+Settings.business_project_form+"?id="+ID+"\" target=_blank>"+text+"</A>";
		}

		#region DataBase
		protected override string FillFrom_Table
		{
			get
			{
				return "Справочники.dbo.vwБизнесПроекты";
			}
		}
		protected override string ID_Field
		{
			get
			{
				return "КодБизнесПроекта";
			}
		}

		protected string nameField="БизнесПроект";

		protected override void Fill(DataRow row)
		{
			base.Fill (row);
			this.name = row.IsNull(nameField)?"":(string)row[nameField];
		}

		#endregion
	}
}
