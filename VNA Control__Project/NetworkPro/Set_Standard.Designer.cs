
namespace NetworkPro
{
    partial class Set_Standard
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
            this.button_SetLicens = new System.Windows.Forms.Button();
            this.textBox_Days = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label_StartDay = new System.Windows.Forms.Label();
            this.label_EndDay = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_Set_Standard = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox_Margin = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // button_SetLicens
            // 
            this.button_SetLicens.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button_SetLicens.Location = new System.Drawing.Point(590, 30);
            this.button_SetLicens.Name = "button_SetLicens";
            this.button_SetLicens.Size = new System.Drawing.Size(226, 46);
            this.button_SetLicens.TabIndex = 24;
            this.button_SetLicens.Text = "Set Licence";
            this.button_SetLicens.UseVisualStyleBackColor = true;
            this.button_SetLicens.Click += new System.EventHandler(this.button_SetLicens_Click);
            // 
            // textBox_Days
            // 
            this.textBox_Days.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_Days.Location = new System.Drawing.Point(179, 40);
            this.textBox_Days.Name = "textBox_Days";
            this.textBox_Days.Size = new System.Drawing.Size(112, 30);
            this.textBox_Days.TabIndex = 25;
            this.textBox_Days.Text = "100";
            this.textBox_Days.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(18, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 28);
            this.label1.TabIndex = 26;
            this.label1.Text = "License Period ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(297, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 28);
            this.label2.TabIndex = 27;
            this.label2.Text = "Day";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(18, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 28);
            this.label3.TabIndex = 28;
            this.label3.Text = "Start Date : ";
            // 
            // label_StartDay
            // 
            this.label_StartDay.AutoSize = true;
            this.label_StartDay.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_StartDay.Location = new System.Drawing.Point(143, 100);
            this.label_StartDay.Name = "label_StartDay";
            this.label_StartDay.Size = new System.Drawing.Size(28, 28);
            this.label_StartDay.TabIndex = 29;
            this.label_StartDay.Text = "--";
            // 
            // label_EndDay
            // 
            this.label_EndDay.AutoSize = true;
            this.label_EndDay.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_EndDay.Location = new System.Drawing.Point(516, 100);
            this.label_EndDay.Name = "label_EndDay";
            this.label_EndDay.Size = new System.Drawing.Size(28, 28);
            this.label_EndDay.TabIndex = 31;
            this.label_EndDay.Text = "--";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(391, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 28);
            this.label6.TabIndex = 30;
            this.label6.Text = "End Date : ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button_SetLicens);
            this.groupBox1.Controls.Add(this.textBox_Days);
            this.groupBox1.Controls.Add(this.label_EndDay);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label_StartDay);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(834, 152);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "License Setting";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textBox_Margin);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.button_Set_Standard);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox2.Location = new System.Drawing.Point(12, 198);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(834, 117);
            this.groupBox2.TabIndex = 33;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Standard Data Setting";
            // 
            // button_Set_Standard
            // 
            this.button_Set_Standard.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button_Set_Standard.Location = new System.Drawing.Point(590, 50);
            this.button_Set_Standard.Name = "button_Set_Standard";
            this.button_Set_Standard.Size = new System.Drawing.Size(226, 46);
            this.button_Set_Standard.TabIndex = 32;
            this.button_Set_Standard.Text = "Standard Set";
            this.button_Set_Standard.UseVisualStyleBackColor = true;
            this.button_Set_Standard.Click += new System.EventHandler(this.button_Set_Standard_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(517, 62);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 28);
            this.label7.TabIndex = 33;
            this.label7.Text = "None";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(364, 62);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(155, 28);
            this.label8.TabIndex = 32;
            this.label8.Text = "Standard Set : ";
            // 
            // textBox_Margin
            // 
            this.textBox_Margin.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_Margin.Location = new System.Drawing.Point(179, 60);
            this.textBox_Margin.Name = "textBox_Margin";
            this.textBox_Margin.Size = new System.Drawing.Size(112, 30);
            this.textBox_Margin.TabIndex = 32;
            this.textBox_Margin.Text = "10";
            this.textBox_Margin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtXinsert_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(18, 59);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(138, 28);
            this.label9.TabIndex = 33;
            this.label9.Text = "Line Range ±";
            // 
            // Set_Standard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(858, 324);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Set_Standard";
            this.Text = "Set_Standard";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button_SetLicens;
        private System.Windows.Forms.TextBox textBox_Days;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label_StartDay;
        private System.Windows.Forms.Label label_EndDay;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button_Set_Standard;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox_Margin;
        private System.Windows.Forms.Label label9;
    }
}