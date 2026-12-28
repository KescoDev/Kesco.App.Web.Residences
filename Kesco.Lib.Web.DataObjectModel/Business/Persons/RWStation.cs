using System;
using System.Data;
using System.Data.SqlClient;

namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	public class RWStation : Base
	{
		/// <summary>
		/// название станции
		/// </summary>
		private string name;
		/// <summary>
		/// название дороги
		/// </summary>
		private string railWay;


		public string Name
		{
			get
			{
				LoadIfDelayed();
				return name;
			}
		}

		public string RailWay
		{
			get
			{
				LoadIfDelayed();
				return railWay;
			}
		}

		public string FullName
		{
			get { return "(" + ID.ToString().PadLeft( 6, '0' ) + ") " + Name + " - " + RailWay + " ж.д."; }
		}

		#region Fields mapping

		protected override string FillFrom_Table
		{
			get { return "dbo.[СтанцииЖД]"; }
		}


		protected override string ID_Field
		{
			get { return "КодМПС"; }
		}

		#endregion

		protected override void Load()
		{
			DataTable dt = new DataTable();

			SqlDataAdapter da = new SqlDataAdapter( @"
SELECT КодМПС,СтанцияЖД Станция, ЖелезнаяДорога
FROM dbo.[СтанцииЖД] Станции INNER JOIN dbo.[ЖелезныеДороги] Дороги ON Станции.КодЖелезнойДороги=Дороги.КодЖелезнойДороги
WHERE КодМПС=" + ID, Kesco.Lib.Web.Config.Settings.DS_person );
			try
			{
				da.Fill( dt );
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}

			if( dt.Rows.Count != 1 ) state = States.LoadFailed;
			else Fill( dt.Rows[ 0 ] );
		}


		protected override void Fill( DataRow row )
		{
			name = (string) row[ "Станция" ];
			railWay = (string) row[ "ЖелезнаяДорога" ];
		}


		public RWStation( int id ) : base( id )
		{
		}

	}
}