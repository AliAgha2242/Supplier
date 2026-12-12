using Suppliers.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Suppliers.ModelViews
{
    public class TaminkonandehForooshDarkhast_VM
    {

        public decimal VahedeTejariSN { get; set; }
        public string VahedeTejariDs { get; set; }
        public string KalaNo { get; set; }

        public string KalaDs { get; set; }
        public int TedadDarkhast { get; set; }
        public int Mojoudi { get; set; }
        public DateTime InsertTime { get; set; }
        public string ShamsiDate
        {
            get
            {
                return Utils.getShamsiDate(InsertTime);
            }
        }



    }
}
