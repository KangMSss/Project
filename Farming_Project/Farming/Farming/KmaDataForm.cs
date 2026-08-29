using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Drawing.Drawing2D;
using System.Xml;

namespace Farming
{
    public partial class KmaDataForm : Form
    {
        public KmaDataForm()
        {
            InitializeComponent();
        }
        private Color SetBackgroundColor(int gradient)
        {
            if (gradient == 0)
                return Color.FromArgb(7, 17, 29);
            else return Color.FromArgb(39, 90, 159);

        }

        private void kamForm_Gradient(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            LinearGradientMode lgMode = LinearGradientMode.Horizontal;
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                SetBackgroundColor(1), SetBackgroundColor(0), lgMode);
            g.FillRectangle(brush, this.ClientRectangle);
        }

        private void ClearLvKma()
        {
            for (int i = 0; i < this.lvKma.Items.Count; i++)
            {
                for (int j = 0; j < this.lvKma.Items[i].SubItems.Count; j++)
                    this.lvKma.Items[i].SubItems[j].Text = "";
            }
        }

        private void ShowKmaList()
        {
            int itemIdx = 0, subItemIdx = 0;
            int first = 0;
            double ws = 0.0;

            DateTime time = DateTime.Now;

            for (int i = 0; i < XMLCLASS.dayList.Count; i++)
            {
                if (XMLCLASS.dayList[i].InnerText == "0")
                {
                    if (first == 0)
                    {
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "오늘(" + time.Month.ToString() + "월 " + time.Day.ToString() + "일)";
                        first++;
                    }
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.hourList[i].InnerText + "시";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.weatherList[i].InnerText;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMaxList[i].InnerText) > 100.0 || double.Parse(XMLCLASS.tempMaxList[i].InnerText) < -100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMaxList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMinList[i].InnerText) < -100.0 || double.Parse(XMLCLASS.tempMinList[i].InnerText) > 100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMinList[i].InnerText + " ℃";

                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.rainList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.humiList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.wdList[i].InnerText + "풍";
                    ws = double.Parse(XMLCLASS.wsList[i].InnerText);
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = String.Format("{0:0.0} m/s", ws);  //XMLCLASS.wsList[i].InnerText;
                    itemIdx++;
                    subItemIdx = 1;
                }
                else if(XMLCLASS.dayList[i].InnerText == "1")
                {
                    if (first == 1)
                    {
                        subItemIdx = 0;
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "내일(" + time.Month.ToString() + "월 " + (time.Day + 1).ToString() + "일)";
                        first++;
                    }
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.hourList[i].InnerText + "시"; ;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.weatherList[i].InnerText;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMaxList[i].InnerText) > 100.0 || double.Parse(XMLCLASS.tempMaxList[i].InnerText) < -100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMaxList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMinList[i].InnerText) < -100.0 || double.Parse(XMLCLASS.tempMinList[i].InnerText) > 100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMinList[i].InnerText + " ℃";

                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.rainList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.humiList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.wdList[i].InnerText + "풍"; ;
                    ws = double.Parse(XMLCLASS.wsList[i].InnerText);
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = String.Format("{0:0.0} m/s", ws);  //XMLCLASS.wsList[i].InnerText;
                    itemIdx++;
                    subItemIdx = 1;
                }
                else if (XMLCLASS.dayList[i].InnerText == "2")
                {
                    if (first == 2)
                    {
                        subItemIdx = 0;
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "모래(" + time.Month.ToString() + "월 " + (time.Day + 2).ToString() + "일)";
                        first++;
                    }
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.hourList[i].InnerText + "시"; ;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.weatherList[i].InnerText;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMaxList[i].InnerText) > 100.0 || double.Parse(XMLCLASS.tempMaxList[i].InnerText) < -100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMaxList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMinList[i].InnerText) < -100.0 || double.Parse(XMLCLASS.tempMinList[i].InnerText) > 100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMinList[i].InnerText + " ℃";

                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.rainList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.humiList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.wdList[i].InnerText + "풍";
                    ws = double.Parse(XMLCLASS.wsList[i].InnerText);
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = String.Format("{0:0.0} m/s", ws);  //XMLCLASS.wsList[i].InnerText;
                    itemIdx++;
                    subItemIdx = 1;
                }
            }
        }

        private void KmaDataForm_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            ClearLvKma();
            ShowKmaList();
        }

        private void listView1_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();
        }

        private void listView1_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            this.Dispose();
            this.Close();
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();

        }

        private void lvKma_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
