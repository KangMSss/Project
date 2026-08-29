namespace MOM_manage
{
    partial class EXEInfoPage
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
            this.exeList = new System.Windows.Forms.ListView();
            this.NO = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NAME = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MODE = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.selectExe = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.exePic = new System.Windows.Forms.PictureBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.selList = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.exePic)).BeginInit();
            this.SuspendLayout();
            // 
            // exeList
            // 
            this.exeList.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.exeList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.exeList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.NO,
            this.NAME,
            this.MODE});
            this.exeList.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.exeList.FullRowSelect = true;
            this.exeList.GridLines = true;
            this.exeList.Location = new System.Drawing.Point(17, 45);
            this.exeList.Name = "exeList";
            this.exeList.Size = new System.Drawing.Size(617, 219);
            this.exeList.TabIndex = 4;
            this.exeList.UseCompatibleStateImageBehavior = false;
            this.exeList.View = System.Windows.Forms.View.Details;
            this.exeList.SelectedIndexChanged += new System.EventHandler(this.exeList_SelectedIndexChanged);
            // 
            // NO
            // 
            this.NO.Text = "번호";
            this.NO.Width = 50;
            // 
            // NAME
            // 
            this.NAME.Text = "이름";
            this.NAME.Width = 268;
            // 
            // MODE
            // 
            this.MODE.Text = "모드";
            this.MODE.Width = 276;
            // 
            // selectExe
            // 
            this.selectExe.AutoSize = true;
            this.selectExe.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.selectExe.Location = new System.Drawing.Point(750, 14);
            this.selectExe.Name = "selectExe";
            this.selectExe.Size = new System.Drawing.Size(82, 25);
            this.selectExe.TabIndex = 10;
            this.selectExe.Text = "Core fly";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(12, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 25);
            this.label1.TabIndex = 11;
            this.label1.Text = "운동 자세 정보";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel1.Controls.Add(this.exePic);
            this.panel1.Location = new System.Drawing.Point(752, 42);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(393, 548);
            this.panel1.TabIndex = 9;
            // 
            // exePic
            // 
            this.exePic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.exePic.Image = global::MOM_manage.Properties.Resources.exe_motion_01_1;
            this.exePic.Location = new System.Drawing.Point(3, 3);
            this.exePic.Name = "exePic";
            this.exePic.Size = new System.Drawing.Size(387, 542);
            this.exePic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.exePic.TabIndex = 0;
            this.exePic.TabStop = false;
            this.exePic.Click += new System.EventHandler(this.exePic_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnAdd.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(640, 46);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(97, 45);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "추가";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnDelete.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(640, 219);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(97, 45);
            this.btnDelete.TabIndex = 13;
            this.btnDelete.Text = "삭제";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnReset.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(640, 133);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(97, 45);
            this.btnReset.TabIndex = 15;
            this.btnReset.Text = "수정";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // selList
            // 
            this.selList.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.selList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.selList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.selList.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.selList.FullRowSelect = true;
            this.selList.GridLines = true;
            this.selList.Location = new System.Drawing.Point(17, 320);
            this.selList.Name = "selList";
            this.selList.Size = new System.Drawing.Size(720, 267);
            this.selList.TabIndex = 4;
            this.selList.UseCompatibleStateImageBehavior = false;
            this.selList.View = System.Windows.Forms.View.Details;
            this.selList.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "번호";
            this.columnHeader1.Width = 50;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "이름";
            this.columnHeader2.Width = 251;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "운동 부위";
            this.columnHeader3.Width = 104;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "주동근";
            this.columnHeader4.Width = 290;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(12, 291);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(204, 25);
            this.label2.TabIndex = 11;
            this.label2.Text = "등록된 운동 자세 정보";
            // 
            // EXEInfoPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1158, 602);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.selectExe);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.selList);
            this.Controls.Add(this.exeList);
            this.Name = "EXEInfoPage";
            this.Text = "EXEInfoPage";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.exePic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView exeList;
        private System.Windows.Forms.ColumnHeader NO;
        private System.Windows.Forms.ColumnHeader NAME;
        private System.Windows.Forms.ColumnHeader MODE;
        private System.Windows.Forms.Label selectExe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox exePic;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ListView selList;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.Label label2;
    }
}