using System;
using System.Data;
using System.Data.SqlClient;

namespace Kesco.Lib.Web.DataObjectModel.Data.Corporate
{
	public enum Roles
	{
		PersonAdmin = 11,
		Secretary = 12,
		Buhgalter,
		//Finans = 15,
		Scala = 19,
		DocDeleter = 20,
		FaxReceiver,
		FaxSender,
        Аудитор = 62,
        Бухгалтер = 66, //Имеет доступ ко всем бухгалтерским проводкам, изменяет книги покупок и продаж
        БухгалтерПоЗПиУправлениеПерсоналом, //Начисляет зарплату в 1С Зарплата и Управление Персоналом
		ГлавБух1С, //Выполняет роль главного бухгалтера 1С (разрешает ручные проводки, закрывает месяц и т.п.)
		Администратор1С
	}

	/// <summary>
	/// DAL-компонент для доступа к таблице Инвентаризация.dbo.Сотрудники
	/// </summary>
    public class EmployeeDALC : DALC
	{
		private string fioField = "ФИО";
		private string iofField = "ИОФ";
		private string fioEngField = "FIO";
		private string iofEngField = "IOF";
		private string fField = "Фамилия";
		private string iField = "Имя";
		private string oField = "Отчество";
		private string fEngField = "LastName";
		private string iEngField = "FirstName";
		private string oEngField = "MiddleName";

		private string employeeField = "Employee";

		private string languageField = "Язык";

		private string emailField = "Email";

		private string loginField = "Login";
		private string loginFullField = "LoginFull";

		private string accountDisabledField = "AccountDisabled";
		private string statusField = "Состояние";

		private string fnCurrentRoles = "Инвентаризация.dbo.fn_ТекущиеРоли()";
		private string fnCurrentEmployee = "Инвентаризация.dbo.fn_ТекущийСотрудник()";
		private string roleIDField = "КодРоли";

		private string currentEmpIDField = "КодСотрудника";

//		private string orderPersonIDField = "КодЛицаЗаказчика";
		private string personIDField;

		public EmployeeDALC(string connectionString) : base(connectionString)
		{
			tableName = "Инвентаризация.dbo.Сотрудники";

			idField = "КодСотрудника";
			nameField = "Сотрудник";
			//Directory.PersonDALC personData = new Kesco.Data.Directory.PersonDALC( connectionString);
			personIDField = "КодЛица";
		}

		#region Accessors

		public string FIOField
		{
			get { return fioField; }
		}

		public string IOFField
		{
			get { return iofField; }
		}

		public string FIOEngField
		{
			get { return fioEngField; }
		}

		public string IOFEngField
		{
			get { return iofEngField; }
		}

		public string FField
		{
			get { return fField; }
		}

		public string IField
		{
			get { return iField; }
		}

		public string FEngField
		{
			get { return fEngField; }
		}

		public string IEngField
		{
			get { return iEngField; }
		}

		public string OField
		{
			get { return oField; }
		}

		public string OEngField
		{
			get { return oEngField; }
		}

		public string EmloyeeField
		{
			get { return employeeField;}
		}

		public string LanguageField
		{
			get { return languageField;}
		}

		public string LoginField
		{
			get { return loginField; }
		}

		public string LoginFullField
		{
			get { return loginFullField; }
		}

		public string CurrentEmpIDField
		{
    			get { return currentEmpIDField; }
		}

		public string AccountDisabledField
		{
			get { return accountDisabledField;}
		}

		public string StatusField
		{
			get { return statusField;}
		}

		#endregion

		#region Get Data

		public DataSet GetCompEmployees(bool dismiss)
		{
			SqlDataAdapter cmd = new SqlDataAdapter();
			cmd.SelectCommand = new SqlCommand(
				"SELECT " +
					idField + ", " +
					nameField + ", " +
					fioField + ", " +
					fEngField + ", " +
					iEngField + ", " +
					"Инвентаризация.dbo.fn_ReplaceRusLat(" + fField + ") AS " + fField + ", " +
					"Инвентаризация.dbo.fn_ReplaceRusLat(" + iField + ") AS " + iField + ", " +
					"Инвентаризация.dbo.fn_ReplaceRusLat(" + oField + ") AS " + oField + ", " +
					loginField +
				" FROM " + tableName +
				" WHERE " + statusField + (dismiss?" < 5":(" < 3" +
				" AND " + accountDisabledField + " <> 1")),
				new SqlConnection(connectionString));

			return CMD_FillDS(cmd);
		}

		public string GetEmployee(int id, bool fullName)
		{
			string field = (fullName ? nameField : fioField);

			SqlCommand cmd = new SqlCommand(
				"SELECT " + field +
				" FROM " + tableName +
				" WHERE " + idField + " = @ID",
				new SqlConnection(connectionString));

			AddParam(cmd, "@ID", SqlDbType.Int, id);

			return (string)CMD_GetField(cmd, field);
		}

		public string GetEmployeeEng(int id, bool fullName)
		{
			string field = (fullName ? employeeField: iofEngField);

			SqlCommand cmd = new SqlCommand(
				"SELECT " + field +
				" FROM " + tableName +
				" WHERE " + idField + " = @ID",
				new SqlConnection(connectionString));

			AddParam(cmd, "@ID", SqlDbType.Int, id);

			return (string)CMD_GetField(cmd, field);
		}

		public string GetEmployeeLanguage(int id)
		{
			SqlCommand cmd = new SqlCommand(
				"SELECT " + languageField +
				" FROM " + tableName +
				" WHERE " + idField + " = @ID",
				new SqlConnection(connectionString));

			AddParam(cmd, "@ID", SqlDbType.Int, id);

			return (string)CMD_GetField(cmd, languageField);
		}

		public int GetSystemEmployeeID()
		{
			SqlCommand cmd = new SqlCommand(
				"SELECT TOP 1 " +
					idField +
				" FROM " + tableName +
				" WHERE " + loginFullField + " = SUSER_SNAME()",
				new SqlConnection(connectionString));

			return (int)CMD_GetField(cmd, idField);
		}

		public string GetSystemEmployee()
		{
			int curEmpID = GetSystemEmployeeID();

			if (curEmpID != 0)
				return GetEmployee(curEmpID, false);
			else
				return null;
		}

		public DataSet GetCurrentEmployeeIDs()
		{
			SqlDataAdapter cmd = new SqlDataAdapter();
			cmd.SelectCommand = new SqlCommand(
                "SELECT DISTINCT " + currentEmpIDField + " FROM " + fnCurrentEmployee,
				new SqlConnection(connectionString));

			return CMD_FillDS(cmd);
		}

		public bool IsInRole(Roles role)
		{
			SqlCommand cmd = new SqlCommand(
				"SELECT " +
				"TOP 1 " + roleIDField +
				" FROM " + fnCurrentRoles +
				" WHERE " + roleIDField + " = " + (int)role,
				new SqlConnection(connectionString));

			return (CMD_GetCountField(cmd, roleIDField) > 0);
		}

		public bool IsInRole(Roles role, string personIDs)
		{
			return IsInRole((int)role , personIDs);
		}

		public bool IsInRole(int role, string personIDs)
		{
			SqlCommand cmd = new SqlCommand(
				"SELECT " +
				"TOP 1 " + roleIDField +
				" FROM " + fnCurrentRoles +
				" WHERE " + roleIDField + " = @RuleID "+ 
				" AND " + personIDField + " IN (0 " + ((personIDs==null)?"": personIDs) + ")",
				new SqlConnection(connectionString));

			AddParam(cmd, "@RuleID", SqlDbType.Int, role);

			return (CMD_GetCountField(cmd, roleIDField) > 0);
		}

		public string GetRoles()
		{
			SqlDataAdapter cmd = new SqlDataAdapter(
				"SELECT * FROM " + fnCurrentRoles,
				new SqlConnection(connectionString));
			DataSet ds = CMD_FillDS(cmd);
			string s="";
			for(int i=0;i<ds.Tables[0].Rows.Count;i++)
				s+=(i==0?"":",")+(int)ds.Tables[0].Rows[i][0];
			return s;
		}

		public bool IsSecretary()
		{
			SqlCommand cmd = new SqlCommand(
				"SELECT " +
					"TOP 1 " + roleIDField +
				" FROM " + fnCurrentRoles +
				" WHERE " + roleIDField + " = " + (int)Roles.FaxSender + 
				" AND " + personIDField + " = 0",
				new SqlConnection(connectionString));

			return (CMD_GetCountField(cmd, roleIDField) > 0);
		}
		public bool IsFaxReceiver()
		{
			return IsInRole(Roles.FaxReceiver);
		}

		public bool IsFaxSender()
		{
			return IsInRole(Roles.FaxSender);
		}

		public bool IsDocDeleter()
		{
			return IsInRole(Roles.DocDeleter);
		}

		/// <summary>
		/// Получение списка Фио сотрудников по кодам упорядоченое по фио
		/// </summary>
		/// <param name="RecipientIDs">коды сотрудников для получения списка</param>
		/// <returns>строка сотрудников</returns>
		public string GetEmployeesFIO( string RecipientIDs)
		{
			SqlCommand cmd = new SqlCommand(
			"DECLARE @Получатели nvarchar(550)" +
			"SELECT @Получатели = ISNULL(@Получатели + ', ','') + REPLACE(" + fioField + ",' ',CHAR(160)) FROM " + tableName + " WHERE " + idField + " IN(" + RecipientIDs + ") ORDER BY " + fioField + 
			"  SELECT @Получатели Получатели",
				new SqlConnection( connectionString));
			return CMD_GetField(cmd, "Получатели").ToString();
		}

		public string GetEmployeesIOFEn( string RecipientIDs)
		{
			SqlCommand cmd = new SqlCommand(
				"DECLARE @Получатели nvarchar(550)" +
				"SELECT @Получатели = ISNULL(@Получатели + ', ','') + REPLACE(" + iofEngField + ",' ',CHAR(160)) FROM " + tableName + " WHERE " + idField + " IN(" + RecipientIDs + ") ORDER BY " + iofEngField + 
				"  SELECT @Получатели Получатели",
				new SqlConnection( connectionString));
			return CMD_GetField(cmd, "Получатели").ToString();
		}

		public string GetEmpEMail(int id)
		{
			SqlCommand cmd = new SqlCommand(
				"SELECT " + emailField +
				" FROM " + tableName +
				" WHERE " + idField + " = @ID",
				new SqlConnection(connectionString));

			AddParam(cmd, "@ID", SqlDbType.Int, id);

			return (string)CMD_GetField(cmd, emailField);
		}
		#endregion
	}
}