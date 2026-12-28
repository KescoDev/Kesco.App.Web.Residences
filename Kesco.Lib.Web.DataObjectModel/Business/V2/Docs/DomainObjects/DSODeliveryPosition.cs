using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	/// <summary>
	/// Источник данных для участков отправок
	/// </summary>
	public class DSODeliveryPosition : Kesco.Lib.Web.DBManager.DSO
	{
		#region Классы опций

		/// <summary>
		/// Условие на отправку, к которой относятся участки
		/// </summary>
		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Код отправки вагонов";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "КодУчасткаОтправкиВагона" );
			}
		}


		/// <summary>
		/// Условие на номер вагона
		/// </summary>
		public class SearchTextOption : FOptText
		{
			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Номер вагона";
				flags = FOptFlags.WordsContain;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.WordsContain;
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "НомерВагона" );
			}
		}


		/// <summary>
		/// Условие на номер документа
		/// </summary>
		public class DocNumberOption : FOptText
		{
			public DocNumberOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Номер документа";
				flags = FOptFlags.WordsContain;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.WordsContain;
			}


			protected override void RenderSqlLValue()
			{
				// Добавление условия на возможный пустой текст номера накладной
				ds.w.Write( "НомерДокумента = '' OR НомерДокумента" );
			}
		}


		/// <summary>
		/// Условие на максимальную дату отправления
		/// </summary>
		public class DateShipLessOption : FOptDateTime
		{
			public DateShipLessOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Дата отправления";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.EqualsOrLess;
				itemFlagsMask = FOptItemFlags.EqualsOrLess;
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "ДатаОтправления" );
			}
		}


		/// <summary>
		/// Условие на станцию грузоотправления
		/// </summary>
		public class SenderStationOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public SenderStationOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Станция грузоотправления";
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "КодТУзлаОтправления" );
			}
		}


		/// <summary>
		/// Условие на станцию грузополучатель
		/// </summary>
		public class ReceiverStationOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public ReceiverStationOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Станция грузополучатель";
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "КодТУзлаНазначения" );
			}
		}


		/// <summary>
		/// Условие на ресурс в вагоне
		/// </summary>
		public class ResourceOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public ResourceOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Ресурс в вагоне";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}


			public override void RenderSqlWhereClause()
			{
				// TO DO: непонятное место - разобраться и прокомментировать
				FOptItem item = (FOptItem) items[ 0 ];
				// ресурс выбиарем для отправки - чтобы не исчезали участки, которые идут порожняком назад
				ds.w.Write( @" T0.КодРесурса ={0}", item.value );
			}
		}

		#endregion

		/// <summary>
		/// Код отправки вагона
		/// </summary>
		public IDsOption IDs;
		/// <summary>
		/// Номер вагона
		/// </summary>
		public SearchTextOption SearchText;
		/// <summary>
		/// Номер документа
		/// </summary>
		public DocNumberOption DocNumber;
		/// <summary>
		/// Максимальная дата отправления
		/// </summary>
		public DateShipLessOption DateLess;
		/// <summary>
		/// Станция грузоотправления
		/// </summary>
		public SenderStationOption SenderStation;
		/// <summary>
		/// Станция грузополучатель
		/// </summary>
		public ReceiverStationOption ReceiverStation;
		/// <summary>
		/// Ресурс в вагоне
		/// </summary>
		public ResourceOption Resource;


		/// <summary>
		/// Рендеринг SQL выражения
		/// </summary>
		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 )
				w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * FROM vwОтправкаВагоновУчастки T0 (nolock)" );
		}


		/// <summary>
		/// Рендеринг ORDER BY части SQL выражения
		/// </summary>
		protected override void RenderSqlOrderByClause()
		{
			w.Write( "\nORDER BY КодУчасткаОтправкиВагона" );
		}


		/// <summary>
		/// Получение ID текущего объекта
		/// </summary>
		/// <param name="row">строка с текущим объектом</param>
		/// <returns>ID</returns>
		public override string GetID( DataRow row )
		{
			return row[ "КодУчасткаОтправкиВагона" ].ToString();
		}


		/// <summary>
		/// Получение имени текущего объекта (отобржается в поле ввода select контрола)
		/// </summary>
		/// <param name="row">строка с текущим объектом</param>
		/// <returns>имя</returns>
		public override string GetName( DataRow row )
		{
			return row[ "НомерВагона" ].ToString();
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DSODeliveryPosition() : base( Env.Docs )
		{
			IDs = new IDsOption( this, "id" );
			SearchText = new SearchTextOption( this, "Search" );
			DocNumber = new DocNumberOption( this, "Search" );
			DateLess = new DateShipLessOption( this, "DateLess" );
			SenderStation = new SenderStationOption( this, "GOStation" );
			ReceiverStation = new ReceiverStationOption( this, "GPStation" );
			Resource = new ResourceOption( this, "Resurs" );
		}
	}
}