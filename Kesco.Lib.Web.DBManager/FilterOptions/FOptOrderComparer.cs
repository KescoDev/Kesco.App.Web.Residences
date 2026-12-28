using System.Collections;

namespace Kesco.Lib.Web.DBManager
{
	internal class FOptOrderComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			FOpt _x = (FOpt) x;
			FOpt _y = (FOpt) y;
			int xv = _x.Order;
			int yv = _y.Order;
			if (_x.Enabled) xv -= _x.Fixed ? 2000 : 1000;
			if (_y.Enabled) yv -= _y.Fixed ? 2000 : 1000;
			return xv - yv;
		}
	}
}