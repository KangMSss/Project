namespace MOM_manage
{
    partial class ExeDataInfos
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
            this.listExe = new System.Windows.Forms.ListView();
            this.No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.set = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.rep = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.weight = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.speed = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.power = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.datetime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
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
            this.listExe.Location = new System.Drawing.Point(170, 12);
            this.listExe.Name = "listExe";
            this.listExe.Size = new System.Drawing.Size(1082, 327);
            this.listExe.TabIndex = 3;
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
            // ExeDataInfos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 762);
            this.Controls.Add(this.listExe);
            this.Name = "ExeDataInfos";
            this.Text = "ExeDataInfos";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listExe;
        private System.Windows.Forms.ColumnHeader No;
        private System.Windows.Forms.ColumnHeader Mode;
        private System.Windows.Forms.ColumnHeader set;
        private System.Windows.Forms.ColumnHeader rep;
        private System.Windows.Forms.ColumnHeader weight;
        private System.Windows.Forms.ColumnHeader speed;
        private System.Windows.Forms.ColumnHeader power;
        private System.Windows.Forms.ColumnHeader datetime;
    }
}