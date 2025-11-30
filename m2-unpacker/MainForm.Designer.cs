namespace m2_unpacker
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblAllData = new System.Windows.Forms.Label();
            this.txtAllDataPath = new System.Windows.Forms.TextBox();
            this.btnBrowseAllData = new System.Windows.Forms.Button();
            this.lblPsb = new System.Windows.Forms.Label();
            this.txtPsbPath = new System.Windows.Forms.TextBox();
            this.btnBrowsePsb = new System.Windows.Forms.Button();
            this.lblM2Engage = new System.Windows.Forms.Label();
            this.txtM2EngagePath = new System.Windows.Forms.TextBox();
            this.btnBrowseM2Engage = new System.Windows.Forms.Button();
            this.lblOutput = new System.Windows.Forms.Label();
            this.txtOutputPath = new System.Windows.Forms.TextBox();
            this.btnBrowseOutput = new System.Windows.Forms.Button();
            this.btnUnpack = new System.Windows.Forms.Button();
            this.lblLog = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            //
            // lblAllData
            //
            this.lblAllData.AutoSize = true;
            this.lblAllData.Location = new System.Drawing.Point(12, 15);
            this.lblAllData.Name = "lblAllData";
            this.lblAllData.Size = new System.Drawing.Size(68, 13);
            this.lblAllData.TabIndex = 0;
            this.lblAllData.Text = "alldata.bin:";
            //
            // txtAllDataPath
            //
            this.txtAllDataPath.Location = new System.Drawing.Point(115, 12);
            this.txtAllDataPath.Name = "txtAllDataPath";
            this.txtAllDataPath.Size = new System.Drawing.Size(450, 20);
            this.txtAllDataPath.TabIndex = 1;
            //
            // btnBrowseAllData
            //
            this.btnBrowseAllData.Location = new System.Drawing.Point(571, 10);
            this.btnBrowseAllData.Name = "btnBrowseAllData";
            this.btnBrowseAllData.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseAllData.TabIndex = 2;
            this.btnBrowseAllData.Text = "Browse...";
            this.btnBrowseAllData.UseVisualStyleBackColor = true;
            this.btnBrowseAllData.Click += new System.EventHandler(this.btnBrowseAllData_Click);
            //
            // lblPsb
            //
            this.lblPsb.AutoSize = true;
            this.lblPsb.Location = new System.Drawing.Point(12, 45);
            this.lblPsb.Name = "lblPsb";
            this.lblPsb.Size = new System.Drawing.Size(86, 13);
            this.lblPsb.TabIndex = 3;
            this.lblPsb.Text = "alldata.psb.m:";
            //
            // txtPsbPath
            //
            this.txtPsbPath.Location = new System.Drawing.Point(115, 42);
            this.txtPsbPath.Name = "txtPsbPath";
            this.txtPsbPath.Size = new System.Drawing.Size(450, 20);
            this.txtPsbPath.TabIndex = 4;
            //
            // btnBrowsePsb
            //
            this.btnBrowsePsb.Location = new System.Drawing.Point(571, 40);
            this.btnBrowsePsb.Name = "btnBrowsePsb";
            this.btnBrowsePsb.Size = new System.Drawing.Size(75, 23);
            this.btnBrowsePsb.TabIndex = 5;
            this.btnBrowsePsb.Text = "Browse...";
            this.btnBrowsePsb.UseVisualStyleBackColor = true;
            this.btnBrowsePsb.Click += new System.EventHandler(this.btnBrowsePsb_Click);
            //
            // lblM2Engage
            //
            this.lblM2Engage.AutoSize = true;
            this.lblM2Engage.Location = new System.Drawing.Point(12, 75);
            this.lblM2Engage.Name = "lblM2Engage";
            this.lblM2Engage.Size = new System.Drawing.Size(68, 13);
            this.lblM2Engage.TabIndex = 6;
            this.lblM2Engage.Text = "m2engage:";
            //
            // txtM2EngagePath
            //
            this.txtM2EngagePath.Location = new System.Drawing.Point(115, 72);
            this.txtM2EngagePath.Name = "txtM2EngagePath";
            this.txtM2EngagePath.Size = new System.Drawing.Size(450, 20);
            this.txtM2EngagePath.TabIndex = 7;
            //
            // btnBrowseM2Engage
            //
            this.btnBrowseM2Engage.Location = new System.Drawing.Point(571, 70);
            this.btnBrowseM2Engage.Name = "btnBrowseM2Engage";
            this.btnBrowseM2Engage.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseM2Engage.TabIndex = 8;
            this.btnBrowseM2Engage.Text = "Browse...";
            this.btnBrowseM2Engage.UseVisualStyleBackColor = true;
            this.btnBrowseM2Engage.Click += new System.EventHandler(this.btnBrowseM2Engage_Click);
            //
            // lblOutput
            //
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(12, 105);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(98, 13);
            this.lblOutput.TabIndex = 9;
            this.lblOutput.Text = "Output Directory:";
            //
            // txtOutputPath
            //
            this.txtOutputPath.Location = new System.Drawing.Point(115, 102);
            this.txtOutputPath.Name = "txtOutputPath";
            this.txtOutputPath.Size = new System.Drawing.Size(450, 20);
            this.txtOutputPath.TabIndex = 10;
            //
            // btnBrowseOutput
            //
            this.btnBrowseOutput.Location = new System.Drawing.Point(571, 100);
            this.btnBrowseOutput.Name = "btnBrowseOutput";
            this.btnBrowseOutput.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseOutput.TabIndex = 11;
            this.btnBrowseOutput.Text = "Browse...";
            this.btnBrowseOutput.UseVisualStyleBackColor = true;
            this.btnBrowseOutput.Click += new System.EventHandler(this.btnBrowseOutput_Click);
            //
            // btnUnpack
            //
            this.btnUnpack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnpack.Location = new System.Drawing.Point(250, 140);
            this.btnUnpack.Name = "btnUnpack";
            this.btnUnpack.Size = new System.Drawing.Size(150, 35);
            this.btnUnpack.TabIndex = 12;
            this.btnUnpack.Text = "Unpack";
            this.btnUnpack.UseVisualStyleBackColor = true;
            this.btnUnpack.Click += new System.EventHandler(this.btnUnpack_Click);
            //
            // lblLog
            //
            this.lblLog.AutoSize = true;
            this.lblLog.Location = new System.Drawing.Point(12, 190);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(31, 13);
            this.lblLog.TabIndex = 13;
            this.lblLog.Text = "Log:";
            //
            // txtLog
            //
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLog.Location = new System.Drawing.Point(15, 206);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(631, 200);
            this.txtLog.TabIndex = 14;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(658, 418);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.btnUnpack);
            this.Controls.Add(this.btnBrowseOutput);
            this.Controls.Add(this.txtOutputPath);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.btnBrowseM2Engage);
            this.Controls.Add(this.txtM2EngagePath);
            this.Controls.Add(this.lblM2Engage);
            this.Controls.Add(this.btnBrowsePsb);
            this.Controls.Add(this.txtPsbPath);
            this.Controls.Add(this.lblPsb);
            this.Controls.Add(this.btnBrowseAllData);
            this.Controls.Add(this.txtAllDataPath);
            this.Controls.Add(this.lblAllData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "M2 Unpacker - Sega Genesis/Mega Drive Mini";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAllData;
        private System.Windows.Forms.TextBox txtAllDataPath;
        private System.Windows.Forms.Button btnBrowseAllData;
        private System.Windows.Forms.Label lblPsb;
        private System.Windows.Forms.TextBox txtPsbPath;
        private System.Windows.Forms.Button btnBrowsePsb;
        private System.Windows.Forms.Label lblM2Engage;
        private System.Windows.Forms.TextBox txtM2EngagePath;
        private System.Windows.Forms.Button btnBrowseM2Engage;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtOutputPath;
        private System.Windows.Forms.Button btnBrowseOutput;
        private System.Windows.Forms.Button btnUnpack;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.TextBox txtLog;
    }
}
