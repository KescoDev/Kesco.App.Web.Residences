using System;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	/// <summary>
	/// Объект поиска типов ресурса
	/// </summary>
	public class DsoResourceType : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class CategoryOpt : Kesco.Lib.Web.DBManager.FOptInt
		{
			public CategoryOpt( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Категория типа ресурса";
				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.IsNull | FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More |
					FOptItemFlags.ChildOf | FOptItemFlags.DirectChildOf | FOptItemFlags.ParentOf | FOptItemFlags.DirectParentOf;
			}
		}

		#endregion

		// Внутреннее поле для хранения запроса поиска
		private String searchText;
		// Хранит максимальное число отображаемых записей
		private int maxRows;
		// Определяет категорию типа ресурса
		private CategoryOpt categoryOpt;

		/// <summary>
		/// Акксесор для получения строки фильтрации
		/// </summary>
		public String SearchText
		{
			get { return searchText; }
			set { searchText = value; }
		}

		/// <summary>
		/// Акксесор для поля categoryOpt
		/// </summary>
		public CategoryOpt Category
		{
			get { return categoryOpt; }
		}

		/// <summary>
		/// Акксесор для получения максимального количества строк
		/// </summary>
		public int MaxRows
		{
			get { return maxRows; }
			set { maxRows = value; }
		}


		/// <summary>
		/// Конструктор по умолчанию
		/// </summary>
		public DsoResourceType() : base( Kesco.Lib.Web.DataObjectModel.Env.Resources )
		{
			categoryOpt = new CategoryOpt( this, "category" );
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT " );
			if( maxRows > 0 )
			{
				w.Write( "TOP {0} ", maxRows );
			}
			w.Write( "ТР.КодТипаРесурса, ТР.ТипРесурса, ТР.КодКатегорииТипаРесурса, КТР.КатегорияТипаРесурса FROM ТипыРесурсов ТР " );
			w.Write( "INNER JOIN КатегорииТиповРесурсов КТР ON (ТР.КодКатегорииТипаРесурса = КТР.КодКатегорииТипаРесурса) " );
		}


		protected override void RenderSqlWhereClause()
		{
			w.Write( "WHERE " );
			w.Write( "(ТипРесурса LIKE '{0}%') ", SearchText );

			if( categoryOpt.Count > 0 )
			{
				w.Write( "AND " );
				w.Write( "(КТР.КодКатегорииТипаРесурса = {0}) ", categoryOpt.GetItemValue( 0 ) );
			}
		}


		protected override void RenderSqlOrderByClause()
		{
			w.Write( "ORDER BY ТипРесурса" );
		}
	}
}