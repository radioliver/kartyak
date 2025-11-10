namespace kartyak
{
    partial class Form1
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
            this.f_hat_pic = new System.Windows.Forms.PictureBox();
            this.francia_pic = new System.Windows.Forms.PictureBox();
            this.magyar_pic = new System.Windows.Forms.PictureBox();
            this.m_hat_pic = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.f_hat_pic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.francia_pic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.magyar_pic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.m_hat_pic)).BeginInit();
            this.SuspendLayout();
            // 
            // f_hat_pic
            // 
            this.f_hat_pic.Location = new System.Drawing.Point(12, 101);
            this.f_hat_pic.Name = "f_hat_pic";
            this.f_hat_pic.Size = new System.Drawing.Size(163, 238);
            this.f_hat_pic.TabIndex = 0;
            this.f_hat_pic.TabStop = false;
            // 
            // francia_pic
            // 
            this.francia_pic.Location = new System.Drawing.Point(191, 101);
            this.francia_pic.Name = "francia_pic";
            this.francia_pic.Size = new System.Drawing.Size(163, 238);
            this.francia_pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.francia_pic.TabIndex = 0;
            this.francia_pic.TabStop = false;
            // 
            // magyar_pic
            // 
            this.magyar_pic.Location = new System.Drawing.Point(446, 101);
            this.magyar_pic.Name = "magyar_pic";
            this.magyar_pic.Size = new System.Drawing.Size(163, 238);
            this.magyar_pic.TabIndex = 0;
            this.magyar_pic.TabStop = false;
            // 
            // m_hat_pic
            // 
            this.m_hat_pic.Location = new System.Drawing.Point(625, 101);
            this.m_hat_pic.Name = "m_hat_pic";
            this.m_hat_pic.Size = new System.Drawing.Size(163, 238);
            this.m_hat_pic.TabIndex = 0;
            this.m_hat_pic.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Salmon;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.m_hat_pic);
            this.Controls.Add(this.magyar_pic);
            this.Controls.Add(this.francia_pic);
            this.Controls.Add(this.f_hat_pic);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.f_hat_pic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.francia_pic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.magyar_pic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.m_hat_pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox f_hat_pic;
        private System.Windows.Forms.PictureBox francia_pic;
        private System.Windows.Forms.PictureBox magyar_pic;
        private System.Windows.Forms.PictureBox m_hat_pic;
    }
}

