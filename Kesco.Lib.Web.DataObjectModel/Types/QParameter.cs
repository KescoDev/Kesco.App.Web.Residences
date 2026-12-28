namespace Kesco.Lib.Web.DataObjectModel.Types
{
	/// <summary>
	/// Summary description for QParameter.
	/// </summary>
	public abstract class QParameter
	{
		bool @fixed;

		/// <summary>
		/// параметр без подчеркивания (обязательный)
		/// </summary>
		public bool Fixed
		{
			get{return @fixed;}
			set{@fixed=value;}
		}
		
		
		public QParameter()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
