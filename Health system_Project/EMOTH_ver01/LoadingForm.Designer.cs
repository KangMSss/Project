namespace EMOTH_ver01
{
    partial class LoadingForm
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
            this.Pic_Loading = new System.Windows.Forms.PictureBox();
            this.lv_Txt1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Loading)).BeginInit();
            this.SuspendLayout();
            // 
            // Pic_Loading
            // 
            this.Pic_Loading.BackgroundImage = global::EMOTH_ver01.Properties.Resources.loading_gif;
            this.Pic_Loading.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Pic_Loading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Pic_Loading.Location = new System.Drawing.Point(0, 0);
            this.Pic_Loading.Name = "Pic_Loading";
            this.Pic_Loading.Size = new System.Drawing.Size(400, 400);
            this.Pic_Loading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pic_Loading.TabIndex = 0;
            this.Pic_Loading.TabStop = false;
            // 
            // lv_Txt1
            // 
            this.lv_Txt1.AutoSize = true;
            this.lv_Txt1.BackColor = System.Drawing.Color.White;
            this.lv_Txt1.Location = new System.Drawing.Point(190, 9);
            this.lv_Txt1.Name = "lv_Txt1";
            this.lv_Txt1.Size = new System.Drawing.Size(38, 12);
            this.lv_Txt1.TabIndex = 1;
            this.lv_Txt1.Text = "label1";
            // 
            // LoadingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.lv_Txt1);
            this.Controls.Add(this.Pic_Loading);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoadingForm";
            this.Text = "LoadingForm";
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Loading)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Pic_Loading;
        private System.Windows.Forms.Label lv_Txt1;
    }
}