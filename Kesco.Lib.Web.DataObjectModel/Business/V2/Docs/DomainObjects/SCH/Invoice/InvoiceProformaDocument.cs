using System.IO;
using System.Collections.Specialized;
using System.Data;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice
{
	/// <summary>
	/// Документ Invoice-Proforma
	/// </summary>
	public class InvoiceProformaDocument : InvoiceBase
	{
		#region описание полей документа

		// Переопределение Id полей
		public override Kesco.Lib.Web.DocTypes.Field ProdavetsField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1203" ); } }
		public override Kesco.Lib.Web.DocTypes.Field ProdavetsRSField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1205" ); } }
		public override Kesco.Lib.Web.DocTypes.Field PokupatelField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1200" ); } }
		public override Kesco.Lib.Web.DocTypes.Field PokupatelRSField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1204" ); } }
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1192" ); } }
		public override Kesco.Lib.Web.DocTypes.Field GOField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1194" ); } }
		public override Kesco.Lib.Web.DocTypes.Field GPField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1195" ); } }
		public override Kesco.Lib.Web.DocTypes.Field DogovorField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1196" ); } }
		public override Kesco.Lib.Web.DocTypes.Field PrilozhenieField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1201" ); } }
		public override Kesco.Lib.Web.DocTypes.Field PrimechanieField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1202" ); } }
		public override Kesco.Lib.Web.DocTypes.Field BasisField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1206" ); } }
		public override Kesco.Lib.Web.DocTypes.Field BasisNameField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1700" ); } }
		public override Kesco.Lib.Web.DocTypes.Field DestinationField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1197" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelFirstField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1499" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelFirstLatField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1702" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelFirstPostField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1500" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelFirstPostLatField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1703" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelSecondField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1501" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelSecondLatField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1704" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelSecondPostField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1502" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelSecondPostLatField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1705" ); } }
		public override Kesco.Lib.Web.DocTypes.Field OsnovanieField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1199" ); } }
		public override Kesco.Lib.Web.DocTypes.Field HTMLTextField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1236" ); } }
		public override Kesco.Lib.Web.DocTypes.Field LangField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1710" ); } }

		/// <summary>
		/// Поле документа "Процент предоплаты"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PercentOfPaymentField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1642" ); } }
		/// <summary>
		/// Поле документа "Срок оплаты со дня поставки"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   TermOfPaymentField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1644" ); } }

		/// <summary>
		/// Поле документа "Дата проживания с"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DateFromField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1509" ); } }
		/// <summary>
		/// Поле документа "Дата проживания по"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DateToField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1510" ); } }
		/// <summary>
		/// Поле документа "Оплата за проживание"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PayAccField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1511" ); } }

		#endregion

		#region данные полей документа

		/// <summary>
		/// Процент предоплаты
		/// </summary>
		public string _PercentOfPayment	{ get { return GetPropData( PercentOfPaymentField ); }	set{ SetProp( PercentOfPaymentField, value ); } }
		/// <summary>
		/// Срок оплаты со дня поставки
		/// </summary>
		public string _TermOfPayment	{ get { return GetPropData( TermOfPaymentField ); }		set{ SetProp( TermOfPaymentField, value ); } }

		/// <summary>
		/// Id позиций счетов на предоплату
		/// </summary>
		public string _Positions		{ get { return GetProp( "positions", new Kesco.Lib.Web.Entities.LoadDelegate( LoadPositions ) );}set{ SetProp( "positions", value ); } }
		/// <summary>
		/// Дата проживания с
		/// </summary>
		public string _DateFrom			{ get { return GetPropData( DateFromField ); }	set{ SetProp( DateFromField, value ); } }
		/// <summary>
		/// Дата проживания по
		/// </summary>
		public string _DateTo			{ get { return GetPropData( DateToField ); }	set{ SetProp( DateToField, value ); } }
		/// <summary>
		/// Оплата за проживание
		/// </summary>
		public string _PayAcc			{ get { return GetPropData( PayAccField ); }	set{ SetProp( PayAccField, value ); } }


		/// <summary>
		/// загрузка-сохранение позиций (надо реализовывать в классе позиции)
		/// </summary>
		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииСчетовНаПредоплату WHERE КодДокумента="+_ID,dt);

			SCH.Predoplata.Position pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new SCH.Predoplata.Position(dt.Rows[i]["КодПозицииСчетаНаПредоплату"].ToString());
				pos.Populate(dt.Rows[i],SCH.Predoplata.Position.DefaultMapping);
				col.Add(pos._ID);
			}

			props["positions"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		#endregion

		#region представление данных полей документа

		public override IInvoicePosition[] GetPositions()
		{
			SCH.Predoplata.Position[] positions = Positions;
			IInvoicePosition[] arr = new IInvoicePosition[ positions.Length ];

			for( int i = 0; i < arr.Length; i++ )
				arr[i] = new InvoicePositionAdapter4PredoplataPosition( positions[ i ] );

			return arr;
		}

		/// <summary>
		/// Позиции счетов на предоплату
		/// </summary>
		public SCH.Predoplata.Position[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				SCH.Predoplata.Position[] arr = new SCH.Predoplata.Position[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new SCH.Predoplata.Position(col[i]);
				return arr;
			}
		}

		#endregion

		#region методы генерации SQL запросов на модификацию табличной части

		public void DeletePosition(int id)
		{
			if( id > 0 )
			{
				Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar( "DELETE FROM vwПозицииСчетовНаПредоплату WHERE КодПозицииСчетаНаПредоплату=" + id );
			}
			else
			{
				StringCollection col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );

				for( int i = col.Count - 1; i >= 0; i-- )
					if( int.Parse( col[i] ) == id )
						col.RemoveAt( i );

				_Positions =  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
			}
		}


		protected override void RenderCmdTextSavePositions(StringWriter w)
		{

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(props.ContainsKey("positions")?props["positions"]:""); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);		 //inserted

			foreach(string _pos in del)
				if(!ins.Contains(_pos))
					RenderCmdTextSavePositionDelete(w,_pos);
			foreach(string _pos in ins)
				if(del.Contains(_pos)) RenderCmdTextSavePositionUpdate(w,_pos);
				else RenderCmdTextSavePositionInsert(w,_pos);
		}


		void RenderCmdTextSavePositionInsert(StringWriter w, string _position)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nINSERT vwПозицииСчетовНаПредоплату(");
			colpos=w.GetStringBuilder().Length;
			w.Write("\n)VALUES(");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write(")");
			RenderCmdTextOnError(w);

			if(n>0)	modifiedCounter+=n;
			else w.GetStringBuilder().Length=pos;
		}


		void RenderCmdTextSavePositionUpdate(StringWriter w, string _position)
		{
			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;

			w.Write("\nUPDATE vwПозицииСчетовНаПредоплату SET");
			RenderCmdTextSavePositionInsertUpdateParameters(w,ref colpos, ref n, _position);
			w.Write("\nWHERE КодПозицииСчетаНаПредоплату="+_position);
			RenderCmdTextOnError(w);
			if(n==0) w.GetStringBuilder().Length=pos; //отменяем чего записали
			else modifiedCounter+=n;
		}


		void RenderCmdTextSavePositionDelete(StringWriter w, string _position)
		{
			w.Write("\nDELETE vwПозицииСчетовНаПредоплату WHERE КодПозицииСчетаНаПредоплату="+_position);
			RenderCmdTextOnError(w);
			modifiedCounter++;
		}


		void RenderCmdTextSavePositionInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _position)
		{
			SCH.Predoplata.Position pos = new SCH.Predoplata.Position(_position);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter(w,ref colpos,ref n,	"КодДокумента","@id");

			if(pos.IsPropModified("otg"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодСлужебкиНаОтгрузку",pos._OTG);
			if(pos.IsPropModified("resource"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодРесурса",pos._Resource);
			if(pos.IsPropModified("resourcetext"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Ресурс",pos._ResourceText,"st");
			if(pos.IsPropModified("resourcetextlat"))	RenderCmdTextParameter(w,ref colpos,ref n,	"РесурсЛат",pos._ResourceTextLat,"st");
			if(pos.IsPropModified("kolichestvo"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Количество",pos._Kolichestvo);
			if(pos.IsPropModified("unit"))				RenderCmdTextParameter(w,ref colpos,ref n,	"КодЕдиницыИзмерения",pos._Unit);
			if(pos.IsPropModified("costoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"ЦенаБезНДС",pos._CostOutNDS);
			if(pos.IsPropModified("stavkands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"КодСтавкиНДС",pos._StavkaNDS);
			if(pos.IsPropModified("summands"))			RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаНДС",pos._SummaNDS);
			if(pos.IsPropModified("summaoutnds"))		RenderCmdTextParameter(w,ref colpos,ref n,	"СуммаБезНДС",pos._SummaOutNDS);
			if(pos.IsPropModified("vsego"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Всего",pos._Vsego);
			if(pos.IsPropModified("order"))				RenderCmdTextParameter(w,ref colpos,ref n,	"Порядок",pos._Order);

			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee);	//добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");		//добавляем всегда

			n-=3;
		}


		#endregion

		public InvoiceProformaDocument( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._InvoiceProforma;
		}
	}
}
