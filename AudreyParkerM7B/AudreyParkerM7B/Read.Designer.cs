namespace AudreyParkerM7B
{
    partial class frmRead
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
            this.lbxGrades = new System.Windows.Forms.ListBox();
            this.btnGrades = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTtlLabel = new System.Windows.Forms.Label();
            this.lblAvgLabel = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblGrdLtrLabel = new System.Windows.Forms.Label();
            this.lblGradeLetter = new System.Windows.Forms.Label();
            this.lblTotall = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbxGrades
            // 
            this.lbxGrades.FormattingEnabled = true;
            this.lbxGrades.ItemHeight = 20;
            this.lbxGrades.Location = new System.Drawing.Point(69, 70);
            this.lbxGrades.Name = "lbxGrades";
            this.lbxGrades.Size = new System.Drawing.Size(188, 124);
            this.lbxGrades.TabIndex = 0;
            // 
            // btnGrades
            // 
            this.btnGrades.BackColor = System.Drawing.Color.Navy;
            this.btnGrades.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnGrades.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnGrades.Location = new System.Drawing.Point(84, 226);
            this.btnGrades.Name = "btnGrades";
            this.btnGrades.Size = new System.Drawing.Size(145, 70);
            this.btnGrades.TabIndex = 1;
            this.btnGrades.Text = "&Grades";
            this.btnGrades.UseVisualStyleBackColor = false;
            this.btnGrades.Click += new System.EventHandler(this.btnGrades_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnClose.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClose.Location = new System.Drawing.Point(380, 236);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(128, 51);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTtlLabel
            // 
            this.lblTtlLabel.AutoSize = true;
            this.lblTtlLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTtlLabel.Location = new System.Drawing.Point(301, 70);
            this.lblTtlLabel.Name = "lblTtlLabel";
            this.lblTtlLabel.Size = new System.Drawing.Size(74, 29);
            this.lblTtlLabel.TabIndex = 3;
            this.lblTtlLabel.Text = "Total:";
            // 
            // lblAvgLabel
            // 
            this.lblAvgLabel.AutoSize = true;
            this.lblAvgLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblAvgLabel.Location = new System.Drawing.Point(461, 69);
            this.lblAvgLabel.Name = "lblAvgLabel";
            this.lblAvgLabel.Size = new System.Drawing.Size(108, 29);
            this.lblAvgLabel.TabIndex = 4;
            this.lblAvgLabel.Text = "Average:";
            // 
            // lblAverage
            // 
            this.lblAverage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblAverage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblAverage.Location = new System.Drawing.Point(451, 136);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(127, 42);
            this.lblAverage.TabIndex = 6;
            
            // 
            // lblGrdLtrLabel
            // 
            this.lblGrdLtrLabel.AutoSize = true;
            this.lblGrdLtrLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblGrdLtrLabel.Location = new System.Drawing.Point(624, 69);
            this.lblGrdLtrLabel.Name = "lblGrdLtrLabel";
            this.lblGrdLtrLabel.Size = new System.Drawing.Size(153, 29);
            this.lblGrdLtrLabel.TabIndex = 7;
            this.lblGrdLtrLabel.Text = "Letter Grade:";
            // 
            // lblGradeLetter
            // 
            this.lblGradeLetter.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblGradeLetter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblGradeLetter.Location = new System.Drawing.Point(629, 136);
            this.lblGradeLetter.Name = "lblGradeLetter";
            this.lblGradeLetter.Size = new System.Drawing.Size(125, 43);
            this.lblGradeLetter.TabIndex = 8;
            // 
            // lblTotall
            // 
            this.lblTotall.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTotall.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTotall.Location = new System.Drawing.Point(284, 137);
            this.lblTotall.Name = "lblTotall";
            this.lblTotall.Size = new System.Drawing.Size(127, 42);
            this.lblTotall.TabIndex = 9;
            // 
            // frmRead
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(796, 327);
            this.Controls.Add(this.lblTotall);
            this.Controls.Add(this.lblGradeLetter);
            this.Controls.Add(this.lblGrdLtrLabel);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.lblAvgLabel);
            this.Controls.Add(this.lblTtlLabel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnGrades);
            this.Controls.Add(this.lbxGrades);
            this.Name = "frmRead";
            this.Text = "Read It";
            this.Load += new System.EventHandler(this.frmRead_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbxGrades;
        private System.Windows.Forms.Button btnGrades;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTtlLabel;
        private System.Windows.Forms.Label lblAvgLabel;
        
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblGrdLtrLabel;
        private System.Windows.Forms.Label lblGradeLetter;
        private System.Windows.Forms.Label lblTotall;
    }
}