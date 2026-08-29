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
    public partial class SensorSet : Form
    {
        double set_Min = 0, set_Max = 0;
        int Control_Value = 20;
        static public int setData = 0;
        string updateData = "";

        public SensorSet()
        {
            InitializeComponent();

            if (setData == CONST.MSG.SENSOR_MIN_SELECT || setData == CONST.MSG.SENSOR_MAX_SELECT)
                SensotSetting();
            else
                ControlSetting();
        }

        public void SensotSetting()
        {
            if (GCLASS.gSensorNode_Data[0].Sensor_Set_USE[0] != 0)
            {
                set_Min = GCLASS.gSensorNode_Data[0].Sensor_Min[0];
                set_Max = GCLASS.gSensorNode_Data[0].Sensor_Max[0];

                label_MIN.Text = set_Min.ToString("N1");
                label_MAX.Text = set_Max.ToString("N1");
            }
            else
            {
                set_Min = 20.0;
                set_Max = 25.0;

                label_MIN.Text = set_Min.ToString("N1");
                label_MAX.Text = set_Max.ToString("N1");
            }
            label_MIN.ForeColor = Color.Yellow;
        }

        public void ControlSetting()
        {
            this.BackgroundImage = Properties.Resources.Control_bg_;
            label_Control.Visible = true;

            if (setData == CONST.MSG.CONTROL_SELECT_RANGE)
                label_Control.Text = Control_Value.ToString();
            else
                label_Control.Text = "정지";
        }

        private void label_UP_Click(object sender, EventArgs e)
        {
            label_UP.ForeColor = Color.White;
            if (setData == CONST.MSG.SENSOR_MIN_SELECT)
            {
                if(set_Min != 40)
                    set_Min += 0.5;

                label_MIN.Text = set_Min.ToString("N1");
            }
            else if (setData == CONST.MSG.SENSOR_MAX_SELECT)
            {
                if (set_Max != 40)
                    set_Max += 0.5;

                label_MAX.Text = set_Max.ToString("N1");
            }
            else if (setData == CONST.MSG.CONTROL_SELECT)
            {
                label_Control.Text = "가동";
            }
            else if (setData == CONST.MSG.CONTROL_SELECT_RANGE)
            {
                if (Control_Value != 100)
                    Control_Value += 10;

                label_Control.Text = Control_Value.ToString();
            }
        }

        private void label_DOWN_Click(object sender, EventArgs e)
        {
            label_DOWN.ForeColor = Color.White;
            if (setData == CONST.MSG.SENSOR_MIN_SELECT)
            {
                if (set_Min != 0)
                    set_Min -= 0.5;

                label_MIN.Text = set_Min.ToString("N1");
            }
            else if (setData == CONST.MSG.SENSOR_MAX_SELECT)
            {
                if (set_Max != 0)
                    set_Max -= 0.5;

                label_MAX.Text = set_Max.ToString("N1");
            }
            else if (setData == CONST.MSG.CONTROL_SELECT)
            {
                label_Control.Text = "정지";
            }
            else if (setData == CONST.MSG.CONTROL_SELECT_RANGE)
            {
                if (Control_Value != 0)
                    Control_Value -= 10;

                label_Control.Text = Control_Value.ToString();
            }
        }

        private void label_UP_MouseDown(object sender, MouseEventArgs e)
        {
            label_UP.ForeColor = Color.RoyalBlue;
        }

        private void label_DOWN_MouseDown(object sender, MouseEventArgs e)
        {
            label_DOWN.ForeColor = Color.RoyalBlue;
        }

        private void label_MIN_Click(object sender, EventArgs e)
        {
            setData = CONST.MSG.SENSOR_MIN_SELECT;
            label_MIN.ForeColor = Color.Yellow;
            label_MAX.ForeColor = Color.White;
        }

        private void label_MAX_Click(object sender, EventArgs e)
        {
            setData = CONST.MSG.SENSOR_MAX_SELECT;
            label_MIN.ForeColor = Color.White;
            label_MAX.ForeColor = Color.Yellow;
        }

        private void label_setting_Click(object sender, EventArgs e)
        {

            this.Close();
        }
    }
}
