using System;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DBManager
{
	/// <summary>
	/// Summary description for FOptFloat.
	/// </summary>
	public class FOptFloat : FOpt
	{
		protected override void RenderSqlWhereClauseItem()
		{
			RenderSqlLValue();
			if ((curItem.flags & FOptItemFlags.IsNull) == FOptItemFlags.IsNull)
				ds.w.Write(" IS NULL");
			else
			{
				RenderLessEqualsMore();
				ds.w.Write(curItem.value);
			}
		}

		public void Set(decimal value)
		{
			Set(value, itemFlagsDefault);
		}

		public void Set(decimal value, FOptItemFlags flags)
		{
			Set(value.ToString(), flags);
		}

		public void Add(decimal value)
		{
			Add(value, itemFlagsDefault);
		}

		public void Add(decimal value, FOptItemFlags flags)
		{
			Add(value.ToString(), flags, true, true);
		}

		protected override void Add(string value, FOptItemFlags flags, bool throwOnError, bool checkTypeValue)
		{
			if (!AssignItemsFlags(ref flags, throwOnError)) return;

			if ((flags & FOptItemFlags.IsNull) == FOptItemFlags.IsNull)
			{
				Add("", flags);
				return;
			}

			Match m = Regex.Match(value, "^(-?)(\\d+)[.,]?(\\d*)$");
			if (!m.Success)
			{
				if (throwOnError) throw new Exception("Некорректно указано значение элемента опции поиска '" + ID + "'");
				else return;
			}
			string s = "";
			if (m.Groups[1].Success) s += "-";
			s += Regex.Replace(m.Groups[2].Value, "^(0+)(\\d+)$", "$2");
			if (m.Groups[3].Success)
			{
				s += ".";
				s += Regex.Replace(m.Groups[3].Value, "^(\\d+)(0+)$", "$1", RegexOptions.RightToLeft);
			}
			Add(s, flags);

		}


		public FOptFloat(DSO ds, string id) : base(ds, id)
		{
			flags = FOptFlags.None;
			flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse | FOptFlags.MatchAnyItem;
			itemFlagsDefault = FOptItemFlags.Equals;
			itemFlagsMask = FOptItemFlags.IsNull | FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;

		}
	}
}