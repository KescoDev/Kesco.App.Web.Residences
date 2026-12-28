using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class DSOShipment : Kesco.Lib.Web.DBManager.DSO
	{
		#region Классы опций

		/// <summary>
		/// Условие на код отправки вагонов
		/// </summary>
		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодОтправкиВагона" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Код отправки вагона";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		/// <summary>
		/// Условие на станцию грузоотправления
		/// </summary>
		public class GOStationOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public GOStationOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Станция грузоотправления";
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "EXISTS( SELECT * FROM ОтправкаВагоновУчастки WHERE КодОтправкиВагона = T0.КодОтправкиВагона AND КодТУзлаОтправления" );
			}


			protected override void RenderSqlRValue()
			{
				ds.w.Write( " )" );
			}
		}


		/// <summary>
		/// Условие на станцию грузополучатель
		/// </summary>
		public class GPStationOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public GPStationOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Станция грузополучатель";
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "EXISTS( SELECT * FROM ОтправкаВагоновУчастки WHERE КодОтправкиВагона = T0.КодОтправкиВагона AND КодТУзлаНазначения" );
			}


			protected override void RenderSqlRValue()
			{
				ds.w.Write( " )" );
			}
		}


		public class EIOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public EIOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Станция грузоотправления";
			}
		}


		/// <summary>
		/// Условие на номер вагона
		/// </summary>
		public class SearchTextOption : FOptText
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.НомерВагона" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Номер вагона";
				flags = FOptFlags.WordsContain;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.WordsContain;
			}
		}


		/// <summary>
		/// Условие на максимальную дату отправления
		/// </summary>
		public class DateShipLessOption : FOptDateTime
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.ДатаОтправления" );
			}


			public DateShipLessOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Дата отправления";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Less;
				itemFlagsMask = FOptItemFlags.Less;
			}
		}


		public class ShipmentDocOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодДокумента" );
			}


			public ShipmentDocOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Документ отправки";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class PostavschikOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T1.КодЛица1" );
			}


			public PostavschikOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Поставщик в заявке";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class ZakazchikOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T1.КодЛица2" );
			}


			public ZakazchikOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Заказчик в заявке";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class ResursOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public override void RenderSqlWhereClause()
			{
				FOptItem item = (FOptItem) items[ 0 ]; //!!!
				ds.w.Write( @" T0.КодРесурса ={0}", item.value );
			}


			public ResursOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Ресурс в вагоне";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class NoNaklOption : FOpt
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( @" T0.коддокументажднакладная IS NULL" );
			}


			public NoNaklOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Нет жд накладной";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class GPSkladOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T2.КодСклада2" );
			}


			public GPSkladOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Склад грузополучателя в служебке";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class ZayavkaOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодЗаявкиНаОтгрузку" );
			}


			public ZayavkaOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Код заявки";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class SluzhebkaOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодСлужебкиНаОтгрузку" );
			}


			public SluzhebkaOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Код служебки";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class PokupatelSZOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T2.КодЛица2" );
			}


			public PokupatelSZOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Код служебки";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class GPPersonSZOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T2.КодЛица4" );
			}


			public GPPersonSZOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Грузополучатель в служебке";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class NotSignedNaklOption : FOpt
		{
			public override void RenderSqlWhereClause()
			{
				if( !Inverse ) ds.w.Write( " NOT " );
				ds.w.Write( " EXISTS (SELECT * FROM ПодписиДокументов WHERE ТипПодписи=1 AND КодДокумента=T0.коддокументажднакладная)" );
			}


			public NotSignedNaklOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Служебка неподписана выполненой";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				//itemFlagsDefault=FOptItemFlags.Equals;
				//itemFlagsMask=FOptItemFlags.None;
			}
		}

		#endregion

		/// <summary>
		/// Код отправки вагона
		/// </summary>
		private IDsOption ids;
		/// <summary>
		/// Номер вагона
		/// </summary>
		private SearchTextOption searchText;
		/// <summary>
		/// Дата отправления
		/// </summary>
		private DateShipLessOption dateLess;
		/// <summary>
		/// Нет жд накладной
		/// </summary>
		public NoNaklOption NoNakl;
		/// <summary>
		/// Станция грузоотправления
		/// </summary>
		public GOStationOption GOStation;
		/// <summary>
		/// Станция грузополучатель
		/// </summary>
		public GPStationOption GPStation;
		/// <summary>
		/// 
		/// </summary>
		public EIOption EI;
		/// <summary>
		/// Ресурс в вагоне
		/// </summary>
		private ResursOption resursOpt;


		/// <summary>
		/// Код отправки вагона
		/// </summary>
		public IDsOption IDs
		{
			get { return ids; }
		}

		/// <summary>
		/// Номер вагона
		/// </summary>
		public SearchTextOption SearchText
		{
			get { return searchText; }
		}


		/// <summary>
		/// Ресурс в вагоне
		/// </summary>
		public ResursOption ResursOpt
		{
			get { return resursOpt; }
		}

		/// <summary>
		/// Максимальная дата отправления
		/// </summary>
		public DateShipLessOption DateLess
		{
			get { return dateLess; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( @" T0.* FROM vwОтправкаВагонов T0" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.Write( "\nORDER BY T0.НомерВагона, T0.КодОтправкиВагона DESC" );
		}


		public override string GetID( DataRow row )
		{
			return row[ "КодОтправкиВагона" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return row[ "ОтправкаВагона" ].ToString();
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DSOShipment() : base( Env.Docs )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "Search" );

			dateLess = new DateShipLessOption( this, "DateLess" );

			GOStation = new GOStationOption( this, "GOStation" );
			GPStation = new GPStationOption( this, "GPStation" );
			NoNakl = new NoNaklOption( this, "NoNakl" );
			EI = new EIOption( this, "EI" );
			resursOpt = new ResursOption( this, "Resurs" );
		}
	}
}