using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.Business;


namespace Kesco.Lib.Web.DataObjectModel.Business.Corporate
{
	

	
	/// <summary>
	/// Сотрудник
	/// </summary>
	public class Employee:Base
	{
		#region Статика
		
		const string current_key = "current_key";
		const string currentAll_key = "currentAll_key";
		
		public static Employee Current
		{
			get
			{
				Employee current = (Employee)System.Web.HttpContext.Current.Items[current_key];
				if (current==null)
				{
					DataTable dt = new DataTable();
					Env.Corporate.Find( "SELECT * FROM Инвентаризация.dbo.Сотрудники WHERE LoginFull = SYSTEM_USER", dt );

					if (dt.Rows.Count!=1) throw new Exception("");
					current = new Employee((int)dt.Rows[0]["КодСотрудника"]);
					current.Fill(dt.Rows[0]);
					System.Web.HttpContext.Current.Items[current_key]=current;
				}
				return current;
			}
		}

		public static Employee[] CurrentAll
		{
			get
			{
				Employee[] currentAll = (Employee[])System.Web.HttpContext.Current.Items[currentAll_key];
				if (currentAll==null)
				{
					DataTable dt = new DataTable();
					Env.Corporate.Find( "SELECT * FROM Инвентаризация.dbo.fn_ТекущийСотрудник()", dt );

					currentAll = new Employee[dt.Rows.Count];
					for(int i=0;i<currentAll.Length;i++)
						currentAll[i]=new Employee((int)dt.Rows[i][0]);

					System.Web.HttpContext.Current.Items[currentAll_key]=currentAll;
				}
				return currentAll;
			}
		}

		#endregion

		string sex;
		string fio;
		string email;

#if !CLEAR
		PhoneNumber[] phones = null;
		Role[] roles = null;
		public PhoneNumber[] Phones
		{
			get
			{
				if (phones==null) phones=PhoneNumber.GetPhoneNumbers(this);
				return phones;
			}
		}
		public Role[] Roles
		{
			get
			{
				if (roles==null) roles=Role.GetRoles(this);
				return roles;
			}
		}
#endif
		#region ACCSESSORS
		/// <summary>
		/// Фамилия И.О.
		/// </summary>
		public string FIO
		{
			get
			{
				LoadIfDelayed();
				return fio;
			}
		}

		/// <summary>
		/// адрес электронной почты
		/// </summary>
		public string EMail
		{
			get
			{
				LoadIfDelayed();
				return email;
			}
		}
		
		public bool IsFemale
		{
			get
			{ 
				LoadIfDelayed();
				return sex.Equals("Ж");
			}
		}
	
		
		
		
		
		#endregion
		
		#region Labels
		
		public string PhonesText
		{
			get
			{
				string ret="";
#if !CLEAR
				for(int i=0;i<Phones.Length;i++)
				{
					if (Regex.IsMatch(Phones[i].Number,"^\\d+$"))
					ret+=(ret.Length>0?", ":"")+Phones[i].Number;
				}
#endif
				return ret;
			}
		}

		public string PhonesTypesText
		{
			get
			{
				string ret="";
#if !CLEAR
				for(int i=0;i<Phones.Length;i++)
				{
					if (Regex.IsMatch(Phones[i].Number,"^\\d+$"))
						ret+=(ret.Length>0?";":"")+Phones[i].Type+":"+Phones[i].Number;
				}
#endif
				return ret;
			
			}
		
		}
		
		
		
		#endregion

		public DataTable Find(string text)
		{
			Lib.Web.DataObjectModel.Types.KString s = new Lib.Web.DataObjectModel.Types.KString(text);
			
			string query="SELECT TOP 13 "+ID_Field+","+fioField+" FROM "+FillFrom_Table+" WHERE ' '+Фамилия+' '+Имя+' '+Отчество LIKE N'"+s.SqlLikeWords+"'";
			DataTable dt = new DataTable();
			Env.Corporate.Find( query, dt );
			return dt;
		}

#if !CLEAR
		public bool IsInRole(Role role)
		{
			return true;
			if (role==null) return false;
			for(int i=0;i<Roles.Length;i++)
				if (role==Roles[i]) return true;
			return false;
		}
#endif
		public Employee(int id):base(id){}
		
	
		public string GetLink(string text)
		{
			if (ID==0) return text;
			return "<A href=\""+Settings.person_form+"?employeeid="+ID+"\" target=_blank>"+text+"</A>";
		}
		

		#region DB
		protected override string FillFrom_Table
		{
			get
			{
				return "Инвентаризация.dbo.Сотрудники";
			}
		}
		protected override string ID_Field
		{
			get
			{
				return "КодСотрудника";
			}
		}
		
		static string fioField="ФИО";
		static string emailField="Email";
		static string sexField="Пол";
		protected override void Fill(DataRow row)
		{
			base.Fill (row);
			fio=(string)row[fioField];
			email=row.IsNull(emailField)?"":(string)row[emailField];
			sex=row.IsNull(sexField)?"М":(string)row[sexField];
			
		}



		#endregion

		public override void SaveToXmlElement(System.Xml.XmlElement el)
		{
			base.SaveToXmlElement(el);
			el.SetAttribute("FIO",FIO);
		}
		public override void LoadFromXmlElement(System.Xml.XmlElement el)
		{
			base.LoadFromXmlElement (el);
			fio=el.GetAttribute("FIO");
		}


	}
}
