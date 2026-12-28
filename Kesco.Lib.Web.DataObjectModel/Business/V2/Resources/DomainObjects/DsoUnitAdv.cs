using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	public class DsoUnitAdv : Kesco.Lib.Web.DBManager.DSO
	{
		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.Код" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код единицы измерения";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		public class SearchTextOption : FOptText
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.Описание" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Единица измерения похожа на ...";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class ResourceOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодРесурса" );
			}


			public ResourceOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "для ресурса";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		private IDsOption ids;
		//SearchTextOption searchText;
		private ResourceOption resource;

		public IDsOption IDs
		{
			get { return ids; }
		}

		//public SearchTextOption SearchText
		//{
		//	get{return searchText;}
		//}

		public ResourceOption Resource
		{
			get { return resource; }
		}


		protected override void RenderSqlSelectClause()
		{
			if( Resource.Count != 1 )
			{
				//w.Write(@"SELECT * FROM (SELECT " + V2.Resources.Unit.SysIdOsnUnit +  @" Код, -1 КодРесурса,  -1 КодЕдиницыИзмерения, '' Описание, 
				//	'' ЕдиницаРус, '' ЕдиницаЛат, 0  Точность, 1 Коэффициент, '' ЕдиницаРусОсн, '' ЕдиницаЛатОсн, 1 Порядок
				//	FROM Ресурсы WHERE КодРесурса=-1
				//	UNION
				//	) T0");

				w.Write( @"
SELECT * FROM (SELECT " + Unit.SysIdOsnUnit + @" Код, -1 КодРесурса, -1 КодЕдиницыИзмерения, '' Описание, '' ЕдиницаРус, '' ЕдиницаЛат, 1 Коэффициент, 1 Порядок
UNION
SELECT КодЕдиницыИзмеренияДополнительной Код, КодРесурса, Доп.КодЕдиницыИзмерения, Доп.Описание, Доп.ЕдиницаРус, Доп.ЕдиницаЛат, ЕдиницыИзмеренияДополнительные.Коэффициент , 2 Порядок
FROM ЕдиницыИзмеренияДополнительные
	INNER JOIN ЕдиницыИзмерения Доп ON Доп.КодЕдиницыИзмерения=ЕдиницыИзмеренияДополнительные.КодЕдиницыИзмерения
) T0" );

				return;
			}
			w.Write( @"
SELECT * FROM (
	SELECT " + Unit.SysIdOsnUnit + @" Код, Ресурсы.КодРесурса, ЕдиницыИзмерения.КодЕдиницыИзмерения,
		Описание, ЕдиницаРус, ЕдиницаЛат, 1 Коэффициент, '' ЕдиницаРусОсн, '' ЕдиницаЛатОсн, 1 Порядок
	FROM Ресурсы
		INNER JOIN ЕдиницыИзмерения ON Ресурсы.КодЕдиницыИзмерения=ЕдиницыИзмерения.КодЕдиницыИзмерения
	WHERE КодРесурса={0}
	UNION
	SELECT КодЕдиницыИзмеренияДополнительной Код, Ресурсы.КодРесурса, Доп.КодЕдиницыИзмерения,
		Доп.Описание, Доп.ЕдиницаРус, Доп.ЕдиницаЛат, ЕдиницыИзмеренияДополнительные.Коэффициент, Осн.ЕдиницаРус ЕдиницаРусОсн, Осн.ЕдиницаЛат ЕдиницаЛатОсн , 2 Порядок
	FROM ЕдиницыИзмеренияДополнительные
		INNER JOIN ЕдиницыИзмерения Доп ON Доп.КодЕдиницыИзмерения=ЕдиницыИзмеренияДополнительные.КодЕдиницыИзмерения
		INNER JOIN Ресурсы ON ЕдиницыИзмеренияДополнительные.КодРесурса=Ресурсы.КодРесурса
		INNER JOIN ЕдиницыИзмерения Осн ON Ресурсы.КодЕдиницыИзмерения=Осн.КодЕдиницыИзмерения
	WHERE Ресурсы.КодРесурса={0}
) T0", ( (FOptItem) Resource.items[ 0 ] ).value );
		}


		public override string GetID( DataRow row )
		{
			return row[ "Код" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			string _ret = "";
			if( !resource.Enabled )
				_ret = row.IsNull( "ЕдиницаРус" ) ? "" : (string) row[ "ЕдиницаРус" ];
			else
			{
				Resource r = new Resource( ( (FOptItem) resource.items[ 0 ] ).value );
				if( row[ "Код" ].ToString().Equals( Unit.SysIdOsnUnit ) )
					_ret = r.Unit._SymbolRus;
				else
				{
					Resource.RcExUnit rex = new Resource.RcExUnit( row[ "Код" ].ToString() );
					_ret = rex.Unit._SymbolRus + "[" + rex._Coef + " " + r.Unit._SymbolRus + "]";
				}
			}
			return _ret;
		}


		public DsoUnitAdv() : base( Env.Resources )
		{
			ids = new IDsOption( this, "id" );
			//searchText = new SearchTextOption(this,"search");
			resource = new ResourceOption( this, "resource" );
		}
	}
}