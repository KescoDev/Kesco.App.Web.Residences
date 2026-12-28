using System;
using System.IO;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class PersonRenderer : EntityRenderer
	{
		/// <summary>
		/// Дата, к которой относится периодичное свойство - контекст вывода названия.
		/// Для лиц по-умолчанию это текущая дата, а в конкретном случае - передаваемая дата документа (если речь об ЭФ).
		/// </summary>
		private DateTime dt;

		public override void RenderContent( TextWriter w, string _entity )
		{
			Business.V2.Person p = new Business.V2.Person( _entity );

			if( p.Unavailable ) w.Write( "#" + _entity );
			else
			{
				if( p._Type.Equals( ( (int) Business.V2.Persons.PersonTypes.NP ).ToString() ) )
				{
					Business.V2.Person.Card crd = p.GetCard( dt );
					if( crd != null && crd._Form.Equals( PersonOrgPrForma._IChP ) && !crd.Form.Unavailable )
					{
						HttpUtility.HtmlEncode( crd.Form._Name, w );
						w.Write( " " );
					}
				}
				HttpUtility.HtmlEncode( p._Name, w );
			}
		}


		public override void RenderNtf( TextWriter w, string _entity )
		{
			Business.V2.Person p = new Business.V2.Person( _entity );

			if( !p.Unavailable && (p.From > dt || p.To < dt ))
			{
				w.Write( "<span style=\"color:red;font-size:7pt;font-family:Verdana;font-weight:normal;\">" );
				w.Write( " - " + DocPage.DocPage_GetResxValue("msgNotExistsOnDocDate") );
				w.Write( "</span>" );
			}
		}


		public PersonRenderer()
		{
			url = Env.PersonsParameters[ "person_form" ];
			dt = DateTime.Today;
		}

		/// <summary>
		/// Конструктор с установкой даты для получения названия на эту дату
		/// </summary>
		/// <param name="date">дата, на которую выводится периодическая информация</param>
		public PersonRenderer( string date )
		{
			url = Env.PersonsParameters[ "person_form" ];
			dt = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( date, DateTime.Today );
		}
	}
}