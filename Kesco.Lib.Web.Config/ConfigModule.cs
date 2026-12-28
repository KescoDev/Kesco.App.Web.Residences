using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Kesco.Lib.Log;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.Config
{
    public class ConfigModule : DBModule
    {
        public ConfigModule() : base(ConfigurationManager.AppSettings["DS_user"])
        {
            Env.DBM_ConfigDV = new ConfigDVModule();
        }


        public ConfigModule(string connectionString) : base(connectionString)
        {
        }

        protected override void Init()
        {
            base.Init();
            parameters.Add("setting_srv", Kesco.Lib.Web.Config.Settings.setting_srv);
            parameters.Add("creationTime", DateTime.Now.ToString());
            parameters.Add("appDomain", AppDomain.CurrentDomain.FriendlyName);
            parameters.Add("host", Dns.GetHostName());
            parameters.Add("creationTime", DateTime.Now.ToString());
        }


        public void LoadParameters(int clid, NameValueCollection parameters)
        {
            if (parameters.Count == 0) return;
            var cm = new SqlCommand();
            SqlDataReader r = null;

            string keys = "";
            int i = 0;
            foreach (string key in parameters.AllKeys)
            {
                keys += (i == 0 ? "" : ",") + "@p" + i;
                cm.Parameters.Add("@p" + i, key);
                i++;
            }
            cm.Parameters.Add("@clid", clid);
            cm.CommandText = string.Format(SQLQueries.q_НастройкиОбщие_Получить, keys);
            cm.Connection = new SqlConnection(ConnectionString);

            try
            {
                cm.Connection.Open();
                r = cm.ExecuteReader();

                while (r.Read()) parameters[r.GetString(0)] = r.GetString(1);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (r != null) r.Close();
                if (cm.Connection != null) cm.Connection.Close();
            }
        }


        public void LoadParametersQS(NameValueCollection parameters)
        {
            string QueryString = "";
            if (HttpContext.Current != null)
                QueryString = HttpContext.Current.Request.QueryString.ToString();

            string pat1 = "";
            string pat = "(?:^|&)(<keyName>=([^&]{1,}))";

            LoadParameters(0, parameters);

            pat1 = pat.Replace("<keyName>", "clid");
            var r = new Regex(pat1, RegexOptions.IgnoreCase);
            Match m = r.Match(QueryString);
            if (m.Success)
                LoadParameters(int.Parse(m.Groups[2].Value), parameters);
        }


        public void SaveParameters(int clid, NameValueCollection parameters)
        {
            if (parameters.Count == 0) return;
            var cm = new SqlCommand();
            cm.CommandText = SQLQueries.q_НастройкиОбщие_Записать + SQLQueries.q_НастройкиОбщие_ЗаписатьЗначения;
            cm.Parameters.Add("@CLID", clid);
            cm.Parameters.Add("@Key", SqlDbType.VarChar);
            cm.Parameters.Add("@Value", SqlDbType.VarChar);

            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();

                foreach (string key in parameters.AllKeys)
                {
                    cm.Parameters["@Key"].Value = key;
                    cm.Parameters["@Value"].Value = parameters[key];
                    cm.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (cm.Connection != null) cm.Connection.Close();
            }
        }


        public void SaveParametersQS(NameValueCollection parameters)
        {
            string QueryString = "";
            if (HttpContext.Current != null)
                QueryString = HttpContext.Current.Request.QueryString.ToString();

            string pat1 = "";
            string pat = "(?:^|&)(<keyName>=([^&]{1,}))";

            pat1 = pat.Replace("<keyName>", "clid");
            var r = new Regex(pat1, RegexOptions.IgnoreCase);
            Match m = r.Match(QueryString);
            if (m.Success)
                SaveParameters(int.Parse(m.Groups[2].Value), parameters);
            else
                SaveParameters(0, parameters);
        }


        public void SaveParametersByOneBatch(int clid, NameValueCollection parameters)
        {
            if (parameters.Count == 0) return;
            var cm = new SqlCommand();
            var sb = new StringBuilder();
            sb.Append(SQLQueries.q_НастройкиОбщие_Записать);

            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();

                int i = 0;
                foreach (string key in parameters.AllKeys)
                {
                    i++;
                    sb.AppendFormat("SELECT {0}, '{1}', '{2}'", clid, key, parameters[key]);
                    if (i != parameters.Count) sb.Append(" UNION \n");
                }

                cm.CommandText = sb.ToString();
                cm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (cm.Connection != null) cm.Connection.Close();
            }
        }
    }
}