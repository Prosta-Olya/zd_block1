using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd
{
    // Класс-потомок
    public class RoadCoverWithGrip : RoadCover
    {
        public double P { get; set; }

        public RoadCoverWithGrip(string type, double area, double coeff, double p) : base(type, area, coeff)
        {
            P = p;
        }
        public override double GetQ()
        {
            double q = base.GetQ();

            if (P < 0) return 0;

            if (P <= 10)
            {
                q = q * 1.1 + P * 9;
            }
            else
            {
                q = q * 1.3 + P * 10;
            }

            return q;
        }

        public override bool IsValid()
        {
            if (base.IsValid() && P >= 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
