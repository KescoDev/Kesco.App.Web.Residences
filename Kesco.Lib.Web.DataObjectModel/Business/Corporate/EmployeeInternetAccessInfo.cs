using System;
using System.Data;

namespace Kesco.Lib.Web.DataObjectModel.Business.Corporate
{
	public class EmployeeInternetAccessInfo
	{
		private DataRow[] sourceRows;
		private int count;
		private int total;

		/// <summary>
		/// Суммарное время доступа в интернет за период в секундах
		/// </summary>
		public EmployeeInternetAccessInfo(DateTime startPeriod, DateTime endPeriod, int emplCode)
		{
			ComlpeteTableFromDB(startPeriod, endPeriod, emplCode);
			count = sourceRows.Length;
			foreach (DataRow dr in sourceRows)
			{
				total += (int)dr["Секунд"];
			}
		}

		private void ComlpeteTableFromDB(DateTime startPeriod, DateTime endPeriod, int emplCode)
		{
			DataTable tEvents = new DataTable();

			// логин сотрудника по коду
			DataTable tEmployee = new DataTable();
			Env.Corporate.Find(String.Format("SELECT * FROM [Сотрудники] WHERE [КодСотрудника]={0}", emplCode), tEmployee);

			Env.Corporate.Find(String.Format("SELECT * FROM vwInternetAccess WHERE [Создано]>='{0}' AND [Создано]<='{1}' AND Login=N'{2}'", startPeriod.ToString("dd.MM.yyyy HH:mm:ss"), (endPeriod.Date.AddHours(23).AddMinutes(59).AddSeconds(59)).ToString("dd.MM.yyyy HH:mm:ss"), (string)tEmployee.Rows[0]["LoginFull"]), tEvents);
			sourceRows = tEvents.Select();
		}

		public int Count
		{
			get { return count; }
		}
		public int Total
		{
			get { return total; }
		}
		public DataRow[] SourceRows
		{
			get { return sourceRows; }
		}
	}
}