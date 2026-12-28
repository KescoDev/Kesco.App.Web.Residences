namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// 
	/// </summary>
	public class NumVagonValidator : IValidator
	{
		public bool Validate( KescoControl ctrl )
		{
			string nm = ctrl.Value;
			bool res = !( nm.Length != 8 || ( nm[ 0 ] != '5' && nm[ 0 ] != '6' && nm[ 0 ] != '7' ) );

			return res && ctrl.Value.Trim().Length > 0;
		}
	}
}