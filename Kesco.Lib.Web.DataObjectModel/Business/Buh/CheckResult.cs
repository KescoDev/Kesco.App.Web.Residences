#if !CLEAR
using System;

namespace Kesco.Lib.Web.DataObjectModel.Business.Buh
{
	/// <summary>
	/// Результат операции проверки наличия объекта во Внешней бухгалтерии
	/// </summary>
	[Serializable]
	public class CheckResult
	{
		BuhItem buh;
		bool isExists = false;
		Exception ex = null;

		public bool IsExists
		{
			get{return isExists;}
		}
		public Exception Ex
		{
			get{return ex;}
		}

		public BuhItem Buh
		{
			get{return buh;}
		}

	
		
		public CheckResult(BuhItem buh, bool isExists)
		{
			this.buh=buh;
			this.isExists=isExists;
			this.ex=null;
		}
		public CheckResult(BuhItem buh, Exception ex)
		{
			this.buh=buh;
			this.isExists=false;
			this.ex=ex;
		}
	}
}
#endif
