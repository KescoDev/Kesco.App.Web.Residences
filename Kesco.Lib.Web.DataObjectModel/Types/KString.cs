using System;
using System.Text.RegularExpressions;
using System.Data;
namespace Kesco.Lib.Web.DataObjectModel.Types
{
	/// <summary>
	/// Summary description for String.
	/// </summary>
	public class KString:KType	
	{
		string s;

		
		public static string FromXmlString(string s)
		{
			return s;
		}
		public static string ToXmlString(string s)
		{
			return s;
		}

		public override string Xml
		{
			get
			{
				return null;
			}
			set
			{

			}
		}
		
		
		/// <summary>
		/// здесь опасные символы заменяются на esacpe последовательности используемые в SQL выражениях
		/// (аналог функции Инвентаризация.dbo.fn_ReplaceKeySymbols)
		/// </summary>
		public string SqlEscaped
		{
			get
			{
				string chr9=new string((char)9,1);
				string chr10=new string((char)10,1);
				string chr13=new string((char)13,1);
				string chr160=new string((char)160,1);
				
				return s.Replace(chr9," ").
					Replace(chr10," ").
					Replace(chr13," ").
					Replace(chr10," ").
					Replace(chr160," ").
					Replace("[","[[]").
					Replace("_","[_]").
					Replace("%","[%]").
					Replace("'","''");
				
				//	REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(@s, CHAR(9), ' '), CHAR(10), ' '), CHAR(13), ' '), CHAR(160), ' '), '[', '[[]'),'_','[_]'),'%','[%]'),'''','''''')	
				
				
				//SELECT Инвентаризация.dbo.fn_SplitWords(Инвентаризация.dbo.fn_ReplaceKeySymbols(@text))
			}
		}

		
		
		public string SqlLikeWords
		{
			get 
			{
				return "% "+Regex.Replace(SqlEscaped,"[ ]{1,}","% ").Trim()+"%";
			}
		}

		public override void Fill(System.Data.DataRow row)
		{
			if (isUndefined=row.IsNull(SqlColumnName)) return;
			s = (string)row[SqlColumnName];
		}

		
		



		
		public KString(string s):base("","",SqlDbType.Int,"")
		{
			this.s=s;
		}
		public KString():base("","",SqlDbType.Int,"")
		{
				
		}
	}
}
