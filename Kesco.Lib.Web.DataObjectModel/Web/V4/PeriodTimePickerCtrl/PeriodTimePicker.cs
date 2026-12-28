using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using System.IO;
using System.Collections.Specialized;
using Kesco.Lib.Web.Config;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	public class PeriodTimePicker : Control, ICliendCommandProcessor
	{
		#region Constants

		private const string idTag = "[CID]";
		private const string labelPeriodTag = "[L_PERIOD]";
		private const string labelFromTag = "[L_FROM]";
		private const string labelToTag = "[L_TO]";
		private const string ctrlDateFromTag = "[C_DATEFROM]";
		private const string ctrlDateToTag = "[C_DATETO]";
		private const string ctrlPeriodTag = "[C_PERIODSELECT]";
		private const string listenerTag = "[LISTENER]";

		#endregion

		#region Private Members

		protected V3.Page page = null;

		protected V3.Select periodType;
		protected V3.Date dateFrom;
		protected V3.Date dateTo;

		protected string lPeriod;
		protected string lFrom;
		protected string lTo;
		protected int listenerPos;

        private System.Resources.ResourceManager resx = new System.Resources.ResourceManager("Kesco.Lib.Web.DataObjectModel.Web.V4.Resources.ResourceContainer", System.Reflection.Assembly.GetExecutingAssembly());

		#endregion

		#region Private Methods

		private void periodChangeHTMLJS()
		{
			Page.JS.Write("document.all('{1}_labelS').style.display='{0}';document.all('{1}_DocDateBlock').style.display='{0}';document.all('{1}_labelPo').style.display='{0}';",GetDocDateBlockStyleDisplay(), ID);
			Page.JS.Write("document.all('{1}_datePrev').disabled=document.all('{1}_dateNext').disabled={0};",(periodType.ReadOnly)?"true":GetDocDateBlockBattonsDisabled(), ID);

			Page.JS.Write("document.all('{1}_datePrev').src='{0}';",(bool.Parse(GetDocDateBlockBattonsDisabled()))? "/STYLES/PagePrev.gif" : "/STYLES/PagePrevActive.gif", ID);
			Page.JS.Write("document.all('{1}_dateNext').src='{0}';",(bool.Parse(GetDocDateBlockBattonsDisabled()))? "/STYLES/PageNext.gif" : "/STYLES/PageNextActive.gif", ID);
		}

		private void periodChange()
		{
			periodChangeHTMLJS();
			DateTime sourceDate = (DateFrom.Value.Length>0) ? DateFrom.ValueDateTime : DateTime.Today;
			if (periodType.Value.Equals(((int)PeriodsEnum.Day).ToString()))
			{				
				DateTo.ValueDateTime = DateFrom.ValueDateTime = DateTime.Today;
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Week).ToString()))
			{
				DateFrom.ValueDateTime =  sourceDate.AddDays(-1* (int)sourceDate.DayOfWeek+1);
				DateTo.ValueDateTime = sourceDate.AddDays(7- (int)sourceDate.DayOfWeek);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Mounth).ToString()))
			{
				DateFrom.ValueDateTime =  new DateTime(sourceDate.Year,sourceDate.Month,1);
				//					DateTo.ValueDateTime = new DateTime(sourceDate.Year,sourceDate.Month+1,1).AddDays(-1);
				//					выдавало исключение "out of range" если текущий месяц = 12. Отредактировано. Рахимов Б.С.
				if (sourceDate.Month==12) DateTo.ValueDateTime = new DateTime(sourceDate.Year+1,1,1).AddDays(-1);
				else DateTo.ValueDateTime = new DateTime(sourceDate.Year,sourceDate.Month+1,1).AddDays(-1);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Quarter).ToString()))
			{
				int q = (sourceDate.Month-1) / 3;
				DateFrom.ValueDateTime =  new DateTime(sourceDate.Year,q*3+1,1);
				DateTo.ValueDateTime = new DateTime(sourceDate.Year,(q+1)*3,1).AddMonths(1).AddDays(-1);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Year).ToString()))
			{
				DateFrom.ValueDateTime =  new DateTime(sourceDate.Year,1,1);
				DateTo.ValueDateTime = new DateTime(sourceDate.Year+1,1,1).AddDays(-1);
			}
			/*else if (periodType.Value.Equals(((int)PeriodsEnum.Custom).ToString()))
			{
				
			}*/
		}

		public string GetDocDateBlockStyleDisplay()
		{
			return periodType.Value == ((int)PeriodsEnum.Day).ToString()?"none":"block";
		}

		public string GetDocDateBlockBattonsDisabled()
		{
			return periodType.Value == ((int)PeriodsEnum.Custom).ToString()?"true":"false";
		}

		private void doDateNext()
		{

			if (periodType.Value.Equals(((int)PeriodsEnum.Day).ToString()))
			{
				DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(1);
				DateFrom.ValueDateTime = DateTo.ValueDateTime;
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Week).ToString()))
			{
				DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddDays(7);
				DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(7);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Mounth).ToString()))
			{
				DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1);
				DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Quarter).ToString()))
			{
				DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3);
				DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Year).ToString()))
			{
				DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddYears(1);
				DateTo.ValueDateTime = DateTo.ValueDateTime.AddYears(1);
			}

			InvokeValueChangedEvent();
		}

		private void doDatePrev()
		{
			if (periodType.Value.Equals(((int)PeriodsEnum.Day).ToString()))
			{
				DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(-1);
				DateFrom.ValueDateTime = DateTo.ValueDateTime;
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Week).ToString()))
			{
				DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddDays(-7);
				DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(-7);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Mounth).ToString()))
			{
				DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(-1);
				DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Quarter).ToString()))
			{
				DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(-3);
				DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
			}
			else if (periodType.Value.Equals(((int)PeriodsEnum.Year).ToString()))
			{
				DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddYears(-1);
				DateTo.ValueDateTime = DateTo.ValueDateTime.AddYears(-1);
			}

			InvokeValueChangedEvent();
		}

		private void InvokeValueChangedEvent()
		{
			if (ValueChanged != null)
			{
				ValueChanged(this, null);
			}
		}

		#endregion

		#region Public

		public event EventHandler ValueChanged;

		public new V3.Page Page
		{
			get
			{
				if(page==null) page = (V3.Page)System.Web.HttpContext.Current.Handler;
				return page;
			}
		}

		public PeriodsEnum SelectedPeriodType
		{
			get
			{
				if (PeriodType.Value.Equals(((int)PeriodsEnum.Day).ToString()))
				{
					return PeriodsEnum.Day;
				}
				else if (PeriodType.Value.Equals(((int)PeriodsEnum.Week).ToString()))
				{
					return PeriodsEnum.Week;
				}
				else if (PeriodType.Value.Equals(((int)PeriodsEnum.Quarter).ToString()))
				{
					return PeriodsEnum.Quarter;
				}
				else if (PeriodType.Value.Equals(((int)PeriodsEnum.Mounth).ToString()))
				{
					return PeriodsEnum.Mounth;
				}
				else if (PeriodType.Value.Equals(((int)PeriodsEnum.Year).ToString()))
				{
					return PeriodsEnum.Year;
				}
				else if (PeriodType.Value.Equals(((int)PeriodsEnum.Custom).ToString()))
				{
					return PeriodsEnum.Custom;
				}
				else
				{
					return PeriodsEnum.Undefined;
				}
			}

			set
			{
				PeriodType.Value = ((int)value).ToString();
				periodChangeHTMLJS();
			}
		}

		public void SetPeriodTypeItems()
		{
			NameValueCollection items = new NameValueCollection();

			items.Add(((int)PeriodsEnum.Day).ToString(),resx.GetString("iPTypeDay"));
			items.Add(((int)PeriodsEnum.Week).ToString(),resx.GetString("iPTypeWeek"));
			items.Add(((int)PeriodsEnum.Mounth).ToString(),resx.GetString("iPTypeMounth"));
			items.Add(((int)PeriodsEnum.Quarter).ToString(),resx.GetString("iPTypeQuarter"));
			items.Add(((int)PeriodsEnum.Year).ToString(),resx.GetString("iPTypeYear"));
			items.Add(((int)PeriodsEnum.Custom).ToString(),resx.GetString("iPCustom"));

			periodType.DataSource = new V3.Dso4Select.Static(items);
		}

		public V3.Select PeriodType
		{
			get { return periodType; }
		}

		public V3.Date DateFrom
		{
			get { return dateFrom; }
		}

		public V3.Date DateTo
		{
			get { return dateTo; }
		}

		#endregion

		#region Overrided Methods

		protected override void Render(HtmlTextWriter output)
		{
			System.Reflection.Assembly currentAsm = System.Reflection.Assembly.GetExecutingAssembly();
            StreamReader reader = new StreamReader(currentAsm.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.V4.PeriodTimePickerCtrl.Resources.PeriodPickerContent.htm"));
			String sourceContent = reader.ReadToEnd();

			sourceContent = sourceContent.Replace(idTag, ID);
			sourceContent = sourceContent.Replace(labelPeriodTag, resx.GetString("lPeriod"));
			sourceContent = sourceContent.Replace(labelFromTag, resx.GetString("lFrom"));
			sourceContent = sourceContent.Replace(labelToTag, resx.GetString("lTo"));
			sourceContent = sourceContent.Replace(listenerTag, listenerPos.ToString());

			TextWriter stringPeriodTypeWriter = new StringWriter();
			HtmlTextWriter periodTypeWriter = new HtmlTextWriter(stringPeriodTypeWriter);
			periodType.Render(periodTypeWriter);
			sourceContent = sourceContent.Replace(ctrlPeriodTag, stringPeriodTypeWriter.ToString());

			TextWriter stringDateToWriter = new StringWriter();
			HtmlTextWriter dateToWriter = new HtmlTextWriter(stringDateToWriter);
			dateTo.Render(dateToWriter);
			sourceContent = sourceContent.Replace(ctrlDateToTag, stringDateToWriter.ToString());

			TextWriter stringDateFromWriter = new StringWriter();
			HtmlTextWriter dateFromWriter = new HtmlTextWriter(stringDateFromWriter);
			dateFrom.Render(dateFromWriter);
			sourceContent = sourceContent.Replace(ctrlDateFromTag, stringDateFromWriter.ToString());

			sourceContent = sourceContent.Replace("\n", "").Replace("\r", "").Replace("\t", "");

			output.Write(sourceContent);
		}

		protected override void OnInit(EventArgs e)
		{
			#region Локализация контрола

			// OnInit для контрола срабатывает раньше аналогичного события страницы. Поэтому культуру задаем здесь.
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			if( p._CurrentEmployee.Length > 0 && !p.CurrentEmployee.Unavailable )
				Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = CorporateCulture.GetCorporateCulture( p.CurrentEmployee._Language );

			#endregion

			if(!Page.listeners.Contains(this)) Page.listeners.Add(this);
			listenerPos = Page.listeners.IndexOf(this);

			base.OnInit(e);
			periodType = new V3.Select();
			periodType.Page = page;
			periodType.Width = new System.Web.UI.WebControls.Unit("100");
			periodType.ID = "periodType"+ID;
			Page.v3Controls.Add(periodType.ID, periodType);
			periodType.PopupMaxHeight = 120;

			dateFrom = new V3.Date();
			dateFrom.Page = page;
			dateFrom.Width = new System.Web.UI.WebControls.Unit("100%");
			dateFrom.ID = "dateFrom"+ID;
			Page.v3Controls.Add(dateFrom.ID, dateFrom);

			dateTo = new V3.Date();
			dateTo.Page = page;
			dateTo.Width = new System.Web.UI.WebControls.Unit("100%");
			dateTo.ID = "dateTo"+ID;
			Page.v3Controls.Add(dateTo.ID, dateTo);

			DateFrom.V3EV_Changed += new V3.ChangedEventHandler(DateFrom_V3EV_Changed);
			DateTo.V3EV_Changed += new V3.ChangedEventHandler(DateTo_V3EV_Changed);
			periodType.V3EV_Changed += new V3.ChangedEventHandler(period_V3EV_Changed);

			SetPeriodTypeItems();
		}

		public void ProcessClientCommand(string name)
		{
			string nextCommand = ID+"_next";
			string prevCommand = ID+"_prev";
			if (name.Equals(nextCommand))
			{
				if (!periodType.Value.Equals(String.Empty)) 
				{
					doDateNext();
				}
			}
			else if (name.Equals(prevCommand))
			{
				if (!periodType.Value.Equals(String.Empty))
				{
					doDatePrev();
				}
			}
		}

		#endregion

		#region Event Handlers

		private void DateFrom_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (DateTo.Value.Length>0 && DateFrom.Value.Length>0)
				if (DateFrom.ValueDateTime > DateTo.ValueDateTime) DateTo.Value = DateFrom.Value;

			if (periodType.Value != ((int)PeriodsEnum.Day).ToString()){periodType.Value = ((int)PeriodsEnum.Custom).ToString();periodChangeHTMLJS();}
			InvokeValueChangedEvent();
		}

		private void DateTo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			
			if (DateTo.Value.Length>0 && DateFrom.Value.Length>0)
				if (DateFrom.ValueDateTime > DateTo.ValueDateTime) DateFrom.Value =DateTo.Value;

			if (periodType.Value != ((int)PeriodsEnum.Day).ToString()){periodType.Value = ((int)PeriodsEnum.Custom).ToString();periodChangeHTMLJS();} 
			else DateFrom.ValueDateTime=DateTo.ValueDateTime;
			InvokeValueChangedEvent();
		}

		private void period_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			periodChange();

			if (SelectedPeriodType != PeriodsEnum.Undefined)
				InvokeValueChangedEvent();
		}

		#endregion
	}
}