using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.ConvertExtention;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.Corporate
{
    public class ContextParams : Entity
    {
        public ContextParams() : base("", "ContextParams", Env.DBM_Corporate)
        {
        }

        public string _CurrentEmployee
        {
            get
            {
                if (!props.ContainsKey("currentEmployee")) LoadCurrentEmployee();
                return props["currentEmployee"];
            }
        }

        public string _CurrentEmployees
        {
            get
            {
                if (!props.ContainsKey("currentEmployees")) LoadCurrentEmployees();
                return props["currentEmployees"];
            }
        }

        public string _Roles
        {
            get
            {
                if (!props.ContainsKey("roles")) LoadRoles();
                return props["roles"];
            }
        }


        public bool IsRusLocal
        {
            get
            {
                var p = new ContextParams();

                if (p._CurrentEmployee.Length > 0 && !p.CurrentEmployee.Unavailable)
                {
                    if (p.CurrentEmployee._Language.Equals("ru"))
                        return true;
                    else
                        return false;
                }

                return true;
            }
        }

        public Employee CurrentEmployee
        {
            get { return _CurrentEmployee.Length == 0 ? null : new Employee(_CurrentEmployee); }
        }

        public Employee[] CurrentEmployees
        {
            get
            {
                StringCollection col = Convert.Str2Collection(_CurrentEmployees);
                var arr = new Employee[col.Count];
                for (int i = 0; i < arr.Length; i++) arr[i] = new Employee(col[i]);
                return arr;
            }
        }


        public void LoadCurrentEmployee()
        {
            if (Env.DBM_Corporate == null)
            {
                props["currentEmployee"] = "";
                return;
            }
            var dt = new DataTable();
            Env.DBM_Corporate.Поиск_Сотрудники_LoginFull(dt);

            if (dt.Rows.Count == 1)
            {
                var empl = new Employee(props["currentEmployee"] = dt.Rows[0]["КодСотрудника"].ToString());
                empl.Populate(dt.Rows[0], Employee.DefaultMapping);
            }
            else
                props["currentEmployee"] = "";
        }

        public void LoadCurrentEmployees()
        {
            var dt = new DataTable();
            Env.DBM_Corporate.Поиск_Сотрудники_Текущие(dt);

            var col = new StringCollection();
            foreach (DataRow row in dt.Rows) col.Add(row[0].ToString());

            props["currentEmployees"] = Convert.Collection2Str(col);
        }


        public void LoadRoles()
        {
            var dt = new DataTable();
            Env.DBM_Corporate.Поиск_Роли_Текущие(dt);

            var col = new StringCollection();
            foreach (DataRow row in dt.Rows)
                col.Add(row[0] + ":" + (int) row[1]);
            props["roles"] = Convert.Collection2Str(col);
        }


        public bool CheckRole(string role, string org)
        {
            return Employee.CheckRole(_Roles, role, org);
        }
    }
}