using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DocTypes;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	public class AktSpisaniyaEq:Doc
	{
//		public virtual Field OrganizationField			{get{return new Kesco.Lib.Web.DocTypes.Field("1547");}}
		public virtual Field ValutaField				{get{return new Kesco.Lib.Web.DocTypes.Field("1543");}}
		public virtual Field PositionsField				{get{return new Kesco.Lib.Web.DocTypes.Field("1550");}}
		public virtual Field RukovoditelField			{get{return new Kesco.Lib.Web.DocTypes.Field("1549");}}
		public virtual Field RukovoditelPostField		{get{return new Kesco.Lib.Web.DocTypes.Field("1545");}}
		public virtual Field PrichinaSpisaniyaField		{get{return new Kesco.Lib.Web.DocTypes.Field("1548");}}
		public virtual Field OrganizationNameField		{get{return new Kesco.Lib.Web.DocTypes.Field("1546");}}
		public virtual Field IsBuhField					{get{return new Kesco.Lib.Web.DocTypes.Field("1544");}}
		public virtual Field DateInvField				{get{return new Kesco.Lib.Web.DocTypes.Field("1551");}}
		public virtual Field BuhPersonField				{get{return new Kesco.Lib.Web.DocTypes.Field("1563");}} //бухгалтерия

//		public string _Organization			{get{return GetPropData(OrganizationField);}			set{SetProp(OrganizationField,value);}}
		public string _BuhPerson			{get{return GetPropData(BuhPersonField);}				set{SetProp(BuhPersonField,value);}}
		public string _Valuta				{get{return GetPropData(ValutaField);}					set{SetProp(ValutaField,value);}}
		public string _Rukovoditel			{get{return GetPropData(RukovoditelField);}				set{SetProp(RukovoditelField,value);}}
		public string _RukovoditelPost		{get{return GetPropData(RukovoditelPostField);}			set{SetProp(RukovoditelPostField,value);}}
		public string _PrichinaSpisaniya	{get{return GetPropData(PrichinaSpisaniyaField);}		set{SetProp(PrichinaSpisaniyaField,value);}}
		public string _OrganizationName		{get{return GetPropData(OrganizationNameField);}		set{SetProp(OrganizationNameField,value);}}
		public string _IsBuh				{get{return GetPropData(IsBuhField);}				set{SetProp(IsBuhField,value);}}
		public string _DateInv				{get{return GetPropData(DateInvField);}				set{SetProp(DateInvField,value);}}
//		public string _Positions			{get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));} set{SetProp("positions",value);}}


		public static string FindByEquipment(string _Equipment)
		{
			if(_Equipment.Length==0) return "";
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT КодДокумента FROM vwПозицииАктовСписанияОборудования WHERE КодОборудования=" + _Equipment, dt );

			if(dt.Rows.Count>0) return dt.Rows[0][0].ToString();
			return "";
		}

		public string GetEquipmentIDs()
		{
			string ids = "";
			DataTable dt = new DataTable();
			module.Find("SELECT КодОборудования FROM vwПозицииАктовСписанияОборудования WHERE КодДокумента=" + _ID, dt);

			foreach ( DataRow r in dt.Rows )
				ids += (ids.Length == 0 ? "" : ",") + r[0].ToString();

			return ids;
		}

		public StringCollection GetUndiscardedEquipment()
		{
			StringCollection col=new StringCollection();

			string ids=this.GetEquipmentIDs();
			if(ids.Length>0)
			{
				DataTable dt = new DataTable();
				Env.Corporate.Find( "SELECT КодОборудования FROM vwОборудование WHERE КодОборудования IN (" + ids + ") AND КодДокументаСписания IS NULL", dt );

				foreach(DataRow r in dt.Rows)
					col.Add(r[0].ToString());
			}
			return col;
		}

		public V2.Person BuhPerson		{get{return _BuhPerson.Length>0?null:new Person(_BuhPerson);}}
		public V2.Resources.Currency Valuta	{get{return _Valuta.Length==0?null:new V2.Resources.Currency(_Valuta);}}
		public Kesco.Lib.Web.Corporate.Employee Rukovoditel {get{return _Rukovoditel.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_Rukovoditel);}}
		public DateTime DateInv {get{return _DateInv.Length==0?DateTime.MinValue:Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateInv);}}
		public bool IsBuh {get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_IsBuh);} set{_IsBuh=Kesco.Lib.Web.ConvertExtention.Convert.Bool2Str(value);}}

//		public AktSpisaniyaEqPosition[] Positions
//		{
//			get
//			{
//				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
//				AktSpisaniyaEqPosition[] arr = new AktSpisaniyaEqPosition[col.Count];
//				for(int i=0;i<arr.Length;i++) arr[i] = new AktSpisaniyaEqPosition(col[i]);
//				return arr;
//
//			}
//
//		}

//		public class cc:IComparer
//		{
//			#region IComparer Members
//
//			public int Compare(object x, object y)
//			{
//				AktSpisaniyaEqPosition px = x as AktSpisaniyaEqPosition;
//				AktSpisaniyaEqPosition py = y as AktSpisaniyaEqPosition;
//
//
//				if(px.ID<0 && py.ID<0) return -1*(py.ID-px.ID);
//				else if(px.ID<0) return -1;//p1
//				else if(py.ID<0) return -1;	else 
//					return string.Compare(px._EquipmentName,py._EquipmentName,true);
//			}
//
//			#endregion
//
//		}


//		public IEnumerator GetEnumerator4PositionsOrderedByEquipmentName()
//		{
//
//			ArrayList list = new ArrayList();
//			foreach(AktSpisaniyaEqPosition pos in Positions) list.Add(pos);
//			list.Sort(new cc());
//			return list.GetEnumerator();
//		}
//		public void LoadPositions()
//		{
//			DataTable dt = new DataTable();
//			module.Find("SELECT vwПозицииАктовСписанияОборудования.* FROM vwПозицииАктовСписанияОборудования WHERE КодДокумента="+_ID+" ORDER BY Оборудование",dt);
//
//			AktSpisaniyaEqPosition pos;
//			StringCollection col=new StringCollection();
//
//			for(int i=0;i<dt.Rows.Count;i++)
//			{
//				pos=new AktSpisaniyaEqPosition(dt.Rows[i]["КодПозицииАктовСписанияОборудования"].ToString());
//				pos.Populate(dt.Rows[i],AktSpisaniyaEqPosition.DefaultMapping);
//				col.Add(pos._ID);
//			}
//
//			props["positions"]=Collection2Str(col);
//		}
//



		public void ClearPositions()
		{
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
			SqlCommand cm = new SqlCommand("DELETE FROM vwПозицииАктовСписанияОборудования WHERE КодДокумента=" + this._ID, cn);
			try
			{
				cn.Open();
				cm.ExecuteNonQuery();
			}
			finally
			{
				cn.Close();
			}
		}

		private void CreateTempTable(SqlCommand cm)
		{
			cm.CommandText = @"
IF EXISTS (SELECT * FROM TempDB.dbo.sysobjects WHERE [name] = '##ПозицииАктовСписанияОборудования')
	DROP TABLE ##ПозицииАктовСписанияОборудования

CREATE TABLE [##ПозицииАктовСписанияОборудования] (
	[КодПозицииАктовСписанияОборудования] [int] IDENTITY (1, 1) NOT NULL ,
	[КодДокумента] [int] NOT NULL ,
	[КодОборудования] [int] NOT NULL ,
	[Оборудование] [nvarchar] (300) COLLATE Cyrillic_General_CI_AS NOT NULL ,
	[SN] [varchar] (50) COLLATE Cyrillic_General_CI_AS NOT NULL ,
	[ИнвентарныйНомер] [nvarchar] (50) COLLATE Cyrillic_General_CI_AS NULL ,
	[ПричинаСписания] [nvarchar] (500) COLLATE Cyrillic_General_CI_AS NOT NULL ,
	[ОстаточнаяСтоимость] [money] NULL ,
	[ДатаПоступления] [datetime] NOT NULL ,
	[Арендатор] [nvarchar] (50) COLLATE Cyrillic_General_CI_AS NOT NULL ,
	[Сотрудник] [nvarchar] (55) COLLATE Cyrillic_General_CI_AS NOT NULL ,
	[Изменил] [int] NOT NULL ,
	[Изменено] [datetime] NOT NULL 
) ON [PRIMARY]";
			cm.ExecuteNonQuery();
		}

		public void FillPositions(DataTable dt)
		{
			//ClearPositions();
			SqlConnection cn=new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
			SqlCommand cm=new SqlCommand("",cn);
			//Создадим временную таблицу

			string sql=@"
INSERT INTO ##ПозицииАктовСписанияОборудования 
(КодДокумента, КодОборудования, Оборудование, SN, ИнвентарныйНомер, ПричинаСписания, ОстаточнаяСтоимость, ДатаПоступления, Арендатор, Сотрудник, Изменил, Изменено) VALUES
(@КодДокумента, @КодОборудования, @Оборудование, @SN, @ИнвентарныйНомер, @ПричинаСписания, @ОстаточнаяСтоимость, @ДатаПоступления, @Арендатор, @Сотрудник, @Изменил, @Изменено)";

			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			try
			{
				cn.Open();
				CreateTempTable(cm);

				SqlParameter pКодДокумента=cm.Parameters.Add("@КодДокумента",SqlDbType.Int,4);
				pКодДокумента.Value=this.ID;
				SqlParameter pИзменил=cm.Parameters.Add("@Изменил",SqlDbType.Int,4);
				pИзменил.Value=p._CurrentEmployee.Length==0?1:int.Parse(p._CurrentEmployee);
				SqlParameter pИзменено=cm.Parameters.Add("@Изменено",SqlDbType.DateTime,8);
				pИзменено.Value=DateTime.UtcNow;

				SqlParameter pКодОборудования=cm.Parameters.Add("@КодОборудования",SqlDbType.Int,4);
				SqlParameter pОборудование=cm.Parameters.Add("@Оборудование",SqlDbType.NVarChar,300);
				SqlParameter pSN=cm.Parameters.Add("@SN",SqlDbType.VarChar,50);
				SqlParameter pИнвентарныйНомер=cm.Parameters.Add("@ИнвентарныйНомер",SqlDbType.NVarChar,50);
				SqlParameter pПричинаСписания=cm.Parameters.Add("@ПричинаСписания",SqlDbType.NVarChar,500);
				SqlParameter pОстаточнаяСтоимость=cm.Parameters.Add("@ОстаточнаяСтоимость",SqlDbType.Money,8);
				SqlParameter pДатаПоступления=cm.Parameters.Add("@ДатаПоступления",SqlDbType.DateTime,8);
				SqlParameter pАрендатор=cm.Parameters.Add("@Арендатор",SqlDbType.NVarChar,50);
				SqlParameter pСотрудник=cm.Parameters.Add("@Сотрудник",SqlDbType.NVarChar,55);

				cm.CommandText=sql;
				foreach(DataRow r in dt.Rows)
				{
					pКодОборудования.Value=r["КодОборудования"];
					pОборудование.Value=r["Оборудование"];
					pSN.Value=r["SN"];
					pИнвентарныйНомер.Value=r["ИнвентарныйНомер"];
					pПричинаСписания.Value=r["ПричинаСписания"];
					pОстаточнаяСтоимость.Value=r["ОстаточнаяСтоимость"];
					pДатаПоступления.Value=r["ДатаПоступления"];
					pАрендатор.Value=r["Арендатор"];
					pСотрудник.Value=r["Сотрудник"];
					cm.ExecuteNonQuery();
				}
				//теперь перекинем из временной таблицы в основную
					cm.CommandText = @"
INSERT INTO vwПозицииАктовСписанияОборудования
	(КодДокумента, КодОборудования, Оборудование, SN, ИнвентарныйНомер, ПричинаСписания, ОстаточнаяСтоимость, ДатаПоступления, Арендатор, Сотрудник, Изменил, Изменено)
SELECT КодДокумента, КодОборудования, Оборудование, SN, ИнвентарныйНомер, ПричинаСписания, ОстаточнаяСтоимость, ДатаПоступления, Арендатор, Сотрудник, Изменил, Изменено
FROM ##ПозицииАктовСписанияОборудования t
WHERE NOT EXISTS(SELECT КодДокумента FROM ПозицииАктовСписанияОборудования p WHERE p.КодОборудования=t.КодОборудования)

DELETE FROM vwПозицииАктовСписанияОборудования
WHERE КодДокумента = @КодДокумента AND NOT EXISTS (SELECT * FROM ##ПозицииАктовСписанияОборудования t WHERE t.КодОборудования = vwПозицииАктовСписанияОборудования.КодОборудования)

DROP TABLE ##ПозицииАктовСписанияОборудования";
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
		}


//		protected override void RenderCmdTextBeforeInsertUpdate(StringWriter w)
//		{
//			base.RenderCmdTextBeforeInsertUpdate (w);
//			StringCollection del;
//			StringCollection ins;
//
//			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
//			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);	 //inserted
//
//			foreach(string _pos in del)
//				if(!ins.Contains(_pos))
//				{
//					RenderCmdTextSavePositionDelete(w,_pos);
//				}
//		}
//		void RenderCmdTextSavePositionInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
//		{
//			AktSpisaniyaEqPosition pos = new AktSpisaniyaEqPosition(_position);
//			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
//			if( pos.IsPropModified("equipment")
//				||pos.IsPropModified("equipmentName")
//				||pos.IsPropModified("sn")
//				||pos.IsPropModified("invNum")
//				||pos.IsPropModified("discardingCause")
//				||pos.IsPropModified("residualValue")
//				||pos.IsPropModified("acquisitionDate")
//				||pos.IsPropModified("arendator")
//				||pos.IsPropModified("user")
//				)
//			{
//				RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"КодОборудования",pos._Equipment);
//				RenderCmdTextParameter(w,ref colpos,ref n,	"Оборудование",pos._EquipmentName,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"SN",pos._SN,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"ИнвентарныйНомер",pos._InvNum,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"ПричинаСписания",pos._DiscardingCause,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"ОстаточнаяСтоимость",pos._ResidualValue);
//				RenderCmdTextParameter(w,ref colpos,ref n,	"ДатаПоступления",pos._AcquisitionDate,"dt");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"Арендатор",pos._Arendator,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"Сотрудник",pos._User,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
//				RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда
//				n-=3;
//			}
//		}
//

//		protected override void RenderCmdTextSavePositions(System.IO.StringWriter w)
//		{
//			base.RenderCmdTextSavePositions (w);
//
//			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
//			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);		 //inserted
//
//			foreach(string _pos in del)
//				if(!ins.Contains(_pos))
//					RenderCmdTextSavePositionDelete(w,_pos);
//			foreach(string _pos in ins)
//				if(del.Contains(_pos)) RenderCmdTextSavePositionUpdate(w,_pos);
//				else RenderCmdTextSavePositionInsert(w,_pos);
//		}

//		protected override void RenderCmdTextSavePositions(StringWriter w)
//		{
//			StringCollection del;
//			StringCollection ins;
//			//FactUSL
//
//			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
//			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);	 //inserted
//
//			foreach(string _pos in ins)
//			{
//
//				if(del.Contains(_pos))
//				{
//						//w.Write("\nSET @moveID="+_pos + " --UpdUsl");
//					RenderCmdTextSavePositionUpdate(w,_pos);
//				}
//				else {RenderCmdTextSavePositionInsert(w,_pos);}
//
//			}
//		}
//
//
//		void RenderCmdTextSavePositionInsert(StringWriter w, string _position)
//		{
//
//			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
//
//			w.Write("\nINSERT vwПозицииАктовСписанияОборудования(");
//			colpos=w.GetStringBuilder().Length;
//			w.Write("\n)VALUES(");
//			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
//			w.Write(")");
//
//			if(n>0)	modifiedCounter+=n;
//			else w.GetStringBuilder().Length=pos;
//
//		}
//		void RenderCmdTextSavePositionUpdate(StringWriter w, string _position)
//		{
//
//
//			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
//
//			w.Write("\nUPDATE vwПозицииАктовСписанияОборудования SET");
//			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
//			w.Write("\nWHERE КодПозицииАктовСписанияОборудования="+_position);
//
//			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
//			else modifiedCounter+=n;
//
//
//		}
//
//		void RenderCmdTextSavePositionDelete(StringWriter w, string _position)
//		{
//			w.Write("\nDELETE vwПозицииАктовСписанияОборудования WHERE КодПозицииАктовСписанияОборудования="+_position);
//			RenderCmdTextOnError(w);
//			modifiedCounter++;
//		}
//

		public void Discard()
		{
			string sql = "";
			string ids = this.GetEquipmentIDs();

			if ( ids.Length > 0 )
			using(SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_user))
			{
				cn.Open();

				if ( this._IsBuh.Equals("1") )
					sql = "UPDATE ОборудованиеБухУчета SET КодДокументаСписания={0}, До='{1}' WHERE До IS NULL AND КодОборудования IN({2}) ";

				sql += "UPDATE vwОборудование SET КодДокументаСписания={0}, Списано='{1}' WHERE КодОборудования IN({2}) ";
				sql += "UPDATE ОборудованиеСотрудников SET До = '{1}' WHERE КодОборудования IN({2}) AND До IS NULL";

				SqlCommand cm = new SqlCommand(String.Format(sql, this._ID, this._Date, ids), cn);
				cm.ExecuteNonQuery();
			}
		}

		public AktSpisaniyaEq(string id):base(id){this._Type=Kesco.Lib.Web.DocTypes.DocType._AktSpisaniyaEq;}

	}

	public class AktSpisaniyaEqPosition
	{
		public string _ID;
		public string _Document;
		public string _Equipment;
		public string _EquipmentName;
		public string _SN;
		public string _InvNum;
		public string _DiscardingCause;
		public string _AcquisitionDate;
		public string _ResidualValue;
		public string _Arendator;
		public string _User;
		public string _Editor;
		public string _Edited;
		public decimal ResidualValue {get{return _ResidualValue.Length==0?0m:Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_ResidualValue);}}


		private void Init(DataRow r)
		{
			_ID=r["КодПозицииАктовСписанияОборудования"].ToString();
			_Document=r["КодДокумента"].ToString();
			_Equipment=r["КодОборудования"].ToString();
			_EquipmentName=r["Оборудование"].ToString();
			_SN=r["SN"].ToString();
			_InvNum=r["ИнвентарныйНомер"]==DBNull.Value?"":r["ИнвентарныйНомер"].ToString();
			_DiscardingCause=r["ПричинаСписания"].ToString();
			_ResidualValue=r["ОстаточнаяСтоимость"]==DBNull.Value?"":Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str((decimal)r["ОстаточнаяСтоимость"], 0);
			_Arendator=r["Арендатор"].ToString();
			_User=r["Сотрудник"].ToString();
			_AcquisitionDate=Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str((DateTime)r["ДатаПоступления"]);
		}

		public void Load(string id)
		{
			DataTable dt=new DataTable();
			Env.Docs.Find( "SELECT * FROM vwПозицииАктовСписанияОборудования WHERE КодПозицииАктовСписанияОборудования=" + id, dt );

			if(dt.Rows.Count==0) return;
			Init(dt.Rows[0]);
		}

		public AktSpisaniyaEqPosition(){}

		public AktSpisaniyaEqPosition(string id)
		{
			Load(id);
		}

		public AktSpisaniyaEqPosition(DataRow r)
		{
			Init(r);
		}

		public void Save()
		{
			string sql="";
			SqlConnection cn=new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
			SqlCommand cm=new SqlCommand("",cn);
			if(_ID.Length==0)
			{
				sql=@"
INSERT INTO vwПозицииАктовСписанияОборудования (КодДокумента, КодОборудования, Оборудование, SN, ИнвентарныйНомер, ПричинаСписания, ОстаточнаяСтоимость, ДатаПоступления, Арендатор, Сотрудник, Изменил, Изменено)
VALUES (@КодДокумента, @КодОборудования, @Оборудование, @SN, @ИнвентарныйНомер, @ПричинаСписания, @ОстаточнаяСтоимость, @ДатаПоступления, @Арендатор, @Сотрудник, @Изменил, GETUTCDATE())
SELECT SCOPE_IDENTITY()";
				cm.Parameters.Add("@КодДокумента",int.Parse(this._Document));
			}
			else
			{
				sql=@"
UPDATE vwПозицииАктовСписанияОборудования
SET	КодОборудования = @КодОборудования, 
	Оборудование = @Оборудование, SN = @SN, ИнвентарныйНомер = @ИнвентарныйНомер, ПричинаСписания = @ПричинаСписания,
	ОстаточнаяСтоимость = @ОстаточнаяСтоимость, ДатаПоступления = @ДатаПоступления,
	Арендатор = @Арендатор, Сотрудник = @Сотрудник
WHERE КодПозицииАктовСписанияОборудования = @КодПозицииАктовСписанияОборудования";

				cm.Parameters.Add("@КодПозицииАктовСписанияОборудования",int.Parse(this._ID));
			}

			cm.CommandText=sql;


			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			cm.Parameters.Add("@Изменил",p._CurrentEmployee);

			cm.Parameters.Add("@КодОборудования",int.Parse(this._Equipment));
			cm.Parameters.Add("@Оборудование",this._EquipmentName);
			cm.Parameters.Add("@SN",this._SN);
			cm.Parameters.Add("@ИнвентарныйНомер",this._InvNum);
			cm.Parameters.Add("@ПричинаСписания",this._DiscardingCause);

			SqlParameter pОстаточнаяСтоимость = cm.Parameters.Add("@ОстаточнаяСтоимость", SqlDbType.Money, 8);
			if (_ResidualValue.Length == 0)
				pОстаточнаяСтоимость.Value = DBNull.Value;
			else
				pОстаточнаяСтоимость.Value = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(this._ResidualValue);

			cm.Parameters.Add("@ДатаПоступления",Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_AcquisitionDate));
			cm.Parameters.Add("@Арендатор",this._Arendator);
			cm.Parameters.Add("@Сотрудник",this._User);

			try
			{
				cn.Open();
				if(_ID.Length==0)
				{
					object newID=cm.ExecuteScalar();
					if(newID!=null && newID!=DBNull.Value)
					{
						this._ID=newID.ToString();
					}
				}
				else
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
		}


		public static void DeletePosition(string id)
		{
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
			SqlCommand cm = new SqlCommand("DELETE FROM vwПозицииАктовСписанияОборудования WHERE КодПозицииАктовСписанияОборудования=" + id, cn);
			try
			{
				cn.Open();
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
		}
	}

	#region Old Positions
//	public class AktSpisaniyaEqPosition: Kesco.Lib.Web.Entities.Entity
//	{
//		static StringDictionary defaultMapping;
//		public static StringDictionary DefaultMapping{get{return defaultMapping;}}
//
//
//		public string _Document	{get{return GetProp("doc");} set{ SetProp("doc",value);}}
//		public string _Equipment	{get{return GetProp("equipment");} set{ SetProp("equipment",value);}}
//		public string _EquipmentName	{get{return GetProp("equipmentName");} set{ SetProp("equipmentName",value);}}
//		public string _SN		{get{return GetProp("sn");} set{ SetProp("sn",value);}}
//		public string _InvNum	{get{return GetProp("invNum");} set{ SetProp("invNum",value);}}
//		public string _DiscardingCause	{get{return GetProp("discardingCause");} set{ SetProp("discardingCause",value);}}
//		public string _AcquisitionDate	{get{return GetProp("acquisitionDate");} set{ SetProp("acquisitionDate",value);}}
//		public string _ResidualValue	{get{return GetProp("residualValue");} set{ SetProp("residualValue",value);}}
//		public string _Arendator	{get{return GetProp("arendator");} set{ SetProp("arendator",value);}}
//		public string _User	{get{return GetProp("user");} set{ SetProp("user",value);}}
//		public string _Editor	{get{return GetProp("editor");} set{ SetProp("editor",value);}}
//		public string _Edited	{get{return GetProp("edited");} set{ SetProp("edited",value);}}
//
//		public DateTime	AcquisitionDate	{get{return _AcquisitionDate.Length>0?Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_AcquisitionDate):DateTime.MinValue;}}
//		public AktSpisaniyaEq Document {get{return _Document.Length==0?null:new AktSpisaniyaEq(_Document);}}
//
//		public override void Load()
//		{
//			DataTable dt = new DataTable();
//			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииАктовСписанияОборудования WHERE КодПозицииАктовСписанияОборудования="+_ID,dt);
//			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
//			else props["unavailable"]="1";
//		}
//
//		protected override void RenderCmdTextSave(StringWriter w)
//		{
//			w.Write("\nDECLARE  @id int");
//			if(New)
//			{
//				RenderCmdTextInsert(w);
//			}
//			else
//			{
//				w.Write("\nSET  @id={0}",_ID);
//				RenderCmdTextUpdate(w);
//			}
//		}
//
//		public override void RenderCmdTextDelete(StringWriter w)
//		{
//			w.Write("\nDELETE vwПозицииАктовСписанияОборудования WHERE КодПозицииАктовСписанияОборудования="+_ID);
//		}
//		protected override void RenderCmdTextInsert(StringWriter w)
//		{
//			RenderCmdTextInsert (w, "vwПозицииАктовСписанияОборудования");
//		}
//
//		protected override void RenderCmdTextUpdate(StringWriter w)
//		{
//			RenderCmdTextUpdate(w, "vwПозицииАктовСписанияОборудования","КодПозицииАктовСписанияОборудования");
//		}
//
//
//		protected override void RenderCmdTextInsertUpdateParameters(StringWriter w, ref int colpos, ref int n)
//		{
//			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
//			if (New) RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента",_Document);
//
////			if( p.IsPropModified("equipment")
////				||p.IsPropModified("equipmentName")
////				||p.IsPropModified("sn")
////				||p.IsPropModified("invNum")
////				||p.IsPropModified("discardingCause")
////				||p.IsPropModified("residualValue")
////				||p.IsPropModified("acquisitionDate")
////				||p.IsPropModified("arendator")
////				||p.IsPropModified("user")
////				)
////			{
//				RenderCmdTextParameter(w,ref colpos,ref n,	"КодОборудования",_Equipment);
//				RenderCmdTextParameter(w,ref colpos,ref n,	"Оборудование",_EquipmentName,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"SN",_SN,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"ИнвентарныйНомер",_InvNum,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"ПричинаСписания",_DiscardingCause,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"ОстаточнаяСтоимость",_ResidualValue);
//				RenderCmdTextParameter(w,ref colpos,ref n,	"ДатаПоступления",_AcquisitionDate,"dt");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"Арендатор",_Arendator,"st");
//				RenderCmdTextParameter(w,ref colpos,ref n,	"Сотрудник",_User,"st");
////			}
//
//			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
//			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда
//
//			if (New) n-=1;
//			n-=2;
//		}
//
//
//		static AktSpisaniyaEqPosition()
//		{
//			defaultMapping=new StringDictionary();
//			defaultMapping.Add("КодПозицииАктовСписанияОборудования","id");
//			defaultMapping.Add("КодДокумента","doc");
//			defaultMapping.Add("КодОборудования","equipment");
//			defaultMapping.Add("Оборудование","equipmentName");
//			defaultMapping.Add("SN","sn");
//			defaultMapping.Add("ИнвентарныйНомер","invNum");
//			defaultMapping.Add("ПричинаСписания","discardingCause");
//			defaultMapping.Add("ОстаточнаяСтоимость","residualValue");
//			defaultMapping.Add("ДатаПоступления","acquisitionDate");
//			defaultMapping.Add("Арендатор","arendator");
//			defaultMapping.Add("Сотрудник","user");
//			defaultMapping.Add("Изменил","editor");
//			defaultMapping.Add("Изменено","edited");
//		}
//
//		public AktSpisaniyaEqPosition(string id):base(id,"AktSpisaniyaEq.Position",Kesco.Lib.Web.DataObjectModel.Env.Docs)
//		{
//		}
//
//	}
//
	#endregion
}
