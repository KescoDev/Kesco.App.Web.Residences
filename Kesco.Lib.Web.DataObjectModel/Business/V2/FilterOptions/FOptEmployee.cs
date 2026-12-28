using System;
using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	
	public class FOptEmployee:FOptEntity
	{
		protected override void GetItemsTextByIDs(string ids, DataTable dt)
		{
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT КодСотрудника, ФИО FROM Сотрудники WHERE КодСотрудника IN ("+ids+")",dt);
		}
		public FOptEmployee(Kesco.Lib.Web.DBManager.DSO  ds, string id):base(ds,id)
		{
			
		}
	}
}
