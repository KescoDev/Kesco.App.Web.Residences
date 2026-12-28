using System.Collections.Specialized;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DomainObjects;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class Answer: Doc
	{

		#region TextHTML

		public override void RenderHTML( TextWriter w, HTMLRendererParameters p )
		{
			ITemplate templ;

			if( _Template.Length > 0 )
			{
				_HTMLText = TemplateBase.GetTemplateHTML( _Template );
				templ = new TemplateBase( this );
				templ.UpdateHTMLFieldsValue( true );
				w.Write( _HTMLText );
			}
			else
			{
				templ = new TemplateError( this );
				templ.Render( w );
			}
		}


		public override void UpdateHTML( TextWriter w, bool streamText, bool clearBlueFields )
		{
			TemplateBase templ = new TemplateBase( this );
			templ.UpdateHTMLFieldsValue( clearBlueFields );
			if( streamText ) w.Write( _HTMLText );
		}

		#endregion

		public string _DocTypesAnswer			{get{return GetProp("dta");}		set{SetProp("dta",value);}}

		public Kesco.Lib.Web.DocTypes.Field   OtpravitelField	{get{return new Kesco.Lib.Web.DocTypes.Field("1383");}}  //Отправитель
		public string _Otpravitel				{get{return GetPropData(OtpravitelField);}		set{SetProp(OtpravitelField,value);}}
		public V2.Person Otpravitel				{get{ return _Otpravitel.Length==0?null:new V2.Person(_Otpravitel);}}

		public Kesco.Lib.Web.DocTypes.Field   OtpravitelEmlField	{get{return new Kesco.Lib.Web.DocTypes.Field("1385");}}  //Сотрудник Отправителя
		public string _OtpravitelEml			{get{return GetPropData(OtpravitelEmlField);}	set{SetProp(OtpravitelEmlField,value);}}
		public V2.Person OtpravitelEml			{get{ return _OtpravitelEml.Length==0?null:new V2.Person(_OtpravitelEml);}}

		public Kesco.Lib.Web.DocTypes.Field   PoluchatelField	{get{return new Kesco.Lib.Web.DocTypes.Field("1384");}}  //Получатель
		public string _Poluchatel				{get{return GetPropData(PoluchatelField);}		set{SetProp(PoluchatelField,value);}}
		public V2.Person Poluchatel				{get{ return _Poluchatel.Length==0?null:new V2.Person(_Poluchatel);}}

		public Kesco.Lib.Web.DocTypes.Field   PoluchatelEmlField	{get{return new Kesco.Lib.Web.DocTypes.Field("1386");}}  //Сотрудник Получателя
		public string _PoluchatelEml			{get{return GetPropData(PoluchatelEmlField);}	set{SetProp(PoluchatelEmlField,value);}}
		public V2.Person PoluchatelEml			{get{ return _PoluchatelEml.Length==0?null:new V2.Person(_PoluchatelEml);}}

		public Kesco.Lib.Web.DocTypes.Field   OsnovanieField		{get{return new Kesco.Lib.Web.DocTypes.Field("1388");}}  // Документ основание 
		public string _Osnovanie
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(OsnovanieField._ID));
				return col.Count>0?col[0]:"";
			}
			set
			{
				RemoveAllBaseDocs(OsnovanieField._ID);
				if(value.Length>0) AddBaseDoc(value,OsnovanieField._ID);
			}
		}

		public V2.Docs.Doc 	Osnovanie			{get{ return _Osnovanie.Length==0?null:new V2.Docs.Doc(_Osnovanie);}}

		
		public Kesco.Lib.Web.DocTypes.Field   IspolnitelField	{get{return new Kesco.Lib.Web.DocTypes.Field("1389");}}  //Испонитель
		public string _Ispolnitel			{get{return GetPropData(IspolnitelField);}	set{SetProp(IspolnitelField,value);}}
		public Kesco.Lib.Web.Corporate.Employee Ispolnitel			{get{ return _Ispolnitel.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_Ispolnitel);}}

		public Kesco.Lib.Web.DocTypes.Field   TemplateField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1719" ); } }
		public string _Template
		{
			get { return GetPropData( TemplateField ); }
			set { SetProp( TemplateField, value ); }
		}
		

		public Answer(string id):base(id)
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._Answer;
		}
		
	}
}
