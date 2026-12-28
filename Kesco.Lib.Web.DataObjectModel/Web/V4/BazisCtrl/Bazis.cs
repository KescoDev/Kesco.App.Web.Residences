using System;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Web;
using System.Web.UI;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select;
using BazisPostavki = Kesco.Lib.Web.DataObjectModel.Web.V3.BazisPostavki;
using Page = Kesco.Lib.Web.DataObjectModel.Web.V3.Page;
using String = System.String;
using Unit = System.Web.UI.WebControls.Unit;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	public class Bazis : Control, ICliendCommandProcessor
	{
		private const string idTag = "[CID]";
		private const string ctrlBazisSelTag = "[C_BASIS_SEL]";
		private const string ctrlWeselSelTag = "[C_WESEL_SEL]";
		private const string ctrlBasisNameTag = "[C_BASIS_NAME]";

		#region Private Members

		protected int listenerPos;
		protected V3.Page page = null;

		private V3.BazisPostavki bazisSelCtrl;
		private V3.Select weselSelCtrl;
		private TRWesel dsoWesel;
		private V3.String basisNameCtrl;

        private ResourceManager resx = new ResourceManager("Kesco.Lib.Web.DataObjectModel.Web.V4.BazisCtrl.Resources.ResContainer", Assembly.GetExecutingAssembly());

		private string lang;
		#endregion

		#region Public

		new public V3.Page Page
		{
			get
			{
				if( page == null ) page = (V3.Page) HttpContext.Current.Handler;
				return page;
			}
		}


		public V3.BazisPostavki BazisPostavki
		{
			get { return bazisSelCtrl; }
		}


		public V3.Select Wesel
		{
			get { return weselSelCtrl; }
		}

		public V3.String BasisName
		{
			get { return basisNameCtrl; }
		}


		/// <summary>
		/// «адание значени€ одновременно дл€ всех контролов, вход€щих в базис.
		/// ѕолучение значени€: true, если хоть один ReadOnly, false - если ни одного.
		/// </summary>
		public bool ReadOnly
		{
			get { return bazisSelCtrl.ReadOnly || weselSelCtrl.ReadOnly || basisNameCtrl.ReadOnly; }
			set { bazisSelCtrl.ReadOnly = weselSelCtrl.ReadOnly = basisNameCtrl.ReadOnly = value; }
		}

		public string Lang
		{
			get
			{
				return (lang == null || lang.Length==0) ? Kesco.Lib.Web.Config.Settings.langRu : lang;
			}
			set
			{
				lang = value;
			}
		}
		#endregion

		#region Overrided Methods

		protected override void Render( HtmlTextWriter output )
		{
			Assembly currentAsm = Assembly.GetExecutingAssembly();
            StreamReader reader = new StreamReader(currentAsm.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.V4.BazisCtrl.Resources.BazisContent.htm"));
			System.String sourceContent = reader.ReadToEnd();

			sourceContent = sourceContent.Replace( idTag, ID );

			TextWriter currentPageTextWriter = new StringWriter();
			bazisSelCtrl.Render( currentPageTextWriter );
			sourceContent = sourceContent.Replace( ctrlBazisSelTag, currentPageTextWriter.ToString() );

			TextWriter rowsCountTextWriter = new StringWriter();
			weselSelCtrl.Render( rowsCountTextWriter );
			sourceContent = sourceContent.Replace( ctrlWeselSelTag, rowsCountTextWriter.ToString() );

			TextWriter basisNameTextWriter = new StringWriter();
			basisNameTextWriter.Write( "<table style=\"width:100%;\"><tr><td valign=\"top\" nowrap>" + resx.GetString( "lBasisName" ) + " : </td><td style=\"width:100%;\">" );
			basisNameCtrl.Render( basisNameTextWriter );
			basisNameTextWriter.Write( "</td></tr></table>" );
			sourceContent = sourceContent.Replace( ctrlBasisNameTag, basisNameTextWriter.ToString() );

			sourceContent = sourceContent.Replace( "\n", "" ).Replace( "\r", "" ).Replace( "\t", "" );
			output.Write( sourceContent );
		}


		protected override void OnInit( EventArgs e )
		{
			if( !Page.listeners.Contains( this ) ) Page.listeners.Add( this );
			listenerPos = Page.listeners.IndexOf( this );

			base.OnInit( e );

			bazisSelCtrl = new V3.BazisPostavki();
			bazisSelCtrl.Page = page;
			bazisSelCtrl.Width = new Unit( "100%" );

			bazisSelCtrl.ID = "basisSel" + ID;
			Page.v3Controls.Add( bazisSelCtrl.ID, bazisSelCtrl );

			weselSelCtrl = new V3.Select();
			weselSelCtrl.Page = page;
			weselSelCtrl.Width = new Unit( "100%" );
			weselSelCtrl.DataSource = dsoWesel = new TRWesel();
			weselSelCtrl.ID = "weselSel" + ID;
			Page.v3Controls.Add( weselSelCtrl.ID, weselSelCtrl );

			basisNameCtrl = new V3.String();
			basisNameCtrl.Page = page;
			basisNameCtrl.Width = new Unit( "100%" );
			basisNameCtrl.ID = "bazisName" + ID;
			Page.v3Controls.Add( basisNameCtrl.ID, basisNameCtrl );

			bazisSelCtrl.V3EV_Changed += new V3.ChangedEventHandler( OnBazisSelChanged );
			bazisSelCtrl.PreRender += new EventHandler( OnBasisSelPreRender );
			bazisSelCtrl.V3EV_BeforeSearch += new EventHandler( OnBasisSelBeforeSearch );

			weselSelCtrl.V3EV_Changed += new V3.ChangedEventHandler( OnWeselSelChanged );
			weselSelCtrl.PreRender += new EventHandler( OnWeselSelPreRender );
			weselSelCtrl.V3EV_BeforeSearch += new EventHandler( OnWeselSelBeforeSearch );

			basisNameCtrl.V3EV_Changed += new V3.ChangedEventHandler( OnBasisNameChanged );
			basisNameCtrl.PreRender += new EventHandler( OnBasisNamePreRender );

			bazisSelCtrl.NextControl = weselSelCtrl;
			weselSelCtrl.NextControl = basisNameCtrl;
		}


		public void ProcessClientCommand( string name )
		{
		}


		public void ForceInit()
		{
			OnInit( new EventArgs() );
		}

		#endregion

		#region Event Handlers

		private void OnBazisSelChanged( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			if( weselSelCtrl.Value.Length == 0 ) weselSelCtrl.TryFindSingleValue();
			weselSelCtrl.RefreshRequired = true;

			SetBaseBasisName();
		}


		private void OnBasisSelBeforeSearch( object sender, EventArgs e )
		{
			bazisSelCtrl.DataSource.TR.Clear();
			if( weselSelCtrl.Value.Length == 0 ) return;

			V2.TRWesel wes = new V2.TRWesel( weselSelCtrl.Value );
			if( wes.Unavailable ) return;

			bazisSelCtrl.DataSource.TR.Add( int.Parse( wes._Type ) );
			bazisSelCtrl.DataSource.TR.Fixed = bazisSelCtrl.DataSource.TR.Enabled = true;
		}


		private void OnBasisSelPreRender( object sender, EventArgs e )
		{
			if( bazisSelCtrl.Value.Length == 0 ) return;
			V2.BazisPostavki bp = new V2.BazisPostavki( bazisSelCtrl.Value );
			if( bp.Unavailable )
			{
				bazisSelCtrl.ValueText = "#" + bazisSelCtrl.Value;
				bazisSelCtrl.Ntf.Add( resx.GetString( "ntfBazisUnavailable" ) );
				return;
			}

			if( bp._TR.Length > 0 )
				bazisSelCtrl.Msg.Add( String.Format( "{0}{1}", bp.TR._Name, ( bp._TRCost.Equals( "1" ) ) ? resx.GetString( "lCost" ) : "" ) );
		}


		private void OnWeselSelChanged( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			if( bazisSelCtrl.Value.Length == 0 ) bazisSelCtrl.TryFindSingleValue();
			bazisSelCtrl.RefreshRequired = true;

			SetBaseBasisName();
		}


		private void OnWeselSelBeforeSearch( object sender, EventArgs e )
		{
			dsoWesel.Type.Clear();
			if( bazisSelCtrl.Value.Length == 0 ) return;

			V2.BazisPostavki bp = new V2.BazisPostavki( bazisSelCtrl.Value );
			if( bp.Unavailable ) return;

			dsoWesel.Type.Add( int.Parse( bp._TR ) );
			dsoWesel.Type.Enabled = dsoWesel.Type.Fixed = true;
		}


		private void OnWeselSelPreRender( object sender, EventArgs e )
		{
			if( weselSelCtrl.Value.Length == 0 ) return;
			V2.TRWesel wes = new V2.TRWesel( weselSelCtrl.Value );
			if( wes.Unavailable )
			{
				weselSelCtrl.ValueText = "#" + weselSelCtrl.Value;
				weselSelCtrl.Ntf.Add( resx.GetString( "ntfWeselUnavailable" ) );
				return;
			}
		}


		private void OnBasisNameChanged( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			// пустой обработчик чтобы срабатывал PreRender
		}


		private void OnBasisNamePreRender( object sender, EventArgs e )
		{
			if( basisNameCtrl.Value != GetBasisName( bazisSelCtrl.DataSource.BaseDate ) )
				basisNameCtrl.Ntf.Add( resx.GetString( "ntfBasisName" ) );
		}


		/// <summary>
		/// ‘ормирование названи€ базиса на основе выбранного значени€ базиса и транспортного узла: &lt;инкотермс&gt; + &lt;”зелЋат|”зел–ус&gt;
		/// </summary>
		/// <param name="date">дата, на которую формируетс€ название базиса</param>
		private string GetBasisName( DateTime date )
		{
			string basisName = "";

			if( bazisSelCtrl.Value.Length > 0 && weselSelCtrl.Value.Length > 0 )
			{
				V2.BazisPostavki bp = new V2.BazisPostavki( bazisSelCtrl.Value );
				if( !bp.Unavailable )
					basisName = bp.GetIncoterms( date ) + " ";

				V2.TRWesel wes = new V2.TRWesel( weselSelCtrl.Value );
				if( !wes.Unavailable && wes._Name.Length > 0)
					basisName +=  Lang.Equals(Settings.langEn) ? wes._NameLat : wes._Name;
			}

			return basisName;
		}


		/// <summary>
		/// ѕрисвоение текстовому контролу с названием базиса значени€ на основе выбранных базиса и транспортного узла
		/// ƒата должна быть установлена у свойства BazisPostavki.DataSource.BaseDate
		/// </summary>
		public void SetBaseBasisName()
		{
			BasisName.Value = GetBasisName( BazisPostavki.DataSource.BaseDate );
		}

		#endregion
	}
}