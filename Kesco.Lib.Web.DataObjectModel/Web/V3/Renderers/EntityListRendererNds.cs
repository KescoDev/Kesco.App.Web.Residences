using System;
using System.IO;
using System.Collections.Specialized;
using System.Text;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class EntityListRendererNds:Renderer
	{
		EntityRenderer entityRenderer;
		string listID;	//имя обработчика команды удаление элемента списка
		bool readOnly;
		DateTime szPaymentDate;

		public DateTime SzPaymentDate
		{
			set { szPaymentDate = value; }
			get { return szPaymentDate; }
		}

        DateTime szChangeDate;

        public DateTime SzChangeDate
        {
            set { szChangeDate = value; }
            get { return szChangeDate; }
        }

        protected string ListID
		{
			get{return listID;}
		}
		protected EntityRenderer EntityRenderer
		{
			get{return entityRenderer;}
		}

		public override void Render(TextWriter w, string _value)
		{
			StringCollection col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_value);
		    StringCollection colBase;
		    V2.Docs.Doc docBase = null;
		    V2.Docs.Doc.Sign[] signBase = null;
		    StringWriter baseW = new StringWriter();
		    StringBuilder sbBase = null;
			if(col.Count==0) return;


			w.Write("<table class=\"BorderNone\" style=\"BORDER: NONE;\" cellspacing=\"0\" cellpadding=\"0\">");
		
			foreach(string _entity in col)
			{
				w.Write("<tr>");

				if(!Page.IsPrintVersion&&listID!=null&&!readOnly)
				{
					w.Write("<td>");

					w.Write(string.Format("<img src=\"/styles/removefromList.gif\" style=\"cursor:hand;\" alt={0}", Page.rc4Page.GetString("ttRemoveFromList")));
					w.Write(" onclick=\"doSrvCmd('RemoveListItem','{0}','{1}')\"",listID,_entity);
					w.Write("/>");

					w.Write("</td>");
				}

				w.Write("<td");
				if(readOnly) w.Write(" style=\"color:gray;\"");
				w.Write(">");

				entityRenderer.Render(w,_entity);

				V2.Docs.Doc checkDoc = new V2.Docs.Doc(_entity);
				if (checkDoc.Date > szPaymentDate)
					w.Write(string.Format("<div><span style='FONT-SIZE: 9px! important; COLOR: red'>- {0}</span></div>", Page.rc4Page.GetString("wrnDocumentDateExceedsPaymentDate")));
                if (szChangeDate!=DateTime.MinValue && szChangeDate < (checkDoc._Edited.Length > 0? ConvertExtention.Convert.Str2DateTime(checkDoc._Edited): DateTime.MinValue))
                    w.Write(string.Format("<div><span style='FONT-SIZE: 9px! important; COLOR: red'>- {0}</span></div>", "документ основания изменялся после создания служебной записки. Перепроверьте данные служебной записки и пересохраните ее."));
                w.Write("</td>");

                //if (checkDoc._Type.Equals(DocTypes.DocType._Schet) || checkDoc._Type.Equals(DocTypes.DocType._SchetPredoplata)
                //    || checkDoc._Type.Equals(DocTypes.DocType._DogovorPrilozhenie) ||
                //    checkDoc._Type.Equals(DocTypes.DocType._Prilozhenie))
                //{
                //    w.Write("<td style='padding-left:10px;'>");
                //    colBase = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(checkDoc._BaseDocsAll);
                //    baseW = new StringWriter();
                //    if (colBase.Count > 0)
                //    {
                //        for (int i = 0; i < colBase.Count; i++)
                //        {
                //            docBase = new V2.Docs.Doc(colBase[i]);
                //            if (!docBase.DataUnavailable && docBase._Type.Equals(DocTypes.DocType._MTRClaim))
                //            {
                //                signBase = docBase.Signs;
                //                sbBase = new StringBuilder();
			                    
                //                for (int j = 0; j < signBase.Length; j++)
                //                {
                //                    sbBase.Append((char)13 + signBase[j].Employee._Name + " " + signBase[j].Date.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss"));
                //                }

                                
                //                baseW.Write("<div {0}>", sbBase.Length > 0?"title='Документ подписан:" + sbBase.ToString() + "'":"");
                //                entityRenderer.Render(baseW, colBase[i]);
                //                baseW.Write("</div>");
                //                if (sbBase.Length == 0)
                //                    baseW.Write(string.Format("<div><span style='FONT-SIZE: 9px! important; COLOR: red'>- {0}</span></div>", Page.rc4Page.GetString("ntf_DocIsNotSigned")));
                      
                //            }

                //        }
                //    }

                //    if (baseW.ToString().Length == 0)
                //        w.Write("&nbsp;");
                //    else
                //        w.Write(baseW);
			       

                //    w.Write("</td>");
                //}
                //else
                //{
                //    w.Write("<td>nbsp;</td>");
                //}
			    w.Write("</tr>");
			}

			w.Write("</table>");
		}


		public EntityListRendererNds(EntityRenderer entityRenderer, string listID, bool readOnly)
		{
			this.entityRenderer=entityRenderer;
			this.listID=listID;
			this.readOnly=readOnly;
			szPaymentDate = DateTime.Today;
		}
	}
}
