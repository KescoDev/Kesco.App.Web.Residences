using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using System.Text;
using System.DirectoryServices;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class Cookie
	{
		public static string RecordSeparator = "%1E";
		public static string UnitSeparator = "%1F";

		private string name;
		private string val;

		public Cookie(string name, string val)
		{
			this.name = name;
			this.val = val;
		}

		#region Accessors

		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		public string Value
		{
			get { return val; }
			set { val = value; }
		}

		#endregion
	}

	public class Direction: Doc
	{

		#region SQL QUERY
		public const string _SQL_ТелефонноеОборудование ="20,21,24,32";
		public const string _SQL_ТелефонноеОборудованиеSim ="27";
		public const string _SQL_ТелефонноеОборудованиеSimRUIM ="819";
		public const string _SQL_КомпьютерноеОборудование ="1,2";
		public const string _SQL_ДополнительноеОборудование1 = "11";
		public const string _SQL_ДополнительноеОборудование1_1 = "19";
		public const string _SQL_ДополнительноеОборудование2 = "31";
		public const string _SQL_ДополнительноеОборудование2_1 = "69";
		public const string _SQL_ОборудованиеРасположение ="55,{0}";
		public const string _SQL_РасположениеНаРуках="55";
		public const string _SQL_ТелефонноеОборудованиеIP="32";

       
        /// <summary>
        /// Строка запроса: Сотруднику по должности положена Sim-карта
        /// </summary>
        public const string _SQL_СотрудникуПоДолжностиПоложенаSIM = @"
SELECT  НеобходимаSIMКарта, ПодключитьGPRSПакет, Должность
FROM    vwДолжности 
WHERE   КодСотрудника = @КодСотрудника AND НеобходимаSIMКарта <> 0
";


		public const string _SQL_УказанияИТ =@"
SELECT КодДокумента
FROM vwДокументыДокументыДанные (nolock)
WHERE КодТипаДокумента=2356 AND КодСотрудника1={0} AND КодРасположения1={1} AND КодДокумента <> {2} 
AND NOT EXISTS(SELECT * FROM ПодписиДокументов (nolock) WHERE vwДокументыДокументыДанные._КодДокумента = ПодписиДокументов.КодДокумента AND ПодписиДокументов.КодИзображенияДокумента IS NULL AND ПодписиДокументов.ТипПодписи = 1)";

		public const string _SQL_ТелефонныеНомераСотрудника =@"
SELECT	 Т.ТелефонныйНомер, Т.КодТипаТелефонныхНомеров, ТТ.icon
FROM  Инвентаризация.dbo.vwТелефонныеНомера Т INNER JOIN
					  Инвентаризация.dbo.ТипыТелефонныхНомеров ТТ ON
					  Т.КодТипаТелефонныхНомеров = ТТ.КодТипаТелефонныхНомеров AND  ТТ.КодТипаТелефонныхНомеров > 0 AND  Т.ВСправочнике > 0
WHERE	 (Т.КодСотрудника = {0})
";

		public const string _SQL_ОборудованиеСотрудника =@"
SELECT	КодОборудования, КодТипаОборудования, МодельОборудования
FROM	  vwОборудованиеСотрудников
WHERE	 КодСотрудника = {0} AND КодТипаОборудования IN ({1}) AND КодРасположения IN ({2})";

		public const string _SQL_ДополнительноеОборудованиеСотрудника =@"
SELECT	КодОборудования, КодТипаОборудования, МодельОборудования
FROM	  vwОборудованиеСотрудников
WHERE	 КодСотрудника = {0} AND (КодТипаОборудования {1} OR КодТипаОборудования {2}) AND КодРасположения IN ({3})";


		public const string _SQL_РолиСотрудника = @"
SELECT RS.КодРоли, Роль, Описание, RS.КодЛица
FROM РолиСотрудников RS
	LEFT JOIN vwРоли R ON RS.КодРоли=R.КодРоли
WHERE КодСотрудника = {0}";

		public const string _SQL_ТипыСотрудника =@"
SELECT КодКаталога, КодТемыЛица, МожетДаватьПрава
FROM Справочники.dbo.ПраваТипыЛиц
WHERE КодСотрудника = {0}";

		public const string _SQL_ВремяПриходаСотрудника =@"SELECT * FROM ВремяПрихода WHERE КодСотрудника = {0}";


		public const string _SQL_СотрудникПодчинен = @"
SELECT Child.КодДолжности
		FROM	dbo.vwДолжности Parent
				INNER JOIN dbo.vwДолжности Child ON Parent.L <= Child.L AND Parent.R >= Child.R
		WHERE 	(Child.КодСотрудника={0} AND Parent.КодСотрудника={1})OR
			(Child.КодСотрудника={0} AND
				(EXISTS(SELECT Slave.*
					FROM dbo.ПодчинениеАдминистративное Chief
						INNER JOIN dbo.ПодчинениеАдминистративное Slave ON Chief.L <= Slave.L AND Chief.R >= Slave.R
						INNER JOIN dbo.vwДолжности D ON Chief.КодДолжности = D.КодДолжности
					WHERE Slave.КодДолжности=Parent.КодДолжности AND D.КодСотрудника={1}
					)
				)
			)";
		#endregion

		public class PositionRole: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping{get{return defaultMapping;}}


			public string _DocId	{get{return GetProp("docid");} set{ SetProp("docid",value);}}
			public string _RoleId	{get{return GetProp("roleid");} set{ SetProp("roleid",value);}}
			public string _PersonId	{get{return GetProp("personid");} set{ SetProp("personid",value);}}


			public Direction DocId			{get{return _DocId.Length==0?null:new Direction(_DocId);}}
			public V2.Corporate.Role RoleId	{get{return _RoleId.Length==0?null:new V2.Corporate.Role(_RoleId);}}
			public V2.Person PersonId		{get{return _PersonId.Length==0?null:new V2.Person(_PersonId);}}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииУказанийИТРоли WHERE КодПозицииУказанийИТРоль="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			protected override void RenderCmdTextSave(StringWriter w)
			{
				w.Write("\nDECLARE  @id int");

				if(New)
					RenderCmdTextInsert(w);
				else
				{
					w.Write("\nSET  @id={0}",_ID);
					RenderCmdTextUpdate(w);
				}
				w.Write("\n\nSELECT @id");
			}


			public override void RenderCmdTextDelete(StringWriter w)
			{
				w.Write("DELETE {0} WHERE КодПозицииУказанийИТРоль="+_ID, "vwПозицииУказанийИТРоли");
			}

			protected override void RenderCmdTextInsert(StringWriter w)
			{
				RenderCmdTextInsert (w, "vwПозицииУказанийИТРоли");
			}

			protected override void RenderCmdTextUpdate(StringWriter w)
			{
				RenderCmdTextUpdate(w, "vwПозицииУказанийИТРоли","КодПозицииУказанийИТРоль");
			}

			protected override void RenderCmdTextInsertUpdateParameters(StringWriter w, ref int colpos, ref int n)
			{

				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

				if (New) RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента",_DocId);

				if(IsPropModified("roleid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодРоли",_RoleId);
				if(IsPropModified("personid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодЛица",_PersonId);

				RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
				RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

				if (New) n-=1;
				n-=2;
			}


			static PositionRole()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодПозицииУказанийИТРоль","id");
				defaultMapping.Add("КодДокумента","docid");
				defaultMapping.Add("КодРоли","roleid");
				defaultMapping.Add("КодЛица","personid");
			}

			public PositionRole(string id):base(id,"PositionRole",Kesco.Lib.Web.DataObjectModel.Env.Docs)
			{
			}
		}


		public class PositionSFolder: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping{get{return defaultMapping;}}


			public string _DocId		{get{return GetProp("docid");} set{ SetProp("docid",value);}}
			public string _SFolderId	{get{return GetProp("sfolderid");} set{ SetProp("sfolderid",value);}}

			public string _SFolderName	{get{return GetProp("sfoldername");} set{ SetProp("sfoldername",value);}}


			public Direction DocId						{get{return _DocId.Length==0?null:new Direction(_DocId);}}
			public V2.Corporate.SharedFolder SFolderId	{get{return _SFolderId.Length==0?null:new V2.Corporate.SharedFolder(_SFolderId);}}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииУказанийИТПапки WHERE КодПозицииУказанийИТПапка="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			protected override void RenderCmdTextSave(StringWriter w)
			{
				w.Write("\nDECLARE  @id int");


				if(New)
					RenderCmdTextInsert(w);
				else
				{
					w.Write("\nSET  @id={0}",_ID);
					RenderCmdTextUpdate(w);
				}
				w.Write("\n\nSELECT @id");
			}


			public override void RenderCmdTextDelete(StringWriter w)
			{
				w.Write("DELETE {0} WHERE КодПозицииУказанийИТПапка="+_ID, "vwПозицииУказанийИТПапки");
			}

			protected override void RenderCmdTextInsert(StringWriter w)
			{
				RenderCmdTextInsert (w, "vwПозицииУказанийИТПапки");
			}

			protected override void RenderCmdTextUpdate(StringWriter w)
			{
				RenderCmdTextUpdate(w, "vwПозицииУказанийИТПапки","КодПозицииУказанийИТПапка");
			}

			protected override void RenderCmdTextInsertUpdateParameters(StringWriter w, ref int colpos, ref int n)
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

				if (New) RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента",_DocId);

				if(IsPropModified("sfolderid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодОбщейПапки",_SFolderId);
				if(IsPropModified("sfoldername"))	RenderCmdTextParameter(w,ref colpos,ref n,	"ОбщаяПапка",_SFolderName,"st");

				RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
				RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

				if (New) n-=1;
				n-=2;
			}


			static PositionSFolder()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодПозицииУказанийИТПапка","id");
				defaultMapping.Add("КодДокумента","docid");
				defaultMapping.Add("КодОбщейПапки","sfolderid");
				defaultMapping.Add("ОбщаяПапка","sfoldername");
			}

			public PositionSFolder(string id):base(id,"PositionSFolder",Kesco.Lib.Web.DataObjectModel.Env.Docs)
			{
			}
		}


		public class PositionType: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping{get{return defaultMapping;}}


			public string _DocId		{get{return GetProp("docid");} set{ SetProp("docid",value);}}
			public string _CatalogId	{get{return GetProp("catid");} set{ SetProp("catid",value);}}
			public string _ThemeId		{get{return GetProp("thid");} set{ SetProp("thid",value);}}
			public string _newRec		{get{return GetProp("newRec");} set{ SetProp("newRec",value);}}


			public Direction DocId		{get{return _DocId.Length==0?null:new Direction(_DocId);}}
			public V2.Persons.Catalog  CatalogId	{get{return _CatalogId.Length==0?null:new V2.Persons.Catalog(_CatalogId);}}
			public V2.Persons.Theme  ThemeId	{get{return _ThemeId.Length==0?null:new V2.Persons.Theme(_ThemeId);}}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииУказанийИТТипыЛиц WHERE КодПозицииУказанийИТТипЛица="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			protected override void RenderCmdTextSave(StringWriter w)
			{
				w.Write("\nDECLARE  @id int");

				if(New)
					RenderCmdTextInsert(w);
				else
				{
					w.Write("\nSET  @id={0}",_ID);
					RenderCmdTextUpdate(w);
				}
				w.Write("\n\nSELECT @id");
			}


			public override void RenderCmdTextDelete(StringWriter w)
			{
				w.Write("DELETE {0} WHERE КодПозицииУказанийИТТипЛица="+_ID, "vwПозицииУказанийИТТипыЛиц");
			}

			protected override void RenderCmdTextInsert(StringWriter w)
			{
				RenderCmdTextInsert (w, "vwПозицииУказанийИТТипыЛиц");
			}

			protected override void RenderCmdTextUpdate(StringWriter w)
			{
				RenderCmdTextUpdate(w, "vwПозицииУказанийИТТипыЛиц","КодПозицииУказанийИТТипЛица");
			}

			protected override void RenderCmdTextInsertUpdateParameters(StringWriter w, ref int colpos, ref int n)
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

				if (New) RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента",_DocId);

				if(IsPropModified("catid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодКаталога",_CatalogId);
				if(IsPropModified("thid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодТемыЛица",_ThemeId);

				RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
				RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

				if (New) n-=1;
				n-=2;
			}


			static PositionType()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодПозицииУказанийИТТипЛица","id");
				defaultMapping.Add("КодДокумента","docid");
				defaultMapping.Add("КодКаталога","catid");
				defaultMapping.Add("КодТемыЛица","thid");
			}

			public PositionType(string id):base(id,"PositionType",Kesco.Lib.Web.DataObjectModel.Env.Docs)
			{
			}
		}


		#region ПозицииРоли
		public string _PositionRoles {get{return GetProp("proles",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositionRoles));}set{SetProp("proles",value);}}

		public Kesco.Lib.Web.DocTypes.Field   PositionRoleField			{get{return new Kesco.Lib.Web.DocTypes.Field("1405");}}  //Позиции ролей

		public PositionRole[] PositionRoles
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionRoles);
				PositionRole[] arr = new PositionRole[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new PositionRole(col[i]);
				return arr;
			}
		}

		public void LoadPositionRoles()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииУказанийИТРоли WHERE КодДокумента="+_ID,dt);

			PositionRole pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new PositionRole(dt.Rows[i]["КодПозицииУказанийИТРоль"].ToString());
				pos.Populate(dt.Rows[i],PositionRole.DefaultMapping);
				col.Add(pos._ID);

			}

			props["proles"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

		}


		public void ReloadPositionRoles()
		{
			props.Remove("proles");
			props.Remove("@proles");
			LoadPositionRoles();
		}


		#endregion

		#region ПозицииПапки
		public string _PositionSFolders {get{return GetProp("psfolders",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositionSFolders));}set{SetProp("psfolders",value);}}

		public Kesco.Lib.Web.DocTypes.Field   PositionSFolderField			{get{return new Kesco.Lib.Web.DocTypes.Field("1404");}}  //Позиции папок

		public PositionSFolder[] PositionSFolders
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionSFolders);
				PositionSFolder[] arr = new PositionSFolder[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new PositionSFolder(col[i]);
				return arr;
			}
		}

		public void LoadPositionSFolders()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииУказанийИТПапки WHERE КодДокумента="+_ID,dt);

			PositionSFolder pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new PositionSFolder(dt.Rows[i]["КодПозицииУказанийИТПапка"].ToString());
				pos.Populate(dt.Rows[i],PositionSFolder.DefaultMapping);
				col.Add(pos._ID);

			}

			props["psfolders"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

		}

		public void DeletePositionSFolders()
		{
			SqlCommand cm=null;
			SqlConnection cn=new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);

			try
			{
				cn.Open();
				cm=new SqlCommand("DELETE FROM vwПозицииУказанийИТПапки WHERE КодДокумента="+_ID,cn);
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				cn.Close();
			}

			props.Remove("psfolders");
			props.Remove("@psfolders");
			props["psfolders"]="";
		}


		public void ReloadPositionSFolders()
		{
			props.Remove("psfolders");
			props.Remove("@psfolders");
			LoadPositionSFolders();
		}
		#endregion

		#region ПозицииТиповЛиц
		public string _PositionTypes {get{return GetProp("ptypes",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositionTypes));}set{SetProp("ptypes",value);}}

		public Kesco.Lib.Web.DocTypes.Field   PositionTypeField			{get{return new Kesco.Lib.Web.DocTypes.Field("1406");}}  //Позиции типов лиц

		public PositionType[] PositionTypes
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
				PositionType[] arr = new PositionType[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new PositionType(col[i]);
				return arr;
			}
		}

		public void LoadPositionTypes()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииУказанийИТТипыЛиц WHERE КодДокумента="+_ID,dt);

			PositionType pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new PositionType(dt.Rows[i]["КодПозицииУказанийИТТипЛица"].ToString());
				pos.Populate(dt.Rows[i],PositionType.DefaultMapping);
				col.Add(pos._ID);

			}

			props["ptypes"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

		}


		public void ReloadPositionTypes()
		{
			props.Remove("ptypes");
			props.Remove("@ptypes");
			LoadPositionTypes();
		}

		public string GetThemesByCatalog(string catId)
		{
			if (_PositionTypes.Length==0) return "";
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
			StringCollection colIds =new StringCollection();

			PositionType pt=null;
			for(int i=0; i<col.Count; i++)
			{
				pt=new PositionType(col[i]);

					if (catId.Equals("0")&&(pt._CatalogId.Length==0||pt._CatalogId.Equals("0"))
						|| (pt._CatalogId.Equals(catId)))
						colIds.Add(pt._ThemeId.Length==0?"0":pt._ThemeId);

			}

			return  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colIds);

		}

		public string GetCatalogName(string catId)
		{
			string _catName="";
			if (catId.Length==0||catId.Equals("0"))_catName="<все каталоги>";
			else
			{
				V2.Persons.Catalog cat=new Catalog(catId);
				if (cat.Unavailable) _catName="#"+catId;

				_catName=cat._Name;
			}


			return _catName;

		}


		public void PositionTypeClearByCatalog(string catId)
		{
			if (_PositionTypes.Length==0) return;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
			PositionType pt=null;
			for(int i=col.Count-1; i>=0; i--)
			{
				pt=new PositionType(col[i]);
				if (pt._CatalogId.Equals(catId)	|| (pt._CatalogId.Length==0 && catId.Equals("0")))
					col.RemoveAt(i);
			}
			_PositionTypes= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		public bool PositionTypeAddByCatalog(string thId, string catId)
		{
			return PositionTypeAddByCatalog(thId,catId,"");
		}
		public bool PositionTypeAddByCatalog(string thId, string catId, string nR)
		{
			if (ExistType(thId,catId)) return false;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
			string _pt= Kesco.Lib.Web.Entities.Entity.GetNewID();

			PositionType pt = new PositionType(_pt);
			pt.LongLiver=true;
			pt._DocId =_ID;
			pt._CatalogId =catId.Equals("0")?"":catId;
			pt._ThemeId =thId.Equals("0")?"":thId;
			pt._newRec =nR;


			col.Add(_pt);
			_PositionTypes =  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			return true;
		}

		public bool PositionTypeExistNewRecordInCatalog(string catId)
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
			if (col.Count==0) return false;
			PositionType pt =null;

			for(int i=0; i<col.Count; i++)
			{
				pt=new PositionType(col[i]);

				if (((pt._CatalogId.Length==0||pt._CatalogId.Equals("0")) && catId.Equals("0"))
					|| pt._CatalogId.Equals(catId))
				{
					if (pt._newRec.Length>0) return true;
				}

			}

			return false;

		}


		public bool PositionTypeExistRecordInCatalog(string catId)
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
			if (col.Count==0) return false;
			PositionType pt =null;

			for(int i=0; i<col.Count; i++)
			{
				pt=new PositionType(col[i]);

				if (((pt._CatalogId.Length==0||pt._CatalogId.Equals("0")) && catId.Equals("0"))
					|| pt._CatalogId.Equals(catId))
					return true;


			}

			return false;
		}
		public void PositionTypeClearNewRecord()
		{
			StringCollection col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
			PositionType pt=null;

			for(int i=col.Count-1; i>=0; i--)
			{
				pt=new PositionType(col[i]);
				if (pt._newRec.Length>0) col.RemoveAt(i);
			}

			_PositionTypes= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}
		public void PositionTypeAcceptNewRecord()
		{
			StringCollection col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
			PositionType pt=null;

			for(int i=0; i<col.Count; i++)
			{
				pt=new PositionType(col[i]);
				pt.LongLiver=true;
				if (pt._newRec.Length>0) pt._newRec="";
			}

			_PositionTypes= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		bool ExistType(string thId, string catId)
		{

				StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);
				bool fl=false;

				PositionType p=null;
				for(int i=0; i<col.Count;i++)
				{
					p=new PositionType(col[i]);

					// КодТемыЛица - КодКаталога

					// # - NULL -> # - NULL
					if ((thId.Length > 0 && !thId.Equals("0") && thId.Equals(p._ThemeId))
						&& (catId.Length==0 || catId.Equals("0"))
						&& (p._CatalogId.Length==0 || p._CatalogId.Equals("0")))
					{fl=true; break;}

					// # - NULL -> # - #
					if ((thId.Length > 0 && !thId.Equals("0") && thId.Equals(p._ThemeId))
						&& (catId.Length==0 || catId.Equals("0"))
						&& (p._CatalogId.Length>0 && !p._CatalogId.Equals("0")))
					{fl=true; break;}

					// # - # -> # - #
					if ((thId.Length > 0 && !thId.Equals("0") && thId.Equals(p._ThemeId))
						&& (catId.Length>0 && !catId.Equals("0") && catId.Equals(p._CatalogId)))
					{fl=true; break;}

					// # - # -> # - NULL
					if ((thId.Length > 0 && !thId.Equals("0") && thId.Equals(p._ThemeId))
						&& (catId.Length>0 && !catId.Equals("0"))
						&& (p._CatalogId.Length==0 || p._CatalogId.Equals("0")))
					{fl=true; break;}

					// NULL - # -> NULL - #
					if ((catId.Length > 0 && !catId.Equals("0") && catId.Equals(p._CatalogId))
						&& (thId.Length==0 || thId.Equals("0"))
						&& (p._ThemeId.Length==0 || p._ThemeId.Equals("0")))
					{fl=true; break;}

					// NULL - # -> # - #
					if ((catId.Length > 0 && !catId.Equals("0") && catId.Equals(p._CatalogId))
						&& (thId.Length==0 || thId.Equals("0"))
						&& (p._ThemeId.Length>0 && !p._ThemeId.Equals("0")))
					{fl=true; break;}

					// # - # -> NULL - #
					if ((catId.Length > 0 && !catId.Equals("0") && catId.Equals(p._CatalogId))
						&& (thId.Length > 0 && !thId.Equals("0"))
						&& (p._ThemeId.Length==0 || p._ThemeId.Equals("0")))
					{fl=true; break;}
				}
				return fl;


		}


		#endregion


		#region SavePositions

		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("proles")?props["proles"]:""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionRoles);		 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSavePositionRolesDelete(w,_pos);
			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSavePositionRolesUpdate(w,_pos);
				else RenderCmdTextSavePositionRolesInsert(w,_pos);

			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("psfolders")?props["psfolders"]:""); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionSFolders);		 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSavePositionSFoldersDelete(w,_pos);
			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSavePositionSFoldersUpdate(w,_pos);
				else RenderCmdTextSavePositionSFoldersInsert(w,_pos);

			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("ptypes")?props["ptypes"]:""); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_PositionTypes);		 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSavePositionTypesDelete(w,_pos);
			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSavePositionTypesUpdate(w,_pos);
				else RenderCmdTextSavePositionTypesInsert(w,_pos);
		}


		void RenderCmdTextSavePositionTypesInsert(StringWriter w, string _position)
		{

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwПозицииУказанийИТТипыЛиц(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSavePositionTypesInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write(")");
			RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;

		}
		void RenderCmdTextSavePositionTypesUpdate(StringWriter w, string _position)
		{


			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwПозицииУказанийИТТипыЛиц SET");
			RenderCmdTextSavePositionTypesInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииУказанийИТТипЛица="+_position);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;


		}

		void RenderCmdTextSavePositionTypesDelete(StringWriter w, string _position)
		{
			w.Write("\nDELETE vwПозицииУказанийИТТипыЛиц WHERE КодПозицииУказанийИТТипЛица="+_position);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		void RenderCmdTextSavePositionTypesInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			PositionType pos = new PositionType(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();


			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");


			if(pos.IsPropModified("catid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодКаталога",pos._CatalogId);
			if(pos.IsPropModified("thid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодТемыЛица",pos._ThemeId);


			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}


		void RenderCmdTextSavePositionSFoldersInsert(StringWriter w, string _position)
		{

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwПозицииУказанийИТПапки(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSavePositionSFoldersInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write(")");
			RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;

		}
		void RenderCmdTextSavePositionSFoldersUpdate(StringWriter w, string _position)
		{


			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwПозицииУказанийИТПапки SET");
			RenderCmdTextSavePositionSFoldersInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииУказанийИТПапка="+_position);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;


		}

		void RenderCmdTextSavePositionSFoldersDelete(StringWriter w, string _position)
		{
			w.Write("\nDELETE vwПозицииУказанийИТПапки WHERE КодПозицииУказанийИТПапка="+_position);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		void RenderCmdTextSavePositionSFoldersInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			PositionSFolder pos = new PositionSFolder(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();


			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");

			if(pos.IsPropModified("sfolderid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодОбщейПапки",pos._SFolderId);
			if(pos.IsPropModified("sfoldername"))	RenderCmdTextParameter(w,ref colpos,ref n,	"ОбщаяПапка",pos._SFolderName,"st");

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}


		void RenderCmdTextSavePositionRolesInsert(StringWriter w, string _position)
		{

			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwПозицииУказанийИТРоли(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSavePositionRolesInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write(")");
			RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;

		}
		void RenderCmdTextSavePositionRolesUpdate(StringWriter w, string _position)
		{


			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwПозицииУказанийИТРоли SET");
			RenderCmdTextSavePositionRolesInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииУказанийИТРоль="+_position);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;


		}

		void RenderCmdTextSavePositionRolesDelete(StringWriter w, string _position)
		{
			w.Write("\nDELETE vwПозицииУказанийИТРоли WHERE КодПозицииУказанийИТРоль="+_position);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}

		void RenderCmdTextSavePositionRolesInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			PositionRole pos = new PositionRole(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();


			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");

			if(pos.IsPropModified("roleid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодРоли",pos._RoleId);
			if(pos.IsPropModified("personid"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодЛица",pos._PersonId,"st");

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=3;
		}

		#endregion

		public StringCollection SearchComplete(V3.Page page,  out bool cancel)
		{
			cancel=false;
            page.JS.Write("document.cookie=\"DlgRez=0;domain={0};path=/\";", Kesco.Lib.Web.Config.Settings.domain);	//сбрасываем DlgRez
            page.JS.Write("document.cookie=\"RetVal='';domain={0};path=/\";", Kesco.Lib.Web.Config.Settings.domain);  //сбрасываем RetVal
			StringCollection col=new StringCollection();

			System.Web.HttpCookie dlgRez = page.Request.Cookies["DlgRez"];
			System.Web.HttpCookie retVal = page.Request.Cookies["RetVal"];
		    if (dlgRez != null && retVal != null && dlgRez.Value.Equals("1") && retVal.Value != _ID)
		    {

		        if (!Regex.IsMatch(retVal.Value, "^\\d+$", RegexOptions.IgnoreCase))
		        {
		            string rSep = V2.Docs.Cookie.RecordSeparator;
		            string uSep = V2.Docs.Cookie.UnitSeparator;

		            Regex r = new Regex(
		                "(?<id>((?!" + uSep + ").)+)" + uSep + "(?<name>((?!" + rSep + ").)+)(" + rSep + "|$)",
		                RegexOptions.IgnoreCase);
		            Match m = r.Match(retVal.Value);

		            while (m.Success)
		            {
		                col.Add(m.Groups["id"].Value);
		                m = m.NextMatch();
		            }
		        }
		        else col.Add(retVal.Value);
		    }
		    else cancel = true;
		    return col;
		}
        
		public void GetMsgExistsDirection(System.IO.TextWriter w, V3.Page page, string _msg, string culture)
		{
			DataTable dt=new DataTable();

			if (_Sotrudnik.Length==0||_Workplace.Length==0) {w.Write(""); return;}
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(string.Format(_SQL_УказанияИТ,_Sotrudnik,_Workplace,_ID),dt);
			if (dt.Rows.Count==0) {w.Write(""); return;}
			w.Write("<div style ='COLOR:red;FONT-SIZE:7pt'>");
				w.Write(_msg);
				V2.Docs.Doc dd=null;
				for(int i=0; i<dt.Rows.Count;i++)
				{
					if(i==0)w.Write("<br>");
					if (i>0) w.Write(",<br>");
					page.RenderLinkDoc(w,dt.Rows[i]["КодДокумента"].ToString());
						dd=new Doc(dt.Rows[i]["КодДокумента"].ToString());
						w.Write("<font color='red' style='font-size:7pt;'>");
						if (dd.Unavailable) w.Write(" #" + dt.Rows[i]["КодДокумента"].ToString());
						else w.Write(" " + (culture.Equals("ru")?dd.FullName:dd.FullNameEng));
						w.Write("</font>");
					page.RenderLinkEnd(w);
				}
			w.Write("</div>");

		}

        public string GetMsgExistsLogin(V3.Page page, string culture, string login, string _msg1, string _msg2)
        {
            if (_Sotrudnik.Length == 0) return "";

            DataTable dt = new DataTable();
            Env.Corporate.Find("SELECT КодСотрудника FROM Инвентаризация.dbo.Сотрудники WHERE КодСотрудника<>" + _Sotrudnik + " AND Login='" + login + "'", dt);

			if (dt.Rows.Count > 0)
                return _msg1;

            dt = new DataTable();
            Env.Docs.Find(@"SELECT КодДокумента 
FROM vwДокументыДокументыДанные ДД (nolock) 
WHERE КодТипаДокумента = 2356 AND КодСотрудника1 <> " + _Sotrudnik + " AND КодДокумента <> " + _ID + " AND Text50_5='" + login + @"'
        AND NOT EXISTS(SELECT * FROM ПодписиДокументов ПД WHERE ПД.КодДокумента = ДД.КодДокумента AND КодИзображенияДокумента IS NULL AND ТипПодписи = 1) 
            ", dt);

            if (dt.Rows.Count > 0)
            {
                StringWriter w = new StringWriter();

                w.Write("<div style ='COLOR:red;FONT-SIZE:7pt'>");
                w.Write(_msg2);

                V2.Docs.Doc dd = null;
                for (int i = 0; i < dt.Rows.Count; i++)
                {                    
                    if (i > 0) w.Write(",<br>");
                    page.RenderLinkDoc(w, dt.Rows[i]["КодДокумента"].ToString());
                    dd = new Doc(dt.Rows[i]["КодДокумента"].ToString());
                    w.Write("<font color='red' style='font-size:7pt;'>");
                       if (dd.Unavailable) w.Write(" #" + dt.Rows[i]["КодДокумента"].ToString());
                       else w.Write(" " + (culture.Equals("ru") ? dd.FullName : dd.FullNameEng));
                    w.Write("</font>");
                    page.RenderLinkEnd(w);
                }

                w.Write("</div>");

                return w.ToString();
            }

 

            return "";
        }

        public string GetMsgExistsEMail(string email, string _msg)
        {
            SearchResult result = FindAccountByEmail(email);
            if (result == null) return "";

            //string distinguishedName = result.Properties["distinguishedName"][0] as string;
            //string name = result.Properties["displayName"] != null
            //                ? result.Properties["displayName"][0] as string
            //                : string.Empty;

            Guid adGuid = new Guid((byte[])(result.Properties["objectGUID"][0]));
            StringCollection emailAddress = new StringCollection();

            for (int i = 0; i < result.Properties["proxyAddresses"].Count; i++)
            {
                if (result.Properties["proxyAddresses"][i].ToString().StartsWith("SMTP", StringComparison.CurrentCultureIgnoreCase))
                    emailAddress.Add(result.Properties["proxyAddresses"][i].ToString().Substring(5).Trim());
            }

            if (_Sotrudnik.Equals(UserByGUID_AD(adGuid))) return "";

            if (emailAddress.Contains(email)) return _msg;

            return "";
        }

        private string UserByGUID_AD(Guid adGuid)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(@"
SELECT * FROM Сотрудники WHERE GUID = @GUID", Kesco.Lib.Web.Config.Settings.DS_user);
            da.SelectCommand.Parameters.AddWithValue("@GUID", adGuid);
            try
            {
                da.Fill(dt);
                if (dt.Rows.Count == 1)
                    return dt.Rows[0]["КодСотрудника"].ToString();
            }
            catch (Exception ex)
            { 
                Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException("Ошибка поиска сотрудника по GUID", ex,da.SelectCommand)); 
            }

            return "";
        }

        public SearchResult FindAccountByEmail(string email)
        {
            string filter = string.Format("(proxyaddresses=SMTP:{0})", email);

            using (DirectoryEntry gc = new DirectoryEntry("GC:"))
            {
                foreach (DirectoryEntry z in gc.Children)
                {
                    using (DirectoryEntry root = z)
                    {
                        using (DirectorySearcher searcher = new DirectorySearcher(root, filter, new string[] { "proxyAddresses", "objectGuid", "displayName", "distinguishedName" }))
                        {
                            searcher.ReferralChasing = ReferralChasingOption.All;
                            SearchResult result = searcher.FindOne();

                            return result;
                        }
                    }
                    break;
                }
            }

            return null;
        }

		public string GetMsgNoSubordination(string _msg)
		{

			if (_Sotrudnik.Length==0||_Supervisor.Length==0) return "";
		    bool isCommonEmployee = Sotrudnik.IsCommonEmployee;
		    if (isCommonEmployee) return "";
		    if (!Sotrudnik.Unavailable || Sotrudnik._Status != "0" || Sotrudnik._Status != "1") return "";

			DataTable dt=new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(string.Format(_SQL_СотрудникПодчинен,_Sotrudnik,_Supervisor),dt);

		    if (dt.Rows.Count == 0)
		    {
            
                dt = new DataTable();
                Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(@"
SELECT ISNULL(dbo.fn_НепосредственныйРуководитель(" + _Sotrudnik + @"),0) КодРуководителя
",dt);

		        if (dt.Rows.Count != 1) return _msg;

		        if (dt.Rows[0]["КодРуководителя"].ToString() != _Supervisor)
		            return _msg;
		    }

			return "";
		}


		public void GetDirectionEquipment(DataTable dt)
		{
			SqlCommand cmd = new SqlCommand( "EXEC sp_ВыданноеПоУказаниюОборудование @КодДокумента" );
			cmd.Parameters.Add("@КодДокумента",_ID);
			Env.Corporate.Find( cmd, dt );
		}

		public Kesco.Lib.Web.DocTypes.Field   SotrudnikParentField		{get{return new Kesco.Lib.Web.DocTypes.Field("1413");}}  //сотрудник
		public string _SotrudnikParent			{get{return GetPropData(SotrudnikParentField);}		set{SetProp(SotrudnikParentField,value);}}
		public Kesco.Lib.Web.Corporate.Employee SotrudnikParent	{get{ return _SotrudnikParent.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_SotrudnikParent);}}

		public Kesco.Lib.Web.DocTypes.Field   TypeAccessDataField		{get{return new Kesco.Lib.Web.DocTypes.Field("1412");}}  //сотрудник
		public string _TypeAccessData			{get{return GetPropData(TypeAccessDataField);}		set{SetProp(TypeAccessDataField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   MailNameField		{get{return new Kesco.Lib.Web.DocTypes.Field("1418");}}  //mailname
		public string _MailName			{get{return GetPropData(MailNameField);}		set{SetProp(MailNameField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   DomainField		{get{return new Kesco.Lib.Web.DocTypes.Field("1419");}}  //domain
		public string _Domain			{get{return GetPropData(DomainField);}		set{SetProp(DomainField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   DisplayNameField		{get{return new Kesco.Lib.Web.DocTypes.Field("1420");}}  //domain
		public string _DisplayName			{get{return GetPropData(DisplayNameField);}		set{SetProp(DisplayNameField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   OsnovanieField			{get{return new Kesco.Lib.Web.DocTypes.Field("1407");}}  // Основание
		public string _Osnovanie
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(OsnovanieField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(OsnovanieField._ID);
				if(value.Length>0) AddBaseDoc(value,OsnovanieField._ID);
			}
		}

		public V2.Docs.Doc	Osnovanie	 {get{ return _Osnovanie.Length==0?null:new V2.Docs.Doc(_Osnovanie);}}

		public Kesco.Lib.Web.DocTypes.Field   SotrudnikField		{get{return new Kesco.Lib.Web.DocTypes.Field("1390");}}  //сотрудник
		public string _Sotrudnik				{get{return GetPropData(SotrudnikField);}		set{SetProp(SotrudnikField,value);}}
		public Kesco.Lib.Web.Corporate.Employee Sotrudnik	{get{ return _Sotrudnik.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_Sotrudnik);}}

		
		public Kesco.Lib.Web.DocTypes.Field   SotrudnikPersonField		{get{return new Kesco.Lib.Web.DocTypes.Field("1470");}}  //лицо сотрудника
		public string _SotrudnikPerson				{get{return GetPropData(SotrudnikPersonField);}		set{SetProp(SotrudnikPersonField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PersonZakazchikField		{get{return new Kesco.Lib.Web.DocTypes.Field("1788");}}  //код лица заказчика
		public string _PersonZakazchik				{get{return GetPropData(PersonZakazchikField);}		set{SetProp(PersonZakazchikField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PersonEmployerField		{get{return new Kesco.Lib.Web.DocTypes.Field("1789");}}  //код лица работодателя 
		public string _PersonEmployer			{get{return GetPropData(PersonEmployerField);}		set{SetProp(PersonEmployerField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   PersonEmployerHeadField		{get{return new Kesco.Lib.Web.DocTypes.Field("1790");}}  //код лица работодателя руководителя
		public string _PersonEmployerHead				{get{return GetPropData(PersonEmployerHeadField);}		set{SetProp(PersonEmployerHeadField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   SotrudnikPostField	{get{return new Kesco.Lib.Web.DocTypes.Field("1391");}}  //должность
		public string _SotrudnikPost			{get{return GetPropData(SotrudnikPostField);}		set{SetProp(SotrudnikPostField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   SupervisorField	{get{return new Kesco.Lib.Web.DocTypes.Field("1392");}}  //руоводитель
		public string _Supervisor				{get{return GetPropData(SupervisorField);}		set{SetProp(SupervisorField,value);}}
		public Kesco.Lib.Web.Corporate.Employee Supervisor	{get{ return _Supervisor.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_Supervisor);}}

		
		public Kesco.Lib.Web.DocTypes.Field   WorkplaceField		{get{return new Kesco.Lib.Web.DocTypes.Field("1394");}}  //рабочее место
		public string _Workplace				{get{return GetPropData(WorkplaceField);}		set{SetProp(WorkplaceField,value);}}
		public V2.Corporate.Location Workplace	{get{ return _Workplace.Length==0?null:new V2.Corporate.Location(_Workplace);}}

		public Kesco.Lib.Web.DocTypes.Field   PhoneEquipField	{get{return new Kesco.Lib.Web.DocTypes.Field("1395");}}  //телефонное оборудование
		public string _PhoneEquip				{get{return GetPropData(PhoneEquipField);}		set{SetProp(PhoneEquipField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   PhoneLinkField		{get{return new Kesco.Lib.Web.DocTypes.Field("1396");}}  //телефонная связь
		public string _PhoneLink				{get{return GetPropData(PhoneLinkField);}		set{SetProp(PhoneLinkField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   RedirectNumField	{get{return new Kesco.Lib.Web.DocTypes.Field("1397");}}  //переадресация на мобильный
		public string _RedirectNum				{get{return GetPropData(RedirectNumField);}		set{SetProp(RedirectNumField,value);}}
        
		public Kesco.Lib.Web.DocTypes.Field   LanguageField{get{return new Kesco.Lib.Web.DocTypes.Field("1426");}}
		public string _Language			{get{return GetPropData(LanguageField);}		set{SetProp(LanguageField,value);}}
        
		public Kesco.Lib.Web.DocTypes.Field   CompTypeField		{get{return new Kesco.Lib.Web.DocTypes.Field("1399");}}  //тип компьтера
		public string _CompType					{get{return GetPropData(CompTypeField);}		set{SetProp(CompTypeField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   AdvEquipField		{get{return new Kesco.Lib.Web.DocTypes.Field("1400");}}  //доп. оборудование на раб месте
		public string _AdvEquip					{get{return GetPropData(AdvEquipField);}		set{SetProp(AdvEquipField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   AccessInternetField{get{return new Kesco.Lib.Web.DocTypes.Field("1401");}}  //доступ в Интернет
		public string _AccessInternet			{get{return GetPropData(AccessInternetField);}		set{SetProp(AccessInternetField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   AccessEthernetField{get{return new Kesco.Lib.Web.DocTypes.Field("1402");}}  //доступ к корпоративной сети
		public string _AccessEthernet			{get{return GetPropData(AccessEthernetField);}		set{SetProp(AccessEthernetField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   LoginField			{get{return new Kesco.Lib.Web.DocTypes.Field("1403");}}  //login
		public string _Login					{get{return GetPropData(LoginField);}		set{SetProp(LoginField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   NoteField			{get{return new Kesco.Lib.Web.DocTypes.Field("1410");}}  //примечание
		public string _Note					{get{return GetPropData(NoteField);}		set{SetProp(NoteField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   TimeExitField		{get{return new Kesco.Lib.Web.DocTypes.Field("1434");}}  //время входа на работу
		public string _TimeExit					{get{return GetPropData(TimeExitField);}		set{SetProp(TimeExitField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   DonosField			{get{return new Kesco.Lib.Web.DocTypes.Field("1433");}}  //оповещать по email
		public string _Donos					{get{return GetPropData(DonosField);}		set{SetProp(DonosField,value);}}
		public string _DonosEmpl				{get{return GetPropData("donos");}		set{SetProp("donos",value);}}

		public Kesco.Lib.Web.DocTypes.Field   DonosUstField			{get{return new Kesco.Lib.Web.DocTypes.Field("1493");}}  //устная объяснительная
		public string _DonosUst					{get{return GetPropData(DonosUstField);}		set{SetProp(DonosUstField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   DonosPisField			{get{return new Kesco.Lib.Web.DocTypes.Field("1494");}}  //письменная объяснительная
		public string _DonosPis					{get{return GetPropData(DonosPisField);}		set{SetProp(DonosPisField,value);}}

		public string _fDonos				{get{return GetPropData("fDonos");}		set{SetProp("fDonos",value);}}


		#region Переехало из V2.Employee

		private const string SQL_ДанныеРуководителя = @"
DECLARE @КодСотрудникаРуководителя int
IF OBJECT_ID('tempdb..#Информация') IS NOT NULL DROP TABLE #Информация


CREATE TABLE #Информация(МояОрганизация int, МойКодСотрудника int, МойКодЛица int, Я varchar(155), МояДолжность varchar(100),
			КодСотрудникаРуководителя int, КодЛицаРуководителя int, Руководитель nvarchar(50), ДолжностьРуководителя varchar(100))

INSERT	#Информация(МойКодСотрудника, МойКодЛица, Я)
SELECT	КодСотрудника, КодЛица, Сотрудник
FROM	Сотрудники WHERE КодСотрудника = @КодСотрудника

UPDATE	X
SET	МояОрганизация = Y.КодЛица,
	МояДолжность = Y.Должность
FROM	#Информация X INNER JOIN (SELECT TOP 1 КодСотрудника, КодЛица, Должность 
				FROM	vwДолжности 
				WHERE	КодСотрудника = @КодСотрудника 
					AND (@ОсновноеМестоРаботы = 0 OR Совместитель=0)
					AND @КодЛицаРаботодателя = 0 OR КодЛица = @КодЛицаРаботодателя
				ORDER BY Совместитель) Y ON X.МойКодСотрудника = Y.КодСотрудника	

SET @КодСотрудникаРуководителя = dbo.fn_НепосредственныйРуководитель(@КодСотрудника)

IF @КодСотрудникаРуководителя IS NOT NULL
BEGIN
	UPDATE	#Информация
	SET	КодСотрудникаРуководителя = Сотрудники.КодСотрудника,
		КодЛицаРуководителя = Сотрудники.КодЛица,
		Руководитель = Сотрудники.ФИО
	FROM	Сотрудники
	WHERE	Сотрудники.КодСотрудника = @КодСотрудникаРуководителя


	UPDATE	X
	SET	ДолжностьРуководителя = vwДолжности.Должность
	FROM	#Информация X INNER JOIN vwДолжности ON X.КодСотрудникаРуководителя = vwДолжности.КодСотрудника AND X.МояОрганизация = vwДолжности.КодЛица
	IF @@ROWCOUNT = 0	
		UPDATE	X
		SET	ДолжностьРуководителя = Y.Должность
		FROM	#Информация X INNER JOIN (SELECT TOP 1 КодСотрудника, КодЛица, Должность 
						FROM vwДолжности WHERE КодСотрудника = @КодСотрудникаРуководителя
						ORDER BY Совместитель) Y ON X.КодСотрудникаРуководителя = Y.КодСотрудника	
END		
		
SELECT * FROM #Информация

DROP TABLE #Информация";

		public DataTable GetSuperVisorEmployee( string emplId )
		{
			DataTable dt = new DataTable();
		    var declare =
		        string.Format(
		            "DECLARE @КодСотрудника int = {0}, @ОсновноеМестоРаботы tinyint = 1, @КодЛицаРаботодателя int = 0", emplId);
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( declare + Environment.NewLine + SQL_ДанныеРуководителя, dt );
			return dt;
		}


		public DataTable GetSuperVisorEmployeeByOrg( string emplId, string employerId )
		{
			DataTable dt = new DataTable();
		    var declare =
		        string.Format(
		            "DECLARE @КодСотрудника int = {0}, @ОсновноеМестоРаботы tinyint = 0, @КодЛицаРаботодателя int = {1}",
		            emplId, "0");// (employerId.Length == 0 ? "0" : employerId));
            Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(declare + Environment.NewLine + SQL_ДанныеРуководителя, dt);
			return dt;
		}


		public DataTable GetEmployeePost( string emplId )
		{
			DataTable dt=new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(@"SELECT Должность, КодЛица FROM vwДолжности WHERE КодСотрудника = " + emplId + " AND Совместитель = 0",dt);
			return dt;
		}

		#endregion

		public Direction( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._Direction;
		}


	    public string CheckSotrudnikPost()
	    {
	        var ret = "";
            if (_Sotrudnik.Length > 0 && !Sotrudnik.Unavailable && !Sotrudnik.IsCommonEmployee)
            {
                if (_SotrudnikPost.Length == 0)
                {
                   ret="сотрудник не имеет должности в штатном расписании";
                }
                else
                {
                    DataTable dt = new DataTable();
                    SqlDataAdapter da =
                        new SqlDataAdapter(
                            "SELECT Должность FROM vwДолжности WHERE КодСотрудника = @КодСотрудника",
                            Kesco.Lib.Web.Config.Settings.DS_user);
                    da.SelectCommand.Parameters.AddWithValue("@КодСотрудника", int.Parse(_Sotrudnik));
                    da.Fill(dt);
                    var fl = false;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (_SotrudnikPost == dt.Rows[i]["Должность"].ToString())
                        {
                            fl = true;
                            break;
                        }
                    }

                    if (!fl)
                        ret = "должность сотрудника не соответствует должности в штатном расписании";
                }
            }
	        return ret;
	    }

        public bool CheckSotrudnikSimRequired()
        {
            if (_Sotrudnik.Length == 0) return false;

            SqlDataAdapter da = new SqlDataAdapter(_SQL_СотрудникуПоДолжностиПоложенаSIM, Kesco.Lib.Web.Config.Settings.DS_user);
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@КодСотрудника", _Sotrudnik);
            da.Fill(dt);

            if (dt.Rows.Count == 1)
                return dt.Rows[0]["НеобходимаSIMКарта"].ToString() != "0";

            return false;
        }
	}
}
