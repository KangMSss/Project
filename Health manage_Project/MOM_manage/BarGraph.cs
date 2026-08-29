using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

using System.Drawing.Drawing2D;

namespace MOM_manage
{
    class BarGraph
    {

        public static float BAR_WIDTH = 20; // 차트 바의 두께

        public static int m_nBarCount = 12;

        public static int m_nWidth = 0;
        public static int m_nHeight = 0;

        public static Graphics m_gGraphic;

        public static bool m_bBarRound = false;

        public static float[] m_fValue = new float[100];
        public static float m_fValueMax = 0;
        public static Boolean m_bTwinBar;

        public static Color[] m_BarClolr = new Color[100];

        public static Bitmap m_bmpGraph;

        public BarGraph()
        {

            for (int i = 0; i < 100; i++)
                m_BarClolr[i] = Color.DeepSkyBlue;
            
        }

        ~BarGraph()//소멸자 호출
        {

            m_bmpGraph.Dispose();

        }

        public void SetSize(int nWidth, int nHeight)
        {

            m_nWidth = nWidth;
            m_nHeight = nHeight;

        }

        public void BarCount(int nCount)
        {

            m_nBarCount = nCount;

        }

        public void BarRound(bool bRound)
        {

            m_bBarRound = bRound;

        }

        public void SetValue(int nIndex, float fValue)
        {

            m_fValue[nIndex] = fValue;

        }

        public void SetBarColor(int nIndex, Color colorVal)
        {

            m_BarClolr[nIndex] = colorVal;

        }

        public static void SetChartBar(float fValMax, float fWidth, int nWidth, int nHeight, int nCount, Boolean bRound, Boolean bTwin)
        {

            m_fValueMax = fValMax;
            m_nWidth = nWidth;
            m_nHeight = nHeight;
            m_nBarCount = nCount;
            m_bBarRound = bRound;
            m_bTwinBar = bTwin;
            BAR_WIDTH = fWidth;

        }

        public static Bitmap Draw()
        {

            m_bmpGraph = new Bitmap(m_nWidth, m_nHeight);

            m_gGraphic = Graphics.FromImage(m_bmpGraph);

            m_gGraphic.SmoothingMode = SmoothingMode.AntiAlias;

            DrawBack();
            
            //DrawBar();

            DrawGrid();

            return m_bmpGraph;

        }

        public static void DrawBack()
        {

            // Grahp Background.

            // Create a SolidBrush object.
            SolidBrush whiteBrush = new SolidBrush(Color.Transparent);  //배경색

            // Fill the rectangle.
            m_gGraphic.FillRectangle(whiteBrush, 0, 0, m_nWidth - 1, m_nHeight - 1);

            // 테두리 라인 처리.
            var blackPen = new Pen(Color.Green, 3);

            var p1 = new Point(0, 0);
            var p2 = new Point(0 + m_nWidth - 1, 0);
            var p3 = new Point(0 + m_nWidth - 1, 0 + m_nHeight - 1);
            var p4 = new Point(0, 0 + m_nHeight - 1);

            Point[] curvePoints = {p1, p2, p3, p4};

            m_gGraphic.DrawPolygon(blackPen, curvePoints);

        }

        public static void DrawGrid()
        {
            //GDI+ 관련 자료 
            float[] dashes = {2, 2};

            Pen grayPen = new Pen(Color.Gray, 2);
            grayPen.DashPattern = dashes;
            m_gGraphic.DrawLine(grayPen
                        , new Point(20, m_nHeight - 20)
                        , new Point(m_nWidth - 20, m_nHeight - 20));

            m_gGraphic.DrawLine(grayPen
                        , new Point(20, 20)
                        , new Point(20, m_nHeight - 25));

        }

        public static void DrawBar()
        {

            //Random random = new Random();

            float fMax = 0;
            for (int i = 0; i < m_nBarCount; i++)
                if (fMax < m_fValue[i])
                    fMax = m_fValue[i];

            fMax *= 1.1f;

            for (int i = 0; i < m_nBarCount; i++)
            {

                // float nValue = random.Next(0, 100);

                float fValue = m_fValue[i];

                if (fValue == 0)
                    continue;

                float fDistance = ((m_nWidth - 40) / m_nBarCount);
                float fLeft = 20 + (fDistance * i) + (fDistance / 2);

                if (i % 2 == 1)
                    fLeft -= fDistance / 2;


                float fHeight = (m_nHeight - 40) * ((float)fValue / fMax);
                float fTop = m_nHeight - 20 - fHeight + 5;

                //Pen myPen = new Pen(Color.Blue, BAR_WIDTH);
                //this.m_BarClolr[nIndex] = colorVal;

                Pen pen = new Pen(m_BarClolr[i], BAR_WIDTH);

                float fCapSize = 0;

                if (m_bBarRound)
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    fCapSize = BAR_WIDTH / 2;
                }

                // 쉐도우.
                Pen grayPen = new Pen(Color.LightGray, BAR_WIDTH);
                if (m_bBarRound)
                {
                    grayPen.StartCap = LineCap.Round;
                    grayPen.EndCap = LineCap.Round;
                    fCapSize = BAR_WIDTH / 2;
                }
                m_gGraphic.DrawLine(grayPen, fLeft + 5, fTop + fCapSize + 5, fLeft + 5, m_nHeight - 20 - fCapSize + 5);

                m_gGraphic.DrawLine(pen, fLeft, fTop + fCapSize, fLeft, m_nHeight - 20 - fCapSize);

            }

        }

        public static Bitmap DrawChart(int nIndex, float fValue, Color colorVal)
        {

            float fDistance = ((m_nWidth - 40) / m_nBarCount);
            float fLeft = 20 + (fDistance * nIndex) + (fDistance / 2);

            float fHeight = (m_nHeight - 40) * ((float)fValue / m_fValueMax);
            float fTop = m_nHeight - 20 - fHeight + 5;

            if (m_bTwinBar)
                if(nIndex % 2 == 1)
                    fLeft -= fDistance / 2;

            Pen pen = new Pen(colorVal, BAR_WIDTH);

            float fCapSize = 0;

            if (m_bBarRound)
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                fCapSize = BAR_WIDTH / 2;
            }

            // 쉐도우.
            Pen grayPen = new Pen(Color.LightGray, BAR_WIDTH);
            if (m_bBarRound)
            {
                grayPen.StartCap = LineCap.Round;
                grayPen.EndCap = LineCap.Round;
                fCapSize = BAR_WIDTH / 2;
            }
            //m_gGraphic.DrawLine(grayPen, fLeft + 5, fTop + fCapSize + 5, fLeft + 5, m_nHeight - 20 - fCapSize + 5);

            m_gGraphic.DrawLine(pen, fLeft, fTop + fCapSize, fLeft, m_nHeight - 20 - fCapSize);

            return m_bmpGraph;
        }
        
    }

}
