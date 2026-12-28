using System.Data;
using System.Collections.Specialized;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class BizProject:TreeNodeEntity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

		public string _Name		{get{return GetProp("name");}}
		
		public string _Editor	{get{return GetProp("editor");}}
		public string _Edited	{get{return GetProp("edited");}}
		

		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwБизнесПроекты WHERE КодБизнесПроекта="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		public string Name	{get{return _Name;}}
		public BizProject Parent {get{return _Parent.Length>0?new BizProject(_Parent):null;}}


		public override TreeNodeEntity[] TreeNodeChildren
		{
			get{return Children;}
		}
		public BizProject[] Children
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Children);
				BizProject[] children = new BizProject[col.Count];
				for(int i=0;i<children.Length;i++) children[i]=new BizProject(col[i]);
				return children;
			}
		}

		public override TreeNodeEntity TreeNodeParent{get{return Parent;}}

		public override void LoadChildren()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwБизнесПроекты WHERE Parent="+_ID,dt);
		
			BizProject type;
			StringCollection col = new StringCollection();
			foreach(DataRow row in dt.Rows) 
			{
				type = new BizProject(row["КодБизнесПроекта"].ToString());
				type.Populate(row,DefaultMapping);
				col.Add(type._ID);
			}
			props["children"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public override void LoadParents()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwБизнесПроекты WHERE L<"+_L + " AND R>"+_R,dt);

			BizProject parent;
			string s="";
			for(int i=0;i<dt.Rows.Count;i++)
			{
				s+=" "+dt.Rows[i]["КодБизнесПроекта"].ToString();
				parent=new BizProject(dt.Rows[i]["КодБизнесПроекта"].ToString());
				parent.Populate(dt.Rows[i],DefaultMapping);
			}

			props["parents"]=s;
		}


		static BizProject()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодБизнесПроекта","id");
			defaultMapping.Add("БизнесПроект","name");
			defaultMapping.Add("Parent","parent");
			defaultMapping.Add("L","l");
			defaultMapping.Add("R","r");
			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}


		public BizProject(string id):base(id,"BizProj",Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
		}
	}
}
