using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Entities;
using Convert = Kesco.Lib.Web.ConvertExtention.Convert;

namespace Kesco.Lib.Web.Corporate
{

    public enum Employees
    {
        Vladimir = 1
    }

    /// <summary>
    /// Summary description for Employee.
    /// </summary>
    public class Employee : Entity
    {
        private static readonly StringDictionary defaultMapping;

        static Employee()
        {
            defaultMapping = new StringDictionary();
            defaultMapping.Add("КодСотрудника", "id");
            defaultMapping.Add("Сотрудник", "nameFull");
            defaultMapping.Add("Employee", "namelatFull");
            defaultMapping.Add("ФИО", "name");
            defaultMapping.Add("Фамилия", "name1");
            defaultMapping.Add("Имя", "name2");
            defaultMapping.Add("Отчество", "name3");
            defaultMapping.Add("LastName", "LastName");
            defaultMapping.Add("FirstName", "FirstName");
            defaultMapping.Add("MiddleName", "MiddleName");
            defaultMapping.Add("FIO", "FIOLat");
            defaultMapping.Add("Дополнение", "additionR");
            defaultMapping.Add("Addition", "additionL");
            defaultMapping.Add("КодОбщегоСотрудника", "commonEmpl");
            defaultMapping.Add("КодЛица", "person");
            defaultMapping.Add("КодЛицаЗаказчика", "employer");
            defaultMapping.Add("Состояние", "status");
            defaultMapping.Add("GUID", "GUID");
            defaultMapping.Add("Login", "login");
            defaultMapping.Add("LoginFull", "loginFull");
            defaultMapping.Add("AccountDisabled", "AccountDisabled");
            defaultMapping.Add("DisplayName", "DisplayName");
            defaultMapping.Add("Email", "Email");
            defaultMapping.Add("ЛичнаяПапка", "folder");
            defaultMapping.Add("Язык", "lang");
            defaultMapping.Add("Пол", "sex");
            defaultMapping.Add("ДатаРождения", "birthDate");
            defaultMapping.Add("ПенсСвидетельство", "pfrNum");
            defaultMapping.Add("Изменил", "editor");
            defaultMapping.Add("Изменено", "edited");
        }

        public Employee(string id) : base(id, "Employee", Env.DBM_Corporate)
        {
            ContextLiver = true;
        }

        public static StringDictionary DefaultMapping
        {
            get { return defaultMapping; }
        }

        public string UserName(bool isRusLocal)
        {
            string n = _NameFull + (_AdditionR.Length > 0 ? " (" + _AdditionR + ")" : "");
            if (!isRusLocal) n = _NameLatFull + (_AdditionL.Length > 0 ? " (" + _AdditionL + ")" : "");
            return n;
        }

        public string _Name
        {
            get { return GetProp("name"); }
        }

        public string _NameLat
        {
            get { return GetProp("FIOLat"); }
        }

        public string _NameFull
        {
            get { return GetProp("nameFull"); }
        }

        public string _NameLatFull
        {
            get { return GetProp("namelatFull"); }
        }

        public string _EMail
        {
            get { return GetProp("email"); }
        }

        public string _LastName
        {
            get { return GetProp("LastName"); }
        }

        public string _FirstName
        {
            get { return GetProp("FirstName"); }
        }

        public string _MiddleName
        {
            get { return GetProp("MiddleName"); }
        }

        public string _LastNameRus
        {
            get { return GetProp("name1"); }
        }

        public string _FirstNameRus
        {
            get { return GetProp("name2"); }
        }

        public string _MiddleNameRus
        {
            get { return GetProp("name3"); }
        }

        public string _GUID
        {
            get { return GetProp("GUID"); }
        }

        public string _Folder
        {
            get { return GetProp("folder"); }
        }

        public string _AccountDisabled
        {
            get { return GetProp("AccountDisabled"); }
        }

        public string _AdditionR
        {
            get { return GetProp("additionR"); }
        }

        public string _AdditionL
        {
            get { return GetProp("additionL"); }
        }

     
        public string _Sex
        {
            get { return GetProp("sex"); }
            set { SetProp("sex", value); }
        }

        public string _Login
        {
            get { return GetProp("login"); }
            set { SetProp("login", value); }
        }

        public string _LoginFull
        {
            get { return GetProp("loginFull"); }
            set { SetProp("loginFull", value); }
        }

        
        public string _BirthDate
        {
            get { return GetProp("birthDate"); }
            set { SetProp("birthDate", value); }
        }

        public string _PfrNum
        {
            get { return GetProp("pfrNum"); }
            set { SetProp("pfrNum", value); }
        }

        public string _Person
        {
            get { return GetProp("person"); }
            set { SetProp("person", value); }
        }

        public string _CommonEmployee
        {
            get { return GetProp("commonEmpl"); }
            set { SetProp("commonEmpl", value); }
        }
        

        public string _Status
        {
            get { return GetProp("status"); }
            set { SetProp("status", value); }
        }

        public string _Employer
        {
            get { return GetProp("employer"); }
            set { SetProp("employer", value); }
        }

        public string _Language
        {
            get { return GetProp("lang"); }
        }

        public string _DisplayName
        {
            get { return GetProp("DisplayName"); }
        }

      

        public string _Editor
        {
            get { return GetProp("editor"); }
        }

        public string _Edited
        {
            get { return GetProp("edited"); }
        }

        public string _Roles
        {
            get
            {
                if (!props.ContainsKey("roles")) LoadRoles();
                return props["roles"];
            }
        }

        public string _Photos
        {
            get
            {
                if (!props.ContainsKey("photos")) LoadPhotos();
                return props["photos"];
            }
        }

        public string _WorkPlaces
        {
            get
            {
                if (!props.ContainsKey("wplaces")) LoadWorkPlaces();
                return props["wplaces"];
            }
        }

        public string _WorkPlacesComputered
        {
            get
            {
                if (!props.ContainsKey("wcompplaces")) LoadComputeredWorkPlaces();
                return props["wcompplaces"];
            }
        }

        public bool Male
        {
            get { return !Female; }
            set { Female = !value; }
        }

        public bool Female
        {
            get { return _Sex.ToUpper().Equals("Ж"); }
            set { _Sex = value ? "Ж" : "М"; }
        }

        public bool IsCurrent
        {
            get
            {
                var p = new ContextParams();
                return _ID.Equals(p._CurrentEmployee);
            }
        }

        public bool IsCommonEmployee
        {
            get
            {
                bool ret = false;
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Сотрудники WHERE КодОбщегоСотрудника = @КодСотрудника OR (КодСотрудника=@КодСотрудника AND КодЛица IS NULL AND Состояние=0)", Kesco.Lib.Web.Config.Settings.DS_user);

                da.SelectCommand.Parameters.AddWithValue("@КодСотрудника", ID);

                try
                {
                    da.Fill(dt);
                    if (dt.Rows.Count > 0) ret = true;

                }
                catch (Exception ex)
                {
                    Logger.WriteEx( new Kesco.Lib.Log.DetailedException("Ошибка проверки общего сотрудника", ex, da.SelectCommand));
                }

                return ret;
            }
        }

        public override void Load()
        {
            var dt = new DataTable();
            Env.DBM_Corporate.Поиск_Сотрудники_КодСотрудника(int.Parse(_ID), dt);
            if (dt.Rows.Count == 1) Populate(dt.Rows[0], DefaultMapping);
            else props["unavailable"] = "1";
        }


        public void LoadRoles()
        {
            var dt = new DataTable();

            Env.DBM_Corporate.Поиск_РолиСотрудников_КодСотрудника(int.Parse(_ID), dt);
            var col = new StringCollection();
            foreach (DataRow row in dt.Rows)
                col.Add(row["КодРоли"] + ":" + (int) row["КодЛица"]);
            props["roles"] = Convert.Collection2Str(col);
        }

        public void LoadPhotos()
        {
            var dt = new DataTable();

            Env.DBM_Corporate.Поиск_ФотографииСотрудников_КодСотрудника(int.Parse(_ID), dt);
            var col = new StringCollection();
            foreach (DataRow row in dt.Rows)
                col.Add(row["КодФотографииСотрудника"].ToString());
            props["photos"] = Convert.Collection2Str(col);
        }

        public void LoadWorkPlaces()
        {
            var dt = new DataTable();

            Env.DBM_Corporate.Поиск_РабочиеМеста_КодСотрудника(int.Parse(_ID), dt);
            var col = new StringCollection();
            foreach (DataRow row in dt.Rows)
                col.Add(row["КодРасположения"].ToString());
            props["wplaces"] = Convert.Collection2Str(col);
        }

        public void LoadComputeredWorkPlaces()
        {
            var dt = new DataTable();

            Env.DBM_Corporate.Поиск_КомпьютерезированныеРабочиеМеста_КодСотрудника(int.Parse(_ID), dt);
            var col = new StringCollection();
            foreach (DataRow row in dt.Rows)
                col.Add(row["КодРасположения"].ToString());
            props["wcompplaces"] = Convert.Collection2Str(col);
        }

        public bool CheckRole(string role, string org)
        {
            return CheckRole(_Roles, role, org);
        }

        public static bool CheckRole(string roles, string role, string org)
        {
            var r = new Regex(org.Length == 0
                                  ? string.Format("(^|,){0}:\\d+(,|$)", role)
                                  : string.Format("(^|,){0}:(0|{1})(,|$)", role, org)
                );

            return r.IsMatch(roles);
        }


        public Employee Supervisor
        {
            get
            {
                var dt = new DataTable();
                Env.DBM_Corporate.Поиск_Сотрудники_РуководительСотрудника(ID, dt);
                if (dt.Rows.Count != 1) return null;
                if (dt.Rows[0][0].Equals(DBNull.Value)) return null;
                var superId = dt.Rows[0][0].ToString();
                return new Employee(superId);

            }
        }
    }
}