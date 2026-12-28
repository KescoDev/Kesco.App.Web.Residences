using System;
using System.Data;
using Kesco.Lib.Web.DataObjectModel.DALC.Corporate.DataSets;

namespace Kesco.Lib.Web.DataObjectModel.Business.Corporate
{
    public class EmployeeTimePeriodsInfo
    {
        #region Private Members

        private EmployeeTimeInervals workPeriods = new EmployeeTimeInervals();
        private EmployeeTimeInervals absentPeriods = new EmployeeTimeInervals();
        private DateTime startTime;
        private DateTime endTime;
        private bool hasErrors;
        private bool resolvePlaces = false;

        // если установлено в true, то вычисляем в пользу сотрудника
        private DataRow[] sourceRows;
        private bool employeePrimary;

        #endregion

        #region Static Members

        public static Int32 GetMaxId(DateTime startPeriod, DateTime endPeriod, int emplCode)
        {
            DataTable resultTable = new DataTable();
            Env.Corporate.Find(String.Format("SELECT TOP 1 КодПроходаСотрудника FROM vwПроходыСотрудников (nolock) WHERE (Когда >= convert(datetime, '{0}', 120)) AND (Когда <= convert(datetime, '{1}', 120)) AND (КодСотрудника = {2}) ORDER BY КодПроходаСотрудника DESC",
                                             startPeriod.Date.ToString("yyyy-MM-dd HH:mm:ss"), (endPeriod.Date.AddHours(23).AddMinutes(59).AddSeconds(59)).ToString("yyyy-MM-dd HH:mm:ss"), emplCode), resultTable);

            Int32 result = -1;

            if (resultTable.Rows.Count > 0)
            {
                result = (Int32)resultTable.Rows[0]["КодПроходаСотрудника"];
            }

            return result;
        }

        public static Int32 GetMaxId(int emplCode)
        {
            DataTable resultTable = new DataTable();
            Env.Corporate.Find(String.Format("SELECT TOP 1 КодПроходаСотрудника FROM vwПроходыСотрудников (nolock) WHERE (КодСотрудника = {0}) ORDER BY КодПроходаСотрудника DESC",
                                             emplCode), resultTable);

            Int32 result = -1;

            if (resultTable.Rows.Count > 0)
            {
                result = (Int32)resultTable.Rows[0]["КодПроходаСотрудника"];
            }

            return result;
        }

        public static Int32 GetMaxId()
        {
            DataTable resultTable = new DataTable();
            Env.Corporate.Find("SELECT TOP 1 КодПроходаСотрудника FROM vwПроходыСотрудников (nolock) ORDER BY КодПроходаСотрудника DESC", resultTable);

            Int32 result = -1;

            if (resultTable.Rows.Count > 0)
            {
                result = (Int32)resultTable.Rows[0]["КодПроходаСотрудника"];
            }

            return result;
        }

        public static Int32 GetMaxId(DateTime startPeriod, DateTime endPeriod)
        {
            DataTable resultTable = new DataTable();
            Env.Corporate.Find(String.Format("SELECT TOP 1 КодПроходаСотрудника FROM vwПроходыСотрудников (nolock) WHERE (Когда >= convert(datetime, '{0}', 120)) AND (Когда <= convert(datetime, '{1}', 120)) ORDER BY КодПроходаСотрудника DESC",
                                             startPeriod.Date.ToString("yyyy-MM-dd HH:mm:ss"), (endPeriod.Date.AddHours(23).AddMinutes(59).AddSeconds(59)).ToString("yyyy-MM-dd HH:mm:ss")), resultTable);

            Int32 result = -1;

            if (resultTable.Rows.Count > 0)
            {
                result = (Int32)resultTable.Rows[0]["КодПроходаСотрудника"];
            }

            return result;
        }

        #endregion

        #region Public Accessors

        public bool HasErrors
        {
            get { return hasErrors; }
        }

        public object EntranceTime
        {
            get
            {
                object res = null;
                if (sourceRows != null && sourceRows.Length > 0)
                {
                    if (sourceRows[0]["КодРасположения"] != DBNull.Value)
                    {
                        res = sourceRows[0]["Когда"];
                    }
                }
                return res;
            }
        }

        public object ExitTime
        {
            get
            {
                object res = null;
                if (sourceRows != null && sourceRows.Length > 0)
                {
                    if (sourceRows[sourceRows.Length - 1]["КодРасположения"] == DBNull.Value)
                    {
                        res = sourceRows[sourceRows.Length - 1]["Когда"];
                    }
                }
                return res;
            }
        }

        public TimeSpan TotalWorkTime
        {
            get
            {
                TimeSpan res = new TimeSpan(0, 0, 0);
                foreach (TimeInterval interval in workPeriods)
                {
                    res += interval.PeriodDuration;
                }
                return res;
            }
        }

        public TimeSpan TotalAbsentTime
        {
            get
            {
                TimeSpan res = new TimeSpan(0, 0, 0);
                foreach (TimeInterval interval in absentPeriods)
                {
                    res += interval.PeriodDuration;
                }
                return res;
            }
        }

        public EmployeeTimeInervals EmployeeWorkTimeInervals
        {
            get { return workPeriods; }
        }

        public EmployeeTimeInervals EmployeeAbsentTimeInervals
        {
            get { return absentPeriods; }
        }

        #endregion

        #region Constructors

        private EmployeeTimePeriodsInfo() { }

        public EmployeeTimePeriodsInfo(DateTime startPeriod, DateTime endPeriod, int emplCode, bool pEmployeePrimary)
        {
            employeePrimary = pEmployeePrimary;
            startTime = startPeriod;
            endTime = endPeriod;
            ComlpeteEventsTableFromDB(startPeriod, endPeriod, emplCode, false);
            CompletePeriods();
        }

        public EmployeeTimePeriodsInfo(DateTime startPeriod, DateTime endPeriod, int emplCode, bool pEmployeePrimary, bool pResolvePlaces)
        {
            employeePrimary = pEmployeePrimary;
            startTime = startPeriod;
            endTime = endPeriod;
            resolvePlaces = pResolvePlaces;
            ComlpeteEventsTableFromDB(startPeriod, endPeriod, emplCode, resolvePlaces);
            CompletePeriods();
        }

        public EmployeeTimePeriodsInfo(DateTime startPeriod, DateTime endPeriod, int emplCode, bool pEmployeePrimary, EmployeePeriodsInfoDs.ПроходыСотрудниковDataTable sourceTable)
        {
            employeePrimary = pEmployeePrimary;
            startTime = startPeriod;
            endTime = endPeriod;
            ComlpeteEventsTableFromDataTable(startPeriod, endPeriod, emplCode, sourceTable);
            CompletePeriods();
        }

        #endregion

        #region Private Methods

        private void ComlpeteEventsTableFromDB(DateTime startPeriod, DateTime endPeriod, int emplCode, bool resolvePlaces)
        {
            DataTable tEvents = new DataTable();

            if (resolvePlaces)
            {
               // Env.Corporate.Find(String.Format("SELECT Когда, КодРасположения, dbo.fn_Tree_Расположения_FullPath(КодРасположения,1) Расположение FROM vwПроходыСотрудников (nolock) WHERE (Когда >= convert(datetime, '{0}', 120)) AND (Когда <= convert(datetime, '{1}', 120)) AND (КодСотрудника = {2}) ORDER BY Когда",
                Env.Corporate.Find(String.Format("SELECT Когда, КодРасположения, CASE WHEN КодРасположения IS NULL THEN '' ELSE Считыватель END Расположение FROM vwПроходыСотрудников (nolock) WHERE (Когда >= convert(datetime, '{0}', 120)) AND (Когда <= convert(datetime, '{1}', 120)) AND (КодСотрудника = {2}) ORDER BY Когда",
                                                 startPeriod.Date.ToString("yyyy-MM-dd HH:mm:ss"), (endPeriod.Date.AddHours(23).AddMinutes(59).AddSeconds(59)).ToString("yyyy-MM-dd HH:mm:ss"), emplCode), tEvents);
            }
            else
            {
                Env.Corporate.Find(String.Format("SELECT Когда, КодРасположения FROM vwПроходыСотрудников (nolock) WHERE (Когда >= convert(datetime, '{0}', 120)) AND (Когда <= convert(datetime, '{1}', 120)) AND (КодСотрудника = {2}) ORDER BY Когда",
                                                 startPeriod.Date.ToString("yyyy-MM-dd HH:mm:ss"), (endPeriod.Date.AddHours(23).AddMinutes(59).AddSeconds(59)).ToString("yyyy-MM-dd HH:mm:ss"), emplCode), tEvents);
            }

            sourceRows = tEvents.Select();
        }

        private void ComlpeteEventsTableFromDataTable(DateTime startPeriod, DateTime endPeriod, int emplCode, EmployeePeriodsInfoDs.ПроходыСотрудниковDataTable sourceTable)
        {
            String filterString = String.Format("Когда >= '{0}' AND Когда <= '{1}' AND КодСотрудника = {2}", startPeriod.Date.ToString("yyyy-MM-dd HH:mm:ss"),
                                                endPeriod.Date.AddHours(23).AddMinutes(59).AddSeconds(59).ToString("yyyy-MM-dd HH:mm:ss"), emplCode);

            sourceRows = sourceTable.Select(filterString, "Когда");
        }


        private void CompletePeriods()
        {
            TimeSpan ts = endTime.AddDays(1) - startTime;

            double totalDays = ts.TotalDays; // число дней в диапазоне дат

            TimeSpan t = startTime - startTime.ToLocalTime();

            hasErrors = false;

            if (sourceRows.Length > 0)
            {
                workPeriods.Clear();
                absentPeriods.Clear();

                for (double dayNum = 0; dayNum < totalDays; dayNum++)
                { // нарезка диапазона по суткам
                    bool expectingEntrance = true;
                    DateTime enterTime = DateTime.MinValue;

                    bool exitTimeEmpty = true;
                    DateTime exitTime = DateTime.MinValue;

                    int enterCode = -1;
                    string enterPlace = String.Empty;

                    for (int i = 0; i < sourceRows.Length; i++)
                    {
                        if ((DateTime)sourceRows[i]["Когда"] < startTime.AddDays(dayNum) || (DateTime)sourceRows[i]["Когда"] >= startTime.AddDays(dayNum + 1)) /* если запись не попадает в диапазон обрабатываемого дня */
                        {
                            continue;
                        }

                        if (expectingEntrance)
                        {
                            if (sourceRows[i]["КодРасположения"] == DBNull.Value)
                            {
                                hasErrors = true;
                                // исключительная ситуация: если не был зафиксирован вход (идут 2 выхода подряд или 1ая позиция - выход)
                                if (exitTimeEmpty)
                                {
                                    // 1ая позиция - выход
                                    if (employeePrimary)
                                    {
                                        workPeriods.Add(new TimeInterval(startTime.AddDays(dayNum).AddMinutes((int)t.TotalMinutes), ((DateTime)sourceRows[i]["Когда"]), -1, true, false));
                                    }
                                    else
                                    {
                                        workPeriods.Add(new TimeInterval((DateTime)sourceRows[i]["Когда"], (DateTime)sourceRows[i]["Когда"], -1, true, false));
                                    }
                                }
                                else
                                {
                                    // идут 2 выхода подряд
                                    if (employeePrimary)
                                    {
                                        workPeriods.Add(new TimeInterval(exitTime, (DateTime)sourceRows[i]["Когда"], -1, true, false));
                                        absentPeriods.Add(new TimeInterval(exitTime, exitTime, -1, false, true));
                                    }
                                    else
                                    {
                                        workPeriods.Add(new TimeInterval((DateTime)sourceRows[i]["Когда"], (DateTime)sourceRows[i]["Когда"], -1, true, false));
                                        absentPeriods.Add(new TimeInterval(exitTime, (DateTime)sourceRows[i]["Когда"], -1, false, true));
                                    }
                                }

                                exitTimeEmpty = false;
                                exitTime = (DateTime)sourceRows[i]["Когда"];
                                continue;
                            }

                            enterCode = (int)sourceRows[i]["КодРасположения"];
                            enterTime = (DateTime)sourceRows[i]["Когда"];
                            enterPlace = resolvePlaces ? sourceRows[i]["Расположение"].ToString() : String.Empty;
                            expectingEntrance = false;

                            if (!exitTimeEmpty)
                            {
                                absentPeriods.Add(new TimeInterval(exitTime, enterTime, -1));
                            }
                        }
                        else
                        {
                            if (sourceRows[i]["КодРасположения"] != DBNull.Value)
                            {
                                // исключительная ситуация: если не был зафиксирован выход (идут 2 входа подряд)
                                hasErrors = true;

                                if (employeePrimary)
                                {
                                    workPeriods.Add(new TimeInterval(enterTime, ((DateTime)sourceRows[i]["Когда"]), enterCode, false, true, enterPlace));
                                    absentPeriods.Add(new TimeInterval((DateTime)sourceRows[i]["Когда"], (DateTime)sourceRows[i]["Когда"], -1, true, false));
                                }
                                else
                                {
                                    workPeriods.Add(new TimeInterval(enterTime, enterTime, enterCode, false, true, enterPlace));
                                    absentPeriods.Add(new TimeInterval(enterTime, (DateTime)sourceRows[i]["Когда"], -1, true, false));
                                }

                                enterTime = (DateTime)sourceRows[i]["Когда"];
                                enterCode = (int)sourceRows[i]["КодРасположения"];
                                enterPlace = resolvePlaces ? sourceRows[i]["Расположение"].ToString() : String.Empty;

                                continue;
                            }

                            workPeriods.Add(new TimeInterval(enterTime, (DateTime)sourceRows[i]["Когда"], enterCode, enterPlace));
                            expectingEntrance = true;
                            exitTimeEmpty = false;
                            exitTime = (DateTime)sourceRows[i]["Когда"];
                        }
                    }

                    if (!expectingEntrance)
                    {
                        if (enterTime.Date == DateTime.Today)
                        {
                            workPeriods.Add(new TimeInterval(enterTime, DateTime.UtcNow, enterCode, false, false, enterPlace));
                        }
                        else
                        {
                            // исключительная ситуация: за день не был зафиксирован окончательный выход из офиса
                            hasErrors = true;
                            if (employeePrimary)
                            {
                                workPeriods.Add(new TimeInterval(enterTime, startTime.AddDays(dayNum + 1).AddSeconds(-1).AddMinutes((int)t.TotalMinutes), enterCode, false, true, enterPlace));
                            }
                            else
                            {
                                workPeriods.Add(new TimeInterval(enterTime, enterTime, enterCode, false, true, enterPlace));
                            }
                        }
                    }
                }
            }
        }

        #endregion
    }
}