using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Xml;

namespace Kesco.Lib.Web.DBManager
{
	public abstract class DSO
	{
		public DBModule module;
		protected int startRecord = 0;
		protected int maxRecords = -1;

        public string SearchText
        {
            get;set;
        }

		public bool notUseSearchTextOption = false;

		protected IComparer optsOrderComparer = new FOptOrderComparer();
		public ArrayList opts = new ArrayList();
		public Hashtable optsIDs = new Hashtable(); //содержит ссылки на пользовательские опции

		public TextWriter w;
		public SqlCommand cm;
		public ArrayList opts2render = new ArrayList();

        /// <summary>
        /// Выполнять группировку при выполнении запроса
        /// </summary>
        private bool renderGroupByClause = true;

        /// <summary>
        /// Выполнять сортировку при выполнении запроса
        /// </summary>
        private bool renderOrderByClause = true;

        /// <summary>
        /// Использовать при формировании SQL запроса часть GROUP BY
        /// </summary>
        /// <param name="use">true - использовать; false - не использовать</param>
        public void UseGroupBy(bool use)
        {
            renderGroupByClause = use;
        }

        /// <summary>
        /// Использовать при формировании SQL запроса часть ORDER BY
        /// </summary>
        /// <param name="use">true - использовать; false - не использовать</param>
        public void UseOrderBy(bool use)
		{
			renderOrderByClause = use;
		}

		public virtual string GetID(DataRow row)
		{
			return "0";
		}


		public virtual string GetName(DataRow row)
		{
			return "#" + GetID(row);
		}


		public void NormalizeOrder()
		{
			int order = 0;
			opts.Sort(optsOrderComparer);
			foreach (FOpt op in opts)
				op.Order = order++;
		}


		public int StartRecord
		{
			get { return startRecord; }
			set { startRecord = value; }
		}

		public int MaxRecords
		{
			get { return maxRecords; }
			set { maxRecords = value; }
		}


		protected void PopulateOptsIDs()
		{
			string[] ids = new string[10];
			int n;
			foreach (FOpt opt in opts)
				if (opt.Is4User)
				{
					n = 0;
					opt.GetIDs(ids, ref n);
					for (int i = 0; i < n; i++)
						optsIDs[ids[i].ToLower()] = opt;
				}
		}


		public void ExecuteReader(IReaderListener listener)
		{
			module.ExecuteReader(CmdText, listener);
		}

		#region SQL Command Rendering

		public virtual SqlCommand GetSqlCommand()
		{
			cm = new SqlCommand();
			cm.CommandText = CmdText;
			return cm;
		}


		public virtual void RenderCmdText()
		{
			RenderSqlPrepClause();
			RenderSqlSelectClause();
			RenderSqlWhereClause(); // cm, передается для заполнения параметров
            if (renderGroupByClause) RenderSqlGroupByClause();
            if (renderOrderByClause) RenderSqlOrderByClause();
			RenderSqlHintsClause();
		}


		public string CmdText
		{
			get
			{
				w = new StringWriter();
				RenderCmdText();
				return w.ToString();
			}
		}


		public virtual SqlCommand GetSelectByPKCommand(string whereClause)
		{
			StringWriter w = new StringWriter();
			RenderSqlSelectClause();
			w.Write(" WHERE " + whereClause);
			SqlCommand cm = new SqlCommand();
			cm.CommandText = w.ToString();
			return cm;
		}


		protected virtual void RenderSqlPrepClause()
		{
			opts2render.Clear();
			foreach (FOpt opt in opts)
				if (opt.Is4Sql && opt.RenderSqlPrepClause())
					opts2render.Add(opt);

		}


		protected abstract void RenderSqlSelectClause();


		/// <summary>
		/// Формирует часть SQL выражения - SELECT
		/// </summary>
		protected virtual void RenderSqlWhereClause()
		{
			FOpt opt;
			int n = opts2render.Count;
			bool flClause = false;
			for (int i = 0; i < n; i++)
			{
				opt = (FOpt) opts2render[i];
				if (!opt.noClauseSQL_OnlyURL) {flClause = true; break;}
			}
             
			if (flClause)
			{
				StringBuilder b = new StringBuilder();
				StringWriter sw = new StringWriter(b);

				RenderSqlWhereClauseEx(sw);

				if (n == 0 && b.Length == 0) return;

                if (w.ToString().Contains(" WHERE "))
                {
                    w.Write("\nAND ");
                }
                else
                {
                    w.Write("\nWHERE ");
                }



                if (b.Length > 0) w.Write(" {0} ", b.ToString());
				if (n > 0 && b.Length > 0) w.Write(" AND ");

			
				for (int i = 0; i < n; i++)
				{
					opt = (FOpt) opts2render[i];
					if (opt.noClauseSQL_OnlyURL) continue;

					if (n > 1 && i > 0) w.Write("\nAND ");
					if (n > 1) w.Write("(");
					opt.RenderSqlWhereClause();
					if (n > 1) w.Write(")");
				}              
			}

            var wOriginal = w.ToString().Replace("#WHERE", "WHERE");
            w = new StringWriter();
            w.Write(wOriginal);
        }


		/// <summary>
		/// Формирует часть SQL выражения - WHERE
		/// </summary>
		public virtual void RenderSqlWhereClauseEx(StringWriter w)
		{
		}

        /// <summary>
        /// Формирует часть SQL выражения - GROUP BY
        /// </summary>
        protected virtual void RenderSqlGroupByClause()
        {
        }

        /// <summary>
        /// Формирует часть SQL выражения - ORDER BY
        /// </summary>
        protected virtual void RenderSqlOrderByClause()
		{
		}


		protected virtual void RenderSqlHintsClause()
		{
		}

		#endregion

		#region XML

		public string SaveToXml()
		{
			XmlDocument doc = new XmlDocument();
			XmlElement el = doc.CreateElement("DataSource");
			doc.AppendChild(el);

			SaveToXmlElement(el);

			return doc.OuterXml;
		}


		protected virtual void SaveToXmlElement(XmlElement el)
		{
			opts.Sort(optsOrderComparer);
			XmlElement elOpt;
			//сохраняем состояние всех опций
			foreach (FOpt opt in opts)
			{
				if (!opt.Is4User) continue;
				el.AppendChild(elOpt = el.OwnerDocument.CreateElement("Option"));
				opt.SaveToXmlElement(elOpt);
			}
		}


		public void LoadFromXml(string xml)
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(xml);
			if (doc.DocumentElement != null) LoadFromXmlElement(doc.DocumentElement);
		}


		protected virtual void LoadFromXmlElement(XmlElement el)
		{
			int order = 0;
			FOpt option;
			string id;
			//загружаем состояние всех опций
			foreach (XmlElement elOpt in el.SelectNodes("Option"))
			{
				id = elOpt.GetAttribute("id");
				if (!optsIDs.ContainsKey(id)) continue;
				option = (FOpt) optsIDs[id];

				option.LoadFromXmlElement(elOpt);
				option.Order = order++;

			}
		}

        #endregion

        #region URL

        public virtual void SetSearchText(string searchText)
        {
            SearchText = searchText;
        }


        public virtual void SaveToUrl(ref string url)
		{
			NormalizeOrder();
            //в url сохраняются только Enabled опции (в XML все)
            foreach (FOpt opt in opts)
                if (opt.Is4User && opt.Enabled)
                {
                    opt.SearchText = SearchText;
                    opt.SaveToUrl(ref url);
                }
		}


		public void LoadFromUrl(string url)
		{
			foreach (FOpt opt in opts)
				if (opt.Is4User)
					opt.LoadFromUrl(url);
		}

		#endregion

		public string GetShortText()
		{
			w = new StringWriter();
			NormalizeOrder();

			//по активным опциям в порядке их применения
			int i = 0;
			foreach (FOpt opt in opts)
			{
				if (i++ > 0) w.Write(";");
				opt.RenderShortText();
			}

			return w.ToString();
		}


		public string GetText()
		{
			w = new StringWriter();
			NormalizeOrder();

			int i = 0;
			foreach (FOpt opt in opts)
			{
				if (i++ > 0) w.Write("\n и ");
				opt.RenderText();
			}

			return w.ToString();
		}


		/// <summary>
		/// если опции указаны, то все они обязательны
		/// </summary>
		public bool HasEnabledNotFixedOptions()
		{
			foreach (FOpt opt in opts) if (opt.Enabled && !opt.Fixed && !opt.ID.ToLower().Equals("search")) return true;
			return false;
		}


		public string GetHtml()
		{
			w = new StringWriter();
			NormalizeOrder();

			int i = 0;
			foreach (FOpt opt in opts)
			{
				if (i++ > 0) w.Write("<br> и ");
				opt.RenderHtml();
			}

			return w.ToString();
		}


		public void RenderHelp(TextWriter w)
		{
			this.w = w;
			w.Write("<b>{0}</b><br>", this.GetType().Name);
			w.Write("<i>");
			RenderSqlSelectClause();
			w.Write("</i>");

			w.Write(@"
<br>
опции
<TABLE style=""font-family:Verdana;font-size:8pt;BORDER-COLLAPSE:collapse;"" border=""1"">
	<TR>
		<TD rowspan=""2"" align=""center"">Имя (имена), <i>описание</i></TD>
		<TD colspan=""2"" align=""center"">Флаги опции</TD>
		<TD colspan=""2"" align=""center"">Флаги элемента</TD>
	</TR>
	<TR>
		<TD align=""center""><i>default<i></TD>
		<TD align=""center"">изменяемые</TD>
		<TD align=""center""><i>default<i></TD>
		<TD align=""center"">изменяемые</TD>
	</TR>
");
			NormalizeOrder();

			foreach (FOpt opt in opts) opt.RenderHelp();

			w.Write("</TABLE>");
		}


		public DSO(DBModule module)
		{
			this.module = module;
		}


		public DSO(string connectionString)
		{
			this.module = new DBModule(connectionString);
		}

	}
}