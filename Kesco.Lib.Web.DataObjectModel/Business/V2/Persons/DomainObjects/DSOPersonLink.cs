using System;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	/// <summary>
	/// Summary description for DSOPersonLink.
	/// </summary>
	public class DSOPersonLink: Kesco.Lib.Web.DBManager.DSO 
	{

		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодСвязиЛиц");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код связи лиц";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}
		}
		

		public class ParentOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодЛицаРодителя");
			}


			public ParentOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Лицо родитель";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}

		public class ChildOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодЛицаПотомка");
			}


			public ChildOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Лицо потомок";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}

		public class ParentSearchTextOption:FOptText
		{
			
			protected override void RenderSqlLValue()
			{
				ds.w.Write("P.Кличка");
			}

			
			public ParentSearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Родитель";

				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}

		public class ChildSearchTextOption:FOptText
		{
			
			protected override void RenderSqlLValue()
			{
				ds.w.Write("C.Кличка");
			}

			
			public ChildSearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Потомок";

				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}
		

		public class TypeOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодТипаСвязиЛиц");
			}


			public TypeOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Тип связи лиц";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}


		IDsOption ids;
		ParentOption parent;
		ParentSearchTextOption parentSearchText;
		ChildOption child;
		ChildSearchTextOption childSearchText;
		TypeOption type;
		
		public IDsOption IDs
		{
			get{return ids;}
		}
		public ParentOption Parent
		{
			get{return parent;}
		}
		public ChildOption Child
		{
			get{return child;}
		}
		public TypeOption Type
		{
			get{return type;}
		}

		public ParentSearchTextOption ParentSearchText
		{
			get{return parentSearchText;}
		}

		public ChildSearchTextOption ChildSearchText
		{
			get{return childSearchText;}
		}
	
		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.WriteLine(@" T0.*,
	P.Кличка Родитель, C.Кличка Потомок
FROM vwСвязиЛиц T0 (nolock)
INNER JOIN vwЛица P (nolock) ON T0.КодЛицаРодителя=P.КодЛица
INNER JOIN vwЛица C (nolock) ON T0.КодЛицаПотомка=C.КодЛица");
		}

		public DSOPersonLink():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids=new IDsOption(this,"id");
			parent = new ParentOption(this,"Parent");//,"КодЛицаРодителя"
			parentSearchText = new ParentSearchTextOption(this,"ParentSearchText");//,"КодЛицаРодителя"
			child = new ChildOption(this,"Child");//,"КодЛицаПотомка"
			childSearchText  = new ChildSearchTextOption(this,"СChildSearchText");//,"КодЛицаРодителя"
			
			type = new TypeOption(this,"Type");//,"КодТипаСвязи"
			
			
		}
	
	
		public override string GetID(System.Data.DataRow row)
		{
			return row["КодСвязиЛиц"].ToString();
		}

		public override string GetName(System.Data.DataRow row)
		{
			if (Parent.Enabled) return row.IsNull("Потомок")?"":(string)row["Потомок"];
			if (Child.Enabled) return row.IsNull("Родитель")?"":(string)row["Родитель"];
			return (row.IsNull("Родитель")?"":(string)row["Родитель"]) + "/" + (row.IsNull("Потомок")?"":(string)row["Потомок"]);
		}

	}
}
