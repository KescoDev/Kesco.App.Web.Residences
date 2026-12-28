using System;
using System.Data;
using System.Data.SqlClient;

namespace Kesco.Lib.Web.DataObjectModel.Data.Corporate
{
	/// <summary>
	/// Summary description for LanguageDALC.
	/// </summary>
	public class LanguageDALC : DALC
	{
		private string employeeTable;
		private string employeeLoginFullField;
		private string employeeLanguageField;

		public LanguageDALC( string connectionString) : base(connectionString)
		{
			tableName = "»нвентаризаци€.dbo.языки";
			idField = "язык";
			nameField = "ќписание";
			EmployeeDALC data = new EmployeeDALC( connectionString);
			employeeTable = data.TableName;
			employeeLoginFullField = data.LoginFullField;
			employeeLanguageField = data.LanguageField; 
		}

		#region Get Data

		public DataSet GetLanguages()
		{
			SqlDataAdapter cmd = new SqlDataAdapter( 
				"SELECT " + idField + ", " + nameField + 
				" FROM " + tableName + " ORDER BY " + nameField,
				new SqlConnection( connectionString));
			return CMD_FillDS( cmd);
		}

		#endregion

		#region Change Data

		public bool ChangeLanguage(string language)
		{
			SqlCommand cmd = new SqlCommand( "UPDATE " + employeeTable +
				" SET " + employeeLanguageField + " = @Lang WHERE " + employeeLoginFullField + " = SYSTEM_USER",
				new SqlConnection( connectionString));
			AddParam( cmd, "@Lang", SqlDbType.Char, language);

			return CMD_Exec( cmd);
		}

		#endregion

	}
}
