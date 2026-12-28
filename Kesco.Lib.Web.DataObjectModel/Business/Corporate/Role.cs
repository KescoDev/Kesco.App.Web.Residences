#if !CLEAR
using System;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Log;

namespace Kesco.Business.Corporate
{
	/// <summary>
	/// Роль сотрудника (по таблице Инвентаризация.dbo.РолиСотрудников)
	/// </summary>
	public class Role:Base
	{
		public static Role AdministratorLits = new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._АдминистраторЛиц));
		public static Role Sekretar= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._Секретарь));
		public static Role Buhgalter= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._Бухгалтер));
		public static Role OtvetstvennyiZaKursyValyut= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._ОтветственныйЗаКурсыВалют));
		public static Role AdministratorFinansovyhTranzaktsii= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._АдминистраторФинансовыхТранзакций));
		public static Role Finansist= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._Финансист));
		public static Role AdministratorDogovorov= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._АдминистраторДоговоров));
		public static Role AdministratorDokumentov= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._АдминистраторДокументов));
		public static Role AdministratorFaksov= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._АдминистраторФаксов));
		public static Role OtpravitelFaksov= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._ОтправительФаксов));
		public static Role NablyudatelDokumentov= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._НаблюдательДокументов));
		public static Role Nablyudatel= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._НаблюдательСообщенийПоДокументам));
		public static Role Kadrovik= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._Кадровик));
		public static Role AdministratorDostupa= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._АдминистраторДоступа));
		public static Role Ohrannik= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._Охранник));
		public static Role NablyudatelUslugSvyazi= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._НаблюдательУслугСвязи));
		public static Role AdministratorTarifovSvyazi= new Role(Int32.Parse(Kesco.Business.V2.Corporate.Role._АдминистраторТарифовСвязи));


		string name;
		string description;


		#region ACCESSORS
		public string Name
		{
			get
			{
				LoadIfDelayed();
				return name;
			}
		}
		public string Description
		{
			get
			{
				LoadIfDelayed();
				return description;
			}
		}
		#endregion


		public static Role[] GetRoles(Employee empl)
		{
			if (empl==null) return null;
			SqlDataAdapter da = new SqlDataAdapter("SELECT КодРоли FROM Инвентаризация.dbo.РолиСотрудников WHERE КодСотрудника="+empl.ID,Settings.DS_user);
			DataTable dt = new DataTable();
			Role[] roles = null;
			try
			{
				da.Fill(dt);
				roles = new Role[dt.Rows.Count];
				for(int i=0;i<roles.Length;i++)
					roles[i]=new Role((int)dt.Rows[i][0]);
			}
			catch(SqlException sex)
			{
				Env.Log.WriteSEx(Priority.Error,"Data.dll","Role.cs./GetRoles", da.SelectCommand, sex);
				throw sex;
			}
			catch(Exception ex)
			{
				Env.Log.WriteEx(Priority.Error,"Data.dll","Role.cs/GetRoles", ex);
				throw ex;
			}

			return roles;
		}
		public Employee[] GetEmployees()
		{
			SqlDataAdapter da = new SqlDataAdapter("SELECT КодСотрудника FROM Инвентаризация.dbo.РолиСотрудников WHERE КодРоли="+ID,connectionString);
			DataTable dt = new DataTable();
			Employee[] empls = null;
			try
			{
				da.Fill(dt);
				empls = new Employee[dt.Rows.Count];
				for(int i=0;i<empls.Length;i++)
					empls[i]=new Employee((int)dt.Rows[i][0]);
			}
			catch(SqlException sex)
			{
				Env.Log.WriteSEx(Priority.Error,"Data.dll","Role.cs/GetEmployees", da.SelectCommand, sex);
				throw sex;
			}
			catch(Exception ex)
			{
				Env.Log.WriteEx(Priority.Error,"Data.dll","Role.cs/GetEmployees", ex);
				throw ex;
			}

			return empls;
		}

		public string GetEmployeesIDs()
		{
			Employee[] empls = GetEmployees();
			if (empls==null) return "";
			string s="";
			for(int i=0;i<empls.Length;i++)
				s+=(s.Length==0?"":",")+empls[i].ID;
			return s;
		}


		protected override string FillFrom_Table
		{
			get
			{
				return "Инвентаризация.dbo.Роли";
			}
		}
		protected override string ID_Field
		{
			get
			{
				return "КодРоли";
			}
		}

		const string nameField="Роль";
		const string descriptionField="Описание";

		protected override void Fill(System.Data.DataRow row)
		{
			base.Fill (row);
			name=row.IsNull(nameField)?"":(string)row[nameField];
			description=row.IsNull(descriptionField)?"":(string)row[descriptionField];
		}


		#region CONSTRUCTORS
		public Role(int id):base(id){}
		protected override void Init()
		{
			base.Init();
			connectionString=Settings.DS_user;
		}
		#endregion

	}
}
#endif