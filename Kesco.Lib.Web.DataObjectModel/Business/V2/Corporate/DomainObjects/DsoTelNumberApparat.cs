using System;
using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoTelNumberApparat : Kesco.Lib.Web.DBManager.DSO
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
		declare @txt nvarchar(100)
		SET @txt= dbo.fn_ReplaceKeySymbols(N'{0}')
		", SqlEscape( Text ) );
				//SET @txt=dbo.fn_ReplaceRusLat(dbo.fn_ReplaceKeySymbols(N'{0}'))
				return true;
			}


			public override void RenderSqlWhereClause()
			{
				if( Regex.IsMatch( Text, "^\\d+$" ) ) //если только цифры то ищем по телефонному номеру
					ds.w.Write( @"( T0.ПолныйНомер like '{0}%' )", SqlEscape( Text ) );
				else
					ds.w.Write( @"(	T0.Абонент LIKE @txt+'%' )" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Розетка";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class LocationOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private string id2 = "fLocation";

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


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}

		
			public LocationOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "fLocation";
				noClauseSQL_OnlyURL = true;
				

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
			}
		}

		public class EmployeeOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private string id2 = "fEmployee";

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


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}

		
			public EmployeeOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "fEmployee";
				noClauseSQL_OnlyURL = true;

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
			}
		}

		public class TypeEquipmentOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private string id2 = "fTypeEquipment";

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


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}

		
			public TypeEquipmentOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "fTypeEquipment";
				noClauseSQL_OnlyURL = true;

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
			}
		}

		public class MainNumberOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private string id2 = "fMainNumber";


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


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}

		
			public MainNumberOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "fMainNumber";
				noClauseSQL_OnlyURL = true;

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
			}
		}

		public class EquipmentOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private string id2 = "fEquipment";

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


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}

		
			public EquipmentOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "fEquipment";
				noClauseSQL_OnlyURL = true;

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
			}
		}
	
		//fLocation, fEmployee, fTypeEquipment, fMainNumber, fEquipment

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;


		private LocationOption fLocation;
		private EmployeeOption fEmployee;
		private TypeEquipmentOption fTypeEquipment;
		private MainNumberOption fMainNumber;
		private EquipmentOption fEquipment;


		public IDsOption IDs{get { return ids; }}

		public LocationOption FLocation{get { return fLocation; }}
		public EmployeeOption FEmployee{get { return fEmployee; }}
		public TypeEquipmentOption FTypeEquipment{get { return fTypeEquipment; }}
		public MainNumberOption FMainNumber{get { return fMainNumber; }}
		public EquipmentOption FEquipment{get { return fEquipment; }}




		public SearchTextOption SearchText
		{
			get { return searchText; }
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


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );

			w.Write( @" T0.* FROM fn_НомераДляТелАппаратов({0},{1},{2},{3},{4}) T0", Location, Employee, TypeEquipment, MainNumber, Equipment );

		}

		

		public override string GetID( DataRow row )
		{
			return string.Format("{0};{1}", row[ "КодТелефонногоНомера" ].ToString(), 
				row["КодОборудованияПодключения"].Equals(System.DBNull.Value)?"":row[ "КодОборудованияПодключения"].ToString());
		}


		public override string GetName( DataRow row )
		{
			return row.IsNull( "Абонент" ) ? "" : (string) row[ "Абонент" ];
		}


		public DsoTelNumberApparat() : base( Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );

			fLocation = new LocationOption( this, "id" );
			fEmployee = new EmployeeOption( this, "id" );
			fTypeEquipment = new TypeEquipmentOption( this, "id" );
			fMainNumber = new MainNumberOption( this, "id" );
			fEquipment = new EquipmentOption( this, "id" );

		}
	}
}