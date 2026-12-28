using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Xml;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.DALC.Corporate.DataSets;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
    public class CorporateModule : DBModule
    {
        public CorporateModule()
            : this(Settings.DS_user)
        {
        }

        public CorporateModule(string connectionString) : base(connectionString)
        {
            Lib.Web.Corporate.Env.DBM_Corporate = new Lib.Web.Corporate.CorporateModule();
        }

        public string GetRoles(string employeeID)
        {
            var ret = "";
            var m = Regex.Matches(employeeID, "\\d+");

            if (m.Count == 0) return ret;

            var ids = "";
            for (var i = 0; i < m.Count; i++) ids += (i > 0 ? "," : "") + m[i].Value;

            SqlDataReader r = null;
            var cm =
                new SqlCommand(
                    "SELECT DISTINCT КодРоли FROM Инвентаризация.dbo.РолиСотрудников WHERE КодСотрудника IN (" + ids +
                    ") ORDER BY КодРоли");
            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();
                r = cm.ExecuteReader();
                while (r.Read()) ret += r.GetInt32(0) + ",";
            }
            finally
            {
                if (r != null) r.Close();
                cm.Connection.Close();
            }
            return ret;
        }

        public void FindСотрудники(DsoEmployee filter, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            Find(filter.GetSqlCommand(), ids, ref startRecord, ref maxRecords, dt);
        }

        public void FillТелефонныеНомераСотрудника(DataTable dt, int кодСотрудника)
        {
            Find(
                "SELECT * FROM vwТелефонныеНомера WHERE КодСотрудника=" + кодСотрудника +
                " ORDER BY КодТипаТелефонныхНомеров", dt);
        }

        public void FillMaritalStatus(DataTable dt)
        {
            Find("SELECT * FROM СостоянияБрака", dt);
        }

        public void FillСотрудникиByID(DataTable dt, int id)
        {
            var cmd = new SqlCommand("SELECT * FROM Сотрудники WHERE КодСотрудника=@ID");
            cmd.Parameters.Add("@ID", id);
            Find(cmd, dt);
        }

        public void FillЛицаЗаказчики(NameValueCollection coll)
        {
            var dt = new DataTable();
            Find("SELECT КодЛица, Кличка FROM ЛицаЗаказчики ORDER BY Кличка", dt);

            foreach (DataRow row in dt.Rows)
                coll.Add(row["КодЛица"].ToString(), row["Кличка"].ToString());
        }

        public void FillСотрудникиByLoginFull(DataTable dt, string loginFull)
        {
            var cmd = new SqlCommand("SELECT * FROM Сотрудники WHERE LoginFull=@LoginFull");
            cmd.Parameters.Add("@LoginFull", loginFull);
            Find(cmd, dt);
        }

        public void FillТекущийСотрудник(DataTable dt)
        {
            Find("SELECT * FROM fn_ТекущийСотрудник()", dt);
        }

        public void FillСотрудникиByКодЛица(DataTable dt, int кодЛица)
        {
            var cmd = new SqlCommand("SELECT * FROM Сотрудники WHERE КодЛица=@кодЛица");
            cmd.Parameters.Add("@кодЛица", кодЛица);
            Find(cmd, dt);
        }

        public void FindСотрудники(DataTable dt, string query)
        {
            Find("Select * From Сотрудники Where Сотрудник Like N'%" + query + "%'", dt);
        }

        public void FindСотрудникиByEmail(DataTable dt, string emails)
        {
            if (emails.Length == 0) return;
            var _emails = emails.Split(';');
            var emailsIN = "";
            for (var i = 0; i < _emails.Length; i++)
            {
                if (i > 0) emailsIN += ",";
                emailsIN += "'" + _emails[i] + "'";
            }

            Find("SELECT * FROM Сотрудники WHERE Login <> '' AND Состояние=0 AND Email IN(" + emailsIN + ")", dt);
        }

        public void FillТерриторииByID(DataTable dt, int id)
        {
            var cmd = new SqlCommand("SELECT * FROM Территории WHERE КодТерритории = @ID");
            cmd.Parameters.Add("@ID", id);
            Find(cmd, dt);
        }

        public EmployeePeriodsInfoDs CompleteEmployeePeriodsInfoDs(string emplName, string companyInfo, string postInfo,
            string divisionInfo, DateTime startDate, DateTime endDate, bool active, bool isRusLocal)
        {
            var sStartDate = startDate.ToString("yyyy-MM-dd HH:mm:ss");
            var sEndDate = endDate.AddHours(23).AddMinutes(59).AddSeconds(59).ToString("yyyy-MM-dd HH:mm:ss");

            var result = new EmployeePeriodsInfoDs();
            var additionalInnerJoin = String.Empty;
            var additionalRestrictions = String.Empty;
            var additionalRestrictionsCr = String.Empty;

            if (active)
                additionalRestrictionsCr += String.Format(" AND (T0.Состояние = 0)");

            if (!emplName.Equals(String.Empty))
            {
                var parts = emplName.Split(' ');
                if (parts.Length > 0)
                {
                    foreach (var part in parts)
                    {
                        additionalRestrictions += String.Format(" AND (T0.{0} LIKE '%{1}%')",
                            isRusLocal ? "Сотрудник" : "Employee", part);
                    }
                }
            }

            if (!postInfo.Equals(String.Empty))
            {
                additionalInnerJoin += " LEFT JOIN vwДолжности AS T1 ON (T0.КодСотрудника = T1.КодСотрудника)";
                additionalRestrictions += String.Format(" AND (T1.Должность LIKE N'%{0}%')", postInfo);
            }

            if (!divisionInfo.Equals(String.Empty))
            {
                if (additionalInnerJoin.IndexOf("LEFT JOIN vwДолжности") == -1)
                {
                    additionalInnerJoin += " LEFT JOIN vwДолжности AS T1 ON (T0.КодСотрудника = T1.КодСотрудника)";
                }
                additionalRestrictions +=
                    String.Format(
                        " AND EXISTS (SELECT P0.КодДолжности FROM vwДолжности AS P0 WHERE (T1.L >= P0.L AND T1.R <= P0.R) AND (P0.Подразделение LIKE N'%{0}%'))",
                        divisionInfo);
            }

            if (!companyInfo.Equals(String.Empty))
            {
                if (additionalInnerJoin.IndexOf("LEFT JOIN vwДолжности ") == -1)
                {
                    additionalInnerJoin += " LEFT JOIN vwДолжности AS T1 ON (T0.КодСотрудника = T1.КодСотрудника)";
                }

                additionalRestrictions += String.Format(" AND (T1.КодЛица = {0} OR T0.КодЛицаЗаказчика = {0})",
                    companyInfo);
            }

            var queryEmpl = String.Format(@"
SELECT DISTINCT T0.КодСотрудника, T0.Сотрудник, T0.Employee FROM Сотрудники AS T0{0}
WHERE (EXISTS (SELECT * FROM vwПроходыСотрудников (nolock) WHERE КодСотрудника = T0.КодСотрудника)){1}{2};",
                additionalInnerJoin, additionalRestrictionsCr, additionalRestrictions);

            var subqueryEmpl = String.Format("SELECT DISTINCT T0.КодСотрудника FROM Сотрудники AS T0{0} WHERE{1}",
                additionalInnerJoin, additionalRestrictions).Replace("WHERE AND", "WHERE");

            var additionalRestrictionsEntr =
                String.Format(
                    "(TE0.Когда >= convert(datetime, '{0}', 120)) AND (TE0.Когда <= convert(datetime, '{1}', 120))",
                    sStartDate, sEndDate);
            string entranceQuery;

            if (additionalRestrictions.Equals(String.Empty))
                entranceQuery =
                    String.Format(
                        "SELECT TE0.КодПроходаСотрудника, TE0.КодСотрудника, TE0.Когда, TE0.КодРасположения FROM vwПроходыСотрудников AS TE0 (nolock) WHERE {0} ORDER BY Когда",
                        additionalRestrictionsEntr);
            else
                entranceQuery =
                    String.Format(
                        "SELECT TE0.КодПроходаСотрудника, TE0.КодСотрудника, TE0.Когда, TE0.КодРасположения FROM vwПроходыСотрудников AS TE0 (nolock) WHERE (КодСотрудника IN ({0})) AND {1} ORDER BY Когда",
                        subqueryEmpl, additionalRestrictionsEntr);

            Find(queryEmpl, result.Сотрудники);

            Find(entranceQuery, result.ПроходыСотрудников);

            return result;
        }

        public EmployeePeriodsInfoDs CompleteEmployeePeriodsInfoDs(int emplId, DateTime startDate, DateTime endDate)
        {
            var sStartDate = startDate.ToString("yyyy-MM-dd HH:mm:ss");
            var sEndDate = endDate.AddHours(23).AddMinutes(59).AddSeconds(59).ToString("yyyy-MM-dd HH:mm:ss");

            var result = new EmployeePeriodsInfoDs();

            var cmd =
                new SqlCommand(
                    "SELECT КодСотрудника, Сотрудник, Employee FROM Сотрудники WHERE КодСотрудника = @КодСотрудника");
            cmd.Parameters.Add("@КодСотрудника", emplId);
            Find(cmd, result.Сотрудники);

            cmd =
                new SqlCommand(
                    String.Format(
                        "SELECT КодПроходаСотрудника, КодСотрудника, Когда, КодРасположения FROM vwПроходыСотрудников (nolock) WHERE (КодСотрудника = @КодСотрудника) AND (Когда >= convert(datetime, '{0}', 120)) AND (Когда <= convert(datetime, '{1}', 120))",
                        sStartDate, sEndDate));
            cmd.Parameters.Add("@КодСотрудника", emplId);
            Find(cmd, result.ПроходыСотрудников);

            return result;
        }

        public HolidaysInfoDs CompleteHolidaysInfoDs(DateTime startDate, DateTime endDate)
        {
            var sStartDate = startDate.ToString("yyyy-MM-dd HH:mm:ss");
            var sEndDate = endDate.AddHours(23).AddMinutes(59).AddSeconds(59).ToString("yyyy-MM-dd HH:mm:ss");

            var result = new HolidaysInfoDs();

            var cmd =
                new SqlCommand(
                    String.Format(
                        "SELECT Дата, Название, РабочийВыходной, Праздник FROM Праздники WHERE (Дата >= convert(datetime, '{0}', 120)) AND (Дата <= convert(datetime, '{1}', 120)) AND (КодТерритории = 188)",
                        sStartDate, sEndDate));
            Find(cmd, result.Праздники);

            return result;
        }

        public EmployeePeriodsInfoDs CompleteEmployeePeriodsInfoDs(int emplId, DateTime startDateP1, DateTime endDateP1,
            DateTime startDateP2, DateTime endDateP2)
        {
            var sStartDateP1 = startDateP1.ToString("yyyy-MM-dd HH:mm:ss");
            var sEndDateP1 = endDateP1.ToString("yyyy-MM-dd HH:mm:ss");

            var sStartDateP2 = startDateP2.ToString("yyyy-MM-dd HH:mm:ss");
            var sEndDateP2 = endDateP2.ToString("yyyy-MM-dd HH:mm:ss");

            var result = new EmployeePeriodsInfoDs();

            var cmd =
                new SqlCommand(
                    "SELECT КодСотрудника, Сотрудник, Employee FROM Сотрудники WHERE КодСотрудника = @КодСотрудника");
            cmd.Parameters.Add("@КодСотрудника", emplId);
            Find(cmd, result.Сотрудники);

            cmd = new SqlCommand(String.Format(@"
SELECT КодПроходаСотрудника, КодСотрудника, Когда, КодРасположения
FROM vwПроходыСотрудников (nolock)
WHERE (КодСотрудника = @КодСотрудника) AND ((Когда >= convert(datetime, '{0}', 120) AND Когда <= convert(datetime, '{1}', 120))
	OR (Когда >= convert(datetime, '{2}', 120) AND Когда <= convert(datetime, '{3}', 120)))", sStartDateP1, sEndDateP1,
                sStartDateP2, sEndDateP2));
            cmd.Parameters.Add("@КодСотрудника", emplId);
            Find(cmd, result.ПроходыСотрудников);

            return result;
        }

        public void FindТерритории(DsoArea filter, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            Find(filter.GetSqlCommand(), ids, ref startRecord, ref maxRecords, dt);
        }

        public string GetTelCode(int idArea, bool full)
        {
            var telCode = "";
            var cm = new SqlCommand();
            var cn = new SqlConnection();
            cm.CommandText = @"
SELECT TOP 1 CASE КодТТерритории
		WHEN 2 THEN  ТелКодСтраны
		WHEN 5 THEN  ТелКодСтраны ELSE " +
                             (full
                                 ? "ТелефонныйКод"
                                 : "SUBSTRING(ТелефонныйКод, ISNULL(LEN(ТелКодСтраны),0)+1, LEN(ТелефонныйКод))") +
                             @" END
FROM Территории
		LEFT JOIN ТелефонныеКоды ON Территории.КодТерритории = ТелефонныеКоды.КодТерритории
WHERE КодТерритории=@КодТерритории ";


            cm.Parameters.Add("@КодТерритории", idArea);
            cm.Connection = cn;

            try
            {
                cn.ConnectionString = ConnectionString;
                cn.Open();
                var rez = cm.ExecuteScalar();
                if (rez != DBNull.Value)
                    telCode = rez.ToString();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (cm.Connection.State == ConnectionState.Open) cm.Connection.Close();
            }

            return telCode;
        }

        public void GetAreaInfo(string text, ref string areaName, ref string telCodeCountry, ref string telCodeInCountry,
            ref string direction, ref string phone)
        {
            areaName = "";

            telCodeInCountry = "";
            direction = "";
            phone = "";

            var textNum = Regex.Replace(text, @"\D", "");

            if (textNum.Length == 0) return;

            if (telCodeCountry.Trim().Length == 0)
            {
                if (textNum.StartsWith("810"))
                    textNum = "+" + textNum.Remove(0, 3);
                if (textNum.StartsWith("00"))
                    textNum = "+" + textNum.Remove(0, 2);
                else if (textNum.StartsWith("8"))
                    textNum = "+7" + textNum.Remove(0, 1);

                if (textNum.StartsWith("+"))
                    textNum = textNum.Remove(0, 1);

                if (textNum.Length == 0) return;
            }

            var cm = new SqlCommand();
            var cn = new SqlConnection();
            var q = @"
SELECT TOP 1  	@Направление = Направление,
				@ТелКодСтраны = ТелКодСтраны,
				@ТелКодВСтране = SUBSTRING(ТелефонныйКод, ISNULL(LEN(ТелКодСтраны),0)+1, LEN(ТелефонныйКод)),
				@ДлинаКодаОбласти = ТелефонныеКоды.ДлинаКодаОбласти,
				@Территория = Территория
FROM ТелефонныеКоды
	INNER JOIN Территории ON ТелефонныеКоды.КодТерритории = Территории.КодТерритории
WHERE (@Телефон LIKE ТелефонныйКод + '%')
ORDER BY LEN(ТелефонныйКод) DESC
";

            try
            {
                cm.Parameters.Add("@Телефон", textNum);

                cm.CommandText = q;
                cn.ConnectionString = ConnectionString;
                cm.Connection = cn;

                cm.Parameters.Add("@Направление", SqlDbType.VarChar, 300);
                cm.Parameters["@Направление"].Direction = ParameterDirection.Output;
                cm.Parameters.Add("@ТелКодСтраны", SqlDbType.VarChar, 20);
                cm.Parameters["@ТелКодСтраны"].Direction = ParameterDirection.Output;
                cm.Parameters.Add("@ТелКодВСтране", SqlDbType.VarChar, 20);
                cm.Parameters["@ТелКодВСтране"].Direction = ParameterDirection.Output;
                cm.Parameters.Add("@ДлинаКодаОбласти", SqlDbType.Int, 4);
                cm.Parameters["@ДлинаКодаОбласти"].Direction = ParameterDirection.Output;
                cm.Parameters.Add("@Территория", SqlDbType.VarChar, 80);
                cm.Parameters["@Территория"].Direction = ParameterDirection.Output;
                cm.Connection.Open();
                cm.ExecuteNonQuery();
                direction = cm.Parameters["@Направление"].Value.ToString();
                telCodeCountry = cm.Parameters["@ТелКодСтраны"].Value.ToString();
                var DlinaCoda = 0;
                if (cm.Parameters["@ДлинаКодаОбласти"].Value != DBNull.Value &&
                    cm.Parameters["@ДлинаКодаОбласти"].Value.ToString().Length > 0)
                    DlinaCoda = Convert.ToInt32(cm.Parameters["@ДлинаКодаОбласти"].Value);

                var PhoneWithoutCountry = textNum.Remove(0, telCodeCountry.Length);
                telCodeInCountry = PhoneWithoutCountry.Substring(0, Math.Min(DlinaCoda, PhoneWithoutCountry.Length));


                areaName = cm.Parameters["@Территория"].Value.ToString();

                var PhoneNum = textNum.Remove(0, string.Concat(telCodeCountry, telCodeInCountry).Length);
                if (PhoneNum.Length > 0)
                {
                    var Phone2 = "";
                    //возмьем из исходного номера столько цифр с конца пока не получится номер Phone2
                    for (var i = 0; i < textNum.Length; i++)
                    {
                        phone = textNum[textNum.Length - 1 - i] + phone;

                        if (char.IsDigit(textNum[textNum.Length - 1 - i]))
                            Phone2 = textNum[textNum.Length - 1 - i] + Phone2;

                        if (PhoneNum == Phone2)
                            break;
                    }
                }

                var lengthCode = Math.Min(DlinaCoda, telCodeInCountry.Length);
                phone = telCodeInCountry.Substring(lengthCode, telCodeInCountry.Length - lengthCode) + phone;
                telCodeInCountry = telCodeInCountry.Substring(0, lengthCode);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (cm.Connection.State == ConnectionState.Open) cm.Connection.Close();
            }
        }

        public string GetXmlArea(string id)
        {
            var dt = new DataTable();
            var ret = "";

            Find(@"
SELECT t1.*,(SELECT count(*) FROM Территории t2 WHERE  t2.L >= t1.L and t2.R <= t1.R and t2.КодТТерритории=3) CountStates
FROM Территории t1 WHERE КодТерритории=" + id, dt);

            if (dt.Rows.Count != 0)
            {
                var doc = new XmlDocument();
                var root = doc.CreateElement("root");
                doc.AppendChild(root);

                for (var i = 0; i < dt.Columns.Count; i++)
                {
                    if (dt.Rows[0][dt.Columns[i]].Equals(DBNull.Value))
                        root.SetAttribute(dt.Columns[i].ColumnName, "");
                    else
                        root.SetAttribute(dt.Columns[i].ColumnName, dt.Rows[0][dt.Columns[i]].ToString());
                }
                ret = doc.OuterXml;
            }

            return ret;
        }

        protected override void Init()
        {
            base.Init();
            
            parameters.Add("user_photo", Settings.user_photo);
            parameters.Add("user_search", Settings.user_search);            
            parameters.Add("user_srv", Settings.user_srv);
            parameters.Add("location_search", Settings.location_search);
            parameters.Add("socket_search", Settings.socket_search);
            parameters.Add("tel_search", Settings.tel_search);
            parameters.Add("tel_form", Settings.tel_form);
            parameters.Add("model_search", Settings.model_search);
            parameters.Add("model_form", Settings.model_form);
            parameters.Add("roles_search", Settings.roles_search);
            parameters.Add("dirs_search", Settings.dirs_search);
            parameters.Add("equipment_search", Settings.equipment_search);
            parameters.Add("equipment_form", Settings.equipment_form);
            parameters.Add("postphone_search", Settings.postphone_search);
            parameters.Add("area_search", Settings.area_search);
        }
    }
}