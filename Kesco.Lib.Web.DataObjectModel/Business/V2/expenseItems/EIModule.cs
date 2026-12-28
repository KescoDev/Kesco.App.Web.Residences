using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.expenseItems
{
    public class EIModule : DBModule
    {
        public EIModule()
            : base(Settings.DS_cashflowitem)
        {
        }

        public EIModule(string connectionString) : base(connectionString)
        {
        }

        public void FindСтатьиЗатрат(DataTable dt, string searchText, int maxRecords)
        {
            var cmd =
                new SqlCommand("SELECT TOP " + maxRecords +
                               " * FROM СтатьиЗатрат WHERE СтатьяЗатрат like @txt+'%' ORDER BY СтатьяЗатрат");
            cmd.Parameters.Add("@txt", searchText.Trim());
            Find(cmd, dt);
        }

        public void FindСтатьиЗатрат(string searchText, string searchParams, int[] ids, ref int startRecord,
            ref int maxRecords, DataTable dt)
        {
            var cmd = new SqlCommand("SELECT * FROM СтатьиЗатрат WHERE СтатьяЗатрат like @txt ORDER BY СтатьяЗатрат");
            cmd.Parameters.Add("@txt", searchText.Trim());

            Find(cmd, ids, ref startRecord, ref maxRecords, dt);
        }

        public void FillВидыРасходовНУByID(DataTable dt, int id)
        {
            Find("SELECT * FROM ВидыРасходовНУ WHERE КодВидаРасходовНУ=" + id, dt);
        }

        public void FillСтатьиЗатратByID(DataTable dt, int id)
        {
            Find("SELECT * FROM СтатьиЗатрат WHERE КодСтатьиЗатрат=" + id, dt);
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("expenseitem_srv", Settings.expenseitem_srv);
            parameters.Add("expenseitem_form", Settings.expenseitem_form);
            parameters.Add("expenseitem_search", Settings.expenseitem_search);

            parameters.Add("rusAreaID", "188");
        }
    }
}