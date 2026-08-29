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
    public partial class WeatherFrom : Form
    {
        public static int DayNum = 0;

        public WeatherFrom()
        {
            InitializeComponent();
            wSelectData(true, false, false, false, false, false, false, false, false);
            DaySet();
            if ((DayNum + 1) != GCLASS.gWeatherNum)
            {
                GCLASS.gWeatherNumber = false;
                SetWeatherData(DayNum);
            }
            else
            {
                GCLASS.gWeatherNumber = true;
            }
        }

        public static void DaySet()
        {
            int i = 0;
            for (i = 0; i < GCLASS.gWeatherNum; i++)
            {
                if (GCLASS.gWeather_Data[i].Day == Convert.ToInt32(System.DateTime.Now.AddDays(GCLASS.gDays).Day.ToString()))
                {
                    DayNum = i;
                    break;
                }
            }
        }

        public void SetWeatherData(int Num)
        {
            MainForm w1 = new MainForm();
            label_Days.Text = System.DateTime.Now.AddDays(GCLASS.gDays).ToString("yyyy") + "년 " + System.DateTime.Now.AddDays(GCLASS.gDays).ToString("MM") 
                + "월 " + System.DateTime.Now.AddDays(GCLASS.gDays).ToString("dd") + "일";

            label_Weather_Temp.Text = GCLASS.gWeather_Data[Num].Temp.ToString("N1");

            if (GCLASS.gWeather_Data[Num].TempMin < -50.0)
                label_Weather_TempMin.Text = "  - ";
            else
                label_Weather_TempMin.Text = GCLASS.gWeather_Data[Num].TempMin.ToString("N1");

            if (GCLASS.gWeather_Data[Num].TempMax < -50.0)
                label_Weather_TempMax.Text = "  - ";
            else
                label_Weather_TempMax.Text = GCLASS.gWeather_Data[Num].TempMax.ToString("N1");

            label_Weather_Humi.Text = GCLASS.gWeather_Data[Num].Humi.ToString("N1");
            label_Weather_Rain.Text = GCLASS.gWeather_Data[Num].Rain.ToString("N1");

            //label_Weather_Cloud.Text = w1.WeatherText(GCLASS.gWeather_Data[Num].Cloud);

            label_Weather_WS.Text = GCLASS.gWeather_Data[Num].WS.ToString("N1");
            label_Weather_WD.Text = SensorControl.WDText(GCLASS.gWeather_Data[Num].WD);
        }

        public void wSelectData(bool Btn1, bool Btn2, bool Btn3, bool Btn4, bool Btn5, bool Btn6, bool Btn7, bool Btn8, bool Btn9)
        {
            if (Btn1){
                label_0H.ForeColor = Color.Black; label_0H.BackColor = Color.White;
            }else{
                label_0H.ForeColor = Color.White; label_0H.BackColor = Color.Transparent;
            }

            if (Btn2){
                label_3H.ForeColor = Color.Black; label_3H.BackColor = Color.White;
            }else{
                label_3H.ForeColor = Color.White; label_3H.BackColor = Color.Transparent;
            }

            if (Btn3){
                label_6H.ForeColor = Color.Black; label_6H.BackColor = Color.White;
            }else{
                label_6H.ForeColor = Color.White; label_6H.BackColor = Color.Transparent;
            }

            if (Btn4){
                label_9H.ForeColor = Color.Black; label_9H.BackColor = Color.White;
            }else{
                label_9H.ForeColor = Color.White; label_9H.BackColor = Color.Transparent;
            }

            if (Btn5){
                label_12H.ForeColor = Color.Black; label_12H.BackColor = Color.White;
            }else{
                label_12H.ForeColor = Color.White; label_12H.BackColor = Color.Transparent;
            }

            if (Btn6){
                label_15H.ForeColor = Color.Black; label_15H.BackColor = Color.White;
            }else{
                label_15H.ForeColor = Color.White; label_15H.BackColor = Color.Transparent;
            }

            if (Btn7){
                label_18H.ForeColor = Color.Black; label_18H.BackColor = Color.White;
            }else{
                label_18H.ForeColor = Color.White; label_18H.BackColor = Color.Transparent;
            }

            if (Btn8){
                label_21H.ForeColor = Color.Black; label_21H.BackColor = Color.White;
            }else{
                label_21H.ForeColor = Color.White; label_21H.BackColor = Color.Transparent;
            }

            if (Btn9){
                label_24H.ForeColor = Color.Black; label_24H.BackColor = Color.White;
            }else{
                label_24H.ForeColor = Color.White; label_24H.BackColor = Color.Transparent;
            }
        }

        private void label_0H_Click(object sender, EventArgs e)
        {
            wSelectData(true, false, false, false, false, false, false, false, false);
            SetWeatherData(DayNum);
        }

        private void label_3H_Click(object sender, EventArgs e)
        {
            wSelectData(false, true, false, false, false, false, false, false, false);
            SetWeatherData(DayNum + 1);
        }

        private void label_6H_Click(object sender, EventArgs e)
        {
            wSelectData(false, false, true, false, false, false, false, false, false);
            SetWeatherData(DayNum + 2);
        }

        private void label_9H_Click(object sender, EventArgs e)
        {
            wSelectData(false, false, false, true, false, false, false, false, false);
            SetWeatherData(DayNum + 3);
        }

        private void label_12H_Click(object sender, EventArgs e)
        {
            wSelectData(false, false, false, false, true, false, false, false, false);
            SetWeatherData(DayNum + 4);
        }

        private void label_15H_Click(object sender, EventArgs e)
        {
            wSelectData(false, false, false, false, false, true, false, false, false);
            SetWeatherData(DayNum + 5);
        }

        private void label_18H_Click(object sender, EventArgs e)
        {
            wSelectData(false, false, false, false, false, false, true, false, false);
            SetWeatherData(DayNum + 6);
        }

        private void label_21H_Click(object sender, EventArgs e)
        {
            wSelectData(false, false, false, false, false, false, false, true, false);
            SetWeatherData(DayNum + 7);
        }

        private void label_24H_Click(object sender, EventArgs e)
        {
            wSelectData(false, false, false, false, false, false, false, false, true);
            SetWeatherData(DayNum + 8);
        }
    }
}
