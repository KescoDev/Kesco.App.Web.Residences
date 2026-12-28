namespace Kesco.Lib.Web.DBManager
{
	public class FOptTreeNode : FOpt
	{
		private int GetAlgorithm(FOptItem item)
		{
			string suffix = items.IndexOf(item).ToString();
			bool directChildOf = (item.flags & FOptItemFlags.DirectChildOf) == FOptItemFlags.DirectChildOf;
			bool childOf = (item.flags & FOptItemFlags.ChildOf) == FOptItemFlags.ChildOf;
			bool parentOf = (item.flags & FOptItemFlags.ParentOf) == FOptItemFlags.ParentOf;
			bool directParentOf = (item.flags & FOptItemFlags.DirectParentOf) == FOptItemFlags.DirectParentOf;
			bool equals = (item.flags & FOptItemFlags.Equals) == FOptItemFlags.Equals;

			return 0;
		}


		public override bool RenderSqlPrepClause()
		{
			if (!RenderSqlPrepClause()) return false;
			if (items.Count == 0) return false;

			int n = 0;
			foreach (FOptItem item in items) n += GetAlgorithm(item);
			return n > 0;
		}

		public FOptTreeNode(DSO ds, string id) : base(ds, id)
		{
			flags = FOptFlags.None;
			flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			itemFlagsDefault = FOptItemFlags.Equals | FOptItemFlags.ChildOf;
			itemFlagsMask = FOptItemFlags.IsNull | FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;

		}
	}
}