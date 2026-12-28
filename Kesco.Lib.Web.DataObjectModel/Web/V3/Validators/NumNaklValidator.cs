using System.Text.RegularExpressions;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// 
	/// </summary>
	public class NumNaklValidator : IValidator
	{
		public NumNaklValidator()
		{
		}


		public bool Validate( KescoControl ctrl )
		{
			//'%[0-9][0-9][0-9][0-9][0-9][0-9]' OR PATINDEX('%[^0-9,A-z,Р-џ, ]%'
			//bool res = Regex.IsMatch(ctrl.Value,"(^[A-Za-zР-пр-џ]{2}\\d{6}$)|^\\d{6}$");
			bool res = Regex.IsMatch( ctrl.Value, "(^[A-Za-zР-пр-џ]*\\d{6}$)|^\\d{6}$" );

			return res && ctrl.Value.Trim().Length > 0;
		}
	}
}