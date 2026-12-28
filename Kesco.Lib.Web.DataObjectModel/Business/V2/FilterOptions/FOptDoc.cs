using System;
using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	/// <summary>
	/// Summary description for FOptDoc.
	/// </summary>
	
	public class FOptDoc:FOptEntity
	{
		protected override void GetItemsTextByIDs(string ids, DataTable dt)
		{
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(@" SELECT КодДокумента, ТипДокумента +
CASE НомерДокумента WHEN  '' THEN '' ELSE ' №' END +  НомерДокумента + 
CASE ДатаДокумента WHEN  NULL THEN '' ELSE ' от ' END +  Convert(varchar, ДатаДокумента,104)
FROM vwДокументы  INNER JOIN ТипыДокументов ON ТипыДокументов.КодТипаДокумента=vwДокументы.КодТипаДокумента
WHERE КодДокумента IN ("+ids+")",dt);
		}
		public FOptDoc(Kesco.Lib.Web.DBManager.DSO  ds, string id):base(ds,id)
		{
			
		}
	}

	
}
