namespace Farming
{
    partial class SensorSet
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
            this.label_SET = new System.Windows.Forms.Label();
            this.label_setting = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label_MAX = new System.Windows.Forms.Label();
            this.label_MIN = new System.Windows.Forms.Label();
            this.label_UP = new System.Windows.Forms.Label();
            this.label_DOWN = new System.Windows.Forms.Label();
            this.label_Control = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_SET
            // 
            this.label_SET.BackColor = System.Drawing.Color.Transparent;
            this.label_SET.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_SET.ForeColor = System.Drawing.Color.White;
            this.label_SET.Location = new System.Drawing.Point(22, 26);
            this.label_SET.Name = "label_SET";
            this.label_SET.Size = new System.Drawing.Size(189, 81);
            this.label_SET.TabIndex = 0;
            this.label_SET.Text = "실내온도";
            this.label_SET.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_setting
            // 
            this.label_setting.BackColor = System.Drawing.Color.Transparent;
            this.label_setting.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_setting.ForeColor = System.Drawing.Color.White;
            this.label_setting.Location = new System.Drawing.Point(230, 26);
            this.label_setting.Name = "label_setting";
            this.label_setting.Size = new System.Drawing.Size(189, 81);
            this.label_setting.TabIndex = 0;
            this.label_setting.Text = "설정";
            this.label_setting.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_setting.Click += new System.EventHandler(this.label_setting_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(21, 132);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 82);
            this.label3.TabIndex = 0;
            this.label3.Text = "최소값";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(21, 216);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 82);
            this.label4.TabIndex = 0;
            this.label4.Text = "최대값";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_MAX
            // 
            this.label_MAX.BackColor = System.Drawing.Color.Transparent;
            this.label_MAX.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_MAX.ForeColor = System.Drawing.Color.White;
            this.label_MAX.Location = new System.Drawing.Point(153, 216);
            this.label_MAX.Name = "label_MAX";
            this.label_MAX.Size = new System.Drawing.Size(178, 82);
            this.label_MAX.TabIndex = 0;
            this.label_MAX.Text = "20.0";
            this.label_MAX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_MAX.Click += new System.EventHandler(this.label_MAX_Click);
            // 
            // label_MIN
            // 
            this.label_MIN.BackColor = System.Drawing.Color.Transparent;
            this.label_MIN.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_MIN.ForeColor = System.Drawing.Color.White;
            this.label_MIN.Location = new System.Drawing.Point(153, 132);
            this.label_MIN.Name = "label_MIN";
            this.label_MIN.Size = new System.Drawing.Size(178, 82);
            this.label_MIN.TabIndex = 0;
            this.label_MIN.Text = "22.0";
            this.label_MIN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_MIN.Click += new System.EventHandler(this.label_MIN_Click);
            // 
            // label_UP
            // 
            this.label_UP.AutoSize = true;
            this.label_UP.BackColor = System.Drawing.Color.Transparent;
            this.label_UP.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_UP.ForeColor = System.Drawing.Color.White;
            this.label_UP.Location = new System.Drawing.Point(355, 129);
            this.label_UP.Name = "label_UP";
            this.label_UP.Size = new System.Drawing.Size(76, 65);
            this.label_UP.TabIndex = 0;
            this.label_UP.Text = "▲";
            this.label_UP.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_UP.Click += new System.EventHandler(this.label_UP_Click);
            this.label_UP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.label_UP_MouseDown);
            // 
            // label_DOWN
            // 
            this.label_DOWN.AutoSize = true;
            this.label_DOWN.BackColor = System.Drawing.Color.Transparent;
            this.label_DOWN.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_DOWN.ForeColor = System.Drawing.Color.White;
            this.label_DOWN.Location = new System.Drawing.Point(355, 226);
            this.label_DOWN.Name = "label_DOWN";
            this.label_DOWN.Size = new System.Drawing.Size(76, 65);
            this.label_DOWN.TabIndex = 0;
            this.label_DOWN.Text = "▼";
            this.label_DOWN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_DOWN.Click += new System.EventHandler(this.label_DOWN_Click);
            this.label_DOWN.MouseDown += new System.Windows.Forms.MouseEventHandler(this.label_DOWN_MouseDown);
            // 
            // label_Control
            // 
            this.label_Control.BackColor = System.Drawing.Color.Transparent;
            this.label_Control.Font = new System.Drawing.Font("맑은 고딕", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Control.ForeColor = System.Drawing.Color.White;
            this.label_Control.Location = new System.Drawing.Point(23, 132);
            this.label_Control.Name = "label_Control";
            this.label_Control.Size = new System.Drawing.Size(308, 166);
            this.label_Control.TabIndex = 1;
            this.label_Control.Text = "ON";
            this.label_Control.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_Control.Visible = false;
            // 
            // SensorSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = global::Farming.Properties.Resources.Sensor_bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(444, 332);
            this.Controls.Add(this.label_Control);
            this.Controls.Add(this.label_DOWN);
            this.Controls.Add(this.label_UP);
            this.Controls.Add(this.label_MIN);
            this.Controls.Add(this.label_MAX);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label_setting);
            this.Controls.Add(this.label_SET);
            this.Name = "SensorSet";
            this.Text = "SensorSet";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_SET;
        private System.Windows.Forms.Label label_setting;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label_MAX;
        private System.Windows.Forms.Label label_MIN;
        private System.Windows.Forms.Label label_UP;
        private System.Windows.Forms.Label label_DOWN;
        private System.Windows.Forms.Label label_Control;
    }
}