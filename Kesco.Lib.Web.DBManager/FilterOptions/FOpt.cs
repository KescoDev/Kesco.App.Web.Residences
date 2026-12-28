using System;
using System.Collections;
using System.Text.RegularExpressions;
using System.Xml;

namespace Kesco.Lib.Web.DBManager
{
	public abstract class FOpt
	{
		protected DSO ds;

		/// <summary>
		/// идентификатор опции
		/// </summary>
		private string id;

		/// <summary>
		/// краткое описание опции
		/// </summary>
		protected string description;
		public bool noClauseSQL_OnlyURL = false;

		private int order;
		protected bool is4User;
		protected bool is4Sql;

		/// <summary>
		/// Общие для опции флаги (в конструкторе устанавливаются флаги поумолчанию)
		/// </summary>
		protected FOptFlags flags;

		/// <summary>
		/// Маска флагов опции, которые может редактировать пользователь
		/// </summary>
		protected FOptFlags flagsMask;

		/// <summary>
		/// default значение флагов элемента опции
		/// </summary>
		protected FOptItemFlags itemFlagsDefault;

		/// <summary>
		/// Маска флагов элемента опции, которые может редактировать пользователь
		/// </summary>
		protected FOptItemFlags itemFlagsMask;

		/// <summary>
		/// Массив атомарных условий (элементов опции) поиска
		/// </summary>
		public ArrayList items = new ArrayList();

		/// <summary>
		/// Текущий элемент опции
		/// </summary>
		protected FOptItem curItem;

        public string SearchText
        {
            get;set;
        }
        public void SetSearchtext(string searchText)
        {
            SearchText = searchText;
        }

		private bool itemsTextRefreshRequired = true;

		#region ACCESSORS

		/// <summary>
		/// идентификатор опции (используется при генерации SQL запросов и для сохранения в XML)
		/// </summary>
		public string ID
		{
			get { return id; }
		}

		public int Order
		{
			get { return order; }
			set { order = value; }
		}

		/// <summary>
		/// краткое описание опции (используется в списках опций для выбора необходимой)
		/// </summary>
		public string Description
		{
			get { return description; }
		}

		public bool Is4User
		{
			get { return is4User; }
		}

		public bool Is4Sql
		{
			get { return is4Sql; }
		}

		/// <summary>
		/// ФЛАГИ
		/// </summary>
		public FOptItemFlags ItemFlagsDefault
		{
			get { return itemFlagsDefault; }
			set
			{
				FOptItemFlags changes = itemFlagsDefault ^ value;
				FOptItemFlags validChanges = changes & itemFlagsMask;
				FOptItemFlags invalidChanges = (changes | itemFlagsMask) ^ itemFlagsMask;

				if (invalidChanges != FOptItemFlags.None)
					throw new Exception("Устанавливаются или сбрасываются недопустимые флаги: " + invalidChanges.ToString() + "\nопция " + ID + ", свойство ItemFlagsDefault.");

				// применяем изменения проходящие через маску
				itemFlagsDefault ^= validChanges;
			}
		}

		public FOptFlags Flags
		{
			get { return flags; }
			set
			{
				FOptFlags changes = flags ^ value;
				FOptFlags validChanges = changes & flagsMask;
				FOptFlags invalidChanges = (changes | flagsMask) ^ flagsMask;

				if (invalidChanges != FOptFlags.None)
					throw new Exception("Устанавливаются или сбрасываются недопустимые флаги: " + invalidChanges.ToString() + "\nопция " + ID + ", свойство Flags.");

				// применяем изменения проходящие через маску
				flags ^= validChanges;
			}
		}


		/// <summary>
		/// говорит о том, что опция зафиксированна и не может быть изменена
		/// </summary>
		public bool Fixed
		{
			get { return (flags & FOptFlags.Fixed) == FOptFlags.Fixed; }
			set
			{
				if (value) Flags |= FOptFlags.Fixed;
				else if (Fixed) Flags ^= FOptFlags.Fixed;
			}
		}

		public bool Enabled
		{
			get { return (flags & FOptFlags.Enabled) == FOptFlags.Enabled; }
			set
			{
				if (value) Flags |= FOptFlags.Enabled;
				else if (Enabled) Flags ^= FOptFlags.Enabled;
			}
		}

		public bool Inverse
		{
			get { return (flags & FOptFlags.Inverse) == FOptFlags.Inverse; }
			set
			{
				if (value) Flags |= FOptFlags.Inverse;
				else if (Inverse) Flags ^= FOptFlags.Inverse;
			}
		}

		public bool MatchAnyItem
		{
			get { return (flags & FOptFlags.MatchAnyItem) == FOptFlags.MatchAnyItem; }
			set
			{
				if (value) Flags |= FOptFlags.MatchAnyItem;
				else if (MatchAnyItem) Flags ^= FOptFlags.MatchAnyItem;
			}
		}


		public void MoveLast()
		{
			order = 1000;
			ds.NormalizeOrder();
		}


		public void MoveFirst()
		{
			order = -1000;
			ds.NormalizeOrder();
		}

		#endregion

		public virtual void GetIDs(string[] ids, ref int i)
		{
			ids[i++] = id;
		}

		#region SQL

		public virtual bool RenderSqlPrepClause()
		{
			return Enabled;
		}


		/// <summary>
		/// Вывод условия (группы условий) в части WHERE SQL выражения
		/// </summary>
		public virtual void RenderSqlWhereClause()
		{
			if (Inverse) ds.w.Write(" NOT (");
			RenderSqlWhereClauseItems();
			if (Inverse) ds.w.Write(")");
		}


		/// <summary>
		/// Вывод группы условий
		/// </summary>
		protected void RenderSqlWhereClauseItems()
		{
			if (noClauseSQL_OnlyURL) return;

			int n = items.Count;
			for (int i = 0; i < n; i++)
			{
				curItem = (FOptItem) items[i];

				if (i > 0)
					ds.w.Write(MatchAnyItem ? " OR " : " AND ");
				if (n > 1) ds.w.Write("(");

				RenderSqlWhereClauseItem();

				if (n > 1) ds.w.Write(")");
			}
		}


		/// <summary>
		/// Вывод атомарного условия
		/// </summary>
		protected virtual void RenderSqlWhereClauseItem()
		{
			RenderSqlLValue();
			RenderLessEqualsMore();
			RenderSqlRValue();
		}


		/// <summary>
		/// Вывод левой части атомарного условия
		/// </summary>
		protected virtual void RenderSqlLValue()
		{
		}


		/// <summary>
		/// Вывод правой части атомарного условия
		/// </summary>
		protected virtual void RenderSqlRValue()
		{
		}


		/// <summary>
		/// Вывод средней части атомарного условия (опрератора сравнения)
		/// </summary>
		protected void RenderLessEqualsMore()
		{
			bool l = (curItem.flags & FOptItemFlags.Less) == FOptItemFlags.Less;
			bool m = (curItem.flags & FOptItemFlags.More) == FOptItemFlags.More;
			bool e = (curItem.flags & FOptItemFlags.Equals) == FOptItemFlags.Equals;

			if ((l & m & e) || (!l & !m & !e)) throw new Exception("Ошибочно установлены флаги элемента опции поиска '" + ID + "' - " + flags.ToString());

			if (l) ds.w.Write("<");
			if (m) ds.w.Write(">");
			if (e) ds.w.Write("=");
		}

		#endregion

		#region XML

		public virtual void SaveToXmlElement(XmlElement el)
		{
			el.SetAttribute("id", ID);
			el.SetAttribute("flags", ((int) flags).ToString());
			el.SetAttribute("order", order.ToString());

			XmlElement elIt;
			foreach (FOptItem item in items)
			{
				el.AppendChild(elIt = el.OwnerDocument.CreateElement("Item"));
				elIt.SetAttribute("value", item.value);
				elIt.SetAttribute("flags", ((int) item.flags).ToString());
			}
		}


		public virtual void LoadFromXmlElement(XmlElement el)
		{
			flags = (FOptFlags) int.Parse(el.GetAttribute("flags"));

			items.Clear();
			foreach (XmlElement elIt in el.SelectNodes("Item"))
				Add(elIt.GetAttribute("value"),
				    (FOptItemFlags) int.Parse(elIt.GetAttribute("flags")),
				    false, true);
		}

		#endregion

		#region URL

		protected virtual string GetUrlParameter()
		{
			return "";
		}


		protected virtual void SetUrlParameter(string parameter)
		{
		}


		public virtual void SaveToUrl(ref string url)
		{
			Match m = Regex.Match(url, "(\\?|&|^)" + id + "=([^&]{0,})(&|$)");
			if (m.Success) url.Remove(m.Groups[1].Length, m.Value.Length - m.Groups[1].Length);

			string s = id + "=";
			for (int i = 0; i < items.Count; i++)
			{
				if (i > 0) s += ",";
				s += ((FOptItem) items[i]).value;
				s += ":";
				s += (int) ((FOptItem) items[i]).flags;
			}
			s += ";" + (int) flags;
			url += "&" + s;
		}


		protected virtual void SaveToUrl2(ref string url, string key)
		{
			Match m = Regex.Match(url, "(\\?|&|^)(_?)" + key + "=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
			if (m.Success) url = url.Remove(m.Groups[2].Index, m.Value.Length - m.Groups[1].Length);

			string s = "";
			s += Fixed ? "" : "_";
			s += key;
			s += "=";
			s += Inverse ? "0" : "1";
			url += "&" + s;
		}


		public virtual void LoadFromUrl(string url)
		{
			Enabled = false;

			Match m = Regex.Match(url, "(\\?|&|^)" + id + "=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
			if (!m.Success) return;

			string[] s;
			string[] p;
			s = m.Groups[2].Value.Split(';');
			if (s.Length != 2) return;

			Flags = (FOptFlags) int.Parse(s[1]);

			s = s[0].Split(',');
			for (int i = 0; i < s.Length; i++)
			{
				p = s[i].Split(':');
				if (p.Length != 2) continue;
				Add(p[0], (FOptItemFlags) int.Parse(p[1]), false, true);
			}
		}


        protected void SaveParameterToUrl(ref string url, string key, string val, bool fx)
        {
            Match m = Regex.Match(url, "(\\?|&|^)_?" + key + "=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
            if (m.Success) url = url.Remove(m.Index + 1, m.Value.Length - (m.Index + 1));

            if (!Regex.IsMatch(url, "(\\?|&);"))
                if (url.IndexOf('?') > 0) url += "&";
                else url += "?";

            if (!fx) url += "_";
            url += key + "=" + val;
        }
		#endregion

		protected virtual void RenderTextItems()
		{
		}


		protected virtual void RenderTextItem()
		{
		}


		public virtual void RenderShortText()
		{
		}


		protected virtual void RenderShortTextItems()
		{
			foreach (FOptItem item in items)
			{
				curItem = item;
				RenderShortTextItem();
			}
		}


		protected virtual void RenderShortTextItem()
		{
		}


		public virtual void RenderText()
		{
		}


		public virtual void RenderHtml()
		{
			if (itemsTextRefreshRequired) RefreshItemsText();
			ds.w.Write("[");
			if (!Fixed)
			{
				ds.w.Write("<A href=\"#");
				RenderHtmlLinkHref();
				ds.w.Write("\">");
			}

			int n = items.Count;
			if (n == 0) ds.w.Write("выбрать");
			else
			{
				for (int i = 0; i < n; i++)
				{
					if (i > 0) ds.w.Write(MatchAnyItem ? " или " : " и ");
					ds.w.Write("<i>");
					RenderItemText();
					ds.w.Write("</i>");
				}
			}

			if (!Fixed) ds.w.Write("</A>");
			ds.w.Write("]");
		}


		protected virtual void RenderItemText()
		{
			ds.w.Write(curItem.value);
		}


		protected virtual void RenderHtmlLinkHref()
		{
			ds.w.Write(id);
		}


		protected virtual void RenderHtmlEmptyListText()
		{
			ds.w.Write("выбрать");
		}


		protected virtual void RefreshItemsText()
		{
		}


		public int Count
		{
			get { return items.Count; }
		}


		public string GetItemValue(int index)
		{
			if (index >= items.Count) return null;
			return ((FOptItem) items[index]).value;
		}


		public void Clear()
		{
			items.Clear();
		}


		protected void Set(string value, FOptItemFlags flags)
		{
			items.Clear();
			Add(value, flags, true, true);
		}


		protected virtual void Add(string value, FOptItemFlags flags, bool throwOnError, bool checkTypeValue)
		{
		}


		public virtual void Add(string value, FOptItemFlags flags)
		{
			FOptItem item;
			for (int i = items.Count - 1; i >= 0; i--)
			{
				item = (FOptItem) items[i];
				if (item.value.Equals(value))
					items.RemoveAt(i);
			}
			items.Add(new FOptItem(value, flags));
		}


		protected bool AssignItemsFlags(ref FOptItemFlags flags, bool throwOnError)
		{
			FOptItemFlags changes = itemFlagsDefault ^ flags;
			FOptItemFlags validChanges = changes & itemFlagsMask;
			FOptItemFlags invalidChanges = (changes | itemFlagsMask) ^ itemFlagsMask;

			// проверяем флаги, которые устанавливаются или сбрасываются
			if (throwOnError && (invalidChanges != FOptItemFlags.None))
				throw new Exception("При добавлении элемента в опцию " + ID + " устанавливаются или сбрасываются недопустимые флаги: " + invalidChanges.ToString() + ".");

			// применяем пользовательские изменения к itemFlagsDefault
			flags = itemFlagsDefault ^ validChanges;

			if ((flags & (FOptItemFlags.Less | FOptItemFlags.EqualsOrMore)) == (FOptItemFlags.Less | FOptItemFlags.EqualsOrMore))
				throw new Exception("Недопустимо одновременное применение флагов: Less,More и Equals\nДобавление элемента в опцию " + ID + " .");

			if (flags == FOptItemFlags.None)
				throw new Exception("Необходимо указать хотя бы один флаг.\nДобавление элемента в опцию " + ID + " .");

			return true;
		}

		#region HELP

		public void RenderHelp()
		{
			ds.w.Write("<TR><TD valign=\"top\">");
			int n = 0;
			string[] ids = new string[10];
			GetIDs(ids, ref n);
			for (int i = 0; i < n; i++)
			{
				if (i == 0) ds.w.Write("<b>");
				else ds.w.Write(", ");
				ds.w.Write(ids[i]);
				if (i == 0) ds.w.Write("</b>");
			}
			ds.w.Write("<DIV style=\"color:gray;\"><I>");
			ds.w.Write(description);
			RenderHelpComment();
			ds.w.Write("</I></DIV>");
			ds.w.Write("</TD><TD valign=\"top\"><I>");
			RenderHelpFlags(flags);
			ds.w.Write("</I></TD><TD valign=\"top\">");
			RenderHelpFlags(flagsMask);
			ds.w.Write("</TD><TD valign=\"top\"><I>");
			RenderHelpItemFlags(itemFlagsDefault);

			ds.w.Write("</I></TD><TD valign=\"top\">");

			RenderHelpItemFlags(itemFlagsMask);
			ds.w.Write("</TD></TR>");
		}


		public void RenderHelpFlags(FOptFlags flags)
		{
			int i = 0;
			if ((flags & FOptFlags.Enabled) == FOptFlags.Enabled)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("Enabled");
			}
			if ((flags & FOptFlags.Fixed) == FOptFlags.Fixed)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("Fixed");
			}
			if ((flags & FOptFlags.Inverse) == FOptFlags.Inverse)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("Inverse");
			}
			if ((flags & FOptFlags.MatchAnyItem) == FOptFlags.MatchAnyItem)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("MatchAnyItem");
			}
		}


		public void RenderHelpItemFlags(FOptItemFlags flags)
		{
			int i = 0;

			if ((flags & FOptItemFlags.IsNull) == FOptItemFlags.IsNull)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("IsNull");
			}
			if ((flags & FOptItemFlags.Less) == FOptItemFlags.Less)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("Less");
			}
			if ((flags & FOptItemFlags.More) == FOptItemFlags.More)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("More");
			}
			if ((flags & FOptItemFlags.Equals) == FOptItemFlags.Equals)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("Equals");
			}
			if ((flags & FOptItemFlags.EqualsOrLess) == FOptItemFlags.EqualsOrLess)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("EqualsOrLess");
			}
			if ((flags & FOptItemFlags.EqualsOrMore) == FOptItemFlags.EqualsOrMore)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("EqualsOrMore");
			}
			if ((flags & FOptItemFlags.NotEquals) == FOptItemFlags.NotEquals)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("NotEquals");
			}

			if ((flags & FOptItemFlags.ChildOf) == FOptItemFlags.ChildOf)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("ChildOf");
			}
			if ((flags & FOptItemFlags.DirectChildOf) == FOptItemFlags.DirectChildOf)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("DirectChildOf");
			}
			if ((flags & FOptItemFlags.ParentOf) == FOptItemFlags.ParentOf)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("ParentOf");
			}
			if ((flags & FOptItemFlags.DirectParentOf) == FOptItemFlags.DirectParentOf)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("DirectParentOf");
			}

			if ((flags & FOptItemFlags.SameAs) == FOptItemFlags.SameAs)
			{
				if (i++ > 0) ds.w.Write("<BR>");
				ds.w.Write("SameAs");
			}

		}


		public virtual void RenderHelpComment()
		{
		}

		#endregion

		public FOpt(DSO ds, string id)
		{
			this.ds = ds;
			this.flags = FOptFlags.None;

			this.id = id;

			this.noClauseSQL_OnlyURL = false;
			this.description = "";
			this.is4Sql = true;
			this.is4User = true;

			this.order = ds.opts.Count;
			ds.opts.Add(this);
		}
	}
}