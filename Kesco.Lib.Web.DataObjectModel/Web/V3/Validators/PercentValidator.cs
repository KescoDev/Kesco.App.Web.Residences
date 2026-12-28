using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for PercentValidator.
	/// </summary>
	public class PercentValidator : IValidator
	{
		public PercentValidator()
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

			//return res && ctrl.Value.Length!=0 && (ctrl.Value.Length>0 && int.Parse(ctrl.Value)>=0 && int.Parse(ctrl.Value)<=100);
			return res && (ctrl.Value.Length == 0 || (ctrl.Value.Length>0 && int.Parse(ctrl.Value)>=0 && int.Parse(ctrl.Value)<=100));
		}
	}
}
