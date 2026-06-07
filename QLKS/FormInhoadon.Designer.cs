namespace QLKS
{
    partial class FormInhoadon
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
            this.crystalReportViewerhoadontt = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crystalReportViewerhoadontt
            // 
            this.crystalReportViewerhoadontt.ActiveViewIndex = -1;
            this.crystalReportViewerhoadontt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewerhoadontt.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewerhoadontt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewerhoadontt.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewerhoadontt.Name = "crystalReportViewerhoadontt";
            this.crystalReportViewerhoadontt.Size = new System.Drawing.Size(800, 450);
            this.crystalReportViewerhoadontt.TabIndex = 0;
            // 
            // FormInhoadon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crystalReportViewerhoadontt);
            this.Name = "FormInhoadon";
            this.Text = "FormInhoadon";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormInhoadon_Load_1);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewerhoadontt;
    }
}