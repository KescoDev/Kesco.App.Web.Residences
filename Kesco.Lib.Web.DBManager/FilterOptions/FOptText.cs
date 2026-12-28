using System.Collections;
using System.IO;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DBManager
{
	public class FOptText : FOpt
	{
		public static Regex wordPattern = new Regex("((?<=\")[^\"]+(?=\"))|[/0-9А-ЯA-Z_ЁŠŽÕÄÖÜÉÀÈÙÂÊÎÔÛÇËÏŸÆæŒœßŇñ]+", RegexOptions.IgnoreCase);
		protected MatchCollection words;
		private string text = "";

		public string Text
		{
			get { return text; }
			set { text = value; }
		}

		protected bool rl = false;

		private static Hashtable rlHt;
		private static Regex rlRegex;


		static FOptText()
		{
			rlHt = new Hashtable();
			rlHt.Add((char) 160, ' ');
			rlHt.Add('Ё', 'e');
			rlHt.Add('К', 'k');
			rlHt.Add('Е', 'e');
			rlHt.Add('Н', 'h');
			rlHt.Add('Х', 'x');
			rlHt.Add('В', 'b');
			rlHt.Add('А', 'a');
			rlHt.Add('Р', 'p');
			rlHt.Add('О', 'o');
			rlHt.Add('С', 'c');
			rlHt.Add('М', 'm');
			rlHt.Add('Т', 't');

			string pattern = "";
			foreach (char key in rlHt.Keys) pattern += key;

			rlRegex = new Regex("[" + pattern + "]", RegexOptions.IgnoreCase);
		}


		private static string rlEvaluator(Match m)
		{
			return rlHt[m.Value.ToUpper()[0]].ToString();
		}


		public static string ReplaceRusLat(string s)
		{
			return System.String.Format("Инвентаризация.dbo.fn_ReplaceRusLat(N'{0}')", s);
			// return rlRegex.Replace(s, new MatchEvaluator(rlEvaluator));
		}


		public static string SqlEscape(string s)
		{
			string chr9 = new string((char) 9, 1);
			string chr10 = new string((char) 10, 1);
			string chr13 = new string((char) 13, 1);
			string chr160 = new string((char) 160, 1);

			return s.Replace(chr9, " ").
				Replace(chr10, " ").
				Replace(chr13, " ").
				Replace(chr10, " ").
				Replace(chr160, " ").
				Replace("[", "[[]").
				Replace("_", "[_]").
				Replace("%", "[%]").
				Replace("'", "''");
		}


		public static string GetWords(string s, string wordPattern)
		{
			return GetWords(s, new Regex(wordPattern, RegexOptions.IgnoreCase));
		}


		public static string GetWords(string s, Regex wordPattern)
		{
			string k = "";
			MatchCollection m = wordPattern.Matches(s);
			for (int i = 0; i < m.Count; i++) k += (i > 0 ? " " : "") + m[i].Value;
			return k;
		}


		public string GetWords(string s)
		{
			return GetWords(s, wordPattern);
		}


		public override bool RenderSqlPrepClause()
		{
			if (!base.RenderSqlPrepClause()) return false;
			words = wordPattern.Matches(text);

			return words.Count > 0;
		}


		public override void RenderSqlWhereClause()
		{
			// пока по умолчанию ищем в начале слова
			if ((flags & FOptFlags.TextEquals) == FOptFlags.TextEquals)
				RenderSqlWhereClause_TextEquals();
			else if ((flags & FOptFlags.WordsContain) == FOptFlags.WordsContain)
				RenderSqlWhereClause_WordsContain();
			else
				RenderSqlWhereClause_WordsBeginWith();

			// все что в кавычках считается одним словом

			//	"xc -12 б" Анис
			//ищем каждое слово
			//ищем все слова
			//ReplaceRusLat
			//Заменяем символы
			//разделяем на слова

			//	" "+Колонка1+" "+Колонка2+" " LIKE WORD% | %WORD% TextMatchWholeWord //Искать слова начинающиеся с 
			//   AND | OR

			//разбивка по словам

			//foreach(Match m in wordPattern.Matches())
			//{
			//}
		}


		protected virtual void RenderSqlWhereClause_WordsBeginWith()
		{
			int n = words.Count;

			for (int i = 0; i < n; i++)
			{
				if (i > 0) ds.w.Write(" AND ");

				ds.w.Write("' '+");
				RenderSqlLValue();

				ds.w.Write(" LIKE N'% {0}%'", rl ? "' + " + ReplaceRusLat(SqlEscape(words[i].Value)) + " + '" : SqlEscape(words[i].Value));
			}
		}


		protected virtual void RenderSqlWhereClause_WordsContain()
		{
			int n = words.Count;

			for (int i = 0; i < n; i++)
			{
				if (i > 0) ds.w.Write(" AND ");

				RenderSqlLValue();

				ds.w.Write(" LIKE N'%{0}%'", rl ? "' + " + ReplaceRusLat(SqlEscape(words[i].Value)) + " + '" : SqlEscape(words[i].Value));
			}
		}


		private void RenderSqlWhereClause_TextEquals()
		{
			RenderSqlLValue();
			ds.w.Write("=N'{0}'", SqlEscape(text));
		}


		public void RenderPainted(TextWriter w, string s)
		{
			//надо как следует усложнить в зависимости от типа поиска

			foreach (Match word in wordPattern.Matches(text))
				foreach (Match m in Regex.Matches(s, word.Value, RegexOptions.IgnoreCase))
					s = Regex.Replace(s, m.Value, new MatchEvaluator(Paint), RegexOptions.IgnoreCase);
			w.Write(s);
		}


		private string Paint(Match m)
		{
			return "<span style='background-color:yellow'>" + m.Value + "</span>";
		}


		public FOptText(DSO ds, string id) : base(ds, id)
		{
			//this.flags=
		}
	}

}