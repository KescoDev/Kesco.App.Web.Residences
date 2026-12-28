using System;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class NumValidator : IValidator
	{
		public NumValidator()
		{

		}
		
		public bool Validate( KescoControl ctrl )
		{
			string nm = ctrl.Value;
			bool res = true;

			foreach(char ch in nm.ToCharArray())
			{
				if(ch.Equals(',') || ch.Equals('.') || ch.Equals('-'))
				{
					res = false;
					break;
				}
			}

			return res;// && ctrl.Value.Length!=0;
		}
	}
}
