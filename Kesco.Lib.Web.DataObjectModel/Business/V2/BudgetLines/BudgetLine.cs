using System.Data;
using System.Collections.Specialized;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.BudgetLines
{
	public class BudgetLine : TreeNodeEntity
	{
		public static string RoleAdminBLines = "99";
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get{return defaultMapping;}
		}

		public string _Name			{get{return GetProp("name");}	set{SetProp("name",value);}}

		public override TreeNodeEntity TreeNodeParent	{get{return Parent;}}
		public BudgetLine Parent	{get{return _Parent.Length==0?null:new BudgetLine(_Parent);}}
		public override TreeNodeEntity[] TreeNodeChildren	{get{return Children;}}
		
		public BudgetLine[] Children
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Children);
				BudgetLine[] children = new BudgetLine[col.Count];
				for(int i=0;i<children.Length;i++) children[i]=new BudgetLine(col[i]);
				return children;
			}
		}

		public bool hasChildren
		{
			get { return int.Parse(_R)-int.Parse(_L)>1; }
		}


		public string Name		{get{return _Name;}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwСтатьиБюджета WHERE КодСтатьиБюджета="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		public override void LoadChildren()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwСтатьиБюджета WHERE Parent="+_ID + " ORDER BY L",dt);
		
			BudgetLine item;
			StringCollection col = new StringCollection();
			foreach(DataRow row in dt.Rows) 
			{
				item = new BudgetLine(row["КодСтатьиБюджета"].ToString());
				item.Populate(row,DefaultMapping);
				col.Add(item._ID);
			}
			props["children"]=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public override void LoadParents()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM ТипыДокументов WHERE L<"+_L + " AND R>"+_R,dt);
			
			BudgetLine item;
			StringCollection col = new StringCollection();
			for(int i=0;i<dt.Rows.Count;i++)
			{
				item=new BudgetLine(dt.Rows[i]["КодСтатьиБюджета"].ToString());
				item.Populate(dt.Rows[i],DefaultMapping);
				col.Add(item._ID);
			}	

			props["parents"]=Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		public override void RenderCmdTextDelete(System.IO.StringWriter w)
		{
			base.RenderCmdTextDelete (w);
			w.Write(" DELETE FROM vwСтатьиБюджета WHERE КодСтатьиБюджета={0}",_ID);
		}

		protected override void RenderCmdTextInsert(System.IO.StringWriter w)
		{
			w.Write(@" INSERT vwСтатьиБюджета(СтатьяБюджета, Parent) VALUES(N'{0}', {1})
						SET @id = @@IDENTITY", _Name, _Parent.Length>0?_Parent:"NULL");
		}

		protected override void RenderCmdTextUpdate(System.IO.StringWriter w)
		{
			w.Write(" UPDATE vwСтатьиБюджета SET СтатьяБюджета = N'{0}', Parent = {1} WHERE КодСтатьиБюджета=@id", _Name, _Parent.Length>0?_Parent:"NULL");
		}


		static BudgetLine()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодСтатьиБюджета","id");
			defaultMapping.Add("СтатьяБюджета","name");
			defaultMapping.Add("Parent","parent");
			defaultMapping.Add("L","l");
			defaultMapping.Add("R","r");
			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}


		public BudgetLine(string id):base(id,"BudgetLine",Kesco.Lib.Web.DataObjectModel.Env.Docs)
		{
		}
	}
}
