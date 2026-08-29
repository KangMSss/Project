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
    public partial class WeatherExp : Form
    {
        public WeatherExp()
        {
            InitializeComponent();
        }

        private void WeatherExp_Load(object sender, EventArgs e)
        {
            webBrowser.Navigate("http://www.kma.go.kr/index.jsp");
        }
    }
}
