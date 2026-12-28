using System.IO;
using System.Xml;
using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Collections.Specialized;
using Kesco.Lib.Web.DBManager;
using System.Collections;
using System.Data.SqlClient;
using System;
using System.Diagnostics.Contracts;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class DsoDoc: Kesco.Lib.Web.DBManager.DSO 
	{
		#region Классы опций

		interface IOldOption
		{
			void LoadFromXmlElementOld(XmlElement el);
			void SaveToXmlElementOld(XmlElement el);
		}

		public class IDsOption:FOptInt
		{
			//допустимо объекдинение только по или
			string id_xml =  "КодДокумента";

			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодДокумента");
			}
			
			public override void RenderShortText()
			{
				if(items.Count>1) ds.w.Write("с кодами ");
				else ds.w.Write("с кодом ");

				base.RenderShortText();
			}

			public override void RenderText()
			{
				if(items.Count>1) ds.w.Write("документ имеет коды ");
				else ds.w.Write("документ имеет код ");

				base.RenderText ();
			}

			public override void RenderHtml()
			{
				if(items.Count>1) ds.w.Write("документ имеет коды: ");
				else ds.w.Write("документ имеет код: ");

				base.RenderHtml ();
			}
			
			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write(id_xml);
			}
			
			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}
		
			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				
				description="код документа";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse|FOptFlags.MatchAnyItem;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.IsNull|FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}
		}


		public class SearchTextOption:FOptText
		{
			string id_xml = "СтрокаПоиска";
			string sql="";

		    public string ParamSearchText { get; set; }
            public string ParamNumber { get; set; }

		    public override bool RenderSqlPrepClause()
			{
				if(!base.RenderSqlPrepClause()) return false;

				string val=Text;
				val=val.Replace("№","№ ").Trim();
				string[] words=Regex.Split(val,@"\s+");
                string id = "", typeids = "", number = "", date = "", nameWords = "";
				
			    bool existNumber = false;

			    for (int i = 0; i < words.Length; i++)
			    {
			        var word = words[i];

			        if (Regex.IsMatch(word, "от|ot|oт|оt|dd", RegexOptions.IgnoreCase)) continue;
			        if (Regex.IsMatch(word, "№", RegexOptions.IgnoreCase)) continue;

			        if (Regex.IsMatch(word, "^[1-9]{1,1}\\d+$"))
			        {
			            id = word;
			            continue;
			        }

                    //по слову ищем тип
			        if (IsType(word, ref typeids)) continue;

			        //если предыдущее слово - знак номера, то текущее номер
			        if (i > 0 && words[i - 1].Equals("№"))
			        {
			            existNumber = true;
			            number = word;
			            continue;
			        }

			        //Проверяем на дату
			        if (Regex.IsMatch(word, "^[0-9]{1,4}[.,/-][0-9]{1,4}[.,/-][0-9]{1,4}$"))
			        {
			            try
			            {
			                date = Data.NewDateParser.Parse(word).ToString("yyyyMMdd");
			            }
			            catch
			            {
			            }
			            continue;
			        }

			        //если в слове есть цифра, то это номер, если до этого не определили номер
			        if (Regex.IsMatch(word, "\\d"))
			        {
			            if (!existNumber) number = word;
			            continue;
			        }

                    //формируем в название
			        nameWords += (nameWords.Length > 0 ? " " : "") + word;
			    }
                //если не нашли возможного номера, но определили ID, то поищем и по номеру
			    if( id.Length > 0 && number.Length == 0 ) number = id;
                
                if (typeids.Length > 0)
                    sql += (sql.Length == 0 ? "" : " AND ") + "(T0.КодТипаДокумента IN (" + typeids + "))";

		        if (number.Length > 0)
		        {
		            ParamNumber = number;
		            sql += (sql.Length == 0 ? "" : " AND ") + "(T0.НомерДокументаRL LIKE @Number OR T0.НомерДокументаRLReverse LIKE @NumberReverse)";
		        }
		        if (date.Length > 0)
			        sql += (sql.Length == 0 ? "" : " AND ") + "(T0.ДатаДокумента = '" + date + "')";

		        if (nameWords.Length > 0)
		        {
		            ParamSearchText = nameWords;
		            sql += (sql.Length == 0 ? "" : " AND ") + "(T0.НазваниеДокументаRL LIKE @SearchText)";
		        }
		        if (id.Length > 0)
                    sql = (sql.Length == 0 ? "" : "(" + sql + ") OR ") + "(T0.КодДокумента=" + id + ")";

				return sql.Length > 0;
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write("(");
				ds.w.Write(sql);
				ds.w.Write(")");
			}


			static bool IsType(string str, ref string typeids)
			{
				string sql = @"
SELECT КодТипаДокумента FROM Документы.dbo.ТипыДокументов
WHERE ' '+ТипДокумента like N'% "+SqlEscape(GetWords(str,"[0-9A-ZА-ЯŠŽÕÄÖÜÉÀÈÙÂÊÎÔÛÇËÏŸÆæŒœßŇñ_]+")).Replace(" ","%")+@"%'
";
				if (typeids.Length>0) sql+=" AND КодТипаДокумента IN("+typeids+")";

				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(sql, dt);

				if(dt.Rows.Count==0) return false;
				typeids="";
				for(int i=0;i<dt.Rows.Count;i++)
					typeids+=(typeids.Length==0?"":",")+dt.Rows[i][0].ToString();

				return true;
			}


			static bool IsNumber(string str, ref string numberwords)
			{
				if (str.Length==0) return false;

				numberwords+=str+" ";
				return true;
			}

			public override void RenderShortText()
			{
				ds.w.Write("похож на ");
				
				base.RenderShortText ();
			}
			public override void RenderText()
			{
				ds.w.Write("документ похож на ");
				
				base.RenderText ();
			}
			public override void RenderHtml()
			{
				ds.w.Write("документ похож на: ");
				
				base.RenderHtml ();
			}
			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write(id_xml);
			}

			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}
			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="документ";
				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}


		public class PersonOption:FOptPerson
		{
			string id_xml =  "ЛицаКонтрагенты";
			string id_url =  "persons";

			public override void RenderSqlWhereClause()
			{
				if (!MatchAnyItem||items.Count==1)
				{
					base.RenderSqlWhereClause ();
					return;
				}

				if(Inverse) ds.w.Write("NOT ");
				ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwЛицаДокументов TI (nolock) ");
				ds.w.Write("WHERE TI.КодДокумента=T0.КодДокумента AND TI.КодЛица IN (");
				RenderCSVList();
				ds.w.Write("))");
			}


			protected override void RenderSqlWhereClauseItem()
			{
				ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwЛицаДокументов TI (nolock) ");
				ds.w.Write("WHERE TI.КодДокумента=T0.КодДокумента AND TI.КодЛица = {0})",curItem.value);
			}


			public override void RenderShortText()
			{
				if(items.Count>1) ds.w.Write("по лицам ");
				else ds.w.Write("по лицу ");

				base.RenderShortText();
			}


			public override void RenderText()
			{
				if(items.Count>1) ds.w.Write("документ по лицам-контрагентам ");
				else ds.w.Write("документ по лицу-контрагенту ");

				base.RenderText();
			}


			public override void RenderHtml()
			{
				if(items.Count>1) ds.w.Write("документ по лицам-контрагентам: ");
				else ds.w.Write("документ по лицу-контрагенту: ");
				
				base.RenderHtml();
			}


			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write(id_xml);
			}


			public override void SaveToUrl(ref string url)
			{
				base.SaveToUrl (ref url);
				
				Match m = Regex.Match(url,"(\\?|&|^)(_?)"+id_url+"=([^&]{0,})(&|$)",RegexOptions.IgnoreCase );
				if (m.Success) url=url.Remove(m.Groups[2].Index,m.Value.Length-m.Groups[1].Length);

				string s="";
				s+=Fixed?"":"_"; 
				s+=id_url;
				s+="=";
				
				FOptItem item;
				for(int i=0;i<items.Count;i++)
				{
					item=(FOptItem)items[i];
					if(i>0) s+=",";
					s+=item.value;
				}
				if ((flags&FOptFlags.MatchAnyItem)!=FOptFlags.MatchAnyItem) s+="A";

				url+="&"+s;
			}


			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
				ids[i++]=id_url;
			}


			public PersonOption(Kesco.Lib.Web.DBManager.DSO  filter, string id, string oldElementName):base(filter,id)
			{
				description="лица-контрагенты";

				flags=FOptFlags.None;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse|FOptFlags.MatchAnyItem;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}


		public class TypeOption : FOptEntity
		{
			string id_xml = "ТипДокумента";
			string id_url = "types";

            public override void RenderSqlWhereClause()
            {
                SqlDataAdapter da = null;
                DataTable dt = null;
                ArrayList itemAdv = new ArrayList();
                FOptItem _item;
                string _sql = "";
                foreach (FOptItem item in items)
                {
                    if( ( item.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals )
                        itemAdv.Add(item);

                    if ((item.flags & FOptItemFlags.ChildOf) == FOptItemFlags.ChildOf)
                    {
                        _sql = @"
DECLARE @L int, @R int";
                       if ((item.flags & FOptItemFlags.SameAs) == FOptItemFlags.SameAs)
                        _sql += string.Format(@"
SELECT @L = ISNULL(Pr.L, Ch.L), @R = ISNULL(Pr.R, Ch.R) 
FROM ТипыДокументов Ch
        LEFT JOIN ТипыДокументов Pr ON Pr.КодТипаДокумента = Ch.Parent
WHERE Ch.КодТипаДокумента={0}", item.value );
                       else
                        _sql +=string.Format(@"
SELECT @L = L, @R = R FROM ТипыДокументов WHERE КодТипаДокумента={0}", item.value);

_sql +=@"
SELECT КодТипаДокумента FROM ТипыДокументов WHERE @L <= L AND R <= @R";

                        da = new SqlDataAdapter(_sql, Kesco.Lib.Web.Config.Settings.DS_document);
                        dt = new DataTable();

                        try
                        {
                            da.Fill(dt);
                        }
                        catch (Exception ex)
                        {
                            Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException("Ошибка при получении типов документов в DSODoc", ex, da.SelectCommand));
                            throw ex;
                        }

                        for (int i = 0; i < dt.Rows.Count; i++)
                        { 
                            _item = new FOptItem((int)dt.Rows[i][0]);
                            if (!items.Contains(_item)) itemAdv.Add(_item); 
                        }
                    }
                }

                items.Clear();
                items = itemAdv;
                if( Inverse ) ds.w.Write( "NOT " );
                ds.w.Write( "T0.КодТипаДокумента IN(" );
                RenderCSVList();
                ds.w.Write(")");
            }

//            public override bool RenderSqlPrepClause()
//            {
//                if( !base.RenderSqlPrepClause() ) return false;

//                ds.w.Write( @"
//DECLARE @Types TABLE(КодТипаДокумента int)
//DECLARE @L int, @R int" );

//                foreach( FOptItem item in items )
//                {
//                    if( ( item.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals )
//                        ds.w.Write( @"
//INSERT @Types SELECT {0} КодТипаДокумента", item.value );

//                    if( ( item.flags & FOptItemFlags.ChildOf ) == FOptItemFlags.ChildOf )
//                    {
//                        if( ( item.flags & FOptItemFlags.SameAs ) == FOptItemFlags.SameAs )
//                            ds.w.Write( @"
//SELECT @L = ISNULL(Pr.L, Ch.L), @R = ISNULL(Pr.R, Ch.R) FROM ТипыДокументов Ch
//	LEFT JOIN ТипыДокументов Pr ON Pr.КодТипаДокумента = Ch.Parent
//WHERE Ch.КодТипаДокумента={0}", item.value );
//                        else
//                            ds.w.Write( @"
//SELECT @L = L, @R = R FROM ТипыДокументов WHERE КодТипаДокумента={0}", item.value );

//                        ds.w.Write( @"
//INSERT @Types SELECT КодТипаДокумента FROM ТипыДокументов WHERE @L <= L AND R <= @R", item.value );
//                    }
//                }

//                ds.w.Write( "\n\n" );
//                return true;
//            }


            //public override void RenderSqlWhereClause()
            //{
            //    if( Inverse ) ds.w.Write( "NOT " );
            //    ds.w.Write( "EXISTS (SELECT * FROM @Types TI WHERE T0.КодТипаДокумента=TI.КодТипаДокумента)" );
            //}


			public override void RenderShortText()
			{
				ds.w.Write( "тип документа " );
				base.RenderShortText();
			}


			public override void RenderText()
			{
				ds.w.Write( "документ типа " );
				base.RenderText();
			}


			public override void RenderHtml()
			{
				ds.w.Write( "документ типа: " );
				base.RenderHtml();
			}


			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write( id_xml );
			}


			protected override void RenderItemText()
			{
				base.RenderItemText();
				if( ( curItem.flags & FOptItemFlags.ChildOf ) == FOptItemFlags.ChildOf )
					ds.w.Write( " (c уточнениями)" );
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );

				Match m = Regex.Match( url, "(\\?|&|^)(_?)" + id_url + "=([^&]{0,})(&|$)", RegexOptions.IgnoreCase );
				if( m.Success ) url = url.Remove( m.Groups[2].Index, m.Value.Length - m.Groups[1].Length );

				string s = "";
				s += Fixed ? "" : "_";
				s += id_url;
				s += "=";

				FOptItem item;
				for( int i = 0; i < items.Count; i++ )
				{
					item = (FOptItem)items[i];
					if( i > 0 ) s += ",";
					s += item.value;
					if( ( item.flags & FOptItemFlags.SameAs ) == FOptItemFlags.SameAs ) s += "s";
					if( ( item.flags & FOptItemFlags.ChildOf ) == FOptItemFlags.ChildOf ) s += "c";
				}
				url += "&" + s;
			}


			protected override void GetItemsTextByIDs( string ids, DataTable dt )
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( "SELECT КодТипаДокумента, ТипДокумента FROM ТипыДокументов WHERE КодТипаДокумента IN (" + ids + ")", dt );
			}


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[i++] = id_xml;
				ids[i++] = id_url;
			}


			public TypeOption( Kesco.Lib.Web.DBManager.DSO filter, string id, string oldElementName ) : base( filter, id )
			{
				description = "тип документа";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals | FOptItemFlags.ChildOf | FOptItemFlags.SameAs;
				itemFlagsMask = FOptItemFlags.ChildOf | FOptItemFlags.SameAs;
			}
		}


		public class NumberOption:FOptText
		{
			string id_xml =  "Document.Номер";

			protected override void RenderSqlLValue()
			{
				ds.w.Write(" T0.НомерДокумента");
			}


			public override void RenderShortText()
			{
				ds.w.Write("c номером ");
				base.RenderShortText();
			}
			public override void RenderText()
			{
				ds.w.Write("номер документа ");
				base.RenderText();
			}
			public override void RenderHtml()
			{
				ds.w.Write("номер документа: ");
				base.RenderHtml();
			}
			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write(id_xml);
			}


			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}

			public NumberOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
			
				description="номер документа";
				flags=FOptFlags.TextEquals;
				flagsMask=FOptFlags.TextEquals|FOptFlags.TextBeginsWith|FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}


		public class DateOption:FOptDateTime
		{
			string id_xml = "Дата";


			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.ДатаДокумента");
			}


			public override void RenderShortText()
			{
				ds.w.Write("дата документа ");

				RenderShortTextItems();
			}


			public override void RenderText()
			{
				ds.w.Write("дата документа ");

				base.RenderText();
			}


			public override void RenderHtml()
			{
				ds.w.Write("дата документа: ");

				base.RenderHtml ();
			}


			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write(id_xml);
			}


			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}


			public DateOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="дата документа";
			}
		}


		public class DescriptionOption:FOptText
		{
			string id_xml =  "Описание";


			public override void RenderShortText()
			{
				ds.w.Write("описание ");

				RenderShortTextItems();
			}


			public override void RenderText()
			{
				if(items.Count>1) ds.w.Write("описание содержит слова ");
				else ds.w.Write("описание содержит слово (фразу) ");

				base.RenderText();
			}


			public override void RenderHtml()
			{
				if(items.Count>1) ds.w.Write("описание содержит слова: ");
				else ds.w.Write("описание содержит слово (фразу): ");
				
				base.RenderHtml ();
			}


			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write(id_xml);
			}


			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}


			public DescriptionOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				
				description="описание";
			}
		}


		public class LinkedDocOption:FOptDoc
		{
			string id_xml = "СвязанСДокументом";
			string _field=""; //коллекция
			public string _Field{get{return _field;}set{_field=value;}}
			//Parents означает что у выбранного документа существуют потомки ксуществуют документы-основания
			//

			protected override void RenderSqlWhereClauseItem()
			{
				StringCollection col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_field);
				for(int i=col.Count-1;i>=0;i--) if(!Regex.IsMatch(col[i],"^\\d+$")) col.RemoveAt(i);

				bool c = (curItem.flags&FOptItemFlags.ChildOf)==FOptItemFlags.ChildOf;
				bool c0 = (curItem.flags&FOptItemFlags.DirectChildOf)==FOptItemFlags.DirectChildOf;
				c0&=!c;
				bool p = (curItem.flags&FOptItemFlags.ParentOf)==FOptItemFlags.ParentOf;
				bool p0 = (curItem.flags&FOptItemFlags.DirectParentOf)==FOptItemFlags.DirectParentOf;
				p0&=!p;
			
				if((c||c0) && (p||p0)) ds.w.Write("(");
				
				//искомый документ является основанием документа {0}
				if(p)	ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.fn_ВсеОснования({0}) TI Where TI.КодДокумента=T0.КодДокумента)",curItem.value);
				//искомый документ является непосредственным основанием документа {0}
				if(p0)
				{
					ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwСвязиДокументов TI (nolock) WHERE TI.КодДокументаВытекающего={0} AND TI.КодДокументаОснования=T0.КодДокумента",curItem.value);
					if(col.Count>0) ds.w.Write(" AND TI.КодПоляДокумента IN ({0})", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col));
					ds.w.Write(")");
				}

				if((c||c0) && (p||p0)) ds.w.Write(" OR ");	
				
				//искомый документ вытекает из документа {0}
				if(c)	ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.fn_ВсеВытекающие({0}) TI Where TI.КодДокумента=T0.КодДокумента)",curItem.value);
				//искомый документ непосредственно вытекает из документа {0}
				if(c0)
				{
					ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwСвязиДокументов TI (nolock) WHERE TI.КодДокументаОснования={0} AND TI.КодДокументаВытекающего=T0.КодДокумента",curItem.value);
					if(col.Count>0) ds.w.Write(" AND TI.КодПоляДокумента IN ({0})", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col));
					ds.w.Write(")");

				}

				if((c||c0) && (p||p0)) ds.w.Write(")");	
			}


			public override void RenderShortText()
			{
				ds.w.Write("связан с документом ");
				base.RenderShortText ();
			}


			public override void RenderText()
			{
				if(items.Count>1) ds.w.Write("документ связан с документами ");
				else ds.w.Write("документ связан с документом: ");

				base.RenderText ();
			}


			public override void RenderHtml()
			{
				if(items.Count>1) ds.w.Write("документ связан с документами: ");
				else ds.w.Write("документ связан с документом: ");

				base.RenderHtml ();
			}


			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write(id_xml);
			}


			protected override void RenderItemText()
			{
				bool c = (curItem.flags&FOptItemFlags.ChildOf)==FOptItemFlags.ChildOf;
				bool c0 = (curItem.flags&FOptItemFlags.DirectChildOf)==FOptItemFlags.DirectChildOf;
				c0&=!c;
				bool p = (curItem.flags&FOptItemFlags.ParentOf)==FOptItemFlags.ParentOf;
				bool p0 = (curItem.flags&FOptItemFlags.DirectParentOf)==FOptItemFlags.DirectParentOf;
				p0&=!p;

				//ищем документ, который является основанием докмента
				if(p)	ds.w.Write(" является основанием"); 
				if(p0)	ds.w.Write(" является непосредственным основанием");
				if((p||p0) && (c||c0)) ds.w.Write(" или");
				if(c)	ds.w.Write(" вытекает из"); 
				if(c0)	ds.w.Write(" непосредственно вытекает из");
				ds.w.Write(" документа ");

				base.RenderItemText ();
			}


			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}

			public LinkedDocOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="документ связан с другим документом";

				flags=FOptFlags.None;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse|FOptFlags.MatchAnyItem;
				itemFlagsDefault=FOptItemFlags.DirectChildOf|FOptItemFlags.DirectParentOf;
				itemFlagsMask=FOptItemFlags.ChildOf|FOptItemFlags.DirectChildOf|FOptItemFlags.ParentOf|FOptItemFlags.DirectParentOf;
			}
		}


		public class AtWorkOption: FOptDel
		{
			string id_xml = "находится в Работе";
			
			public override void RenderSqlWhereClause()
			{
				ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwДокументыВРаботе TI (nolock) ");
				ds.w.Write("WHERE TI.КодДокумента=T0.КодДокумента AND КодСотрудника={0})",
					CurrentEmployeeID);
			}


			public override void RenderShortText()
			{
				ds.w.Write("находятся в работе");
			}
			public override void RenderText()
			{
				ds.w.Write("документ находится в работе");
			}
			public override void RenderHtml()
			{
				ds.w.Write("документ находится в работе");
			}
			
			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}
			public AtWorkOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				
				description="документ находится в работе";

				flags=FOptFlags.None;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.None;
				itemFlagsMask=FOptItemFlags.None;
			}
		}



		public class SzNotInZvkOption:FOpt
		{
			string id_xml = "служебка находится в заявке";
			
			public override void RenderSqlWhereClause()
			{
			
			//	ds.w.Write("NOT EXISTS (SELECT * FROM Документы.dbo.vwПозицииЗаявокНаОтгрузку ПЗО ");
			//	ds.w.Write("WHERE ПЗО.КодСлужебкиНаОтгрузку=T0.КодДокумента)");
				ds.w.Write(@"
EXISTS(
		SELECT SZ.КодДокумента 
		FROM Документы.dbo.vwДокументыДанные SZ (nolock)
			LEFT OUTER JOIN Документы.dbo.vwПозицииЗаявокНаОтгрузку ZVK (nolock) ON SZ.КодДокумента=ZVK.КодСлужебкиНаОтгрузку
		WHERE SZ.КодДокумента=T0.КодДокумента AND (ZVK.КодПозицииЗаявкиНаОтгрузку IS NULL OR SZ.Float1-ZVK.Количество>0.0001)
	)
");
			}

			public override void RenderShortText()
			{
				ds.w.Write("служебки не вошедшие в заявки");
			}
			public override void RenderText()
			{
				ds.w.Write("служебки не вошедшие в заявки");
			}
			public override void RenderHtml()
			{
				ds.w.Write("служебки не вошедшие в заявки");
			}
			
			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}
			public SzNotInZvkOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="служебка не вошедшая в заявки";

				flags=FOptFlags.None;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.None;
				itemFlagsMask=FOptItemFlags.None;
			}
		}


		public class ChangedByOption:FOptEmployee
		{
			string id_xml = "Document.ChangedBy";


			public override void RenderSqlWhereClause()
			{
				if (items.Count>1)
				{
					ds.w.Write("T0.Изменил IN (");
					RenderCSVList();
					ds.w.Write(")");
				}
				if (items.Count==1) ds.w.Write("T0.Изменил={0}",((FOptItem)items[0]).value);
			}

			public override void RenderShortText()
			{
				ds.w.Write("оставлены ");
				base.RenderShortText();
			}
			public override void RenderText()
			{
				if (items.Count>1) ds.w.Write("документ составлен сотрудниками ");
				else ds.w.Write("документ составлен сотрудником ");

				base.RenderText ();
			}
			public override void RenderHtml()
			{
				if (items.Count>1) ds.w.Write("документ составлен сотрудниками: ");
				else ds.w.Write("документ составлен сотрудником: ");

				base.RenderHtml ();
			}


			protected override void RenderHtmlLinkHref()
			{
				ds.w.Write(id_xml);
			}


			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id_xml;
			}

			public ChangedByOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="документ изменен сотрудником";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}


//		eForm_ЭлФорма						= new EForm_ЭлФормаOption					(this,"EForm.ЭлФорма");				//документ имеет электронную форму Option
//		eForm_ЭлФормаОтсутствует			= new EForm_ЭлФормаОтсутствуетOption		(this,"EForm.ЭлФормаОтсутствует");	//"документ не имеет электронной формы" Option
//		eForm_Выполнен						= new EForm_ВыполненOption					(this,"EForm.Выполнен");			//"документ выполнен"		Option
//		eForm_НеВыполнен					= new EForm_НеВыполненOption				(this,"EForm.НеВыполнен");			//"документ не выполнен"	Option	
//		eForm_Подписан						= new EForm_ПодписанOption					(this,"EForm.Подписан");			//"документ подписан" Patterns.EmployeeListOption
//		eForm_ПодписанМной					= new EForm_ПодписанМнойOption				(this,"EForm.ПодписанМной");		//"документ подписан мной"	Option	
//		eForm_НеПодписан					= new EForm_НеПодписанOption				(this,"EForm.НеПодписан");			//"документ не подписан"	Patterns.EmployeeListOption
//		eForm_НеПодписанМной				= new EForm_НеПодписанМнойOption			(this,"EForm.НеПодписанМной");		//"документ не подписан мной"	Option
//		eForm_ChangedBy						= new EForm_ChangedByOption					(this,"EForm.ChangedBy");			//"эл.форма изменена сотрудником" Patterns.EmployeeListOption
//		eForm_ChangedByMe					= new EForm_ChangedByMeOption				(this,"EForm.ChangedByMe");			//"эл. форма изменена мной"	Option	


		public class EFormOption:FOpt
		{
			#region КлассыОпций
			public class ExistsOption:FOpt
			{
				string id_xml =  "ЭлФорма";

				public override void RenderSqlWhereClause()
				{
					if (Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwДокументыДанные TI (nolock) WHERE TI.КодДокумента=T0.КодДокумента)");
				}
				
				public override void RenderShortText()
				{
					ds.w.Write("имеется эл.форма");
				}
				public override void RenderText()
				{
					ds.w.Write("документ имеет электронную форму");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ имеет электронную форму");
				}
			
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public ExistsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ имеет электронную форму";
					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}
			public class NotExistsOption:FOpt
			{
				string id_xml =  "ЭлФормаОтсутствует";
				
				
				public override void RenderSqlWhereClause()
				{
					if(!Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwДокументыДанные TI (nolock) WHERE TI.КодДокумента=T0.КодДокумента)");
				}
				
				public override void RenderShortText()
				{
					ds.w.Write("отсутствует эл.форма");
				}
				public override void RenderText()
				{
					ds.w.Write("документ не имеет электронной формы");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ не имеет электронной формы");
				}


				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public NotExistsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ не имеет электронной формы";
					
					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}


			public class ChangedByOption:FOptEmployee
			{
				string id_xml =  "EForm.ChangedBy";

				public override void RenderSqlWhereClause()
				{
					
					if(Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwДокументыДанные TI (nolock) WHERE TI.КодДокумента=T0.КодДокумента AND ");
					
					if (items.Count>1)
					{
						ds.w.Write("TI.Изменил IN (");
						RenderCSVList();
						ds.w.Write(")");
					}
					if (items.Count==1) ds.w.Write("TI.Изменил={0}",((FOptItem)items[0]).value);

					ds.w.Write(")");
				}


				public override void RenderShortText()
				{
					ds.w.Write("эл.ф. составлена ");

					base.RenderShortText ();
				}
				public override void RenderText()
				{
					if (items.Count>1) ds.w.Write("эл.форма составлена сотрудниками ");
					else ds.w.Write("эл.форма составлена сотрудником ");

					base.RenderText ();
				}
				public override void RenderHtml()
				{
					if (items.Count>1) ds.w.Write("эл.форма составлена сотрудниками: ");
					else ds.w.Write("эл.форма составлена сотрудником: ");

					base.RenderHtml ();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}


				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public ChangedByOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="эл.форма изменена сотрудником";

					flags=FOptFlags.MatchAnyItem;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.Equals;
					itemFlagsMask=FOptItemFlags.None;
				}
			}


			public class ChangedByMeOption:FOptDel
			{
				string id_xml = "EForm.ChangedByMe";

				public override void RenderSqlWhereClause()
				{
					if(Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM Документы.dbo.vwДокументыДанные TI (nolock) ");
					ds.w.Write("WHERE TI.КодДокумента=T0.КодДокумента AND TI.Изменил={0})",
						CurrentEmployeeID);
				}
		

				public override void RenderShortText()
				{
					ds.w.Write("эл.ф. составлена мной");
				}
				public override void RenderText()
				{
					ds.w.Write("эл. форма изменена мной");
				}
				public override void RenderHtml()
				{
					ds.w.Write("эл. форма изменена мной");
				}


				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public ChangedByMeOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					
					description="эл. форма изменена мной";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}

			#endregion

			ExistsOption exists;
			NotExistsOption notExists;
			ChangedByOption changedBy;
			ChangedByMeOption changedByMe;

			#region ACCESSORS
			public ExistsOption Exists
			{
				get{return exists;}
			}
			public NotExistsOption NotExists
			{
				get{return notExists;}
			}
			public ChangedByOption ChangedBy
			{
				get{return changedBy;}
			}
			public ChangedByMeOption ChangedByMe
			{
				get{return changedByMe;}
			}
			
			#endregion

			public override void RenderHelpComment()
			{
				base.RenderHelpComment ();
				ds.w.Write("группирует опции поиска относящиеся к данным документа, больше никакой нагрузки не несет");
			}


			public EFormOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter, id)
			{
				exists=new ExistsOption(filter,id+".exists");
				notExists=new NotExistsOption(filter,id+".notExists");
				changedBy=new ChangedByOption(filter,id+".changedBy");
				changedByMe=new ChangedByMeOption(filter,id+".changedByMe");

				is4Sql=false;
				is4User=false;
			}
		}


		public class ImageOption:FOpt
		{

			#region КлассыОпций
		
			















			
			public class ExistsOption:FOpt
			{
				string id_xml = "Изображение";
				


				public override void RenderSqlWhereClause()
				{
					if(Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM vwИзображенияДокументов TI WHERE TI.КодДокумента=T0.КодДокумента)");
				}
		
				public override void RenderShortText()
				{
					ds.w.Write("с изобр.");
				}
				public override void RenderText()
				{
					ds.w.Write("документ имеет изображение");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ имеет изображение");
				}



				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public ExistsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ имеет изображение";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}
			
			








			
			
			
			public class NotExistsOption:FOpt
			{
				string id_xml = "ИзображениеОтсутствует";
				


				public override void RenderSqlWhereClause()
				{
					if(!Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM vwИзображенияДокументов TI WHERE TI.КодДокумента=T0.КодДокумента)");
				}
		
				public override void RenderShortText()
				{
					ds.w.Write("без изобр.");
				}
				public override void RenderText()
				{
					ds.w.Write("документ не имеет изображения");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ не имеет изображения");
				}
				
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public NotExistsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ не имеет изображения";
					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}

			
			
			
		
			
			
			public class ScanedOption:FOptDateTime
			{
				string id_xml = "ДатаАрхивирования";
				
				
				
				public override void RenderSqlWhereClause()
				{
					ds.w.Write("EXISTS (SELECT * FROM vwИзображенияДокументов TI WHERE TI.КодДокумента=T0.КодДокумента AND ");
					base.RenderSqlWhereClause();
					ds.w.Write(")");
				}
				protected override void RenderSqlLValue()
				{
					ds.w.Write("TI.ДатаСканирования");
				}


			

                public override void RenderShortText()
				{
					ds.w.Write("дата поступления изображения документа ");

					RenderShortTextItems();
				}
				public override void RenderText()
				{
					ds.w.Write("дата поступления изображения документа ");

					base.RenderText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("дата поступления изображения документа: ");
				
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}

			
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public ScanedOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					
					description="дата поступления изображения документа";
				}
			}
			
			
			



			
			
			public class ArchiveOption:FOptEntity
			{
				string id_xml = "Хранилище";
				
				
				public override bool RenderSqlPrepClause()
				{
					if(!base.RenderSqlPrepClause()) return false;
			
					ds.w.Write(@"
DECLARE @ImageArchives TABLE(КодХранилища int)
DECLARE @ImageArchiveL int
DECLARE @ImageArchiveR int
");

					foreach(FOptItem item in items)		
					{
					
						if((item.flags&FOptItemFlags.ChildOf)==FOptItemFlags.ChildOf)
							ds.w.Write(@"
SELECT @ImageArchiveL=L,@ImageArchiveR=R FROM Хранилища WHERE КодХранилища={0}
INSERT @ImageArchives SELECT КодХранилища FROM Хранилища WHERE @ImageArchiveL<=L AND R<=@ImageArchiveR",item.value);
						else
							ds.w.Write("INSERT @ImageArchives VALUES ({0})",item.value);

					}
					
					ds.w.Write("\r\n\r\n");
					return true;
				}


				public override void RenderSqlWhereClause()
				{
					if(Inverse) ds.w.Write("NOT ");
					ds.w.Write(@"EXISTS (SELECT * FROM vwИзображенияДокументов TI 
INNER JOIN @ImageArchives T2 ON TI.КодХранилища = T2.КодХранилища
WHERE TI.КодДокумента=T0.КодДокумента)");
				}

			

				public override void RenderShortText()
				{
					ds.w.Write("хранилище ");

					RenderShortTextItems();
				}
				public override void RenderText()
				{
					ds.w.Write("оригинал документа хранится в хранилище ");

					base.RenderText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("оригинал документа хранится в хранилище: ");
				
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}


				protected override void RenderItemText()
				{
					base.RenderItemText();

					if((curItem.flags&FOptItemFlags.ChildOf)==FOptItemFlags.ChildOf)
						ds.w.Write(" (включая подархивы)");
				}

				
				
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				protected override void GetItemsTextByIDs(string ids, DataTable dt)
				{
					Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT КодХранилища, Хранилище FROM Хранилища WHERE КодХранилища IN ("+ids+")",dt);
				}


				public ArchiveOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="оригинал документа хранится в хранилище";

					flags=FOptFlags.MatchAnyItem;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse|FOptFlags.MatchAnyItem;
					itemFlagsDefault=FOptItemFlags.Equals;
					itemFlagsMask=FOptItemFlags.ChildOf;
				}
			}
			
		
			#endregion

			ExistsOption exists;
			NotExistsOption notExists;
			ScanedOption scaned;
			ArchiveOption archive;

			#region ACCESSORS
			public ScanedOption Scaned
			{
				get {return scaned;}
			}
			public ArchiveOption Archive
			{
				get {return archive;}
			}
			public ExistsOption Exists
			{
				get {return exists;}
			}
			public NotExistsOption NotExists
			{
				get {return notExists;}
			}
			#endregion

			public override void RenderHelpComment()
			{
				base.RenderHelpComment ();
				ds.w.Write("группирует опции поиска относящиеся к изображению документа, больше никакой нагрузки не несет");
			}
			public ImageOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter, id)
			{
				exists=new ExistsOption(filter,id+".exists");
				notExists=new NotExistsOption(filter,id+".notExists");
				scaned=new ScanedOption(filter,id+".scaned");
				archive=new ArchiveOption(filter,id+".archive");

				is4Sql=false;
				is4User=false;
			}
		}


		public class SignOption:FOpt
		{

			#region КлассыОпций
			
			
			public class SignedOption:FOpt
			{
				string id_xml =  "Подписан";
				



				public override void RenderSqlWhereClause()
				{
					if(Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM ПодписиДокументов TI WHERE TI.КодИзображенияДокумента IS NULL AND TI.КодДокумента=T0.КодДокумента)");
				}
		
				public override void RenderShortText()
				{
					ds.w.Write("подписаны");
				}
				public override void RenderText()
				{
					ds.w.Write("документ подписан");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ подписан");
				}
				
				
				
				
				
				
				
				
				
				
				
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public SignedOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ подписан";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}

			
			
			public class FinishedOption:FOpt
			{
				string id_xml =  "Выполнен";
				



				public override void RenderSqlWhereClause()
				{
					if(Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM ПодписиДокументов TI WHERE TI.КодИзображенияДокумента IS NULL AND TI.КодДокумента=T0.КодДокумента AND TI.ТипПодписи=1)");
				}
		
				public override void RenderShortText()
				{
					ds.w.Write("выполнены");
				}
				public override void RenderText()
				{
					ds.w.Write("документ выполнен");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ выполнен");
				}
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public FinishedOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ выполнен";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}


            
			public class NotFinishedOption:FOpt
			{
				string id_xml =  "НеВыполнен";
				
				public override void RenderSqlWhereClause()
				{
					if(!Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM ПодписиДокументов TI WHERE TI.КодИзображенияДокумента IS NULL AND TI.КодДокумента=T0.КодДокумента AND TI.ТипПодписи=1)");
				}
		
				public override void RenderShortText()
				{
					ds.w.Write("не выполнены");
				}
				public override void RenderText()
				{
					ds.w.Write("документ не выполнен");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ не выполнен");
				}
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public NotFinishedOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ не выполнен";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}


            public class CategoryIsMobileOption : FOpt
            {
                string id_xml = "Сотовая";

                public override void RenderSqlWhereClause()
                {
                    if (Inverse) ds.w.Write("NOT ");
                    ds.w.Write("EXISTS (SELECT * FROM vwКатегорииДокументов TI WHERE TI.КодДокумента=T0.КодДокумента AND TI.КодКатегории=1)");
                }

               

                public override void GetIDs(string[] ids, ref int i)
                {
                    base.GetIDs(ids, ref i);
                    ids[i++] = id_xml;
                }

                public CategoryIsMobileOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
                {
                    description = "документ имеет категорию - сотовая";

                    flags = FOptFlags.None;
                    flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                    itemFlagsDefault = FOptItemFlags.None;
                    itemFlagsMask = FOptItemFlags.None;
                }
            }



            public class SignedByOption:FOptEmployee
			{
				string id_xml =  "Подписан";
				
				public override bool RenderSqlPrepClause()
				{
					return Enabled;
				}

				public override void RenderSqlWhereClause()
				{
					
					if(Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM ПодписиДокументов TI WHERE TI.КодИзображенияДокумента IS NULL AND TI.КодДокумента=T0.КодДокумента");

					if(items.Count>0)
					{
						ds.w.Write(" AND (");
						base.RenderSqlWhereClause();
						ds.w.Write(")");
					
					}

					ds.w.Write(")");
				}
				protected override void RenderSqlWhereClauseItem()
				{
					ds.w.Write("TI.КодСотрудникаЗа={0} OR TI.КодСотрудника={0}",curItem.value);
				}

		
				public override void RenderShortText()
				{
					ds.w.Write("подписан ");
					base.RenderShortText();
				}
				public override void RenderText()
				{
					ds.w.Write("документ подписан ");
					base.RenderText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ подписан: ");
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}
				protected override void RenderHtmlEmptyListText()
				{
					ds.w.Write("кем либо");
				}

					
				
						
				
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}
                public SignedByOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ подписан";

					flags=FOptFlags.MatchAnyItem;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse|FOptFlags.MatchAnyItem;
					itemFlagsDefault=FOptItemFlags.Equals;
					itemFlagsMask=FOptItemFlags.None;
				}
			}
			
			
			





			
			
			public class NotSignedByOption:FOptEmployee
			{
				string id_xml =  "НеПодписан";
				
				public override bool RenderSqlPrepClause()
				{
					return Enabled;
				}

				public override void RenderSqlWhereClause()
				{
					
					if(!Inverse) ds.w.Write("NOT ");
					ds.w.Write("EXISTS (SELECT * FROM ПодписиДокументов TI WHERE TI.КодИзображенияДокумента IS NULL AND TI.КодДокумента=T0.КодДокумента");
					if(items.Count>0)
					{
						ds.w.Write(" AND (");
						base.RenderSqlWhereClause();
						ds.w.Write(")");
					}
					ds.w.Write(")");
				}
				protected override void RenderSqlWhereClauseItem()
				{
					ds.w.Write("TI.КодСотрудникаЗа={0} OR TI.КодСотрудника={0}",curItem.value);
				}

				public override void RenderShortText()
				{
					ds.w.Write("не подписан ");
					base.RenderShortText();
				}
				public override void RenderText()
				{
					ds.w.Write("документ не подписан ");
					base.RenderText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ не подписан: ");
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}
				protected override void RenderHtmlEmptyListText()
				{
					ds.w.Write("никем");
				}



				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}
				public NotSignedByOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ не подписан";

					flags=FOptFlags.MatchAnyItem;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse|FOptFlags.MatchAnyItem;
					itemFlagsDefault=FOptItemFlags.Equals;
					itemFlagsMask=FOptItemFlags.None;
				}
			}
			public class SignedByMeOption:FOptDel
			{
				string id_xml =  "ПордписанМной";
				
				public override void RenderSqlWhereClause()
				{
					if(Inverse) ds.w.Write("NOT ");
					ds.w.Write(@"EXISTS (SELECT * FROM ПодписиДокументов TI 
WHERE TI.КодИзображенияДокумента IS NULL AND TI.КодДокумента=T0.КодДокумента AND (TI.КодСотрудникаЗа={0} OR TI.КодСотрудника={0}))",CurrentEmployeeID);		
				}
		
				public override void RenderShortText()
				{
					ds.w.Write("подписаны мной");
				}
				public override void RenderText()
				{
					ds.w.Write("документ подписан мной");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ подписан мной");
				}
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}
				public SignedByMeOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ подписан мной";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}

			public class NotSignedByMeOption:FOptDel
			{
				string id_xml =  "НеПодписанМной";
				
				public override void RenderSqlWhereClause()
				{
					if(!Inverse) ds.w.Write("NOT ");
					ds.w.Write(@"EXISTS (SELECT * FROM ПодписиДокументов TI 
WHERE TI.КодИзображенияДокумента IS NULL AND TI.КодДокумента=T0.КодДокумента AND (TI.КодСотрудникаЗа={0} OR TI.КодСотрудника={0}))",CurrentEmployeeID);
				}
		
				public override void RenderShortText()
				{
					ds.w.Write("не подписаны мной");
				}
				public override void RenderText()
				{
					ds.w.Write("документ не подписан мной");
				}
				public override void RenderHtml()
				{
					ds.w.Write("документ не подписан мной");
				}
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}
				public NotSignedByMeOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="документ не подписан мной";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}
			#endregion

			FinishedOption finished;
			NotFinishedOption notFinished;
            CategoryIsMobileOption categiryIsMobile;
            SignedByOption signedBy;
			NotSignedByOption notSignedBy;
			SignedByMeOption signedByMe;
			NotSignedByMeOption notSignedByMe;

			SignedOption signed;

			#region ACCESSORS

			public SignedOption Signed
			{
				get{return signed;}
			}

			public FinishedOption Finished
			{
				get{return finished;}
			}
			public NotFinishedOption NotFinished
			{
				get{return notFinished;}
			}

            public CategoryIsMobileOption CategoryIsMobile
            {
                get { return categiryIsMobile; }
            }

            public SignedByOption SignedBy
			{
				get{return signedBy;}
			}
			public NotSignedByOption NotSignedBy
			{
				get{return notSignedBy;}
			}
			public SignedByMeOption SignedByMe
			{
				get{return signedByMe;}
			}
			public NotSignedByMeOption NotSignedByMe
			{
				get{return notSignedByMe;}
			}
			#endregion

			public override void RenderHelpComment()
			{
				base.RenderHelpComment ();
				ds.w.Write("группирует опции поиска относящиеся к подписям по документу, больше никакой нагрузки не несет");
			}
			public SignOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				finished=new FinishedOption(filter,id+".finished");
				notFinished=new NotFinishedOption(filter,id+".notFinished");
                categiryIsMobile = new CategoryIsMobileOption(filter,id+ ".categiryIsMobile");
				signedBy=new SignedByOption(filter,id+".signedBy");
				notSignedBy=new NotSignedByOption(filter,id+".notSignedBy");
				signedByMe=new SignedByMeOption(filter,id+".signedByMe");
				notSignedByMe=new NotSignedByMeOption(filter,id+".notSignedByMe");

				signed=new SignedOption(filter,id+".signed");

				is4Sql=false;
				is4User=false;
			}
		}


		public class MsgInOption:FOpt
		{
			#region КлассыОпций
			public class TextOption:FOptText
			{
				string id_xml = "Message.Incoming.Text";
				//					if (oText!=null)
				//						s+=" AND "+oText.GetSQLCondition2("TI.Сообщение");	
			
				
				public override void RenderShortText()
				{
					ds.w.Write("ообщение ");
					base.RenderShortText();
				}
				protected override void RenderItemText()
				{
					ds.w.Write("текст полученного сообщения ");
					base.RenderItemText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("текст полученного сообщения: ");
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}
				
				public TextOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					is4Sql=false;
					description="текст полученного сообщения";
				}
			}
			public class ByOption:FOptEmployee
			{
				string id_xml =  "Message.Incoming.By";
				
				public override bool RenderSqlPrepClause()
				{
					return Enabled;
				}
				public override void RenderSqlWhereClause()
				{
					ds.w.Write("TI.КодСотрудникаОтправителя");
					if(Inverse) ds.w.Write(" NOT");
					ds.w.Write(" IN (");
					RenderCSVList();
					ds.w.Write(")");
				}




				public override void RenderShortText()
				{
					ds.w.Write("получено от сотрудника ");
					base.RenderShortText();
				}
				protected override void RenderItemText()
				{
					ds.w.Write("соообщение полученно от ");
					base.RenderItemText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("соообщение полученно от: ");
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}
				protected override void RenderHtmlEmptyListText()
				{
					ds.w.Write("кого-либо");
				}
			
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public ByOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					description="сообщение получено от сотрудника";
					is4Sql=false;

					flags=FOptFlags.MatchAnyItem;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
					itemFlagsDefault=FOptItemFlags.Equals;
					itemFlagsMask=FOptItemFlags.None;
				}
			}

			public class DateOption:FOptDateTime
			{
				string id_xml = "Message.Incoming.Date";
				
				protected override void RenderSqlLValue()
				{
					ds.w.Write("TI.Отправлено");
				}

				public override void RenderShortText()
				{
					ds.w.Write("дата получения сообщения ");
					base.RenderShortText();
				}
				protected override void RenderItemText()
				{
					ds.w.Write("дата получения сообщения ");
					base.RenderItemText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("дата получения сообщения: ");
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}
				public DateOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					is4Sql=false;
					description="дата получения сообщения";
				}
			}
			
			public class ReadOption:FOpt
			{
				string id_xml =  "Message.Incoming.Read";
			
				public override void RenderSqlWhereClause()
				{
					ds.w.Write("TI.Прочитано IS");
					if(Inverse) ds.w.Write(" NOT");
					ds.w.Write(" NULL");
				}

				
				public override void RenderShortText()
				{
					ds.w.Write(description);
					base.RenderShortText();
				}
				protected override void RenderItemText()
				{
					ds.w.Write(description);
					base.RenderItemText();
				}
				public override void RenderHtml()
				{
					ds.w.Write(description);
					base.RenderHtml();
				}
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public ReadOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					is4Sql=false;
					description = "полученное сообщение прочитано";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}
			public class UnreadOption:FOpt
			{
				string id_xml =  "Message.Incoming.Unread";
				
				public override void RenderSqlWhereClause()
				{
					ds.w.Write("TI.Прочитано IS");
					if(!Inverse) ds.w.Write(" NOT");
					ds.w.Write(" NULL");
				}

				
				public override void RenderShortText()
				{
					ds.w.Write(description);
					base.RenderShortText();
				}
				protected override void RenderItemText()
				{
					ds.w.Write(description);
					base.RenderItemText();
				}
				public override void RenderHtml()
				{
					ds.w.Write(description);
					base.RenderHtml();
				}
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public UnreadOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					is4Sql=false;
					description="полученное сообщение не прочитано";

					flags=FOptFlags.None;
					flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
					itemFlagsDefault=FOptItemFlags.None;
					itemFlagsMask=FOptItemFlags.None;
				}
			}
			
			
			#endregion

			bool renderText=false;
			bool renderBy=false;
			bool renderDate=false;
			bool renderRead=false;
			bool renderUnread=false;

			TextOption text;
			ByOption by;
			DateOption date;
			ReadOption read;
			UnreadOption unread;

			#region ACCESSORS
			public TextOption Text
			{
				get{return text;}
			}
			public ByOption By
			{	
				get{return by;}
			}
			public DateOption Date
			{
				get{return date;}
			}
			public ReadOption Read
			{
				get{return read;}
			}
			public UnreadOption Unread
			{
				get{return unread;}
			}
			#endregion

			public override bool RenderSqlPrepClause()
			{
				renderText= text.RenderSqlPrepClause();
				renderBy=by.RenderSqlPrepClause();
				renderDate=date.RenderSqlPrepClause();
				renderRead=read.RenderSqlPrepClause();
				renderUnread=unread.RenderSqlPrepClause();
				return renderText||renderBy||renderDate||renderRead||renderUnread;
			}


			public override void RenderSqlWhereClause()
			{
				if(Inverse) ds.w.Write("NOT ");
				ds.w.Write("EXISTS (SELECT * FROM vwСообщенияВходящие TI WHERE TI.КодДокумента=T0.КодДокумента");

				if(renderText)
				{
					ds.w.Write(" AND (");
					text.RenderSqlWhereClause();
					ds.w.Write(")");
				}
				if(renderBy)
				{
					ds.w.Write(" AND (");
					by.RenderSqlWhereClause();
					ds.w.Write(")");
				}
				if(renderDate)
				{
					ds.w.Write(" AND (");
					date.RenderSqlWhereClause();
					ds.w.Write(")");
				}
				if(renderRead)
				{
					ds.w.Write(" AND (");
					read.RenderSqlWhereClause();
					ds.w.Write(")");
				}
				if(renderUnread)
				{
					ds.w.Write(" AND (");
					unread.RenderSqlWhereClause();
					ds.w.Write(")");
				}

				ds.w.Write(")");
			}



			public override void RenderHelpComment()
			{
				base.RenderHelpComment ();
				ds.w.Write("группирует опции поиска относящиеся к входящим сообщениям по документу, позволяет их инвертировать");
			}


			public MsgInOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				text= new TextOption(filter,id+".text");
				by=new ByOption(filter,id+".by");
				date=new DateOption(filter,id+".date");
				read=new ReadOption(filter,id+".read");
				unread=new UnreadOption(filter,id+".unread");
				is4User=false;

				flags=FOptFlags.None;
				flagsMask=FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.None;
				itemFlagsMask=FOptItemFlags.None;
			}
		}


		public class MsgOutOption:FOpt
		{
			#region КлассыОпций
			public class TextOption:FOptText
			{
				string id_xml =  "Message.Outgoing.Text";
				
				public override void RenderShortText()
				{
					ds.w.Write("ообщение ");
					base.RenderShortText();
				}
				protected override void RenderItemText()
				{
					ds.w.Write("текст отправленного сообщения ");
					base.RenderItemText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("текст отправленного сообщения: ");
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}

				public TextOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					is4Sql=false;
					description="текст отправленного сообщения";
				}
			}
			public class ByOption:FOptEmployee
			{
				string id_xml = "Message.Outgoing.By";
				

				public override bool RenderSqlPrepClause()
				{
					return Enabled;
				}
		
				public override void RenderSqlWhereClause()
				{
					ds.w.Write("TI.КодСотрудникаПолучателя");
					if(Inverse) ds.w.Write(" NOT");
					ds.w.Write(" IN (");
					RenderCSVList();
					ds.w.Write(")");
				}

				public override void RenderShortText()
				{
					ds.w.Write("соообщение отправлено ");
					base.RenderShortText();
				}
				protected override void RenderItemText()
				{
					ds.w.Write("соообщение отправлено ");
					base.RenderItemText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("соообщение отправлено: ");
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}
				protected override void RenderHtmlEmptyListText()
				{
					ds.w.Write("кому-либо");
				}

				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}
				public ByOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					is4Sql=false;
					description="cообщение отправлено сотруднику";
				}
			}
			public class DateOption:FOptDateTime
			{
				string id_xml = "Message.Outgoing.Date";
				
				protected override void RenderSqlLValue()
				{
					ds.w.Write("TI.Отправлено");
				}

				public override void RenderShortText()
				{
					ds.w.Write("дата отправления сообщения ");
					base.RenderShortText();
				}
				protected override void RenderItemText()
				{
					ds.w.Write("дата отправления сообщения ");
					base.RenderItemText();
				}
				public override void RenderHtml()
				{
					ds.w.Write("дата отправления сообщения: ");
					base.RenderHtml();
				}
				protected override void RenderHtmlLinkHref()
				{
					ds.w.Write(id_xml);
				}
				
				
				
				
				public override void GetIDs(string[] ids, ref int i)
				{
					base.GetIDs (ids, ref i);
					ids[i++]=id_xml;
				}
				public DateOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
				{
					is4Sql=false;
					description="дата отправления сообщения";
				}
			}
			
			#endregion

			bool renderText=false;
			bool renderBy=false;
			bool renderDate=false;

			TextOption text;
			ByOption by;
			DateOption date;

			#region ACCESSORS
			public TextOption Text
			{
				get{return text;}
			}
			public ByOption By
			{	
				get{return by;}
			}
			public DateOption Date
			{
				get{return date;}
			}
			#endregion


			public override bool RenderSqlPrepClause()
			{
				renderText= text.RenderSqlPrepClause();
				renderBy=by.RenderSqlPrepClause();
				renderDate=date.RenderSqlPrepClause();
			
				return renderText||renderBy||renderDate;
			}
			public override void RenderSqlWhereClause()
			{
				
				if(Inverse) ds.w.Write("NOT ");
				ds.w.Write("EXISTS (SELECT * FROM vwСообщенияИсходящие TI WHERE TI.КодДокумента=T0.КодДокумента");

				if(renderText)
				{
					ds.w.Write(" AND (");
					text.RenderSqlWhereClause();
					ds.w.Write(")");
				}
				if(renderBy)
				{
					ds.w.Write(" AND (");
					by.RenderSqlWhereClause();
					ds.w.Write(")");
				}
				if(renderDate)
				{
					ds.w.Write(" AND (");
					date.RenderSqlWhereClause();
					ds.w.Write(")");
				}
								
				
				ds.w.Write(")");
			}


			public override void RenderHelpComment()
			{
				base.RenderHelpComment ();
				ds.w.Write("группирует опции поиска относящиеся к исходящим сообщениям по документу, позволяет их инвертировать");
			}

			
			public MsgOutOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				text= new TextOption(filter,id+"Text");
				by=new ByOption(filter,id+"By");
				date=new DateOption(filter,id+"Date");
				is4User=false;

				

				flags=FOptFlags.None;
				flagsMask=FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.None;
				itemFlagsMask=FOptItemFlags.None;
			}
		}


		/// <summary>
		/// Описание условия на станцию грузополучателя
		/// </summary>
		public class GOWeselOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public override void RenderSqlWhereClause()
			{
				if( items.Count > 0 )
					ds.w.Write( "EXISTS (SELECT * FROM vwОтправкаВагоновУчастки OV WHERE T0.НомерДокумента = OV.НомерДокумента AND OV.КодТУзлаОтправления IN({0}))", RenderCSVList_() );
			}


			public GOWeselOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Станция грузоотправителя";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}
        
		/// <summary>
		/// Описание условия на станцию грузополучателя
		/// </summary>
		public class GPWeselOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public override void RenderSqlWhereClause()
			{
				if( Inverse ) ds.w.Write( " NOT " );

				if( items.Count > 0 )
					ds.w.Write( "EXISTS (SELECT * FROM vwОтправкаВагоновУчастки OV WHERE T0.НомерДокумента = OV.НомерДокумента AND OV.КодТУзлаНазначения IN({0}))", RenderCSVList_() );
			}


			public GPWeselOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Станция грузополучателя";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		#endregion

		protected DsoDoc.IDsOption			ids;
		protected DsoDoc.SearchTextOption	searchText;
		protected DsoDoc.PersonOption		person;
		protected DsoDoc.TypeOption			type;
		protected DsoDoc.NumberOption		number;
		protected DsoDoc.DateOption			date;
		protected DsoDoc.DescriptionOption	description;
		protected DsoDoc.LinkedDocOption	linkedDoc;
		protected DsoDoc.AtWorkOption		atWork;
		protected DsoDoc.SzNotInZvkOption	szNotInZvk;
		protected DsoDoc.ChangedByOption	changedBy;


		/// <summary>
		/// проверяет exist vwДокументыДанные
		/// </summary>
		protected DsoDoc.EFormOption		eform;
		/// <summary>
		/// проверяет exist vwИзображенияДокументов
		/// </summary>
		protected DsoDoc.ImageOption		image;
		/// <summary>
		/// проверяет exist ПодписиДокументов
		/// </summary>
		protected DsoDoc.SignOption			sign;
		/// <summary>
		/// проверяет exist vwСообщенияВходящие 
		/// </summary>
		protected DsoDoc.MsgInOption		msgIn;
		/// <summary>
		/// проверяет exist vwСообщенияИсходящие
		/// </summary>
		protected DsoDoc.MsgOutOption		msgOut;

		/// <summary>
		/// Условие на станцию грузоотправителя
		/// </summary>
		protected DsoDoc.GOWeselOption		goWesel;
		/// <summary>
		/// Условие на станцию грузополучателя
		/// </summary>
		protected DsoDoc.GPWeselOption		gpWesel;

		//ResourceOtgOption		rsopt;
		public bool includeDocumentNull = false;
		public bool showSummInDropDownList = false;

		FOpt[][] groups;
		string[] groupNames;
		
		#region ACCESSORS

		public DsoDoc.IDsOption			IDs			{get{return ids;}}
		public DsoDoc.SearchTextOption	SearchText	{get{return searchText;}}
		public DsoDoc.PersonOption		Person		{get{return person;}}
		public DsoDoc.TypeOption		Type		{get{return type;}}
		public DsoDoc.NumberOption		Number		{get{return number;}}
		public DsoDoc.DateOption		Date		{get{return date;}}
		public DsoDoc.DescriptionOption	Description	{get{return description;}}
		public DsoDoc.LinkedDocOption	LinkedDoc	{get{return linkedDoc;}}
		public DsoDoc.AtWorkOption		AtWork		{get{return atWork;}}
		public DsoDoc.SzNotInZvkOption	SzNotInZvk	{get{return szNotInZvk;}}
		public DsoDoc.ChangedByOption	ChangedBy	{get{return changedBy;}}

		public DsoDoc.EFormOption		EForm		{get{return eform;}}
		public DsoDoc.ImageOption		Image		{get{return image;}}
		public DsoDoc.SignOption		Sign		{get{return sign;}}
		public DsoDoc.MsgInOption		MsgIn		{get{return msgIn;}}
		public DsoDoc.MsgOutOption		MsgOut		{get{return msgOut;}}
		//public DsoDoc.ResourceOtgOption	ResourceOtg	{get{return rsopt;}}

		/// <summary>
		/// Условие на пункт отправления
		/// </summary>
		public DsoDoc.GOWeselOption		GOWesel		{get{return goWesel;}}
		/// <summary>
		/// Условие на пункт назначения
		/// </summary>
		public DsoDoc.GPWeselOption		GPWesel		{get{return gpWesel;}}


		public FOpt[][] Groups
		{
			get{return groups;}
		}
		public string[] GroupNames
		{
			get{return groupNames;}
		}

		#endregion

		protected virtual void InitOption()
		{
			ids			= new IDsOption			(this,"ids");								//"код документа" Patterns.ValueOption
			searchText	= new SearchTextOption	(this,"search");							//"документ" Patterns.ValueOption
			person		= new PersonOption		(this,"person","Document.ЛицаКонтрагенты");	//"лица-контрагенты" Patterns.PersonListOption
			type		= new TypeOption		(this,"type","Document.ТипДокумента");		//"тип документа" Patterns.ListOption
			number		= new NumberOption		(this,"number");							//"номер документа" Patterns.TextOption
			date		= new DateOption		(this,"date");								//"дата документа"  Patterns.DateOption
			description	= new DescriptionOption	(this,"description");						//"описание" Patterns.TextListOption
			linkedDoc	= new LinkedDocOption	(this,"linkedDoc");							//"документ связан с другим документом" Patterns.ValueOption | Node
			atWork		= new AtWorkOption		(this,"atWork");							//"документ находится в работе"	 Option
			szNotInZvk	= new SzNotInZvkOption	(this,"SzNotInZvk");						//"служебки не вошедшие в заявки"	 Option
			changedBy	= new ChangedByOption	(this,"changedBy");							//"документ изменен сотрудником" Patterns.EmployeeListOption

			eform		= new EFormOption		(this,"eform");
			image		= new ImageOption		(this,"image");
			sign		= new SignOption		(this,"sign");
			msgIn		= new MsgInOption		(this,"msgIn");
			msgOut		= new MsgOutOption		(this,"msgOut");

			goWesel		= new GOWeselOption		(this,"goWesel");
			gpWesel		= new GPWeselOption		(this,"gpWesel");
			//rsopt		= new ResourceOtgOption (this,"rsopt");	
		}
		
		public DsoDoc():base(Env.Docs)
		{

			InitOption();

			#region разделение опций по группам
			groupNames = new string[]{
										"Документ",
										"Изображение",
										"Эл.Форма",
										"Сообщения"
									};

			groups=new FOpt[][]{
									new FOpt[]{
												ids,
												searchText,
												person,
												type,
												number,
												date,
												description,
												linkedDoc,
												atWork,
												szNotInZvk,
												changedBy
											},

									new FOpt[]{
												image.Scaned,
												image.Archive,
												image.Exists,
												image.NotExists
											},

									new FOpt[]{
												eform.Exists,
												eform.NotExists,
												sign.Finished,
												sign.NotFinished,
												sign.SignedBy,
												sign.SignedByMe,
												sign.NotSignedBy,
												sign.NotSignedByMe,
												eform.ChangedBy,
												eform.ChangedByMe
											},

									new FOpt[]{
												msgIn.By,
												msgIn.Date,
												msgIn.Text,
												msgIn.Read,
												msgIn.Unread,

												msgOut.By,
												msgOut.Date,
												msgOut.Text
											}
								};
			#endregion

			NormalizeOrder();
			PopulateOptsIDs();

			//	выполнен=new SomeOption("Выполнен","документ выполнен");
		}


		protected override void LoadFromXmlElement(XmlElement el)
		{
			if(el.Name.Equals("Options")) LoadFromXmlElementOld(el);
			else base.LoadFromXmlElement(el);
		}


		void LoadFromXmlElementOld(XmlElement el)
		{
			int order=0;

			FOpt option;
			XmlNodeList list = el.SelectNodes("Option");
			foreach(XmlElement elOp in list)
			{
				option = (FOpt)optsIDs[elOp.GetAttribute("name").ToLower()];
				if(option is IOldOption) ((IOldOption)option).LoadFromXmlElementOld(el); //загружаем данные
				option.Order=order++;	//упорядочиваем в порядке загрузки
				
				option.Enabled=true;	//не Enabled не хранятся
				option.Fixed=elOp.GetAttribute("fixed").ToLower().Equals("true");

			}
			NormalizeOrder();
		}


		protected override void RenderSqlSelectClause()
		{
		    if (searchText.Text.Length > 0)
		    {
		        if (!string.IsNullOrEmpty(searchText.ParamSearchText))
		        {
                    w.WriteLine("DECLARE @searchText nvarchar(100)");
                    w.WriteLine("SET @searchText = Инвентаризация.dbo.fn_ReplaceKeySymbols(Инвентаризация.dbo.fn_SplitWords(Инвентаризация.dbo.fn_ReplaceRusLat('{0}')))", searchText.ParamSearchText.Replace("'", "''"));
                    w.WriteLine("SET @searchText = RTRIM(LTRIM(@searchText))");
                    w.WriteLine("WHILE CHARINDEX('  ',@searchText) > 0 SET @searchText = REPLACE(@searchText,'  ',' ')");
                    w.WriteLine("SET @searchText = '%' + REPLACE(@searchText,' ','% ') + '%'");
		        }

		        if (!string.IsNullOrEmpty(searchText.ParamNumber))
		        {
                    w.WriteLine("");
                    w.WriteLine("DECLARE @Number nvarchar(100), @NumberReverse nvarchar(100)");
                    w.WriteLine("SET @Number = Инвентаризация.dbo.fn_ReplaceRusLat('{0}')", searchText.ParamNumber.Replace("'", "''"));
                    w.WriteLine("SET @Number = RTRIM(LTRIM(@Number))");
                    w.WriteLine("WHILE CHARINDEX('  ',@Number) > 0 SET @Number = REPLACE(@Number,'  ',' ')");
                    w.WriteLine("SET @NumberReverse = REPLACE(REVERSE(@Number),' ','%') + '%'");
                    w.WriteLine("SET @Number = REPLACE(@Number,' ','%') + '%'");
		        }

		        w.WriteLine("");
		    }
		    w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.Write(" * FROM {0} ", showSummInDropDownList?"(SELECT Д.*, ДД.money1, ДД.КодРесурса1, ДД.КодРесурса2 FROM Документы.dbo.vwДокументы Д (nolock) INNER JOIN Документы.dbo.vwДокументыДанные ДД (nolock) ON Д.КодДокумента=ДД.КодДокумента) T0 ":"Документы.dbo.vwДокументы T0 (nolock)");
		}


		public override string GetID(DataRow row)
		{
			return row["КодДокумента"].ToString();
		}


		public override string GetName(DataRow row)
		{
			string _ret = "";
			if (GetID(row).Equals("-1"))
				_ret = "<Документ неуказан>";
			else
			{
				Doc doc = new Doc(GetID(row));
				_ret = IsRusLocal ? doc.FullName : doc.FullNameEng;

                if (doc.Type.ChildOf(DocTypes.DocType._Dogovor) || doc.Type.ChildOf(DocTypes.DocType._Prilozhenie))
                {
                    _ret = _ret + doc.ValidDate;
                }
			}

			return _ret;
		}
		public bool IsRusLocal
		{
			get
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				if( p._CurrentEmployee.Length == 0 || p.CurrentEmployee.Unavailable ) return false;
				return p.CurrentEmployee._Language.Equals( "ru" );
			}
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			//Env.Docs.Find(GetSqlCommand().CommandText + " OPTION (MAXDOP 1)",dt);
            Env.Docs.Find(GetSqlCommand().CommandText, dt);
			return dt;
		}


		protected void RenderForm(TextWriter w)
		{
			w.Write("<span id=\"{0}\">","dsoDoc");
			RenderFormContent(w);
			w.Write("</span>");
		}

		protected void RenderFormContent(TextWriter w)
		{
		}
	}
}
