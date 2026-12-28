namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// 
	/// </summary>
	public class RequiredWithValidator : IValidator
	{
		private KescoControl ct;


		public RequiredWithValidator( KescoControl ct )
		{
			this.ct = ct;
		}


		public bool Validate( KescoControl ctrl )
		{
			if( ct.Value.Length == 0 ) return true;
			return ctrl.Value.Length > 0;
		}
	}
}


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Validators
{
	public class RequiredOne : IValidator
	{
		private KescoControl[] ctrls;


		public bool Validate( KescoControl ctrl )
		{
			for( int i = 0; i < ctrls.Length; i++ )
				if( ctrls[ i ].Value.Length > 0 )
					return true;

			return false;
		}


		public RequiredOne( KescoControl[] ctrls )
		{
			this.ctrls = ctrls;
		}


		public RequiredOne( KescoControl ctrl0, KescoControl ctrl1 )
		{
			ctrls = new KescoControl[] {ctrl0, ctrl1};
		}

	}
}