namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class ShipmentRenderer : EntityRenderer
	{
		public ShipmentRenderer()
		{
			url = Env.DocsParameters[ "shipment_form" ];
		}
	}
}