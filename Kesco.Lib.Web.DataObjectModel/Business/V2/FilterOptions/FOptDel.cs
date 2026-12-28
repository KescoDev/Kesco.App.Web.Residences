using System;
using System.Collections;
using System.Text.RegularExpressions;
using System.Xml;
using Kesco.Lib.Web.Corporate;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	/// <summary>
	/// Summary description for FOptDel.
	/// </summary>
	public class FOptDel : Kesco.Lib.Web.DBManager.FOpt
	{
		
		public bool IsRusLocal
		{
			get
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				if( p._CurrentEmployee.Length == 0 || p.CurrentEmployee.Unavailable ) return false;
				return p.CurrentEmployee._Language.Equals( "ru" );
			}
		}

		public int CurrentEmployeeID
		{
			get
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				return int.Parse( p._CurrentEmployee );
			}
		}

		public FOptDel(Kesco.Lib.Web.DBManager.DSO  ds, string id):base(ds,id)
		{
		
		}



	}
}
