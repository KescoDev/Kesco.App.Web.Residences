using System;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.MRIS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class DistribDocPage : Page
	{
		string wrResponse = null;

		protected String Vagon;
		protected String Kvitanciya;

		private bool TypeNabor;
		private DateTime date = DateTime.Now;

		//Данные
		Data data;

		[Serializable]
		private class Data
		{
			public int IDDoc;
			public bool TypeNabor;
			public DataTable ost;
			public Hashtable ostDocs=new Hashtable();

			//0 отображать все
			//1 отображать все используемые
			//2 фильтр по вагонам
			//3 фильтр по накладным
			public string FilterValue="";


			private ArrayList filterArray=new ArrayList(); //коды движения на складах
			public ArrayList FilterArray{get{return filterArray;}}
			private int filter=0;
			public int Filter
			{
				get{return filter;}
				set
				{
					filter=value;
					filterArray.Clear();
					if(filter==3 && this.FilterValue.Trim().Length>0) //по номеру накладной
					{
						string ids="";
						foreach(DataRow r in ost.Rows)
							if(r["КодОтправкиВагона"]!=DBNull.Value)
								ids+=(ids.Length>0?",":"")+r["КодДвиженияНаСкладе"].ToString();
						if(ids.Length>0)
						{
							string sql=@"SELECT DISTINCT КодДвиженияНаСкладе FROM vwДвиженияНаСкладах d (nolock)
								WHERE d.КодДвиженияНаСкладе IN("+ids+@") AND
								EXISTS(SELECT * FROM vwОтправкаВагоновУчастки t (nolock) WHERE d.КодОтправкиВагона=t.КодОтправкиВагона AND t.НомерДокумента like '%'+@НомерДокумента+'%')";
							SqlCommand cmd = new SqlCommand( sql );
							cmd.Parameters.Add("@НомерДокумента",this.FilterValue.Trim());
							DataTable dt = new DataTable();
							Env.Docs.Find( cmd, dt );

							foreach(DataRow r in dt.Rows)
								filterArray.Add(r[0]);
						}
					}
				}
			}

			public decimal OstatokFakt{get{return PrihodFaktBezNabora-RashodBezNaboraFakt;}}
			public decimal OstatokRaschet{get{return PrihodRaschetBezNabora-RashodBezNaboraRaschet;}}


			public decimal PrihodBezNabora=0m;

			public decimal PrihodFaktBezNabora
			{
				get
				{
					if(ost.Rows.Count>0)
					{
						object s=ost.Compute( "Sum(Факт)", "" );
						return s==DBNull.Value?0m:(decimal)s;
					}
					return 0m;
				}
			}
			public decimal PrihodRaschetBezNabora
			{
				get
				{
					if(ost.Rows.Count>0)
					{
						object s=ost.Compute( "Sum(Расчет)", "" );
						return s==DBNull.Value?0m:(decimal)s;
					}
					return 0m;
				}
			}

			public decimal RashodBezNabora {get{return ВсегоНабрать - Набрано;}}
			public decimal RashodBezNaboraFakt=0m; //out
			public decimal RashodBezNaboraRaschet=0m; //out
			public int Scale = 0;

			public decimal ВсегоНабрать
			{
				get
				{
					object sum=DvDoc.Compute("Sum(Количество)","");
					return sum==DBNull.Value?0m:System.Convert.ToDecimal(sum);
				}
			}
			public DataTable DvDoc;
			public DataTable NaborDoc;

			public decimal Набрано
			{
				get
				{
					object sum=NaborDoc.Compute("Sum(Количество)","");
					return sum==DBNull.Value?0m:System.Convert.ToDecimal(sum);
				}
			}

			//текущая строка для набора
			public int CurrentDv=0;


			public bool NaborExist = false;

			#region Resource
			private string _res="";
			public int IdResource
			{
				get{return int.Parse(_res);}
			}


			public string _Resource
			{
				get{return _res;}
				set{_res=value; res=null;}
			}

			[NonSerialized()]
			private Business.V2.Resources.Resource res=null;

			public Business.V2.Resources.Resource Resource
			{
				get
				{
					if(res==null)
						res=new Business.V2.Resources.Resource(_res);
					return res;
				}
			}
			//------------------------------------------------------------
			#endregion
			#region unit
			private string _unit="";
			public int IdUnit
			{
				get{return int.Parse(_unit);}
			}


			public string _Unit
			{
				get{return _unit;}
				set{_unit=value; unit=null;}
			}

			[NonSerialized()]
			private Business.V2.Resources.Unit unit=null;
			public Business.V2.Resources.Unit Unit
			{
				get
				{
					if(unit==null)
						unit=new Business.V2.Resources.Unit(_unit);
					return unit;
				}
			}
			//------------------------------------------------------------
			#endregion
			#region sklad
			private string _sklad="";
			public int IdSklad
			{
				get{return int.Parse(_sklad);}
			}

			public string _Sklad
			{
				get{return _sklad;}
				set{_sklad=value; sklad=null;}
			}

			[NonSerialized()]
			private Sklad2 sklad=null;
			public Sklad2 Sklad
			{
				get
				{
					if(sklad==null)
						sklad=new Sklad2(_sklad);
					return sklad;
				}
			}
			#endregion


			//------------------------------------------------------------
			public void Init(MRIS dvDoc, bool TypeNabor)
			{
				this._Resource=dvDoc._Resource;
				this._unit=dvDoc._Unit;
				this._Sklad= TypeNabor ? dvDoc._SkladTo : dvDoc._SkladFrom;
				this.Scale = dvDoc.Resource.GetScale4Unit(dvDoc._Unit, 0);
				this.IDDoc=dvDoc.Document.ID;
				this.TypeNabor=TypeNabor; //false-набор приходов на склад, true-набор расходов со склада

				//получим движения нашего документа по заданному ресурсу
				FillDvDoc(IDDoc,this.IdResource,this.IdUnit);
				if(this.DvDoc.Rows.Count==1)
					this.CurrentDv=(int)this.DvDoc.Rows[0]["КодДвиженияНаСкладе"];
				FillNaborDoc(IDDoc,this.IdResource,this.IdUnit,TypeNabor);


				DateTime date = dvDoc.Document.Date;
				// Приход без набора
				ost = MRIS.GetOstatkiDoc(IdSklad, TypeNabor, IdResource, IdUnit, IDDoc, date );

				Business.V2.Docs.Doc doc;
				foreach( DataRow r in ost.Rows )
				{
					if(!ostDocs.ContainsKey(r["КодДокумента"]))
					{
						doc = new Business.V2.Docs.Doc(r["КодДокумента"].ToString() );
						if( doc.Unavailable )
							ostDocs.Add(r["КодДокумента"],"#"+r["КодДокумента"].ToString());
						else
							ostDocs.Add(r["КодДокумента"],doc.FullName.Replace("приема-передачи - перемещения","ПП"));
					}

					//Для получения итогов по типу транзакции дополним наборы этим полем
					foreach(DataRow nr in NaborDoc.Select("КодДвиженияВНаборе="+r["КодДвиженияНаСкладе"]))
						nr["ТипТранзакции"]=r["ТипТранзакции"];

				}


				// РасходБезНабора
				MRIS.GetDebit(IdSklad, IdResource, IdUnit, IDDoc, date, out this.RashodBezNaboraFakt, out this.RashodBezNaboraRaschet);
			}

			public Data()
			{
				ost=new DataTable();

				DvDoc=new DataTable();
				DataColumn pk0=DvDoc.Columns.Add("КодДвиженияНаСкладе",typeof(int));
				DvDoc.Columns.Add("КодОтправкиВагона",typeof(int));
				DvDoc.Columns.Add("ОтправкаВагона",typeof(string));
				DvDoc.Columns.Add("Количество",typeof(decimal));
				DvDoc.Constraints.Add("pk",pk0,true);

				NaborDoc=new DataTable();
				NaborDoc.Columns.Add("КодНабора",typeof(int));
				DataColumn pk1=NaborDoc.Columns.Add("КодДвиженияВДокументе",typeof(int));
				DataColumn pk2=NaborDoc.Columns.Add("КодДвиженияВНаборе",typeof(int));
				NaborDoc.Columns.Add("ОтправкаВагона",typeof(string));
				NaborDoc.Columns.Add("Количество",typeof(decimal));  //!в ед измерения формы
				NaborDoc.Columns.Add("ТипТранзакции",typeof(int));
				NaborDoc.Constraints.Add("pk",new DataColumn[]{pk1,pk2},true);
			}


			private void FillDvDoc(int КодДокумента, int КодРесурса, int КодЕдиницыИзмерения)
			{
				string sql=@"
SELECT d.КодДвиженияНаСкладе,d.КодОтправкиВагона,ISNULL(t.ОтправкаВагона,'') ОтправкаВагона, d.Количество* Справочники.dbo.fn_unitConverter(@КодРесурса,d.КодЕдиницыИзмерения,@КодЕдиницыИзмерения) Количество
FROM vwДвиженияНаСкладах d (nolock)
	LEFT JOIN vwОтправкаВагонов t ON d.КодОтправкиВагона = t.КодОтправкиВагона
WHERE d.КодРесурса=@КодРесурса AND d.КодДокумента=@КодДокумента ORDER BY ОтправкаВагона";
				SqlCommand cmd = new SqlCommand( sql );
				cmd.Parameters.Add("@КодДокумента",КодДокумента);
				cmd.Parameters.Add("@КодРесурса",КодРесурса);
				cmd.Parameters.Add("@КодЕдиницыИзмерения",КодЕдиницыИзмерения);
				Env.Docs.Find( cmd, DvDoc );
			}


			private void FillNaborDoc(int КодДокумента, int КодРесурса, int КодЕдиницыИзмерения,bool TypeNabor)
			{
				string sql=@"
SELECT n.КодНабора,{0} КодДвиженияВДокументе,{1} КодДвиженияВНаборе,ISNULL(t.ОтправкаВагона,'') ОтправкаВагона,n.Количество*Справочники.dbo.fn_unitConverter(@КодРесурса,null,@КодЕдиницыИзмерения) Количество
FROM Наборы n
	INNER JOIN  vwДвиженияНаСкладах d (nolock) ON n.{0} = d.КодДвиженияНаСкладе
	LEFT JOIN vwОтправкаВагонов t (nolock) ON t.КодОтправкиВагона = d.КодОтправкиВагона
WHERE d.КодРесурса=@КодРесурса AND d.КодДокумента=@КодДокумента";
				SqlCommand cmd = new SqlCommand( string.Format(sql,TypeNabor?"КодДвиженияНаСклад":"КодДвиженияСоСклада",TypeNabor?"КодДвиженияСоСклада":"КодДвиженияНаСклад") );
				cmd.Parameters.Add("@КодДокумента",КодДокумента);
				cmd.Parameters.Add("@КодРесурса",КодРесурса);
				cmd.Parameters.Add("@КодЕдиницыИзмерения",КодЕдиницыИзмерения);
				Env.Docs.Find( cmd, NaborDoc );
			}


			public decimal GetNaborKol(int КодДвиженияНаСкладе,string ТипНабора)
			{
				object _nabor=NaborDoc.Compute("Sum(Количество)", ТипНабора+"="+КодДвиженияНаСкладе);
				return _nabor==DBNull.Value?0m:(decimal)_nabor;
			}

			public decimal GetNaborKol(int КодДвиженияВДокументе,int КодДвиженияВНаборе)
			{
				DataRow r=NaborDoc.Rows.Find(new object[]{КодДвиженияВДокументе,КодДвиженияВНаборе});
				if(r==null) return 0m;
				return (decimal)r["Количество"];
			}

			public decimal GetMaxVal(int КодДвиженияВДокументе,int КодДвиженияВНаборе)
			{
				decimal КоличествоВКонтроле=GetNaborKol(КодДвиженияВДокументе,КодДвиженияВНаборе);

				//				DataRow ostRow=ost.Rows.Find(КодДвиженияВНаборе);
				//				decimal ОстатокВНаборе=(decimal)ostRow[(int)ostRow["ТипПодписи"]==1?"Факт":"Расчет"]-GetNaborKol(КодДвиженияВНаборе,"КодДвиженияВНаборе")+КоличествоВКонтроле;

				decimal КоличествоВДокументе=(decimal)DvDoc.Rows.Find(КодДвиженияВДокументе)["Количество"];

				decimal Набрано=GetNaborKol(КодДвиженияВДокументе,"КодДвиженияВДокументе")-КоличествоВКонтроле;

				decimal ОсталосьНабрать=КоличествоВДокументе-Набрано;
				//				return Math.Min(ОстатокВНаборе,ОсталосьНабрать);
				return ОсталосьНабрать;
			}

			public string SetNaborKol(int КодДвиженияВДокументе,int КодДвиженияВНаборе,string val)
			{
				if(val.Length==0) val="0";
				decimal kol=decimal.Parse(val);
				if(kol<0) return "Количество не может быть меньше нуля!";
				decimal maxVal=GetMaxVal(КодДвиженияВДокументе,КодДвиженияВНаборе);
				if(kol>maxVal)
					return "Максимальное значение: "+maxVal.ToString("N"+this.Scale);


				DataRow r=NaborDoc.Rows.Find(new object[]{КодДвиженияВДокументе,КодДвиженияВНаборе});
				if(r==null)
				{
					if(kol>0m)
					{
						DataRow nr=NaborDoc.NewRow();
						nr["КодНабора"]=-1;
						nr["КодДвиженияВДокументе"]=КодДвиженияВДокументе;
						nr["КодДвиженияВНаборе"]=КодДвиженияВНаборе;
						DataRow ostRow=this.ost.Rows.Find(КодДвиженияВНаборе);
						nr["ОтправкаВагона"]=ostRow["ОтправкаВагона"];
						nr["Количество"]=kol;
						nr["ТипТранзакции"]=ostRow["ТипТранзакции"];
						NaborDoc.Rows.Add(nr);
					}
				}
				else
				{
					if(kol==0m)
						r.Delete();
					else
						r["Количество"]=kol;
				}
				NaborDoc.AcceptChanges();
				return "";
			}

			public void ArrangeDv(int КодДвиженияВДокументе)
			{
				decimal need,fakt;
				string ostField;

				// с удалением существующих наборов
				foreach(DataRow nr in this.NaborDoc.Select("КодДвиженияВДокументе="+КодДвиженияВДокументе,""))
					nr.Delete();
				NaborDoc.AcceptChanges();

				DataRow r=DvDoc.Rows.Find(КодДвиженияВДокументе);
				need=(decimal)r["Количество"]-GetNaborKol(КодДвиженияВДокументе,"КодДвиженияВДокументе");
				foreach(DataRow ostRow in ost.Select("КодОтправкиВагона="+(r["КодОтправкиВагона"].Equals(System.DBNull.Value)?"-1":r["КодОтправкиВагона"].ToString()) ,"КодДвиженияНаСкладе"))
				{
					ostField=(int)ostRow["ТипПодписи"]==1?"Факт":"Расчет";
					fakt=Math.Min(need, ( ostRow[ostField] == DBNull.Value ? 0m : (decimal)ostRow[ostField] )-GetNaborKol((int)ostRow["КодДвиженияНаСкладе"],"КодДвиженияВНаборе")-GetNaborKol(КодДвиженияВДокументе,(int)ostRow["КодДвиженияНаСкладе"]));
					if(fakt<=0) continue;
					SetNaborKol((int)r["КодДвиженияНаСкладе"],(int)ostRow["КодДвиженияНаСкладе"],fakt.ToString());
					need-=fakt;
					if(need<=0) break;
				}

				if(need<=0m) return;
				foreach(DataRow ostRow in ost.Rows)
				{
					ostField=(int)ostRow["ТипПодписи"]==1?"Факт":"Расчет";
					fakt=Math.Min(need,( ostRow[ostField] == DBNull.Value ? 0m : (decimal)ostRow[ostField] )-GetNaborKol((int)ostRow["КодДвиженияНаСкладе"],"КодДвиженияВНаборе"));
					if(fakt<=0) continue;
					SetNaborKol((int)r["КодДвиженияНаСкладе"],(int)ostRow["КодДвиженияНаСкладе"],fakt.ToString());
					need-=fakt;
					if(need<=0) break;
				}
				NaborDoc.AcceptChanges();
			}
			public void ArrangeAll()
			{
				NaborDoc.Clear();
				decimal need,fakt;
				string ostField;
				//сначала распределяем по вагонам потом все остальное
				foreach(DataRow r in DvDoc.Select("КодОтправкиВагона is not null"))
				{
					need=(decimal)r["Количество"];
					foreach(DataRow ostRow in ost.Select("КодОтправкиВагона="+r["КодОтправкиВагона"]))
					{
						ostField=(int)ostRow["ТипПодписи"]==1?"Факт":"Расчет";
						fakt=Math.Min(need,( ostRow[ostField] == DBNull.Value ? 0m : (decimal)ostRow[ostField] )-GetNaborKol((int)ostRow["КодДвиженияНаСкладе"],"КодДвиженияВНаборе"));
						if(fakt<=0) continue;
						SetNaborKol((int)r["КодДвиженияНаСкладе"],(int)ostRow["КодДвиженияНаСкладе"],fakt.ToString());
						need-=fakt;
						if(need<=0) break;
					}
				}
				//затем распределим остальное
				foreach(DataRow r in DvDoc.Select("КодОтправкиВагона is null"))
				{
					need=(decimal)r["Количество"]-GetNaborKol((int)r["КодДвиженияНаСкладе"],"КодДвиженияВДокументе");
					if(need<=0m) continue;
					foreach(DataRow ostRow in ost.Rows)
					{
						ostField=(int)ostRow["ТипПодписи"]==1?"Факт":"Расчет";
						fakt=Math.Min(need,( ostRow[ostField] == DBNull.Value ? 0m : (decimal)ostRow[ostField] )-GetNaborKol((int)ostRow["КодДвиженияНаСкладе"],"КодДвиженияВНаборе"));
						if(fakt<=0) continue;
						SetNaborKol((int)r["КодДвиженияНаСкладе"],(int)ostRow["КодДвиженияНаСкладе"],fakt.ToString());
						need-=fakt;
						if(need<=0) break;
					}
				}
				NaborDoc.AcceptChanges();
			}
			public void Save()
			{
				string sql=@"
--удаляем все наборы по документу и выбранному ресурсу
DELETE FROM Наборы WHERE EXISTS(SELECT * FROM vwДвиженияНаСкладах ДНС (nolock)
WHERE ДНС.КодДокумента="+this.IDDoc+" AND ДНС.КодРесурса=" + this.IdResource + " AND ДНС.КодДвиженияНаСкладе=Наборы."+(this.TypeNabor?"КодДвиженияНаСклад":"КодДвиженияСоСклада")+")\r\n";
				if (this.NaborDoc.Rows.Count>0)
				{
					sql+=@"
--добавляем новые наборы одним запросом
INSERT INTO Наборы (КодДвиженияНаСклад,КодДвиженияСоСклада,Количество,Изменил,Изменено)";

					int inx=0;
				foreach(DataRow r in this.NaborDoc.Rows)
				{
						sql+=@"
SELECT ";
					sql+=(this.TypeNabor?r["КодДвиженияВДокументе"]:r["КодДвиженияВНаборе"])+",";
					sql+=(this.TypeNabor?r["КодДвиженияВНаборе"]:r["КодДвиженияВДокументе"])+",";
					sql+=r["Количество"].ToString().Replace(",",".")+"*Справочники.dbo.fn_unitConverter("+this.IdResource+","+this.IdUnit+",null),";
						sql+="0,GETUTCDATE()";

						if (inx<this.NaborDoc.Rows.Count-1)
							sql+=@" UNION ALL
";
						inx++;
					}
				}
				SqlConnection cn=new SqlConnection(Env.Docs.ConnectionString);
				SqlCommand cm=new SqlCommand(sql,cn);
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


		protected override void V3_Init()
		{
			base.V3_Init();

			if( !postRequest && Request[ "dvID" ] == null )
				throw new Kesco.Lib.Log.DetailedException("Не указан код позиции документа", null, false);

			Vagon = new String();
			Vagon.ID = "vagon";
			Vagon.Page = this;
			Vagon.Width = new System.Web.UI.WebControls.Unit( "100%" );
			Vagon.V3EV_Changed += new ChangedEventHandler( Vagon_V3EV_Changed );
			Vagon.NextControl = "Vagon";
			v3Controls.Add( Vagon.ID, Vagon );

			Kvitanciya = new String();
			Kvitanciya.ID = "Kvitanciya";
			Kvitanciya.Page = this;
			Kvitanciya.Width = new System.Web.UI.WebControls.Unit( "100%" );
			Kvitanciya.V3EV_Changed += new ChangedEventHandler( Kvitanciya_V3EV_Changed );
			Kvitanciya.NextControl = "Kvitanciya";
			v3Controls.Add( Kvitanciya.ID, Kvitanciya );

			if( postRequest )
			{
				data=(Data)Kesco.Lib.Web.ConvertExtention.Convert.ConvertFromString64(El.GetAttribute("data"));

				TypeNabor = Request[ "type" ].Equals( "1" );
				if( El.Attributes[ "Scale" ] != null )
					data.Scale = int.Parse( El.GetAttribute( "Scale" ) );
			}
			else
			{
				MRIS dvDoc = new MRIS( Request[ "dvID" ] );
				if( Request[ "type" ] == null )
				{
					RenderSelectorNaborov(dvDoc);
				}
				else
				{
					TypeNabor = Request[ "type" ].Equals( "1" );

					data = new Data();
					if( !dvDoc.Unavailable )
						data.Init(dvDoc,TypeNabor);

					data.CurrentDv=int.Parse(Request[ "dvID" ]);
					SaveData();
				}
			}
		}


		private void SaveData()
		{
			El.SetAttribute("data",Kesco.Lib.Web.ConvertExtention.Convert.ConvertToString64(data));
		}


		protected override void Render( HtmlTextWriter w )
		{
			if( wrResponse != null )
			{
				w.Write( wrResponse );
				return;
			}

			#region Шапка
			string title = "";
			if( TypeNabor )
				title = "Набор расходов со склада " + data.Sklad.Name + " для расхода ресурса " + data.Resource.Name;
			else
				title = "Набор приходов на склад " + data.Sklad.Name + " для расхода ресурса " + data.Resource.Name;

			Page page = V3.Page.GetFromContext();
			w.Write( "<base target='_self'>" );
			w.Write( "<title>{0}</title>", title );

			w.Write( "<style type=\"text/css\">" );
			w.Write( Styles.ToString() );
			w.Write(".nmb{background-color:white;text-align:right;padding-right:2px;}");
			w.Write(".gn{font-weight:bold;COLOR: green;text-align:right}");
			w.Write(".rn{font-weight:bold;COLOR: red;text-align:right}");
			w.Write( "\n</style>" );

			w.Write( @"
			<table width='100%'>" );

			if( data.Sklad._Rasporyaditel.Length > 0 )
			{
				if( TypeNabor )
					w.Write( @"<tr><td colspan=2 align=center><b>Набор расходов со склада: {0}</b></td></tr>", data.Sklad.Name );
				else
					w.Write( @"<tr><td colspan=2 align=center><b>Набор приходов на склад: {0}</b></td></tr>", data.Sklad.Name );

				w.Write("<tr><td width='30%'>Владелец ресурса:</td><td width='70%'>");
				page.RenderLinkPerson( w, data.Sklad.Rasporyaditel._ID );
				w.Write( data.Sklad.Rasporyaditel._Name );
				page.RenderLinkEnd( w );
				w.Write("</td></tr>" );
			}

			//ресурс
			w.Write("<tr><td>Ресурс:</td><td>");
			page.RenderLinkResource( w, data._Resource);
			w.Write( data.Resource.Name );
			page.RenderLinkEnd( w );
			w.Write("</td></tr>");

			//единица измерения
			w.Write("<tr><td>Единица измерения:</td><td>");
			w.Write(data.Unit.Name );
			w.Write("</td></tr>");

			//Местоположение
			w.Write("<tr><td>Местоположение:</td><td>" );
			if( data.Sklad._Place.Length > 0 )
				w.Write( data.Sklad.Place._Name );
			w.Write("</td></tr>");

			//Склад
			w.Write("<tr><td>Склад:</td><td>" );
			page.RenderLinkSklad( w, data.Sklad._ID );
			w.Write( data.Sklad.Name );
			page.RenderLinkEnd( w );
			w.Write("<cc1:sklad id='Sklad' ReadOnly='true' Width='100%' runat='server'></cc1:sklad></td></tr>");

			//Радиокнопки фильтр
			w.Write(@"<tr><td colspan=2>
			<table cellspacing=0 cellpadding=0><tr>
				<td><INPUT type='radio' name='g1' onclick='filterGrid(0)' id='all' {0}><label for='all'>Отображать все остатки</label></td>
				<td><INPUT type='radio' name='g1' onclick='filterGrid(2)' id='rvagon' ><label for='rvagon'>Фильтр по номеру вагона </label></td>
				<td width='100px'>", data.NaborExist ? "" : "checked", TypeNabor ? "Расходы" : "Приходы" );
			Vagon.RenderControl( w );
			w.Write("</td></tr>");

			w.Write( @"<tr>
				<td><INPUT type='radio' name='g1' onclick='filterGrid(1)' id='only' {0}><label for='only'>Отображать наборы данного документа</label></td>
				<td><INPUT type='radio' name='g1' onclick='filterGrid(3)' id='rzdkv' ><label for='rzdkv'>Фильтр по номеру накладной</label></td>
				<td>", data.NaborExist ? "checked" : "", TypeNabor ? "Расходы" : "Приходы" );
			Kvitanciya.RenderControl( w );
			w.Write("</td></tr></table>");
			w.Write("</td></tr></table>" );
			#endregion

			//таблица остатков
			w.Write("<div id='divMainTable'>");
			RenderOstatkiTable(w);
			w.Write("</div>");

			//Кнопки Подтверждаю Отмена
			w.Write(@"<input id='OK' style='BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px' onclick='if(document.activeElement==this) doSrvCmd(""Ok"");' type='button' value='Подтверждаю'>
				<input type='button' style='BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btCancel' value='  Закрыть' onclick='if(document.activeElement==this) window.close();'>");

			RenderClientCode( w );
			w.Write( @"
<script language='javascript'>
<!--
defaultScale="+data.Scale+";");
			w.Write(@"
	
	if(window.dialogArguments!=null)
		doSrvCmd('GetDetail',window.dialogArguments);

	function openNabor(dvID,typeNabor)
	{
		var rez=Kesco.windowShowModalDialog('DistribDoc.aspx?dvID='+dvID+'&type='+typeNabor,null,'resizable:1');
		if(rez!=null)
		{
			//doSrvCmd('Reload');
		}
	}

	function filterGrid(type)
	{
		doSrvCmd('SetFilterDocs',type);
	}
	function n_keydown()
	{
		if(event.srcElement.type!='number') return;
		var el=event.srcElement;
		var k=event.keyCode;
		if(k==13 && el.ok!=null && el.oldVal!=el.innerText)
			eval(el.ok);
		if(!(k>=48 && k<=57 || k>=96 && k<=105 || k==8 || k==37 || k==39 || k==46 || k==110 || k==190 || k==191))
			event.returnValue=false;
		if((k==110 || k==190 || k==191))
		{
			event.returnValue=false;
			var sc=el.scale!=undefined?el.scale:window.defaultScale;
			if(sc>0 && el.innerText.indexOf(',')==-1)
				document.selection.createRange().text=',';
		}
	}
	function n_focus()
	{
		var el=event.srcElement;
		if(el.type=='number')
			el.oldVal=el.innerText;
	}

	function n_ok()
	{
		var el=event.srcElement;
		if(el.type=='number' && el.ok!=null && el.oldVal!=el.innerText) eval(el.ok);
	}
	function SetNaborKol()
	{
		var el=event.srcElement;
		doSrvCmd('SetNaborKol',el.dvNabor,el.innerText)
	}
	function SetNaborKol2()
	{
		var el=event.srcElement;
		doSrvCmd('SetNaborKol2',el.dvDoc,el.dvNabor,el.innerText)
	}

//-->
</script>");

		}

		private void RefreshOstatkiTable()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderOstatkiTable(w);
			JS.Write("document.all('divMainTable').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderOstatkiTable(TextWriter w )
		{
			string formatNumber="N"+data.Scale;
			w.Write("<table cellSpacing='0' cellPadding='0' width='100%' border='1' style='border-collapse:collapse' onkeydown='n_keydown()' onbeforedeactivate='n_ok()' onfocusin='n_focus()'>");
			//------------------------------------------------
			w.Write(@"<tr align='center'>
						<td width='50%' height='20'>&nbsp;</td>
						<td width='11%' height='20'>{0}</td>
						<td width='11%' height='20'>Факт</td>
						<td width='11%' height='20'>Расчет</td>
						<td width='17%' height='20'>Набор</td></tr>", TypeNabor ? "Расход" : "Приход");

			//------------------------------------------------
			//Остаток на складе на складе
			w.Write("<tr><td><b>Остаток на складе на {0}</b></td>", date.ToShortDateString());
			w.Write("<td>&nbsp;</td>");
			w.Write("<td nowrap align='right' {0}>", data.OstatokFakt  < 0 ? "style='COLOR: Red'" : "" );
			w.Write(data.OstatokFakt.ToString(formatNumber));
			w.Write("</td>");

			w.Write("<td nowrap align='right' style='COLOR: DimGray'>");
			w.Write(data.OstatokRaschet.ToString(formatNumber));
			w.Write("</td>");
			w.Write("<td>&nbsp;</td>");
			w.Write("</tr>");
			//------------------------------------------------
			//Расход(Приход) без набора
			w.Write("<tr><td><b>{0} без набора</b></td>", TypeNabor ? "Приход" : "Расход" );
			w.Write("<td>&nbsp;</td>");
			w.Write("<td nowrap class='gn'>{0}</td>",data.RashodBezNaboraFakt.ToString(formatNumber));
			w.Write("<td nowrap class='gn'>{0}</td>",data.RashodBezNaboraRaschet.ToString(formatNumber) );
			w.Write("<td nowrap class='gn'>{0}</td></tr>", data.RashodBezNabora.ToString(formatNumber) );
			//------------------------------------------------
			//Всего набрать
			w.Write("<tr{0}>",data.CurrentDv==-1?" style='background-color:#ffff99'":"");
			w.Write(@"<td onclick='doSrvCmd(""SetCurrentDv"",-1)'><b>Всего набрать</b></td>
						<td>&nbsp;</td>
						<td>&nbsp;</td>
						<td>&nbsp;</td>
						<td align='right' nowrap>{0}",data.ВсегоНабрать.ToString(formatNumber));

			w.Write( @"<a href='#' onkeydown=""if(event.keyCode==13){" );
			w.Write( "event.returnValue=false;doSrvCmd('ArrangeAll');" );
			w.Write( "}" );
			w.Write( @""" onclick=""doSrvCmd('ArrangeAll');""><IMG src='/styles/calc.gif' title='Распределить по документам' tabindex='0' border=0/></a>" );
			w.Write("</td></tr>");

			decimal ОсталосьНабрать=0m,Набрано=0m;
			//строки документа
			if(data.DvDoc.Rows.Count>1 || data.Filter>1)
			{
				string filter="",docName="";
				int idDoc;
				//				if(data.Filter==2 && Vagon.Value.Length>0)
				//					filter="ОтправкаВагона like '%"+Vagon.Value.Trim().Replace("'","").Replace("%","")+"%'";


				foreach(DataRow r in data.DvDoc.Select(filter))
				{
					Набрано=data.GetNaborKol((int)r["КодДвиженияНаСкладе"],"КодДвиженияВДокументе");
					ОсталосьНабрать=(decimal)r["Количество"]-Набрано;
					w.Write("<tr{0}>",(int)r["КодДвиженияНаСкладе"]==data.CurrentDv?" style='background-color:#ffff99'":"");
					w.Write("<td onclick='doSrvCmd(\"SetCurrentDv\",{0})' title='Код движения на складе: {0}' style='font-weight:bold'><a href='#'>{1}</a></td>",r["КодДвиженияНаСкладе"],r["ОтправкаВагона"]);
					w.Write("<td>&nbsp;</td>");
					w.Write("<td align='right' title='всего набрать'>{0}</td>",((decimal)r["Количество"]).ToString(formatNumber));
					w.Write("<td title='{1} без набора' class='gn'>{0}</td>",
						ОсталосьНабрать<=0?"":ОсталосьНабрать.ToString(formatNumber),
						data.TypeNabor?"приход":"расход");
					w.Write("<td align='right' nowrap>{0}",Набрано.ToString(formatNumber));

					w.Write( @"<a href='#' onkeydown=""if(event.keyCode==13){" );
					w.Write( "event.returnValue=false;doSrvCmd('ArrangeAll','1','');" );
					w.Write( "}" );
					w.Write( @""" onclick=""doSrvCmd('ArrangeDv',{0});""><IMG src='/styles/calc.gif' title='Распределить по документам' tabindex='0' border=0/></a>",r["КодДвиженияНаСкладе"]);
					w.Write("</td></tr>");

					//наборы
					DataRow []nabors=data.NaborDoc.Select("КодДвиженияВДокументе="+r["КодДвиженияНаСкладе"]);
					if(nabors!=null)
						foreach(DataRow nr in nabors)
						{
							w.Write("<tr>");
							//отправка
							w.Write("<td style='padding-left:20px' title='Код движения на складе: {0}'>{1}</td>",nr["КодДвиженияВНаборе"],nr["ОтправкаВагона"]);
							//документ
							w.Write("<td colspan=3>");
							idDoc=(int)data.ost.Rows.Find(nr["КодДвиженияВНаборе"])["КодДокумента"];
							docName=data.ostDocs[idDoc].ToString();
							if( docName.StartsWith("#") )
								w.Write(docName);
							else
							{
								this.RenderLinkDoc(w,idDoc.ToString());
								w.Write(docName);
								RenderLinkEnd( w );
							}
							w.Write("</td>");

							//количество
							w.Write("<td nowrap><div class='nmb' type='number' contenteditable=true dvDoc={0} dvNabor={1} ok='SetNaborKol2()'>",nr["КодДвиженияВДокументе"],nr["КодДвиженияВНаборе"]);
							w.Write(((decimal)nr["Количество"]).ToString(formatNumber));
							w.Write("</div></td>" );
							w.Write("</tr>" );

						}
				}
			}
			//------------------------------------------------
			//Остатки
			if(data.Filter!=1)
				RenderOstatki( w );
			//------------------------------------------------
			//Приход(Расход) без набора
			w.Write("<tr><td><b>{0} без набора</b></td><td>&nbsp;</td>", TypeNabor ? "Расход" : "Приход" );
			w.Write("<td nowrap align='right'>{0}</td>",data.PrihodFaktBezNabora.ToString(formatNumber) );
			w.Write("<td nowrap align='right' style='COLOR: DimGray'>{0}</td>",data.PrihodRaschetBezNabora.ToString(formatNumber) );
			w.Write("<td align='right'>&nbsp;</td></tr>");

			w.Write("</table>");
		}

		private void RenderSelectorNaborov(MRIS dvDoc)
		{
			if( dvDoc._SkladFrom.Length == 0 )
				Response.Redirect( Request.Url.ToString() + "&type=1", false );

			if( dvDoc._SkladTo.Length == 0 )
				Response.Redirect( Request.Url.ToString() + "&type=0", false );

			StringWriter w = new StringWriter();
			string _SkladTo = ( dvDoc._SkladTo.Length == 0 || dvDoc.SkladTo.Unavailable ) ? "" : dvDoc.SkladTo.Name;
			string _Resource = ( dvDoc._SkladTo.Length == 0 || dvDoc.Resource.Unavailable ) ? "" : dvDoc.Resource.Name;
			string _Kolichestvo = dvDoc._Kolichestvo;
			string _Unit = ( dvDoc._Unit.Length == 0 || dvDoc.Unit.Unavailable ) ? "" : dvDoc.Unit._SymbolRus;
			string _SkladFrom = ( dvDoc._SkladFrom.Length == 0 || dvDoc.SkladFrom.Unavailable ) ? "" : dvDoc.SkladFrom.Name;

			wrResponse = "<base target='_self'><title>Выбор типа наборов.</title>";
			wrResponse += @"<style>
					BODY {BACKGROUND-COLOR: #efefef; PADDING:20px;}
					A {FONT-SIZE: 8pt; FONT-FAMILY: Verdana; COLOR: blue;}
					</style>";
			wrResponse += System.String.Format( @"<body><a href='#' onclick='ok(0);return false;'>Набор приходов на склад: {0}<br>для расхода ресурса: {1} {2} {3}</a>",
				_SkladFrom,
				_Resource,
				_Kolichestvo,
				_Unit );

			wrResponse += System.String.Format( @"<br><br><a href='#' onclick='ok(1);return false;'>Набор расходов со склада: {0}<br>для расхода ресурса: {1} {2} {3}</a>",
				_SkladTo,
				_Resource,
				_Kolichestvo,
				_Unit );

			wrResponse += @"</body>
<script language='javascript'>
<!--
	if(window.dialogWidth)
	{
		window.dialogWidth='590px';
		window.dialogHeight='170px';
	}

	function ok(type)
	{
		var a = document.createElement('A');a.href=document.URL+'&type='+type;document.body.appendChild(a);a.click();
//		window.navigate();
	}
//-->
</script>";
		}

		public void RenderOstatki( TextWriter w )
		{
			for( int i = 1; i <= 4; i++ )
				RenderOstatki( w, i.ToString() );
		}


		private void RenderOstatki( TextWriter w, string _TypeMovement )
		{
			decimal _kol;
			bool kolExceedRemainder;
			string formatNumber="N"+data.Scale;
			//------------------------------------------
			//фильтр по номеру вагона
			string filter="";
			if(data.Filter==2 && data.FilterValue.Trim().Length>0)
				filter=" and ОтправкаВагона like '%"+data.FilterValue.Trim().Replace("'","").Replace("%","")+"%'";
			//------------------------------------------

			if( data.ost.Columns.IndexOf( "ТипТранзакции" ) == -1 ) return;

			DataRow[] rows = data.ost.Select( "ТипТранзакции=1" + _TypeMovement+filter);

			if( rows.Length == 0 ) return;

			object summ = data.ost.Compute( "Sum(Факт)", "ТипТранзакции=1" + _TypeMovement );
			decimal ostatokFakt = summ == DBNull.Value ? 0m : (decimal)summ;

			summ = data.ost.Compute( "Sum(Расчет)", "ТипТранзакции=1" + _TypeMovement );
			decimal ostatokRaschet = summ == DBNull.Value ? 0m : (decimal)summ;

			summ = data.NaborDoc.Compute( "Sum(Количество)", "ТипТранзакции=1" + _TypeMovement );
			decimal nabor = summ == DBNull.Value ? 0m : (decimal)summ;

			w.Write( "<tr>" );
			w.Write( "<td style='PADDING-LEFT: 10px'><b><i>");
			switch( _TypeMovement )
			{
				case "1":
					w.Write("Производство" );
					break;
				case "2":
					w.Write("Покупка" );
					break;
				case "3":
					w.Write("Перемещение");
					break;
				case "4":
					w.Write("Остатки");
					break;
			}
			w.Write( "</i></b></td><td>&nbsp;</td>" );

			w.Write("<td nowrap align='right' {0}>{1}</td>",
				ostatokFakt < 0 ? "style='COLOR: Red'" : "",
				ostatokFakt.ToString(formatNumber) );

			w.Write("<td nowrap align='right' style='COLOR: DimGray'>{0}</td>",ostatokRaschet.ToString(formatNumber));

			w.Write("<td align='right'>{0}</td>", nabor.ToString(formatNumber));//<div class='nmb' type='number' contenteditable=true ></div>
			w.Write( "</tr>" );

			decimal Raschet = 0m, Fakt = 0m;
			foreach( DataRow r in rows )
			{
				//Фильтр по номеру накладной
				//---------------------------------
				if(data.Filter==3 && data.FilterValue.Trim().Length>0)
					if(!data.FilterArray.Contains(r["КодДвиженияНаСкладе"]))
						continue;
				//---------------------------------
				bool Finished = r[ "ТипПодписи" ].ToString().Equals( "1" );

				if(r[ "Факт" ] ==DBNull.Value)
				{
					continue;
				}

				//---------------------------------
				Fakt = Kesco.Lib.Web.ConvertExtention.Convert.Round( (decimal) r[ "Факт" ] , data.Scale );
				Raschet = Kesco.Lib.Web.ConvertExtention.Convert.Round( (decimal)r[ "Расчет" ], data.Scale );
				//---------------------------------

				string docName=data.ostDocs[r["КодДокумента"]].ToString();
				string title="";
				if(r["ОтправкаВагона"].ToString().Trim().Length>0)
					title=docName;
				if(!Finished)
					title+=" Работа с документом не завершена!";

				w.Write("<tr><td  style='PADDING-LEFT: 20px' {0}>", Finished ? "" : "title='"+title+"'");

				//Выводим документ
				if( docName.StartsWith("#") )
					w.Write(r["ОтправкаВагона"].ToString().Trim().Length>0?r["ОтправкаВагона"].ToString():docName);
				else
				{
					this.RenderLinkDoc( w, r["КодДокумента"].ToString() );
					w.Write(r["ОтправкаВагона"].ToString().Trim().Length>0?r["ОтправкаВагона"].ToString():docName.Replace( "№", "№ <b>" ) + "</b>");
					RenderLinkEnd( w );
				}

				w.Write( "</td>" );
				w.Write( "<td nowrap align='right' {0}>", Finished ? "" : "style='COLOR: DimGray'" );
				w.Write(( (decimal) r[ "Приход" ] ).ToString(formatNumber));
				w.Write( "</td>" );

				w.Write( "<td nowrap align='right' {0}>", Fakt < 0 ? "style='COLOR: Red'" : "" );
				w.Write(Fakt.ToString(formatNumber));
				w.Write( "</td>" );

				w.Write( "<td nowrap align='right' style='COLOR: DimGray'>" );
				w.Write(Raschet.ToString(formatNumber));
				w.Write( "</td>" );

				//количество набранное
				if(data.CurrentDv==0)
					w.Write("<td></td>");
				else if(data.CurrentDv==-1)
				{
					_kol=data.GetNaborKol((int)r["КодДвиженияНаСкладе"],"КодДвиженияВНаборе");
					kolExceedRemainder=(Finished?Fakt:Raschet)<_kol;
					w.Write("<td align='right'{1}>{0}</td>",_kol!=0m?_kol.ToString(formatNumber):"",kolExceedRemainder?" class='rn'":"");
				}
				else
				{

					_kol=data.GetNaborKol(data.CurrentDv,(int)r["КодДвиженияНаСкладе"]);
					if(_kol<=0)
						kolExceedRemainder=false;
					else
						kolExceedRemainder=(Finished?Fakt:Raschet)<data.GetNaborKol((int)r["КодДвиженияНаСкладе"],"КодДвиженияВНаборе");

					w.Write("<td><div class='nmb{1}' type='number' contenteditable=true dvNabor={0}  ok='SetNaborKol()'>",r["КодДвиженияНаСкладе"],kolExceedRemainder?" rn":"");
					if(_kol!=0m)
						w.Write(_kol.ToString(formatNumber));
					w.Write( "</div></td>" );
				}

				w.Write( "<tr>" );
			}
		}

		protected override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "ArrangeAll": data.ArrangeAll(); RefreshOstatkiTable(); SaveData(); break;
				case "ArrangeDv": data.CurrentDv=int.Parse(ElCmd.GetAttribute("arg0")); data.ArrangeDv(int.Parse(ElCmd.GetAttribute("arg0"))); RefreshOstatkiTable(); SaveData(); break;
				case "SetFilterDocs": data.Filter=int.Parse(ElCmd.GetAttribute("arg0")); RefreshOstatkiTable(); SaveData(); break;
				case "SetCurrentDv": data.CurrentDv=int.Parse(ElCmd.GetAttribute("arg0")); RefreshOstatkiTable(); SaveData(); break;
				case "SetNaborKol":
					string rez=data.SetNaborKol(this.data.CurrentDv,int.Parse(ElCmd.GetAttribute( "arg0")), ElCmd.GetAttribute("arg1"));
					if(rez.Length>0) V3CS_Alert(rez);
					RefreshOstatkiTable(); SaveData(); break;
				case "SetNaborKol2":
					string rez2=data.SetNaborKol(int.Parse(ElCmd.GetAttribute("arg0")),int.Parse(ElCmd.GetAttribute("arg1")), ElCmd.GetAttribute("arg2"));
					if(rez2.Length>0) V3CS_Alert(rez2);
					RefreshOstatkiTable(); SaveData(); break;
				case "Ok": data.Save(); this.V3CS_Close(true); break;
				default: base.V3_ProcessClientCommand( name ); break;
			}
		}

		private void Kvitanciya_V3EV_Changed( KescoControl sender, ChangedEventArgs e )
		{
			data.FilterValue=Kvitanciya.Value.Trim();
			if(Kvitanciya.Value.Length==0)
			{
				data.Filter=0;
				JS.Write( "document.all('all').checked=true;" );
			}
			else
			{
				data.Filter=3;
				JS.Write( "document.all('rzdkv').checked=true;" );
			}
			RefreshOstatkiTable(); SaveData();
		}


		private void Vagon_V3EV_Changed( KescoControl sender, ChangedEventArgs e )
		{
			data.FilterValue=Vagon.Value.Trim();
			if(Vagon.Value.Length==0)
			{
				data.Filter=0;
				JS.Write( "document.all('all').checked=true;" );
			}
			else
			{
				data.Filter=2;
				JS.Write( "document.all('rvagon').checked=true;" );
			}
			RefreshOstatkiTable(); SaveData();

		}
	}
}