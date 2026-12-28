using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Collections.Specialized;
using Kesco.Lib.Web.DocTypes;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	
	public class DocByDoc
	{
	
		/// <summary>
		/// «аполнение передонного объекта типа документ значени€ми из другого документа
		/// </summary>
		/// <param name="childDoc">объект документа, который необходимо заполнить</param>
		/// <param name="parentDocId">код документа, данными из которого необходио заполнить</param>
		public static void FillDocumentByDocument(object container, object childDoc, string parentDocId)
		{			

			Doc d = new Doc(parentDocId);

			if (d.Unavailable)
				throw new Exception("Ќе удалось создать объект документа основани€!");

			DataTable dtLT = DocTypeModule.DSFill.Tables["LinkTypes"];
			DataTable dtRL = DocTypeModule.DSFill.Tables["Rules"];

			DataView dvLT = new DataView(dtLT);
			DataView dvRL = new DataView(dtRL);

			string typeIdChild = "";
			string typeIdParent = d._Type;		
			

			Type typeContainer;
			Type typeChild;
			Type typeParent;
			
			PropertyInfo propertyChild;
			PropertyInfo propertyParent;

		
			MethodInfo methodContainer;



			object parentDoc;

			string value = "";
			
			#region ќпределение типа документа вытекающего и создание объекта документа основани€
			
			typeContainer = container.GetType();

			typeChild = childDoc.GetType();	
			propertyChild = typeChild.GetProperty("_Type"); 
			typeIdChild = propertyChild.GetValue(childDoc, null).ToString();

			
			dvLT.RowFilter = "typeIdChild = " +  typeIdChild + " AND typeIdParent = " + typeIdParent;

			if (dvLT.Count != 1)
			{
				string _parentTypes = GetParentTypes(typeIdParent);
				dvLT.RowFilter = "typeIdChild = " +  typeIdChild + " AND typeIdParent IN(" + _parentTypes + ") AND allChilds=1";
				if (dvLT.Count != 1)
					throw new Exception("ќшибка в описании метаданных дл€ заполнени€ документа!");
			
			}
				
			typeParent = System.Type.GetType(dvLT[0]["namespaceClassParent"].ToString());
			parentDoc = Activator.CreateInstance(typeParent, new object[]{parentDocId}); 

			#endregion

			StringCollection colDocs = new StringCollection();			
			string[] values;


			dvRL.RowFilter = "idLink = " +  dvLT[0]["idLink"];
			dvRL.Sort = "fillOrder";


			for(int i=0; i < dvRL.Count; i++)
			{	
				if (dvRL[i]["typeMemberParent"].Equals("Method"))
				{
					methodContainer =  typeContainer.GetMethod(dvRL[i]["fieldNameParent"].ToString());
					value = methodContainer.Invoke(container, null).ToString(); 
				}
				else
				{
					propertyParent = typeParent.GetProperty(dvRL[i]["fieldNameParent"].ToString());
					value = propertyParent.GetValue(parentDoc, null).ToString();
				}
				   
				if (value.Length == 0) continue;

				propertyChild = typeChild.GetProperty(dvRL[i]["fieldNameChild"].ToString());

				if (dvRL[i]["typeFieldChild"].Equals("Document"))
				{
					values  = value.Split(',');
					colDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(propertyChild.GetValue(childDoc, null).ToString());
					for(int j = 0; j< values.Length; j++)
					{
						d = new Doc(values[j]);
						if (d.Unavailable || !CheckValidTypeLink(typeIdChild, d._Type, dvRL[i]["idFieldChild"].ToString()))
							continue;	
						
						if (!colDocs.Contains(d._ID))
							colDocs.Add(d._ID); 						
					}

					value = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colDocs);
				}
						
				if (value.Length > 0)
					propertyChild.SetValue(childDoc, value, null);	

				
				if (!dvRL[i]["callbackMethodContainer"].Equals(""))
				{	
					if (dvRL[i]["accessCallbackMethodContainer"].Equals("Public"))						
						methodContainer = typeContainer.GetMethod(dvRL[i]["callbackMethodContainer"].ToString()); 
					else
						methodContainer = typeContainer.GetMethod(dvRL[i]["callbackMethodContainer"].ToString(), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); 

					if (methodContainer != null)
						methodContainer.Invoke(container, null);
				}			
				
			}
	
		}


		static string GetParentTypes(string id)
		{
			string ret = "";

			SqlDataAdapter da = new SqlDataAdapter(@"
DECLARE @“ипы varchar(100)
SET @“ипы = ''

SELECT @“ипы = CASE WHEN @“ипы='' THEN '' ELSE @“ипы + ',' END +  CONVERT(varchar,Parent. од“ипаƒокумента)
FROM “ипыƒокументов Child
	INNER JOIN “ипыƒокументов Parent ON Child.L > Parent.L AND Child.R < Parent.R 
WHERE Child. од“ипаƒокумента=@id AND Parent.“ипƒокумента IS NOT NULL

SELECT @“ипы “ипы", Kesco.Lib.Web.Config.Settings.DS_document);

			da.SelectCommand.Parameters.Add("@id", id);
			DataTable dt = new DataTable();


			try
			{
				da.Fill(dt);
				ret=dt.Rows[0][0].ToString();
			}
			catch(Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException("ќшибка родителей указанного типа документа!", ex, da.SelectCommand);
			}

            return ret;		
		}

		static bool CheckValidTypeLink(string typeIdChild, string typeIdParent, string fieldId)
		{
			bool ret= false;
		
			SqlDataAdapter da = new SqlDataAdapter(
				@"
SELECT * FROM —в€зи“иповƒокументов 
WHERE  од“ипаƒокумента¬ытекающего = @typeIdChild
		AND	((–ежимѕоискаќсновани€ = 0 AND  од“ипаƒокументаќсновани€ = @typeIdParent)
			OR (–ежимѕоискаќсновани€ = 1 AND EXISTS(SELECT 1 FROM “ипыƒокументов Parent --подчиненные  од“ипаƒокументаќсновани€
																	INNER JOIN “ипыƒокументов Child ON Parent.L <= Child.L AND Parent.R >= Child.R
													WHERE Parent. од“ипаƒокумента =  од“ипаƒокументаќсновани€ AND Child. од“ипаƒокумента = @typeIdParent ))
			OR (–ежимѕоискаќсновани€ = 3 AND EXISTS(SELECT 1 FROM “ипыƒокументов Parent --подчиненные  од“ипаƒокументаќсновани€
																	INNER JOIN “ипыƒокументов Child ON Parent.L <= Child.L AND Parent.R >= Child.R
													WHERE Parent. од“ипаƒокумента =  од“ипаƒокументаќсновани€ AND Child. од“ипаƒокумента = @typeIdParent
													UNION 
													SELECT 1 FROM “ипыƒокументов Child --синонимы  од“ипаƒокументаќсновани€
													WHERE Parent IN (SELECT Parent FROM “ипыƒокументов WHERE  од“ипаƒокумента= од“ипаƒокументаќсновани€)
														AND Child. од“ипаƒокумента = @typeIdParent)))

		AND  одѕол€ƒокумента = @fieldId", Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.Add("@typeIdChild",typeIdChild);
			da.SelectCommand.Parameters.Add("@typeIdParent",typeIdParent);
			da.SelectCommand.Parameters.Add("@fieldId", fieldId);
			DataTable dt  = new DataTable();

			try
			{
				da.Fill(dt);

				if (dt.Rows.Count == 1) ret=true;
			}
			catch(Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException("ќшибка при проверке провильности св€зи типов документов", ex, da.SelectCommand);
			}
            
			return ret;
		}

	}
}

