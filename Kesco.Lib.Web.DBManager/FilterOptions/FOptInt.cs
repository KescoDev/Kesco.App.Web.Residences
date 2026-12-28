using System;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DBManager
{
	/// <summary>
	/// 
	/// </summary>
	public class FOptInt : FOpt
	{
        protected bool IsChar = false;
		protected void RenderCSVList()
		{
			int n = 0;
			foreach (FOptItem item in items)
			{
				if (item.IsNull) continue;
				if (n > 0) ds.w.Write(",");
				ds.w.Write(item.value);
				n++;
			}
		}


		protected string RenderCSVList_()
		{
			int n = 0;
			string _ret = "";
			foreach (FOptItem item in items)
			{
				if (item.IsNull) continue;
				if (n > 0) _ret += ",";
				_ret += item.value;
				n++;
			}

			return _ret;
		}


		public override bool RenderSqlPrepClause()
		{
			if (!base.RenderSqlPrepClause()) return false;

			return items.Count > 0;
		}


		protected override void RenderSqlWhereClauseItem()
		{
			RenderSqlLValue();
			if ((curItem.flags & FOptItemFlags.IsNull) == FOptItemFlags.IsNull)
				ds.w.Write(" IS NULL");
			else
			{
				RenderLessEqualsMore();                
                if (IsChar)                
                    ds.w.Write("'" + curItem.value + "'");                
                else
				    ds.w.Write(curItem.value);
			}
			RenderSqlRValue();
		}


		public void Set(int value)
		{
			Set(value, itemFlagsDefault);
		}


		public void Set(int value, FOptItemFlags flags)
		{
			Set(value.ToString(), flags);
		}


		public void Add(int value)
		{
			Add(value, itemFlagsDefault);
		}


		public void Add(int value, FOptItemFlags flags)
		{
			Add(value.ToString(), flags, true, true);
		}


		public void Add(string value)
		{
			Add(value, itemFlagsDefault, true, true);
		}

        public void Add(string value, bool checkTypeValue)
        {
            Add(value, itemFlagsDefault, true, checkTypeValue);
        }

        public void Add(string value, FOptItemFlags flags, bool throwOnError)
        {

            Add(value, itemFlagsDefault, true, true);
        }


        protected override void Add(string value, FOptItemFlags flags, bool throwOnError, bool checkTypeValue)
		{
			if (!AssignItemsFlags(ref flags, throwOnError)) return;

			if ((flags & FOptItemFlags.IsNull) == FOptItemFlags.IsNull)
			{
				Add("", flags);
				return;
			}

            if (checkTypeValue)
            {
                Match m = Regex.Match(value, "^(-?)(\\d+)$");
                if (!m.Success)
                {
                    if (throwOnError) throw new Exception("Некорректно указано значение элемента опции поиска '" + ID + "'");
                    else return;
                }
                Add(m.Value, flags);
            }
            else
                Add(value, flags);
			
		}


		protected virtual bool IsFixed(string url)
		{
			return Fixed;
		}

        protected void SaveToUrl2Inv(ref string url, string key)
        {
            Match m = Regex.Match(url, "(\\?|&|^)(_?)" + key + "=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
            if (m.Success) url = url.Remove(m.Groups[2].Index, m.Value.Length - m.Groups[1].Length);

            string s = "";
            s += (IsFixed(url)) ? "" : "_";
            s += key;
            s += "=";
            
            for (int i = 0; i < items.Count; i++)
            {
                if (i > 0) s += ",";
                if ((((FOptItem)items[i]).flags & FOptItemFlags.EqualsOrLess) == FOptItemFlags.EqualsOrLess) 
                    s += ";";

                s += ((FOptItem)items[i]).value;
            }
            url += "&" + s;
        }

        protected override void SaveToUrl2(ref string url, string key)
		{
			Match m = Regex.Match(url, "(\\?|&|^)(_?)" + key + "=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
			if (m.Success) url = url.Remove(m.Groups[2].Index, m.Value.Length - m.Groups[1].Length);

			string s = "";
			s += (IsFixed(url)) ? "" : "_";
			s += key;
            s += "=";
          
            for (int i = 0; i < items.Count; i++)
			{
				if (i > 0) s += ",";
				s += ((FOptItem) items[i]).value;
			}
			url += "&" + s;
		}


		protected void LoadFromUrl2(string url, string key)
		{
			Enabled = false;
			Match m = Regex.Match(url, "(\\?|&|^)(_)" + key + "=(\\d+)(&|$)", RegexOptions.IgnoreCase);
			if (!m.Success) return;

			Set(int.Parse(m.Groups[3].Value));
			Fixed = (m.Groups[2].Length == 0);
			Enabled = true;

		}


		public FOptInt(DSO ds, string id) : base(ds, id)
		{
			flags = FOptFlags.None;
			flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse | FOptFlags.MatchAnyItem;
			itemFlagsDefault = FOptItemFlags.Equals;
			itemFlagsMask = FOptItemFlags.IsNull | FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
		}
	}
}