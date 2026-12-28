using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment
{
	public interface IRWDocument
	{
		string _GOPerson { get; set; }

		string _GPPerson { get; set; }

		string _GOPersonWesel { get; set; }

		string _GPPersonWesel { get; set; }

		string _GOPersonData { get; set; }

		string _GPPersonData { get; set; }

		string _GOPersonNote { get; set; }

		string _GPPersonNote { get; set; }

		string _Resource { get; set; }

		string _UnitR { get; set; }

		string _UnitEx { get; set; }

		DeliveryPosition[] NS { get; }

		string _NS { get; set; }

		string _Type { get; }

		string _Date { get; set; }
	}
}