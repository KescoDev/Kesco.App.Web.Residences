using System;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DataObjectModel.Data
{
	/// <summary>
	/// Summary description for Replacer.
	/// </summary>
	public class Replacer
	{
		public static string ReplaceRusLat(string source)
		{
			source = Regex.Replace(source, "[® ≈Õ’¬¿–Œ—Ã“]{1}", new MatchEvaluator(SymbolReplace), RegexOptions.IgnoreCase);
			//source = ReplaceExtSymbols(source);
			return source;
		}

		public static string ReplaceExtSymbols(string source)
		{
			return Regex.Replace(source, "[" + Regex.Escape("\t\r\n-'\"([{,;!?:.") + "]{1,}", " ", RegexOptions.IgnoreCase);
		}

		private static string SymbolReplace(Match m)
		{
			switch(m.Groups[0].Value.ToUpper())
			{
				case "®":
					return "e";
				case " ":
					return "k";
				case "≈":
					return "e";
				case "Õ":
					return "h";
				case "’":
					return "x";
				case "¬":
					return "b";
				case "¿":
					return "a";
				case "–":
					return "p";
				case "Œ":
					return "o";
				case "—":
					return "c";
				case "Ã":
					return "m";
				case "“":
					return "t";
				default:
					return m.Groups[0].Value;
			}
		}
	}
}