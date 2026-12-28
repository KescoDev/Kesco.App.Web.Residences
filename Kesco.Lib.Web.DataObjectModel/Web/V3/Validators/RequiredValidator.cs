namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class RequiredValidator : IValidator
	{
		private KescoControl ctrlToValidate = null;


		public bool Validate( KescoControl ctrl )
		{
			if( ctrlToValidate != null ) ctrl = ctrlToValidate;

			return ctrl.Value.Trim().Length > 0;
		}


		public RequiredValidator()
		{
		}


		public RequiredValidator( KescoControl ctrlToValidate )
		{
			this.ctrlToValidate = ctrlToValidate;
		}
	}
}