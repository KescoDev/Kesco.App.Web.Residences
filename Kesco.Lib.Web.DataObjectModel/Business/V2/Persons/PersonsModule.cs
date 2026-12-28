using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Xml;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
    public class PersonsModule : DBModule
    {
        public PersonsModule()
            : base(Settings.DS_person)
        {
        }

        public PersonsModule(string connectionString) : base(connectionString)
        {
        }

        public void FillЋица— арточкамиByID(DataTable dt, int id, DateTime actualDate)
        {
            var cmd = new SqlCommand(@"
SELECT
	vwЋица.*,
	vw арточки‘изЋиц.*,
	vw арточкиёрЋиц.*
FROM vwЋица (nolock)
LEFT OUTER JOIN vw арточки‘изЋиц (nolock) ON vwЋица. одЋица = vw арточки‘изЋиц. одЋицаs
	AND vw арточки‘изЋиц.ќт<=@dt AND vw арточки‘изЋиц.ƒо>@dt
LEFT OUTER JOIN vw арточкиёрЋиц (nolock) ON vwЋица. одЋица = vw арточкиёрЋиц. одЋица
	AND vw арточкиёрЋиц.ќт<=@dt AND vw арточкиёрЋиц.ƒо>@dt
WHERE vwЋица. одЋица=@id ");
            cmd.Parameters.Add("@id", id);
            cmd.Parameters.Add("@dt", actualDate);

            Find(cmd, dt);
        }

        public void FillЋицаByID(DataTable dt, int id)
        {
            Find("SELECT * FROM vwЋица (nolock) WHERE  одЋица=" + id, dt);
        }

        public void Fill—кладыByID(DataTable dt, int id)
        {
            Find("SELECT * FROM vw—клады (nolock) WHERE  од—клада=" + id, dt);
        }

        public void Fill“ипы—кладовByID(DataTable dt, int id)
        {
            Find("SELECT * FROM “ипы—кладов WHERE  од“ипа—клада=" + id, dt);
        }

        public void FillЅизнесѕроектыByID(DataTable dt, int id)
        {
            Find("SELECT * FROM vwЅизнесѕроекты WHERE  одЅизнесѕроекта=" + id, dt);
        }

        public void Fill арточкиёрЋицByID(DataTable dt, int id)
        {
            Find("SELECT * FROM vw арточкиёрЋиц WHERE  од арточкиёрЋица=" + id, dt);
        }

        public void Fill арточкиёрЋицByPersonID(DataTable dt, int id)
        {
            Find("SELECT * FROM vw арточкиёрЋиц WHERE  одЋица=" + id + " ORDER BY ќт", dt);
        }

        public int GetID арточкиёрЋицByPersonID(int id, DateTime dt)
        {
            object obj;
            var cm =
                new SqlCommand("SELECT  од арточкиёрЋица FROM vw арточкиёрЋиц WHERE  одЋица=@ID AND ќт<=@dt AND ƒо>@dt");
            cm.Parameters.Add("@ID", id);
            cm.Parameters.Add("@dt", dt);
            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();
                obj = cm.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                cm.Connection.Close();
            }
            return (obj != null && obj is int) ? (int) obj : 0;
        }

        public void Fill арточки‘изЋицByID(DataTable dt, int id)
        {
            Find("SELECT * FROM vw арточки‘изЋиц WHERE  од арточки‘изЋица=" + id, dt);
        }

        public void Fill арточки‘изЋицByPersonID(DataTable dt, int id)
        {
            Find("SELECT * FROM vw арточки‘изЋиц WHERE  одЋица=" + id + " ORDER BY ќт", dt);
        }

        public int GetID арточки‘изЋицByPersonID(int id, DateTime dt)
        {
            object obj;
            var cm =
                new SqlCommand(
                    "SELECT  од арточки‘изЋица FROM vw арточки‘изЋиц WHERE  одЋица=@ID AND ќт<=@dt AND ƒо>@dt");
            cm.Parameters.Add("@ID", id);
            cm.Parameters.Add("@dt", dt);
            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();
                obj = cm.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                cm.Connection.Close();
            }
            return (obj != null && obj is int) ? (int) obj : 0;
        }

        public void FindЋица_¬сеЅанкиЋица(int personID, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            var cm = new SqlCommand();
            cm.CommandText =
                "SELECT * FROM vwЋица (nolock) WHERE “ипЋица=1 AND EXISTS (SELECT * FROM vw—клады (nolock) WHERE “ип—клада IN (1,2) AND  од’ранител€=vwЋица. одЋица AND  од–аспор€дител€=" +
                personID + ") ORDER BY  личка";

            Find(cm, ids, ref startRecord, ref maxRecords, dt);
        }

        public void FindЋица(string searchText, string searchParams, int[] ids, ref int startRecord, ref int maxRecords,
            DataTable dt)
        {
            var header = "";
            var footer = "";

            var sql = "";
            var sqlWhere = "";
            var sqlWhereOrig = "";

            var personLink = "";
            var personLinkType = "";

            var idlimit = "";
            var idrecommended = "";

            searchText = searchText.Trim();

            if (Regex.IsMatch(searchText, "^[0-9]{1,}$", RegexOptions.IgnoreCase))
            {
                sqlWhere += " (Ћица.»нн LIKE '" + searchText + "%'";
                if (searchText.Length <= 9) sqlWhere += " OR Ћица. одЋица=" + searchText;
                sqlWhere += ") ";
            }
            else
            {
                sql = @"
SET @searchText = »нвентаризаци€.dbo.fn_ReplaceKeySymbols(»нвентаризаци€.dbo.fn_SplitWords(»нвентаризаци€.dbo.fn_ReplaceRusLat(@searchText)))
SET @searchText = RTRIM(LTRIM(@searchText))
WHILE CHARINDEX('  ',@searchText) > 0 SET @searchText = REPLACE(@searchText,'  ',' ')
SET @searchText=REPLACE(' ' + @searchText,' ','% ') + '%'
";
                sqlWhere += " (' ' +  личкаRL) LIKE @searchText";
            }

            if (searchParams != "")
            {
                var p = searchParams.Split('&');
                string[] v;
                for (var j = 0; j < p.Length; j++)
                {
                    v = p[j].Split('=');
                    switch (v[0].ToLower())
                    {
                        case "persontype":
                            if (v[1] != "")
                            {
                                if (v[1] != "2") v[1] = "1";
                                sqlWhere += " AND Ћица.“ипЋица=" + v[1];
                            }
                            break;
                        case "personcheck":
                            if (v[1] != "")
                            {
                                if (v[1] != "1") v[1] = "0";
                                sqlWhere += " AND Ћица.ѕроверено=" + v[1];
                            }
                            break;
                        case "personallbproject":
                            if (v[1] != "")
                            {
                                if (v[1] == "1")
                                    sqlWhere += " AND Ћица. одЅизнесѕроекта IS NOT NULL";
                            }
                            break;
                        case "personexcept":
                            if (v[1] != "") sqlWhere += " AND Ћица. одЋица <>" + v[1];
                            break;

                        case "personarea":
                            if (v[1] != "") sqlWhere += " AND ISNULL(Ћица. од“ерритории,0)=" + v[1];
                            break;
                        case "persontunion":
                            if (v[1] != "0")
                                sqlWhere +=
                                    " AND EXISTS(SELECT * FROM —правочники.dbo.“аможенный—оюз WHERE  од“ерритории=Ћица. од“ерритории)";
                            break;
                        case "personlink":
                            if (v[1] != "") personLink = v[1];
                            break;
                        case "personlinktype":
                            if (v[1] != "") personLinkType = v[1];
                            break;

                        case "idlimit":
                            if (v[1] != "") idlimit = v[1];
                            break;
                        case "idrecommended":
                            if (v[1] != "") idrecommended = v[1];
                            break;
                        case "header":
                            if (v[1] != "") header = v[1];
                            break;
                        case "footer":
                            if (v[1] != "") footer = v[1];
                            break;
                    }
                }
            }

            if (personLink != "")
                sqlWhere += " AND + Ћица. одЋица IN(" + GetSQL_PersonLink(personLink, personLinkType) + ")";

            idlimit = (!Regex.IsMatch(idlimit, "^[0-9,]{1,}$", RegexOptions.IgnoreCase)) ? "" : idlimit;
            idrecommended = (!Regex.IsMatch(idrecommended, "^[0-9,]{1,}$", RegexOptions.IgnoreCase))
                ? ""
                : idrecommended;

            sqlWhereOrig = sqlWhere;

            if (idlimit != "")
            {
                sqlWhere += " AND + Ћица. одЋица IN(" + idlimit + ")";
                footer = "";
            }
            else if (idrecommended != "") sqlWhere += " AND + Ћица. одЋица IN(" + idrecommended + ")";

            sql += @"
SELECT * FROM —правочники.dbo.vwЋица Ћица (nolock)
WHERE " + sqlWhere + @"
ORDER BY Ћица. личка
";

            if (idrecommended != "")
                sql += @"
SELECT * FROM —правочники.dbo.vwЋица Ћица (nolock)
WHERE " + sqlWhereOrig + @"
ORDER BY Ћица. личка
";

            var cm = new SqlCommand();
            cm.CommandText = sql;
            cm.Parameters.Add("@searchText", searchText);

            Find(cm, ids, ref startRecord, ref maxRecords, dt);
        }

        public void FindЋицоByINN(string INN, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            var cm = new SqlCommand("SELECT * FROM vwЋица (nolock) WHERE »ЌЌ like '%'+@INN +'%'");
            cm.Parameters.Add("@INN", INN);

            Find(cm, ids, ref startRecord, ref maxRecords, dt);
        }

        public void FindЋицаByBIK(string BIK, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            var cm = new SqlCommand("SELECT * FROM vwЋица (nolock) WHERE Ѕ»  like '%'+@BIK +'%'");
            cm.Parameters.Add("@BIK", BIK);

            Find(cm, ids, ref startRecord, ref maxRecords, dt);
        }

        public void FindЋицаBySWIFT(string swift, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            var cm = new SqlCommand("SELECT * FROM vwЋица (nolock) WHERE SWIFT like '%'+@swift +'%'");
            cm.Parameters.Add("@swift", swift);

            Find(cm, ids, ref startRecord, ref maxRecords, dt);
        }

        public void FindЋицаByKS(string KS, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            var cm = new SqlCommand("SELECT * FROM vwЋица (nolock) WHERE  ор—чет like '%'+@KS +'%'");
            cm.Parameters.Add("@KS", KS);

            Find(cm, ids, ref startRecord, ref maxRecords, dt);
        }

        public void FindЋица(object filter, int[] ids, ref int startRecord, ref int maxRecords)
        {
            FindЋица(filter, ids, ref startRecord, ref maxRecords, null);
        }

        public void FindЋица(object filter, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            var cm = new SqlCommand("SELECT * FROM vwЋица");

            Find(cm, ids, ref startRecord, ref maxRecords, dt);
        }

        public void Find—клады(string searchText, string searchParams, int[] ids, ref int startRecord,
            ref int maxRecords, DataTable dt)
        {
            var filter = new DsoSklad();

            filter.SearchText.Text = searchText;
            filter.SearchText.Enabled = (searchText.Length > 0);

            if (searchParams != null)
                foreach (var V in searchParams.Split('&'))
                {
                    var v = V.Split('=');
                    if (v.Length == 2 && Regex.IsMatch(v[1], "^\\d+$"))
                        switch (v[0].ToLower())
                        {
                            case "storekeeper":
                                filter.Hranitel.Set(int.Parse(v[1]));
                                break;
                            case "storemanager":
                                filter.Rasporyaditel.Set(int.Parse(v[1]));
                                break;
                            case "storeresource":
                                filter.Resource.Set(int.Parse(v[1]));
                                break;
                            case "storetype":
                                filter.Type.Set(int.Parse(v[1]));
                                break;
                            //case "storeexcept": filter.Exclusion.Ref.Set(int.Parse(v[1]); break;
                        }
                }
            filter.Hranitel.Enabled = filter.Hranitel.Count > 0;
            filter.Rasporyaditel.Enabled = filter.Rasporyaditel.Count > 0;
            filter.Resource.Enabled = filter.Resource.Count > 0;
            filter.Type.Enabled = filter.Type.Count > 0;
            Find—клады(filter, ids, ref startRecord, ref maxRecords, dt);
        }

        public void Find—клады(DsoSklad filter, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            Find(filter.GetSqlCommand(), ids, ref startRecord, ref maxRecords, dt);
        }

        public XmlDocument Findћеста’ранени€(string searchText, string searchParams, ref int index, ref int count)
        {
            var sql = @"
SET @searchText = RTRIM(LTRIM(»нвентаризаци€.dbo.fn_ReplaceKeySymbols(»нвентаризаци€.dbo.fn_SplitWords(@searchText))))
WHILE CHARINDEX('  ',@searchText) > 0 SET @searchText = REPLACE(@searchText,'  ',' ')
SET @searchText='%' + REPLACE(@searchText,' ','% ') + '%'
SELECT * FROM —правочники.dbo.ћеста’ранени€ WHERE ћесто’ранени€ LIKE @searchText ORDER BY ћесто’ранени€ ";

            var doc = new XmlDocument();
            XmlElement el;

            doc.AppendChild(doc.CreateElement("SearchResult"));
            doc.DocumentElement.SetAttribute("count", count.ToString());
            doc.DocumentElement.SetAttribute("searchText", searchText);
            doc.DocumentElement.SetAttribute("searchParams", searchParams);

            doc.DocumentElement.SetAttribute("showColumnNames", "false");
            doc.DocumentElement.SetAttribute("showAdvancedSearchRow", "false");

            doc.DocumentElement.AppendChild(el = doc.CreateElement("Column"));
            el.SetAttribute("name", "Name"); //им€ атрибута эл-та Row
            el.SetAttribute("caption", "ћеста’ранени€");

            var cmd = new SqlCommand(sql);
            cmd.Parameters.Add("@searchText", searchText);
            var r = GetReader(cmd);
            if (!r.HasRows)
            {
                if (r != null) r.Close();
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@searchText", "");
                r = GetReader(cmd);
            }

            int i = 0, n = 0;
            while (r.Read())
            {
                if (index <= i && n < count)
                {
                    doc.DocumentElement.AppendChild(el = doc.CreateElement("Row"));
                    el.SetAttribute("ID", r[" одћеста’ранени€"].ToString());
                    el.SetAttribute("Name", r["ћесто’ранени€"].ToString());
                    n++;
                }
                i++;
            }

            if (r != null) r.Close();

            return doc;
        }

        private string GetSQL_PersonLink(string link, string type)
        {
            var ret = "";

            switch (type)
            {
                case "1":
                case "4":
                case "64":
                case "128":
                    ret = "SELECT  одЋицаѕотомка FROM —правочники.dbo.vw—в€зиЋиц WHERE  одЋица–одител€=" + link +
                          " AND  од“ипа—в€зиЋиц =" + type;
                    break;
                case "2":
                case "8":
                case "16":
                case "32":
                    ret = "SELECT  одЋица–одител€ FROM —правочники.dbo.vw—в€зиЋиц WHERE  одЋицаѕотомка=" + link +
                          " AND  од“ипа—в€зиЋиц =" + type;
                    break;
                default:
                    ret = @"
						SELECT  одЋицаѕотомка FROM —правочники.dbo.vw—в€зиЋиц WHERE  одЋица–одител€=" + link + @"
						UNION
						SELECT  одЋица–одител€ FROM —правочники.dbo.vw—в€зиЋиц WHERE  одЋицаѕотомка=" + link;
                    break;
            }
            return ret;
        }

        protected override void Init()
        {
            base.Init();


            parameters.Add("processing_search", Settings.processing_search);
            parameters.Add("processing_form", Settings.processing_form);
            parameters.Add("processing_srv", Settings.processing_srv);

            parameters.Add("person_search", Settings.person_search);
            parameters.Add("person_form", Settings.person_form);
            parameters.Add("person_resource_form", Settings.person_resource_form);
            parameters.Add("person_srv", Settings.person_srv);

            parameters.Add("store_search", Settings.store_search);
            parameters.Add("store_form", Settings.store_form);
            parameters.Add("store_srv", Settings.store_srv);
            parameters.Add("residences_search", Settings.residences_search);
            parameters.Add("types_search", Settings.types_search);

            // форма выбора бизнес-проектов
            parameters.Add("bproject_search", Settings.business_project_search);

            parameters.Add("NalogType", Settings.nalogType);
            parameters.Add("rusArea", "188");
        }

        //------------ѕроцессинги--------------

        #region  онтакты

        public int —трана¬“аможенном—оюзе(int idCountry)
        {
            var q = "SELECT COUNT(*) FROM “аможенный—оюз WHERE  од“ерритории = " + idCountry;
            var conn = new SqlConnection(ConnectionString);
            var cm = new SqlCommand(q, conn);
            var ret = 0;
            try
            {
                conn.Open();
                ret = ((int) cm.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
            return ret;
        }


        public string ѕолучить онтакт(int тип онтакта, string другой онтакт)
        {
            return ѕолучить онтакт(тип онтакта, "", "", "", "", "", -1, "", "", "", "", другой онтакт);
        }


        public string ѕолучить онтакт(int тип онтакта, string телефон—трана, string телефон√ород, string телефонЌомер,
            string телефонƒоп)
        {
            return ѕолучить онтакт(тип онтакта, "", "", "", "", "", -1, телефон—трана, телефон√ород, телефонЌомер,
                телефонƒоп, "");
        }


        public string ѕолучить онтакт(int тип онтакта, string адрес»ндекс, string адресќбласть, string адрес√ород,
            string адрес√ородRus, string адрес, int код—траны)
        {
            return ѕолучить онтакт(тип онтакта, адрес»ндекс, адресќбласть, адрес√ород, адрес√ородRus, адрес, код—траны,
                "", "", "", "", "");
        }


        public string ѕолучить онтакт(int тип онтакта, string адрес»ндекс, string адресќбласть, string адрес√ород,
            string адрес√ородRus, string адрес, int код—траны,
            string телефон—трана, string телефон√ород, string телефонЌомер, string телефонƒоп, string другой онтакт)
        {
            var ret = "";
            var cm =
                new SqlCommand(
                    "SELECT dbo.fn_Ћица_‘ормирование онтакта(@“ип онтакта,@јдрес»ндекс, @јдресќбласть,	@јдрес√ород, @јдрес√ородRus,@јдрес,@ од—траны,@“елефон—трана,@“елефон√ород,@“елефонЌомер,@“елефонƒоп,@ƒругой онтакт,0)");
            var cn = new SqlConnection();
            cn.ConnectionString = ConnectionString;
            cm.Parameters.Add("@тип онтакта", тип онтакта);
            cm.Parameters.Add("@адрес»ндекс", адрес»ндекс);
            cm.Parameters.Add("@адресќбласть", адресќбласть);
            cm.Parameters.Add("@адрес√ород", адрес√ород);
            cm.Parameters.Add("@адрес√ородRus", адрес√ородRus);
            cm.Parameters.Add("@адрес", адрес);
            cm.Parameters.Add("@код—траны", код—траны);
            cm.Parameters.Add("@телефон—трана", телефон—трана);
            cm.Parameters.Add("@телефон√ород", телефон√ород);
            cm.Parameters.Add("@телефонЌомер", телефонЌомер);
            cm.Parameters.Add("@телефонƒоп", телефонƒоп);
            cm.Parameters.Add("@другой онтакт", другой онтакт);
            try
            {
                cm.Connection = cn;
                cm.Connection.Open();
                ret = cm.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (cm.Connection.State == ConnectionState.Open) cm.Connection.Close();
            }

            return ret;
        }

        #endregion
    }
}