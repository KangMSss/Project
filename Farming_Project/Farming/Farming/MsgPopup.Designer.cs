namespace Farming
{
    partial class MsgPopup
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
            this.label = new System.Windows.Forms.Label();
            this.LV1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label
            // 
            this.label.BackColor = System.Drawing.Color.White;
            this.label.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label.ForeColor = System.Drawing.Color.Black;
            this.label.Location = new System.Drawing.Point(14, 17);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(469, 186);
            this.label.TabIndex = 24;
            this.label.Text = "날짜 선택이 잘못 되었습니다.";
            this.label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LV1
            // 
            this.LV1.BackColor = System.Drawing.Color.White;
            this.LV1.Font = new System.Drawing.Font("맑은 고딕", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LV1.ForeColor = System.Drawing.Color.DimGray;
            this.LV1.Image = global::Farming.Properties.Resources.신규등록_센서노드선택창_상단선택1;
            this.LV1.Location = new System.Drawing.Point(99, 225);
            this.LV1.Name = "LV1";
            this.LV1.Size = new System.Drawing.Size(302, 101);
            this.LV1.TabIndex = 26;
            this.LV1.Text = "확    인";
            this.LV1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LV1.Click += new System.EventHandler(this.LV1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Location = new System.Drawing.Point(4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(489, 336);
            this.pictureBox1.TabIndex = 27;
            this.pictureBox1.TabStop = false;
            // 
            // MsgPopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.ClientSize = new System.Drawing.Size(497, 347);
            this.Controls.Add(this.LV1);
            this.Controls.Add(this.label);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MsgPopup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MsgPopup";
            this.Load += new System.EventHandler(this.MsgPopup_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label LV1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}