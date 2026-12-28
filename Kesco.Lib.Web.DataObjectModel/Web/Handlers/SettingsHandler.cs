using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;

namespace Kesco.Lib.Web.DataObjectModel.Web.Handlers
{
    public enum SettingsCommand
    {
        GetParameter,
        SaveParameter,
        GetParameters,
        SaveParameters
    }

    public class SettingsHandler : IHttpHandler
    {
        protected const string SqlSelect = @"
SELECT Значение FROM [Инвентаризация].[dbo].[vwНастройки] 
WHERE [КодНастройкиКлиента] = @КодКлиента AND [Параметр] = @ИмяПараметра";

        protected const string SqlInsert = @"
INSERT INTO [Инвентаризация].[dbo].[vwНастройки]([КодНастройкиКлиента],[Параметр],[Значение])
VALUES(@КодКлиента, @ИмяПараметра, @Значение)";

        #region IHttpHandler Members

        public bool IsReusable => false;

        public void ProcessRequest(HttpContext context)
        {
            var qs = context.Request.QueryString;
            var fv = context.Request.Form;
            int clid;
            int command;
            string key = fv["key"];
            string keys = fv["keys"];
            string value = fv["value"];
            string values = fv["values"];
            string result = string.Empty;

            if (string.IsNullOrEmpty(qs["clid"]))
                throw new DetailedException("В строку запроса не передан идентификатор клиентского приложения (clid)!", null);

            if (!int.TryParse(qs["clid"], out clid))
                throw new DetailedException("В строку запроса передан некорректный идентификатор клиентского приложения (clid)!", null);

            if (string.IsNullOrEmpty(qs["command"]))
                throw new DetailedException("В строку запроса не передан тип операции (command)!", null);

            if (!int.TryParse(qs["command"], out command))
                throw new DetailedException("В строку запроса передан некорректный тип операции (command)!", null);

            switch ((SettingsCommand)command)
            {
                case SettingsCommand.GetParameter:
                    if (string.IsNullOrEmpty(key))
                        throw new DetailedException("Переменные формы не содержат название параметра (key)!", null);
                    result = GetParameter(clid, key);
                    break;

                case SettingsCommand.SaveParameter:
                    if (string.IsNullOrEmpty(key))
                        throw new DetailedException("Переменные формы не содержат название параметра (key)!", null);
                    if (string.IsNullOrEmpty(value))
                        throw new DetailedException("Переменные формы не содержат значение параметра (value)!", null);
                    SaveParameter(clid, key, value);
                    break;

                case SettingsCommand.GetParameters:
                    if (string.IsNullOrEmpty(keys))
                        throw new DetailedException("Переменные формы не содержат названия параметров (keys)!", null);
                    result = GetParameters(clid, keys);
                    break;

                case SettingsCommand.SaveParameters:
                    if (string.IsNullOrEmpty(values))
                        throw new DetailedException("Переменные формы не содержат названия и значения параметров (values)!", null);
                    SaveParameters(clid, values);
                    break;

                default:
                    throw new DetailedException("В строку запроса передан неизвестный тип операции (command)!", null);
            }

            OnResponseBegin(context);
            context.Response.Write(result);
            OnResponseEnd(context);
        }

        #endregion

        /// <summary>
        ///     Действия в начале HTTP-ответа
        /// </summary>
        /// <param name="context">HTTP-контекст</param>
        protected void OnResponseBegin(HttpContext context)
        {
            context.Response.Clear();
            context.Response.CacheControl = "no-cache";
            context.Response.ContentType = "text/plain";
            context.Response.ContentEncoding = Encoding.UTF8;
        }

        /// <summary>
        ///     Действия при окончании HTTP-ответа
        /// </summary>
        /// <param name="context">HTTP-контекст</param>
        protected void OnResponseEnd(HttpContext context)
        {
            context.Response.Flush();
            context.Response.SuppressContent = true;
            context.ApplicationInstance.CompleteRequest();
        }

        /// <summary>
        /// Получить значение параметра
        /// </summary>
        /// <param name="clid">Идентификатор клиентского приложения</param>
        /// <param name="key">Название параметра</param>
        protected string GetParameter(int clid, string key)
        {
            string value = string.Empty;
            using (SqlConnection cn = new SqlConnection(Config.Settings.DS_user))
            {
                using (SqlCommand cm = new SqlCommand(SqlSelect, cn))
                {
                    try
                    {
                        cn.Open();
                        cm.Parameters.Add("@КодКлиента", clid);
                        cm.Parameters.Add("@ИмяПараметра", key);

                        using (SqlDataReader dr = cm.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                dr.Read();
                                if (!dr.IsDBNull(0))
                                    value = dr.GetString(0);
                            }
                        }
                    }
                    catch (SqlException sex)
                    {
                        throw new DetailedException(sex.Message, sex, cm);
                    }
                    catch (Exception ex)
                    {
                        throw new DetailedException(ex.Message, ex);
                    }
                }
            }

            return value;
        }

        /// <summary>
        /// Сохранить значение параметра
        /// </summary>
        /// <param name="clid">Идентификатор клиентского приложения</param>
        /// <param name="key">Название параметра</param>
        /// <param name="value">Значение</param>
        protected void SaveParameter(int clid, string key, string value)
        {
            using (SqlConnection cn = new SqlConnection(Settings.DS_user))
            {
                using (SqlCommand cm = new SqlCommand(SqlInsert, cn))
                {
                    try
                    {
                        cn.Open();
                        cm.Parameters.Add("@КодКлиента", clid);
                        cm.Parameters.Add("@ИмяПараметра", key);
                        cm.Parameters.Add("@Значение", value);
                        cm.ExecuteNonQuery();
                    }
                    catch (SqlException sex)
                    {
                        throw new DetailedException(sex.Message, sex, cm);
                    }
                    catch (Exception ex)
                    {
                        throw new DetailedException(ex.Message, ex);
                    }
                }
            }
        }

        /// <summary>
        /// Получить значения группы параметров
        /// </summary>
        /// <param name="clid">Идентификатор клиентского приложения</param>
        /// <param name="keys">Строка из названий параметров</param>
        protected string GetParameters(int clid, string keys)
        {
            XmlDocument doc = new XmlDocument();
            XmlElement dir = doc.CreateElement("PARAMETERS");
            string[] key = keys.Split(',');

            using (SqlConnection cn = new SqlConnection(Settings.DS_user))
            {
                using (SqlCommand cm = new SqlCommand(SqlSelect, cn))
                {
                    try
                    {
                        cn.Open();
                        cm.Parameters.Add("@КодКлиента", clid);
                        cm.Parameters.Add("@ИмяПараметра", SqlDbType.VarChar);
                        for (int i = 0; i < key.Length; i++)
                        {
                            cm.Parameters["@ИмяПараметра"].Value = key[i];
                            using (SqlDataReader dr = cm.ExecuteReader())
                            {
                                if (dr.HasRows)
                                {
                                    dr.Read();
                                    if (!dr.IsDBNull(0))
                                    {
                                        XmlElement dir1 = doc.CreateElement("PARAMETER");
                                        dir1.SetAttribute("key", key[i]);
                                        dir1.SetAttribute("value", dr.GetString(0));
                                        dir.AppendChild(dir1);
                                    }
                                }
                            }
                        }
                        doc.AppendChild(dir);
                    }
                    catch (SqlException sex)
                    {
                        throw new DetailedException(sex.Message, sex, cm);
                    }
                    catch (Exception ex)
                    {
                        throw new DetailedException(ex.Message, ex);
                    }
                }
            }

            return doc.InnerXml;
        }

        /// <summary>
        /// Сохранить группу параметров
        /// </summary>
        /// <param name="clid">Идентификатор клиентского приложения</param>
        /// <param name="values">Строка из пар параметр-значение</param>
        protected void SaveParameters(int clid, string values)
        {
            string _parameterPattern = "([^" + Regex.Escape("|") + "]{1,})=([^" + Regex.Escape("|") + "]{0,})";

            Regex r = new Regex(_parameterPattern);
            Match m = r.Match(values);

            if (!m.Success) return;

            using (SqlConnection cn = new SqlConnection(Settings.DS_user))
            {
                using (SqlCommand cm = new SqlCommand(SqlInsert, cn))
                {
                    try
                    {
                        cn.Open();
                        cm.Parameters.Add("@КодКлиента", clid);
                        cm.Parameters.Add("@ИмяПараметра", SqlDbType.VarChar);
                        cm.Parameters.Add("@Значение", SqlDbType.VarChar);

                        while (m.Success)
                        {
                            cm.Parameters["@ИмяПараметра"].Value = m.Groups[1].Value;
                            cm.Parameters["@Значение"].Value = m.Groups[2].Value;
                            cm.ExecuteNonQuery();

                            m = m.NextMatch();
                        }
                    }
                    catch (SqlException sex)
                    {
                        throw new DetailedException(sex.Message, sex, cm);
                    }
                    catch (Exception ex)
                    {
                        throw new DetailedException(ex.Message, ex);
                    }
                }
            }
        }
    }
}
