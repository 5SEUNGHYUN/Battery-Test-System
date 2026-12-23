
namespace Monitor.form
{
    partial class frmVersionLog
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
            this.rtbVersionLog = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // rtbVersionLog
            // 
            this.rtbVersionLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbVersionLog.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbVersionLog.Location = new System.Drawing.Point(0, 0);
            this.rtbVersionLog.Name = "rtbVersionLog";
            this.rtbVersionLog.ReadOnly = true;
            this.rtbVersionLog.Size = new System.Drawing.Size(784, 761);
            this.rtbVersionLog.TabIndex = 1;
            this.rtbVersionLog.Text = "";
            // 
            // frmVersionLog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 761);
            this.Controls.Add(this.rtbVersionLog);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmVersionLog";
            this.ShowIcon = false;
            this.Text = "VersionLog";
            this.Load += new System.EventHandler(this.frmVersionLog_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbVersionLog;
    }
}