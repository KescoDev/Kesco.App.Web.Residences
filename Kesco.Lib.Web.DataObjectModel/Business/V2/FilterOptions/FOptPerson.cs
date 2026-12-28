using System;
using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	
	public class FOptPerson:FOptEntity
	{
		protected override void GetItemsTextByIDs(string ids, DataTable dt)
		{
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT КодЛица, Кличка FROM vwЛица (nolock) WHERE КодЛица IN ("+ids+")",dt);
		}
		public FOptPerson(Kesco.Lib.Web.DBManager.DSO  ds, string id):base(ds,id)
		{
			
		}
	}
}
