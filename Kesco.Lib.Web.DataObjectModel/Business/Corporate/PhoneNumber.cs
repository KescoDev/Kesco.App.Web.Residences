#if !CLEAR
using System;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Log;

namespace Kesco.Business.Corporate
{
	/// <summary>
	/// Summary description for PhoneNumber.
	/// </summary>
	public class PhoneNumber
	{
		string number;
		int type;

		public string Number
		{
			get
			{
				return number;
			}
		}

		public int Type
		{
			get
			{
				return type;
			}
		}

		public static PhoneNumber[] GetPhoneNumbers(Employee employee)
		{
			string query = "SELECT * FROM Инвентаризация.dbo.vwТелефонныеНомера WHERE КодСотрудника="+employee.ID+" ORDER BY КодТипаТелефонныхНомеров";
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(query,Settings.DS_user);
			try
			{
				da.Fill(dt);
			}
			catch(SqlException sex)
			{
				Env.Log.WriteSEx(Priority.Error,"Data.dll","PhoneNumber.cs/GetPhoneNumbers", da.SelectCommand, sex);
				throw sex;
			}
			catch(Exception ex)
			{
				Env.Log.WriteEx(Priority.Error,"Data.dll","PhoneNumber.cs/GetPhoneNumbers", ex);
				throw ex;
			}
			PhoneNumber[] phones = new PhoneNumber[dt.Rows.Count];
			for(int i=0;i<dt.Rows.Count;i++)
			{
				phones[i]=new PhoneNumber();
				phones[i].Fill(dt.Rows[i]);
			}
			return phones;

		}


		void Fill(DataRow row)
		{
			number=(string)row["ТелефонныйНомер"];
			type=(int)row["КодТипаТелефонныхНомеров"];
		}

		public PhoneNumber()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
#endif