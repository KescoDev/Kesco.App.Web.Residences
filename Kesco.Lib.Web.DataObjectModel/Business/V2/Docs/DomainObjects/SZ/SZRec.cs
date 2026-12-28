using System;
using System.Data;
using System.Collections;
using System.Collections.Specialized;
using System.Xml;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	public class SZRec:Doc
	{
		public class Position: Kesco.Lib.Web.Entities.Entity
		{
			public const string tableName="Документы..vwПозицииСлужебокНаЗапись";
			public const string keyName = "КодПозицииСлужебокНаЗапись";
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping
			{
				get{return defaultMapping;}
			}

			public string _Doc	{get{return GetProp("doc");} set{ SetProp("doc",value);}}
			public string _UncPath		{get{return GetProp("unc");}set{ SetProp("unc",value);}}
			public string _Size	{get{return GetProp("size");}set{ SetProp("size",value);}}
			public string _Changed {get{return GetProp("changed");}set{ SetProp("changed",value);}}
			public string _Hash {get{return GetProp("hash");}set{ SetProp("hash",value);}}

			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Resources.Find(string.Format("SELECT * FROM {0} WHERE {1}={2}",tableName,keyName, _ID),dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			public void RenderCmdDelete(StringWriter w)
			{
				w.Write("\nDELETE {0} WHERE {1}={2}",tableName,keyName,_ID);
			}
			public void RenderCmdInsert(StringWriter w)
			{
				ArrayList arr = new ArrayList();

				arr.Add(new CmdParam("КодДокумента","@id"));	//предполагается что вне документа не сохранятеся
				// потом надо сделать доступ к значению по имени, чтоб можно было переопределять
				// tran.AddParameter("КодДокумента",_Doc);
				// tran.AddParameter("КодДокумента","@id");

				arr.Add(new CmdParam("ФайлПуть",GetSqlLiteral(_UncPath)));
				arr.Add(new CmdParam("ФайлРазмер",_Size));
				arr.Add(new CmdParam("ФайлИзменен",GetSqlLiteral(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Changed,DateTime.MaxValue))));
				arr.Add(new CmdParam("ФайлХэш",GetSqlLiteral(_Hash)));

				if(arr.Count>0)
					RenderCmdTextInsert(w,tableName,arr);
			}


			public void AppendUpdateParams(ArrayList arr)
			{
				if(IsPropModified("unc")) arr.Add(new CmdParam("ФайлПуть",GetSqlLiteral(_UncPath)));
				if(IsPropModified("size")) arr.Add( new CmdParam("ФайлРазмер",_Size));
				if(IsPropModified("changed")) arr.Add(new CmdParam("ФайлИзменен",GetSqlLiteral(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Changed,DateTime.MaxValue))));
				if(IsPropModified("hash")) arr.Add(new CmdParam("ФайлХэш",GetSqlLiteral(_Hash)));
			}
			public void RenderCmdUpdate(StringWriter w)
			{
				ArrayList arr = new ArrayList();
				AppendUpdateParams(arr);

				if(arr.Count>0)
					RenderCmdTextUpdate(w,tableName,arr,
						new CmdParam(keyName,_ID));
			}

			static Position()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add(keyName,"id");
				defaultMapping.Add("КодДокумента","doc");
				defaultMapping.Add("ФайлПуть","unc");
				defaultMapping.Add("ФайлХэш","hash");
				defaultMapping.Add("ФайлРазмер","size");
				defaultMapping.Add("ФайлИзменен","changed");
			}


			public Position(string id):base(id,"szRecPos",Kesco.Lib.Web.DataObjectModel.Env.Docs){}
		}


		public class RecordingDevice: Kesco.Lib.Web.Entities.Entity
		{
			public const string tableName="Документы..УстройстваЗаписи";
			public const string keyName="КодУстройстваЗаписи";

			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping
			{
				get{return defaultMapping;}
			}

			public string _Name{get{return GetProp("name");}set{ SetProp("name",value);}}

			public string _CmdFileName{get{return GetProp("cmdName");}}
			public string _CmdArguments{get{return GetProp("cmdArgs");}}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Resources.Find(string.Format("SELECT  * FROM {0} WHERE {1}={2}",tableName,keyName,_ID),dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}

			static RecordingDevice()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add(keyName,"id");
				defaultMapping.Add("УстройствоЗаписи","name");
				defaultMapping.Add("Команда","cmdName");
				defaultMapping.Add("Аргументы","cmdArgs");
			}
			public RecordingDevice(string id):base(id,"szRecDev",Kesco.Lib.Web.DataObjectModel.Env.Docs){}
		}


		public Kesco.Lib.Web.DocTypes.Field   PurposeField	{get{return new Kesco.Lib.Web.DocTypes.Field("820");}}	//Цель
		public Kesco.Lib.Web.DocTypes.Field   DeviceField		{get{return new Kesco.Lib.Web.DocTypes.Field("844");}}	//Носитель
		public Kesco.Lib.Web.DocTypes.Field   PositionsField	{get{return new Kesco.Lib.Web.DocTypes.Field("538");}} //Список файлов

		public string _Purpose {get{return GetPropData(PurposeField);} set{ SetProp(PurposeField,value);}}
		public string _Device {get{return GetPropData(DeviceField);} set{ SetProp(DeviceField,value);}}

		public string _Positions {get{return GetProp("pos",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));} set{ SetProp("pos",value);}}


		/// <summary>
		/// документ подписан ролью 15
		/// </summary>
		/// <returns></returns>
		public bool CanRecord()
		{
			return true;
			//return !New&&Signed&&!Finished&&SignedByRole(Kesco.Business.V2.Corporate.Role._АдминистраторФинансовыхТранзакций);
		}

		public bool CheckFileDest(string sourcePath, string destinationPath)
		{
			byte[] destHash, sourceHash;
			long destSize, sourceSize;
			DateTime destChanged, sourceChanged;

			if (!File.Exists(sourcePath))
				return false;

			System.Security.Cryptography.MD5CryptoServiceProvider p = new System.Security.Cryptography.MD5CryptoServiceProvider();

			using(System.IO.FileStream fs=File.Open(sourcePath, FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
			{
				sourceHash = p.ComputeHash(fs);
				sourceSize = fs.Length;
				sourceChanged = File.GetLastWriteTimeUtc(sourcePath);
			}
				
			using(System.IO.FileStream fs=File.Open(destinationPath, FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
			{
				destHash = p.ComputeHash(fs);
				destSize = fs.Length;
				destChanged = File.GetLastWriteTimeUtc(destinationPath);
			}

			if (System.Convert.ToBase64String(sourceHash) != System.Convert.ToBase64String(destHash) || sourceSize != destSize || sourceChanged != destChanged)
				return false;

			return true;
		}

		public StringCollection NotWritedPositions
		{
			get { return notwrited; }
		}

		public StringCollection ChangedPositions
		{
			get { return changed; }
		}

		public string GetFileHash(string path)
		{
			if (!File.Exists(path))
				return string.Empty;

			System.Security.Cryptography.MD5CryptoServiceProvider p = new System.Security.Cryptography.MD5CryptoServiceProvider();
			using(System.IO.FileStream fs=File.Open(path, FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
			{
				//return System.Convert.ToBase64String(p.ComputeHash(fs));
				return Bytes2Str(p.ComputeHash(fs));
			}
		}

		public string Bytes2Str(byte[] bytes)
		{
			System.Text.StringBuilder b = new System.Text.StringBuilder(40);
			foreach(byte bt in bytes) b.Append(bt.ToString("x").PadLeft(2,'0').ToUpper());
			return b.ToString();
		}

		//запись
		public StringCollection Record()
		{
			if(!CanRecord())
				throw new Exception("Запись невозможна, отсутсвует разрешение.");

			foreach(Position pos in Positions)
			{
				string[] files = pos._UncPath.Split(@"\".ToCharArray());
				string destinationCopy = string.Format(@"{0}\{1}" , Device._Name, 
					(files.Length == 0 ? files[files.Length]: files[files.Length - 1]));

				if (GetFileHash(pos._UncPath) != pos._Hash)
				{
					changed.Add(pos._UncPath);
				}
				else if (GetFileHash(pos._UncPath) != pos._Hash)
				{
					notwrited.Add(pos._UncPath);
				}
				else
				{
					if (!File.Exists(destinationCopy))
						System.IO.File.Copy(pos._UncPath, destinationCopy);
				}
			}

			return changed;
		}


		public RecordingDevice Device { get{return _Device.Length>0?new RecordingDevice(_Device):null;}}


		public string XmlData
		{
			get
			{
				XmlDocument xml = new XmlDocument();
				xml.AppendChild(xml.CreateElement("Files"));
				XmlElement el;
				foreach(Position pos in Positions)
				{
					
					xml.DocumentElement.AppendChild(el=xml.CreateElement("File"));
					el.SetAttribute("id",pos._ID);
					el.SetAttribute("unc",pos._UncPath);
					el.SetAttribute("size",pos._Size);
					el.SetAttribute("changed",pos._Changed);
					el.SetAttribute("hash",pos._Hash);
				}
				return xml.OuterXml;
			}
			set
			{
				StringCollection col = new StringCollection();
				int id;

				Position pos;
				XmlDocument xml = new XmlDocument();
				if(value.Length>0) xml.LoadXml(value);
				foreach(XmlElement el in xml.SelectNodes("Files/File"))
				{
					id=int.Parse(el.GetAttribute("id"));
					if(id>0) pos=new Position(id.ToString());
					else
					{
						pos = new Position(Kesco.Lib.Web.Entities.Entity.GetNewID());
						pos._Doc = this._ID;
					}

					pos._UncPath=el.GetAttribute("unc");
					pos._Size=el.GetAttribute("size");
					pos._Changed=el.GetAttribute("changed");
					pos._Hash=el.GetAttribute("hash");

					col.Add(pos._ID);
				}

				_Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}
		}

		public ArrayList Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				ArrayList arr = new ArrayList();
				foreach(string posID in col)
					arr.Add(new Position(posID));

				return arr;
			}
		}


		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT * FROM Документы..vwПозицииСлужебокНаЗапись WHERE КодДокумента="+_ID,dt);
			
			Position pos;
		
			StringCollection col=new StringCollection();
			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new Position(dt.Rows[i]["КодПозицииСлужебокНаЗапись"].ToString());
				pos.Populate(dt.Rows[i],Position.DefaultMapping);
				col.Add(pos._ID);
			}	
			props["pos"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}
	

		protected override void RenderCmdTextSavePositions(System.IO.StringWriter w)
		{
			base.RenderCmdTextSavePositions (w);
			RenderCmdTextSaveFiles(w);
		}

		protected void RenderCmdTextSaveFiles(StringWriter w)
		{
			StringCollection del;
			StringCollection ins;
	
			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("pos")?props["pos"]:""); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);	 //inserted

			Position pos;
			ArrayList arr= new ArrayList();
			

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
				{
					new Position(_pos).RenderCmdDelete(w);
					RenderCmdTextOnError(w);
					modifiedCounter++;
				}

			foreach(string _pos in ins)
			{
				pos = new Position(_pos);
				if(del.Contains(_pos))
				{
					arr.Clear();
					pos.AppendUpdateParams(arr);
					if(arr.Count>0)
					{
						RenderCmdTextUpdate(w,Position.tableName,arr,new CmdParam(Position.keyName,pos._ID));
						RenderCmdTextOnError(w);
						modifiedCounter++;
					}
				}
				else
				{
					new Position(_pos).RenderCmdInsert(w);
					RenderCmdTextOnError(w);
					modifiedCounter++;
				}
				
			}
		}


		private StringCollection changed;
		private StringCollection notwrited;

		public SZRec(string id):base(id)
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._SZRec;
			changed = new StringCollection();
			notwrited = new StringCollection();
		}
	}
}

