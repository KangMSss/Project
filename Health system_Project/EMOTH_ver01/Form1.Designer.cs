namespace EMOTH_ver01
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.openFileDialogs = new System.Windows.Forms.OpenFileDialog();
            this.p_Web = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.webBrowser = new System.Windows.Forms.WebBrowser();
            this.p_Buttons = new EMOTH_ver01.Buffer_Panel();
            this.lb_Web = new EMOTH_ver01.Buffer_Label();
            this.lb_Video = new EMOTH_ver01.Buffer_Label();
            this.lb_Music = new EMOTH_ver01.Buffer_Label();
            this.btn_BackBtn2 = new EMOTH_ver01.Buffer_Button();
            this.btn_WebSerch = new EMOTH_ver01.Buffer_Button();
            this.txt_WebAdr = new EMOTH_ver01.Buffer_TextBox();
            this.btn_WebHome = new EMOTH_ver01.Buffer_Button();
            this.btn_WebFront = new EMOTH_ver01.Buffer_Button();
            this.btn_WebBack = new EMOTH_ver01.Buffer_Button();
            this.p_Video = new EMOTH_ver01.Buffer_Panel();
            this.btn_BackBtn1 = new EMOTH_ver01.Buffer_Button();
            this.label6 = new EMOTH_ver01.Buffer_Label();
            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.lb_Filenames = new EMOTH_ver01.Buffer_Label();
            this.btn_Open = new EMOTH_ver01.Buffer_Button();
            this.panel2 = new EMOTH_ver01.Buffer_Panel();
            this.lb_Timer_View = new EMOTH_ver01.Buffer_Label();
            this.Pic_Web = new EMOTH_ver01.Buffer_PictureBox();
            this.Pic_Video = new EMOTH_ver01.Buffer_PictureBox();
            this.Pic_Music = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox13 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_exerMain = new EMOTH_ver01.Buffer_Panel();
            this.lb_Main_Start = new EMOTH_ver01.Buffer_Label();
            this.lb_Main_Status = new EMOTH_ver01.Buffer_Label();
            this.pic_Main_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_Main_Weight = new EMOTH_ver01.Buffer_Label();
            this.ch_Main1_Chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label25 = new EMOTH_ver01.Buffer_Label();
            this.pic_Main_Minus = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Main_Start = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Main_Plus = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Main_Weight = new EMOTH_ver01.Buffer_PictureBox();
            this.label21 = new EMOTH_ver01.Buffer_Label();
            this.label16 = new EMOTH_ver01.Buffer_Label();
            this.label15 = new EMOTH_ver01.Buffer_Label();
            this.lb_Main_Weight_Txt = new EMOTH_ver01.Buffer_Label();
            this.label23 = new EMOTH_ver01.Buffer_Label();
            this.lb_Main_Rep = new EMOTH_ver01.Buffer_Label();
            this.label14 = new EMOTH_ver01.Buffer_Label();
            this.lb_Main_Set = new EMOTH_ver01.Buffer_Label();
            this.lb_Main_Speed = new EMOTH_ver01.Buffer_Label();
            this.lb_Main_PK = new EMOTH_ver01.Buffer_Label();
            this.lb_Main_Mode = new EMOTH_ver01.Buffer_Label();
            this.label13 = new EMOTH_ver01.Buffer_Label();
            this.pictureBox10 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_exetMain2 = new System.Windows.Forms.Panel();
            this.pic_Main2_Image = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_Main2_Start = new EMOTH_ver01.Buffer_Label();
            this.lb_Main2_Set = new EMOTH_ver01.Buffer_Label();
            this.ch_Main2_Chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pic_Main2_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_Main2_Status = new EMOTH_ver01.Buffer_Label();
            this.label4 = new EMOTH_ver01.Buffer_Label();
            this.label40 = new EMOTH_ver01.Buffer_Label();
            this.pic_Main2_Minus = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Main2_Plus = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Main2_Set = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Main2_Start = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_Main2_ImageCnt = new EMOTH_ver01.Buffer_Label();
            this.pic_Main2_Next = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Main2_Again = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_Main2_image_Name = new EMOTH_ver01.Buffer_Label();
            this.label39 = new EMOTH_ver01.Buffer_Label();
            this.label35 = new EMOTH_ver01.Buffer_Label();
            this.label31 = new EMOTH_ver01.Buffer_Label();
            this.label30 = new EMOTH_ver01.Buffer_Label();
            this.lb_Main2_Weight = new EMOTH_ver01.Buffer_Label();
            this.lb_Main2_Speed = new EMOTH_ver01.Buffer_Label();
            this.lb_Main2_PK = new EMOTH_ver01.Buffer_Label();
            this.lb_Main2_REP = new EMOTH_ver01.Buffer_Label();
            this.lb_Main2_Set_Txt = new EMOTH_ver01.Buffer_Label();
            this.label29 = new EMOTH_ver01.Buffer_Label();
            this.btn_Close = new EMOTH_ver01.Buffer_Button();
            this.p_selExer = new EMOTH_ver01.Buffer_Panel();
            this.label3 = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_Image = new EMOTH_ver01.Buffer_Label();
            this.lb_Height = new EMOTH_ver01.Buffer_Label();
            this.lb_DEL_Image = new EMOTH_ver01.Buffer_Label();
            this.lb_Low = new EMOTH_ver01.Buffer_Label();
            this.lb_CLEAR_Image = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_LIST_5 = new EMOTH_ver01.Buffer_Label();
            this.lb_Middle = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_LIST_4 = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_LIST_3 = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_LIST_2 = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_LIST_1 = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_5 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelExer_Set = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_4 = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_3 = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_2 = new EMOTH_ver01.Buffer_Label();
            this.lb_ADD_1 = new EMOTH_ver01.Buffer_Label();
            this.lb_Exe_Select_Count = new EMOTH_ver01.Buffer_Label();
            this.lb_Exe_Status = new EMOTH_ver01.Buffer_Label();
            this.pic_SelExer_Set = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelExer_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_Exe_Name = new EMOTH_ver01.Buffer_Label();
            this.pic_ADD_LIST_DOWN = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_LIST_UP = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_DOWN = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_UP = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_LIST_5 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_LIST_4 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_LIST_2 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_LIST_3 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_LIST_1 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_5 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_4 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_3 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_2 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_1 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_CLEAR_Image = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Middle = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_DEL_Image = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Low = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_ADD_Image = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Exe_Image = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Height = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox3 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_Login = new EMOTH_ver01.Buffer_Panel();
            this.btn_Guest = new EMOTH_ver01.Buffer_Button();
            this.btn_Login = new EMOTH_ver01.Buffer_Button();
            this.txt_LoginPwd = new EMOTH_ver01.Buffer_TextBox();
            this.txt_LoginID = new EMOTH_ver01.Buffer_TextBox();
            this.pictureBox2 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_exerMethod = new EMOTH_ver01.Buffer_Panel();
            this.lb_Timer = new EMOTH_ver01.Buffer_Label();
            this.lb_Speed = new EMOTH_ver01.Buffer_Label();
            this.pic_exerMethod_Skip = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_exerMethod_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_PeakPower = new EMOTH_ver01.Buffer_Label();
            this.pic_Timer = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Speed = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_PeakPower = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox6 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_exerWeight = new EMOTH_ver01.Buffer_Panel();
            this.lb_eW_Weight_Set = new EMOTH_ver01.Buffer_Label();
            this.pic_eW_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_eW_Weight_Set = new EMOTH_ver01.Buffer_PictureBox();
            this.label5 = new EMOTH_ver01.Buffer_Label();
            this.lb_eW_Weight = new EMOTH_ver01.Buffer_Label();
            this.pic_eW_Minus = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_eW_Plus = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox7 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_timeSet = new System.Windows.Forms.Panel();
            this.lb_Time_Set = new EMOTH_ver01.Buffer_Label();
            this.pic_Time_Set = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Time_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.label12 = new EMOTH_ver01.Buffer_Label();
            this.label9 = new EMOTH_ver01.Buffer_Label();
            this.lb_Count = new EMOTH_ver01.Buffer_Label();
            this.pic_Count_Minus = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_Time = new EMOTH_ver01.Buffer_Label();
            this.pic_Count_Plus = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Time_Minus = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Time_Plus = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox9 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_selKind = new EMOTH_ver01.Buffer_Panel();
            this.lb_Select_Pro = new EMOTH_ver01.Buffer_Label();
            this.lb_Select_Sport = new EMOTH_ver01.Buffer_Label();
            this.pic_SelKind_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Select_Pro = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_Select_Sport = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox11 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_exerMeter = new System.Windows.Forms.Panel();
            this.lb_Meter_Status = new EMOTH_ver01.Buffer_Label();
            this.lb_Meter_Set = new EMOTH_ver01.Buffer_Label();
            this.Pic_Meter_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_Meter3 = new EMOTH_ver01.Buffer_Label();
            this.lb_Meter2 = new EMOTH_ver01.Buffer_Label();
            this.lb_Meter1 = new EMOTH_ver01.Buffer_Label();
            this.Pic_Meter_Set = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_MeterTxt_3 = new EMOTH_ver01.Buffer_Label();
            this.pic_Meter3 = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_MeterTxt_2 = new EMOTH_ver01.Buffer_Label();
            this.pic_Meter2 = new EMOTH_ver01.Buffer_PictureBox();
            this.lb_MeterTxt_1 = new EMOTH_ver01.Buffer_Label();
            this.pic_Meter1 = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox8 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_selPro = new EMOTH_ver01.Buffer_Panel();
            this.lb_SelectMode = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_Status = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_9 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_8 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_7 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_6 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_5 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_4 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_3 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_2 = new EMOTH_ver01.Buffer_Label();
            this.lb_SelectMode_1 = new EMOTH_ver01.Buffer_Label();
            this.pic_SelectNext = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectAgain = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_Back = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_9 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_6 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_8 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_5 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_3 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_7 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_2 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_4 = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_SelectMode_1 = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox12 = new EMOTH_ver01.Buffer_PictureBox();
            this.p_TrnSelect = new EMOTH_ver01.Buffer_Panel();
            this.lb_ProgramExe = new EMOTH_ver01.Buffer_Label();
            this.lb_AdminExe = new EMOTH_ver01.Buffer_Label();
            this.lb_FreeExe = new EMOTH_ver01.Buffer_Label();
            this.pic_ProgramExe = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_AdminExe = new EMOTH_ver01.Buffer_PictureBox();
            this.pic_FreeExe = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox5 = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox4 = new EMOTH_ver01.Buffer_PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.p_Web.SuspendLayout();
            this.panel1.SuspendLayout();
            this.p_Buttons.SuspendLayout();
            this.p_Video.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Web)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Video)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Music)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox13)).BeginInit();
            this.p_exerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ch_Main1_Chart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Minus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Start)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Plus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Weight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            this.p_exetMain2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ch_Main2_Chart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Minus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Plus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Set)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Start)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Next)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Again)).BeginInit();
            this.p_selExer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelExer_Set)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelExer_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_DOWN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_UP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_DOWN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_UP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CLEAR_Image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Middle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_DEL_Image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Low)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_Image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Exe_Image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Height)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.p_Login.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.p_exerMethod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_exerMethod_Skip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_exerMethod_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Timer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Speed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_PeakPower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.p_exerWeight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_eW_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_eW_Weight_Set)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_eW_Minus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_eW_Plus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            this.p_timeSet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Time_Set)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Time_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Count_Minus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Count_Plus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Time_Minus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Time_Plus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            this.p_selKind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelKind_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Select_Pro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Select_Sport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).BeginInit();
            this.p_exerMeter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Meter_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Meter_Set)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Meter3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Meter2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Meter1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            this.p_selPro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectNext)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectAgain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_Back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox12)).BeginInit();
            this.p_TrnSelect.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ProgramExe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_AdminExe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_FreeExe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // openFileDialogs
            // 
            this.openFileDialogs.FileName = "openFileDialogs";
            // 
            // p_Web
            // 
            this.p_Web.BackColor = System.Drawing.SystemColors.ControlDark;
            this.p_Web.Controls.Add(this.btn_BackBtn2);
            this.p_Web.Controls.Add(this.btn_WebSerch);
            this.p_Web.Controls.Add(this.txt_WebAdr);
            this.p_Web.Controls.Add(this.btn_WebHome);
            this.p_Web.Controls.Add(this.btn_WebFront);
            this.p_Web.Controls.Add(this.btn_WebBack);
            this.p_Web.Controls.Add(this.panel1);
            this.p_Web.Location = new System.Drawing.Point(358, 870);
            this.p_Web.Name = "p_Web";
            this.p_Web.Size = new System.Drawing.Size(47, 53);
            this.p_Web.TabIndex = 14;
            this.p_Web.Visible = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.panel1.Controls.Add(this.webBrowser);
            this.panel1.Location = new System.Drawing.Point(0, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(760, 250);
            this.panel1.TabIndex = 15;
            // 
            // webBrowser
            // 
            this.webBrowser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser.Location = new System.Drawing.Point(0, 0);
            this.webBrowser.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser.Name = "webBrowser";
            this.webBrowser.Size = new System.Drawing.Size(760, 250);
            this.webBrowser.TabIndex = 0;
            // 
            // p_Buttons
            // 
            this.p_Buttons.BackColor = System.Drawing.Color.Transparent;
            this.p_Buttons.Controls.Add(this.lb_Web);
            this.p_Buttons.Controls.Add(this.lb_Video);
            this.p_Buttons.Controls.Add(this.Pic_Web);
            this.p_Buttons.Controls.Add(this.lb_Music);
            this.p_Buttons.Controls.Add(this.Pic_Video);
            this.p_Buttons.Controls.Add(this.Pic_Music);
            this.p_Buttons.Controls.Add(this.pictureBox13);
            this.p_Buttons.Location = new System.Drawing.Point(4, 790);
            this.p_Buttons.Name = "p_Buttons";
            this.p_Buttons.Size = new System.Drawing.Size(206, 188);
            this.p_Buttons.TabIndex = 15;
            // 
            // lb_Web
            // 
            this.lb_Web.Font = new System.Drawing.Font("맑은 고딕", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Web.ForeColor = System.Drawing.Color.White;
            this.lb_Web.Location = new System.Drawing.Point(0, 0);
            this.lb_Web.Name = "lb_Web";
            this.lb_Web.Size = new System.Drawing.Size(150, 150);
            this.lb_Web.TabIndex = 17;
            this.lb_Web.Text = "WEB";
            this.lb_Web.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Web.Click += new System.EventHandler(this.lb_Web_Click);
            // 
            // lb_Video
            // 
            this.lb_Video.Font = new System.Drawing.Font("맑은 고딕", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Video.ForeColor = System.Drawing.Color.White;
            this.lb_Video.Location = new System.Drawing.Point(0, 0);
            this.lb_Video.Name = "lb_Video";
            this.lb_Video.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lb_Video.Size = new System.Drawing.Size(150, 150);
            this.lb_Video.TabIndex = 16;
            this.lb_Video.Text = "Video";
            this.lb_Video.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Video.Click += new System.EventHandler(this.lb_Video_Click);
            // 
            // lb_Music
            // 
            this.lb_Music.Font = new System.Drawing.Font("맑은 고딕", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Music.ForeColor = System.Drawing.Color.White;
            this.lb_Music.Location = new System.Drawing.Point(0, 0);
            this.lb_Music.Name = "lb_Music";
            this.lb_Music.Size = new System.Drawing.Size(150, 150);
            this.lb_Music.TabIndex = 1;
            this.lb_Music.Text = "Music";
            this.lb_Music.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Music.Click += new System.EventHandler(this.lb_Music_Click);
            // 
            // btn_BackBtn2
            // 
            this.btn_BackBtn2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_BackBtn2.Location = new System.Drawing.Point(685, 5);
            this.btn_BackBtn2.Name = "btn_BackBtn2";
            this.btn_BackBtn2.Size = new System.Drawing.Size(75, 26);
            this.btn_BackBtn2.TabIndex = 14;
            this.btn_BackBtn2.Text = "뒤로가기";
            this.btn_BackBtn2.UseVisualStyleBackColor = true;
            this.btn_BackBtn2.Click += new System.EventHandler(this.btn_BackBtn2_Click);
            // 
            // btn_WebSerch
            // 
            this.btn_WebSerch.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_WebSerch.Location = new System.Drawing.Point(582, 5);
            this.btn_WebSerch.Name = "btn_WebSerch";
            this.btn_WebSerch.Size = new System.Drawing.Size(75, 26);
            this.btn_WebSerch.TabIndex = 20;
            this.btn_WebSerch.Text = "Serch";
            this.btn_WebSerch.UseVisualStyleBackColor = true;
            this.btn_WebSerch.Click += new System.EventHandler(this.btn_WebSerch_Click);
            // 
            // txt_WebAdr
            // 
            this.txt_WebAdr.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_WebAdr.Location = new System.Drawing.Point(174, 5);
            this.txt_WebAdr.Multiline = true;
            this.txt_WebAdr.Name = "txt_WebAdr";
            this.txt_WebAdr.Size = new System.Drawing.Size(402, 25);
            this.txt_WebAdr.TabIndex = 19;
            // 
            // btn_WebHome
            // 
            this.btn_WebHome.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_WebHome.Location = new System.Drawing.Point(95, 5);
            this.btn_WebHome.Name = "btn_WebHome";
            this.btn_WebHome.Size = new System.Drawing.Size(75, 26);
            this.btn_WebHome.TabIndex = 18;
            this.btn_WebHome.Text = "HOME";
            this.btn_WebHome.UseVisualStyleBackColor = true;
            this.btn_WebHome.Click += new System.EventHandler(this.btn_WebHome_Click);
            // 
            // btn_WebFront
            // 
            this.btn_WebFront.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_WebFront.Location = new System.Drawing.Point(49, 5);
            this.btn_WebFront.Name = "btn_WebFront";
            this.btn_WebFront.Size = new System.Drawing.Size(40, 26);
            this.btn_WebFront.TabIndex = 17;
            this.btn_WebFront.Text = "▶";
            this.btn_WebFront.UseVisualStyleBackColor = true;
            this.btn_WebFront.Click += new System.EventHandler(this.btn_WebFront_Click);
            // 
            // btn_WebBack
            // 
            this.btn_WebBack.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_WebBack.Location = new System.Drawing.Point(3, 5);
            this.btn_WebBack.Name = "btn_WebBack";
            this.btn_WebBack.Size = new System.Drawing.Size(40, 26);
            this.btn_WebBack.TabIndex = 16;
            this.btn_WebBack.Text = "◀";
            this.btn_WebBack.UseVisualStyleBackColor = true;
            this.btn_WebBack.Click += new System.EventHandler(this.btn_WebBack_Click);
            // 
            // p_Video
            // 
            this.p_Video.BackColor = System.Drawing.SystemColors.ControlDark;
            this.p_Video.Controls.Add(this.btn_BackBtn1);
            this.p_Video.Controls.Add(this.label6);
            this.p_Video.Controls.Add(this.axWindowsMediaPlayer1);
            this.p_Video.Controls.Add(this.lb_Filenames);
            this.p_Video.Controls.Add(this.btn_Open);
            this.p_Video.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.p_Video.Location = new System.Drawing.Point(274, 874);
            this.p_Video.Name = "p_Video";
            this.p_Video.Size = new System.Drawing.Size(57, 49);
            this.p_Video.TabIndex = 10;
            this.p_Video.Visible = false;
            // 
            // btn_BackBtn1
            // 
            this.btn_BackBtn1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_BackBtn1.Location = new System.Drawing.Point(682, 3);
            this.btn_BackBtn1.Name = "btn_BackBtn1";
            this.btn_BackBtn1.Size = new System.Drawing.Size(75, 26);
            this.btn_BackBtn1.TabIndex = 13;
            this.btn_BackBtn1.Text = "뒤로가기";
            this.btn_BackBtn1.UseVisualStyleBackColor = true;
            this.btn_BackBtn1.Click += new System.EventHandler(this.btn_BackBtn1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(100, 8);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 17);
            this.label6.TabIndex = 12;
            this.label6.Text = "File Name : ";
            // 
            // axWindowsMediaPlayer1
            // 
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new System.Drawing.Point(0, 30);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayer1.OcxState")));
            this.axWindowsMediaPlayer1.Size = new System.Drawing.Size(768, 560);
            this.axWindowsMediaPlayer1.TabIndex = 0;
            // 
            // lb_Filenames
            // 
            this.lb_Filenames.AutoSize = true;
            this.lb_Filenames.BackColor = System.Drawing.Color.Transparent;
            this.lb_Filenames.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Filenames.Location = new System.Drawing.Point(174, 8);
            this.lb_Filenames.Name = "lb_Filenames";
            this.lb_Filenames.Size = new System.Drawing.Size(0, 17);
            this.lb_Filenames.TabIndex = 11;
            // 
            // btn_Open
            // 
            this.btn_Open.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_Open.Location = new System.Drawing.Point(3, 3);
            this.btn_Open.Name = "btn_Open";
            this.btn_Open.Size = new System.Drawing.Size(75, 26);
            this.btn_Open.TabIndex = 6;
            this.btn_Open.Text = "열기";
            this.btn_Open.UseVisualStyleBackColor = true;
            this.btn_Open.Click += new System.EventHandler(this.btn_Open_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DimGray;
            this.panel2.Controls.Add(this.lb_Timer_View);
            this.panel2.Controls.Add(this.btn_Close);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(768, 60);
            this.panel2.TabIndex = 2;
            // 
            // lb_Timer_View
            // 
            this.lb_Timer_View.BackColor = System.Drawing.Color.Transparent;
            this.lb_Timer_View.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Timer_View.ForeColor = System.Drawing.Color.White;
            this.lb_Timer_View.Location = new System.Drawing.Point(12, 14);
            this.lb_Timer_View.Name = "lb_Timer_View";
            this.lb_Timer_View.Size = new System.Drawing.Size(262, 35);
            this.lb_Timer_View.TabIndex = 1;
            this.lb_Timer_View.Text = "label6";
            this.lb_Timer_View.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Pic_Web
            // 
            this.Pic_Web.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pic_Web.BackgroundImage")));
            this.Pic_Web.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Pic_Web.Location = new System.Drawing.Point(525, 62);
            this.Pic_Web.Name = "Pic_Web";
            this.Pic_Web.Size = new System.Drawing.Size(150, 150);
            this.Pic_Web.TabIndex = 0;
            this.Pic_Web.TabStop = false;
            // 
            // Pic_Video
            // 
            this.Pic_Video.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pic_Video.BackgroundImage")));
            this.Pic_Video.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Pic_Video.Location = new System.Drawing.Point(306, 62);
            this.Pic_Video.Name = "Pic_Video";
            this.Pic_Video.Size = new System.Drawing.Size(150, 150);
            this.Pic_Video.TabIndex = 0;
            this.Pic_Video.TabStop = false;
            // 
            // Pic_Music
            // 
            this.Pic_Music.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pic_Music.BackgroundImage")));
            this.Pic_Music.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Pic_Music.Location = new System.Drawing.Point(89, 62);
            this.Pic_Music.Name = "Pic_Music";
            this.Pic_Music.Size = new System.Drawing.Size(150, 150);
            this.Pic_Music.TabIndex = 0;
            this.Pic_Music.TabStop = false;
            // 
            // pictureBox13
            // 
            this.pictureBox13.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox13.Location = new System.Drawing.Point(0, 0);
            this.pictureBox13.Name = "pictureBox13";
            this.pictureBox13.Size = new System.Drawing.Size(768, 596);
            this.pictureBox13.TabIndex = 17;
            this.pictureBox13.TabStop = false;
            // 
            // p_exerMain
            // 
            this.p_exerMain.BackColor = System.Drawing.Color.Transparent;
            this.p_exerMain.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_exerMain.BackgroundImage")));
            this.p_exerMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.p_exerMain.Controls.Add(this.lb_Main_Start);
            this.p_exerMain.Controls.Add(this.lb_Main_Status);
            this.p_exerMain.Controls.Add(this.pic_Main_Back);
            this.p_exerMain.Controls.Add(this.lb_Main_Weight);
            this.p_exerMain.Controls.Add(this.ch_Main1_Chart);
            this.p_exerMain.Controls.Add(this.label25);
            this.p_exerMain.Controls.Add(this.pic_Main_Minus);
            this.p_exerMain.Controls.Add(this.pic_Main_Start);
            this.p_exerMain.Controls.Add(this.pic_Main_Plus);
            this.p_exerMain.Controls.Add(this.pic_Main_Weight);
            this.p_exerMain.Controls.Add(this.label21);
            this.p_exerMain.Controls.Add(this.label16);
            this.p_exerMain.Controls.Add(this.label15);
            this.p_exerMain.Controls.Add(this.lb_Main_Weight_Txt);
            this.p_exerMain.Controls.Add(this.label23);
            this.p_exerMain.Controls.Add(this.lb_Main_Rep);
            this.p_exerMain.Controls.Add(this.label14);
            this.p_exerMain.Controls.Add(this.lb_Main_Set);
            this.p_exerMain.Controls.Add(this.lb_Main_Speed);
            this.p_exerMain.Controls.Add(this.lb_Main_PK);
            this.p_exerMain.Controls.Add(this.lb_Main_Mode);
            this.p_exerMain.Controls.Add(this.label13);
            this.p_exerMain.Controls.Add(this.pictureBox10);
            this.p_exerMain.Location = new System.Drawing.Point(976, 411);
            this.p_exerMain.Name = "p_exerMain";
            this.p_exerMain.Size = new System.Drawing.Size(20, 20);
            this.p_exerMain.TabIndex = 3;
            this.p_exerMain.Visible = false;
            // 
            // lb_Main_Start
            // 
            this.lb_Main_Start.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_Start.ForeColor = System.Drawing.Color.White;
            this.lb_Main_Start.Location = new System.Drawing.Point(0, 0);
            this.lb_Main_Start.Name = "lb_Main_Start";
            this.lb_Main_Start.Size = new System.Drawing.Size(140, 140);
            this.lb_Main_Start.TabIndex = 8;
            this.lb_Main_Start.Text = "Start";
            this.lb_Main_Start.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Main_Start.Click += new System.EventHandler(this.lb_Main_Start_Click);
            // 
            // lb_Main_Status
            // 
            this.lb_Main_Status.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_Status.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lb_Main_Status.Location = new System.Drawing.Point(183, 610);
            this.lb_Main_Status.Name = "lb_Main_Status";
            this.lb_Main_Status.Size = new System.Drawing.Size(565, 80);
            this.lb_Main_Status.TabIndex = 6;
            this.lb_Main_Status.Text = "운동 상태 표시";
            this.lb_Main_Status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pic_Main_Back
            // 
            this.pic_Main_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.pic_Main_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Main_Back.Location = new System.Drawing.Point(10, 610);
            this.pic_Main_Back.Name = "pic_Main_Back";
            this.pic_Main_Back.Size = new System.Drawing.Size(150, 80);
            this.pic_Main_Back.TabIndex = 5;
            this.pic_Main_Back.TabStop = false;
            this.pic_Main_Back.Click += new System.EventHandler(this.pic_Main_Back_Click);
            // 
            // lb_Main_Weight
            // 
            this.lb_Main_Weight.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_Weight.ForeColor = System.Drawing.Color.White;
            this.lb_Main_Weight.Location = new System.Drawing.Point(0, 0);
            this.lb_Main_Weight.Name = "lb_Main_Weight";
            this.lb_Main_Weight.Size = new System.Drawing.Size(170, 65);
            this.lb_Main_Weight.TabIndex = 7;
            this.lb_Main_Weight.Text = "무게 설정";
            this.lb_Main_Weight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Main_Weight.Click += new System.EventHandler(this.lb_Main_Weight_Click);
            // 
            // ch_Main1_Chart
            // 
            this.ch_Main1_Chart.BackColor = System.Drawing.Color.Transparent;
            chartArea1.Name = "ChartArea1";
            this.ch_Main1_Chart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.ch_Main1_Chart.Legends.Add(legend1);
            this.ch_Main1_Chart.Location = new System.Drawing.Point(0, 208);
            this.ch_Main1_Chart.Name = "ch_Main1_Chart";
            series1.ChartArea = "ChartArea1";
            series1.Color = System.Drawing.Color.LimeGreen;
            series1.Legend = "Legend1";
            series1.Name = "파워";
            series2.ChartArea = "ChartArea1";
            series2.Color = System.Drawing.Color.DodgerBlue;
            series2.Legend = "Legend1";
            series2.Name = "스피드";
            this.ch_Main1_Chart.Series.Add(series1);
            this.ch_Main1_Chart.Series.Add(series2);
            this.ch_Main1_Chart.Size = new System.Drawing.Size(768, 197);
            this.ch_Main1_Chart.TabIndex = 4;
            this.ch_Main1_Chart.Text = "chart1";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.BackColor = System.Drawing.Color.Transparent;
            this.label25.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label25.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label25.Location = new System.Drawing.Point(496, 459);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(51, 37);
            this.label25.TabIndex = 0;
            this.label25.Text = "Kg";
            // 
            // pic_Main_Minus
            // 
            this.pic_Main_Minus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_minus;
            this.pic_Main_Minus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Main_Minus.Location = new System.Drawing.Point(277, 455);
            this.pic_Main_Minus.Name = "pic_Main_Minus";
            this.pic_Main_Minus.Size = new System.Drawing.Size(100, 100);
            this.pic_Main_Minus.TabIndex = 3;
            this.pic_Main_Minus.TabStop = false;
            this.pic_Main_Minus.Click += new System.EventHandler(this.pic_Main_Minus_Click);
            // 
            // pic_Main_Start
            // 
            this.pic_Main_Start.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_loginonmobile;
            this.pic_Main_Start.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Main_Start.Location = new System.Drawing.Point(10, 435);
            this.pic_Main_Start.Name = "pic_Main_Start";
            this.pic_Main_Start.Size = new System.Drawing.Size(140, 140);
            this.pic_Main_Start.TabIndex = 3;
            this.pic_Main_Start.TabStop = false;
            // 
            // pic_Main_Plus
            // 
            this.pic_Main_Plus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_plus;
            this.pic_Main_Plus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Main_Plus.Location = new System.Drawing.Point(164, 455);
            this.pic_Main_Plus.Name = "pic_Main_Plus";
            this.pic_Main_Plus.Size = new System.Drawing.Size(100, 100);
            this.pic_Main_Plus.TabIndex = 3;
            this.pic_Main_Plus.TabStop = false;
            this.pic_Main_Plus.Click += new System.EventHandler(this.pic_Main_Plus_Click);
            // 
            // pic_Main_Weight
            // 
            this.pic_Main_Weight.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_logout;
            this.pic_Main_Weight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Main_Weight.Location = new System.Drawing.Point(389, 510);
            this.pic_Main_Weight.Name = "pic_Main_Weight";
            this.pic_Main_Weight.Size = new System.Drawing.Size(170, 65);
            this.pic_Main_Weight.TabIndex = 2;
            this.pic_Main_Weight.TabStop = false;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label21.Location = new System.Drawing.Point(663, 132);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(87, 37);
            this.label21.TabIndex = 1;
            this.label21.Text = "Km/h";
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label16.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label16.Location = new System.Drawing.Point(520, 10);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(240, 60);
            this.label16.TabIndex = 0;
            this.label16.Text = "Speed";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label15.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label15.Location = new System.Drawing.Point(263, 10);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(240, 60);
            this.label15.TabIndex = 0;
            this.label15.Text = "파워";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Main_Weight_Txt
            // 
            this.lb_Main_Weight_Txt.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_Weight_Txt.Location = new System.Drawing.Point(400, 442);
            this.lb_Main_Weight_Txt.Name = "lb_Main_Weight_Txt";
            this.lb_Main_Weight_Txt.Size = new System.Drawing.Size(118, 65);
            this.lb_Main_Weight_Txt.TabIndex = 0;
            this.lb_Main_Weight_Txt.Text = "15.0";
            this.lb_Main_Weight_Txt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Main_Weight_Txt.Click += new System.EventHandler(this.lb_Main_Weight_Txt_Click);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.BackColor = System.Drawing.Color.Transparent;
            this.label23.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label23.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label23.Location = new System.Drawing.Point(565, 523);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(67, 37);
            this.label23.TabIndex = 0;
            this.label23.Text = "Rep";
            // 
            // lb_Main_Rep
            // 
            this.lb_Main_Rep.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_Rep.Location = new System.Drawing.Point(636, 505);
            this.lb_Main_Rep.Name = "lb_Main_Rep";
            this.lb_Main_Rep.Size = new System.Drawing.Size(120, 70);
            this.lb_Main_Rep.TabIndex = 0;
            this.lb_Main_Rep.Text = "10/10";
            this.lb_Main_Rep.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_Main_Rep.Click += new System.EventHandler(this.lb_Main_Rep_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label14.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label14.Location = new System.Drawing.Point(565, 450);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(57, 37);
            this.label14.TabIndex = 0;
            this.label14.Text = "Set";
            // 
            // lb_Main_Set
            // 
            this.lb_Main_Set.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_Set.Location = new System.Drawing.Point(636, 430);
            this.lb_Main_Set.Name = "lb_Main_Set";
            this.lb_Main_Set.Size = new System.Drawing.Size(120, 70);
            this.lb_Main_Set.TabIndex = 0;
            this.lb_Main_Set.Text = "1/3";
            this.lb_Main_Set.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_Main_Set.Click += new System.EventHandler(this.lb_Main_Set_Click);
            // 
            // lb_Main_Speed
            // 
            this.lb_Main_Speed.Font = new System.Drawing.Font("맑은 고딕", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_Speed.Location = new System.Drawing.Point(520, 82);
            this.lb_Main_Speed.Name = "lb_Main_Speed";
            this.lb_Main_Speed.Size = new System.Drawing.Size(176, 120);
            this.lb_Main_Speed.TabIndex = 0;
            this.lb_Main_Speed.Text = "27.8";
            this.lb_Main_Speed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Main_PK
            // 
            this.lb_Main_PK.Font = new System.Drawing.Font("맑은 고딕", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_PK.Location = new System.Drawing.Point(263, 81);
            this.lb_Main_PK.Name = "lb_Main_PK";
            this.lb_Main_PK.Size = new System.Drawing.Size(240, 120);
            this.lb_Main_PK.TabIndex = 0;
            this.lb_Main_PK.Text = "180";
            this.lb_Main_PK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Main_Mode
            // 
            this.lb_Main_Mode.Font = new System.Drawing.Font("맑은 고딕", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main_Mode.Location = new System.Drawing.Point(7, 81);
            this.lb_Main_Mode.Name = "lb_Main_Mode";
            this.lb_Main_Mode.Size = new System.Drawing.Size(240, 120);
            this.lb_Main_Mode.TabIndex = 0;
            this.lb_Main_Mode.Text = "스피드";
            this.lb_Main_Mode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label13.Location = new System.Drawing.Point(7, 10);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(240, 60);
            this.label13.TabIndex = 0;
            this.label13.Text = "모드";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox10
            // 
            this.pictureBox10.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox10.Location = new System.Drawing.Point(0, 0);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox10.TabIndex = 9;
            this.pictureBox10.TabStop = false;
            // 
            // p_exetMain2
            // 
            this.p_exetMain2.BackColor = System.Drawing.Color.Transparent;
            this.p_exetMain2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_exetMain2.BackgroundImage")));
            this.p_exetMain2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.p_exetMain2.Controls.Add(this.pic_Main2_Image);
            this.p_exetMain2.Controls.Add(this.lb_Main2_Start);
            this.p_exetMain2.Controls.Add(this.lb_Main2_Set);
            this.p_exetMain2.Controls.Add(this.ch_Main2_Chart);
            this.p_exetMain2.Controls.Add(this.pic_Main2_Back);
            this.p_exetMain2.Controls.Add(this.lb_Main2_Status);
            this.p_exetMain2.Controls.Add(this.label4);
            this.p_exetMain2.Controls.Add(this.label40);
            this.p_exetMain2.Controls.Add(this.pic_Main2_Minus);
            this.p_exetMain2.Controls.Add(this.pic_Main2_Plus);
            this.p_exetMain2.Controls.Add(this.pic_Main2_Set);
            this.p_exetMain2.Controls.Add(this.pic_Main2_Start);
            this.p_exetMain2.Controls.Add(this.lb_Main2_ImageCnt);
            this.p_exetMain2.Controls.Add(this.pic_Main2_Next);
            this.p_exetMain2.Controls.Add(this.pic_Main2_Again);
            this.p_exetMain2.Controls.Add(this.lb_Main2_image_Name);
            this.p_exetMain2.Controls.Add(this.label39);
            this.p_exetMain2.Controls.Add(this.label35);
            this.p_exetMain2.Controls.Add(this.label31);
            this.p_exetMain2.Controls.Add(this.label30);
            this.p_exetMain2.Controls.Add(this.lb_Main2_Weight);
            this.p_exetMain2.Controls.Add(this.lb_Main2_Speed);
            this.p_exetMain2.Controls.Add(this.lb_Main2_PK);
            this.p_exetMain2.Controls.Add(this.lb_Main2_REP);
            this.p_exetMain2.Controls.Add(this.lb_Main2_Set_Txt);
            this.p_exetMain2.Controls.Add(this.label29);
            this.p_exetMain2.Location = new System.Drawing.Point(976, 648);
            this.p_exetMain2.Name = "p_exetMain2";
            this.p_exetMain2.Size = new System.Drawing.Size(20, 20);
            this.p_exetMain2.TabIndex = 3;
            this.p_exetMain2.Visible = false;
            // 
            // pic_Main2_Image
            // 
            this.pic_Main2_Image.BackgroundImage = global::EMOTH_ver01.Properties.Resources.exe_motion_01_1;
            this.pic_Main2_Image.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Main2_Image.Location = new System.Drawing.Point(10, 61);
            this.pic_Main2_Image.Name = "pic_Main2_Image";
            this.pic_Main2_Image.Size = new System.Drawing.Size(300, 440);
            this.pic_Main2_Image.TabIndex = 0;
            this.pic_Main2_Image.TabStop = false;
            this.pic_Main2_Image.Click += new System.EventHandler(this.pic_Main2_Image_Click);
            // 
            // lb_Main2_Start
            // 
            this.lb_Main2_Start.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_Start.ForeColor = System.Drawing.Color.White;
            this.lb_Main2_Start.Location = new System.Drawing.Point(0, 0);
            this.lb_Main2_Start.Name = "lb_Main2_Start";
            this.lb_Main2_Start.Size = new System.Drawing.Size(150, 60);
            this.lb_Main2_Start.TabIndex = 13;
            this.lb_Main2_Start.Text = "운동 시작";
            this.lb_Main2_Start.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Main2_Start.Click += new System.EventHandler(this.lb_Main2_Start_Click);
            // 
            // lb_Main2_Set
            // 
            this.lb_Main2_Set.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_Set.ForeColor = System.Drawing.Color.White;
            this.lb_Main2_Set.Location = new System.Drawing.Point(0, 0);
            this.lb_Main2_Set.Name = "lb_Main2_Set";
            this.lb_Main2_Set.Size = new System.Drawing.Size(150, 60);
            this.lb_Main2_Set.TabIndex = 14;
            this.lb_Main2_Set.Text = "무게 설정";
            this.lb_Main2_Set.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Main2_Set.Click += new System.EventHandler(this.lb_Main2_Set_Click);
            // 
            // ch_Main2_Chart
            // 
            this.ch_Main2_Chart.BackColor = System.Drawing.Color.Transparent;
            chartArea2.Name = "ChartArea1";
            this.ch_Main2_Chart.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.ch_Main2_Chart.Legends.Add(legend2);
            this.ch_Main2_Chart.Location = new System.Drawing.Point(308, 147);
            this.ch_Main2_Chart.Name = "ch_Main2_Chart";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "파워";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "스피드";
            this.ch_Main2_Chart.Series.Add(series3);
            this.ch_Main2_Chart.Series.Add(series4);
            this.ch_Main2_Chart.Size = new System.Drawing.Size(460, 211);
            this.ch_Main2_Chart.TabIndex = 12;
            this.ch_Main2_Chart.Text = "chart1";
            // 
            // pic_Main2_Back
            // 
            this.pic_Main2_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.pic_Main2_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Main2_Back.Location = new System.Drawing.Point(10, 610);
            this.pic_Main2_Back.Name = "pic_Main2_Back";
            this.pic_Main2_Back.Size = new System.Drawing.Size(150, 80);
            this.pic_Main2_Back.TabIndex = 11;
            this.pic_Main2_Back.TabStop = false;
            this.pic_Main2_Back.Click += new System.EventHandler(this.pic_Main2_Back_Click);
            // 
            // lb_Main2_Status
            // 
            this.lb_Main2_Status.Font = new System.Drawing.Font("맑은 고딕", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_Status.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_Main2_Status.Location = new System.Drawing.Point(175, 610);
            this.lb_Main2_Status.Name = "lb_Main2_Status";
            this.lb_Main2_Status.Size = new System.Drawing.Size(575, 80);
            this.lb_Main2_Status.TabIndex = 10;
            this.lb_Main2_Status.Text = "자율 운동 모드 입니다.";
            this.lb_Main2_Status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(459, 391);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 32);
            this.label4.TabIndex = 9;
            this.label4.Text = "Weight";
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label40.Location = new System.Drawing.Point(639, 389);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(59, 32);
            this.label40.TabIndex = 9;
            this.label40.Text = "Rep";
            // 
            // pic_Main2_Minus
            // 
            this.pic_Main2_Minus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_minus;
            this.pic_Main2_Minus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Main2_Minus.Location = new System.Drawing.Point(324, 479);
            this.pic_Main2_Minus.Name = "pic_Main2_Minus";
            this.pic_Main2_Minus.Size = new System.Drawing.Size(90, 90);
            this.pic_Main2_Minus.TabIndex = 8;
            this.pic_Main2_Minus.TabStop = false;
            this.pic_Main2_Minus.Click += new System.EventHandler(this.pic_Main2_Minus_Click);
            // 
            // pic_Main2_Plus
            // 
            this.pic_Main2_Plus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_plus;
            this.pic_Main2_Plus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Main2_Plus.Location = new System.Drawing.Point(324, 378);
            this.pic_Main2_Plus.Name = "pic_Main2_Plus";
            this.pic_Main2_Plus.Size = new System.Drawing.Size(90, 90);
            this.pic_Main2_Plus.TabIndex = 7;
            this.pic_Main2_Plus.TabStop = false;
            this.pic_Main2_Plus.Click += new System.EventHandler(this.pic_Main2_Plus_Click);
            // 
            // pic_Main2_Set
            // 
            this.pic_Main2_Set.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_logout;
            this.pic_Main2_Set.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Main2_Set.Location = new System.Drawing.Point(425, 508);
            this.pic_Main2_Set.Name = "pic_Main2_Set";
            this.pic_Main2_Set.Size = new System.Drawing.Size(150, 60);
            this.pic_Main2_Set.TabIndex = 6;
            this.pic_Main2_Set.TabStop = false;
            // 
            // pic_Main2_Start
            // 
            this.pic_Main2_Start.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_logout;
            this.pic_Main2_Start.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Main2_Start.Location = new System.Drawing.Point(593, 508);
            this.pic_Main2_Start.Name = "pic_Main2_Start";
            this.pic_Main2_Start.Size = new System.Drawing.Size(150, 60);
            this.pic_Main2_Start.TabIndex = 6;
            this.pic_Main2_Start.TabStop = false;
            // 
            // lb_Main2_ImageCnt
            // 
            this.lb_Main2_ImageCnt.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_ImageCnt.Location = new System.Drawing.Point(53, 514);
            this.lb_Main2_ImageCnt.Name = "lb_Main2_ImageCnt";
            this.lb_Main2_ImageCnt.Size = new System.Drawing.Size(211, 60);
            this.lb_Main2_ImageCnt.TabIndex = 5;
            this.lb_Main2_ImageCnt.Text = "1 / 4";
            this.lb_Main2_ImageCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_Main2_Next
            // 
            this.pic_Main2_Next.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_next_2;
            this.pic_Main2_Next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Main2_Next.Location = new System.Drawing.Point(275, 514);
            this.pic_Main2_Next.Name = "pic_Main2_Next";
            this.pic_Main2_Next.Size = new System.Drawing.Size(35, 60);
            this.pic_Main2_Next.TabIndex = 4;
            this.pic_Main2_Next.TabStop = false;
            this.pic_Main2_Next.Click += new System.EventHandler(this.pic_Main2_Next_Click);
            // 
            // pic_Main2_Again
            // 
            this.pic_Main2_Again.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_next_1;
            this.pic_Main2_Again.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Main2_Again.Location = new System.Drawing.Point(8, 514);
            this.pic_Main2_Again.Name = "pic_Main2_Again";
            this.pic_Main2_Again.Size = new System.Drawing.Size(35, 60);
            this.pic_Main2_Again.TabIndex = 4;
            this.pic_Main2_Again.TabStop = false;
            this.pic_Main2_Again.Click += new System.EventHandler(this.pic_Main2_Again_Click);
            // 
            // lb_Main2_image_Name
            // 
            this.lb_Main2_image_Name.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_image_Name.Location = new System.Drawing.Point(29, 57);
            this.lb_Main2_image_Name.Name = "lb_Main2_image_Name";
            this.lb_Main2_image_Name.Size = new System.Drawing.Size(258, 62);
            this.lb_Main2_image_Name.TabIndex = 3;
            this.lb_Main2_image_Name.Text = "Core Fly";
            this.lb_Main2_image_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label39
            // 
            this.label39.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label39.Location = new System.Drawing.Point(524, 426);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(58, 82);
            this.label39.TabIndex = 2;
            this.label39.Text = "Kg";
            this.label39.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label35
            // 
            this.label35.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label35.Location = new System.Drawing.Point(708, 81);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(65, 49);
            this.label35.TabIndex = 2;
            this.label35.Text = "Km/h";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label31.Location = new System.Drawing.Point(655, 24);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(69, 25);
            this.label31.TabIndex = 1;
            this.label31.Text = "스피드";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label30.Location = new System.Drawing.Point(510, 24);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(50, 25);
            this.label30.TabIndex = 1;
            this.label30.Text = "파워";
            // 
            // lb_Main2_Weight
            // 
            this.lb_Main2_Weight.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_Weight.Location = new System.Drawing.Point(432, 424);
            this.lb_Main2_Weight.Name = "lb_Main2_Weight";
            this.lb_Main2_Weight.Size = new System.Drawing.Size(94, 81);
            this.lb_Main2_Weight.TabIndex = 1;
            this.lb_Main2_Weight.Text = "15.0";
            this.lb_Main2_Weight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lb_Main2_Weight.Click += new System.EventHandler(this.lb_Main2_Weight_Click);
            // 
            // lb_Main2_Speed
            // 
            this.lb_Main2_Speed.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_Speed.Location = new System.Drawing.Point(608, 52);
            this.lb_Main2_Speed.Name = "lb_Main2_Speed";
            this.lb_Main2_Speed.Size = new System.Drawing.Size(110, 90);
            this.lb_Main2_Speed.TabIndex = 1;
            this.lb_Main2_Speed.Text = "57.8";
            this.lb_Main2_Speed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_Main2_PK
            // 
            this.lb_Main2_PK.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_PK.Location = new System.Drawing.Point(469, 52);
            this.lb_Main2_PK.Name = "lb_Main2_PK";
            this.lb_Main2_PK.Size = new System.Drawing.Size(128, 90);
            this.lb_Main2_PK.TabIndex = 1;
            this.lb_Main2_PK.Text = "258";
            this.lb_Main2_PK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Main2_REP
            // 
            this.lb_Main2_REP.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_REP.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lb_Main2_REP.Location = new System.Drawing.Point(593, 432);
            this.lb_Main2_REP.Name = "lb_Main2_REP";
            this.lb_Main2_REP.Size = new System.Drawing.Size(150, 65);
            this.lb_Main2_REP.TabIndex = 1;
            this.lb_Main2_REP.Text = "10 / 13";
            this.lb_Main2_REP.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Main2_REP.Click += new System.EventHandler(this.lb_Main2_REP_Click);
            // 
            // lb_Main2_Set_Txt
            // 
            this.lb_Main2_Set_Txt.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Main2_Set_Txt.Location = new System.Drawing.Point(323, 52);
            this.lb_Main2_Set_Txt.Name = "lb_Main2_Set_Txt";
            this.lb_Main2_Set_Txt.Size = new System.Drawing.Size(135, 90);
            this.lb_Main2_Set_Txt.TabIndex = 1;
            this.lb_Main2_Set_Txt.Text = "1 / 3";
            this.lb_Main2_Set_Txt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Main2_Set_Txt.Click += new System.EventHandler(this.lb_Main2_Set_Txt_Click);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label29.Location = new System.Drawing.Point(370, 24);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(40, 25);
            this.label29.TabIndex = 1;
            this.label29.Text = "Set";
            // 
            // btn_Close
            // 
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_Close.Image = global::EMOTH_ver01.Properties.Resources.settingimage_button2;
            this.btn_Close.Location = new System.Drawing.Point(673, 14);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(85, 35);
            this.btn_Close.TabIndex = 0;
            this.btn_Close.Text = "닫기";
            this.btn_Close.UseVisualStyleBackColor = true;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // p_selExer
            // 
            this.p_selExer.BackColor = System.Drawing.Color.Transparent;
            this.p_selExer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_selExer.BackgroundImage")));
            this.p_selExer.Controls.Add(this.label3);
            this.p_selExer.Controls.Add(this.lb_ADD_Image);
            this.p_selExer.Controls.Add(this.lb_Height);
            this.p_selExer.Controls.Add(this.lb_DEL_Image);
            this.p_selExer.Controls.Add(this.lb_Low);
            this.p_selExer.Controls.Add(this.lb_CLEAR_Image);
            this.p_selExer.Controls.Add(this.lb_ADD_LIST_5);
            this.p_selExer.Controls.Add(this.lb_Middle);
            this.p_selExer.Controls.Add(this.lb_ADD_LIST_4);
            this.p_selExer.Controls.Add(this.lb_ADD_LIST_3);
            this.p_selExer.Controls.Add(this.lb_ADD_LIST_2);
            this.p_selExer.Controls.Add(this.lb_ADD_LIST_1);
            this.p_selExer.Controls.Add(this.lb_ADD_5);
            this.p_selExer.Controls.Add(this.lb_SelExer_Set);
            this.p_selExer.Controls.Add(this.lb_ADD_4);
            this.p_selExer.Controls.Add(this.lb_ADD_3);
            this.p_selExer.Controls.Add(this.lb_ADD_2);
            this.p_selExer.Controls.Add(this.lb_ADD_1);
            this.p_selExer.Controls.Add(this.lb_Exe_Select_Count);
            this.p_selExer.Controls.Add(this.lb_Exe_Status);
            this.p_selExer.Controls.Add(this.pic_SelExer_Set);
            this.p_selExer.Controls.Add(this.pic_SelExer_Back);
            this.p_selExer.Controls.Add(this.lb_Exe_Name);
            this.p_selExer.Controls.Add(this.pic_ADD_LIST_DOWN);
            this.p_selExer.Controls.Add(this.pic_ADD_LIST_UP);
            this.p_selExer.Controls.Add(this.pic_ADD_DOWN);
            this.p_selExer.Controls.Add(this.pic_ADD_UP);
            this.p_selExer.Controls.Add(this.pic_ADD_LIST_5);
            this.p_selExer.Controls.Add(this.pic_ADD_LIST_4);
            this.p_selExer.Controls.Add(this.pic_ADD_LIST_2);
            this.p_selExer.Controls.Add(this.pic_ADD_LIST_3);
            this.p_selExer.Controls.Add(this.pic_ADD_LIST_1);
            this.p_selExer.Controls.Add(this.pic_ADD_5);
            this.p_selExer.Controls.Add(this.pic_ADD_4);
            this.p_selExer.Controls.Add(this.pic_ADD_3);
            this.p_selExer.Controls.Add(this.pic_ADD_2);
            this.p_selExer.Controls.Add(this.pic_ADD_1);
            this.p_selExer.Controls.Add(this.pic_CLEAR_Image);
            this.p_selExer.Controls.Add(this.pic_Middle);
            this.p_selExer.Controls.Add(this.pic_DEL_Image);
            this.p_selExer.Controls.Add(this.pic_Low);
            this.p_selExer.Controls.Add(this.pic_ADD_Image);
            this.p_selExer.Controls.Add(this.pic_Exe_Image);
            this.p_selExer.Controls.Add(this.pic_Height);
            this.p_selExer.Controls.Add(this.pictureBox3);
            this.p_selExer.Location = new System.Drawing.Point(976, 609);
            this.p_selExer.Name = "p_selExer";
            this.p_selExer.Size = new System.Drawing.Size(20, 20);
            this.p_selExer.TabIndex = 3;
            this.p_selExer.Visible = false;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(452, 619);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 67);
            this.label3.TabIndex = 24;
            this.label3.Text = "선택 : ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_ADD_Image
            // 
            this.lb_ADD_Image.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_Image.ForeColor = System.Drawing.Color.White;
            this.lb_ADD_Image.Location = new System.Drawing.Point(0, 0);
            this.lb_ADD_Image.Name = "lb_ADD_Image";
            this.lb_ADD_Image.Size = new System.Drawing.Size(120, 60);
            this.lb_ADD_Image.TabIndex = 20;
            this.lb_ADD_Image.Text = "추가";
            this.lb_ADD_Image.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_ADD_Image.Click += new System.EventHandler(this.lb_ADD_Image_Click);
            // 
            // lb_Height
            // 
            this.lb_Height.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Height.ForeColor = System.Drawing.Color.White;
            this.lb_Height.Location = new System.Drawing.Point(0, 0);
            this.lb_Height.Name = "lb_Height";
            this.lb_Height.Size = new System.Drawing.Size(120, 60);
            this.lb_Height.TabIndex = 18;
            this.lb_Height.Text = "상체";
            this.lb_Height.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Height.Click += new System.EventHandler(this.lb_Height_Click);
            // 
            // lb_DEL_Image
            // 
            this.lb_DEL_Image.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_DEL_Image.ForeColor = System.Drawing.Color.White;
            this.lb_DEL_Image.Location = new System.Drawing.Point(0, 0);
            this.lb_DEL_Image.Name = "lb_DEL_Image";
            this.lb_DEL_Image.Size = new System.Drawing.Size(120, 60);
            this.lb_DEL_Image.TabIndex = 22;
            this.lb_DEL_Image.Text = "삭제";
            this.lb_DEL_Image.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_DEL_Image.Click += new System.EventHandler(this.lb_DEL_Image_Click);
            // 
            // lb_Low
            // 
            this.lb_Low.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Low.ForeColor = System.Drawing.Color.White;
            this.lb_Low.Location = new System.Drawing.Point(0, 0);
            this.lb_Low.Name = "lb_Low";
            this.lb_Low.Size = new System.Drawing.Size(120, 60);
            this.lb_Low.TabIndex = 19;
            this.lb_Low.Text = "하체";
            this.lb_Low.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Low.Click += new System.EventHandler(this.lb_Low_Click);
            // 
            // lb_CLEAR_Image
            // 
            this.lb_CLEAR_Image.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_CLEAR_Image.ForeColor = System.Drawing.Color.White;
            this.lb_CLEAR_Image.Location = new System.Drawing.Point(0, 0);
            this.lb_CLEAR_Image.Name = "lb_CLEAR_Image";
            this.lb_CLEAR_Image.Size = new System.Drawing.Size(120, 60);
            this.lb_CLEAR_Image.TabIndex = 21;
            this.lb_CLEAR_Image.Text = "초기화";
            this.lb_CLEAR_Image.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_CLEAR_Image.Click += new System.EventHandler(this.lb_CLEAR_Image_Click);
            // 
            // lb_ADD_LIST_5
            // 
            this.lb_ADD_LIST_5.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_LIST_5.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_LIST_5.Name = "lb_ADD_LIST_5";
            this.lb_ADD_LIST_5.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_LIST_5.TabIndex = 17;
            this.lb_ADD_LIST_5.Text = "Core Fly";
            this.lb_ADD_LIST_5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_LIST_5.Click += new System.EventHandler(this.lb_ADD_LIST_5_Click);
            // 
            // lb_Middle
            // 
            this.lb_Middle.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Middle.ForeColor = System.Drawing.Color.White;
            this.lb_Middle.Location = new System.Drawing.Point(0, 0);
            this.lb_Middle.Name = "lb_Middle";
            this.lb_Middle.Size = new System.Drawing.Size(120, 60);
            this.lb_Middle.TabIndex = 19;
            this.lb_Middle.Text = "상하체";
            this.lb_Middle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Middle.Click += new System.EventHandler(this.lb_Middle_Click);
            // 
            // lb_ADD_LIST_4
            // 
            this.lb_ADD_LIST_4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_LIST_4.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_LIST_4.Name = "lb_ADD_LIST_4";
            this.lb_ADD_LIST_4.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_LIST_4.TabIndex = 16;
            this.lb_ADD_LIST_4.Text = "Core Fly";
            this.lb_ADD_LIST_4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_LIST_4.Click += new System.EventHandler(this.lb_ADD_LIST_4_Click);
            // 
            // lb_ADD_LIST_3
            // 
            this.lb_ADD_LIST_3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_LIST_3.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_LIST_3.Name = "lb_ADD_LIST_3";
            this.lb_ADD_LIST_3.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_LIST_3.TabIndex = 15;
            this.lb_ADD_LIST_3.Text = "Core Fly";
            this.lb_ADD_LIST_3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_LIST_3.Click += new System.EventHandler(this.lb_ADD_LIST_3_Click);
            // 
            // lb_ADD_LIST_2
            // 
            this.lb_ADD_LIST_2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_LIST_2.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_LIST_2.Name = "lb_ADD_LIST_2";
            this.lb_ADD_LIST_2.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_LIST_2.TabIndex = 14;
            this.lb_ADD_LIST_2.Text = "Core Fly";
            this.lb_ADD_LIST_2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_LIST_2.Click += new System.EventHandler(this.lb_ADD_LIST_2_Click);
            // 
            // lb_ADD_LIST_1
            // 
            this.lb_ADD_LIST_1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_LIST_1.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_LIST_1.Name = "lb_ADD_LIST_1";
            this.lb_ADD_LIST_1.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_LIST_1.TabIndex = 13;
            this.lb_ADD_LIST_1.Text = "Core Fly";
            this.lb_ADD_LIST_1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_LIST_1.Click += new System.EventHandler(this.lb_ADD_LIST_1_Click);
            // 
            // lb_ADD_5
            // 
            this.lb_ADD_5.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_5.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_5.Name = "lb_ADD_5";
            this.lb_ADD_5.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_5.TabIndex = 12;
            this.lb_ADD_5.Text = "Core Fly";
            this.lb_ADD_5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_5.Click += new System.EventHandler(this.lb_ADD_5_Click);
            // 
            // lb_SelExer_Set
            // 
            this.lb_SelExer_Set.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelExer_Set.ForeColor = System.Drawing.Color.White;
            this.lb_SelExer_Set.Location = new System.Drawing.Point(0, 0);
            this.lb_SelExer_Set.Name = "lb_SelExer_Set";
            this.lb_SelExer_Set.Size = new System.Drawing.Size(150, 80);
            this.lb_SelExer_Set.TabIndex = 23;
            this.lb_SelExer_Set.Text = "선택 완료";
            this.lb_SelExer_Set.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelExer_Set.Click += new System.EventHandler(this.lb_SelExer_Set_Click);
            // 
            // lb_ADD_4
            // 
            this.lb_ADD_4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_4.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_4.Name = "lb_ADD_4";
            this.lb_ADD_4.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_4.TabIndex = 11;
            this.lb_ADD_4.Text = "Core Fly";
            this.lb_ADD_4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_4.Click += new System.EventHandler(this.lb_ADD_4_Click);
            // 
            // lb_ADD_3
            // 
            this.lb_ADD_3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_3.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_3.Name = "lb_ADD_3";
            this.lb_ADD_3.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_3.TabIndex = 10;
            this.lb_ADD_3.Text = "Core Fly";
            this.lb_ADD_3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_3.Click += new System.EventHandler(this.lb_ADD_3_Click);
            // 
            // lb_ADD_2
            // 
            this.lb_ADD_2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_2.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_2.Name = "lb_ADD_2";
            this.lb_ADD_2.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_2.TabIndex = 9;
            this.lb_ADD_2.Text = "Core Fly";
            this.lb_ADD_2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_2.Click += new System.EventHandler(this.lb_ADD_2_Click);
            // 
            // lb_ADD_1
            // 
            this.lb_ADD_1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ADD_1.Location = new System.Drawing.Point(45, 0);
            this.lb_ADD_1.Name = "lb_ADD_1";
            this.lb_ADD_1.Size = new System.Drawing.Size(210, 50);
            this.lb_ADD_1.TabIndex = 8;
            this.lb_ADD_1.Text = "Core Fly";
            this.lb_ADD_1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_ADD_1.Click += new System.EventHandler(this.lb_ADD_1_Click);
            // 
            // lb_Exe_Select_Count
            // 
            this.lb_Exe_Select_Count.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Exe_Select_Count.Location = new System.Drawing.Point(523, 619);
            this.lb_Exe_Select_Count.Name = "lb_Exe_Select_Count";
            this.lb_Exe_Select_Count.Size = new System.Drawing.Size(77, 67);
            this.lb_Exe_Select_Count.TabIndex = 7;
            this.lb_Exe_Select_Count.Text = "2 / 6";
            this.lb_Exe_Select_Count.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Exe_Status
            // 
            this.lb_Exe_Status.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Exe_Status.Location = new System.Drawing.Point(179, 619);
            this.lb_Exe_Status.Name = "lb_Exe_Status";
            this.lb_Exe_Status.Size = new System.Drawing.Size(261, 67);
            this.lb_Exe_Status.TabIndex = 6;
            this.lb_Exe_Status.Text = "Core Fly";
            this.lb_Exe_Status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pic_SelExer_Set
            // 
            this.pic_SelExer_Set.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelExer_Set.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelExer_Set.Location = new System.Drawing.Point(608, 610);
            this.pic_SelExer_Set.Name = "pic_SelExer_Set";
            this.pic_SelExer_Set.Size = new System.Drawing.Size(150, 80);
            this.pic_SelExer_Set.TabIndex = 5;
            this.pic_SelExer_Set.TabStop = false;
            // 
            // pic_SelExer_Back
            // 
            this.pic_SelExer_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.pic_SelExer_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_SelExer_Back.Location = new System.Drawing.Point(10, 610);
            this.pic_SelExer_Back.Name = "pic_SelExer_Back";
            this.pic_SelExer_Back.Size = new System.Drawing.Size(150, 80);
            this.pic_SelExer_Back.TabIndex = 5;
            this.pic_SelExer_Back.TabStop = false;
            this.pic_SelExer_Back.Click += new System.EventHandler(this.pic_SelExer_Back_Click);
            // 
            // lb_Exe_Name
            // 
            this.lb_Exe_Name.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Exe_Name.Location = new System.Drawing.Point(10, 504);
            this.lb_Exe_Name.Name = "lb_Exe_Name";
            this.lb_Exe_Name.Size = new System.Drawing.Size(300, 67);
            this.lb_Exe_Name.TabIndex = 4;
            this.lb_Exe_Name.Text = "Core Fly";
            this.lb_Exe_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_ADD_LIST_DOWN
            // 
            this.pic_ADD_LIST_DOWN.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_next_4;
            this.pic_ADD_LIST_DOWN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_ADD_LIST_DOWN.Location = new System.Drawing.Point(606, 451);
            this.pic_ADD_LIST_DOWN.Name = "pic_ADD_LIST_DOWN";
            this.pic_ADD_LIST_DOWN.Size = new System.Drawing.Size(100, 40);
            this.pic_ADD_LIST_DOWN.TabIndex = 3;
            this.pic_ADD_LIST_DOWN.TabStop = false;
            this.pic_ADD_LIST_DOWN.Click += new System.EventHandler(this.pic_ADD_LIST_DOWN_Click);
            // 
            // pic_ADD_LIST_UP
            // 
            this.pic_ADD_LIST_UP.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_LIST_UP.BackgroundImage")));
            this.pic_ADD_LIST_UP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_ADD_LIST_UP.Location = new System.Drawing.Point(606, 112);
            this.pic_ADD_LIST_UP.Name = "pic_ADD_LIST_UP";
            this.pic_ADD_LIST_UP.Size = new System.Drawing.Size(100, 40);
            this.pic_ADD_LIST_UP.TabIndex = 3;
            this.pic_ADD_LIST_UP.TabStop = false;
            this.pic_ADD_LIST_UP.Click += new System.EventHandler(this.pic_ADD_LIST_UP_Click);
            // 
            // pic_ADD_DOWN
            // 
            this.pic_ADD_DOWN.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_next_4;
            this.pic_ADD_DOWN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_ADD_DOWN.Location = new System.Drawing.Point(384, 451);
            this.pic_ADD_DOWN.Name = "pic_ADD_DOWN";
            this.pic_ADD_DOWN.Size = new System.Drawing.Size(100, 40);
            this.pic_ADD_DOWN.TabIndex = 3;
            this.pic_ADD_DOWN.TabStop = false;
            this.pic_ADD_DOWN.Click += new System.EventHandler(this.pic_ADD_DOWN_Click);
            // 
            // pic_ADD_UP
            // 
            this.pic_ADD_UP.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_UP.BackgroundImage")));
            this.pic_ADD_UP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_ADD_UP.Location = new System.Drawing.Point(384, 112);
            this.pic_ADD_UP.Name = "pic_ADD_UP";
            this.pic_ADD_UP.Size = new System.Drawing.Size(100, 40);
            this.pic_ADD_UP.TabIndex = 3;
            this.pic_ADD_UP.TabStop = false;
            this.pic_ADD_UP.Click += new System.EventHandler(this.pic_ADD_UP_Click);
            // 
            // pic_ADD_LIST_5
            // 
            this.pic_ADD_LIST_5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_LIST_5.BackgroundImage")));
            this.pic_ADD_LIST_5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_LIST_5.Location = new System.Drawing.Point(544, 392);
            this.pic_ADD_LIST_5.Name = "pic_ADD_LIST_5";
            this.pic_ADD_LIST_5.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_LIST_5.TabIndex = 2;
            this.pic_ADD_LIST_5.TabStop = false;
            // 
            // pic_ADD_LIST_4
            // 
            this.pic_ADD_LIST_4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_LIST_4.BackgroundImage")));
            this.pic_ADD_LIST_4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_LIST_4.Location = new System.Drawing.Point(544, 334);
            this.pic_ADD_LIST_4.Name = "pic_ADD_LIST_4";
            this.pic_ADD_LIST_4.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_LIST_4.TabIndex = 2;
            this.pic_ADD_LIST_4.TabStop = false;
            // 
            // pic_ADD_LIST_2
            // 
            this.pic_ADD_LIST_2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_LIST_2.BackgroundImage")));
            this.pic_ADD_LIST_2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_LIST_2.Location = new System.Drawing.Point(544, 220);
            this.pic_ADD_LIST_2.Name = "pic_ADD_LIST_2";
            this.pic_ADD_LIST_2.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_LIST_2.TabIndex = 2;
            this.pic_ADD_LIST_2.TabStop = false;
            // 
            // pic_ADD_LIST_3
            // 
            this.pic_ADD_LIST_3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_LIST_3.BackgroundImage")));
            this.pic_ADD_LIST_3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_LIST_3.Location = new System.Drawing.Point(544, 277);
            this.pic_ADD_LIST_3.Name = "pic_ADD_LIST_3";
            this.pic_ADD_LIST_3.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_LIST_3.TabIndex = 2;
            this.pic_ADD_LIST_3.TabStop = false;
            // 
            // pic_ADD_LIST_1
            // 
            this.pic_ADD_LIST_1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_LIST_1.BackgroundImage")));
            this.pic_ADD_LIST_1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_LIST_1.Location = new System.Drawing.Point(544, 162);
            this.pic_ADD_LIST_1.Name = "pic_ADD_LIST_1";
            this.pic_ADD_LIST_1.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_LIST_1.TabIndex = 2;
            this.pic_ADD_LIST_1.TabStop = false;
            // 
            // pic_ADD_5
            // 
            this.pic_ADD_5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_5.BackgroundImage")));
            this.pic_ADD_5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_5.Location = new System.Drawing.Point(324, 392);
            this.pic_ADD_5.Name = "pic_ADD_5";
            this.pic_ADD_5.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_5.TabIndex = 1;
            this.pic_ADD_5.TabStop = false;
            // 
            // pic_ADD_4
            // 
            this.pic_ADD_4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_4.BackgroundImage")));
            this.pic_ADD_4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_4.Location = new System.Drawing.Point(324, 335);
            this.pic_ADD_4.Name = "pic_ADD_4";
            this.pic_ADD_4.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_4.TabIndex = 1;
            this.pic_ADD_4.TabStop = false;
            // 
            // pic_ADD_3
            // 
            this.pic_ADD_3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_3.BackgroundImage")));
            this.pic_ADD_3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_3.Location = new System.Drawing.Point(324, 277);
            this.pic_ADD_3.Name = "pic_ADD_3";
            this.pic_ADD_3.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_3.TabIndex = 1;
            this.pic_ADD_3.TabStop = false;
            // 
            // pic_ADD_2
            // 
            this.pic_ADD_2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_2.BackgroundImage")));
            this.pic_ADD_2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_2.Location = new System.Drawing.Point(324, 220);
            this.pic_ADD_2.Name = "pic_ADD_2";
            this.pic_ADD_2.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_2.TabIndex = 1;
            this.pic_ADD_2.TabStop = false;
            // 
            // pic_ADD_1
            // 
            this.pic_ADD_1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_ADD_1.BackgroundImage")));
            this.pic_ADD_1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ADD_1.Location = new System.Drawing.Point(324, 162);
            this.pic_ADD_1.Name = "pic_ADD_1";
            this.pic_ADD_1.Size = new System.Drawing.Size(210, 50);
            this.pic_ADD_1.TabIndex = 1;
            this.pic_ADD_1.TabStop = false;
            // 
            // pic_CLEAR_Image
            // 
            this.pic_CLEAR_Image.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_CLEAR_Image.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_CLEAR_Image.Location = new System.Drawing.Point(634, 505);
            this.pic_CLEAR_Image.Name = "pic_CLEAR_Image";
            this.pic_CLEAR_Image.Size = new System.Drawing.Size(120, 60);
            this.pic_CLEAR_Image.TabIndex = 0;
            this.pic_CLEAR_Image.TabStop = false;
            // 
            // pic_Middle
            // 
            this.pic_Middle.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_Middle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Middle.Location = new System.Drawing.Point(634, 35);
            this.pic_Middle.Name = "pic_Middle";
            this.pic_Middle.Size = new System.Drawing.Size(120, 60);
            this.pic_Middle.TabIndex = 0;
            this.pic_Middle.TabStop = false;
            // 
            // pic_DEL_Image
            // 
            this.pic_DEL_Image.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_DEL_Image.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_DEL_Image.Location = new System.Drawing.Point(477, 505);
            this.pic_DEL_Image.Name = "pic_DEL_Image";
            this.pic_DEL_Image.Size = new System.Drawing.Size(120, 60);
            this.pic_DEL_Image.TabIndex = 0;
            this.pic_DEL_Image.TabStop = false;
            // 
            // pic_Low
            // 
            this.pic_Low.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_Low.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Low.Location = new System.Drawing.Point(477, 35);
            this.pic_Low.Name = "pic_Low";
            this.pic_Low.Size = new System.Drawing.Size(120, 60);
            this.pic_Low.TabIndex = 0;
            this.pic_Low.TabStop = false;
            // 
            // pic_ADD_Image
            // 
            this.pic_ADD_Image.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_ADD_Image.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_ADD_Image.Location = new System.Drawing.Point(324, 505);
            this.pic_ADD_Image.Name = "pic_ADD_Image";
            this.pic_ADD_Image.Size = new System.Drawing.Size(120, 60);
            this.pic_ADD_Image.TabIndex = 0;
            this.pic_ADD_Image.TabStop = false;
            // 
            // pic_Exe_Image
            // 
            this.pic_Exe_Image.BackgroundImage = global::EMOTH_ver01.Properties.Resources.exe_motion_01_1;
            this.pic_Exe_Image.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Exe_Image.Location = new System.Drawing.Point(10, 61);
            this.pic_Exe_Image.Name = "pic_Exe_Image";
            this.pic_Exe_Image.Size = new System.Drawing.Size(300, 440);
            this.pic_Exe_Image.TabIndex = 0;
            this.pic_Exe_Image.TabStop = false;
            this.pic_Exe_Image.Click += new System.EventHandler(this.pic_Exe_Image_Click);
            // 
            // pic_Height
            // 
            this.pic_Height.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_Height.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_Height.Location = new System.Drawing.Point(324, 35);
            this.pic_Height.Name = "pic_Height";
            this.pic_Height.Size = new System.Drawing.Size(120, 60);
            this.pic_Height.TabIndex = 0;
            this.pic_Height.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.Location = new System.Drawing.Point(0, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox3.TabIndex = 25;
            this.pictureBox3.TabStop = false;
            // 
            // p_Login
            // 
            this.p_Login.BackColor = System.Drawing.Color.Transparent;
            this.p_Login.BackgroundImage = global::EMOTH_ver01.Properties.Resources.back_img_1;
            this.p_Login.Controls.Add(this.pictureBox1);
            this.p_Login.Controls.Add(this.btn_Guest);
            this.p_Login.Controls.Add(this.btn_Login);
            this.p_Login.Controls.Add(this.txt_LoginPwd);
            this.p_Login.Controls.Add(this.txt_LoginID);
            this.p_Login.Controls.Add(this.pictureBox2);
            this.p_Login.Location = new System.Drawing.Point(0, 60);
            this.p_Login.Name = "p_Login";
            this.p_Login.Size = new System.Drawing.Size(768, 700);
            this.p_Login.TabIndex = 1;
            this.p_Login.Visible = false;
            // 
            // btn_Guest
            // 
            this.btn_Guest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Guest.Font = new System.Drawing.Font("맑은 고딕", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_Guest.Image = global::EMOTH_ver01.Properties.Resources.settingimage_button2;
            this.btn_Guest.Location = new System.Drawing.Point(520, 89);
            this.btn_Guest.Name = "btn_Guest";
            this.btn_Guest.Size = new System.Drawing.Size(178, 82);
            this.btn_Guest.TabIndex = 3;
            this.btn_Guest.Text = "Guest";
            this.btn_Guest.UseVisualStyleBackColor = true;
            this.btn_Guest.Click += new System.EventHandler(this.btn_Guest_Click);
            // 
            // btn_Login
            // 
            this.btn_Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Login.Font = new System.Drawing.Font("맑은 고딕", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_Login.Image = global::EMOTH_ver01.Properties.Resources.settingimage_button2;
            this.btn_Login.Location = new System.Drawing.Point(65, 89);
            this.btn_Login.Name = "btn_Login";
            this.btn_Login.Size = new System.Drawing.Size(178, 82);
            this.btn_Login.TabIndex = 3;
            this.btn_Login.Text = "Login";
            this.btn_Login.UseVisualStyleBackColor = true;
            this.btn_Login.Click += new System.EventHandler(this.btn_Login_Click);
            // 
            // txt_LoginPwd
            // 
            this.txt_LoginPwd.Font = new System.Drawing.Font("맑은 고딕", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_LoginPwd.Location = new System.Drawing.Point(310, 453);
            this.txt_LoginPwd.Name = "txt_LoginPwd";
            this.txt_LoginPwd.PasswordChar = '*';
            this.txt_LoginPwd.Size = new System.Drawing.Size(257, 46);
            this.txt_LoginPwd.TabIndex = 1;
            // 
            // txt_LoginID
            // 
            this.txt_LoginID.Font = new System.Drawing.Font("맑은 고딕", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_LoginID.Location = new System.Drawing.Point(310, 361);
            this.txt_LoginID.Name = "txt_LoginID";
            this.txt_LoginID.Size = new System.Drawing.Size(257, 46);
            this.txt_LoginID.TabIndex = 1;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(768, 750);
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // p_exerMethod
            // 
            this.p_exerMethod.BackColor = System.Drawing.Color.Transparent;
            this.p_exerMethod.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_exerMethod.BackgroundImage")));
            this.p_exerMethod.Controls.Add(this.lb_Timer);
            this.p_exerMethod.Controls.Add(this.lb_Speed);
            this.p_exerMethod.Controls.Add(this.pic_exerMethod_Skip);
            this.p_exerMethod.Controls.Add(this.pic_exerMethod_Back);
            this.p_exerMethod.Controls.Add(this.lb_PeakPower);
            this.p_exerMethod.Controls.Add(this.pic_Timer);
            this.p_exerMethod.Controls.Add(this.pic_Speed);
            this.p_exerMethod.Controls.Add(this.pic_PeakPower);
            this.p_exerMethod.Controls.Add(this.pictureBox6);
            this.p_exerMethod.Location = new System.Drawing.Point(976, 196);
            this.p_exerMethod.Name = "p_exerMethod";
            this.p_exerMethod.Size = new System.Drawing.Size(20, 20);
            this.p_exerMethod.TabIndex = 4;
            this.p_exerMethod.Visible = false;
            // 
            // lb_Timer
            // 
            this.lb_Timer.BackColor = System.Drawing.Color.Transparent;
            this.lb_Timer.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Timer.ForeColor = System.Drawing.Color.White;
            this.lb_Timer.Location = new System.Drawing.Point(0, 0);
            this.lb_Timer.Name = "lb_Timer";
            this.lb_Timer.Size = new System.Drawing.Size(230, 230);
            this.lb_Timer.TabIndex = 5;
            this.lb_Timer.Text = "타이머\r\n모드";
            this.lb_Timer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Timer.Click += new System.EventHandler(this.lb_Timer_Click);
            // 
            // lb_Speed
            // 
            this.lb_Speed.BackColor = System.Drawing.Color.Transparent;
            this.lb_Speed.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Speed.ForeColor = System.Drawing.Color.White;
            this.lb_Speed.Location = new System.Drawing.Point(0, 0);
            this.lb_Speed.Name = "lb_Speed";
            this.lb_Speed.Size = new System.Drawing.Size(230, 230);
            this.lb_Speed.TabIndex = 4;
            this.lb_Speed.Text = "스피드\r\n모드";
            this.lb_Speed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Speed.Click += new System.EventHandler(this.lb_Speed_Click);
            // 
            // pic_exerMethod_Skip
            // 
            this.pic_exerMethod_Skip.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_skip;
            this.pic_exerMethod_Skip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_exerMethod_Skip.Location = new System.Drawing.Point(609, 610);
            this.pic_exerMethod_Skip.Name = "pic_exerMethod_Skip";
            this.pic_exerMethod_Skip.Size = new System.Drawing.Size(150, 80);
            this.pic_exerMethod_Skip.TabIndex = 3;
            this.pic_exerMethod_Skip.TabStop = false;
            this.pic_exerMethod_Skip.Click += new System.EventHandler(this.pic_exerMethod_Skip_Click);
            // 
            // pic_exerMethod_Back
            // 
            this.pic_exerMethod_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.pic_exerMethod_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_exerMethod_Back.Location = new System.Drawing.Point(10, 610);
            this.pic_exerMethod_Back.Name = "pic_exerMethod_Back";
            this.pic_exerMethod_Back.Size = new System.Drawing.Size(150, 80);
            this.pic_exerMethod_Back.TabIndex = 2;
            this.pic_exerMethod_Back.TabStop = false;
            this.pic_exerMethod_Back.Click += new System.EventHandler(this.pic_exerMethod_Back_Click);
            // 
            // lb_PeakPower
            // 
            this.lb_PeakPower.BackColor = System.Drawing.Color.Transparent;
            this.lb_PeakPower.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_PeakPower.ForeColor = System.Drawing.Color.White;
            this.lb_PeakPower.Location = new System.Drawing.Point(0, 0);
            this.lb_PeakPower.Name = "lb_PeakPower";
            this.lb_PeakPower.Size = new System.Drawing.Size(230, 230);
            this.lb_PeakPower.TabIndex = 1;
            this.lb_PeakPower.Text = "피크 파워\r\n모드";
            this.lb_PeakPower.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_PeakPower.Click += new System.EventHandler(this.lb_PeakPower_Click);
            // 
            // pic_Timer
            // 
            this.pic_Timer.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_btn_sec_03;
            this.pic_Timer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Timer.Location = new System.Drawing.Point(514, 225);
            this.pic_Timer.Name = "pic_Timer";
            this.pic_Timer.Size = new System.Drawing.Size(230, 230);
            this.pic_Timer.TabIndex = 0;
            this.pic_Timer.TabStop = false;
            // 
            // pic_Speed
            // 
            this.pic_Speed.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_btn_sec_02;
            this.pic_Speed.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Speed.Location = new System.Drawing.Point(269, 225);
            this.pic_Speed.Name = "pic_Speed";
            this.pic_Speed.Size = new System.Drawing.Size(230, 230);
            this.pic_Speed.TabIndex = 0;
            this.pic_Speed.TabStop = false;
            // 
            // pic_PeakPower
            // 
            this.pic_PeakPower.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_btn_sec_01;
            this.pic_PeakPower.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_PeakPower.Location = new System.Drawing.Point(24, 225);
            this.pic_PeakPower.Name = "pic_PeakPower";
            this.pic_PeakPower.Size = new System.Drawing.Size(230, 230);
            this.pic_PeakPower.TabIndex = 0;
            this.pic_PeakPower.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox6.Location = new System.Drawing.Point(0, 0);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox6.TabIndex = 6;
            this.pictureBox6.TabStop = false;
            // 
            // p_exerWeight
            // 
            this.p_exerWeight.BackColor = System.Drawing.Color.Transparent;
            this.p_exerWeight.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_exerWeight.BackgroundImage")));
            this.p_exerWeight.Controls.Add(this.lb_eW_Weight_Set);
            this.p_exerWeight.Controls.Add(this.pic_eW_Back);
            this.p_exerWeight.Controls.Add(this.pic_eW_Weight_Set);
            this.p_exerWeight.Controls.Add(this.label5);
            this.p_exerWeight.Controls.Add(this.lb_eW_Weight);
            this.p_exerWeight.Controls.Add(this.pic_eW_Minus);
            this.p_exerWeight.Controls.Add(this.pic_eW_Plus);
            this.p_exerWeight.Controls.Add(this.pictureBox7);
            this.p_exerWeight.Location = new System.Drawing.Point(976, 245);
            this.p_exerWeight.Name = "p_exerWeight";
            this.p_exerWeight.Size = new System.Drawing.Size(20, 20);
            this.p_exerWeight.TabIndex = 3;
            this.p_exerWeight.Visible = false;
            // 
            // lb_eW_Weight_Set
            // 
            this.lb_eW_Weight_Set.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_eW_Weight_Set.ForeColor = System.Drawing.Color.White;
            this.lb_eW_Weight_Set.Location = new System.Drawing.Point(0, 0);
            this.lb_eW_Weight_Set.Name = "lb_eW_Weight_Set";
            this.lb_eW_Weight_Set.Size = new System.Drawing.Size(250, 100);
            this.lb_eW_Weight_Set.TabIndex = 4;
            this.lb_eW_Weight_Set.Text = "무게 설정";
            this.lb_eW_Weight_Set.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_eW_Weight_Set.Click += new System.EventHandler(this.lb_eW_Weight_Set_Click);
            // 
            // pic_eW_Back
            // 
            this.pic_eW_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.pic_eW_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_eW_Back.Location = new System.Drawing.Point(10, 610);
            this.pic_eW_Back.Name = "pic_eW_Back";
            this.pic_eW_Back.Size = new System.Drawing.Size(150, 80);
            this.pic_eW_Back.TabIndex = 3;
            this.pic_eW_Back.TabStop = false;
            this.pic_eW_Back.Click += new System.EventHandler(this.pic_eW_Back_Click);
            // 
            // pic_eW_Weight_Set
            // 
            this.pic_eW_Weight_Set.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_logout;
            this.pic_eW_Weight_Set.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_eW_Weight_Set.Location = new System.Drawing.Point(255, 394);
            this.pic_eW_Weight_Set.Name = "pic_eW_Weight_Set";
            this.pic_eW_Weight_Set.Size = new System.Drawing.Size(250, 100);
            this.pic_eW_Weight_Set.TabIndex = 2;
            this.pic_eW_Weight_Set.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 39.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(493, 265);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 71);
            this.label5.TabIndex = 1;
            this.label5.Text = "Kg";
            // 
            // lb_eW_Weight
            // 
            this.lb_eW_Weight.Font = new System.Drawing.Font("맑은 고딕", 90F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_eW_Weight.Location = new System.Drawing.Point(186, 196);
            this.lb_eW_Weight.Name = "lb_eW_Weight";
            this.lb_eW_Weight.Size = new System.Drawing.Size(323, 150);
            this.lb_eW_Weight.TabIndex = 1;
            this.lb_eW_Weight.Text = "15.0";
            this.lb_eW_Weight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_eW_Minus
            // 
            this.pic_eW_Minus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_minus;
            this.pic_eW_Minus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_eW_Minus.Location = new System.Drawing.Point(598, 191);
            this.pic_eW_Minus.Name = "pic_eW_Minus";
            this.pic_eW_Minus.Size = new System.Drawing.Size(160, 160);
            this.pic_eW_Minus.TabIndex = 0;
            this.pic_eW_Minus.TabStop = false;
            this.pic_eW_Minus.Click += new System.EventHandler(this.pic_eW_Minus_Click);
            // 
            // pic_eW_Plus
            // 
            this.pic_eW_Plus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_plus;
            this.pic_eW_Plus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_eW_Plus.Location = new System.Drawing.Point(15, 191);
            this.pic_eW_Plus.Name = "pic_eW_Plus";
            this.pic_eW_Plus.Size = new System.Drawing.Size(160, 160);
            this.pic_eW_Plus.TabIndex = 0;
            this.pic_eW_Plus.TabStop = false;
            this.pic_eW_Plus.Click += new System.EventHandler(this.pic_eW_Plus_Click);
            // 
            // pictureBox7
            // 
            this.pictureBox7.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox7.Location = new System.Drawing.Point(0, 0);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox7.TabIndex = 5;
            this.pictureBox7.TabStop = false;
            // 
            // p_timeSet
            // 
            this.p_timeSet.BackColor = System.Drawing.Color.Transparent;
            this.p_timeSet.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_timeSet.BackgroundImage")));
            this.p_timeSet.Controls.Add(this.lb_Time_Set);
            this.p_timeSet.Controls.Add(this.pic_Time_Set);
            this.p_timeSet.Controls.Add(this.pic_Time_Back);
            this.p_timeSet.Controls.Add(this.label12);
            this.p_timeSet.Controls.Add(this.label9);
            this.p_timeSet.Controls.Add(this.lb_Count);
            this.p_timeSet.Controls.Add(this.pic_Count_Minus);
            this.p_timeSet.Controls.Add(this.lb_Time);
            this.p_timeSet.Controls.Add(this.pic_Count_Plus);
            this.p_timeSet.Controls.Add(this.pic_Time_Minus);
            this.p_timeSet.Controls.Add(this.pic_Time_Plus);
            this.p_timeSet.Controls.Add(this.pictureBox9);
            this.p_timeSet.Location = new System.Drawing.Point(976, 350);
            this.p_timeSet.Name = "p_timeSet";
            this.p_timeSet.Size = new System.Drawing.Size(20, 20);
            this.p_timeSet.TabIndex = 4;
            this.p_timeSet.Visible = false;
            // 
            // lb_Time_Set
            // 
            this.lb_Time_Set.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Time_Set.ForeColor = System.Drawing.Color.White;
            this.lb_Time_Set.Location = new System.Drawing.Point(0, 0);
            this.lb_Time_Set.Name = "lb_Time_Set";
            this.lb_Time_Set.Size = new System.Drawing.Size(250, 100);
            this.lb_Time_Set.TabIndex = 4;
            this.lb_Time_Set.Text = "설정 완료";
            this.lb_Time_Set.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Time_Set.Click += new System.EventHandler(this.lb_Time_Set_Click);
            // 
            // pic_Time_Set
            // 
            this.pic_Time_Set.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_logout;
            this.pic_Time_Set.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Time_Set.Location = new System.Drawing.Point(253, 465);
            this.pic_Time_Set.Name = "pic_Time_Set";
            this.pic_Time_Set.Size = new System.Drawing.Size(250, 100);
            this.pic_Time_Set.TabIndex = 3;
            this.pic_Time_Set.TabStop = false;
            // 
            // pic_Time_Back
            // 
            this.pic_Time_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.pic_Time_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Time_Back.Location = new System.Drawing.Point(10, 610);
            this.pic_Time_Back.Name = "pic_Time_Back";
            this.pic_Time_Back.Size = new System.Drawing.Size(150, 80);
            this.pic_Time_Back.TabIndex = 2;
            this.pic_Time_Back.TabStop = false;
            this.pic_Time_Back.Click += new System.EventHandler(this.pic_Time_Back_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.Location = new System.Drawing.Point(402, 329);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(101, 86);
            this.label12.TabIndex = 1;
            this.label12.Text = "회";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(402, 163);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(133, 86);
            this.label9.TabIndex = 1;
            this.label9.Text = "sec";
            // 
            // lb_Count
            // 
            this.lb_Count.AutoSize = true;
            this.lb_Count.Font = new System.Drawing.Font("맑은 고딕", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Count.Location = new System.Drawing.Point(249, 295);
            this.lb_Count.Name = "lb_Count";
            this.lb_Count.Size = new System.Drawing.Size(167, 128);
            this.lb_Count.TabIndex = 1;
            this.lb_Count.Text = "20";
            // 
            // pic_Count_Minus
            // 
            this.pic_Count_Minus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_minus;
            this.pic_Count_Minus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Count_Minus.Location = new System.Drawing.Point(566, 303);
            this.pic_Count_Minus.Name = "pic_Count_Minus";
            this.pic_Count_Minus.Size = new System.Drawing.Size(120, 120);
            this.pic_Count_Minus.TabIndex = 0;
            this.pic_Count_Minus.TabStop = false;
            this.pic_Count_Minus.Click += new System.EventHandler(this.pic_Count_Minus_Click);
            // 
            // lb_Time
            // 
            this.lb_Time.AutoSize = true;
            this.lb_Time.Font = new System.Drawing.Font("맑은 고딕", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Time.Location = new System.Drawing.Point(247, 128);
            this.lb_Time.Name = "lb_Time";
            this.lb_Time.Size = new System.Drawing.Size(167, 128);
            this.lb_Time.TabIndex = 1;
            this.lb_Time.Text = "10";
            // 
            // pic_Count_Plus
            // 
            this.pic_Count_Plus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_plus;
            this.pic_Count_Plus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Count_Plus.Location = new System.Drawing.Point(72, 303);
            this.pic_Count_Plus.Name = "pic_Count_Plus";
            this.pic_Count_Plus.Size = new System.Drawing.Size(120, 120);
            this.pic_Count_Plus.TabIndex = 0;
            this.pic_Count_Plus.TabStop = false;
            this.pic_Count_Plus.Click += new System.EventHandler(this.pic_Count_Plus_Click);
            // 
            // pic_Time_Minus
            // 
            this.pic_Time_Minus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_minus;
            this.pic_Time_Minus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Time_Minus.Location = new System.Drawing.Point(566, 136);
            this.pic_Time_Minus.Name = "pic_Time_Minus";
            this.pic_Time_Minus.Size = new System.Drawing.Size(120, 120);
            this.pic_Time_Minus.TabIndex = 0;
            this.pic_Time_Minus.TabStop = false;
            this.pic_Time_Minus.Click += new System.EventHandler(this.pic_Time_Minus_Click);
            // 
            // pic_Time_Plus
            // 
            this.pic_Time_Plus.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_plus;
            this.pic_Time_Plus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Time_Plus.Location = new System.Drawing.Point(72, 136);
            this.pic_Time_Plus.Name = "pic_Time_Plus";
            this.pic_Time_Plus.Size = new System.Drawing.Size(120, 120);
            this.pic_Time_Plus.TabIndex = 0;
            this.pic_Time_Plus.TabStop = false;
            this.pic_Time_Plus.Click += new System.EventHandler(this.pic_Time_Plus_Click);
            // 
            // pictureBox9
            // 
            this.pictureBox9.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox9.Location = new System.Drawing.Point(0, 0);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox9.TabIndex = 5;
            this.pictureBox9.TabStop = false;
            // 
            // p_selKind
            // 
            this.p_selKind.BackColor = System.Drawing.Color.Transparent;
            this.p_selKind.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_selKind.BackgroundImage")));
            this.p_selKind.Controls.Add(this.lb_Select_Pro);
            this.p_selKind.Controls.Add(this.lb_Select_Sport);
            this.p_selKind.Controls.Add(this.pic_SelKind_Back);
            this.p_selKind.Controls.Add(this.pic_Select_Pro);
            this.p_selKind.Controls.Add(this.pic_Select_Sport);
            this.p_selKind.Controls.Add(this.pictureBox11);
            this.p_selKind.Location = new System.Drawing.Point(976, 478);
            this.p_selKind.Name = "p_selKind";
            this.p_selKind.Size = new System.Drawing.Size(20, 20);
            this.p_selKind.TabIndex = 3;
            this.p_selKind.Visible = false;
            // 
            // lb_Select_Pro
            // 
            this.lb_Select_Pro.Font = new System.Drawing.Font("맑은 고딕", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Select_Pro.ForeColor = System.Drawing.Color.White;
            this.lb_Select_Pro.Location = new System.Drawing.Point(0, 0);
            this.lb_Select_Pro.Name = "lb_Select_Pro";
            this.lb_Select_Pro.Size = new System.Drawing.Size(300, 400);
            this.lb_Select_Pro.TabIndex = 3;
            this.lb_Select_Pro.Text = "퍼스널\r\n트레이닝";
            this.lb_Select_Pro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Select_Pro.Click += new System.EventHandler(this.lb_Select_Pro_Click);
            // 
            // lb_Select_Sport
            // 
            this.lb_Select_Sport.Font = new System.Drawing.Font("맑은 고딕", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Select_Sport.ForeColor = System.Drawing.Color.White;
            this.lb_Select_Sport.Location = new System.Drawing.Point(0, 0);
            this.lb_Select_Sport.Name = "lb_Select_Sport";
            this.lb_Select_Sport.Size = new System.Drawing.Size(300, 400);
            this.lb_Select_Sport.TabIndex = 2;
            this.lb_Select_Sport.Text = "스포츠\r\n트레이닝";
            this.lb_Select_Sport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Select_Sport.Click += new System.EventHandler(this.lb_Select_Sport_Click);
            // 
            // pic_SelKind_Back
            // 
            this.pic_SelKind_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.pic_SelKind_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_SelKind_Back.Location = new System.Drawing.Point(10, 610);
            this.pic_SelKind_Back.Name = "pic_SelKind_Back";
            this.pic_SelKind_Back.Size = new System.Drawing.Size(150, 80);
            this.pic_SelKind_Back.TabIndex = 1;
            this.pic_SelKind_Back.TabStop = false;
            this.pic_SelKind_Back.Click += new System.EventHandler(this.pic_SelKind_Back_Click);
            // 
            // pic_Select_Pro
            // 
            this.pic_Select_Pro.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square;
            this.pic_Select_Pro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Select_Pro.Location = new System.Drawing.Point(420, 123);
            this.pic_Select_Pro.Name = "pic_Select_Pro";
            this.pic_Select_Pro.Size = new System.Drawing.Size(300, 400);
            this.pic_Select_Pro.TabIndex = 0;
            this.pic_Select_Pro.TabStop = false;
            // 
            // pic_Select_Sport
            // 
            this.pic_Select_Sport.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square;
            this.pic_Select_Sport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Select_Sport.Location = new System.Drawing.Point(45, 123);
            this.pic_Select_Sport.Name = "pic_Select_Sport";
            this.pic_Select_Sport.Size = new System.Drawing.Size(300, 400);
            this.pic_Select_Sport.TabIndex = 0;
            this.pic_Select_Sport.TabStop = false;
            // 
            // pictureBox11
            // 
            this.pictureBox11.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox11.Location = new System.Drawing.Point(0, 0);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox11.TabIndex = 4;
            this.pictureBox11.TabStop = false;
            // 
            // p_exerMeter
            // 
            this.p_exerMeter.BackColor = System.Drawing.Color.Transparent;
            this.p_exerMeter.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_exerMeter.BackgroundImage")));
            this.p_exerMeter.Controls.Add(this.lb_Meter_Status);
            this.p_exerMeter.Controls.Add(this.lb_Meter_Set);
            this.p_exerMeter.Controls.Add(this.Pic_Meter_Back);
            this.p_exerMeter.Controls.Add(this.lb_Meter3);
            this.p_exerMeter.Controls.Add(this.lb_Meter2);
            this.p_exerMeter.Controls.Add(this.lb_Meter1);
            this.p_exerMeter.Controls.Add(this.Pic_Meter_Set);
            this.p_exerMeter.Controls.Add(this.lb_MeterTxt_3);
            this.p_exerMeter.Controls.Add(this.pic_Meter3);
            this.p_exerMeter.Controls.Add(this.lb_MeterTxt_2);
            this.p_exerMeter.Controls.Add(this.pic_Meter2);
            this.p_exerMeter.Controls.Add(this.lb_MeterTxt_1);
            this.p_exerMeter.Controls.Add(this.pic_Meter1);
            this.p_exerMeter.Controls.Add(this.pictureBox8);
            this.p_exerMeter.Location = new System.Drawing.Point(976, 290);
            this.p_exerMeter.Name = "p_exerMeter";
            this.p_exerMeter.Size = new System.Drawing.Size(20, 20);
            this.p_exerMeter.TabIndex = 3;
            this.p_exerMeter.Visible = false;
            // 
            // lb_Meter_Status
            // 
            this.lb_Meter_Status.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Meter_Status.Location = new System.Drawing.Point(42, 22);
            this.lb_Meter_Status.Name = "lb_Meter_Status";
            this.lb_Meter_Status.Size = new System.Drawing.Size(700, 80);
            this.lb_Meter_Status.TabIndex = 10;
            this.lb_Meter_Status.Text = "180";
            this.lb_Meter_Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Meter_Set
            // 
            this.lb_Meter_Set.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Meter_Set.ForeColor = System.Drawing.Color.White;
            this.lb_Meter_Set.Location = new System.Drawing.Point(0, 0);
            this.lb_Meter_Set.Name = "lb_Meter_Set";
            this.lb_Meter_Set.Size = new System.Drawing.Size(250, 100);
            this.lb_Meter_Set.TabIndex = 8;
            this.lb_Meter_Set.Text = "측정 완료";
            this.lb_Meter_Set.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Meter_Set.Click += new System.EventHandler(this.lb_Meter_Set_Click);
            // 
            // Pic_Meter_Back
            // 
            this.Pic_Meter_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.Pic_Meter_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Pic_Meter_Back.Location = new System.Drawing.Point(10, 610);
            this.Pic_Meter_Back.Name = "Pic_Meter_Back";
            this.Pic_Meter_Back.Size = new System.Drawing.Size(150, 80);
            this.Pic_Meter_Back.TabIndex = 7;
            this.Pic_Meter_Back.TabStop = false;
            this.Pic_Meter_Back.Click += new System.EventHandler(this.Pic_Meter_Back_Click);
            // 
            // lb_Meter3
            // 
            this.lb_Meter3.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Meter3.ForeColor = System.Drawing.Color.White;
            this.lb_Meter3.Location = new System.Drawing.Point(0, 0);
            this.lb_Meter3.Name = "lb_Meter3";
            this.lb_Meter3.Size = new System.Drawing.Size(120, 120);
            this.lb_Meter3.TabIndex = 6;
            this.lb_Meter3.Text = "3";
            this.lb_Meter3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Meter2
            // 
            this.lb_Meter2.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Meter2.ForeColor = System.Drawing.Color.White;
            this.lb_Meter2.Location = new System.Drawing.Point(0, 0);
            this.lb_Meter2.Name = "lb_Meter2";
            this.lb_Meter2.Size = new System.Drawing.Size(120, 120);
            this.lb_Meter2.TabIndex = 5;
            this.lb_Meter2.Text = "2";
            this.lb_Meter2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Meter1
            // 
            this.lb_Meter1.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Meter1.ForeColor = System.Drawing.Color.White;
            this.lb_Meter1.Location = new System.Drawing.Point(0, 0);
            this.lb_Meter1.Name = "lb_Meter1";
            this.lb_Meter1.Size = new System.Drawing.Size(120, 120);
            this.lb_Meter1.TabIndex = 4;
            this.lb_Meter1.Text = "1";
            this.lb_Meter1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Pic_Meter_Set
            // 
            this.Pic_Meter_Set.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_logout;
            this.Pic_Meter_Set.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Pic_Meter_Set.Location = new System.Drawing.Point(262, 438);
            this.Pic_Meter_Set.Name = "Pic_Meter_Set";
            this.Pic_Meter_Set.Size = new System.Drawing.Size(250, 100);
            this.Pic_Meter_Set.TabIndex = 3;
            this.Pic_Meter_Set.TabStop = false;
            // 
            // lb_MeterTxt_3
            // 
            this.lb_MeterTxt_3.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_MeterTxt_3.Location = new System.Drawing.Point(512, 259);
            this.lb_MeterTxt_3.Name = "lb_MeterTxt_3";
            this.lb_MeterTxt_3.Size = new System.Drawing.Size(230, 155);
            this.lb_MeterTxt_3.TabIndex = 1;
            this.lb_MeterTxt_3.Text = "0";
            this.lb_MeterTxt_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_Meter3
            // 
            this.pic_Meter3.BackColor = System.Drawing.Color.Transparent;
            this.pic_Meter3.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_login;
            this.pic_Meter3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Meter3.Location = new System.Drawing.Point(559, 130);
            this.pic_Meter3.Name = "pic_Meter3";
            this.pic_Meter3.Size = new System.Drawing.Size(120, 120);
            this.pic_Meter3.TabIndex = 0;
            this.pic_Meter3.TabStop = false;
            // 
            // lb_MeterTxt_2
            // 
            this.lb_MeterTxt_2.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_MeterTxt_2.Location = new System.Drawing.Point(272, 259);
            this.lb_MeterTxt_2.Name = "lb_MeterTxt_2";
            this.lb_MeterTxt_2.Size = new System.Drawing.Size(230, 155);
            this.lb_MeterTxt_2.TabIndex = 1;
            this.lb_MeterTxt_2.Text = "0";
            this.lb_MeterTxt_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_Meter2
            // 
            this.pic_Meter2.BackColor = System.Drawing.Color.Transparent;
            this.pic_Meter2.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_login;
            this.pic_Meter2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Meter2.Location = new System.Drawing.Point(324, 128);
            this.pic_Meter2.Name = "pic_Meter2";
            this.pic_Meter2.Size = new System.Drawing.Size(120, 120);
            this.pic_Meter2.TabIndex = 0;
            this.pic_Meter2.TabStop = false;
            // 
            // lb_MeterTxt_1
            // 
            this.lb_MeterTxt_1.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_MeterTxt_1.Location = new System.Drawing.Point(27, 259);
            this.lb_MeterTxt_1.Name = "lb_MeterTxt_1";
            this.lb_MeterTxt_1.Size = new System.Drawing.Size(230, 155);
            this.lb_MeterTxt_1.TabIndex = 1;
            this.lb_MeterTxt_1.Text = "0";
            this.lb_MeterTxt_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_Meter1
            // 
            this.pic_Meter1.BackColor = System.Drawing.Color.Transparent;
            this.pic_Meter1.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_login;
            this.pic_Meter1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_Meter1.Location = new System.Drawing.Point(78, 130);
            this.pic_Meter1.Name = "pic_Meter1";
            this.pic_Meter1.Size = new System.Drawing.Size(120, 120);
            this.pic_Meter1.TabIndex = 0;
            this.pic_Meter1.TabStop = false;
            // 
            // pictureBox8
            // 
            this.pictureBox8.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox8.Location = new System.Drawing.Point(0, 0);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox8.TabIndex = 9;
            this.pictureBox8.TabStop = false;
            // 
            // p_selPro
            // 
            this.p_selPro.BackColor = System.Drawing.Color.Transparent;
            this.p_selPro.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_selPro.BackgroundImage")));
            this.p_selPro.Controls.Add(this.lb_SelectMode);
            this.p_selPro.Controls.Add(this.lb_SelectMode_Status);
            this.p_selPro.Controls.Add(this.lb_SelectMode_9);
            this.p_selPro.Controls.Add(this.lb_SelectMode_8);
            this.p_selPro.Controls.Add(this.lb_SelectMode_7);
            this.p_selPro.Controls.Add(this.lb_SelectMode_6);
            this.p_selPro.Controls.Add(this.lb_SelectMode_5);
            this.p_selPro.Controls.Add(this.lb_SelectMode_4);
            this.p_selPro.Controls.Add(this.lb_SelectMode_3);
            this.p_selPro.Controls.Add(this.lb_SelectMode_2);
            this.p_selPro.Controls.Add(this.lb_SelectMode_1);
            this.p_selPro.Controls.Add(this.pic_SelectNext);
            this.p_selPro.Controls.Add(this.pic_SelectAgain);
            this.p_selPro.Controls.Add(this.pic_SelectMode_Back);
            this.p_selPro.Controls.Add(this.pic_SelectMode_9);
            this.p_selPro.Controls.Add(this.pic_SelectMode_6);
            this.p_selPro.Controls.Add(this.pic_SelectMode_8);
            this.p_selPro.Controls.Add(this.pic_SelectMode_5);
            this.p_selPro.Controls.Add(this.pic_SelectMode_3);
            this.p_selPro.Controls.Add(this.pic_SelectMode_7);
            this.p_selPro.Controls.Add(this.pic_SelectMode_2);
            this.p_selPro.Controls.Add(this.pic_SelectMode_4);
            this.p_selPro.Controls.Add(this.pic_SelectMode_1);
            this.p_selPro.Controls.Add(this.pictureBox12);
            this.p_selPro.Location = new System.Drawing.Point(976, 540);
            this.p_selPro.Name = "p_selPro";
            this.p_selPro.Size = new System.Drawing.Size(20, 20);
            this.p_selPro.TabIndex = 4;
            this.p_selPro.Visible = false;
            // 
            // lb_SelectMode
            // 
            this.lb_SelectMode.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode.ForeColor = System.Drawing.Color.Black;
            this.lb_SelectMode.Location = new System.Drawing.Point(239, 522);
            this.lb_SelectMode.Name = "lb_SelectMode";
            this.lb_SelectMode.Size = new System.Drawing.Size(290, 80);
            this.lb_SelectMode.TabIndex = 14;
            this.lb_SelectMode.Text = "1 / 1";
            this.lb_SelectMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_SelectMode_Status
            // 
            this.lb_SelectMode_Status.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_Status.ForeColor = System.Drawing.Color.Black;
            this.lb_SelectMode_Status.Location = new System.Drawing.Point(96, 35);
            this.lb_SelectMode_Status.Name = "lb_SelectMode_Status";
            this.lb_SelectMode_Status.Size = new System.Drawing.Size(578, 80);
            this.lb_SelectMode_Status.TabIndex = 13;
            this.lb_SelectMode_Status.Text = "스포츠 모드";
            this.lb_SelectMode_Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_SelectMode_9
            // 
            this.lb_SelectMode_9.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_9.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_9.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_9.Name = "lb_SelectMode_9";
            this.lb_SelectMode_9.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_9.TabIndex = 12;
            this.lb_SelectMode_9.Text = "스포츠 이름";
            this.lb_SelectMode_9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_9.Click += new System.EventHandler(this.lb_SelectMode_9_Click);
            // 
            // lb_SelectMode_8
            // 
            this.lb_SelectMode_8.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_8.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_8.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_8.Name = "lb_SelectMode_8";
            this.lb_SelectMode_8.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_8.TabIndex = 11;
            this.lb_SelectMode_8.Text = "스포츠 이름";
            this.lb_SelectMode_8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_8.Click += new System.EventHandler(this.lb_SelectMode_8_Click);
            // 
            // lb_SelectMode_7
            // 
            this.lb_SelectMode_7.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_7.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_7.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_7.Name = "lb_SelectMode_7";
            this.lb_SelectMode_7.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_7.TabIndex = 10;
            this.lb_SelectMode_7.Text = "스포츠 이름";
            this.lb_SelectMode_7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_7.Click += new System.EventHandler(this.lb_SelectMode_7_Click);
            // 
            // lb_SelectMode_6
            // 
            this.lb_SelectMode_6.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_6.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_6.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_6.Name = "lb_SelectMode_6";
            this.lb_SelectMode_6.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_6.TabIndex = 9;
            this.lb_SelectMode_6.Text = "스포츠 이름";
            this.lb_SelectMode_6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_6.Click += new System.EventHandler(this.lb_SelectMode_6_Click);
            // 
            // lb_SelectMode_5
            // 
            this.lb_SelectMode_5.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_5.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_5.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_5.Name = "lb_SelectMode_5";
            this.lb_SelectMode_5.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_5.TabIndex = 8;
            this.lb_SelectMode_5.Text = "스포츠 이름";
            this.lb_SelectMode_5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_5.Click += new System.EventHandler(this.lb_SelectMode_5_Click);
            // 
            // lb_SelectMode_4
            // 
            this.lb_SelectMode_4.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_4.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_4.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_4.Name = "lb_SelectMode_4";
            this.lb_SelectMode_4.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_4.TabIndex = 7;
            this.lb_SelectMode_4.Text = "스포츠 이름";
            this.lb_SelectMode_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_4.Click += new System.EventHandler(this.lb_SelectMode_4_Click);
            // 
            // lb_SelectMode_3
            // 
            this.lb_SelectMode_3.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_3.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_3.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_3.Name = "lb_SelectMode_3";
            this.lb_SelectMode_3.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_3.TabIndex = 6;
            this.lb_SelectMode_3.Text = "스포츠 이름";
            this.lb_SelectMode_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_3.Click += new System.EventHandler(this.lb_SelectMode_3_Click);
            // 
            // lb_SelectMode_2
            // 
            this.lb_SelectMode_2.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_2.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_2.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_2.Name = "lb_SelectMode_2";
            this.lb_SelectMode_2.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_2.TabIndex = 5;
            this.lb_SelectMode_2.Text = "스포츠 이름";
            this.lb_SelectMode_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_2.Click += new System.EventHandler(this.lb_SelectMode_2_Click);
            // 
            // lb_SelectMode_1
            // 
            this.lb_SelectMode_1.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_SelectMode_1.ForeColor = System.Drawing.Color.White;
            this.lb_SelectMode_1.Location = new System.Drawing.Point(0, 0);
            this.lb_SelectMode_1.Name = "lb_SelectMode_1";
            this.lb_SelectMode_1.Size = new System.Drawing.Size(180, 110);
            this.lb_SelectMode_1.TabIndex = 4;
            this.lb_SelectMode_1.Text = "스포츠 이름";
            this.lb_SelectMode_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_SelectMode_1.Click += new System.EventHandler(this.lb_SelectMode_1_Click);
            // 
            // pic_SelectNext
            // 
            this.pic_SelectNext.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_next_2;
            this.pic_SelectNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_SelectNext.Location = new System.Drawing.Point(691, 234);
            this.pic_SelectNext.Name = "pic_SelectNext";
            this.pic_SelectNext.Size = new System.Drawing.Size(70, 150);
            this.pic_SelectNext.TabIndex = 3;
            this.pic_SelectNext.TabStop = false;
            this.pic_SelectNext.Click += new System.EventHandler(this.pic_SelectNext_Click);
            // 
            // pic_SelectAgain
            // 
            this.pic_SelectAgain.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_next_1;
            this.pic_SelectAgain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_SelectAgain.Location = new System.Drawing.Point(8, 234);
            this.pic_SelectAgain.Name = "pic_SelectAgain";
            this.pic_SelectAgain.Size = new System.Drawing.Size(70, 150);
            this.pic_SelectAgain.TabIndex = 2;
            this.pic_SelectAgain.TabStop = false;
            this.pic_SelectAgain.Click += new System.EventHandler(this.pic_SelectAgain_Click);
            // 
            // pic_SelectMode_Back
            // 
            this.pic_SelectMode_Back.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_back;
            this.pic_SelectMode_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_SelectMode_Back.Location = new System.Drawing.Point(10, 610);
            this.pic_SelectMode_Back.Name = "pic_SelectMode_Back";
            this.pic_SelectMode_Back.Size = new System.Drawing.Size(150, 80);
            this.pic_SelectMode_Back.TabIndex = 1;
            this.pic_SelectMode_Back.TabStop = false;
            this.pic_SelectMode_Back.Click += new System.EventHandler(this.pic_SelectMode_Back_Click);
            // 
            // pic_SelectMode_9
            // 
            this.pic_SelectMode_9.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_9.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_9.Location = new System.Drawing.Point(494, 376);
            this.pic_SelectMode_9.Name = "pic_SelectMode_9";
            this.pic_SelectMode_9.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_9.TabIndex = 0;
            this.pic_SelectMode_9.TabStop = false;
            // 
            // pic_SelectMode_6
            // 
            this.pic_SelectMode_6.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_6.Location = new System.Drawing.Point(494, 255);
            this.pic_SelectMode_6.Name = "pic_SelectMode_6";
            this.pic_SelectMode_6.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_6.TabIndex = 0;
            this.pic_SelectMode_6.TabStop = false;
            // 
            // pic_SelectMode_8
            // 
            this.pic_SelectMode_8.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_8.Location = new System.Drawing.Point(296, 376);
            this.pic_SelectMode_8.Name = "pic_SelectMode_8";
            this.pic_SelectMode_8.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_8.TabIndex = 0;
            this.pic_SelectMode_8.TabStop = false;
            // 
            // pic_SelectMode_5
            // 
            this.pic_SelectMode_5.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_5.Location = new System.Drawing.Point(296, 255);
            this.pic_SelectMode_5.Name = "pic_SelectMode_5";
            this.pic_SelectMode_5.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_5.TabIndex = 0;
            this.pic_SelectMode_5.TabStop = false;
            // 
            // pic_SelectMode_3
            // 
            this.pic_SelectMode_3.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_3.Location = new System.Drawing.Point(495, 133);
            this.pic_SelectMode_3.Name = "pic_SelectMode_3";
            this.pic_SelectMode_3.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_3.TabIndex = 0;
            this.pic_SelectMode_3.TabStop = false;
            // 
            // pic_SelectMode_7
            // 
            this.pic_SelectMode_7.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_7.Location = new System.Drawing.Point(97, 376);
            this.pic_SelectMode_7.Name = "pic_SelectMode_7";
            this.pic_SelectMode_7.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_7.TabIndex = 0;
            this.pic_SelectMode_7.TabStop = false;
            // 
            // pic_SelectMode_2
            // 
            this.pic_SelectMode_2.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_2.Location = new System.Drawing.Point(296, 133);
            this.pic_SelectMode_2.Name = "pic_SelectMode_2";
            this.pic_SelectMode_2.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_2.TabIndex = 0;
            this.pic_SelectMode_2.TabStop = false;
            // 
            // pic_SelectMode_4
            // 
            this.pic_SelectMode_4.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_4.Location = new System.Drawing.Point(96, 254);
            this.pic_SelectMode_4.Name = "pic_SelectMode_4";
            this.pic_SelectMode_4.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_4.TabIndex = 0;
            this.pic_SelectMode_4.TabStop = false;
            // 
            // pic_SelectMode_1
            // 
            this.pic_SelectMode_1.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_square_off;
            this.pic_SelectMode_1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_SelectMode_1.Location = new System.Drawing.Point(96, 132);
            this.pic_SelectMode_1.Name = "pic_SelectMode_1";
            this.pic_SelectMode_1.Size = new System.Drawing.Size(180, 110);
            this.pic_SelectMode_1.TabIndex = 0;
            this.pic_SelectMode_1.TabStop = false;
            // 
            // pictureBox12
            // 
            this.pictureBox12.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox12.Location = new System.Drawing.Point(0, 0);
            this.pictureBox12.Name = "pictureBox12";
            this.pictureBox12.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox12.TabIndex = 15;
            this.pictureBox12.TabStop = false;
            // 
            // p_TrnSelect
            // 
            this.p_TrnSelect.BackColor = System.Drawing.Color.Transparent;
            this.p_TrnSelect.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("p_TrnSelect.BackgroundImage")));
            this.p_TrnSelect.Controls.Add(this.lb_ProgramExe);
            this.p_TrnSelect.Controls.Add(this.lb_AdminExe);
            this.p_TrnSelect.Controls.Add(this.lb_FreeExe);
            this.p_TrnSelect.Controls.Add(this.pic_ProgramExe);
            this.p_TrnSelect.Controls.Add(this.pic_AdminExe);
            this.p_TrnSelect.Controls.Add(this.pic_FreeExe);
            this.p_TrnSelect.Controls.Add(this.pictureBox5);
            this.p_TrnSelect.Location = new System.Drawing.Point(976, 158);
            this.p_TrnSelect.Name = "p_TrnSelect";
            this.p_TrnSelect.Size = new System.Drawing.Size(20, 20);
            this.p_TrnSelect.TabIndex = 3;
            this.p_TrnSelect.Visible = false;
            // 
            // lb_ProgramExe
            // 
            this.lb_ProgramExe.BackColor = System.Drawing.Color.Transparent;
            this.lb_ProgramExe.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_ProgramExe.ForeColor = System.Drawing.Color.White;
            this.lb_ProgramExe.Location = new System.Drawing.Point(0, 0);
            this.lb_ProgramExe.Name = "lb_ProgramExe";
            this.lb_ProgramExe.Size = new System.Drawing.Size(230, 230);
            this.lb_ProgramExe.TabIndex = 3;
            this.lb_ProgramExe.Text = "프로그램\r\n트레이닝";
            this.lb_ProgramExe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_ProgramExe.Click += new System.EventHandler(this.lb_ProgramExe_Click);
            // 
            // lb_AdminExe
            // 
            this.lb_AdminExe.BackColor = System.Drawing.Color.Transparent;
            this.lb_AdminExe.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_AdminExe.ForeColor = System.Drawing.Color.White;
            this.lb_AdminExe.Location = new System.Drawing.Point(0, 0);
            this.lb_AdminExe.Name = "lb_AdminExe";
            this.lb_AdminExe.Size = new System.Drawing.Size(230, 230);
            this.lb_AdminExe.TabIndex = 2;
            this.lb_AdminExe.Text = "전문가 \r\n트레이닝";
            this.lb_AdminExe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_AdminExe.Click += new System.EventHandler(this.lb_AdminExe_Click);
            // 
            // lb_FreeExe
            // 
            this.lb_FreeExe.BackColor = System.Drawing.Color.Transparent;
            this.lb_FreeExe.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_FreeExe.ForeColor = System.Drawing.Color.White;
            this.lb_FreeExe.Location = new System.Drawing.Point(0, 0);
            this.lb_FreeExe.Name = "lb_FreeExe";
            this.lb_FreeExe.Size = new System.Drawing.Size(230, 230);
            this.lb_FreeExe.TabIndex = 1;
            this.lb_FreeExe.Text = "프리 \r\n트레이닝";
            this.lb_FreeExe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_FreeExe.Click += new System.EventHandler(this.lb_FreeExe_Click);
            // 
            // pic_ProgramExe
            // 
            this.pic_ProgramExe.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_btn03;
            this.pic_ProgramExe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_ProgramExe.Location = new System.Drawing.Point(514, 225);
            this.pic_ProgramExe.Name = "pic_ProgramExe";
            this.pic_ProgramExe.Size = new System.Drawing.Size(230, 230);
            this.pic_ProgramExe.TabIndex = 0;
            this.pic_ProgramExe.TabStop = false;
            // 
            // pic_AdminExe
            // 
            this.pic_AdminExe.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_btn02;
            this.pic_AdminExe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_AdminExe.Location = new System.Drawing.Point(269, 225);
            this.pic_AdminExe.Name = "pic_AdminExe";
            this.pic_AdminExe.Size = new System.Drawing.Size(230, 230);
            this.pic_AdminExe.TabIndex = 0;
            this.pic_AdminExe.TabStop = false;
            // 
            // pic_FreeExe
            // 
            this.pic_FreeExe.BackgroundImage = global::EMOTH_ver01.Properties.Resources.n_btn01;
            this.pic_FreeExe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_FreeExe.Location = new System.Drawing.Point(24, 225);
            this.pic_FreeExe.Name = "pic_FreeExe";
            this.pic_FreeExe.Size = new System.Drawing.Size(230, 230);
            this.pic_FreeExe.TabIndex = 0;
            this.pic_FreeExe.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.Location = new System.Drawing.Point(0, 0);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(1280, 1000);
            this.pictureBox5.TabIndex = 4;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pictureBox4.Location = new System.Drawing.Point(0, 760);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(768, 10);
            this.pictureBox4.TabIndex = 16;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(190, 556);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(173, 57);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1202, 1080);
            this.Controls.Add(this.p_Buttons);
            this.Controls.Add(this.p_Web);
            this.Controls.Add(this.p_Video);
            this.Controls.Add(this.p_exerMain);
            this.Controls.Add(this.p_exetMain2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.p_selExer);
            this.Controls.Add(this.p_Login);
            this.Controls.Add(this.p_exerMethod);
            this.Controls.Add(this.p_exerWeight);
            this.Controls.Add(this.p_timeSet);
            this.Controls.Add(this.p_selKind);
            this.Controls.Add(this.p_exerMeter);
            this.Controls.Add(this.p_selPro);
            this.Controls.Add(this.p_TrnSelect);
            this.Controls.Add(this.pictureBox4);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Form1";
            this.p_Web.ResumeLayout(false);
            this.p_Web.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.p_Buttons.ResumeLayout(false);
            this.p_Video.ResumeLayout(false);
            this.p_Video.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Web)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Video)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Music)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox13)).EndInit();
            this.p_exerMain.ResumeLayout(false);
            this.p_exerMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ch_Main1_Chart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Minus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Start)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Plus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main_Weight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            this.p_exetMain2.ResumeLayout(false);
            this.p_exetMain2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ch_Main2_Chart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Minus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Plus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Set)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Start)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Next)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main2_Again)).EndInit();
            this.p_selExer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelExer_Set)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelExer_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_DOWN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_UP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_DOWN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_UP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_LIST_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CLEAR_Image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Middle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_DEL_Image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Low)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ADD_Image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Exe_Image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Height)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.p_Login.ResumeLayout(false);
            this.p_Login.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.p_exerMethod.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_exerMethod_Skip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_exerMethod_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Timer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Speed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_PeakPower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.p_exerWeight.ResumeLayout(false);
            this.p_exerWeight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_eW_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_eW_Weight_Set)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_eW_Minus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_eW_Plus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            this.p_timeSet.ResumeLayout(false);
            this.p_timeSet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Time_Set)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Time_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Count_Minus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Count_Plus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Time_Minus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Time_Plus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            this.p_selKind.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelKind_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Select_Pro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Select_Sport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).EndInit();
            this.p_exerMeter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Meter_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Meter_Set)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Meter3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Meter2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Meter1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            this.p_selPro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectNext)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectAgain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_Back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_SelectMode_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox12)).EndInit();
            this.p_TrnSelect.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_ProgramExe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_AdminExe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_FreeExe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_exerMeter;
        private System.Windows.Forms.Panel p_timeSet;
        private System.Windows.Forms.DataVisualization.Charting.Chart ch_Main1_Chart;
        private System.Windows.Forms.Panel p_exetMain2;
        private System.Windows.Forms.DataVisualization.Charting.Chart ch_Main2_Chart;
        private System.Windows.Forms.OpenFileDialog openFileDialogs;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private System.Windows.Forms.Panel p_Web;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.WebBrowser webBrowser;
        private Buffer_Panel p_Login;
        private Buffer_Panel panel2;
        private Buffer_Button btn_Close;
        private Buffer_TextBox txt_LoginPwd;
        private Buffer_TextBox txt_LoginID;
        private Buffer_Button btn_Guest;
        private Buffer_Button btn_Login;
        private Buffer_PictureBox pictureBox2;
        private Buffer_Panel p_TrnSelect;
        private Buffer_PictureBox pic_ProgramExe;
        private Buffer_PictureBox pic_AdminExe;
        private Buffer_PictureBox pic_FreeExe;
        private Buffer_Label lb_FreeExe;
        private Buffer_Panel p_exerMethod;
        private Buffer_Label lb_PeakPower;
        private Buffer_PictureBox pic_Timer;
        private Buffer_PictureBox pic_Speed;
        private Buffer_PictureBox pic_PeakPower;
        private Buffer_Panel p_exerWeight;
        private Buffer_Label label5;
        private Buffer_Label lb_eW_Weight;
        private Buffer_PictureBox pic_eW_Minus;
        private Buffer_PictureBox pic_eW_Plus;
        private Buffer_Label lb_MeterTxt_1;
        private Buffer_PictureBox pic_Meter1;
        private Buffer_Label lb_MeterTxt_3;
        private Buffer_PictureBox pic_Meter3;
        private Buffer_Label lb_MeterTxt_2;
        private Buffer_PictureBox pic_Meter2;
        private Buffer_Label label12;
        private Buffer_Label label9;
        private Buffer_Label lb_Count;
        private Buffer_PictureBox pic_Count_Minus;
        private Buffer_Label lb_Time;
        private Buffer_PictureBox pic_Count_Plus;
        private Buffer_PictureBox pic_Time_Minus;
        private Buffer_PictureBox pic_Time_Plus;
        private Buffer_Panel p_exerMain;
        private Buffer_Label label13;
        private Buffer_Label label16;
        private Buffer_Label label15;
        private Buffer_Label label14;
        private Buffer_Label label21;
        private Buffer_Label lb_Main_Set;
        private Buffer_Label lb_Main_Speed;
        private Buffer_Label lb_Main_PK;
        private Buffer_Label lb_Main_Mode;
        private Buffer_Label label25;
        private Buffer_Label lb_Main_Weight_Txt;
        private Buffer_Label label23;
        private Buffer_Label lb_Main_Rep;
        private Buffer_PictureBox pic_Main_Minus;
        private Buffer_PictureBox pic_Main_Plus;
        private Buffer_PictureBox pic_Main_Weight;
        private Buffer_PictureBox pic_Main_Start;
        private Buffer_Panel p_selKind;
        private Buffer_PictureBox pic_Select_Pro;
        private Buffer_PictureBox pic_Select_Sport;
        private Buffer_Panel p_selPro;
        private Buffer_PictureBox pic_SelectMode_9;
        private Buffer_PictureBox pic_SelectMode_6;
        private Buffer_PictureBox pic_SelectMode_8;
        private Buffer_PictureBox pic_SelectMode_5;
        private Buffer_PictureBox pic_SelectMode_3;
        private Buffer_PictureBox pic_SelectMode_7;
        private Buffer_PictureBox pic_SelectMode_2;
        private Buffer_PictureBox pic_SelectMode_4;
        private Buffer_PictureBox pic_SelectMode_1;
        private Buffer_Panel p_selExer;
        private Buffer_PictureBox pic_ADD_LIST_5;
        private Buffer_PictureBox pic_ADD_LIST_4;
        private Buffer_PictureBox pic_ADD_LIST_2;
        private Buffer_PictureBox pic_ADD_LIST_3;
        private Buffer_PictureBox pic_ADD_LIST_1;
        private Buffer_PictureBox pic_ADD_5;
        private Buffer_PictureBox pic_ADD_4;
        private Buffer_PictureBox pic_ADD_3;
        private Buffer_PictureBox pic_ADD_2;
        private Buffer_PictureBox pic_ADD_1;
        private Buffer_PictureBox pic_Middle;
        private Buffer_PictureBox pic_Low;
        private Buffer_PictureBox pic_Height;
        private Buffer_PictureBox pic_ADD_LIST_DOWN;
        private Buffer_PictureBox pic_ADD_LIST_UP;
        private Buffer_PictureBox pic_ADD_DOWN;
        private Buffer_PictureBox pic_ADD_UP;
        private Buffer_PictureBox pic_CLEAR_Image;
        private Buffer_PictureBox pic_DEL_Image;
        private Buffer_PictureBox pic_ADD_Image;
        private Buffer_PictureBox pic_Exe_Image;
        private Buffer_Label lb_Exe_Name;
        private Buffer_PictureBox pic_SelExer_Back;
        private Buffer_Label lb_Exe_Select_Count;
        private Buffer_Label lb_Exe_Status;
        private Buffer_PictureBox pic_Main2_Image;
        private Buffer_Label label29;
        private Buffer_Label label35;
        private Buffer_Label label31;
        private Buffer_Label label30;
        private Buffer_Label lb_Main2_Speed;
        private Buffer_Label lb_Main2_PK;
        private Buffer_Label lb_Main2_Set_Txt;
        private Buffer_Label lb_Main2_image_Name;
        private Buffer_Label lb_Main2_ImageCnt;
        private Buffer_PictureBox pic_Main2_Next;
        private Buffer_PictureBox pic_Main2_Again;
        private Buffer_Label label40;
        private Buffer_PictureBox pic_Main2_Minus;
        private Buffer_PictureBox pic_Main2_Plus;
        private Buffer_PictureBox pic_Main2_Set;
        private Buffer_PictureBox pic_Main2_Start;
        private Buffer_Label label39;
        private Buffer_Label lb_Main2_Weight;
        private Buffer_Label lb_Main2_REP;
        private Buffer_Label lb_Main2_Status;
        private Buffer_Label lb_ProgramExe;
        private Buffer_Label lb_AdminExe;
        private Buffer_PictureBox pic_exerMethod_Back;
        private Buffer_PictureBox pic_exerMethod_Skip;
        private Buffer_Label lb_Timer;
        private Buffer_Label lb_Speed;
        private Buffer_PictureBox pic_eW_Back;
        private Buffer_PictureBox pic_eW_Weight_Set;
        private Buffer_Label lb_eW_Weight_Set;
        private Buffer_Label lb_Meter3;
        private Buffer_Label lb_Meter2;
        private Buffer_Label lb_Meter1;
        private Buffer_PictureBox Pic_Meter_Set;
        private Buffer_PictureBox Pic_Meter_Back;
        private Buffer_Label lb_Meter_Set;
        private Buffer_PictureBox pic_Time_Back;
        private Buffer_Label lb_Time_Set;
        private Buffer_PictureBox pic_Time_Set;
        private Buffer_PictureBox pic_Main_Back;
        private Buffer_Label lb_Main_Status;
        private Buffer_Label lb_Main_Start;
        private Buffer_Label lb_Main_Weight;
        private Buffer_PictureBox pic_SelKind_Back;
        private Buffer_Label lb_Select_Pro;
        private Buffer_Label lb_Select_Sport;
        private Buffer_Label lb_SelectMode_9;
        private Buffer_Label lb_SelectMode_8;
        private Buffer_Label lb_SelectMode_7;
        private Buffer_Label lb_SelectMode_6;
        private Buffer_Label lb_SelectMode_5;
        private Buffer_Label lb_SelectMode_4;
        private Buffer_Label lb_SelectMode_3;
        private Buffer_Label lb_SelectMode_2;
        private Buffer_Label lb_SelectMode_1;
        private Buffer_PictureBox pic_SelectNext;
        private Buffer_PictureBox pic_SelectAgain;
        private Buffer_PictureBox pic_SelectMode_Back;
        private Buffer_Label lb_SelectMode;
        private Buffer_Label lb_SelectMode_Status;
        private Buffer_Label lb_SelExer_Set;
        private Buffer_Label lb_CLEAR_Image;
        private Buffer_Label lb_DEL_Image;
        private Buffer_Label lb_ADD_Image;
        private Buffer_Label lb_Middle;
        private Buffer_Label lb_Low;
        private Buffer_Label lb_Height;
        private Buffer_Label lb_ADD_LIST_5;
        private Buffer_Label lb_ADD_LIST_4;
        private Buffer_Label lb_ADD_LIST_3;
        private Buffer_Label lb_ADD_LIST_2;
        private Buffer_Label lb_ADD_LIST_1;
        private Buffer_Label lb_ADD_5;
        private Buffer_Label lb_ADD_4;
        private Buffer_Label lb_ADD_3;
        private Buffer_Label lb_ADD_2;
        private Buffer_Label lb_ADD_1;
        private Buffer_PictureBox pic_SelExer_Set;
        private Buffer_Label label3;
        private Buffer_PictureBox pic_Main2_Back;
        private Buffer_Label label4;
        private Buffer_Label lb_Main2_Set;
        private Buffer_Label lb_Main2_Start;
        private Buffer_PictureBox pictureBox3;
        private Buffer_PictureBox pictureBox5;
        private Buffer_PictureBox pictureBox6;
        private Buffer_PictureBox pictureBox7;
        private Buffer_PictureBox pictureBox8;
        private Buffer_PictureBox pictureBox9;
        private Buffer_PictureBox pictureBox12;
        private Buffer_PictureBox pictureBox11;
        private Buffer_PictureBox pictureBox10;
        private Buffer_Label lb_Meter_Status;
        private Buffer_Label lb_Timer_View;
        private Buffer_Button btn_Open;
        private Buffer_Panel p_Video;
        private Buffer_Label lb_Filenames;
        private Buffer_Label label6;
        private Buffer_Button btn_WebSerch;
        private Buffer_TextBox txt_WebAdr;
        private Buffer_Button btn_WebHome;
        private Buffer_Button btn_WebFront;
        private Buffer_Button btn_WebBack;
        private Buffer_Panel p_Buttons;
        private Buffer_Button btn_BackBtn1;
        private Buffer_Button btn_BackBtn2;
        private Buffer_PictureBox Pic_Web;
        private Buffer_PictureBox Pic_Video;
        private Buffer_PictureBox Pic_Music;
        private Buffer_Label lb_Web;
        private Buffer_Label lb_Video;
        private Buffer_Label lb_Music;
        private Buffer_PictureBox pictureBox4;
        private Buffer_PictureBox pictureBox13;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

