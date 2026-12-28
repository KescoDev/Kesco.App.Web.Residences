
using System;

namespace Kesco.Lib.Web.DataObjectModel
{
	/// <summary>
	/// Summary description for LocalObject.
	/// </summary>
	public class LocalObject
	{
		public LocalObject()
		{
		}

		public static TimeSpan GetTimeDiff()
		{
			DateTime curDate = DateTime.Now;
			return curDate - curDate.ToUniversalTime();
		}
	}
}
