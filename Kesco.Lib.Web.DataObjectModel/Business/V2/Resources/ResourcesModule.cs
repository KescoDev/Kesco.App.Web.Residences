using System;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
    public class ResourcesModule : DBModule
    {
        public ResourcesModule()
            : this(Settings.DS_resource)
        {
        }

        public ResourcesModule(string connectionString) : base(connectionString)
        {
        }

        public Resource Tovar
        {
            get { return new Resource("2"); }
        }

        public Resource Usluga
        {
            get { return new Resource("3"); }
        }

        public Resource Money
        {
            get { return new Resource("1"); }
        }

        public decimal ConvertCurrencyToRUR(decimal summa, int currencyID, DateTime dt)
        {
            var query =
                "SELECT TOP 1 * FROM  урсы¬алют WHERE  од¬алюты=@currencyID AND ƒата урса<=@dt ORDER BY ƒата урса DESC";

            var tbl = new DataTable();
            var cmd = new SqlCommand(query);
            cmd.Parameters.Add("@currencyID", currencyID);
            cmd.Parameters.Add("@dt", dt);
            Find(cmd, tbl);
            if (tbl.Rows.Count != 1)
                throw new Exception("Ќевозможно определить курс валюты (" + currencyID + ") на " +
                                    dt.ToString("dd.MM.yyyy"));

            var rate = (decimal) tbl.Rows[0][" урс"]/new decimal((int) tbl.Rows[0]["≈диниц"]);
            return summa*rate;
        }

        public DataTable GetUnitList()
        {
            var dt = new DataTable();
            var cmd = new SqlCommand(@"
SELECT ≈диницы»змерени€. од≈диницы»змерени€ AS ID, √руппы≈диниц»змерени€.√руппа≈диниц»змерени€ AS GroupName,
	≈диницы»змерени€.ќписание AS Name, ≈диницы»змерени€.≈диница–ус AS SymbolRus, ≈диницы»змерени€.≈диницаЋат AS SymbolLat,
	≈диницы»змерени€. оэффициент AS Coef, ≈диницы»змерени€. одќ ≈» AS OKEI
FROM ≈диницы»змерени€
	INNER JOIN √руппы≈диниц»змерени€ ON ≈диницы»змерени€. од√руппы≈диниц = √руппы≈диниц»змерени€. од√руппы≈диниц
ORDER BY ≈диницы»змерени€. од√руппы≈диниц, ≈диницы»змерени€.ќписание ");
            Find(cmd, dt);

            return dt;
        }

        public DataTable GetCurrencyList()
        {
            var dt = new DataTable();
            var cmd = new SqlCommand(@"
SELECT dbo.–есурсы. од–есурса AS ID, dbo.–есурсы.–есурс–ус AS Name, dbo.≈диницы»змерени€.≈диница–ус AS Symbol,
	dbo.¬алюты. од лассификатора÷ифр AS OKV_ID_Digital, dbo.¬алюты. од лассификатораЅукв AS OKV_ID_Literal
FROM dbo.¬алюты
	INNER JOIN dbo.–есурсы ON dbo.¬алюты. од¬алюты = dbo.–есурсы. од–есурса
	INNER JOIN dbo.≈диницы»змерени€ ON dbo.–есурсы. од≈диницы»змерени€ = dbo.≈диницы»змерени€. од≈диницы»змерени€
ORDER BY dbo.–есурсы.L ");
            Find(cmd, dt);

            return dt;
        }

        public void RecalcRL()
        {
            var lst = new RecalcRLReaderListener(this);

            ExecuteScalar("ALTER TABLE –есурсы DISABLE TRIGGER ALL");
            ExecuteReader("SELECT * FROM –есурсы WHERE Parent IS NULL ORDER BY L, –есурс–ус", lst);
            ExecuteScalar("ALTER TABLE –есурсы ENABLE TRIGGER ALL");
        }

        public void Set–есурсыParent(Resource rc, Resource parent)
        {
            rc.SetParent(parent);
        }

        public void Set–есурсыBrother(Resource rc, Resource brother)
        {
            rc.SetBrother(brother);
        }

        public void ѕроверка¬озможностиЁкспорта–есурса¬1S(int resourceID, int buhID)
        {
            var cm = new SqlCommand("sp_ѕроверка¬озможностиЁкспорта–есурса¬1S");
            cm.CommandType = CommandType.StoredProcedure;
            cm.Parameters.Add("@ од–есурса", resourceID);
            cm.Parameters.Add("@ одЅухгалтерии", buhID);
            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();
                cm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                cm.Connection.Close();
            }
        }

        public void ѕроверка¬озможностиЁкспорта¬идаѕодакцизного“овара¬1S(int aktsizGroupID, int buhID)
        {
            var cm = new SqlCommand("sp_ѕроверка¬озможностиЁкспорта¬идаѕодакцизного“овара¬1S");
            cm.CommandType = CommandType.StoredProcedure;
            cm.Parameters.Add("@ од¬идаѕодакцизного“овара", aktsizGroupID);
            cm.Parameters.Add("@ одЅухгалтерии", buhID);
            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();
                cm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cm.Connection.Close();
            }
        }

        public void ѕроверка¬озможностиЁкспорта≈диницы»змерени€¬1S(int unitID, int buhID)
        {
            var cm = new SqlCommand("sp_ѕроверка¬озможностиЁкспорта≈диницы»змерени€¬1S");
            cm.CommandType = CommandType.StoredProcedure;
            cm.Parameters.Add("@ од≈диницы»змерени€", unitID);
            cm.Parameters.Add("@ одЅухгалтерии", buhID);
            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();
                cm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cm.Connection.Close();
            }
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("resource_srv", Settings.resource_srv);
            parameters.Add("resource_form", Settings.resource_form);
            parameters.Add("resource_search", Settings.resource_search);
            parameters.Add("moneyID", "1");
            parameters.Add("rusCurrency", "183");
            parameters.Add("tovarID", "2");
            parameters.Add("uslugaID", "3");
        }

        private class RecalcRLReaderListener : ReaderListener
        {
            private readonly DBModule m;
            private int n;
            private string sql;

            public RecalcRLReaderListener(DBModule m)
            {
                this.m = m;
                n = 0;
            }

            public override void Process(IDataReader r)
            {
                var l = ++n;

                sql = "SELECT * FROM –есурсы WHERE Parent=" + r[" од–есурса"] + " ORDER BY L, –есурс–ус";
                m.ExecuteReader(sql, this);

                sql = "UPDATE –есурсы SET L=" + l + ",R=" + (++n) + " Where  од–есурса=" + r[" од–есурса"];
                m.ExecuteScalar(sql);
            }
        }
    }
}