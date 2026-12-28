using System.IO;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class SzOtg : Doc, IDso4Select
	{
		public override void RenderSqlWhereClauseEx( StringWriter w )
		{
			w.Write(@" T0.КодТипаДокумента={0}
AND NOT EXISTS(SELECT * FROM vwПозицииЗаявокНаОтгрузку ПЗО WHERE ПЗО.КодСлужебкиНаОтгрузку=T0.КодДокумента)
", Kesco.Lib.Web.DocTypes.DocType._SZ_OTG);
		}

	}
}
