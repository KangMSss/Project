namespace MOM_manage
{
    partial class MainPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnJoin = new System.Windows.Forms.Button();
            this.listID = new System.Windows.Forms.ListView();
            this.name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listDate = new System.Windows.Forms.ListView();
            this.date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.lvName = new System.Windows.Forms.Label();
            this.btnAll = new System.Windows.Forms.Button();
            this.listExe = new System.Windows.Forms.ListView();
            this.No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.set = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.rep = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.weight = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.speed = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.power = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.datetime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnPower = new System.Windows.Forms.Button();
            this.btnSpeed = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnSerch = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnEXEinfo = new System.Windows.Forms.Button();
            this.btnExeInfos = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnJoin
            // 
            this.btnJoin.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnJoin.ForeColor = System.Drawing.Color.White;
            this.btnJoin.Location = new System.Drawing.Point(1020, 6);
            this.btnJoin.Name = "btnJoin";
            this.btnJoin.Size = new System.Drawing.Size(97, 45);
            this.btnJoin.TabIndex = 1;
            this.btnJoin.Text = "회원 가입";
            this.btnJoin.UseVisualStyleBackColor = false;
            this.btnJoin.Click += new System.EventHandler(this.btnJoin_Click);
            // 
            // listID
            // 
            this.listID.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.listID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listID.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.name,
            this.ID});
            this.listID.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listID.FullRowSelect = true;
            this.listID.GridLines = true;
            this.listID.Location = new System.Drawing.Point(12, 71);
            this.listID.Name = "listID";
            this.listID.Size = new System.Drawing.Size(225, 327);
            this.listID.TabIndex = 2;
            this.listID.UseCompatibleStateImageBehavior = false;
            this.listID.View = System.Windows.Forms.View.Details;
            this.listID.SelectedIndexChanged += new System.EventHandler(this.listID_SelectedIndexChanged);
            // 
            // name
            // 
            this.name.Text = "이름";
            this.name.Width = 100;
            // 
            // ID
            // 
            this.ID.Text = "아이디";
            this.ID.Width = 100;
            // 
            // listDate
            // 
            this.listDate.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.listDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listDate.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.date});
            this.listDate.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listDate.FullRowSelect = true;
            this.listDate.GridLines = true;
            this.listDate.Location = new System.Drawing.Point(243, 71);
            this.listDate.Name = "listDate";
            this.listDate.Size = new System.Drawing.Size(225, 327);
            this.listDate.TabIndex = 2;
            this.listDate.UseCompatibleStateImageBehavior = false;
            this.listDate.View = System.Windows.Forms.View.Details;
            this.listDate.SelectedIndexChanged += new System.EventHandler(this.listDate_SelectedIndexChanged);
            // 
            // date
            // 
            this.date.Text = "운동일자";
            this.date.Width = 200;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(7, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "회원 목록";
            // 
            // lvName
            // 
            this.lvName.AutoSize = true;
            this.lvName.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lvName.Location = new System.Drawing.Point(252, 42);
            this.lvName.Name = "lvName";
            this.lvName.Size = new System.Drawing.Size(0, 25);
            this.lvName.TabIndex = 3;
            // 
            // btnAll
            // 
            this.btnAll.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnAll.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAll.ForeColor = System.Drawing.Color.White;
            this.btnAll.Location = new System.Drawing.Point(1138, 404);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(97, 45);
            this.btnAll.TabIndex = 1;
            this.btnAll.Text = "전체보기";
            this.btnAll.UseVisualStyleBackColor = false;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // listExe
            // 
            this.listExe.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.listExe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listExe.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.No,
            this.Mode,
            this.set,
            this.rep,
            this.weight,
            this.speed,
            this.power,
            this.datetime});
            this.listExe.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listExe.FullRowSelect = true;
            this.listExe.GridLines = true;
            this.listExe.Location = new System.Drawing.Point(474, 71);
            this.listExe.Name = "listExe";
            this.listExe.Size = new System.Drawing.Size(778, 327);
            this.listExe.TabIndex = 2;
            this.listExe.UseCompatibleStateImageBehavior = false;
            this.listExe.View = System.Windows.Forms.View.Details;
            this.listExe.SelectedIndexChanged += new System.EventHandler(this.listExe_SelectedIndexChanged);
            // 
            // No
            // 
            this.No.Text = "No";
            this.No.Width = 75;
            // 
            // Mode
            // 
            this.Mode.Text = "Mode";
            this.Mode.Width = 100;
            // 
            // set
            // 
            this.set.Text = "세트";
            // 
            // rep
            // 
            this.rep.Text = "횟수";
            // 
            // weight
            // 
            this.weight.Text = "무게";
            // 
            // speed
            // 
            this.speed.Text = "스피드";
            this.speed.Width = 100;
            // 
            // power
            // 
            this.power.Text = "파워";
            this.power.Width = 100;
            // 
            // datetime
            // 
            this.datetime.Text = "운동시간";
            this.datetime.Width = 200;
            // 
            // btnPower
            // 
            this.btnPower.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnPower.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnPower.ForeColor = System.Drawing.Color.White;
            this.btnPower.Location = new System.Drawing.Point(1035, 404);
            this.btnPower.Name = "btnPower";
            this.btnPower.Size = new System.Drawing.Size(97, 45);
            this.btnPower.TabIndex = 1;
            this.btnPower.Text = "파워";
            this.btnPower.UseVisualStyleBackColor = false;
            this.btnPower.Click += new System.EventHandler(this.btnPower_Click);
            // 
            // btnSpeed
            // 
            this.btnSpeed.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnSpeed.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSpeed.ForeColor = System.Drawing.Color.White;
            this.btnSpeed.Location = new System.Drawing.Point(932, 404);
            this.btnSpeed.Name = "btnSpeed";
            this.btnSpeed.Size = new System.Drawing.Size(97, 45);
            this.btnSpeed.TabIndex = 1;
            this.btnSpeed.Text = "스피드";
            this.btnSpeed.UseVisualStyleBackColor = false;
            this.btnSpeed.Click += new System.EventHandler(this.btnSpeed_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(903, 6);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(97, 45);
            this.btnLogin.TabIndex = 1;
            this.btnLogin.Text = "로그인";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(340, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "운동 정보";
            // 
            // chart
            // 
            this.chart.BackColor = System.Drawing.SystemColors.ButtonShadow;
            chartArea1.AxisX.LineColor = System.Drawing.Color.White;
            chartArea1.AxisX.LineWidth = 3;
            chartArea1.AxisX.MajorGrid.LineWidth = 0;
            chartArea1.AxisY.LineColor = System.Drawing.Color.White;
            chartArea1.AxisY.LineWidth = 3;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.White;
            chartArea1.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            chartArea1.BackColor = System.Drawing.Color.LightGray;
            chartArea1.Name = "ChartArea1";
            this.chart.ChartAreas.Add(chartArea1);
            legend1.HeaderSeparatorColor = System.Drawing.Color.White;
            legend1.Name = "Legend1";
            this.chart.Legends.Add(legend1);
            this.chart.Location = new System.Drawing.Point(12, 455);
            this.chart.Name = "chart";
            series1.BorderWidth = 3;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            series2.BorderWidth = 3;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Legend = "Legend1";
            series2.Name = "Series2";
            this.chart.Series.Add(series1);
            this.chart.Series.Add(series2);
            this.chart.Size = new System.Drawing.Size(1240, 295);
            this.chart.TabIndex = 25;
            this.chart.Text = "/";
            // 
            // btnSerch
            // 
            this.btnSerch.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnSerch.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSerch.ForeColor = System.Drawing.Color.White;
            this.btnSerch.Location = new System.Drawing.Point(12, 404);
            this.btnSerch.Name = "btnSerch";
            this.btnSerch.Size = new System.Drawing.Size(97, 45);
            this.btnSerch.TabIndex = 26;
            this.btnSerch.Text = "회원정보";
            this.btnSerch.UseVisualStyleBackColor = false;
            this.btnSerch.Click += new System.EventHandler(this.btnSerch_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnDelete.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(140, 404);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(97, 45);
            this.btnDelete.TabIndex = 27;
            this.btnDelete.Text = "삭제";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::MOM_manage.Properties.Resources.n_logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(1138, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(115, 45);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnEXEinfo
            // 
            this.btnEXEinfo.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnEXEinfo.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnEXEinfo.ForeColor = System.Drawing.Color.White;
            this.btnEXEinfo.Location = new System.Drawing.Point(474, 404);
            this.btnEXEinfo.Name = "btnEXEinfo";
            this.btnEXEinfo.Size = new System.Drawing.Size(133, 45);
            this.btnEXEinfo.TabIndex = 28;
            this.btnEXEinfo.Text = "운동 프로그램";
            this.btnEXEinfo.UseVisualStyleBackColor = false;
            this.btnEXEinfo.Click += new System.EventHandler(this.btnEXEinfo_Click);
            // 
            // btnExeInfos
            // 
            this.btnExeInfos.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnExeInfos.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExeInfos.ForeColor = System.Drawing.Color.White;
            this.btnExeInfos.Location = new System.Drawing.Point(681, 404);
            this.btnExeInfos.Name = "btnExeInfos";
            this.btnExeInfos.Size = new System.Drawing.Size(152, 45);
            this.btnExeInfos.TabIndex = 29;
            this.btnExeInfos.Text = "운동 데이터 상세";
            this.btnExeInfos.UseVisualStyleBackColor = false;
            this.btnExeInfos.Click += new System.EventHandler(this.btnExeInfos_Click);
            // 
            // MainPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1264, 762);
            this.Controls.Add(this.btnExeInfos);
            this.Controls.Add(this.btnEXEinfo);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSerch);
            this.Controls.Add(this.chart);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lvName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listExe);
            this.Controls.Add(this.listDate);
            this.Controls.Add(this.listID);
            this.Controls.Add(this.btnSpeed);
            this.Controls.Add(this.btnPower);
            this.Controls.Add(this.btnAll);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnJoin);
            this.Controls.Add(this.pictureBox1);
            this.Name = "MainPage";
            this.Text = "MainPage";
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnJoin;
        private System.Windows.Forms.ListView listID;
        private System.Windows.Forms.ColumnHeader name;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ListView listDate;
        private System.Windows.Forms.ColumnHeader date;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lvName;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.ColumnHeader set;
        private System.Windows.Forms.ColumnHeader rep;
        private System.Windows.Forms.ColumnHeader weight;
        private System.Windows.Forms.ColumnHeader speed;
        private System.Windows.Forms.ColumnHeader power;
        private System.Windows.Forms.ColumnHeader datetime;
        private System.Windows.Forms.Button btnPower;
        private System.Windows.Forms.Button btnSpeed;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.ColumnHeader Mode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Button btnSerch;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ColumnHeader No;
        private System.Windows.Forms.ListView listExe;
        private System.Windows.Forms.Button btnEXEinfo;
        private System.Windows.Forms.Button btnExeInfos;
    }
}