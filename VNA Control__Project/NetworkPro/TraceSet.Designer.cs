
namespace NetworkPro
{
    partial class TraceSet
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
            this.listView_Trace = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.textBox_MIN_1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_MAX_1 = new System.Windows.Forms.TextBox();
            this.textBox_MAX_2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_MIN_2 = new System.Windows.Forms.TextBox();
            this.textBox_MAX_3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_MIN_3 = new System.Windows.Forms.TextBox();
            this.textBox_MAX_4 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_MIN_4 = new System.Windows.Forms.TextBox();
            this.textBox_MAX_5 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_MIN_5 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.button_TraceSet = new System.Windows.Forms.Button();
            this.button_Delete = new System.Windows.Forms.Button();
            this.button_Correct = new System.Windows.Forms.Button();
            this.comboBox_MarkerCount = new System.Windows.Forms.ComboBox();
            this.button_Add = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.textBox_TrcName = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.button_Complete = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label_TraceCount = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listView_Trace
            // 
            this.listView_Trace.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listView_Trace.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listView_Trace.HideSelection = false;
            this.listView_Trace.Location = new System.Drawing.Point(12, 54);
            this.listView_Trace.Name = "listView_Trace";
            this.listView_Trace.Size = new System.Drawing.Size(362, 325);
            this.listView_Trace.TabIndex = 0;
            this.listView_Trace.UseCompatibleStateImageBehavior = false;
            this.listView_Trace.View = System.Windows.Forms.View.Details;
            this.listView_Trace.SelectedIndexChanged += new System.EventHandler(this.listView_Trace_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Trace Name";
            this.columnHeader1.Width = 160;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Marker Count";
            this.columnHeader2.Width = 160;
            // 
            // textBox_MIN_1
            // 
            this.textBox_MIN_1.Enabled = false;
            this.textBox_MIN_1.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MIN_1.Location = new System.Drawing.Point(146, 193);
            this.textBox_MIN_1.Name = "textBox_MIN_1";
            this.textBox_MIN_1.Size = new System.Drawing.Size(100, 30);
            this.textBox_MIN_1.TabIndex = 1;
            this.textBox_MIN_1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(21, 197);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Marker 1";
            // 
            // textBox_MAX_1
            // 
            this.textBox_MAX_1.Enabled = false;
            this.textBox_MAX_1.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MAX_1.Location = new System.Drawing.Point(278, 193);
            this.textBox_MAX_1.Name = "textBox_MAX_1";
            this.textBox_MAX_1.Size = new System.Drawing.Size(100, 30);
            this.textBox_MAX_1.TabIndex = 3;
            this.textBox_MAX_1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // textBox_MAX_2
            // 
            this.textBox_MAX_2.Enabled = false;
            this.textBox_MAX_2.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MAX_2.Location = new System.Drawing.Point(278, 229);
            this.textBox_MAX_2.Name = "textBox_MAX_2";
            this.textBox_MAX_2.Size = new System.Drawing.Size(100, 30);
            this.textBox_MAX_2.TabIndex = 6;
            this.textBox_MAX_2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(21, 233);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 23);
            this.label2.TabIndex = 5;
            this.label2.Text = "Marker 2";
            // 
            // textBox_MIN_2
            // 
            this.textBox_MIN_2.Enabled = false;
            this.textBox_MIN_2.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MIN_2.Location = new System.Drawing.Point(146, 229);
            this.textBox_MIN_2.Name = "textBox_MIN_2";
            this.textBox_MIN_2.Size = new System.Drawing.Size(100, 30);
            this.textBox_MIN_2.TabIndex = 4;
            this.textBox_MIN_2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // textBox_MAX_3
            // 
            this.textBox_MAX_3.Enabled = false;
            this.textBox_MAX_3.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MAX_3.Location = new System.Drawing.Point(278, 265);
            this.textBox_MAX_3.Name = "textBox_MAX_3";
            this.textBox_MAX_3.Size = new System.Drawing.Size(100, 30);
            this.textBox_MAX_3.TabIndex = 9;
            this.textBox_MAX_3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(21, 269);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 23);
            this.label3.TabIndex = 8;
            this.label3.Text = "Marker 3";
            // 
            // textBox_MIN_3
            // 
            this.textBox_MIN_3.Enabled = false;
            this.textBox_MIN_3.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MIN_3.Location = new System.Drawing.Point(146, 265);
            this.textBox_MIN_3.Name = "textBox_MIN_3";
            this.textBox_MIN_3.Size = new System.Drawing.Size(100, 30);
            this.textBox_MIN_3.TabIndex = 7;
            this.textBox_MIN_3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // textBox_MAX_4
            // 
            this.textBox_MAX_4.Enabled = false;
            this.textBox_MAX_4.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MAX_4.Location = new System.Drawing.Point(278, 301);
            this.textBox_MAX_4.Name = "textBox_MAX_4";
            this.textBox_MAX_4.Size = new System.Drawing.Size(100, 30);
            this.textBox_MAX_4.TabIndex = 12;
            this.textBox_MAX_4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(21, 305);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 23);
            this.label4.TabIndex = 11;
            this.label4.Text = "Marker 4";
            // 
            // textBox_MIN_4
            // 
            this.textBox_MIN_4.Enabled = false;
            this.textBox_MIN_4.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MIN_4.Location = new System.Drawing.Point(146, 301);
            this.textBox_MIN_4.Name = "textBox_MIN_4";
            this.textBox_MIN_4.Size = new System.Drawing.Size(100, 30);
            this.textBox_MIN_4.TabIndex = 10;
            this.textBox_MIN_4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // textBox_MAX_5
            // 
            this.textBox_MAX_5.Enabled = false;
            this.textBox_MAX_5.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MAX_5.Location = new System.Drawing.Point(278, 337);
            this.textBox_MAX_5.Name = "textBox_MAX_5";
            this.textBox_MAX_5.Size = new System.Drawing.Size(100, 30);
            this.textBox_MAX_5.TabIndex = 15;
            this.textBox_MAX_5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(21, 341);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 23);
            this.label5.TabIndex = 14;
            this.label5.Text = "Marker 5";
            // 
            // textBox_MIN_5
            // 
            this.textBox_MIN_5.Enabled = false;
            this.textBox_MIN_5.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_MIN_5.Location = new System.Drawing.Point(146, 337);
            this.textBox_MIN_5.Name = "textBox_MIN_5";
            this.textBox_MIN_5.Size = new System.Drawing.Size(100, 30);
            this.textBox_MIN_5.TabIndex = 13;
            this.textBox_MIN_5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(150, 167);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 23);
            this.label6.TabIndex = 16;
            this.label6.Text = "Spec Min";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(285, 167);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 23);
            this.label7.TabIndex = 17;
            this.label7.Text = "Spec Max";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Controls.Add(this.button_TraceSet);
            this.groupBox1.Controls.Add(this.button_Delete);
            this.groupBox1.Controls.Add(this.button_Correct);
            this.groupBox1.Controls.Add(this.comboBox_MarkerCount);
            this.groupBox1.Controls.Add(this.button_Add);
            this.groupBox1.Controls.Add(this.textBox_MIN_1);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.textBox_TrcName);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.textBox_MAX_1);
            this.groupBox1.Controls.Add(this.textBox_MAX_5);
            this.groupBox1.Controls.Add(this.textBox_MIN_2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBox_MIN_5);
            this.groupBox1.Controls.Add(this.textBox_MAX_2);
            this.groupBox1.Controls.Add(this.textBox_MAX_4);
            this.groupBox1.Controls.Add(this.textBox_MIN_3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBox_MIN_4);
            this.groupBox1.Controls.Add(this.textBox_MAX_3);
            this.groupBox1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(380, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(408, 459);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Marker Setting";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(243, 42);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(135, 32);
            this.radioButton2.TabIndex = 33;
            this.radioButton2.Text = "Add Mode";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(22, 42);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(165, 32);
            this.radioButton1.TabIndex = 32;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Correct Mode";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // button_TraceSet
            // 
            this.button_TraceSet.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button_TraceSet.Location = new System.Drawing.Point(278, 123);
            this.button_TraceSet.Name = "button_TraceSet";
            this.button_TraceSet.Size = new System.Drawing.Size(100, 39);
            this.button_TraceSet.TabIndex = 31;
            this.button_TraceSet.Text = "Set";
            this.button_TraceSet.UseVisualStyleBackColor = true;
            this.button_TraceSet.Click += new System.EventHandler(this.button_TraceSet_Click);
            // 
            // button_Delete
            // 
            this.button_Delete.Font = new System.Drawing.Font("맑은 고딕", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button_Delete.Location = new System.Drawing.Point(281, 388);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(121, 59);
            this.button_Delete.TabIndex = 30;
            this.button_Delete.Text = "Delete";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // button_Correct
            // 
            this.button_Correct.Font = new System.Drawing.Font("맑은 고딕", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button_Correct.Location = new System.Drawing.Point(143, 388);
            this.button_Correct.Name = "button_Correct";
            this.button_Correct.Size = new System.Drawing.Size(121, 59);
            this.button_Correct.TabIndex = 29;
            this.button_Correct.Text = "Correct";
            this.button_Correct.UseVisualStyleBackColor = true;
            this.button_Correct.Click += new System.EventHandler(this.button_Correct_Click);
            // 
            // comboBox_MarkerCount
            // 
            this.comboBox_MarkerCount.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.comboBox_MarkerCount.FormattingEnabled = true;
            this.comboBox_MarkerCount.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.comboBox_MarkerCount.Location = new System.Drawing.Point(146, 125);
            this.comboBox_MarkerCount.Name = "comboBox_MarkerCount";
            this.comboBox_MarkerCount.Size = new System.Drawing.Size(100, 31);
            this.comboBox_MarkerCount.TabIndex = 28;
            this.comboBox_MarkerCount.Text = "1";
            // 
            // button_Add
            // 
            this.button_Add.Font = new System.Drawing.Font("맑은 고딕", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button_Add.Location = new System.Drawing.Point(7, 388);
            this.button_Add.Name = "button_Add";
            this.button_Add.Size = new System.Drawing.Size(118, 59);
            this.button_Add.TabIndex = 27;
            this.button_Add.Text = "Add";
            this.button_Add.UseVisualStyleBackColor = true;
            this.button_Add.Click += new System.EventHandler(this.button_Add_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.Location = new System.Drawing.Point(18, 125);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(122, 23);
            this.label13.TabIndex = 21;
            this.label13.Text = "Marker Count";
            // 
            // textBox_TrcName
            // 
            this.textBox_TrcName.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_TrcName.Location = new System.Drawing.Point(146, 89);
            this.textBox_TrcName.Name = "textBox_TrcName";
            this.textBox_TrcName.Size = new System.Drawing.Size(232, 30);
            this.textBox_TrcName.TabIndex = 18;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.Location = new System.Drawing.Point(18, 89);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(107, 23);
            this.label12.TabIndex = 19;
            this.label12.Text = "Trace Name";
            // 
            // button_Complete
            // 
            this.button_Complete.Font = new System.Drawing.Font("맑은 고딕", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button_Complete.Location = new System.Drawing.Point(12, 400);
            this.button_Complete.Name = "button_Complete";
            this.button_Complete.Size = new System.Drawing.Size(234, 59);
            this.button_Complete.TabIndex = 29;
            this.button_Complete.Text = "Setting Complete";
            this.button_Complete.UseVisualStyleBackColor = true;
            this.button_Complete.Click += new System.EventHandler(this.button_Complete_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(12, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(147, 28);
            this.label8.TabIndex = 31;
            this.label8.Text = "Trace Count : ";
            // 
            // label_TraceCount
            // 
            this.label_TraceCount.AutoSize = true;
            this.label_TraceCount.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_TraceCount.Location = new System.Drawing.Point(165, 23);
            this.label_TraceCount.Name = "label_TraceCount";
            this.label_TraceCount.Size = new System.Drawing.Size(36, 28);
            this.label_TraceCount.TabIndex = 32;
            this.label_TraceCount.Text = "10";
            // 
            // TraceSet
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(802, 483);
            this.Controls.Add(this.label_TraceCount);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button_Complete);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.listView_Trace);
            this.Name = "TraceSet";
            this.Text = "TraceSet";
            this.Load += new System.EventHandler(this.TraceSet_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView_Trace;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.TextBox textBox_MIN_1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_MAX_1;
        private System.Windows.Forms.TextBox textBox_MAX_2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_MIN_2;
        private System.Windows.Forms.TextBox textBox_MAX_3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_MIN_3;
        private System.Windows.Forms.TextBox textBox_MAX_4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_MIN_4;
        private System.Windows.Forms.TextBox textBox_MAX_5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_MIN_5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox_TrcName;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox comboBox_MarkerCount;
        private System.Windows.Forms.Button button_Add;
        private System.Windows.Forms.Button button_Complete;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.Button button_Correct;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label_TraceCount;
        private System.Windows.Forms.Button button_TraceSet;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
    }
}