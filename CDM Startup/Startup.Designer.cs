namespace CDM_Startup
{
    partial class Startup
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
            this.components = new System.ComponentModel.Container();
            this.status = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.status_2 = new System.Windows.Forms.Label();
            this.status_3 = new System.Windows.Forms.Label();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.exception = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // status
            // 
            this.status.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.status.AutoSize = true;
            this.status.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.status.Location = new System.Drawing.Point(446, 396);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(156, 25);
            this.status.TabIndex = 0;
            this.status.Text = "eCat is starting...";
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.status.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // status_2
            // 
            this.status_2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.status_2.AutoSize = true;
            this.status_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.status_2.Location = new System.Drawing.Point(446, 442);
            this.status_2.Name = "status_2";
            this.status_2.Size = new System.Drawing.Size(256, 25);
            this.status_2.TabIndex = 1;
            this.status_2.Text = "CDM SERVICE is Starting...";
            this.status_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.status_2.Visible = false;
            // 
            // status_3
            // 
            this.status_3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.status_3.AutoSize = true;
            this.status_3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.status_3.Location = new System.Drawing.Point(446, 494);
            this.status_3.Name = "status_3";
            this.status_3.Size = new System.Drawing.Size(256, 25);
            this.status_3.TabIndex = 2;
            this.status_3.Text = "CDM SERVICE is Starting...";
            this.status_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.status_3.Visible = false;
            // 
            // timer2
            // 
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // timer3
            // 
            this.timer3.Interval = 1000;
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "v.2";
            // 
            // exception
            // 
            this.exception.AutoSize = true;
            this.exception.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exception.Location = new System.Drawing.Point(41, 9);
            this.exception.Name = "exception";
            this.exception.Size = new System.Drawing.Size(98, 25);
            this.exception.TabIndex = 4;
            this.exception.Text = "Exception";
            this.exception.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.exception.Visible = false;
            // 
            // Startup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(1045, 594);
            this.Controls.Add(this.exception);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.status_3);
            this.Controls.Add(this.status_2);
            this.Controls.Add(this.status);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Startup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Startup";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.Startup_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label status;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label status_2;
        private System.Windows.Forms.Label status_3;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label exception;
    }
}

