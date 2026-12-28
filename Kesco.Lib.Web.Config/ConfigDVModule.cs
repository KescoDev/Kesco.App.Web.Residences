using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Log;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.Config
{
    public class ConfigDVModule : DBModule
    {
        private string _¬рем€ќтметкиѕрочтени€;
        private string _ƒокументыѕодуровней;
        private string _»скатьЌесколькоƒокументовѕоЎтрихкоду;
        private string _ одЋица;
        private string _ одыƒокументов—в€зующих;
        private string _ѕереходЌа—ледующийѕриќтправке—ообщени€;
        private string _ѕодпись¬ыполнено—ообщение;
        private string _ѕодтв√рупповыхќпераций;
        private string _ѕодтв”далени€;
        private string _ѕоказыватьЌовости;
        private string _ѕор€док√руппировки;
        private string _—охранениеƒобавить¬–аботу;
        private string _—охранениеќткрыть—охранЄнный;
        private string _—охранениеѕослать—ообщение;
        private string _”ведомление—ообщени€;
        private string _‘аксы¬ход€щие“олькоЌе—охранЄнные;
        private string _‘аксыќтправленные“олькоЌе—охранЄнные;
        private string _‘ильтрƒатыјрхивировани€;
        private string _‘ильтрƒатыƒокумента;
        private string _‘ильтрƒаты—оздани€;

        public ConfigDVModule()
            : base(ConfigurationManager.AppSettings["DS_doc"])
        {
        }


        public ConfigDVModule(string connectionString) : base(connectionString)
        {
            LoadDVParameters();
        }

        public string  одЋица
        {
            get
            {
                if (_ одЋица == null) LoadDVParameters();
                return _ одЋица;
            }
        }

        public string ѕор€док√руппировки
        {
            get
            {
                if (_ѕор€док√руппировки == null) LoadDVParameters();
                return _ѕор€док√руппировки;
            }
        }

        public string ѕодпись¬ыполнено—ообщение
        {
            get
            {
                LoadDVParameters();
                return _ѕодпись¬ыполнено—ообщение;
            }
            set { _ѕодпись¬ыполнено—ообщение = value; }
        }


        public void LoadDVParameters()
        {
            var cn = new SqlConnection(ConnectionString);
            SqlCommand cm = cn.CreateCommand();
            cm.CommandText = SQLQueries.q_Ќастройкијрхива_ѕолучить;

            SqlDataReader dr = null;
            try
            {
                cn.Open();
                dr = cm.ExecuteReader();

                if (dr.Read())
                {
                    _ одЋица = dr[" одЋица"].ToString();
                    _ѕор€док√руппировки = dr["ѕор€док√руппировки"].ToString();
                    _ одыƒокументов—в€зующих = dr[" одыƒокументов—в€зующих"].ToString();
                    _”ведомление—ообщени€ = ((bool) dr["”ведомление—ообщени€"]) ? "1" : "0";
                    _¬рем€ќтметкиѕрочтени€ = dr["¬рем€ќтметкиѕрочтени€"].ToString();
                    _ƒокументыѕодуровней = ((bool) dr["ƒокументыѕодуровней"]) ? "1" : "0";
                    _‘ильтрƒатыјрхивировани€ = dr["‘ильтрƒатыјрхивировани€"].ToString();
                    _‘ильтрƒатыƒокумента = dr["‘ильтрƒатыƒокумента"].ToString();
                    _‘ильтрƒаты—оздани€ = dr["‘ильтрƒаты—оздани€"].ToString();
                    _ѕодтв”далени€ = ((bool) dr["ѕодтв”далени€"]) ? "1" : "0";
                    _ѕодтв√рупповыхќпераций = ((bool) dr["ѕодтв√рупповыхќпераций"]) ? "1" : "0";
                    _ѕоказыватьЌовости = ((bool) dr["ѕоказыватьЌовости"]) ? "1" : "0";
                    _—охранениеƒобавить¬–аботу = ((bool) dr["—охранениеƒобавить¬–аботу"]) ? "1" : "0";
                    _—охранениеќткрыть—охранЄнный = ((bool) dr["—охранениеќткрыть—охранЄнный"]) ? "1" : "0";
                    _—охранениеѕослать—ообщение = ((bool) dr["—охранениеѕослать—ообщение"]) ? "1" : "0";
                    _ѕодпись¬ыполнено—ообщение = Convert.ToBoolean(dr["ѕодпись¬ыполнено—ообщение"]) ? "1" : "0";
                    _‘аксы¬ход€щие“олькоЌе—охранЄнные = ((bool) dr["‘аксы¬ход€щие“олькоЌе—охранЄнные"]) ? "1" : "0";
                    _‘аксыќтправленные“олькоЌе—охранЄнные = ((bool) dr["‘аксыќтправленные“олькоЌе—охранЄнные"])
                                                                ? "1"
                                                                : "0";
                    _ѕереходЌа—ледующийѕриќтправке—ообщени€ = ((bool) dr["ѕереходЌа—ледующийѕриќтправке—ообщени€"])
                                                                  ? "1"
                                                                  : "0";
                    _»скатьЌесколькоƒокументовѕоЎтрихкоду = ((bool) dr["»скатьЌесколькоƒокументовѕоЎтрихкоду"])
                                                                ? "1"
                                                                : "0";
                }
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (dr != null) dr.Close();
                if (cn.State == ConnectionState.Open) cn.Close();
            }
        }

        public void SaveDVParameters()
        {
            var cn = new SqlConnection(ConnectionString);
            SqlCommand cm = cn.CreateCommand();
            cm.CommandText = SQLQueries.q_Ќастройкијрхива_ќбновить;

            cm.Parameters.Add("@ одЋица", _ одЋица);
            cm.Parameters.Add("@ѕор€док√руппировки", _ѕор€док√руппировки);
            cm.Parameters.Add("@ одыƒокументов—в€зующих", _ одыƒокументов—в€зующих);
            cm.Parameters.Add("@”ведомление—ообщени€", _”ведомление—ообщени€);
            cm.Parameters.Add("@¬рем€ќтметкиѕрочтени€", _¬рем€ќтметкиѕрочтени€);
            cm.Parameters.Add("@ƒокументыѕодуровней", _ƒокументыѕодуровней);
            cm.Parameters.Add("@‘ильтрƒатыјрхивировани€", _‘ильтрƒатыјрхивировани€);
            cm.Parameters.Add("@‘ильтрƒатыƒокумента", _‘ильтрƒатыƒокумента);
            cm.Parameters.Add("@‘ильтрƒаты—оздани€", _‘ильтрƒаты—оздани€);
            cm.Parameters.Add("@ѕодтв”далени€", _ѕодтв”далени€);
            cm.Parameters.Add("@ѕодтв√рупповыхќпераций", _ѕодтв√рупповыхќпераций);
            cm.Parameters.Add("@ѕоказыватьЌовости", _ѕоказыватьЌовости);
            cm.Parameters.Add("@—охранениеƒобавить¬–аботу", _—охранениеƒобавить¬–аботу);
            cm.Parameters.Add("@—охранениеќткрыть—охранЄнный", _—охранениеќткрыть—охранЄнный);
            cm.Parameters.Add("@—охранениеѕослать—ообщение", _—охранениеѕослать—ообщение);
            cm.Parameters.Add("@ѕодпись¬ыполнено—ообщение", _ѕодпись¬ыполнено—ообщение);
            cm.Parameters.Add("@‘аксы¬ход€щие“олькоЌе—охранЄнные", _‘аксы¬ход€щие“олькоЌе—охранЄнные);
            cm.Parameters.Add("@‘аксыќтправленные“олькоЌе—охранЄнные", _‘аксыќтправленные“олькоЌе—охранЄнные);
            cm.Parameters.Add("@ѕереходЌа—ледующийѕриќтправке—ообщени€", _ѕереходЌа—ледующийѕриќтправке—ообщени€);
            cm.Parameters.Add("@»скатьЌесколькоƒокументовѕоЎтрихкоду", _»скатьЌесколькоƒокументовѕоЎтрихкоду);

            try
            {
                cn.Open();
                cm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (cn.State == ConnectionState.Open) cn.Close();
            }
        }
    }
}