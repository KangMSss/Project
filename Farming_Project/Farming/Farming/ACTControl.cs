using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Farming
{
    class ACTControl
    {
        public static string ContrlName(int SensorType)
        {
            string rtnUnit = "";
            if (SensorType == 1)
                rtnUnit = "환풍기";
            else if (SensorType == 2)
                rtnUnit = "관수";
            else if (SensorType == 3)
                rtnUnit = "천창";
            else if (SensorType == 4)
                rtnUnit = "측창";
            else if (SensorType == 5)
                rtnUnit = "난방";
            else if (SensorType == 6)
                rtnUnit = "커튼";
            else if (SensorType == 7)
                rtnUnit = "광원";
            else if (SensorType == 8)
                rtnUnit = "Co2";
            else if (SensorType == 9)
                rtnUnit = "제습";
            else if (SensorType == 10)
                rtnUnit = "양액";
            else if (SensorType == 11)
                rtnUnit = "냉방";
            else if (SensorType == 12)
                rtnUnit = "가습";

            return rtnUnit;
        }

    }
}
