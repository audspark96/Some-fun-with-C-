namespace AudreyParkerM7B
{
    partial class FrmMain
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
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVColor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVWrite = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVCalculate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVStringy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVRead = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVPayroll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVClick = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuMain
            // 
            this.mnuMain.AutoSize = false;
            this.mnuMain.BackColor = System.Drawing.Color.Fuchsia;
            this.mnuMain.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuMain.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.mnuMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Size = new System.Drawing.Size(800, 62);
            this.mnuMain.TabIndex = 0;
            this.mnuMain.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuExit});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(67, 58);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Size = new System.Drawing.Size(163, 40);
            this.mnuExit.Text = "E&xit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuVColor,
            this.mnuVWrite,
            this.mnuVCalculate,
            this.mnuVStringy,
            this.mnuVRead,
            this.mnuVPayroll,
            this.mnuVClick});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(82, 58);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // mnuVColor
            // 
            this.mnuVColor.Name = "mnuVColor";
            this.mnuVColor.Size = new System.Drawing.Size(220, 40);
            this.mnuVColor.Text = "&Color Me";
            this.mnuVColor.Click += new System.EventHandler(this.colorMeToolStripMenuItem_Click);
            // 
            // mnuVWrite
            // 
            this.mnuVWrite.Name = "mnuVWrite";
            this.mnuVWrite.Size = new System.Drawing.Size(220, 40);
            this.mnuVWrite.Text = "&Write It";
            this.mnuVWrite.Click += new System.EventHandler(this.mnuVWrite_Click);
            // 
            // mnuVCalculate
            // 
            this.mnuVCalculate.Name = "mnuVCalculate";
            this.mnuVCalculate.Size = new System.Drawing.Size(220, 40);
            this.mnuVCalculate.Text = "Ca&lculate";
            this.mnuVCalculate.Click += new System.EventHandler(this.mnuVCalculate_Click);
            // 
            // mnuVStringy
            // 
            this.mnuVStringy.Name = "mnuVStringy";
            this.mnuVStringy.Size = new System.Drawing.Size(220, 40);
            this.mnuVStringy.Text = "&Stringy";
            this.mnuVStringy.Click += new System.EventHandler(this.mnuVStringy_Click);
            // 
            // mnuVRead
            // 
            this.mnuVRead.Name = "mnuVRead";
            this.mnuVRead.Size = new System.Drawing.Size(220, 40);
            this.mnuVRead.Text = "&Read It";
            this.mnuVRead.Click += new System.EventHandler(this.mnuVRead_Click);
            // 
            // mnuVPayroll
            // 
            this.mnuVPayroll.Name = "mnuVPayroll";
            this.mnuVPayroll.Size = new System.Drawing.Size(220, 40);
            this.mnuVPayroll.Text = "&Payroll";
            this.mnuVPayroll.Click += new System.EventHandler(this.mnuVPayroll_Click);
            // 
            // mnuVClick
            // 
            this.mnuVClick.Name = "mnuVClick";
            this.mnuVClick.Size = new System.Drawing.Size(220, 40);
            this.mnuVClick.Text = "&Click Me";
            this.mnuVClick.Click += new System.EventHandler(this.mnuVClick_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(79, 58);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(187, 40);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(800, 630);
            this.Controls.Add(this.mnuMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MainMenuStrip = this.mnuMain;
            this.Name = "FrmMain";
            this.Text = "Unit 7 Mastery";
            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuMain;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuVColor;
        private System.Windows.Forms.ToolStripMenuItem mnuVWrite;
        private System.Windows.Forms.ToolStripMenuItem mnuVCalculate;
        private System.Windows.Forms.ToolStripMenuItem mnuVStringy;
        private System.Windows.Forms.ToolStripMenuItem mnuVRead;
        private System.Windows.Forms.ToolStripMenuItem mnuVPayroll;
        private System.Windows.Forms.ToolStripMenuItem mnuVClick;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
    }
}

