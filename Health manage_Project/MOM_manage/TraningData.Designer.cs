namespace MOM_manage
{
    partial class TraningData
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.selectExe = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.exePic = new System.Windows.Forms.PictureBox();
            this.listExe = new System.Windows.Forms.ListView();
            this.No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.set = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.rep = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.weight = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.speed = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.power = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.datetime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.exePic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();
            // 
            // selectExe
            // 
            this.selectExe.AutoSize = true;
            this.selectExe.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.selectExe.Location = new System.Drawing.Point(975, 31);
            this.selectExe.Name = "selectExe";
            this.selectExe.Size = new System.Drawing.Size(82, 25);
            this.selectExe.TabIndex = 10;
            this.selectExe.Text = "Core fly";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel1.Controls.Add(this.exePic);
            this.panel1.Location = new System.Drawing.Point(977, 59);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(275, 378);
            this.panel1.TabIndex = 9;
            // 
            // exePic
            // 
            this.exePic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.exePic.Image = global::MOM_manage.Properties.Resources.exe_motion_01_1;
            this.exePic.Location = new System.Drawing.Point(3, 3);
            this.exePic.Name = "exePic";
            this.exePic.Size = new System.Drawing.Size(270, 372);
            this.exePic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.exePic.TabIndex = 0;
            this.exePic.TabStop = false;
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
            this.listExe.Location = new System.Drawing.Point(12, 59);
            this.listExe.Name = "listExe";
            this.listExe.Size = new System.Drawing.Size(950, 375);
            this.listExe.TabIndex = 11;
            this.listExe.UseCompatibleStateImageBehavior = false;
            this.listExe.View = System.Windows.Forms.View.Details;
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
            // chart
            // 
            this.chart.BackColor = System.Drawing.SystemColors.ButtonShadow;
            chartArea2.AxisX.LineColor = System.Drawing.Color.White;
            chartArea2.AxisX.LineWidth = 3;
            chartArea2.AxisX.MajorGrid.LineWidth = 0;
            chartArea2.AxisY.LineColor = System.Drawing.Color.White;
            chartArea2.AxisY.LineWidth = 3;
            chartArea2.AxisY.MajorGrid.LineColor = System.Drawing.Color.White;
            chartArea2.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            chartArea2.BackColor = System.Drawing.Color.LightGray;
            chartArea2.Name = "ChartArea1";
            this.chart.ChartAreas.Add(chartArea2);
            legend2.HeaderSeparatorColor = System.Drawing.Color.White;
            legend2.Name = "Legend1";
            this.chart.Legends.Add(legend2);
            this.chart.Location = new System.Drawing.Point(12, 455);
            this.chart.Name = "chart";
            series3.BorderWidth = 3;
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            series4.BorderWidth = 3;
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series4.Legend = "Legend1";
            series4.Name = "Series2";
            this.chart.Series.Add(series3);
            this.chart.Series.Add(series4);
            this.chart.Size = new System.Drawing.Size(1240, 295);
            this.chart.TabIndex = 26;
            this.chart.Text = "/";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(12, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 25);
            this.label1.TabIndex = 27;
            this.label1.Text = "Core fly";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dateTimePicker1.Location = new System.Drawing.Point(141, 20);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(223, 27);
            this.dateTimePicker1.TabIndex = 28;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dateTimePicker2.Location = new System.Drawing.Point(449, 20);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(223, 27);
            this.dateTimePicker2.TabIndex = 28;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnAdd.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(865, 18);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(97, 33);
            this.btnAdd.TabIndex = 29;
            this.btnAdd.Text = "검색";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // TraningData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 762);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chart);
            this.Controls.Add(this.listExe);
            this.Controls.Add(this.selectExe);
            this.Controls.Add(this.panel1);
            this.Name = "TraningData";
            this.Text = "TraningData";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.exePic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label selectExe;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox exePic;
        private System.Windows.Forms.ListView listExe;
        private System.Windows.Forms.ColumnHeader No;
        private System.Windows.Forms.ColumnHeader Mode;
        private System.Windows.Forms.ColumnHeader set;
        private System.Windows.Forms.ColumnHeader rep;
        private System.Windows.Forms.ColumnHeader weight;
        private System.Windows.Forms.ColumnHeader speed;
        private System.Windows.Forms.ColumnHeader power;
        private System.Windows.Forms.ColumnHeader datetime;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Button btnAdd;
    }
}