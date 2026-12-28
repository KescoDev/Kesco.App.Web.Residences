using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DocTypes;
using Convert = Kesco.Lib.Web.ConvertExtention.Convert;
using Env = Kesco.Lib.Web.DataObjectModel.Env;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.ZVK
{
    /// <summary>
    ///     Заявка на заказ жд плана
    /// </summary>
    public class ZVKZdPlan : V2.Docs.BaseRWPlan
    {
        public ZVKZdPlan(string id) : base(id)
        {
            this._Type = DocType._ZVKZdPlan;
        }

        public override Field MonthShipField
        {
            get { return new Field("1207"); }
        }

        public override Field PokupatelField
        {
            get { return new Field("1208"); }
        }

        public override Field PokupatelNameField
        {
            get { return new Field("1672"); }
        }

        public override Field ProdavetsField
        {
            get { return new Field("1210"); }
        }

        public override Field ProdavetsNameField
        {
            get { return new Field("1673"); }
        }

        public override Field DogovorField
        {
            get { return new Field("1212"); }
        }

        public override Field ResourceField
        {
            get { return new Field("1674"); }
        }

        public override Field KolichestvoField
        {
            get { return new Field("1676"); }
        }

        public override Field UnitField
        {
            get { return new Field("1675"); }
        }

        public override Field GPField
        {
            get { return new Field("1677"); }
        }

        public override Field GPNameField
        {
            get { return new Field("1693"); }
        }

        public override Field GPRwIdField
        {
            get { return new Field("1678"); }
        }

        public override Field GPOkpoField
        {
            get { return new Field("1679"); }
        }

        public override Field GPAddressField
        {
            get { return new Field("1680"); }
        }

        public override Field GPWeselField
        {
            get { return new Field("1681"); }
        }

        public override Field GPBorderWeselField
        {
            get { return new Field("1682"); }
        }

        public override Field GPNoteField
        {
            get { return new Field("1683"); }
        }

        public override Field AgentRFField
        {
            get { return new Field("1684"); }
        }

        public override Field AgentRFNameField
        {
            get { return new Field("1692"); }
        }

        public override Field AgentRFOkpoField
        {
            get { return new Field("1685"); }
        }

        public override Field AgentRFAddressField
        {
            get { return new Field("1686"); }
        }

        public override Field AgentsAbroadField
        {
            get { return new Field("1690"); }
        }

        public override Field CountryField
        {
            get { return new Field("1687"); }
        }

        public override Field PrimechanieField
        {
            get { return new Field("1214"); }
        }

        public override Field AdvNoteStandartField
        {
            get { return new Field("1688"); }
        }

        /// <summary>
        ///     Поле "Сотрудник организации"
        /// </summary>
        public Field PokupatelEmployeeField
        {
            get { return new Field("1209"); }
        }

        /// <summary>
        ///     Id сотрудника организации
        /// </summary>
        public string _PokupatelEmployee
        {
            get { return GetPropData(PokupatelEmployeeField); }
            set { SetProp(PokupatelEmployeeField, value); }
        }

        /// <summary>
        ///     Сотрудник организации
        /// </summary>
        public V2.Person PokupatelEmployee
        {
            get { return _PokupatelEmployee.Length == 0 ? null : new V2.Person(_PokupatelEmployee); }
        }

        /// <summary>
        ///     Поле "ФИО сотрудника организации"
        /// </summary>
        public Field PokupatelEmployeeNameField
        {
            get { return new Field("1694"); }
        }

        /// <summary>
        ///     ФИО сотрудника организации
        /// </summary>
        public string _PokupatelEmployeeName
        {
            get { return GetPropData(PokupatelEmployeeNameField); }
            set { SetProp(PokupatelEmployeeNameField, value); }
        }

        /// <summary>
        ///     Поле "Должность сотрудника организации"
        /// </summary>
        public Field PokupatelEmployeePostField
        {
            get { return new Field("1695"); }
        }

        /// <summary>
        ///     Должность сотрудника организации
        /// </summary>
        public string _PokupatelEmployeePost
        {
            get { return GetPropData(PokupatelEmployeePostField); }
            set { SetProp(PokupatelEmployeePostField, value); }
        }

        /// <summary>
        ///     Поле "Сотрудник исполнителя"
        /// </summary>
        public Field ProdavetsEmployeeField
        {
            get { return new Field("1211"); }
        }

        /// <summary>
        ///     Id сотрудника исполнителя
        /// </summary>
        public string _ProdavetsEmployee
        {
            get { return GetPropData(ProdavetsEmployeeField); }
            set { SetProp(ProdavetsEmployeeField, value); }
        }

        /// <summary>
        ///     Сотрудник исполнителя
        /// </summary>
        public V2.Person ProdavetsEmployee
        {
            get { return _ProdavetsEmployee.Length == 0 ? null : new V2.Person(_ProdavetsEmployee); }
        }

        /// <summary>
        ///     Поле "ФИО сотрудника исполнителя"
        /// </summary>
        public Field ProdavetsEmployeeNameField
        {
            get { return new Field("1696"); }
        }

        /// <summary>
        ///     ФИО сотрудника исполнителя
        /// </summary>
        public string _ProdavetsEmployeeName
        {
            get { return GetPropData(ProdavetsEmployeeNameField); }
            set { SetProp(ProdavetsEmployeeNameField, value); }
        }

        /// <summary>
        ///     Поле "Должность сотрудника исполнителя"
        /// </summary>
        public Field ProdavetsEmployeePostField
        {
            get { return new Field("1697"); }
        }

        /// <summary>
        ///     Должность сотрудника исполнителя
        /// </summary>
        public string _ProdavetsEmployeePost
        {
            get { return GetPropData(ProdavetsEmployeePostField); }
            set { SetProp(ProdavetsEmployeePostField, value); }
        }

        /// <summary>
        ///     Поле "Основание" - СЗ на заказ плана
        /// </summary>
        public Field SZField
        {
            get { return new Field("1213"); }
        }

        /// <summary>
        ///     Id СЗ на заказ плана
        /// </summary>
        public string _SZ
        {
            get
            {
                var col = Convert.Str2Collection(_GetBaseDocs(SZField._ID));
                return col.Count > 0 ? col[0] : "";
            }
            set { _SetBaseDocs(SZField._ID, value); }
        }

        /// <summary>
        ///     Id СЗ на заказ плана
        /// </summary>
        public V2.Docs.SZ.SzZdPlan SZ
        {
            get { return _SZ.Length == 0 ? null : new V2.Docs.SZ.SzZdPlan(_SZ); }
        }

        public void FillFromDoc(string idDoc)
        {
            if (idDoc == null || !Regex.IsMatch(idDoc, "^\\d+$"))
                return;

            V2.Docs.Doc d = new Doc(idDoc);
            if (d.Unavailable || d.DataUnavailable)
                return;


            switch (d._Type)
            {
                case DocType._SZ_ZD_Plan:
                    V2.Docs.SZ.SzZdPlan sz = new V2.Docs.SZ.SzZdPlan(idDoc);
                    _SZ = sz._ID;
                    _Pokupatel = sz._Pokupatel;
                    _PokupatelName = sz._PokupatelName;
                    _Prodavets = sz._Prodavets;
                    _ProdavetsName = sz._ProdavetsName;
                    _Dogovor = sz._Dogovor;
                    _Resource = sz._Resource;
                    _Unit = sz._Unit;
                    _Kolichestvo = sz._Kolichestvo;
                    _GP = sz._GP;
                    _GPName = sz._GPName;
                    _GPRwId = sz._GPRwId;
                    _GPOkpo = sz._GPOkpo;
                    _GPAddress = sz._GPAddress;
                    _GPWesel = sz._GPWesel;
                    _GPBorderWesel = sz._GPBorderWesel;
                    _GPNote = sz._GPNote;
                    _AgentRF = sz._AgentRF;
                    _AgentRFName = sz._AgentRFName;
                    _AgentRFOkpo = sz._AgentRFOkpo;
                    _AgentRFAddress = sz._AgentRFAddress;
                    _AgentsAbroad = sz._AgentsAbroad;
                    _Country = sz._Country;
                    _Description = sz._Description;

                    // Сотрудник исполнителя (в СЗ был продавцом)
                    DataTable dt = GetDocSigners(2);
                    if (dt.Rows.Count > 0)
                        _ProdavetsEmployee = dt.Rows[0]["КодЛица4"].ToString();

                    // Сотрудник заказчика (в СЗ был покупателем)
                    dt = GetDocSigners(1);
                    if (dt.Rows.Count > 0)
                        _PokupatelEmployee = dt.Rows[0]["КодЛица3"].ToString();

                    break;
                //копирование документа
                case DocType._ZVKZdPlan:
                    V2.Docs.ZVK.ZVKZdPlan doc = new V2.Docs.ZVK.ZVKZdPlan(idDoc);
                    _Pokupatel = doc._Pokupatel;
                    _PokupatelName = doc._PokupatelName;
                    _PokupatelEmployee = doc._PokupatelEmployee;
                    _Prodavets = doc._Prodavets;
                    _ProdavetsName = doc._ProdavetsName;
                    _ProdavetsEmployee = doc._ProdavetsEmployee;
                    _Dogovor = doc._Dogovor;
                    _Resource = doc._Resource;
                    _Unit = doc._Unit;
                    _Kolichestvo = doc._Kolichestvo;
                    _GP = doc._GP;
                    _GPName = doc._GPName;
                    _GPRwId = doc._GPRwId;
                    _GPOkpo = doc._GPOkpo;
                    _GPAddress = doc._GPAddress;
                    _GPWesel = doc._GPWesel;
                    _GPBorderWesel = doc._GPBorderWesel;
                    _GPNote = doc._GPNote;
                    _AgentRF = doc._AgentRF;
                    _AgentRFName = doc._AgentRFName;
                    _AgentRFOkpo = doc._AgentRFOkpo;
                    _AgentRFAddress = doc._AgentRFAddress;
                    _AgentsAbroad = doc._AgentsAbroad;
                    _Country = doc._Country;
                    _Description = doc._Description;
                    break;
            }
        }

        #region TextHTML

        private readonly string separator = "<tr><td>&nbsp;</td></tr>";

        /// <summary>
        ///     Определение ориентации печатной формы (используется АД для настройки шаблона печати).
        /// </summary>
        /// <returns>строка "portrait" или "landscape"</returns>
        public string GetOrientation()
        {
            if (_Pokupatel == Settings.somiteknoId ||
                _Pokupatel == Settings.balticId)
                return "portrait";
            return "landscape";
        }


        public string GetText()
        {
            var res = "";

            //Проверка доступа
            if (_Pokupatel.Length == 0 || Pokupatel.Unavailable) res += "Нет доступа к организации\n";

            if (res == "")
                if (_Pokupatel == Settings.somiteknoId)
                    res = GetText_Somitekno();
                else if (_Pokupatel == Settings.balticId)
                    res = GetText_Baltic();
                else
                    res = GetText_Default();

            return res;
        }

        #region печатная форма для Сомитекно и Балтика

        private string GetText_Somitekno()
        {
            var sb = new StringBuilder();

            sb.Append(
                "<table cellpadding=\"0\" cellspacing=\"0\" style=\"BORDER: white 1px solid; FONT-SIZE: 12pt; WIDTH: 18cm; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px;\">");

            sb.Append(separator);
            RWHeader_Somitekno(sb);

            sb.Append(separator);
            RWBody_Somitekno(sb);

            sb.Append(separator);
            RWFooter_Somitekno(sb);

            sb.Append("</table>");
            return sb.ToString();
        }


        private string GetText_Baltic()
        {
            var sb = new StringBuilder();

            sb.Append(
                "<table cellpadding=\"0\" cellspacing=\"0\" style=\"BORDER: white 1px solid; FONT-SIZE: 12pt; WIDTH: 18cm; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px;\">");

            sb.Append(separator);
            RWHeader_Baltic(sb);

            sb.Append(separator);
            RWBody_Somitekno(sb);

            sb.Append(separator);
            RWFooter_Baltic(sb);

            sb.Append("</table>");
            return sb.ToString();
        }


        private void RWHeader_Somitekno(StringBuilder sb)
        {
            sb.Append("<tr><td align=\"center\">");
            sb.Append(
                "<span id=\"REF1\" contentEditable=\"false\" style=\"font-weight:bold;font-size:24;\">SOMITEKNO LTD</span><br/><span style=\"font-size:19;\">Drake Chambers<br/>Road Town, Tortola<br/>(British Virgin Islands)</span>");
            sb.Append("</td></tr>");

            sb.Append(separator);
            sb.Append("<tr><td><table style=\"font-style:italic;font-weight:bold;\">");
            sb.Append("<tr><td>Date: </td><td><span id=\"REF19\" contentEditable=\"false\">" +
                      Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture.DateTimeFormat) + "</span></td></tr>");
            sb.Append("<tr><td>Ref: </td><td><span id=\"REF19\" contentEditable=\"false\">" + _Number +
                      "</span></td></tr>");
            sb.Append("<tr><td>Attn. </td><td> " +
                      (_ProdavetsName.Length > 0
                          ? "<span id=\"REF2\" contentEditable=\"false\">" + _ProdavetsName + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("</table></td></tr>");

            sb.Append(separator);
            sb.Append(separator);
            sb.Append(
                "<tr><td style=\"text-align:center;font-style:italic;font-weight:bold;\">Уважаемые господа,<br/>Просим заказать план в ");
            if (_MonthShip.Length > 0)
                sb.Append("<span id=\"REF6\" contentEditable=\"false\">" + Env.MonthWhen[MonthShip.Month - 1] + " " +
                          MonthShip.Year + "</span>");
            sb.Append(" года на отгрузку продукта ");
            if (_Resource.Length > 0)
                sb.Append(Resource._Name);
            sb.Append("</td></tr>");
            sb.Append(separator);
        }


        private void RWHeader_Baltic(StringBuilder sb)
        {
            sb.Append("<tr>");
            Logotip_TD(sb);
            sb.Append("</tr>");
            sb.Append("<tr><td></td></tr>");

            sb.Append(separator);
            sb.Append("<tr><td><table style=\"font-family:Courier New, Tahoma;font-weight:bold;font-size:14;\">");
            sb.Append("<tr><td>№: </td><td><span id=\"REF19\" contentEditable=\"false\">" + _Number +
                      "</span></td></tr>");
            sb.Append("<tr><td>Дата: </td><td><span id=\"REF19\" contentEditable=\"false\">" +
                      Date.ToString("dd.MM.yyyy г.", CultureInfo.InvariantCulture.DateTimeFormat) + "</span></td></tr>");
            sb.Append("<tr><td>Кому: </td><td> " +
                      (_ProdavetsName.Length > 0
                          ? "<span id=\"REF2\" contentEditable=\"false\">" + _ProdavetsName + "</span>"
                          : "&nbsp;") + "</td></tr>");
            string postIsp = (_ProdavetsEmployeePost.Length > 0
                ? Person.GetPostDatelPadeg(_ProdavetsEmployeePost)
                : ProdavetsEmployee.PersonNP_GetPostDatelPadeg(_Prodavets, _Date));
            string ispEmplName = ProdavetsEmployee.PersonNP_GetFIODadelPareg(_Date.Length > 0 ? DateTime.Today : Date);

            if (postIsp != "" || ispEmplName != "")
                sb.Append("<tr><td></td><td><span id=\"REF3\" contentEditable=\"false\">" + postIsp +
                          "</span> <span id=\"REF5\" contentEditable=\"false\">" + ispEmplName + "</span></td></tr>");

            sb.Append("<tr><td syle=\"valign:top;\">Тема: </td><td>Инструкция для заказа плана ");
            if (_Resource.Length > 0)
            {
                sb.Append("на " + Resource._Name);
                if (_Kolichestvo.Length > 0)
                {
                    var nfiDouble = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
                    nfiDouble.CurrencySymbol = "";
                    nfiDouble.CurrencyDecimalDigits = 3;
                    if (_Resource.Length > 0)
                        nfiDouble.CurrencyDecimalDigits = Resource.GetScale4Unit(_Unit, 3);
                    sb.Append(", " + Convert.Str2Double(_Kolichestvo).ToString("C", nfiDouble));
                }
                if (_Unit.Length > 0)
                {
                    sb.Append(" " + Unit._SymbolRus);
                }
            }
            sb.Append("</td></tr>");
            sb.Append("</table></td></tr>");

            sb.Append(separator);
            sb.Append(separator);
            sb.Append(
                "<tr><td style=\"text-align:center;font-style:italic;font-weight:bold;\">Уважаемые господа,</td></tr>");
            sb.Append(
                "<tr><td style=\"text-align:left;font-style:italic;font-weight:bold;\">сообщаем инструкцию для заказа плана в ");
            if (_MonthShip.Length > 0)
                sb.Append("<span id=\"REF6\" contentEditable=\"false\">" + Env.MonthWhen[MonthShip.Month - 1] + " " +
                          MonthShip.Year + "</span>");
            sb.Append(" года на отгрузку продукта ");
            if (_Resource.Length > 0)
                sb.Append(Resource._Name);
            sb.Append("</td></tr>");
            sb.Append(separator);
        }


        private void RWBody_Somitekno(StringBuilder sb)
        {
            sb.Append("<tr><td><table cellpadding=\"1\" cellspacing=\"\" border=\"1 solid silver\">");
            sb.Append("<tr><td style=\"width: 4cm;\">Продавец:</td><td style=\"width: 14cm;\">" +
                      (_ProdavetsName.Length > 0 ? _ProdavetsName : "&nbsp;") + "</td></tr>");
            sb.Append("<tr><td>Покупатель:</td><td>" +
                      (_PokupatelName.Length > 0
                          ? "<span id=\"REF20\" contentEditable=\"false\">" + _PokupatelName + "</span>"
                          : "&nbsp;") + "</td></tr>");
            // Документ типа "Сделка" не должен отображаться на ПФ
            sb.Append("<tr><td>Договор:</td><td>" +
                      (_Dogovor.Length > 0
                          ? "<span id=\"REF7\" contentEditable=\"false\">" +
                            (Dogovor._Type != DocType._DogovorDeal ? Dogovor.FullName : "&nbsp;") + "</span>"
                          : "&nbsp;") + "</td></tr>");

            // Продукт: количество и единица измерения
            sb.Append("<tr><td valign=\"top\">Продукт:</td><td>");
            sb.Append("<table>");
            sb.Append("<tr><td colspan=\"2\">" +
                      (_Resource.Length > 0
                          ? "<span id=\"REF8\" contentEditable=\"false\">" + Resource._Name + "</span>"
                          : "&nbsp;") + "</td></tr>");
            var nfiDouble = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
            nfiDouble.CurrencySymbol = "";
            nfiDouble.CurrencyDecimalDigits = 3;
            if (_Resource.Length > 0)
                nfiDouble.CurrencyDecimalDigits = Resource.GetScale4Unit(_Unit, 3);
            sb.Append("<tr><td>Количество:</td><td>" +
                      (_Kolichestvo.Length > 0
                          ? "<span id=\"REF9\" contentEditable=\"false\">" +
                            Convert.Str2Double(_Kolichestvo).ToString("C", nfiDouble) + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("<tr><td>Единица измерения:</td><td>" +
                      (_Unit.Length > 0
                          ? "<span id=\"REF10\" contentEditable=\"false\">" + Unit._SymbolRus + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("</table>");
            sb.Append("</td></tr>");

            // Грузополучатель
            sb.Append("<tr><td valign=\"top\">Грузополучатель:</td><td>");
            sb.Append("<table>");
            sb.Append("<tr><td colspan=\"2\">" +
                      (_GPName.Length > 0
                          ? "<span id=\"REF14\" contentEditable=\"false\">" + _GPName + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("<tr><td nowrap>Код получателя:</td><td>" +
                      (_GPRwId.Length > 0
                          ? "<span id=\"REF18\" contentEditable=\"false\">" + _GPRwId + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("<tr><td>Код ОКПО:</td><td>" +
                      (_GPOkpo.Length > 0
                          ? "<span id=\"REF17\" contentEditable=\"false\">" + _GPOkpo + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("<tr><td>Адрес:</td><td>" +
                      (_GPAddress.Length > 0
                          ? "<span id=\"REF16\" contentEditable=\"false\">" + _GPAddress + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("</table>");
            sb.Append("</td></tr>");

            // Станция назначения
            var sGPWesel = "";
            if (_GPWesel.Length > 0 && !GPWesel.Unavailable)
            {
                sGPWesel += (GPWesel._ID != ""
                    ? "<span id=\"REF11\" contentEditable=\"false\">[" + GPWesel._ID + "]</span> "
                    : "");
                sGPWesel += "<span id=\"REF12\" contentEditable=\"false\">" + GPWesel._Name + "</span>";
                sGPWesel += (GPWesel._RW.Length > 0 && !GPWesel.RW.Unavailable
                    ? ", <span id=\"REF13\" contentEditable=\"false\">" + GPWesel.RW._Name + " ж/д</span>"
                    : "");
            }
            else
                sGPWesel = "&nbsp;";
            sb.Append("<tr><td>Станция назначения:</td><td>" + sGPWesel + "</td></tr>");

            // Станции погранперехода
            var sBorderWessels = "";
            if (_GPBorderWesel.Length > 0)
            {
                foreach (V2.TRWesel wessel in GPBorderWesel)
                    if (!wessel.Unavailable)
                    {
                        if (sBorderWessels != "") sBorderWessels += "<br/>";

                        sBorderWessels += (wessel._ID != "" ? "[" + wessel._ID + "] " : "");
                        sBorderWessels += wessel._Name;
                        sBorderWessels += (wessel._RW.Length > 0 && !wessel.RW.Unavailable
                            ? ", " + wessel.RW._Name + " ж/д"
                            : "");
                    }
            }
            else
                sBorderWessels = "&nbsp;";
            sb.Append("<tr><td valign=\"top\">Станции погранперехода:</td><td>" + sBorderWessels + "</td></tr>");

            sb.Append("<tr><td>Особые отметки:</td><td>" + (_GPNote.Length > 0 ? _GPNote : "&nbsp;") + "</td></tr>");

            // Экспедитор по РЖД

            sb.Append("<tr><td valign=\"top\">Экспедитор по РЖД:</td><td>");
            sb.Append("<table>");
            sb.Append("<tr><td colspan=\"2\">" +
                      (_AgentRFName.Length > 0
                          ? "<span id=\"REF21\" contentEditable=\"false\">" + _AgentRFName + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("<tr><td>Код ОКПО:</td><td>" + (_AgentRFOkpo.Length > 0 ? _AgentRFOkpo : "&nbsp;") + "</td></tr>");
            sb.Append("<tr><td>Адрес экспедитора по РЖД:</td><td>" +
                      (_AgentRFAddress.Length > 0 ? _AgentRFAddress : "&nbsp;") + "</td></tr>");
            sb.Append("</table>");
            sb.Append("</td></tr>");

            // Экспедиторы за территорией РФ
            sb.Append("<tr><td>Экспедиторы за территорией РФ:</td><td>");
            var sAgents = "";
            if (_AgentsAbroad.Length > 0)
            {
                foreach (V2.Person agent in AgentsAbroad)
                    if (!agent.Unavailable)
                    {
                        if (sAgents != "") sAgents += "<br/>";

                        V2.Person.Card crd = agent.GetCard(_Date.Length == 0 ? DateTime.Today : Date);
                        sAgents += (crd == null ? agent._Name : (crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat));
                    }
            }

            if (_SZ.Length > 0 && !SZ.DataUnavailable && SZ._AgentOutBorder.Length > 0)
            {
                if (sAgents != "") sAgents += "<br/>";
                sAgents += SZ._AgentOutBorder;
            }
            sb.Append((sAgents.Length > 0
                ? "<span id=\"REF22\" contentEditable=\"false\">" + sAgents + "</span>"
                : "&nbsp;") + "</td></tr>");

            sb.Append("<tr><td>Страна назначения:</td><td>" +
                      (_Country.Length > 0
                          ? "<span id=\"REF23\" contentEditable=\"false\">" + Country.Name + "</span>"
                          : "&nbsp;") + "</td></tr>");
            sb.Append("<tr><td>Дополнительные сведения:</td><td>" + (_Primechanie.Length > 0 ? _Primechanie : "&nbsp;") +
                      "</td></tr>");
            sb.Append("</table></td></tr>");
        }


        private void RWFooter_Somitekno(StringBuilder sb)
        {
            RWFooter_Prim(sb);
            sb.Append(separator);
            sb.Append(separator);
            sb.Append(separator);

            var zakEmplName = (_PokupatelEmployeeName.Length > 0
                ? "<span id=\"REF26\" contentEditable=\"false\">" + _PokupatelEmployeeName + "</span>"
                : "");
            sb.Append("<tr><td>С уважением,<br/>" + zakEmplName + "</td></tr>");

            sb.Append(separator);
            sb.Append(separator);
            sb.Append(separator);
            sb.Append(separator);
            sb.Append("<tr><td><hr size=\"1\"/></td></tr>");
            sb.Append(
                "<tr><td><span style=\"float:left;\">Mail address: 5 Ravala pst, Tallinn, 10143, Estonia</span><span style=\"float:right;\">Tel. +372 68 68 914</span></td></tr>");
            sb.Append(
                "<tr><td><span style=\"float:left;\">Email: operations@somitekno.com</span><span style=\"float:right;\">Fax. +372 68 68 915</span></td></tr>");
        }


        private void RWFooter_Baltic(StringBuilder sb)
        {
            RWFooter_Prim(sb);
            sb.Append(separator);
            sb.Append(separator);
            sb.Append(separator);

            // У балтика получаем английское наименование лица из карточки - как на ПФ
            V2.Person.Card cardZak = Pokupatel.GetCard(_Date.Length == 0 ? DateTime.Today : Date);
            var zakName = (cardZak == null
                ? ""
                : "<span id=\"REF25\" contentEditable=\"false\">" +
                  (cardZak.NameLat != "" ? cardZak.NameLat : cardZak.NameRus)) + "</span>";

            var postZak = (_PokupatelEmployeePost.Length > 0
                ? "<span id=\"REF24\" style=\"float:left;\">" + _PokupatelEmployeePost + "</span>"
                : "");

            var zakEmplName = (_PokupatelEmployeeName.Length > 0
                ? "<span id=\"REF26\" style=\"float:left;\">" + _PokupatelEmployeeName + "</span>"
                : "");

            sb.Append("<tr><td>" + zakName + "</td></tr>");
            sb.Append("<tr><td>" + postZak + " " + zakEmplName + "</td></tr>");

            sb.Append(separator);
            sb.Append(separator);
            sb.Append(separator);
            sb.Append(separator);
            sb.Append("<tr><td><hr size=\"1\"/></td></tr>");
            sb.Append(
                "<tr><td style=\"font-size:12;\"><span style=\"float:left;\">Baltic International Trading OU</span><span style=\"float:right;\">Tel. +372 68 68 910</span></td></tr>");
            sb.Append(
                "<tr><td style=\"font-size:12;\"><span style=\"float:left;\">Mail address: 5 Ravala pst, Tallinn, 10143, Estonia</span><span style=\"float:right;\">Fax. +372 68 68 911</span></td></tr>");
            sb.Append(
                "<tr><td style=\"font-size:12;\"><span style=\"float:right;\">Email: info@bitltd.eu</span></td></tr>");
        }

        #endregion

        public string GetText_Default()
        {
            //Проверка доступа
            if (_Dogovor.Length == 0 || Dogovor.Unavailable) return "Нет доступа к договору.";
            if (_AgentRF.Length == 0 || AgentRF.Unavailable) return "Нет доступа к экспедитору по РЖД";
            if (_Prodavets.Length == 0 || Prodavets.Unavailable) return "Нет доступа к исполнителю";

            var sb = new StringBuilder();

            sb.Append(
                "<table cellpadding='0' cellspacing='0' style='BORDER: white 1px solid; FONT-SIZE: 12pt; WIDTH: 27cm; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px'>");
            RWHeader(sb);
            sb.Append(separator);
            sb.Append(separator);
            sb.Append(separator);
            RWSubHeader(sb);
            sb.Append(separator);
            RWBody(sb);
            RWFooter_Up(sb);
            RWFooter_Down(sb);
            sb.Append(separator);
            RWFooter_Prim(sb);
            sb.Append(separator);
            RWFooter_1(sb);
            RWFooter_2(sb);
            RWFooter_3(sb);
            sb.Append(separator);
            sb.Append(separator);

            Footer_Sign(sb);
            sb.Append(separator);
            BarCode(sb);
            sb.Append("</table>");
            return sb.ToString();
        }

        #region Заголовок печатной формы

        private void BarCode(StringBuilder sb)
        {
            sb.Append("<tr>");
            sb.Append("<td align='right'>");
            sb.Append("<img border=0 src='barcode.ashx?id=" + _ID + "'>");
            sb.Append("<span style='WIDTH:25px'>&nbsp;</span>");
            sb.Append("</td>");
            sb.Append("</tr>");
        }


        private void RWHeader(StringBuilder sb)
        {
            sb.Append("<tr>");
            sb.Append("<td>");
            sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
            sb.Append("<tr>");
            Logotip_TD(sb);
            sb.Append("<td style='WIDTH:30%'>&nbsp;</td>");
            Adresat_TD(sb);
            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</td>");
            sb.Append("</tr>");
        }


        private void Logotip_TD(StringBuilder sb)
        {
            sb.Append("<td style='WIDTH:30%'><span id='REF1' contenteditable='false'>");
            if (_Pokupatel.Length > 0)
                sb.Append("<img src='logotip.ashx?personid=" + _Pokupatel + "'>");
            sb.Append("</span></td>");
        }


        private void Adresat_TD(StringBuilder sb)
        {
            sb.Append("<td style='WIDTH:40%' valign='top'>");
            sb.Append("<table cellpadding='0' cellspacing='0'>");
            sb.Append("<tr>");
            sb.Append("<td style='FONT-SIZE:14pt;FONT-WEIGHT: bold;'>");
            sb.Append(_ProdavetsName.Length > 0
                ? "<span class=\"spnRQ\" id=\"REF2\" contentEditable=\"false\">" + _ProdavetsName + "</span>"
                : "&nbsp;");
            sb.Append("</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append(
                "<td style='FONT-SIZE:14pt;FONT-WEIGHT: bold;'><span class='spnRQ' id='REF3' contenteditable='false'>");
            if (_ProdavetsEmployeePost.Length > 0)
                sb.Append(Person.GetPostDatelPadeg(_ProdavetsEmployeePost));
            sb.Append("</span></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append(
                "<td style='FONT-SIZE:14pt;FONT-WEIGHT: bold;'><span class='spnRQ' id='REF5' contenteditable='false'>");
            if (_ProdavetsEmployee.Length > 0 && !ProdavetsEmployee.Unavailable)
                sb.Append(ProdavetsEmployee.PersonNP_GetFIODadelPareg(_Date.Length == 0 ? DateTime.Today : Date));
            sb.Append("</span></td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</td>");
        }


        private void RWSubHeader(StringBuilder sb)
        {
            sb.Append("<tr>");
            sb.Append("<td style='FONT-SIZE: 12pt;'>");
            sb.Append(
                "<p style='TEXT-INDENT: 25px'>Просим Вас заявить в план ж/д перевозок в <b><span class='spnRQ' id='REF6' contenteditable='false'>");
            if (_MonthShip.Length > 0)
                sb.Append(Env.MonthWhen[MonthShip.Month - 1] + " " + MonthShip.Year);

            sb.Append(" года </span></b>&nbsp; следующие нефтепродукты:</p>");
            sb.Append("</td>");
            sb.Append("</tr>");
        }

        #endregion

        #region Тело печатной формы

        private void RWBody(StringBuilder sb)
        {
            sb.Append("<tr>");
            sb.Append("<td>");
            sb.Append(
                "<table cellpadding='0' cellspacing='0' style='FONT-SIZE: 11pt; WIDTH: 27cm; BORDER-COLLAPSE: collapse;' border=1>");
            RWBodyHeader(sb);
            RWBodyDetails(sb);
            sb.Append("</table>");
            sb.Append("</td>");
            sb.Append("</tr>");
        }


        private void RWBodyHeader(StringBuilder sb)
        {
            sb.Append("<tr style='FONT-SIZE: 12pt;FONT-WEIGHT: bold;TEXT-ALIGN: center;' >");
            sb.Append("<td style='WIDTH: 3cm;'>Номер<br>договора,<br>дата</td>");
            sb.Append("<td style='WIDTH: 3cm;'>Наим.<br>продукции</td>");
            sb.Append(
                "<td style='WIDTH: 2cm;'><nobr>Кол-во</nobr><br><span class='spnRQ' id='REF10' contenteditable='false'>");
            sb.Append(Unit._Name);
            sb.Append("</span></td>");
            sb.Append("<td style='WIDTH: 3cm;'>Станция<br>назначения</td>");
            sb.Append("<td style='WIDTH: 2cm;'>Код<br>cтанции</td>");
            sb.Append("<td style='WIDTH: 3cm;'><nobr>Наим. ж/д</nobr></td>");
            sb.Append(
                "<td style='WIDTH: 7cm;'><nobr>Наименование получателя</nobr>,<br><nobr>почтовый адрес</nobr>,<br><nobr>Код ОКПО</nobr></td>");
            sb.Append("<td style='WIDTH: 2cm;'>Код<br>получат.</td>");
            sb.Append("<td style='WIDTH: 2cm;'>Номер<br>заявки,<br>дата</td>");
            sb.Append("</tr>");
        }


        private void RWBodyDetails(StringBuilder sb)
        {
            sb.Append("<tr style='FONT-SIZE: 11pt;'>");
            RWBodyDetails_Dogovor(sb);
            RWBodyDetails_Product(sb);
            RWBodyDetails_Kolichestvo(sb);
            RWBodyDetails_Wesel(sb);
            RWBodyDetails_GP(sb);
            RWBodyDetails_ZVK(sb);
            sb.Append("</tr>");
        }


        private void RWBodyDetails_Dogovor(StringBuilder sb)
        {
            var _dogText = "";

            // Документ типа "Сделка" не должен отображаться на ПФ
            if (_Dogovor.Length == 0 || Dogovor.Unavailable)
                _dogText = "!!!договор не доступен";
            else if (Dogovor._Type != DocType._DogovorDeal)
                _dogText = "<span class='spnRQ' id='REF7' contenteditable='false'>" + Dogovor._Number + "<br>от<br>" +
                           Convert.Str2DateTime(Dogovor._Date).ToString("dd.MM.yyyy") + "</span>";
            else
                _dogText = "&nbsp;";

            sb.Append("<td align='center' >");
            sb.Append(_dogText);
            sb.Append("</td>");
        }


        private void RWBodyDetails_Product(StringBuilder sb)
        {
            sb.Append("<td align='center'><span class='spnRQ' id='REF8' contenteditable='false'>");
            sb.Append(Resource.Name);
            sb.Append("</span></td>");
        }


        private void RWBodyDetails_Kolichestvo(StringBuilder sb)
        {
            var nfiDouble = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
            nfiDouble.CurrencySymbol = "";
            nfiDouble.CurrencyDecimalDigits = 3;
            if (_Resource.Length > 0)
                nfiDouble.CurrencyDecimalDigits = Resource.GetScale4Unit(_Unit, 3);

            sb.Append("<td align='center'><span class='spnRQ' id='REF9' contenteditable='false'>");
            if (_Kolichestvo.Length > 0)
                sb.Append(Convert.Str2Double(_Kolichestvo).ToString("C", nfiDouble));
            sb.Append("</span></td>");
        }


        private void RWBodyDetails_Wesel(StringBuilder sb)
        {
            var _name = "";
            var _idW = "";
            var _rw = "";
            if (_GPWesel.Length > 0 && !GPWesel.Unavailable)
            {
                _name = GPWesel._Name;
                _idW = GPWesel._ID;
                if (GPWesel._RW.Length > 0)
                {
                    V2.RailWay rw = new RailWay(GPWesel._RW);
                    _rw = rw._Name.ToLower();
                }
            }

            sb.Append("<td align='center'><span class='spnRQ' id='REF11' contenteditable='false'>");
            sb.Append(_name);
            sb.Append("</span></td>");
            sb.Append("<td align='center'><span class='spnRQ' id='REF12' contenteditable='false'>");
            sb.Append(_idW.PadLeft(6, '0'));
            sb.Append("</span></td >");
            sb.Append("<td align='center'><span class='spnRQ' id='REF13' contenteditable='false'>");
            sb.Append(_rw);
            sb.Append("</span></td >");
        }


        private void RWBodyDetails_GP(StringBuilder sb)
        {
            sb.Append("<td align=\"center\">");
            sb.Append(_GPName.Length > 0
                ? "<div width=\"100%\" class=\"spnRQ\" id=\"REF14\" contentEditable=\"false\">" + _GPName + "</div>"
                : "&nbsp;");

            if (_GPNote.Length > 0)
                sb.Append("<div width=\"100%\">" + _GPNote + "</div>");

            if (_GPAddress.Length > 0)
                sb.Append("<div width=\"100%\" class=\"spnRQ\" id=\"REF16\" contenteditable=\"false\">" + _GPAddress +
                          "</div>");

            if (_GPOkpo.Length > 0)
                sb.Append("<div width=\"100%\" class=\"spnRQ\" id=\"REF17\" contenteditable=\"false\">код ОКПО " +
                          _GPOkpo + "</div>");

            sb.Append("</td>");

            if (_GPRwId.Length > 0)
                sb.Append("<td align=\"center\"><span class=\"spnRQ\" id=\"REF18\" contenteditable=\"false\">" + _GPRwId +
                          "</span></td>");
            else
                sb.Append("<td align=\"center\">&nbsp;</span></td>");
        }


        private void RWBodyDetails_ZVK(StringBuilder sb)
        {
            sb.Append("<td align='center' ><span class='spnRQ' id='REF19' contenteditable='false'>");
            sb.Append("№ " + _Number + "<br>от<br>" + Convert.Str2DateTime(_Date).ToString("dd.MM.yyyy"));
            sb.Append("</span></td>");
        }

        #endregion

        #region Подвал печатной формы

        private void RWFooter_Up(StringBuilder sb)
        {
            sb.Append("<tr>");
            sb.Append("<td style='FONT-WEIGHT: bold; FONT-SIZE: 12pt; FONT-STYLE: italic;'>");
            sb.Append("В ж/д накладной в графе особые отметки указывать: из ресурсов ");
            sb.Append("<span class='spnRQ' id='REF20' contenteditable='false'>" + _PokupatelName + "</span>");
            sb.Append("</td>");
            sb.Append("</tr>");
        }


        private void RWFooter_Down(StringBuilder sb)
        {
            sb.Append("<tr><td>Просим предоставить копии ж/д накладных.</td></tr>");
        }


        private void RWFooter_Prim(StringBuilder sb)
        {
            sb.Append("<tr><td><p style=\"text-indent: 25px;\">" + _Primechanie + "</p></td></tr>");
        }


        private void RWFooter_1(StringBuilder sb)
        {
            sb.Append("<tr><td>Плательщик по РЖД - ");
            sb.Append(_AgentRFName.Length > 0
                ? "<span class=\"spnRQ\" id=\"REF21\" contentEditable=\"false\">" + _AgentRFName + "</span>"
                : "&nbsp;");
            sb.Append("</td></tr>");
        }


        private void RWFooter_2(StringBuilder sb)
        {
            if (_SZ.Length == 0 || SZ.DataUnavailable || SZ._AgentOutBorder.Length == 0) return;

            sb.Append("<tr>");
            sb.Append("<td><span class='spnRQ' id='REF22' contenteditable='false'>");
            sb.Append(SZ._AgentOutBorder);
            sb.Append("</span></td>");
            sb.Append("</tr>");
        }


        private void RWFooter_3(StringBuilder sb)
        {
            sb.Append("<tr>");
            sb.Append("<td><span class='spnRQ' id='REF23' contenteditable='false'>");
            if (_Country.Length > 0)
                sb.Append("Страна назначения: " + Country.Name);
            sb.Append("</span></td>");
            sb.Append("</tr>");
        }


        private void Footer_Sign(StringBuilder sb)
        {
            var post = (_PokupatelEmployeePost.Length > 0
                ? "<span class='spnRQ' id='REF24' contenteditable='false'>" + _PokupatelEmployeePost + "</span>"
                : "");
            var iof = (_PokupatelEmployeeName.Length > 0
                ? "<span class='spnRQ' id='REF26' contenteditable='false'>" + _PokupatelEmployeeName + "</span>"
                : "");
            var company = (_PokupatelName.Length > 0
                ? "<span class='spnRQ' id='REF25' contenteditable='false'>&nbsp;" + _PokupatelName + "</span>"
                : "");

            sb.Append("<tr>");
            sb.Append("<td style='FONT-WEIGHT: bold; FONT-SIZE: 14pt;'>");
            sb.Append(post);
            sb.Append(company);
            sb.Append("<span style='WIDTH:200px'>&nbsp;</span>");
            sb.Append(iof);
            sb.Append("</td>");
            sb.Append("</tr>");
        }

        #endregion

        #endregion
    }
}