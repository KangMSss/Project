using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Farming
{
    class DataCheck
    {
        public static Boolean setDataCheck(object nData)
        {
            Boolean rtnData = true;

            if (nData == null)
                rtnData = false;

            return rtnData;
        }
    }
}
