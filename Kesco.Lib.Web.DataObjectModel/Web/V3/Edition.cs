using System;
using System.Web.UI;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class Edition : KescoControl
	{
		private string editor = "";
		private string edited = "";

		public object EditorV3Value
		{
			set
			{
				if( value != DBNull.Value )
				{
					try
					{
						Kesco.Lib.Web.Corporate.Employee empl = new Kesco.Lib.Web.Corporate.Employee( value.ToString() );
						editor = empl.UserName(true);
					}
					catch
					{
						editor = "#" + (int) value;
					}
				}
			}
		}

		public object EditedV3Value
		{
			set
			{
				if( value != DBNull.Value )
				{
					// TO DO: приведение к локальному времени делается на клиенте, а не тут.
					// не могу поменять т.к. свойство может использоваться в коде - скрипт сюда выводить нельзя
					edited = Page.ToClientLocalTime( (DateTime) value ).ToString( "dd.MM.yyyy HH:mm:ss" );
				}
			}
		}


		protected override void Render( HtmlTextWriter writer )
		{
			writer.Write( editor + " " + edited );
		}


		public Edition()
		{
			// TODO: Add constructor logic here
		}
	}
}