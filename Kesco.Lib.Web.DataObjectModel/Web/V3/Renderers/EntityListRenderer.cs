using System.IO;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class EntityListRenderer:Renderer
	{
		EntityRenderer entityRenderer;
		string listID;	//имя обработчика команды удаление элемента списка
		bool readOnly;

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
			if(col.Count==0) return;


			w.Write("<table class=\"BorderNone\" style=\"BORDER: NONE;\" cellspacing=\"0\" cellpadding=\"0\">");
		
			foreach(string _entity in col)
			{
				w.Write("<tr>");


				if(!Page.IsPrintVersion&&listID!=null&&!readOnly)
				{
					w.Write("<td>");
						
					w.Write("<img src=\"/styles/removefromList.gif\" style=\"cursor:hand;\" alt=\"убрать из списка\"");
					w.Write(" onclick=\"doSrvCmd('RemoveListItem','{0}','{1}')\"",listID,_entity);
					w.Write("/>");

					w.Write("</td>");
				}
				
				
				w.Write("<td");
				if(readOnly) w.Write(" style=\"color:gray;\"");
				w.Write(">");

				entityRenderer.Render(w,_entity);

				w.Write("</td>");

				w.Write("</tr>");
			}
			
			w.Write("</table>");
		}


		public EntityListRenderer(EntityRenderer entityRenderer, string listID, bool readOnly)
		{
			this.entityRenderer=entityRenderer;
			this.listID=listID;
			this.readOnly=readOnly;
		}
	}
}
