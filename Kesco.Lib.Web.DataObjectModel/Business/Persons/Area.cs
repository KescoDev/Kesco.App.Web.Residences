using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	public class Area : Base
	{
		private string name;
        private string oksm;

		public const int RussiaID = 188;
		public const int KazahstanID = 185;


		public string Name
		{
			get
			{
				LoadIfDelayed();
				return name;
			}
		}

        public string OKSM
        {
            get
            {
                LoadIfDelayed();
                return oksm;
            }
        }

		public Area() : base()
		{
			connectionString = Kesco.Lib.Web.Config.Settings.DS_user;
		}


		public Area( int id ) : base( id )
		{
            connectionString = Kesco.Lib.Web.Config.Settings.DS_user;
		}

		#region DataBase

		protected override string FillFrom_Table
		{
			get { return "Инвентаризация.dbo.Территории"; }
		}

		protected override string ID_Field
		{
			get { return "КодТерритории"; }
		}

		private string nameField = "Территория";
        private string oksmField = "КодОКСМ";


		protected override void Fill( DataRow row )
		{
			base.Fill( row );
			this.name = row.IsNull( nameField ) ? "" : row[ nameField ].ToString();
            this.oksm = row.IsNull(oksmField) ? "" : row[oksmField].ToString();
		}

		#endregion
	}
}