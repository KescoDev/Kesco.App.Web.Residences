namespace Kesco.Lib.Web.DataObjectModel.Business.Documents
{
	/// <summary>
	/// Изображение документа
	/// </summary>
	public class DocumentImage:Base
	{
		public DocumentImage(int id):base(id)
		{
		}

		#region DB
		protected override string FillFrom_Table
		{
			get
			{
				return "";
			}
		}
		protected override string ID_Field
		{
			get
			{
				return "";
			}
		}


		#endregion
	}
}
