using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Runtime.InteropServices;
//마우스 포인


namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        string Weather = "";
        string strConn = "Server=flyup.synology.me;database=flyupdb;uid=flyupdb;pwd=emoth2013";
        MySqlConnection DBconn;

        public Form1()
        {
            InitializeComponent();
            ListSet();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            System.Xml.XmlDocument xDoc = new System.Xml.XmlDocument();
            int i = 0, dayNum = 0;
            double d = 0.0;
            string date = "";
            string insertData = "insert into tb_weather values(";
            try
            {
                xDoc.Load("http://www.kma.go.kr/wid/queryDFSRSS.jsp?zone=4127361000");
            }
            catch
            {

            }

            System.Xml.XmlNodeList hourList = xDoc.GetElementsByTagName("hour");
            System.Xml.XmlNodeList dayList = xDoc.GetElementsByTagName("day");
            System.Xml.XmlNodeList tempList = xDoc.GetElementsByTagName("temp");
            System.Xml.XmlNodeList tempMaxList = xDoc.GetElementsByTagName("tmx");
            System.Xml.XmlNodeList tempMinList = xDoc.GetElementsByTagName("tmn");
            System.Xml.XmlNodeList weatherList = xDoc.GetElementsByTagName("sky");
            System.Xml.XmlNodeList WindSpeed = xDoc.GetElementsByTagName("ws");
            System.Xml.XmlNodeList SnowRainList = xDoc.GetElementsByTagName("s12");
            System.Xml.XmlNodeList RainList = xDoc.GetElementsByTagName("r12");
            System.Xml.XmlNodeList HumiList = xDoc.GetElementsByTagName("reh");
            System.Xml.XmlNodeList WindDir = xDoc.GetElementsByTagName("wdEn");

            Weather = "   = 대부도 날씨 = \r";
            for (i = 0; i < hourList.Count; i++)
            {
                Weather += "\n\r";
                Weather += hourList[i].InnerText + "시 : ";
                Weather += " ( 온도 : " + tempList[i].InnerText + "℃) ";
                Weather += " ( 온도 Min : " + tempMinList[i].InnerText + "℃ )";
                Weather += " ( 온도 Max : " + tempMaxList[i].InnerText + "℃ )";
                Weather += " ( 습도 : " + HumiList[i].InnerText + "% )";
                Weather += " ( 강수량 : " + RainList[i].InnerText + "mm )";
                Weather += " ( 적설량 : " + SnowRainList[i].InnerText + "mm )";
                Weather += " ( 구름량 : " + weatherList[i].InnerText + " )";
                d = Convert.ToDouble(WindSpeed[i].InnerText);
                Weather += " ( 풍속 : " + d.ToString("N1") + "m/s )";
                Weather += " ( 풍향 : " + WindDir[i].InnerText + " )";

                dayNum = Convert.ToInt32(dayList[i].InnerText);
                if(dayNum == 0)
                    if(hourList[i].InnerText != "24")
                        date = System.DateTime.Now.ToString("yyyy") + "-" + System.DateTime.Now.ToString("MM") + "-" + System.DateTime.Now.ToString("dd") + " " + hourList[i].InnerText + ":00:00";
                    else
                        date = System.DateTime.Now.AddDays(1).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(1).ToString("MM") + "-" + System.DateTime.Now.AddDays(1).ToString("dd") + " 00:00:00";
                else if (dayNum == 1)
                    if (hourList[i].InnerText != "24")
                        date = System.DateTime.Now.AddDays(1).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(1).ToString("MM") + "-" + System.DateTime.Now.AddDays(1).ToString("dd") + " " + hourList[i].InnerText + ":00:00";
                    else
                        date = System.DateTime.Now.AddDays(2).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(2).ToString("MM") + "-" + System.DateTime.Now.AddDays(2).ToString("dd") + " 00:00:00";    
                else
                    if (hourList[i].InnerText != "24")
                        date = System.DateTime.Now.AddDays(2).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(2).ToString("MM") + "-" + System.DateTime.Now.AddDays(2).ToString("dd") + " " + hourList[i].InnerText + ":00:00";
                    else
                        date = System.DateTime.Now.AddDays(3).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(3).ToString("MM") + "-" + System.DateTime.Now.AddDays(3).ToString("dd") + " 00:00:00";

                Weather += date + "\r";

                insertData += (i + 1) + "," + tempList[i].InnerText + "," + tempMinList[i].InnerText + "," + tempMaxList[i].InnerText + "," + HumiList[i].InnerText + ","
                    + RainList[i].InnerText + "," + SnowRainList[i].InnerText + "," + weatherList[i].InnerText + "," + d.ToString("N1") + ",'" + WindDir[i].InnerText + "',"
                    + "'" + date + "');";

                insertDB(insertData);
                insertData = "insert into tb_weather values(";
            }

            textBox.Text = Weather;
            Weather += "\n\r";

            int hap = Db.indexNum(10, 21);
            //textBox.Text += hap.ToString();
        }

        public void insertDB(string DB_insert)
        {
            DBconn = new MySqlConnection(strConn);
            DBconn.Open();
            MySqlCommand cmd = new MySqlCommand(DB_insert, DBconn);
            cmd.ExecuteNonQuery();
            DBconn.Close();
        }

        [DllImport("user32")]
        public static extern IntPtr SetCapture(IntPtr hWnd);

        [DllImport("user32")]
        public static extern bool ReleaseCapture();

        bool bDrag;
        Point startPos;
        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && bDrag == false)
            {
                startPos.X = button2.Location.X;
                startPos.Y = button2.Location.Y;

                SetCapture(Handle);
                bDrag = true;
            }
        }

        private void button2_MouseMove(object sender, MouseEventArgs e)
        {
            int btnX = 0, btnY = 0;
            if (e.Button == MouseButtons.Left && bDrag == true)
            {
                btnX += button2.Location.X;
                btnY += button2.Location.Y;
                button2.Location = new Point(btnX, btnY);
            }
        }

        private void button2_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && bDrag == true)
            {
                ReleaseCapture();
                bDrag = false;
            }
        }

        public void ListSet()
        {
            string[] setData = new string[10];
            ListViewItem Litem;
            int i = 0, j = 0;
            for (i = 0; i < 3; i++)
            {
                for(j = 0; j < 3; j++)
                    setData[j] = "test_" + (i + 1 + j);

                Litem = new ListViewItem(setData);
                listView1.Items.Add(Litem);
            }

            
            //listView1.Items.Add();
        }
    } 
}
