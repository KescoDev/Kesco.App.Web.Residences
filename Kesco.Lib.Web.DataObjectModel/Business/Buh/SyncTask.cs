#if !CLEAR
using System;

namespace Kesco.Lib.Web.DataObjectModel.Business.Buh
{
	/// <summary>
	/// Summary description for BuhSyncTask.
	/// </summary>
	[Serializable]
	public class SyncTask
	{
		BuhItem buh;
		
		Exception ex;

		public Exception Ex
		{
			get{return ex;}
			set{ex=value;}
		}
		public BuhItem Buh
		{
			get{return buh;}
		}


		public SyncTask(BuhItem buh)
		{
			this.buh = buh;
		}
	}
}
#endif