using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.CashFlowItems
{
    public class CFIModule : DBModule
    {
        public CFIModule()
            : base(Settings.DS_cashflowitem)
        {
        }

        public CFIModule(string connectionString) : base(connectionString)
        {
        }

        public void Find—татьиƒвижени€ƒенежных—редств(DataTable dt, string searchText, int maxRecords)
        {
            Find—татьиƒвижени€ƒенежных—редств(dt, searchText, maxRecords, 0);
        }

        public void Find—татьиƒвижени€ƒенежных—редств(DataTable dt, string searchText, int maxRecords, int root)
        {
            var rr = @"
SELECT TOP " + maxRecords +
                     @" *, [dbo].[fn_Tree_—татьиƒвижени€ƒенежных—редств_FullPath]( од—татьиƒвижени€ƒенежных—редств,0) fullPath FROM —татьиƒвижени€ƒенежных—редств 
WHERE —тать€ƒвижени€ƒенежных—редств like @txt+'%'
ORDER BY —тать€ƒвижени€ƒенежных—редств";

            if (root != 0)
                rr = @"
SELECT TOP " + maxRecords +
                     @" CH.*, [dbo].[fn_Tree_—татьиƒвижени€ƒенежных—редств_FullPath](CH. од—татьиƒвижени€ƒенежных—редств,0) fullPath
FROM —татьиƒвижени€ƒенежных—редств CH
	INNER JOIN —татьиƒвижени€ƒенежных—редств ROOT ON ROOT.L<=CH.L AND ROOT.R >= CH.R
WHERE ROOT. од—татьиƒвижени€ƒенежных—редств = @root AND CH.—тать€ƒвижени€ƒенежных—редств like @txt+'%'
ORDER BY CH.—тать€ƒвижени€ƒенежных—редств";

            var cmd = new SqlCommand(rr);
            cmd.Parameters.Add("@txt", searchText.Trim());
            cmd.Parameters.Add("@root", root);

            Find(cmd, dt);
        }

        public void Find—татьиƒвижени€ƒенежных—редств(string searchText, string searchParams, int[] ids,
            ref int startRecord, ref int maxRecords, DataTable dt)
        {
            Find—татьиƒвижени€ƒенежных—редств(searchText, searchParams, ids, ref startRecord, ref maxRecords, dt, 0);
        }

        public void Find—татьиƒвижени€ƒенежных—редств(string searchText, string searchParams, int[] ids,
            ref int startRecord, ref int maxRecords, DataTable dt, int root)
        {
            searchText = searchText.Trim();

            var sql = @"
SELECT * FROM —татьиƒвижени€ƒенежных—редств
WHERE —тать€ƒвижени€ƒенежных—редств like '{0}%'
ORDER BY —тать€ƒвижени€ƒенежных—редств";

            if (root != 0)
                sql = @"
SELECT TOP " + maxRecords + @" CH.*
FROM —татьиƒвижени€ƒенежных—редств CH
	INNER JOIN —татьиƒвижени€ƒенежных—редств ROOT ON ROOT.L<=CH.L AND ROOT.R >= CH.R
WHERE ROOT. од—татьиƒвижени€ƒенежных—редств = @root AND CH.—тать€ƒвижени€ƒенежных—редств like '{0}%'
ORDER BY CH.—тать€ƒвижени€ƒенежных—редств";

            sql = string.Format(sql, searchText);

            var cm = new SqlCommand(sql);

            Find(cm, ids, ref startRecord, ref maxRecords, dt);
        }

        public void Fill¬идыƒвиженийƒенежных—редствByID(DataTable dt, int id)
        {
            Find("SELECT * FROM ¬идыƒвиженийƒенежных—редств WHERE  од¬идаƒвижени€ƒенежных—редств=" + id, dt);
        }

        public void Fill—татьиƒвижени€ƒенежных—редствЋицаByID(DataTable dt, int id)
        {
            Find(
                "SELECT *, [dbo].[fn_Tree_—татьиƒвижени€ƒенежных—редств_FullPath]( од—татьиƒвижени€ƒенежных—редств,0) fullPath FROM —татьиƒвижени€ƒенежных—редствЋица WHERE  од—татьиƒвижени€ƒенежных—редствЋица=" +
                id, dt);
        }

        public void Fill—татьиƒвижени€ƒенежных—редствByID(DataTable dt, int id)
        {
            Find(
                "SELECT *, [dbo].[fn_Tree_—татьиƒвижени€ƒенежных—редств_FullPath]( од—татьиƒвижени€ƒенежных—редств,0) fullPath FROM —татьиƒвижени€ƒенежных—редств WHERE  од—татьиƒвижени€ƒенежных—редств=" +
                id, dt);
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("cashflowitem_srv", Settings.cash_flow_item_srv);
            parameters.Add("cashflowitem_form", Settings.cash_flow_item_form);
            parameters.Add("cashflowitem_search", Settings.cash_flow_item_search);

            parameters.Add("rusAreaID", "188");
        }
    }
}