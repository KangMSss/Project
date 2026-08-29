using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.UserInterface;
using System.Threading;
using System.IO;
using System.IO.Ports;


namespace AutoAling
{
    public partial class Form1 : Form
    {
        VideoCapture m_video;
        Mat frame = new Mat();
        Mat Matrix;
        Mat imageChange = new Mat();

        SerialPort m_SR_Vaccum = new SerialPort();
        SerialPort m_SR_TestBoard = new SerialPort();
        Boolean m_BoolVaccum = false;
        Boolean m_BoolTestBoard = false;
        string PortsVaccum = "COM5";

        Boolean m_BoolAutoStart = false;

        double ComparePercnetV2 = 0.0;

        double angles = 0.0;

        int brights = 0;

        Boolean sobleBool = false;
        Boolean SetZero = false;
        Boolean n_Ocal = false;

        Mat blur = new Mat();

        int X_TOP_LEFT, X_TOP_RIGHT;
        int X_LEFY, X_RIGHT;
        int Y_LR_TOP, Y_LR_BOTTOM;
        int Y_TOP, Y_BOTTOM;
        int Center_X, Conter_Y;
        int XY_Height, XY_Width;

        int Rect1_X_TOP_LEFT, Rect1_X_TOP_RIGHT;
        int Rect1_Y_TOP, Rect1_Y_BOTTOM;

        int Rect2_X_TOP_LEFT, Rect2_X_TOP_RIGHT;
        int Rect2_Y_TOP, Rect2_Y_BOTTOM;

        double ColorCompareCount = 0.0;
        double ColorCompareTrue = 0.0;
        double ComparePercnet;

        int ColorCompaerRED = 0;
        int ColorCompaerBLUE = 0;
        int ColorCompaerGREEN = 0;

        int lenght_W = 640;
        int lenght_H = 480;

        Boolean b_RectValue = false;

        int n_Rect1_X = 80;
        int n_Rect1_Y = 200;

        int n_RectMove1_X = 0;
        int n_RectMove1_Y = 0;

        int n_Rect2_X = 230;
        int n_Rect2_Y = 200;

        COLOR_VALUE_t[,] m_ColorValue = new COLOR_VALUE_t[1000,1000];
        COLOR_VALUE_t[,] m_RectColorValue = new COLOR_VALUE_t[1000, 1000];

        int cp_Rect1_X_TOP_LEFT, cp_Rect1_X_TOP_RIGHT;
        int cp_Rect1_Y_TOP, cp_Rect1_Y_BOTTOM;

        int cp_Rect2_X_TOP_LEFT, cp_Rect2_X_TOP_RIGHT;
        int cp_Rect2_Y_TOP, cp_Rect2_Y_BOTTOM;

        int cp_Rect1_X = 0;
        int cp_Rect1_Y = 0;

        int cp_Rect2_X = 0;
        int cp_Rect2_Y = 0;

        public struct COLOR_VALUE_t
        {
            public int Red;
            public int Blue;
            public int Green;
        };

        public Form1()
        {
            InitializeComponent();

            // CamStart();
            ClassRobot.ConnectFAS(1,1);
            GetModelList();
            GetSerialPort();
        }

        public void GetSerialPort()
        {
            string strLine;
            string[] strData;
            int nums = 0;

            StreamReader srTxt = new StreamReader(System.Windows.Forms.Application.StartupPath + "\\SerialPortSet.txt");
            while ((strLine = srTxt.ReadLine()) != null)
            {
                strData = strLine.Split(':');

                switch(nums)
                {
                    case 0:
                        nums++;
                        label_PortRobot.Text = strData[1];
                        string[] PortNum = label_PortRobot.Text.Split('M');

                        ClassCont.m_nPort_X = byte.Parse(PortNum[1]);
                        break;
                    case 1:
                        nums++;
                        label_PortVacuum.Text = strData[1];
                        break;
                    case 2:
                        label_PortTestboard.Text = strData[1];
                        break;
                }
            }

            srTxt.Close();
        }
        
        public void GetModelList()
        {
            System.IO.DirectoryInfo dirPath = new System.IO.DirectoryInfo( System.Windows.Forms.Application.StartupPath + "\\ModelList");
            string[] filenames;
            string[] viewData = new string[10];
            ListViewItem Litem;

            listView_List.Items.Clear();
            foreach (System.IO.FileInfo file in dirPath.GetFiles())
            {
                filenames = file.Name.Split('.');
                viewData[0] = filenames[0];

                Litem = new ListViewItem(viewData);
                listView_List.Items.Add(Litem);
                listView_List.Items[listView_List.Items.Count - 1].EnsureVisible();
            }
        }

        public void CamStart()
        {
            try
            {
                m_video = new VideoCapture(1);
                frame = new Mat();

                m_video.FrameWidth = lenght_W;
                m_video.FrameHeight = lenght_H;

                timer_cam.Start();
                groupBox_CAMset.Enabled = true;
            }
            catch
            {

            }
        }

        private void timer_cam_Tick(object sender, EventArgs e)
        {
            try 
            {
                if (m_video.IsOpened())
                {
                    m_video.Read(frame);
                    if (!sobleBool)
                    {
                        pictureBoxIpl.ImageIpl = frame;
                        //pictureBoxIpl_2.ImageIpl = SetMatrix(frame);
                    }
                    else
                    {
                        Cv2.GaussianBlur(frame, blur, new OpenCvSharp.Size(3, 3), 1, 0, BorderTypes.Default);

                        if (radioButton_Scharr.Checked)
                        {
                            Cv2.Scharr(blur, imageChange, MatType.CV_32F, 1, 0, scale: 1, delta: 0, BorderTypes.Default);
                            imageChange.ConvertTo(imageChange, MatType.CV_8UC1);
                        }
                        else if (radioButton_Sobel.Checked)
                        {
                            Cv2.Sobel(blur, imageChange, MatType.CV_32F, 1, 0, ksize: 3, scale: 1, delta: 0, BorderTypes.Default);
                            imageChange.ConvertTo(imageChange, MatType.CV_8UC1);
                        }
                        else if (radioButton_laplacian.Checked)
                        {
                            Cv2.Laplacian(blur, imageChange, MatType.CV_32F, ksize: 3, scale: 1, delta: 0, BorderTypes.Default);
                            imageChange.ConvertTo(imageChange, MatType.CV_8UC1);
                        }
                        else if (radioButton_Canny.Checked)
                        {
                            Cv2.Canny(blur, imageChange, 100, 200, 3, true);
                        }
                        else if (radioButton_BK.Checked)
                        {
                            Cv2.CvtColor(frame, blur, ColorConversionCodes.BGR2GRAY);
                            Cv2.Threshold(blur, imageChange, 150, 255, ThresholdTypes.Binary);
                        }

                        pictureBoxIpl.ImageIpl = imageChange;
                        //pictureBoxIpl_2.ImageIpl = SetMatrix(imageChange);
                    }
                }
            }
            catch
            {

            }
        }

        private void button_range_Click(object sender, EventArgs e)
        {
            AreaSetting();
            pictureBoxIpl.Invalidate();
        }

        private void button_angle_Click(object sender, EventArgs e)
        {
            angles = Convert.ToDouble(textBox_angle.Text);
        }

        private void button_video_ANA_Click(object sender, EventArgs e)
        {
            GetCameraPixelData();

            if (radioButton_Plus.Checked)
                SetCameraPixelData();
            else if (radioButton_Lind.Checked)
                SetCameraPixelDataLine();
            else if (radioButton_Line2.Checked)
                SetCameraPixelDataLine2();
            else if (checkBox_Rect.Checked)
                RectImageData(Rect1_X_TOP_LEFT , Rect1_X_TOP_RIGHT, Rect1_Y_TOP, Rect1_Y_BOTTOM , 1);
        }

        private void button_colorSet_Click(object sender, EventArgs e)
        {
            GetCameraPixelData();

            n_Rect1_R = m_ColorValue[n_Rect1_Y, n_Rect1_X].Red - 10;
            n_Rect1_G = m_ColorValue[n_Rect1_Y, n_Rect1_X].Green - 10;
            n_Rect1_B = m_ColorValue[n_Rect1_Y, n_Rect1_X].Blue - 10;

            label_RED.Text = n_Rect1_R.ToString();
            label_GREEN.Text = n_Rect1_G.ToString();
            label_BLUE.Text = n_Rect1_B.ToString();

            /*
            if (!sobleBool)
            {
                GetVideoRGBData(frame);
            }
            else
            {
                GetVideoRGBData(imageChange);
            }
            */
        }

        private void button_CamStart_Click(object sender, EventArgs e)
        {
            CamStart();
        }


        public void OcalButtonSet()
        {
            groupBox_X.Enabled = true;
            groupBox_Y.Enabled = true;
            groupBox_C.Enabled = true;
            groupBox_Z.Enabled = true;
            groupBox_UVW.Enabled = true;
            button_AutoPos_Set.Enabled = true;
            groupBox_Auto.Enabled = true;

            n_Ocal = true;
        }          

        public void InsertMonitorTexxt(string str)
        {
            textBox_Monitor.Text += str + "\r\n";
            textBox_Monitor.Select(textBox_Monitor.Text.Length, 0);
            textBox_Monitor.ScrollToCaret();
        }

        public void AreaSetting()
        {
            XY_Height = Convert.ToInt32(textBox_Height.Text) / 2; //140, 70
            XY_Width = Convert.ToInt32(textBox_Width.Text) / 2; //40 , 20

            Center_X = pictureBox.Size.Width / 2; //320
            Conter_Y = pictureBox.Size.Height / 2; //240

            X_TOP_LEFT = Center_X - XY_Width;//300
            X_TOP_RIGHT = Center_X + XY_Width;//340

            X_LEFY = Center_X - XY_Height;//250
            X_RIGHT = Center_X + XY_Height;//390

            Y_TOP = Conter_Y - XY_Height;//170
            Y_BOTTOM = Conter_Y + XY_Height;//310

            Y_LR_TOP = Conter_Y - XY_Width;//220
            Y_LR_BOTTOM = Conter_Y + XY_Width;//260

            pictureBox_X.Size = new System.Drawing.Size(Convert.ToInt32(textBox_Height.Text), Convert.ToInt32(textBox_Width.Text));
            pictureBox_Y.Size = new System.Drawing.Size(Convert.ToInt32(textBox_Width.Text), Convert.ToInt32(textBox_Height.Text));
            pictureBox_X.Location = new System.Drawing.Point(X_LEFY, Y_LR_TOP);
            pictureBox_Y.Location = new System.Drawing.Point(X_TOP_LEFT, Y_TOP);
        }

        Pen GridLineColor = Pens.Green;
        private void pictureBoxIpl_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GridLineColor = new Pen(Color.Red , 2);

            if(radioButton_Plus.Checked)
            {
                DrawLine(g, X_TOP_LEFT, Y_TOP, X_TOP_LEFT, Y_LR_TOP);
                DrawLine(g, X_TOP_LEFT, Y_LR_TOP, X_LEFY, Y_LR_TOP);
                DrawLine(g, X_LEFY, Y_LR_TOP, X_LEFY, Y_LR_BOTTOM);
                DrawLine(g, X_LEFY, Y_LR_BOTTOM, X_TOP_LEFT, Y_LR_BOTTOM);
                DrawLine(g, X_TOP_LEFT, Y_LR_BOTTOM, X_TOP_LEFT, Y_BOTTOM);
                DrawLine(g, X_TOP_LEFT, Y_BOTTOM, X_TOP_RIGHT, Y_BOTTOM);
                DrawLine(g, X_TOP_RIGHT, Y_BOTTOM, X_TOP_RIGHT, Y_LR_BOTTOM);
                DrawLine(g, X_TOP_RIGHT, Y_LR_BOTTOM, X_RIGHT, Y_LR_BOTTOM);
                DrawLine(g, X_RIGHT, Y_LR_BOTTOM, X_RIGHT, Y_LR_TOP);
                DrawLine(g, X_RIGHT, Y_LR_TOP, X_TOP_RIGHT, Y_LR_TOP);
                DrawLine(g, X_TOP_RIGHT, Y_LR_TOP, X_TOP_RIGHT, Y_TOP);
                DrawLine(g, X_TOP_RIGHT, Y_TOP, X_TOP_LEFT, Y_TOP);

                if (checkBoxRange.Checked)
                {
                    pictureBox_X.Visible = true;
                    pictureBox_Y.Visible = true;
                }
            }
            else if (radioButton_Lind.Checked)
            {
                DrawLine(g, X_TOP_LEFT, Y_TOP, X_TOP_LEFT, Y_BOTTOM);//
                DrawLine(g, X_TOP_LEFT, Y_BOTTOM, X_TOP_RIGHT, Y_BOTTOM);//
                DrawLine(g, X_TOP_RIGHT, Y_BOTTOM, X_TOP_RIGHT, Y_TOP);
                DrawLine(g, X_TOP_RIGHT, Y_TOP, X_TOP_LEFT, Y_TOP);
                if (checkBoxRange.Checked)
                {
                    pictureBox_X.Visible = false;
                    pictureBox_Y.Visible = true;
                }
            }
            else if (radioButton_Line2.Checked)
            {
                DrawLine(g, X_LEFY, Y_LR_TOP, X_LEFY, Y_LR_BOTTOM);//
                DrawLine(g, X_LEFY, Y_LR_BOTTOM, X_RIGHT, Y_LR_BOTTOM);//
                DrawLine(g, X_RIGHT, Y_LR_BOTTOM, X_RIGHT, Y_LR_TOP);//
                DrawLine(g, X_RIGHT, Y_LR_TOP, X_LEFY, Y_LR_TOP);//
                if (checkBoxRange.Checked)
                {
                    pictureBox_X.Visible = true;
                    pictureBox_Y.Visible = false;
                }
            }
            else if (checkBox_Rect.Checked)
            {
                DrawLine(g, Rect1_X_TOP_LEFT, Rect1_Y_TOP, Rect1_X_TOP_LEFT, Rect1_Y_BOTTOM);//
                DrawLine(g, Rect1_X_TOP_LEFT, Rect1_Y_BOTTOM, Rect1_X_TOP_RIGHT, Rect1_Y_BOTTOM);//
                DrawLine(g, Rect1_X_TOP_RIGHT, Rect1_Y_BOTTOM, Rect1_X_TOP_RIGHT, Rect1_Y_TOP);//
                DrawLine(g, Rect1_X_TOP_RIGHT, Rect1_Y_TOP, Rect1_X_TOP_LEFT, Rect1_Y_TOP);//

                DrawLine(g, Rect2_X_TOP_LEFT, Rect2_Y_TOP, Rect2_X_TOP_LEFT, Rect2_Y_BOTTOM);//
                DrawLine(g, Rect2_X_TOP_LEFT, Rect2_Y_BOTTOM, Rect2_X_TOP_RIGHT, Rect2_Y_BOTTOM);//
                DrawLine(g, Rect2_X_TOP_RIGHT, Rect2_Y_BOTTOM, Rect2_X_TOP_RIGHT, Rect2_Y_TOP);//
                DrawLine(g, Rect2_X_TOP_RIGHT, Rect2_Y_TOP, Rect2_X_TOP_LEFT, Rect2_Y_TOP);//

                pictureBox_X.Visible = false;
                pictureBox_Y.Visible = false;
            }
        }

        public void DrawLine(Graphics gs, int start_x, int start_y, int end_x, int end_y)
        {
            PointF startLinePoint = new PointF(start_x, start_y);
            PointF endLinePoint = new PointF(end_x, end_y);
            gs.DrawLine(GridLineColor, startLinePoint, endLinePoint);
        }

        public void SetCameraPixelData()
        {
            Bitmap testbmp = new Bitmap(Properties.Resources.testimg);
            Color newColor = Color.FromArgb(0, 0, 0);

            for (int i = 0; i < lenght_W; i++)
            {
                for (int j = 0; j < lenght_H; j++)
                {
                    if ((i >= X_LEFY) && (i <= X_RIGHT))
                    {
                        if ((i >= X_TOP_LEFT) && (i <= X_TOP_RIGHT))
                        {
                            if ((j >= Y_TOP) && (j <= Y_BOTTOM))
                            {
                                ColorCompareCount++;
                                if (CompareColorData(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue))
                                {
                                    ColorCompareTrue++;
                                    newColor = SetColorRED_CompTrue(j, i);
                                }
                                else
                                    newColor = SetColorRED(j, i);
                            }
                            else
                            {
                                newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                            }
                        }
                        else
                        {
                            if ((j >= Y_LR_TOP) && (j <= Y_LR_BOTTOM))
                            {
                                ColorCompareCount++;
                                if (CompareColorData(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue))
                                {
                                    ColorCompareTrue++;
                                    newColor = SetColorRED_CompTrue(j, i);
                                }
                                else
                                    newColor = SetColorRED(j, i);
                            }
                            else
                            {
                                if ((j >= Y_TOP) && (j <= Y_LR_TOP))
                                {
                                    if ((i >= X_LEFY) && (i <= X_TOP_LEFT))
                                        newColor = SetColorRED_Out_1(j, i);
                                    else if ((i >= X_TOP_RIGHT) && (i <= X_RIGHT))
                                        newColor = SetColorRED_Out_2(j, i);
                                }
                                else if ((j >= Y_LR_BOTTOM) && (j <= Y_BOTTOM))
                                {
                                    if ((i >= X_LEFY) && (i <= X_TOP_LEFT))
                                        newColor = SetColorRED_Out_3(j, i);
                                    else if ((i >= X_TOP_RIGHT) && (i <= X_RIGHT))
                                        newColor = SetColorRED_Out_4(j, i);
                                }
                                else
                                    newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                            }
                        }
                    }
                    else
                    {
                        newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                    }
                    testbmp.SetPixel(i, j, newColor);
                }
            }

            ComparePercnet = ColorCompareTrue / ColorCompareCount * 100;
            label_Percent.Text = ComparePercnet.ToString("N1") + "%";
            pictureBox.Image = testbmp;

            ColorCompareTrue = 0;
            ColorCompareCount = 0;
            m_ColorValue = new COLOR_VALUE_t[1000, 1000];
        }

        /*
        int cp_Rect1_X_TOP_LEFT, cp_Rect1_X_TOP_RIGHT;
        int cp_Rect1_Y_TOP, cp_Rect1_Y_BOTTOM;

        int cp_Rect2_X_TOP_LEFT, cp_Rect2_X_TOP_RIGHT;
        int cp_Rect2_Y_TOP, cp_Rect2_Y_BOTTOM;

        int cp_Rect1_X = 0;
        int cp_Rect1_Y = 0;

        int cp_Rect2_X = 0;
        int cp_Rect2_Y = 0;

        
        int cp_Rect1_X_TOP_LEFT, cp_Rect1_X_TOP_RIGHT;
        int cp_Rect1_Y_TOP, cp_Rect1_Y_BOTTOM;
         */


        // Boolean 

        public void RectImageData(int x1, int x2, int y1, int y2, int posType)
        {
            int posMin = x2 + y2, posMax = x1 + y1, posNow = 0;
            if(posType == 1)
            {
                for (int x = y1; x < y2; x++)
                {
                    for (int y = x1; y < x2; y++)
                    {
                        if (RectCompareColorData(m_ColorValue[x, y].Red, m_ColorValue[x, y].Green, m_ColorValue[x, y].Blue, 1))
                        {
                            posNow = x + y;

                            if(posMin > posNow)
                            {
                                posMin = posNow;
                                cp_Rect1_X_TOP_LEFT = x;
                                cp_Rect1_Y_TOP = y;
                            }

                            if (posMax < posNow)
                            {
                                posMax = posNow;
                                cp_Rect1_X_TOP_RIGHT = x;
                                cp_Rect1_Y_BOTTOM = y;
                            }
                        }
                    }
                }
            }

            n_RectMove1_Y = cp_Rect1_Y_TOP + ((cp_Rect1_Y_BOTTOM - cp_Rect1_Y_TOP) / 2);
            n_RectMove1_X = cp_Rect1_X_TOP_LEFT + ((cp_Rect1_X_TOP_RIGHT - cp_Rect1_X_TOP_LEFT) / 2);

            InsertMonitorTexxt("Min = " + posMin + ", min x = " + cp_Rect1_X_TOP_LEFT + " , min y = "+ cp_Rect1_Y_TOP + " \r\n" + " Max = " + posMax + ", max x = " + cp_Rect1_X_TOP_RIGHT + " , max y = " + cp_Rect1_Y_BOTTOM + " \r\n Move X = " + n_RectMove1_X + " , Move Y = " + n_RectMove1_Y + "\r\n");
        }  

        public bool RectCompareColorData(int color_R, int color_G, int Color_B, int posType)
        {
            bool rtn = false;

            if(posType == 1)
            {
                if (color_R > n_Rect1_R || color_G > n_Rect1_G || Color_B > n_Rect1_B)
                {
                    rtn = true;
                }
            }
            else if (posType == 2)
            {
                if (color_R > n_Rect2_R || color_G > n_Rect2_G || Color_B > n_Rect2_B)
                {
                    rtn = true;
                }
            }


            return rtn;
        }

        int n_Rect1_R = 0;
        int n_Rect1_G = 0;
        int n_Rect1_B = 0;

        int n_Rect2_R = 0;
        int n_Rect2_G = 0;
        int n_Rect2_B = 0;

        public void GetRectRGBData(Mat rgb_mat, int Pos_X, int Pos_Y, int Pos_Type)
        {
            if(Pos_Type == 1)
            {
                n_Rect1_R = rgb_mat.At<Vec3b>(Pos_X, Pos_Y)[2] - 15;
                n_Rect1_B = rgb_mat.At<Vec3b>(Pos_X, Pos_Y)[0] - 15;
                n_Rect1_G = rgb_mat.At<Vec3b>(Pos_X, Pos_Y)[1] - 15;
            }
            else if (Pos_Type == 2)
            {
                n_Rect2_R = rgb_mat.At<Vec3b>(Pos_X, Pos_Y)[2] - 15;
                n_Rect2_B = rgb_mat.At<Vec3b>(Pos_X, Pos_Y)[0] - 15;
                n_Rect2_G = rgb_mat.At<Vec3b>(Pos_X, Pos_Y)[1] - 15;
            }
        }

        public void SetCameraPixelDataLine()
        {
            Bitmap testbmp = new Bitmap(Properties.Resources.testimg);
            Color newColor = Color.FromArgb(0, 0, 0);

             for (int i = 0; i < lenght_W; i++)
            {
                for (int j = 0; j < lenght_H; j++)
                {
                    if ((i >= X_LEFY) && (i <= X_RIGHT))
                    {
                        if ((i >= X_TOP_LEFT) && (i <= X_TOP_RIGHT))
                        {
                            if ((j >= Y_TOP) && (j <= Y_BOTTOM))
                            {
                                ColorCompareCount++;
                                if (CompareColorData(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue))
                                {
                                    ColorCompareTrue++;
                                    newColor = SetColorRED_CompTrue(j, i);
                                }
                                else
                                    newColor = SetColorRED(j, i);
                            }
                            else
                            {
                                newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                            }
                        }
                        else
                        {
                            if ((j >= Y_TOP) && (j <= Y_LR_TOP))
                            {
                                if ((i >= X_LEFY) && (i <= X_TOP_LEFT))
                                    newColor = SetColorRED_Out_1(j, i);
                                else if ((i >= X_TOP_RIGHT) && (i <= X_RIGHT))
                                    newColor = SetColorRED_Out_2(j, i);
                            }
                            else if ((j >= Y_LR_BOTTOM) && (j <= Y_BOTTOM))
                            {
                                if ((i >= X_LEFY) && (i <= X_TOP_LEFT))
                                    newColor = SetColorRED_Out_3(j, i);
                                else if ((i >= X_TOP_RIGHT) && (i <= X_RIGHT))
                                    newColor = SetColorRED_Out_4(j, i);
                            }
                            else
                                newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                        }
                    }
                    else
                    {
                        newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                    }
                    testbmp.SetPixel(i, j, newColor);
                }
            }

            ComparePercnet = ColorCompareTrue / ColorCompareCount * 100;
            label_Percent.Text = ComparePercnet.ToString("N1") + "%";
            pictureBox.Image = testbmp;

            ColorCompareTrue = 0;
            ColorCompareCount = 0;
            m_ColorValue = new COLOR_VALUE_t[1000, 1000];
        }

        public void SetCameraPixelDataLine2()
        {
            Bitmap testbmp = new Bitmap(Properties.Resources.testimg);
            Color newColor = Color.FromArgb(0, 0, 0);

            for (int i = 0; i < lenght_W; i++)
            {
                for (int j = 0; j < lenght_H; j++)
                {
                    if ((i >= X_LEFY) && (i <= X_RIGHT))
                    {
                        if ((i >= X_TOP_LEFT) && (i <= X_TOP_RIGHT))
                        {
                            if ((j >= Y_LR_TOP) && (j <= Y_LR_BOTTOM))
                            {
                                ColorCompareCount++;
                                if (CompareColorData(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue))
                                {
                                    ColorCompareTrue++;
                                    newColor = SetColorRED_CompTrue(j, i);
                                }
                                else
                                    newColor = SetColorRED(j, i);
                            }
                            else
                            {
                                newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                            }
                        }
                        else
                        {
                            if ((j >= Y_LR_TOP) && (j <= Y_LR_BOTTOM))
                            {
                                ColorCompareCount++;
                                if (CompareColorData(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue))
                                {
                                    ColorCompareTrue++;
                                    newColor = SetColorRED_CompTrue(j, i);
                                }
                                else
                                    newColor = SetColorRED(j, i);
                            }
                            else
                            {
                                if ((j >= Y_TOP) && (j <= Y_LR_TOP))
                                {
                                    if ((i >= X_LEFY) && (i <= X_TOP_LEFT))
                                        newColor = SetColorRED_Out_1(j, i);
                                    else if ((i >= X_TOP_RIGHT) && (i <= X_RIGHT))
                                        newColor = SetColorRED_Out_2(j, i);
                                }
                                else if ((j >= Y_LR_BOTTOM) && (j <= Y_BOTTOM))
                                {
                                    if ((i >= X_LEFY) && (i <= X_TOP_LEFT))
                                        newColor = SetColorRED_Out_3(j, i);
                                    else if ((i >= X_TOP_RIGHT) && (i <= X_RIGHT))
                                        newColor = SetColorRED_Out_4(j, i);
                                }
                                else
                                    newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                            }
                        }
                    }
                    else
                    {
                        newColor = Color.FromArgb(m_ColorValue[j, i].Red, m_ColorValue[j, i].Green, m_ColorValue[j, i].Blue);
                    }
                    testbmp.SetPixel(i, j, newColor);
                }
            }

            ComparePercnet = ColorCompareTrue / ColorCompareCount * 100;
            label_Percent.Text = ComparePercnet.ToString("N1") + "%";
            pictureBox.Image = testbmp;

            ColorCompareTrue = 0;
            ColorCompareCount = 0;
            m_ColorValue = new COLOR_VALUE_t[1000, 1000];
        }

        public void GetCameraPixelData()
        {
            m_ColorValue = new COLOR_VALUE_t[1000, 1000];

            for (int j = 0; j < lenght_W; j++)
            {
                for (int i = 0; i < lenght_H; i++)
                {
                    //PixelData(i, j, Matrix);
                    PixelData(i, j, frame);
                }
            }
        }

        public void GetCameraRectPixelData()
        {
            m_RectColorValue = new COLOR_VALUE_t[1000, 1000];

            for (int i = 0; i < lenght_W; i++)
            {
                for (int j = 0; j < lenght_H; j++)
                {
                    //PixelData(i, j, Matrix);
                    RectPixelData(i, j, frame);
                }
            }
        }

        public Mat SetMatrix(Mat srb)
        {
            Mat rtn = new Mat();
            Matrix = Cv2.GetRotationMatrix2D(new Point2f(lenght_W / 2, lenght_H / 2), angles, 1.0);
            Cv2.WarpAffine(srb, rtn, Matrix, new OpenCvSharp.Size(lenght_W, lenght_H));
            Matrix = rtn;
            return rtn;
        }

        public void PixelData(int pos_x, int pox_y, Mat pos_Mat)
        {
            m_ColorValue[pos_x, pox_y].Red = pos_Mat.At<Vec3b>(pos_x, pox_y)[2];
            m_ColorValue[pos_x, pox_y].Blue = pos_Mat.At<Vec3b>(pos_x, pox_y)[0];
            m_ColorValue[pos_x, pox_y].Green = pos_Mat.At<Vec3b>(pos_x, pox_y)[1];

            //InsertMonitorTexxt("X = " + pos_x + ", y = " + pox_y + " , R = " + m_ColorValue[pos_x, pox_y].Red + ", G" + m_ColorValue[pos_x, pox_y].Green + " , B = " + m_ColorValue[pos_x, pox_y].Blue + "\n\r");
        }

        public void RectPixelData(int pos_x, int pox_y, Mat pos_Mat)
        {
            m_RectColorValue[pos_x, pox_y].Red = pos_Mat.At<Vec3b>(pos_x, pox_y)[2];
            m_RectColorValue[pos_x, pox_y].Blue = pos_Mat.At<Vec3b>(pos_x, pox_y)[0];
            m_RectColorValue[pos_x, pox_y].Green = pos_Mat.At<Vec3b>(pos_x, pox_y)[1];
        }

        public Color SetColorRED_CompTrue(int Xred, int Yred)
        {
            Color rtnColor;

            rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, m_ColorValue[Xred, Yred].Green, 230);

            return rtnColor;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(n_Ocal)
            {
                ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH, 2.0);
                Thread.Sleep(1000);
                ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH, -3.0);
                ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH, -3.0);
                ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH, -3.0);
                ClassRobot.UVW_RobotMove(ClassCont.m_nPort_X, 1.0, 1.0, 1.0);
                Thread.Sleep(2000);
            }
        }

        public Color SetColorRED_Out_1(int Xred, int Yred)
        {
            Color rtnColor;

            if (!checkBox_side.Checked)
                rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, m_ColorValue[Xred, Yred].Green, m_ColorValue[Xred, Yred].Blue);
            else
                rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, 100, m_ColorValue[Xred, Yred].Blue);

            return rtnColor;
        }

        private void button_VideoType_Click(object sender, EventArgs e)
        {
            if(sobleBool)
            {
                sobleBool = false;
                button_VideoType.Text = "이진화";
            }
            else
            {
                sobleBool = true;
                button_VideoType.Text = "이진화 해제";
            }
        }

        private void checkBoxRange_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBoxRange.Checked)
            {
                if (radioButton_Plus.Checked)
                {
                    pictureBox_X.Visible = true;
                    pictureBox_Y.Visible = true;
                }
                else if (radioButton_Lind.Checked)
                {
                    pictureBox_X.Visible = false;
                    pictureBox_Y.Visible = true;
                }
                else
                {
                    pictureBox_X.Visible = true;
                    pictureBox_Y.Visible = false;
                }
            }
            else
            {
                pictureBox_X.Visible = false;
                pictureBox_Y.Visible = false; 
            }
        }

        public Color SetColorRED_Out_2(int Xred, int Yred)
        {
            Color rtnColor;

            if (!checkBox_side.Checked)
                rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, m_ColorValue[Xred, Yred].Green, m_ColorValue[Xred, Yred].Blue);
            else
                rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, 100, m_ColorValue[Xred, Yred].Blue);

            return rtnColor;
        }

        private void button_AutoAngle_Click(object sender, EventArgs e)
        {
            angles = 0;
            timer_Angle.Start();
        }

        private void buttob_Robot_Connect_Click(object sender, EventArgs e)
        {
            SetResTextData(textBox_Monitor, "로봇 연결 확인...");
            ClassRobot.ConnectRobot();
            SetResTextData(textBox_Monitor, "로봇 연결 완료...");
            timer_Robot.Start();

            ConnectVaccum(PortsVaccum, 9600, 8, "1bit");
            SetResTextData(textBox_Monitor, "버큠 연결 완료...");

            ConnectTestBoard(label_PortTestboard.Text, 115200, 8, "1bit");
            SetResTextData(textBox_Monitor, "Testboaed 연결 확인...");

            Thread.Sleep(100);

            ClassRobot.AllMotorOcal(ClassCont.m_nPort_X);
            SetZero = true;
            button_O_CAL.Enabled = false;
        }

        public void ConnectTestBoard(string m_sPortNum, int m_nBaudRate, int m_nBitsNum, string m_nStopNum)
        {
            // todo: 시리얼 포트 오픈 함수
            try
            {
                if (m_sPortNum == "0")
                    return;

                m_SR_TestBoard.PortName = m_sPortNum;
                m_SR_TestBoard.BaudRate = m_nBaudRate;

                if (m_nStopNum == "1bit")
                    m_SR_TestBoard.StopBits = StopBits.One;
                else
                    m_SR_TestBoard.StopBits = StopBits.Two;

                m_SR_TestBoard.DataBits = m_nBitsNum;
                m_SR_TestBoard.Parity = Parity.None;
                m_SR_TestBoard.Handshake = Handshake.None;
                m_SR_TestBoard.DataReceived += new SerialDataReceivedEventHandler(GetTestboardStatus);

                m_SR_TestBoard.Open();
                //MessageBox.Show("Weight Serial Port Open");

                Thread.Sleep(200);
                m_BoolTestBoard = true;
                SendTestBoard("SO");
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                label_Vacuum.Text = "-";
            }
        }

        public void SendTestBoard(string sendStr)
        {
            int len = 0;

            byte[] sendByte = new byte[30];
            byte[] convertAscii = Encoding.ASCII.GetBytes(sendStr);

           sendByte[len++] = 0x02;
            for (int i = 0; i < sendStr.Length; i++)
            {
                sendByte[len++] = convertAscii[i];
            }
            sendByte[len++] = 0x03;

            if (m_BoolTestBoard)
                m_SR_TestBoard.Write(sendByte, 0, len);
            //sendByte[len++] = 0x3;
            Thread.Sleep(100);
        }

        private void GetTestboardStatus(object sender, SerialDataReceivedEventArgs e)
        {
            string m_sReciveData;
            byte[] array = new byte[32];
            int rcv = 0;
            // todo: 컨트롤 보드 데이터 수신 함수
            try
            {
                //rcv = m_SR_TestBoard.Read(array, 0, 256);
                //m_sReciveData = Encoding.Default.GetString(array);

                m_sReciveData = m_SR_TestBoard.ReadExisting();

                if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'O')
                {//testboard 연결 확인 
                    SetResTextData(textBox_Monitor, "Test Board 연결 확인 : " + m_sReciveData);
                }
                else if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'S')
                {//testboard 컨택 확인 시작 
                    SetResTextData(textBox_Monitor, "Test Board 컨택 확인 시작 : " + m_sReciveData);
                }
                else if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'I')
                {//testboard 컨택 불량
                    SetResTextData(textBox_Monitor, "Test Board 컨택 불량 : " + m_sReciveData);
                }
                else if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'E')
                {//testboard 컨택 완료 
                    SetResTextData(textBox_Monitor, "Test Board 컨택 확인 완료 : " + m_sReciveData);
                }
                else if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'A')
                {//testboard 전체 컨택 확인 시작 
                    SetResTextData(textBox_Monitor, "Test Board 전체 컨택 확인 시작 : " + m_sReciveData);
                }
                else if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'I' & m_sReciveData[3] == 'N')
                {//testboard 컨택 불량 핀번호 
                    SetResTextData(textBox_Monitor, "Test Board 컨택 불량 핀번호 : " + m_sReciveData);
                }
                else if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'I' & m_sReciveData[3] == 'S')
                {//testboard 쇼트 불량 핀번호 
                    SetResTextData(textBox_Monitor, "Test Board 컨택 불량 핀번호 : " + m_sReciveData);
                }
                else if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'C')
                {//testboard 전체 컨택 확인 완료 
                    SetResTextData(textBox_Monitor, "Test Board 전체 컨택 확인 완료 : " + m_sReciveData);
                }
                else if (m_sReciveData[1] == 'R' & m_sReciveData[2] == 'P')
                {//testboard 개별 테스트 
                    SetResTextData(textBox_Monitor, "Test Board 개별 테스트 : " + m_sReciveData);
                }
            }
            catch
            {

            }
        }

        public void ConnectVaccum(string m_sPortNum, int m_nBaudRate, int m_nBitsNum, string m_nStopNum)
        {
            // todo: 시리얼 포트 오픈 함수
            try
            {
                if (m_sPortNum == "0")
                    return;

                m_SR_Vaccum.PortName = m_sPortNum;
                m_SR_Vaccum.BaudRate = m_nBaudRate;

                if (m_nStopNum == "1bit")
                    m_SR_Vaccum.StopBits = StopBits.One;
                else
                    m_SR_Vaccum.StopBits = StopBits.Two;

                m_SR_Vaccum.DataBits = m_nBitsNum;
                m_SR_Vaccum.Parity = Parity.None;
                m_SR_Vaccum.Handshake = Handshake.None;
                m_SR_Vaccum.DataReceived += new SerialDataReceivedEventHandler(GetVaccumStatus);

                m_SR_Vaccum.Open();
                //MessageBox.Show("Weight Serial Port Open");
                m_BoolVaccum = true;
                label_Vacuum.Text = "Connect";

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                label_Vacuum.Text = "-";
            }
        }

        private void GetVaccumStatus(object sender, SerialDataReceivedEventArgs e)
        {
            string m_sReciveData;
            byte[] array = new byte[32];
            int rcv = 0;
            // todo: 컨트롤 보드 데이터 수신 함수
            try
            {
                m_sReciveData = m_SR_Vaccum.ReadExisting();
               // SetResTextData(textBox_Monitor, m_sReciveData);
            }
            catch
            {

            }
        }

        void SetResTextData(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                textBox_Monitor.Text += data1 + "\r\n";
                textBox_Monitor.Select(textBox_Monitor.Text.Length, 0);
                textBox_Monitor.ScrollToCaret();
            }));
        }

        public void SendVacuum(int ON_OFF)
        {
            int len = 0;

            byte[] sendByte = new byte[30];

            if(ON_OFF == 1)
                sendByte[len++] = (byte)1;
            else
                sendByte[len++] = (byte)2;

            if (m_BoolVaccum)
                m_SR_Vaccum.Write(sendByte, 0, len);
            //sendByte[len++] = 0x3;
            Thread.Sleep(100);
        }


        double totalsum = 0.0;
        private void timer_Robot_Tick(object sender, EventArgs e)
        {
            ClassCont.n_NOW_Pos_X = ClassRobot.RobotPOS(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH);
            ClassCont.n_NOW_Pos_Y = ClassRobot.RobotPOS(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH);
            ClassCont.n_NOW_Pos_C = ClassRobot.RobotPOS(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH);
            ClassCont.n_NOW_Pos_Z = ClassRobot.RobotPOS(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH);
            ClassCont.n_NOW_Pos_UVW_X1 = ClassRobot.RobotPOS(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_X1_CH);
            ClassCont.n_NOW_Pos_UVW_X2 = ClassRobot.RobotPOS(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_X2_CH);
            ClassCont.n_NOW_Pos_UVW_Y = ClassRobot.RobotPOS(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_Y_CH);

            label_Pos_X.Text = ClassCont.n_NOW_Pos_X.ToString("N3");
            label_Pos_Y.Text = ClassCont.n_NOW_Pos_Y.ToString("N3");
            label_Pos_C.Text = ClassCont.n_NOW_Pos_C.ToString("N3");
            label_Pos_Z.Text = ClassCont.n_NOW_Pos_Z.ToString("N3");
            label_Pos_UVW_X1.Text = ClassCont.n_NOW_Pos_UVW_X1.ToString("N3");
            label_Pos_UVW_X2.Text = ClassCont.n_NOW_Pos_UVW_X2.ToString("N3");
            label_Pos_UVW_Y.Text = ClassCont.n_NOW_Pos_UVW_Y.ToString("N3");

            //RobotMovingCheck();

            if (SetZero)
            {
                totalsum = ClassCont.n_NOW_Pos_X + ClassCont.n_NOW_Pos_Y + ClassCont.n_NOW_Pos_C + ClassCont.n_NOW_Pos_Z + ClassCont.n_NOW_Pos_UVW_X1 + ClassCont.n_NOW_Pos_UVW_X2 + ClassCont.n_NOW_Pos_UVW_Y;
                if(totalsum == 0.0)
                {
                    OcalButtonSet();
                    SetZero = false;
                    InsertMonitorTexxt("O-cal 완료");
                }
            }

            if (m_BoolAutoStart)
                AutoAlingMove();
        }
        /*
        public void RobotMovingCheck()
        {
            if(ClassCont.m_bMoving_X)
            {
                if(ClassCont.n_NOW_Pos_X == ClassCont.n_Moving_Pos_X)
                {
                    ClassCont.m_bMoving_X = false;
                    InsertMonitorTexxt("X 축 이동 완료");
                }
            }

            if (ClassCont.m_bMoving_Y)
            {
                if (ClassCont.n_NOW_Pos_Y == ClassCont.n_Moving_Pos_Y)
                {
                    ClassCont.m_bMoving_Y = false;
                    InsertMonitorTexxt("Y 축 이동 완료");
                }
            }

            if (ClassCont.m_bMoving_C)
            {
                if (ClassCont.n_NOW_Pos_C == ClassCont.n_Moving_Pos_C)
                {
                    ClassCont.m_bMoving_C = false;
                    InsertMonitorTexxt("C 축 이동 완료");
                }
            }

            if (ClassCont.m_bMoving_Z)
            {
                if (ClassCont.n_NOW_Pos_Z == ClassCont.n_Moving_Pos_Z)
                {
                    ClassCont.m_bMoving_Z = false;
                    InsertMonitorTexxt("Z 축 이동 완료");
                }
            }
        }
        */
        private void button_O_CAL_Click(object sender, EventArgs e)
        {   /*
            ClassRobot.RobotSetOrigin(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH);
            ClassRobot.RobotSetOrigin(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH);
            ClassRobot.RobotSetOrigin(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH);
            ClassRobot.RobotSetOrigin(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH);
            */
            ClassRobot.AllMotorOcal(ClassCont.m_nPort_X);
            SetZero = true;
            button_O_CAL.Enabled = false;
        }

        private void button_Move_X_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_X)
            //    return;

            //ClassCont.m_bMoving_X = true;
            ClassCont.n_Moving_Pos_X = Convert.ToDouble(textBox_Pos_X.Text);
            ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH, ClassCont.n_Moving_Pos_X);
            InsertMonitorTexxt("X 축 이동 : " + textBox_Pos_X.Text + "");
        }

        private void button_jog_X_UP_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_X)
            //    return;

            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH);
            InsertMonitorTexxt("X 축 JOG 이동 +");
        }

        private void button_jog_X_UP_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_X)
            //    return;

            ClassRobot.RobotMoveJog(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH, true);
        }

        private void button_jog_X_DOWN_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_X)
            //    return;

            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH);
            InsertMonitorTexxt("X 축 JOG 이동 -");
        }

        private void button_jog_X_DOWN_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_X)
            //    return;

            ClassRobot.RobotMoveJog(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH, false);
        }

        private void button_jog_X_STOP_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //ClassCont.m_bMoving_X = false;
            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH);
            InsertMonitorTexxt("X 축 이동 멈춤");
        }

        private void button_Move_Y_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

           // if (ClassCont.m_bMoving_Y)
           //     return;

            //ClassCont.m_bMoving_Y = true;
            ClassCont.n_Moving_Pos_Y = Convert.ToDouble(textBox_Pos_Y.Text);
            ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH, ClassCont.n_Moving_Pos_Y);
            InsertMonitorTexxt("Y 축 이동 : " + textBox_Pos_Y.Text + "");
        }

        private void button_jog_Y_UP_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Y)
            //    return;

            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH);
            InsertMonitorTexxt("Y 축 JOG 이동 +");
        }

        private void button_jog_Y_UP_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Y)
            //    return;

            ClassRobot.RobotMoveJog(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH, true);
        }

        private void button_jog_Y_DOWN_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Y)
            //    return;

            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH);
            InsertMonitorTexxt("Y 축 JOG 이동 -");
        }

        private void button_jog_Y_DOWN_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Y)
            //    return;

            ClassRobot.RobotMoveJog(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH, false);
        }

        private void button_jog_Y_STOP_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //ClassCont.m_bMoving_Y = false;
            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH);
            InsertMonitorTexxt("Y 축 이동 멈춤");
        }

        private void button_Move_C_Click(object sender, EventArgs e)
        {
            //if (m_BoolAutoStart)
            //    return;

            //if (ClassCont.m_bMoving_C)
            //    return;

            //ClassCont.m_bMoving_C = true;
            ClassCont.n_Moving_Pos_C = Convert.ToDouble(textBox_Pos_C.Text);
            ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH, ClassCont.n_Moving_Pos_C);
            InsertMonitorTexxt("C 축 이동 : " + textBox_Pos_C.Text + "");
        }

        private void button_jog_C_UP_Click(object sender, EventArgs e)
        {
            //if (m_BoolAutoStart)
            //    return;

            //if (ClassCont.m_bMoving_C)
            //    return;

            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH);
            InsertMonitorTexxt("C 축 JOG 이동 +");
        }

        private void button_jog_C_UP_MouseDown(object sender, MouseEventArgs e)
        {
            //if (m_BoolAutoStart)
            //    return;

            //if (ClassCont.m_bMoving_C)
            //    return;

            ClassRobot.RobotMoveJog(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH, true);
        }

        private void button_jog_C_DOWN_Click(object sender, EventArgs e)
        {
            //if (m_BoolAutoStart)
            //    return;

            //if (ClassCont.m_bMoving_C)
            //    return;

            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH);
            InsertMonitorTexxt("C 축 JOG 이동 -");
        }

        private void button_jog_C_DOWN_MouseDown(object sender, MouseEventArgs e)
        {
            //if (m_BoolAutoStart)
            //    return;

            //if (ClassCont.m_bMoving_C)
            //    return;

            ClassRobot.RobotMoveJog(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH, false);
        }

        private void button_jog_C_STOP_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //ClassCont.m_bMoving_C = false;
            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH);
            InsertMonitorTexxt("C 축 이동 멈춤");
        }


        private void button_Move_Z_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Z)
            //    return;

            //ClassCont.m_bMoving_Z = true;
            ClassCont.n_Moving_Pos_Z = Convert.ToDouble(textBox_Pos_Z.Text);
            ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH, ClassCont.n_Moving_Pos_Z);
            InsertMonitorTexxt("Z 축 이동 : " + textBox_Pos_Z.Text + "");
        }

        private void button_jog_Z_UP_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Z)
            //    return;

            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH);
            InsertMonitorTexxt("Z 축 JOG 이동 +");
        }

        private void button_jog_Z_UP_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Z)
            //    return;

            ClassRobot.RobotMoveJog(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH, true);
        }

        private void button_jog_Z_DOWN_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Z)
            //    return;

            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH);
            InsertMonitorTexxt("Z 축 JOG 이동 -");
        }

        private void button_jog_Z_DOWN_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //if (ClassCont.m_bMoving_Z)
            //    return;

            ClassRobot.RobotMoveJog(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH, false);
        }

        private void button_jog_Z_STOP_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            //ClassCont.m_bMoving_Z = false;
            ClassRobot.RobotMoveStop(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH);
            InsertMonitorTexxt("Z 축 이동 멈춤");
        }

        private void button_UVW_Move_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            if (Convert.ToDouble(textBox_UVW_X1.Text) > 7.0 || Convert.ToDouble(textBox_UVW_Y.Text) > 7.0 || Convert.ToDouble(textBox_UVW_X2.Text) > 7.0)
            {
                InsertMonitorTexxt("가동범위 초과");
                return;
            }
            
            ClassRobot.UVW_RobotMove(ClassCont.m_nPort_X, Convert.ToDouble(textBox_UVW_X1.Text), Convert.ToDouble(textBox_UVW_X2.Text) , Convert.ToDouble(textBox_UVW_Y.Text));
            InsertMonitorTexxt("UVW 이동  X1 : " + textBox_Pos_Z.Text + " , X2 :" + textBox_UVW_X2.Text + " , Y :" + textBox_UVW_Y.Text);
        }

        private void button_Allstop_Click(object sender, EventArgs e)
        {
            if (m_BoolAutoStart)
                return;

            ClassRobot.AllMotorStop(ClassCont.m_nPort_X);
            InsertMonitorTexxt("UVW 이동 멈춤");
        }

        private void button_Ocal_Click(object sender, EventArgs e)
        {
            ClassRobot.AllMotorOcal(ClassCont.m_nPort_X);
        }

        private void button_AutoPos_Clear_Click(object sender, EventArgs e)
        {
            b_AutoPosSet = false;

            ClassCont.n_NOW_AutoPos_X = 0.0;
            ClassCont.n_NOW_AutoPos_Y = 0.0;
            ClassCont.n_NOW_AutoPos_C = 0.0;
            ClassCont.n_NOW_AutoPos_Z = 0.0;
            ClassCont.n_NOW_AutoPos_UVW_X1 = 0.0;
            ClassCont.n_NOW_AutoPos_UVW_X2 = 0.0;
            ClassCont.n_NOW_AutoPos_UVW_Y = 0.0;

            label_Auto_X.Text = ClassCont.n_NOW_AutoPos_X.ToString("N3");
            label_Auto_Y.Text = ClassCont.n_NOW_AutoPos_Y.ToString("N3");
            label_Auto_C.Text = ClassCont.n_NOW_AutoPos_C.ToString("N3");
            label_Auto_Z.Text = ClassCont.n_NOW_AutoPos_Z.ToString("N3");
            label_Auto_UVWX1.Text = ClassCont.n_NOW_AutoPos_UVW_X1.ToString("N3");
            label_Auto_UVWX2.Text = ClassCont.n_NOW_AutoPos_UVW_X2.ToString("N3");
            label_Auto_UVWY.Text = ClassCont.n_NOW_AutoPos_UVW_Y.ToString("N3");
        }

        Boolean b_AutoPosSet = false;
        private void button_AutoPos_Set_Click(object sender, EventArgs e)
        {
            ClassCont.n_NOW_AutoPos_X = ClassCont.n_NOW_Pos_X;
            ClassCont.n_NOW_AutoPos_Y = ClassCont.n_NOW_Pos_Y;
            ClassCont.n_NOW_AutoPos_C = ClassCont.n_NOW_Pos_C;
            ClassCont.n_NOW_AutoPos_Z = ClassCont.n_NOW_Pos_Z;
            ClassCont.n_NOW_AutoPos_UVW_X1 = ClassCont.n_NOW_Pos_UVW_X1;
            ClassCont.n_NOW_AutoPos_UVW_X2 = ClassCont.n_NOW_Pos_UVW_X2;
            ClassCont.n_NOW_AutoPos_UVW_Y = ClassCont.n_NOW_Pos_UVW_Y;
            
            label_Auto_X.Text = ClassCont.n_NOW_AutoPos_X.ToString("N3");
            label_Auto_Y.Text = ClassCont.n_NOW_AutoPos_Y.ToString("N3");
            label_Auto_C.Text = ClassCont.n_NOW_AutoPos_C.ToString("N3");
            label_Auto_Z.Text = ClassCont.n_NOW_AutoPos_Z.ToString("N3");
            label_Auto_UVWX1.Text = ClassCont.n_NOW_AutoPos_UVW_X1.ToString("N3");
            label_Auto_UVWX2.Text = ClassCont.n_NOW_AutoPos_UVW_X2.ToString("N3");
            label_Auto_UVWY.Text = ClassCont.n_NOW_AutoPos_UVW_Y.ToString("N3");
            label_SetAngle.Text = angles.ToString();

            b_AutoPosSet = true;
            InsertMonitorTexxt("현 위치 자동 설정");
        }

        int AutoSetp = 0;
        public void AutoAlingMove()
        {
            switch(AutoSetp)
            {
                case 0: //X,Y 축 이동 확인
                    if((ClassCont.n_NOW_AutoPos_X == ClassCont.n_NOW_Pos_X) && (ClassCont.n_NOW_AutoPos_Y == ClassCont.n_NOW_Pos_Y))
                    {
                        AutoSetp = 1;

                        ClassRobot.UVW_RobotMove(ClassCont.m_nPort_X, ClassCont.n_NOW_AutoPos_UVW_X1, ClassCont.n_NOW_AutoPos_UVW_X2, ClassCont.n_NOW_AutoPos_UVW_Y);
                        InsertMonitorTexxt("UVW 이동  X1 : " + ClassCont.n_NOW_AutoPos_UVW_X1.ToString("N3") + " , X2 :" + ClassCont.n_NOW_AutoPos_UVW_X2.ToString("N3") + " , Y :" + ClassCont.n_NOW_AutoPos_UVW_Y.ToString("N3"));
                    }
                    break;
                case 1: //UVW 축 이동 확인
                    if ((ClassCont.n_NOW_AutoPos_UVW_X1 == ClassCont.n_NOW_Pos_UVW_X1) && (ClassCont.n_NOW_AutoPos_UVW_X2 == ClassCont.n_NOW_Pos_UVW_X2) && (ClassCont.n_NOW_AutoPos_UVW_Y == ClassCont.n_NOW_Pos_UVW_Y))
                    {
                        AutoSetp = 2;

                        ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH, ClassCont.n_NOW_AutoPos_Z);
                        InsertMonitorTexxt("Z 축 이동 : " + ClassCont.n_NOW_AutoPos_Z.ToString("N3") + "");
                    }
                    break;
                case 2: //Z 축 이동 확인
                    if (ClassCont.n_NOW_AutoPos_Z == ClassCont.n_NOW_Pos_Z)
                    {
                        AutoSetp = 3;
                    }
                    break;
                case 3: //자동 오픈쇼트 테스트
                    InsertMonitorTexxt("자동 오픈쇼트 테스트 완료");
                    m_BoolAutoStart = false;
                    InsertMonitorTexxt("Auto Aling Stop");

                    button_Auto_Stop.BackColor = Color.DarkRed;
                    button_Auto_Start.BackColor = Color.Gainsboro;
                    break;
            }
        }

        private void button_Auto_Ready_Click(object sender, EventArgs e)
        {
            if(!b_AutoPosSet)
            {
                InsertMonitorTexxt("Auto Aling Value Setting Please");
                return;
            }

            InsertMonitorTexxt("Auto Aling Ready");

            ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH, Convert.ToInt32(label_Auto_X.Text));
            ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH, Convert.ToInt32(label_Auto_Y.Text));

            ClassCont.n_Moving_Pos_UVW_X1 = Convert.ToDouble(label_Auto_UVWX1.Text);
            ClassCont.n_Moving_Pos_UVW_X2 = Convert.ToDouble(label_Auto_UVWX2.Text);
            ClassCont.n_Moving_Pos_UVW_Y = Convert.ToDouble(label_Auto_UVWY.Text);

            UVW_Move();
        }

        private void button_TextClear_Click(object sender, EventArgs e)
        {
            textBox_Monitor.Text = "";
        }

        private void button_Auto_Start_Click(object sender, EventArgs e)
        {
            if (!b_AutoPosSet)
            {
                InsertMonitorTexxt("Auto Aling Value Setting Please");
                return;
            }

            m_BoolAutoStart = true;
            InsertMonitorTexxt("Auto Aling Start");
            AutoSetp = 0;

            ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH, ClassCont.n_NOW_AutoPos_X);
            InsertMonitorTexxt("X 축 이동 : " + ClassCont.n_NOW_AutoPos_X.ToString("N3") + "");
            ClassRobot.RobotMotorMove(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH, ClassCont.n_NOW_AutoPos_Y);
            InsertMonitorTexxt("Y 축 이동 : " + ClassCont.n_NOW_AutoPos_Y.ToString("N3") + "");

            button_Auto_Start.BackColor = Color.DarkRed;
            button_Auto_Stop.BackColor = Color.Gainsboro;
        }

        private void button_Auto_Stop_Click(object sender, EventArgs e)
        {
            m_BoolAutoStart = false;
            InsertMonitorTexxt("Auto Aling Stop");

            button_Auto_Stop.BackColor = Color.DarkRed;
            button_Auto_Start.BackColor = Color.Gainsboro;
        }

        public void UVW_Move()
        {
            if (Convert.ToDouble(textBox_UVW_X1.Text) > 5.0 || Convert.ToDouble(textBox_UVW_Y.Text) > 5.0 || Convert.ToDouble(textBox_UVW_X2.Text) > 5.0)
            {
                InsertMonitorTexxt("가동범위 초과");
                return;
            }
            else if (Convert.ToDouble(textBox_UVW_X1.Text) < -3.5 || Convert.ToDouble(textBox_UVW_Y.Text) < -3.5 || Convert.ToDouble(textBox_UVW_X2.Text) < -3.5)
            {
                InsertMonitorTexxt("가동범위 초과");
                return;
            }

            ClassRobot.UVW_RobotMove(ClassCont.m_nPort_X, ClassCont.n_Moving_Pos_UVW_X1, ClassCont.n_Moving_Pos_UVW_X2, ClassCont.n_Moving_Pos_UVW_Y);
            InsertMonitorTexxt("UVW 이동  X1 : " + ClassCont.n_Moving_Pos_UVW_X1.ToString("N3") + " , X2 :" + ClassCont.n_Moving_Pos_UVW_X2.ToString("N3") + " , Y :" + ClassCont.n_Moving_Pos_UVW_Y.ToString("N3"));
        }

        private void button_UVW_Move_Up_Click(object sender, EventArgs e)
        {
            if(Convert.ToDouble(textBox_UVW_Value.Text) > 1.0)
            {
                MessageBox.Show("1이하로 입력해 주세요");
                return;
            }

            ClassCont.n_Moving_Pos_UVW_X1 = ClassCont.n_NOW_Pos_UVW_X1 + Convert.ToDouble(textBox_UVW_Value.Text) ;

            ClassCont.n_Moving_Pos_UVW_X2 = ClassCont.n_NOW_Pos_UVW_X2;
            ClassCont.n_Moving_Pos_UVW_Y = ClassCont.n_NOW_Pos_UVW_Y;

            UVW_Move();
        }

        private void button_UVW_Move_Down_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(textBox_UVW_Value.Text) > 1.0)
            {
                MessageBox.Show("1이하로 입력해 주세요");
                return;
            }

            ClassCont.n_Moving_Pos_UVW_X1 = ClassCont.n_NOW_Pos_UVW_X1 - Convert.ToDouble(textBox_UVW_Value.Text);

            ClassCont.n_Moving_Pos_UVW_X2 = ClassCont.n_NOW_Pos_UVW_X2;
            ClassCont.n_Moving_Pos_UVW_Y = ClassCont.n_NOW_Pos_UVW_Y;

            UVW_Move();
        }

        private void button_UVW_Move_Left_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(textBox_UVW_Value.Text) > 1.0)
            {
                MessageBox.Show("1이하로 입력해 주세요");
                return;
            }

            ClassCont.n_Moving_Pos_UVW_X1 = ClassCont.n_NOW_Pos_UVW_X1;

            ClassCont.n_Moving_Pos_UVW_X2 = ClassCont.n_NOW_Pos_UVW_X2 + Convert.ToDouble(textBox_UVW_Value.Text);
            ClassCont.n_Moving_Pos_UVW_Y = ClassCont.n_NOW_Pos_UVW_Y + Convert.ToDouble(textBox_UVW_Value.Text);

            UVW_Move();
        }

        private void button_UVW_Move_Right_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(textBox_UVW_Value.Text) > 1.0)
            {
                MessageBox.Show("1이하로 입력해 주세요");
                return;
            }

            ClassCont.n_Moving_Pos_UVW_X1 = ClassCont.n_NOW_Pos_UVW_X1;

            ClassCont.n_Moving_Pos_UVW_X2 = ClassCont.n_NOW_Pos_UVW_X2 - Convert.ToDouble(textBox_UVW_Value.Text);
            ClassCont.n_Moving_Pos_UVW_Y = ClassCont.n_NOW_Pos_UVW_Y - Convert.ToDouble(textBox_UVW_Value.Text);

            UVW_Move();
        }

        private void button_UVW_Move_R_P_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(textBox_R_Angle.Text) > 1.0)
            {
                MessageBox.Show("1이하로 입력해 주세요");
                return;
            }

            ClassCont.n_Moving_Pos_UVW_X1 = ClassCont.n_NOW_Pos_UVW_X1;

            ClassCont.n_Moving_Pos_UVW_X2 = ClassCont.n_NOW_Pos_UVW_X2 + Convert.ToDouble(textBox_R_Angle.Text);
            ClassCont.n_Moving_Pos_UVW_Y = ClassCont.n_NOW_Pos_UVW_Y - Convert.ToDouble(textBox_R_Angle.Text);

            UVW_Move();
        }

        private void button_UVW_Move_R_M_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(textBox_R_Angle.Text) > 1.0)
            {
                MessageBox.Show("1이하로 입력해 주세요");
                return;
            }

            ClassCont.n_Moving_Pos_UVW_X1 = ClassCont.n_NOW_Pos_UVW_X1;

            ClassCont.n_Moving_Pos_UVW_X2 = ClassCont.n_NOW_Pos_UVW_X2 - Convert.ToDouble(textBox_R_Angle.Text);
            ClassCont.n_Moving_Pos_UVW_Y = ClassCont.n_NOW_Pos_UVW_Y + Convert.ToDouble(textBox_R_Angle.Text);

            UVW_Move();
        }

        private void button_Vaccum_ON_Click(object sender, EventArgs e)
        {
            if(m_BoolVaccum)
            {
                SendVacuum(1);
                button_Vaccum_ON.BackColor = Color.DarkRed;
                button_Vaccum_OFF.BackColor = Color.Gainsboro;
            }
        }

        private void button_Vaccum_OFF_Click(object sender, EventArgs e)
        {
            if (m_BoolVaccum)
            {
                SendVacuum(2);
                button_Vaccum_OFF.BackColor = Color.DarkRed;
                button_Vaccum_ON.BackColor = Color.Gainsboro;
            }
        }

        private void button_AutoSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog SaveDir = new SaveFileDialog();
            SaveDir.Filter = "Text|*.txt";
            SaveDir.Title = "File save";
            SaveDir.ShowDialog();

            string[] insertStr = new string[10];

            if (SaveDir.FileName != "")
            {
                File.WriteAllText(SaveDir.FileName, string.Empty);
                File.AppendAllText(SaveDir.FileName, "SavePoint" + "\r\n");

                File.AppendAllText(SaveDir.FileName, label_Auto_X.Text + "_" + label_Auto_Y.Text + "_" + label_Auto_C.Text + "_" + label_Auto_Z.Text + "_" + label_Auto_UVWX1.Text + "_" + label_Auto_UVWX2.Text + "_" + label_Auto_UVWY.Text + "_" + label_SetAngle.Text + "_ \r\n");

                MessageBox.Show("저장 완료");
            }
        }

        private void button_AutoOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog OpenDir = new OpenFileDialog();
            OpenDir.Filter = "Text|*.txt";
            OpenDir.Title = "File open";
            OpenDir.ShowDialog();

            if (OpenDir.FileName == "")
                return;

            string strLine;
            string[] strData;
            string[] strDataFileName;

            Boolean boolRead = false;
            strDataFileName = OpenDir.FileName.Split('\\');
            int strLenght = strDataFileName.Length;

            label_SaveValue.Text = strDataFileName[strLenght - 1];

            try
            {
                StreamReader srTxt = new StreamReader(OpenDir.FileName);
                while ((strLine = srTxt.ReadLine()) != null)
                {
                    if (boolRead)
                    {
                        strData = strLine.Split('_');
                        label_Auto_X.Text = strData[0];
                        label_Auto_Y.Text = strData[1];
                        label_Auto_C.Text = strData[2];
                        label_Auto_Z.Text = strData[3];
                        label_Auto_UVWX1.Text = strData[4];
                        label_Auto_UVWX2.Text = strData[5];
                        label_Auto_UVWY.Text = strData[6];
                        //label_SetAngle.Text = strData[7];

                        ClassCont.n_NOW_AutoPos_X = Convert.ToDouble(strData[0]);
                        ClassCont.n_NOW_AutoPos_Y = Convert.ToDouble(strData[1]);
                        ClassCont.n_NOW_AutoPos_C = Convert.ToDouble(strData[2]);
                        ClassCont.n_NOW_AutoPos_Z = Convert.ToDouble(strData[3]);
                        ClassCont.n_NOW_AutoPos_UVW_X1 = Convert.ToDouble(strData[4]);
                        ClassCont.n_NOW_AutoPos_UVW_X2 = Convert.ToDouble(strData[5]);
                        ClassCont.n_NOW_AutoPos_UVW_Y = Convert.ToDouble(strData[6]);
                       // angles = Convert.ToDouble(strData[7]);

                        b_AutoPosSet = true;
                    }
                    else
                        if (strLine == "SavePoint")
                        boolRead = true;
                }

                srTxt.Close();
                if (boolRead)
                    MessageBox.Show("불러오기 완료");
                else
                    MessageBox.Show("파일 형식이 다릅니다");
            }
            catch
            {

            }
        }

        private void groupBox_CAMset_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton_Lind_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(checkBox_Rect.Checked)
            {
                switch (e.KeyCode)
                {
                    case Keys.Up:
                        n_Rect1_Y--;
                        break;
                    case Keys.Down:
                        n_Rect1_Y++;
                        break;
                    case Keys.Left:
                        n_Rect1_X--;
                        break;
                    case Keys.Right:
                        n_Rect1_X++;
                        break;
                }

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (checkBox_Rect.Checked)
            {
                n_Rect1_Y--;
                MovwRect1();
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (checkBox_Rect.Checked)
            {
                n_Rect1_Y++;
                MovwRect1();
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (checkBox_Rect.Checked)
            {
                n_Rect1_X--;
                MovwRect1();
            }
        
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (checkBox_Rect.Checked)
            {
                n_Rect1_X++;
                MovwRect1();
            }
            
        }

        public void MovwRect1()
        {

            //GetRectRGBData(frame, n_Rect1_X, n_Rect1_Y, 1);
            GetVideoRGBData(frame);

            Rect1_X_TOP_LEFT = n_Rect1_X - (Convert.ToInt32(textBox_Height.Text) / 2);
            Rect1_X_TOP_RIGHT = n_Rect1_X + (Convert.ToInt32(textBox_Height.Text) / 2);
            Rect1_Y_TOP = n_Rect1_Y - (Convert.ToInt32(textBox_Width.Text) / 2);
            Rect1_Y_BOTTOM = n_Rect1_Y + (Convert.ToInt32(textBox_Width.Text) / 2);

            pictureBoxIpl.Invalidate();
        }

        private void button_AutoPosSet_Click(object sender, EventArgs e)
        {

        }

        private void button_Send_Click(object sender, EventArgs e)
        {
            SendTestBoard(textBox1.Text);
        }

        string n_sSelecetModel;
        private void listView_List_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView_List.SelectedItems.Count != 0)
            {
                int SelectRow = listView_List.SelectedItems[0].Index;

                n_sSelecetModel = listView_List.Items[SelectRow].SubItems[0].Text;
            }

            label_SaveValue.Text = n_sSelecetModel;
            string strLine;
            string[] strData;

            Boolean boolRead = false;

            label_SaveValue.Text = n_sSelecetModel;

            try
            {
                StreamReader srTxt = new StreamReader(System.Windows.Forms.Application.StartupPath + "\\ModelList\\" + n_sSelecetModel + ".txt");
                while ((strLine = srTxt.ReadLine()) != null)
                {
                    if (boolRead)
                    {
                        strData = strLine.Split('_');
                        label_Auto_X.Text = strData[0];
                        label_Auto_Y.Text = strData[1];
                        label_Auto_C.Text = strData[2];
                        label_Auto_Z.Text = strData[3];
                        label_Auto_UVWX1.Text = strData[4];
                        label_Auto_UVWX2.Text = strData[5];
                        label_Auto_UVWY.Text = strData[6];
                        //label_SetAngle.Text = strData[7];

                        ClassCont.n_NOW_AutoPos_X = Convert.ToDouble(strData[0]);
                        ClassCont.n_NOW_AutoPos_Y = Convert.ToDouble(strData[1]);
                        ClassCont.n_NOW_AutoPos_C = Convert.ToDouble(strData[2]);
                        ClassCont.n_NOW_AutoPos_Z = Convert.ToDouble(strData[3]);
                        ClassCont.n_NOW_AutoPos_UVW_X1 = Convert.ToDouble(strData[4]);
                        ClassCont.n_NOW_AutoPos_UVW_X2 = Convert.ToDouble(strData[5]);
                        ClassCont.n_NOW_AutoPos_UVW_Y = Convert.ToDouble(strData[6]);
                        // angles = Convert.ToDouble(strData[7]);

                        b_AutoPosSet = true;
                    }
                    else
                        if (strLine == "SavePoint")
                        boolRead = true;
                }

                srTxt.Close();
                if (!boolRead)
                    MessageBox.Show("파일 형식이 다릅니다");
            }
            catch
            {

            }
        }

        private void textBox_Pos_X_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '.'))
            {
                e.Handled = true;
            }
        }

        Boolean Views = false;
        private void button1_Click(object sender, EventArgs e)
        {
            if(!Views)
            {
                pictureBoxIpl_2.Visible = true;
                pictureBox.Visible = true;
                Views = true;
                OcalButtonSet();
            }
            else
            {
                Views = false;
                pictureBoxIpl_2.Visible = false;
                pictureBox.Visible = false;
            }
        }

        private void button_R_Value_Click(object sender, EventArgs e)
        {
            angles = Convert.ToDouble(textBox_R_Value.Text);
        }

        private void pictureBoxIpl_MouseMove(object sender, MouseEventArgs e)
        {
            MouseEventArgs me = (MouseEventArgs)e;
            System.Drawing.Point pt_text = me.Location;
            label_X.Text = me.X.ToString();
            label_Y.Text = me.Y.ToString();
        }

        private void button_Move_UWVS_Click(object sender, EventArgs e)
        {
            ClassCont.n_Moving_Pos_UVW_X1 = Convert.ToDouble(label_Auto_UVWX1.Text);
            ClassCont.n_Moving_Pos_UVW_X2 = Convert.ToDouble(label_Auto_UVWX2.Text);
            ClassCont.n_Moving_Pos_UVW_Y = Convert.ToDouble(label_Auto_UVWY.Text);

            UVW_Move();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(b_RectValue)
            {
                b_RectValue = false;
            }
            else
            {
                b_RectValue = true;
            }
        }

        private void pictureBoxIpl_Click(object sender, EventArgs e)
        {
            if(b_RectValue)
            {
                MouseEventArgs me = (MouseEventArgs)e;
                System.Drawing.Point pt_text = me.Location;

                if(radioButton_Rect.Checked)
                {
                    n_Rect1_X = me.X;
                    n_Rect1_Y = me.Y;

                    //GetRectRGBData(frame, n_Rect1_X, n_Rect1_Y, 1);
                    //GetVideoRGBData(frame);

                    Rect1_X_TOP_LEFT = n_Rect1_X - (Convert.ToInt32(textBox_Height.Text) / 2);
                    Rect1_X_TOP_RIGHT = n_Rect1_X + (Convert.ToInt32(textBox_Height.Text) / 2);
                    Rect1_Y_TOP = n_Rect1_Y - (Convert.ToInt32(textBox_Width.Text) / 2);
                    Rect1_Y_BOTTOM = n_Rect1_Y + (Convert.ToInt32(textBox_Width.Text) / 2);

                }
                else if (radioButton_Rect2.Checked)
                {
                    n_Rect2_X = me.X;
                    n_Rect2_Y = me.Y;

                    //GetRectRGBData(frame, n_Rect2_X, n_Rect2_Y, 2);
                    //GetVideoRGBData(frame);

                    Rect2_X_TOP_LEFT = n_Rect2_X - (Convert.ToInt32(textBox_Height.Text) / 2);
                    Rect2_X_TOP_RIGHT = n_Rect2_X + (Convert.ToInt32(textBox_Height.Text) / 2);
                    Rect2_Y_TOP = n_Rect2_Y - (Convert.ToInt32(textBox_Width.Text) / 2);
                    Rect2_Y_BOTTOM = n_Rect2_Y + (Convert.ToInt32(textBox_Width.Text) / 2);
                }

                pictureBoxIpl.Invalidate();
            }
        }

        private void radioButton_Rect_CheckedChanged(object sender, EventArgs e)
        {

        }

        //*************************************************************************************************************************************************************************
        private void timer_Angle_Tick(object sender, EventArgs e)
        {
            if(radioButton_R_Plus.Checked)
                angles += 0.5;
            else
                angles -= 0.5;

            label_Angle.Text = angles.ToString("N1");
            if (!sobleBool)
            {
                pictureBoxIpl_2.ImageIpl = SetMatrix(frame);
            }
            else
            {
                pictureBoxIpl_2.ImageIpl = SetMatrix(imageChange);
            }

            GetCameraPixelData();

            if(radioButton_Plus.Checked)
                SetCameraPixelData();
            else if (radioButton_Lind.Checked)
                SetCameraPixelDataLine();
            else
                SetCameraPixelDataLine2();

            if(ComparePercnet < ComparePercnetV2)
            {
                timer_Angle.Stop();
            }
            else
            {
                ComparePercnetV2 = ComparePercnet;
            }
        }

        public Color SetColorRED_Out_3(int Xred, int Yred)
        {
            Color rtnColor;

            if (!checkBox_side.Checked)
                rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, m_ColorValue[Xred, Yred].Green, m_ColorValue[Xred, Yred].Blue);
            else
                rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, 100, m_ColorValue[Xred, Yred].Blue);

            return rtnColor;
        }

        public Color SetColorRED_Out_4(int Xred, int Yred)
        {
            Color rtnColor;

            if (!checkBox_side.Checked)
                rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, m_ColorValue[Xred, Yred].Green, m_ColorValue[Xred, Yred].Blue);
            else
                rtnColor = Color.FromArgb(m_ColorValue[Xred, Yred].Red, 100, m_ColorValue[Xred, Yred].Blue);

            return rtnColor;
        }

        public bool CompareColorData(int color_R, int color_G, int Color_B)
        {
            bool rtn = false;

            if (color_R > ColorCompaerRED || color_G > ColorCompaerGREEN || Color_B > ColorCompaerBLUE)
            {
                rtn = true;
            }

            return rtn;
        }

        public Color SetColorRED(int Xred, int Yred)
        {
            Color rtnColor;

            rtnColor = Color.FromArgb(230, m_ColorValue[Xred, Yred].Green, m_ColorValue[Xred, Yred].Blue);

            return rtnColor;
        }

        public void GetVideoRGBData(Mat rgb_mat)
        {
            ColorCompaerRED = rgb_mat.At<Vec3b>(320, 240)[2] - 10;
            ColorCompaerBLUE = rgb_mat.At<Vec3b>(320, 240)[0] - 10;
            ColorCompaerGREEN = rgb_mat.At<Vec3b>(320, 240)[1] - 10;

            label_RED.Text = ColorCompaerRED.ToString();
            label_GREEN.Text = ColorCompaerGREEN.ToString();
            label_BLUE.Text = ColorCompaerBLUE.ToString();

            brights = (ColorCompaerRED + ColorCompaerBLUE + ColorCompaerGREEN) / 3;
            label_br.Text = brights.ToString();
        }
    }
}
