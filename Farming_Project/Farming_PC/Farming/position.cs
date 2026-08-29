using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Farming
{
    public partial class position : Form
    {
        public position()
        {
            InitializeComponent();
            PositionSet();
        }

        private void PositionSet()
        {
            Label PosSet;
            int PosNum = 0;

            for (int i = 1; i < 36; i++)
            {
                PosSet = Controls.Find("labelTxt" + (i).ToString(), true)[0] as Label;

                if (GCLASS.gSensorNode_Data[PosNum].NODE_ID == i)
                {
                    PosSet.Text = "센서노드\n\r" + i;
                    PosSet.ForeColor = Color.White;
                    PosSet.BackColor = Color.RoyalBlue;

                    for (int j = 0; j < GCLASS.gSensorNode_Data[PosNum].NODE_NUM; j++)
                    {
                        if(GCLASS.gSensorNode_Data[PosNum].Sensor_Set_USE[j] == 1)
                            if (GCLASS.gSensorNode_Data[PosNum].Sensor_Value[j] < GCLASS.gSensorNode_Data[PosNum].Sensor_Min[j] || GCLASS.gSensorNode_Data[PosNum].Sensor_Value[j] > GCLASS.gSensorNode_Data[PosNum].Sensor_Max[j])
                                PosSet.BackColor = Color.DarkRed;
                    }
                    PosNum++;
                }
            }
        }

        private void labelTxt2_Click(object sender, EventArgs e)
        {

        }
    }
}
