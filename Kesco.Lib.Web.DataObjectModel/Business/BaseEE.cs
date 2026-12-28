using System;
using System.Xml;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business
{
	public abstract class BaseEE : Base
	{
		private Corporate.Employee editor;
		private DateTime edited;

		#region Accessors

		/// <summary>
		/// Изменил
		/// </summary>
		public Corporate.Employee Editor
		{
			get
			{
				LoadIfDelayed();
				return editor;
			}
			set { editor = value; }
		}

		/// <summary>
		/// Изменено
		/// </summary>
		public DateTime Edited
		{
			get
			{
				LoadIfDelayed();
				return edited;
			}
			set { edited = value; }
		}

		#endregion

		#region TEXT REPRESENTETION

		public string EditorID
		{
			get { return Editor != null ? Editor.ID.ToString() : ""; }
		}

		public string EditorName
		{
			get { return Editor != null ? Editor.FIO : ""; }
		}

		public string EditedText
		{
			get { return Edited == DateTime.MinValue ? "" : Edited.ToString(); }
		}

		#endregion

		#region Fields

		/// <summary>
		/// название поля "Изменил" (уже проинициализированно)
		/// </summary>
		protected virtual string Editor_Field
		{
			get { return "Изменил"; }
		}

		/// <summary>
		/// название поля "Изменено" (уже проинициализированно)
		/// </summary>
		protected virtual string Edited_Field
		{
			get { return "Изменено"; }
		}

		#endregion

		#region Constructors

		public BaseEE() : base()
		{
		}


		public BaseEE( int id ) : base( id )
		{
		}

		#endregion

		#region XML

		public override void LoadFromXmlElement( XmlElement el )
		{
			base.LoadFromXmlElement( el );

			string atr;

			atr = el.GetAttribute( "EditorID" );
			this.editor = atr.Length > 0 ? new Corporate.Employee( int.Parse( atr ) ) : null;

			atr = el.GetAttribute( "Edited" );
			this.edited = atr.Length > 0 ? DateTime.Parse( atr ) : DateTime.MinValue;

		}


		public override void SaveToXmlElement( XmlElement el )
		{
			base.SaveToXmlElement( el );

			if( SetAttribute( el, "EditorID", EditorID ) ) el.SetAttribute( "EditorName", EditorName );
			else SetAttributeFromCache( el, "EditorName" );

			el.SetAttribute( "Edited", EditedText );
		}

		#endregion

		#region DataBase

		protected override void Fill( DataRow row )
		{
			base.Fill( row );
			editor = row.IsNull( Editor_Field ) ? null : new Corporate.Employee( (int) row[ Editor_Field ] );
			edited = row.IsNull( Edited_Field ) ? DateTime.MinValue : (DateTime) row[ Edited_Field ];
		}

		#endregion
	}
}