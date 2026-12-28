using System;
using System.Data;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	/// <summary>
	/// Summary description for DSODeliveryPositionNode.
	/// </summary>
	public class DSODeliveryPositionNode : Kesco.Lib.Web.DBManager.DSO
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
			w.Write( "\nORDER BY ДатаОтправления DESC" );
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


		public DSODeliveryPositionNode() : base( Env.Docs )
		{
			IDs = new IDsOption( this, "id" );
			SearchText = new SearchTextOption( this, "Search" );
		}
	}
}
