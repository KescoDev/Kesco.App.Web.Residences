using System.Data;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons.Processings;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
    public class ProcessingsModule : DBModule
    {
        public ProcessingsModule()
            : this(Settings.DS_person)
        {
        }

        public ProcessingsModule(string connectionString) : base(connectionString)
        {
        }

        public void FindПроцессинги(DsoProcessing filter, int[] ids, ref int startRecord, ref int maxRecords,
            DataTable dt)
        {
            Find(filter.GetSqlCommand(), ids, ref startRecord, ref maxRecords, dt);
        }

        public void FillПроцессингиByID(DataTable dt, int id)
        {
            Find("SELECT * FROM Процессинги WHERE КодПроцессинга=" + id, dt);
        }

        public void FillПроцессингиByIDNoType(DataTable dt, int id)
        {
            Find("SELECT * FROM Процессинги WHERE КодПроцессинга=" + id, dt);
        }

        public void FillПроцессингиByКодДокумента(DataTable dt, int id)
        {
            Find("SELECT * FROM Процессинги WHERE КодДокумента=" + id, dt);
        }

        public void FillПроцессингиByКодОтгрузки(DataTable dt, int id)
        {
            Find("SELECT * FROM Процессинги WHERE КодОтгрузки=" + id, dt);
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("processing_search", Settings.processing_search);
            parameters.Add("processing_form", Settings.processing_form);
            parameters.Add("processing_srv", Settings.processing_srv);

            parameters.Add("person_search", Settings.person_search);
            parameters.Add("person_form", Settings.person_form);
            parameters.Add("person_srv", Settings.person_srv);

            parameters.Add("store_search", Settings.store_search);
            parameters.Add("store_form", Settings.store_form);
            parameters.Add("store_srv", Settings.store_srv);

            parameters.Add("rusAreaID", "188");
        }
    }
}