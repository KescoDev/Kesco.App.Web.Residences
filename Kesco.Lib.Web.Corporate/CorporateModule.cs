using System;
using System.Configuration;
using System.Data;
using System.Security.Principal;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;
using Convert = Kesco.Lib.Web.ConvertExtention.Convert;

namespace Kesco.Lib.Web.Corporate
{
    public class CorporateModule : DBModule
    {
        public CorporateModule()
            : base(Settings.DS_user)
        {
        }


        public CorporateModule(string connectionString) : base(connectionString)
        {
        }

        public void Поиск_Сотрудники_КодСотрудника(int id, DataTable dt)
        {
            Find(string.Format(SQLQueries.q_Сотрудники_КодСотрудника, id), dt);
        }

        public void Поиск_Сотрудники_РуководительСотрудника(int id, DataTable dt)
        {
            Find(string.Format(SQLQueries.q_Сотрудники_РуководительСотрудника, id), dt);
        }

        public void Поиск_РолиСотрудников_КодСотрудника(int id, DataTable dt)
        {
            Find(string.Format(SQLQueries.q_РолиСотрудников_КодСотрудника, id), dt);
        }

        public void Поиск_ФотографииСотрудников_КодСотрудника(int id, DataTable dt)
        {
            Find(string.Format(SQLQueries.q_ФотографииСотрудников_КодСотрудника, id), dt);
        }

        public void Поиск_РабочиеМеста_КодСотрудника(int id, DataTable dt)
        {
            Find(string.Format(SQLQueries.q_РабочиеМеста_КодСотрудника, id), dt);
        }

        public void Поиск_КомпьютерезированныеРабочиеМеста_КодСотрудника(int id, DataTable dt)
        {
            Find(string.Format(SQLQueries.q_КомпьютерезированныеРабочиеМеста_КодСотрудника, id), dt);
        }

        public void Поиск_Сотрудники_LoginFull(DataTable dt)
        {
            Find(string.Format(SQLQueries.q_Сотрудники_LoginFull, WindowsIdentity.GetCurrent().Name), dt);
        }

        public void Поиск_Сотрудники_Текущие(DataTable dt)
        {
            Find(SQLQueries.fn_ТекущийСотрудник, dt);
        }

        public void Поиск_Роли_Текущие(DataTable dt)
        {
            Find(SQLQueries.fn_ТекущиеРоли, dt);
        }

        public int Получить_КоличествоРабочихДней(DateTime from, DateTime to)
        {
            var dt = new DataTable("WD");
            Find(string.Format(SQLQueries.fn_РабочиеДни, from.ToString("yyyyMMdd"), to.ToString("yyyyMMdd")), dt);
            if (dt.Rows.Count == 0) return 0;
            return int.Parse(dt.Rows[0][0].ToString());
        }
    }
}