using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Xml;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Page = Kesco.Lib.Web.DataObjectModel.Web.V3.Page;
using String = System.String;
using Unit = System.Web.UI.WebControls.Unit;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	public class PrintSigners: Control, ICliendCommandProcessor
	{
		#region HTML TAGS
		private const string listenerTag = "[LISTENER]";

		private const string idTag = "[CID]";
		private const string lHeader = "[L_HEADER]";
		private const string tImgPost = "[T_IMG_POST]";
		private const string tImgClear = "[T_IMG_CLEAR]";

		private const string linkDel1Tag="[LINK_DEL1]";
		private const string linkDel2Tag="[LINK_DEL2]";
		private const string linkDel3Tag="[LINK_DEL3]";
		private const string linkDel4Tag="[LINK_DEL4]";

		private const string linkChoose1Tag="[LINK_CHOOSE1]";
		private const string linkChoose2Tag="[LINK_CHOOSE2]";
		private const string linkChoose3Tag="[LINK_CHOOSE3]";
		private const string linkChoose4Tag="[LINK_CHOOSE4]";

		private const string personSign1LabelTag = "[L_SIGN1]";
		private const string personSign1Tag = "[C_SIGN1_SEL]";
		private const string personSign1FIOTag = "[C_SIGN1_FIO_TXT]";
		private const string personSign1POSTTag = "[C_SIGN1_POST_TXT]";

		private const string personSign2LabelTag = "[L_SIGN2]";
		private const string personSign2Tag = "[C_SIGN2_SEL]";
		private const string personSign2FIOTag = "[C_SIGN2_FIO_TXT]";
		private const string personSign2POSTTag = "[C_SIGN2_POST_TXT]";

		private const string personSign3LabelTag = "[L_SIGN3]";
		private const string personSign3Tag = "[C_SIGN3_SEL]";
		private const string personSign3FIOTag = "[C_SIGN3_FIO_TXT]";
		private const string personSign3POSTTag = "[C_SIGN3_POST_TXT]";

		private const string personSign4LabelTag = "[L_SIGN4]";
		private const string personSign4Tag = "[C_SIGN4_SEL]";
		private const string personSign4FIOTag = "[C_SIGN4_FIO_TXT]";
		private const string personSign4POSTTag = "[C_SIGN4_POST_TXT]";

		#endregion

		#region Protected
		protected int listenerPos;
		protected V3.Page page = null;
		protected string _dateWork="";
		protected string _lSign1="";
		protected string _lSign2="";
		protected string _lSign3="";
		protected string _lSign4="";

		protected string _person1Company="";
		protected string _person2Company="";
		protected string _person3Company="";
		protected string _person4Company="";

		protected int _person1SignAuthority=0;
		protected int _person2SignAuthority=0;
		protected int _person3SignAuthority=0;
		protected int _person4SignAuthority=0;

		protected bool editable=true;
		protected bool person2Visible=false;
		protected bool person3Visible=false;
		protected bool person4Visible=false;

		#endregion

		#region Private

		private V3.Person personSign1;
		private V3.Person personSign2;
		private V3.Person personSign3;
		private V3.Person personSign4;


		private V3.String personSign1_FIO;
		private V3.String personSign1_POST;
		private V3.String personSign2_FIO;
		private V3.String personSign2_POST;
		private V3.String personSign3_FIO;
		private V3.String personSign3_POST;
		private V3.String personSign4_FIO;
		private V3.String personSign4_POST;

        private ResourceManager resx = new ResourceManager("Kesco.Lib.Web.DataObjectModel.Web.V4.PrintSignersCtrl.Resources.ResContainer", Assembly.GetExecutingAssembly());

		#endregion


		#region Public

		public new V3.Page Page
		{
			get
			{
				if (page == null) page = (V3.Page) HttpContext.Current.Handler;
				return page;
			}
		}


		/// <summary>
		/// Рабочая дата для определения диапазона карточки работника и срока действия должностей
		/// </summary>
		public string DateWork
		{
			get{return _dateWork.Length>0?_dateWork: Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);}
			set{_dateWork=value;}
		}

		#region Label Sign
		/// <summary>
		/// Надпись возле первого подписанта
		/// </summary>
		public string LabelSign1{get{return _lSign1+":";}set{_lSign1=value;}}
		/// <summary>
		/// Надпись возле второго подписанта
		/// </summary>
		public string LabelSign2{get{return _lSign2+":";}set{_lSign2=value;}}
		/// <summary>
		/// Надпись возле третьего подписанта
		/// </summary>
		public string LabelSign3{get{return _lSign3+":";}set{_lSign3=value;}}
		/// <summary>
		/// Надпись возле четвертого подписанта
		/// </summary>
		public string LabelSign4{get{return _lSign4+":";}set{_lSign4=value;}}
		#endregion

		#region Person Company
		/// <summary>
		/// Компания работодатель первого подписанта
		/// </summary>
		public string Person1Company{get{return _person1Company;}set{_person1Company=value;}}
		/// <summary>
		/// Компания работодатель второго подписанта
		/// </summary>
		public string Person2Company{get{return _person2Company;}set{_person2Company=value;}}
		/// <summary>
		/// Компания работодатель третьего подписанта
		/// </summary>
		public string Person3Company{get{return _person3Company;}set{_person3Company=value;}}
		/// <summary>
		/// Компания работодатель четвертого подписанта
		/// </summary>
		public string Person4Company{get{return _person4Company;}set{_person4Company=value;}}
		#endregion

		#region Sign Authority
		/// <summary>
		/// Право подписи первого подписанта [0;1;2]
		/// </summary>
		public int Person1SignAuthority{get{return _person1SignAuthority;}set{_person1SignAuthority=value;}}
		/// <summary>
		/// Право подписи второго подписанта [0;1;2]
		/// </summary>
		public int Person2SignAuthority{get{return _person2SignAuthority;}set{_person2SignAuthority=value;}}
		/// <summary>
		/// Право подписи третьего подписанта [0;1;2]
		/// </summary>
		public int Person3SignAuthority{get{return _person3SignAuthority;}set{_person3SignAuthority=value;}}
		/// <summary>
		/// Право подписи четвертого подписанта [0;1;2]
		/// </summary>
		public int Person4SignAuthority{get{return _person4SignAuthority;}set{_person4SignAuthority=value;}}
		#endregion

		#region Editable and Visible

		/// <summary>
		/// Возможность редактирования
		/// </summary>
		public bool Editable
		{
			get{return editable;}
			set{editable=value;}
		}


		/// <summary>
		/// Скрывать первого подписанта и группу, если не указан ни один подписант. Работает только для нередактируемого режима
		/// </summary>
		public void PersonsVisible()
		{
			if (Editable) return;
			bool visible=true;
			if ((personSign1_FIO.Value.Length+personSign2_FIO.Value.Length+personSign3_FIO.Value.Length+personSign4_FIO.Value.Length)==0) visible=false;
			page.JS.Write("if (document.all('{0}')) document.all('{0}').style.display='{1}';",ID,(visible?"block":"none"));
		}

		/// <summary>
		/// Отображать второго подписанта
		/// </summary>
		public void Person2Visible(bool visible)
		{
			person2Visible=visible;
			if (!Editable&&personSign2_FIO.Value.Length==0) person2Visible=false;
			page.JS.Write("if (document.all('tr{0}2')) document.all('tr{0}2').style.display='{1}';",ID,(person2Visible?"block":"none"));
		}


		/// <summary>
		/// Отображать третьего подписанта
		/// </summary>
		public void Person3Visible(bool visible)
		{
			person3Visible=visible;
			if (!Editable&&personSign3_FIO.Value.Length==0) person3Visible=false;
			page.JS.Write("if (document.all('tr{0}3')) document.all('tr{0}3').style.display='{1}';",ID,(person3Visible?"block":"none"));
		}

		/// <summary>
		/// Отображать четвертого подписанта
		/// </summary>
		public void Person4Visible(bool visible)
		{
			person4Visible=visible;
			if (!Editable&&personSign4_FIO.Value.Length==0) person4Visible=false;
			page.JS.Write("if (document.all('tr{0}4')) document.all('tr{0}4').style.display='{1}';",ID,(person4Visible?"block":"none"));
		}

		#endregion

		public void UpdateSignersPosts()
		{
			if( PersonSign1.Value.Length > 0 ) personSign1_V3EV_Changed( PersonSign1, new ChangedEventArgs( "", PersonSign1.Value ) );
			if( PersonSign2.Value.Length > 0 ) personSign2_V3EV_Changed( PersonSign2, new ChangedEventArgs( "", PersonSign2.Value ) );
			if( PersonSign3.Value.Length > 0 ) personSign3_V3EV_Changed( PersonSign3, new ChangedEventArgs( "", PersonSign3.Value ) );
			if( PersonSign4.Value.Length > 0 ) personSign4_V3EV_Changed( PersonSign4, new ChangedEventArgs( "", PersonSign4.Value ) );
		}

		#endregion


		#region Control accessors

		public V3.Person PersonSign1{get { return personSign1; }}
		public V3.Person PersonSign2{get { return personSign2; }}
		public V3.Person PersonSign3{get { return personSign3; }}
		public V3.Person PersonSign4{get { return personSign4; }}

		public V3.String PersonSign1FIO{get { return personSign1_FIO; }}
		public V3.String PersonSign2FIO{get { return personSign2_FIO; }}
		public V3.String PersonSign3FIO{get { return personSign3_FIO; }}
		public V3.String PersonSign4FIO{get { return personSign4_FIO; }}

		public V3.String PersonSign1POST{get { return personSign1_POST; }}
		public V3.String PersonSign2POST{get { return personSign2_POST; }}
		public V3.String PersonSign3POST{get { return personSign3_POST; }}
		public V3.String PersonSign4POST{get { return personSign4_POST; }}


		#endregion


		#region Override

		protected override void Render(HtmlTextWriter output)
		{
			Assembly currentAsm = Assembly.GetExecutingAssembly();
            StreamReader reader = new StreamReader(currentAsm.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.V4.PrintSignersCtrl.Resources.PrintSigners.htm"));
			System.String sourceContent = reader.ReadToEnd();

			sourceContent = sourceContent.Replace(idTag, ID);

			sourceContent = sourceContent.Replace(lHeader, resx.GetString("lHeader"));
			sourceContent = sourceContent.Replace(tImgPost, resx.GetString("tImgPost"));
			sourceContent = sourceContent.Replace(tImgClear, resx.GetString("tImgClear"));


			sourceContent = sourceContent.Replace(personSign1LabelTag, LabelSign1);
			sourceContent = sourceContent.Replace(personSign2LabelTag, LabelSign2);
			sourceContent = sourceContent.Replace(personSign3LabelTag, LabelSign3);
			sourceContent = sourceContent.Replace(personSign4LabelTag, LabelSign4);

			string linkDel=@"<a href=""#"" onclick=""doSrvCmd('Listener', '[LISTENER]', 'Clear{0}');""><img src='/styles/delete.gif' border=0></a>";

			sourceContent = sourceContent.Replace(linkDel1Tag, (Editable)?String.Format(linkDel,"1"):"");
			sourceContent = sourceContent.Replace(linkDel2Tag, (Editable)?String.Format(linkDel,"2"):"");
			sourceContent = sourceContent.Replace(linkDel3Tag, (Editable)?String.Format(linkDel,"3"):"");
			sourceContent = sourceContent.Replace(linkDel4Tag, (Editable)?String.Format(linkDel,"4"):"");

			string linkChoose=@"<a href=""#"" onclick=""doSrvCmd('Listener', '[LISTENER]', 'ChoosePost{0}');""><img src='/styles/Portofolio.gif' border=0></a>";

			sourceContent = sourceContent.Replace(linkChoose1Tag, (Editable)?String.Format(linkChoose,"1"):"");
			sourceContent = sourceContent.Replace(linkChoose2Tag, (Editable)?String.Format(linkChoose,"2"):"");
			sourceContent = sourceContent.Replace(linkChoose3Tag, (Editable)?String.Format(linkChoose,"3"):"");
			sourceContent = sourceContent.Replace(linkChoose4Tag, (Editable)?String.Format(linkChoose,"4"):"");


			TextWriter wt = new StringWriter();
			HtmlTextWriter wh = new HtmlTextWriter(wt);
			string selCtrlContent="";

			#region Select Control

			if (Editable) {personSign1.Render(wh); selCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign1Tag, selCtrlContent);

			//------------------------------------------------------------------------------
			selCtrlContent="";
			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (Editable&&person2Visible) {personSign2.Render(wh); selCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign2Tag, selCtrlContent);

			//------------------------------------------------------------------------------
			selCtrlContent="";
			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (Editable&&person3Visible) {personSign3.Render(wh); selCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign3Tag, selCtrlContent);

			//------------------------------------------------------------------------------
			selCtrlContent="";
			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (Editable&&person4Visible) {personSign4.Render(wh); selCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign4Tag, selCtrlContent);


			#endregion

			#region Text control


			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			personSign1_FIO.Render(wh);
			sourceContent = sourceContent.Replace(personSign1FIOTag, wt.ToString());

			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			personSign1_POST.Render(wh);
			sourceContent = sourceContent.Replace(personSign1POSTTag, wt.ToString());

			string txtCtrlContent="";
			//------------------------------------------------------------------------------

			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (person2Visible) {personSign2_FIO.Render(wh); txtCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign2FIOTag, txtCtrlContent);

			txtCtrlContent="";
			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (person2Visible) {personSign2_POST.Render(wh); txtCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign2POSTTag, txtCtrlContent);

			//------------------------------------------------------------------------------

			txtCtrlContent="";
			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (person3Visible) {personSign3_FIO.Render(wh); txtCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign3FIOTag, txtCtrlContent);

			txtCtrlContent="";
			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (person3Visible) {personSign3_POST.Render(wh); txtCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign3POSTTag, txtCtrlContent);

			//------------------------------------------------------------------------------
			txtCtrlContent="";
			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (person4Visible) {personSign4_FIO.Render(wh); txtCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign4FIOTag, txtCtrlContent);


			txtCtrlContent="";
			wt = new StringWriter();
			wh = new HtmlTextWriter(wt);
			if (person4Visible) {personSign4_POST.Render(wh); txtCtrlContent=wt.ToString();}
			sourceContent = sourceContent.Replace(personSign4POSTTag, txtCtrlContent);

			#endregion

			sourceContent = sourceContent.Replace(listenerTag, listenerPos.ToString());

			sourceContent = sourceContent.Replace("\n", "").Replace("\r", "").Replace("\t", "");

			output.Write(sourceContent);
		}


		protected override void OnInit(EventArgs e)
		{
			if (!Page.listeners.Contains(this)) Page.listeners.Add(this);
			listenerPos = Page.listeners.IndexOf(this);

			base.OnInit(e);

			#region Signer 1
			personSign1 = new V3.Person();
			personSign1.Page = page;
			personSign1.Width = new Unit("200px");
			personSign1.ID = "personSign1" + ID;
			personSign1.DataSource.Type.Value=Business.V2.Persons.PersonTypes.NP;
			personSign1.DataSource.Type.Enabled=personSign1.DataSource.Type.Fixed=true;
			Page.v3Controls.Add(personSign1.ID, personSign1);
			personSign1.V3EV_Changed+=new ChangedEventHandler(personSign1_V3EV_Changed);


			personSign1_FIO = new V3.String();
			personSign1_FIO.Page = page;
			personSign1_FIO.ReadOnly = true;
			personSign1_FIO.ID = "personSign1_FIO" + ID;
			Page.v3Controls.Add(personSign1_FIO.ID, personSign1_FIO);

			personSign1_POST = new V3.String();
			personSign1_POST.Page = page;
			personSign1_POST.ReadOnly = true;
			personSign1_POST.ID = "personSign1_POST" + ID;
			Page.v3Controls.Add(personSign1_POST.ID, personSign1_POST);
			#endregion

			#region Signer 2
			personSign2 = new V3.Person();
			personSign2.Page = page;
			personSign2.Width = new Unit("200px");
			personSign2.ID = "personSign2" + ID;
			personSign2.DataSource.Type.Value=Business.V2.Persons.PersonTypes.NP;
			personSign2.DataSource.Type.Enabled=personSign1.DataSource.Type.Fixed=true;
			Page.v3Controls.Add(personSign2.ID, personSign2);
			personSign2.V3EV_Changed+=new ChangedEventHandler(personSign2_V3EV_Changed);

			personSign2_FIO = new V3.String();
			personSign2_FIO.Page = page;
			personSign2_FIO.ReadOnly = true;
			personSign2_FIO.ID = "personSign2_FIO" + ID;
			Page.v3Controls.Add(personSign2_FIO.ID, personSign2_FIO);

			personSign2_POST = new V3.String();
			personSign2_POST.Page = page;
			personSign2_POST.ReadOnly = true;
			personSign2_POST.ID = "personSign2_POST" + ID;
			Page.v3Controls.Add(personSign2_POST.ID, personSign2_POST);
			#endregion

			#region Signer 3
			personSign3 = new V3.Person();
			personSign3.Page = page;
			personSign3.Width = new Unit("200px");
			personSign3.ID = "personSign3" + ID;
			personSign3.DataSource.Type.Value=Business.V2.Persons.PersonTypes.NP;
			personSign3.DataSource.Type.Enabled=personSign1.DataSource.Type.Fixed=true;
			Page.v3Controls.Add(personSign3.ID, personSign3);
			personSign3.V3EV_Changed+=new ChangedEventHandler(personSign3_V3EV_Changed);

			personSign3_FIO = new V3.String();
			personSign3_FIO.Page = page;
			personSign3_FIO.ReadOnly = true;
			personSign3_FIO.ID = "personSign3_FIO" + ID;
			Page.v3Controls.Add(personSign3_FIO.ID, personSign3_FIO);

			personSign3_POST = new V3.String();
			personSign3_POST.Page = page;
			personSign3_POST.ReadOnly = true;
			personSign3_POST.ID = "personSign3_POST" + ID;
			Page.v3Controls.Add(personSign3_POST.ID, personSign3_POST);

			#endregion

			#region Signer 4
			personSign4 = new V3.Person();
			personSign4.Page = page;
			personSign4.Width = new Unit("200px");
			personSign4.ID = "personSign4" + ID;
			personSign4.DataSource.Type.Value=Business.V2.Persons.PersonTypes.NP;
			personSign4.DataSource.Type.Enabled=personSign1.DataSource.Type.Fixed=true;
			Page.v3Controls.Add(personSign4.ID, personSign4);
			personSign4.V3EV_Changed+=new ChangedEventHandler(personSign4_V3EV_Changed);

			personSign4_FIO = new V3.String();
			personSign4_FIO.Page = page;
			personSign4_FIO.ReadOnly = true;
			personSign4_FIO.ID = "personSign4_FIO" + ID;
			Page.v3Controls.Add(personSign4_FIO.ID, personSign4_FIO);

			personSign4_POST = new V3.String();
			personSign4_POST.Page = page;
			personSign4_POST.ReadOnly = true;
			personSign4_POST.ID = "personSign4_POST" + ID;
			Page.v3Controls.Add(personSign4_POST.ID, personSign4_POST);
			#endregion


			personSign1.NextControl=personSign2;
			personSign2.NextControl=personSign3;
			personSign3.NextControl=personSign4;

		}


		public void ProcessClientCommand(string name)
		{

			XmlElement el = Page.ElCmd;

			switch(name)
			{
				case "ChoosePost1": if (personSign1.Value.Length==0) ShowErrAlert(resx.GetString("msgErrEmptyEml")); else V4CS_RefreshPosts(1, personSign1.Value, Person1Company, Person1SignAuthority); break;
				case "ChoosePost2": if (personSign2.Value.Length==0) ShowErrAlert(resx.GetString("msgErrEmptyEml")); else V4CS_RefreshPosts(2, personSign2.Value, Person2Company, Person2SignAuthority); break;
				case "ChoosePost3": if (personSign3.Value.Length==0) ShowErrAlert(resx.GetString("msgErrEmptyEml")); else V4CS_RefreshPosts(3, personSign3.Value, Person3Company, Person3SignAuthority); break;
				case "ChoosePost4": if (personSign4.Value.Length==0) ShowErrAlert(resx.GetString("msgErrEmptyEml")); else V4CS_RefreshPosts(4, personSign4.Value, Person4Company, Person4SignAuthority);break;
				case "Clear1": Clear(1);break;
				case "Clear2": Clear(2);break;
				case "Clear3": Clear(3);break;
				case "Clear4": Clear(4);break;
				case "ReturnPost": SetChoosingPost(el.GetAttribute("arg2"),el.GetAttribute("arg3")); break;
			}
		}


		#endregion


		#region Handlers

		private void personSign1_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			personSign1_FIO.Value="";
			personSign1_POST.Value="";
			if (e.NewValue.Length==0) return;

			Business.V2.Person p = new Business.V2.Person(e.NewValue);
			if (p.Unavailable) return;
			Business.V2.Person.CardN crd=(Business.V2.Person.CardN)p.GetCard(DateWork);
			if (crd==null)
				personSign1_FIO.Value=p._Name;
			else
				personSign1_FIO.Value=crd._FioRus;

			if (Person1Company.Length>0)
				personSign1_POST.Value=p.PersonNP_GetPostImenPadeg(Person1Company,DateWork,Person1SignAuthority);
		}

		private void personSign2_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			personSign2_FIO.Value="";
			personSign2_POST.Value="";
			if (e.NewValue.Length==0) return;

			Business.V2.Person p = new Business.V2.Person(e.NewValue);
			if (p.Unavailable) return;
			Business.V2.Person.CardN crd=(Business.V2.Person.CardN)p.GetCard(DateWork);
			if (crd==null)
				personSign2_FIO.Value=p._Name;
			else
				personSign2_FIO.Value=crd._FioRus;

			if (Person2Company.Length>0)
				personSign2_POST.Value=p.PersonNP_GetPostImenPadeg(Person2Company,DateWork,Person2SignAuthority);
		}

		private void personSign3_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			personSign3_FIO.Value="";
			personSign3_POST.Value="";
			if (e.NewValue.Length==0) return;

			Business.V2.Person p = new Business.V2.Person(e.NewValue);
			if (p.Unavailable) return;
			Business.V2.Person.CardN crd=(Business.V2.Person.CardN)p.GetCard(DateWork);
			if (crd==null)
				personSign3_FIO.Value=p._Name;
			else
				personSign3_FIO.Value=crd._FioRus;

			if (Person3Company.Length>0)
				personSign3_POST.Value=p.PersonNP_GetPostImenPadeg(Person3Company,DateWork,Person3SignAuthority);
		}

		private void personSign4_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			personSign4_FIO.Value="";
			personSign4_POST.Value="";
			if (e.NewValue.Length==0) return;

			Business.V2.Person p = new Business.V2.Person(e.NewValue);
			if (p.Unavailable) return;
			Business.V2.Person.CardN crd=(Business.V2.Person.CardN)p.GetCard(DateWork);
			if (crd==null)
				personSign4_FIO.Value=p._Name;
			else
				personSign4_FIO.Value=crd._FioRus;

			if (Person4Company.Length>0)
				personSign4_POST.Value=p.PersonNP_GetPostImenPadeg(Person4Company,DateWork,Person4SignAuthority);
		}

		#endregion


		#region Render

		private void V4CS_RefreshPosts(int inx, string eml, string p, int param)
		{
			if (p.Length==0) {ShowErrAlert(resx.GetString("msgErrEmptyCompany")); return;}
			DataView dv=GetPostsFromDB(eml,p,param);
			if (dv.Count==0) {ShowErrAlert(resx.GetString("msgErrNoPost")); return;}


			System.IO.StringWriter w = new System.IO.StringWriter();

			RenderPosts(w,inx,dv);
			page.JS.Write("if (document.all('divChoosePost{0}')) document.all('divChoosePost{0}').innerHTML={1};",ID, page.AddJSArg(w.ToString()));
			page.JS.Write("posts_show_center_block();");
		}

		private void RenderPosts(System.IO.TextWriter w, int inx,  DataView dv)
		{
			w.Write("<table width='100%' class='grid8'>");
				w.Write("<tr class='gridHeader'>");
					w.Write("<td width='20px'>");
						w.Write("&nbsp;") ;
					w.Write("</td>");
					w.Write("<td noWrap width='100%'>");
						w.Write(resx.GetString("divPostHeader"));
					w.Write("</td>");
					w.Write("<td width='20px'>");
						w.Write("<a href='#' onclick='posts_unshow_center_block();' title='{0}'><img src='/styles/cancel.gif' border=0></a>",resx.GetString("tImgCancel")) ;
					w.Write("</td>");
				w.Write("</tr>");
				for(int i=0;i<dv.Count; i++)
				{
					w.Write("<tr>");
						w.Write("<td width='20px'>");
							w.Write(@"<a href='#' onclick=""doSrvCmd('Listener','{0}','{1}','{2}','{3}');"" title='{4}'><img src='/styles/backtolist.gif' border=0></a>",
								new object[]{	listenerPos,
												"ReturnPost",
												inx,
												dv[i]["Должность"],
												resx.GetString("tImgChoose")});
						w.Write("</td>");
						w.Write("<td width='100%' colspan=2>");
							w.Write(dv[i]["Должность"].ToString() + " " + dv[i]["Диапазон"].ToString()) ;
						w.Write("</td>");
					w.Write("</tr>");
				}
			w.Write("</table>");
		}


		#endregion


		#region Choose post
		private DataView GetPostsFromDB(string eml, string p, int param)
		{
			DataTable dt=new DataTable("POSTS");
			SqlCommand cmd = new SqlCommand( String.Format(@"
SELECT Описание Должность, '' Диапазон, До
FROM vwСвязиЛиц (nolock)
WHERE КодТипаСвязиЛиц=1 AND Описание <> ''
	AND КодЛицаРодителя=@JP
	AND КодЛицаПотомка=@NP
	AND От <= @Date AND До>@Date
	AND (Параметр=@Param OR 0=@Param)") );
			cmd.Parameters.Add("@JP",p);
			cmd.Parameters.Add("@NP",eml);
			cmd.Parameters.Add("@Date", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(DateWork));
			cmd.Parameters.Add("@Param",param);
			Env.Persons.Find( cmd, dt );

			DataView dv=new DataView();
			dv.Table=dt;
			dv.Sort="До, Должность";

			return dv;
		}


		private void SetChoosingPost(string inx, string post)
		{
			switch(inx)
			{
				case "1": personSign1_POST.Value=post; break;
				case "2": personSign2_POST.Value=post; break;
				case "3": personSign3_POST.Value=post; break;
				case "4": personSign4_POST.Value=post; break;
			}

			page.JS.Write("posts_unshow_center_block();");
		}


		private void Clear(int inx)
		{
			switch(inx)
			{
				case 1: personSign1.Value=""; personSign1_FIO.Value=""; personSign1_POST.Value=""; break;
				case 2: personSign2.Value=""; personSign2_FIO.Value=""; personSign2_POST.Value=""; break;
				case 3: personSign3.Value=""; personSign3_FIO.Value=""; personSign3_POST.Value=""; break;
				case 4: personSign4.Value=""; personSign4_FIO.Value=""; personSign4_POST.Value=""; break;
			}
		}

		#endregion

		private void ShowErrAlert(string msg)
		{
			page.V3CS_Alert(msg);
		}

	}
}
