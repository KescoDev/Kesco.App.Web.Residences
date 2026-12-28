using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoTelNumber : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодТелефонногоНомера" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код телефонного номера";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		public class SearchTextOption : FOptText
		{
			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ||
					Text.Equals( "" )
					) return false;

				if( !Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( @"
		declare @ter nvarchar(100)
		SET @ter=dbo.fn_ReplaceRusLat(dbo.fn_ReplaceKeySymbols(N'{0}'))
		", SqlEscape( Text ) );

				return true;
			}


			public override void RenderSqlWhereClause()
			{
				
				if( Regex.IsMatch( Text, "^\\d+$" ) ) //если только цифры то ищем по телефонному номеру
					ds.w.Write( @"
						(
							T0.ПолныйНомер like '{0}%'
						)", SqlEscape( Text ) );
				else
					ds.w.Write( @"
						(
							dbo.fn_ReplaceRusLat(ISNULL(Сотрудники.ФИО, T0.Подключено)) LIKE '%'+@ter+'%'
						)" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Розетка";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		
		public class MasterOption : FOpt
		{
			private string id2 = "InvTelMaster";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write( string.Format(" T0.Ведущий IS {0} NULL", ( Inverse )?"NOT":""));
			}


			public MasterOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				description = "Телефонный номер - ведущий";

				flags = FOptFlags.None;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.None;
				itemFlagsMask = FOptItemFlags.None;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private MasterOption master;

		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public MasterOption Master
		{
			get { return master; }
		}


//--------------------------------------------------
		private string mainNumber = "";
		private int location = 0, employee = 0, typeEquipment = 0, equipment = 0;

		public int Location
		{
			set { location = value; }
			get { return location; }
		}

		public int Employee
		{
			set { employee = value; }
			get { return employee; }
		}

		public int TypeEquipment
		{
			set { typeEquipment = value; }
			get { return typeEquipment; }
		}

		public int Equipment
		{
			set { equipment = value; }
			get { return equipment; }
		}

		/// <summary>
		/// Код основного номера
		/// </summary>
		public string MainNumber
		{
			get { return mainNumber.Length == 0 ? "null" : mainNumber; }
			set { mainNumber = value; }
		}

		public bool NameIsDescriptionATS { get; set; }

		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );

			w.Write( @" T0.*,ISNULL(Сотрудники.ФИО+ISNULL(' ('+NULLIF(Подключено,'')+')',''),Подключено) Абонент FROM vwТелефонныеНомера T0 
						LEFT JOIN Сотрудники ON Сотрудники.КодСотрудника = T0.КодСотрудника" );

//			w.WriteLine(@" T0.КодТелефонногоНомера,T0.ПолныйНомер+' '+ ISNULL(Сотрудники.ФИО+ISNULL(' ('+NULLIF(Подключено,'')+')',''),Подключено)  ТелефонныйНомерФИО
//						 FROM vwТелефонныеНомераИзменение T0
//						 LEFT JOIN Сотрудники ON Сотрудники.КодСотрудника = T0.КодСотрудника"
//);
//			w.WriteLine(@" T0.КодТелефонногоНомера,T0.ТелефонныйНомер+' '+T0.Абонент ТелефонныйНомерФИО
//						   FROM fn_СписокНомеровДляТелАппаратов({0},{1},{2}) T0",Location,Employee,TypeEquipment);
		}


		public override string GetID( DataRow row )
		{
			return row[ "КодТелефонногоНомера" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			if (NameIsDescriptionATS)
				return (row.IsNull( "ОписаниеАТС" ) ? "" : (string.IsNullOrEmpty(row["ОписаниеАТС"].ToString()) ? row["Подключено"].ToString(): row["ОписаниеАТС"].ToString()));
			return row.IsNull("Абонент") ? "" : (string)row["Абонент"];
		}


		public DsoTelNumber() : base( Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
			master = new MasterOption( this, "master" );
		}
	}
}