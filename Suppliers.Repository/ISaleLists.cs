using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Suppliers.Repository
{
    public interface ISaleLists<T> 
    {
        List<T> listByCalculatedeSum(ref List<T> list);
    }
}
