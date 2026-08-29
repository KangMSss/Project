using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Resources;


namespace AutoAling
{
    public partial class Loding : Form
    {
        private static Boolean isClosed = false;
        Bitmap bit;

        public Loding()
        {
            InitializeComponent();
            this.Opacity = 0.8f;
        }

        public static void Splashshow()
        {
            System.Diagnostics.Process process = System.Diagnostics.Process.GetCurrentProcess();
            Control mainWindow = Control.FromChildHandle(process.MainWindowHandle);

            isClosed = false;
            Thread thread = new Thread(new ParameterizedThreadStart(ThreadShowWait));
            thread.Start(new object[] { mainWindow });
        }

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        public static void SplashClose(Form formFront)
        {
            isClosed = true;
            SetForegroundWindow(formFront.Handle);
            formFront.BringToFront();
        }


        private static void ThreadShowWait(object obj)
        {
            object[] objParam = obj as object[];
            Loding splashWnd = new Loding();
            Control mainWindow = objParam[0] as Control;

            if (mainWindow != null)
            {
                splashWnd.StartPosition = FormStartPosition.Manual;
                splashWnd.Location = new Point(mainWindow.Location.X + (mainWindow.Width - splashWnd.Width) / 2, mainWindow.Location.Y + 240);
            }
            else
            {
                splashWnd.StartPosition = FormStartPosition.CenterScreen;
            }

            splashWnd.Show();
            splashWnd.BringToFront();

            while (!isClosed)
            {
                Application.DoEvents();
                Thread.Sleep(100);
            }

            if (splashWnd != null)
            {
                splashWnd.CloseForce();
            }
        }

        public void CloseForce()
        {
            cannotClose = false;
            this.Close();
        }

        private bool cannotClose = true;

        protected override void OnClosing(CancelEventArgs e)
        {
            if (cannotClose)
            {
                e.Cancel = true;
                return;
            }

            base.OnClosing(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            ResourceManager rm = Properties.Resources.ResourceManager;
            Bitmap normal = (Bitmap)rm.GetObject("Spin-1s-200px");
            bit = new Bitmap(normal);
            ImageAnimator.Animate(bit, new EventHandler(this.OnFrameChaged));

            base.OnLoad(e);
        }

        private void OnFrameChaged(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void Loding_Load(object sender, EventArgs e)
        {

        }
    }
}
