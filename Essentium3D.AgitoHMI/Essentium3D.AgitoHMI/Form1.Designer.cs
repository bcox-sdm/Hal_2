namespace Essentium3D.AgitoHMI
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
            this.btnConnect = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblX = new System.Windows.Forms.ToolStripStatusLabel();
            this.XVal = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblY = new System.Windows.Forms.ToolStripStatusLabel();
            this.YVal = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZ = new System.Windows.Forms.ToolStripStatusLabel();
            this.ZVal = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblFile = new System.Windows.Forms.ToolStripStatusLabel();
            this.fileVal = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnJog = new System.Windows.Forms.Button();
            this.btnZero = new System.Windows.Forms.Button();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.cbHozzle1 = new System.Windows.Forms.CheckBox();
            this.cbHozzle2 = new System.Windows.Forms.CheckBox();
            this.Hozzle1Val = new System.Windows.Forms.NumericUpDown();
            this.Hozzle2Val = new System.Windows.Forms.NumericUpDown();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Hozzle1Val)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Hozzle2Val)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(12, 12);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(128, 45);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblX,
            this.XVal,
            this.lblY,
            this.YVal,
            this.lblZ,
            this.ZVal,
            this.lblFile,
            this.fileVal});
            this.statusStrip.Location = new System.Drawing.Point(0, 151);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(669, 22);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip1";
            // 
            // lblX
            // 
            this.lblX.AutoSize = false;
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(32, 17);
            this.lblX.Text = "X:";
            // 
            // XVal
            // 
            this.XVal.AutoSize = false;
            this.XVal.Name = "XVal";
            this.XVal.Size = new System.Drawing.Size(120, 17);
            this.XVal.Text = "0";
            this.XVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblY
            // 
            this.lblY.AutoSize = false;
            this.lblY.Name = "lblY";
            this.lblY.Size = new System.Drawing.Size(32, 17);
            this.lblY.Text = "Y:";
            // 
            // YVal
            // 
            this.YVal.AutoSize = false;
            this.YVal.Name = "YVal";
            this.YVal.Size = new System.Drawing.Size(120, 17);
            this.YVal.Text = "0";
            this.YVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblZ
            // 
            this.lblZ.AutoSize = false;
            this.lblZ.Name = "lblZ";
            this.lblZ.Size = new System.Drawing.Size(32, 17);
            this.lblZ.Text = "Z:";
            // 
            // ZVal
            // 
            this.ZVal.AutoSize = false;
            this.ZVal.Name = "ZVal";
            this.ZVal.Size = new System.Drawing.Size(120, 17);
            this.ZVal.Text = "0";
            this.ZVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFile
            // 
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(25, 17);
            this.lblFile.Text = "File";
            // 
            // fileVal
            // 
            this.fileVal.Name = "fileVal";
            this.fileVal.Size = new System.Drawing.Size(173, 17);
            this.fileVal.Spring = true;
            // 
            // btnHome
            // 
            this.btnHome.Enabled = false;
            this.btnHome.Location = new System.Drawing.Point(146, 12);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(128, 45);
            this.btnHome.TabIndex = 2;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnJog
            // 
            this.btnJog.Enabled = false;
            this.btnJog.Location = new System.Drawing.Point(280, 12);
            this.btnJog.Name = "btnJog";
            this.btnJog.Size = new System.Drawing.Size(128, 45);
            this.btnJog.TabIndex = 3;
            this.btnJog.Text = "Jog";
            this.btnJog.UseVisualStyleBackColor = true;
            this.btnJog.Click += new System.EventHandler(this.btnJog_Click);
            // 
            // btnZero
            // 
            this.btnZero.Enabled = false;
            this.btnZero.Location = new System.Drawing.Point(12, 63);
            this.btnZero.Name = "btnZero";
            this.btnZero.Size = new System.Drawing.Size(128, 45);
            this.btnZero.TabIndex = 4;
            this.btnZero.Text = "Zero Bed";
            this.btnZero.UseVisualStyleBackColor = true;
            this.btnZero.Click += new System.EventHandler(this.btnZero_Click);
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Location = new System.Drawing.Point(146, 63);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(128, 45);
            this.btnSelectFile.TabIndex = 5;
            this.btnSelectFile.Text = "Select File";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Enabled = false;
            this.btnPrint.Location = new System.Drawing.Point(280, 63);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(128, 45);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // cbHozzle1
            // 
            this.cbHozzle1.AutoSize = true;
            this.cbHozzle1.Location = new System.Drawing.Point(530, 28);
            this.cbHozzle1.Name = "cbHozzle1";
            this.cbHozzle1.Size = new System.Drawing.Size(103, 17);
            this.cbHozzle1.TabIndex = 9;
            this.cbHozzle1.Text = "Enable Hozzle 1";
            this.cbHozzle1.UseVisualStyleBackColor = true;
            this.cbHozzle1.CheckedChanged += new System.EventHandler(this.cbHozzle1_CheckedChanged);
            // 
            // cbHozzle2
            // 
            this.cbHozzle2.AutoSize = true;
            this.cbHozzle2.Location = new System.Drawing.Point(530, 78);
            this.cbHozzle2.Name = "cbHozzle2";
            this.cbHozzle2.Size = new System.Drawing.Size(103, 17);
            this.cbHozzle2.TabIndex = 10;
            this.cbHozzle2.Text = "Enable Hozzle 2";
            this.cbHozzle2.UseVisualStyleBackColor = true;
            this.cbHozzle2.CheckedChanged += new System.EventHandler(this.cbHozzle2_CheckedChanged);
            // 
            // Hozzle1Val
            // 
            this.Hozzle1Val.Enabled = false;
            this.Hozzle1Val.Location = new System.Drawing.Point(424, 26);
            this.Hozzle1Val.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.Hozzle1Val.Name = "Hozzle1Val";
            this.Hozzle1Val.Size = new System.Drawing.Size(100, 20);
            this.Hozzle1Val.TabIndex = 11;
            this.Hozzle1Val.Value = new decimal(new int[] {
            220,
            0,
            0,
            0});
            // 
            // Hozzle2Val
            // 
            this.Hozzle2Val.Enabled = false;
            this.Hozzle2Val.Location = new System.Drawing.Point(424, 75);
            this.Hozzle2Val.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.Hozzle2Val.Name = "Hozzle2Val";
            this.Hozzle2Val.Size = new System.Drawing.Size(100, 20);
            this.Hozzle2Val.TabIndex = 12;
            this.Hozzle2Val.Value = new decimal(new int[] {
            220,
            0,
            0,
            0});
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(669, 173);
            this.Controls.Add(this.Hozzle2Val);
            this.Controls.Add(this.Hozzle1Val);
            this.Controls.Add(this.cbHozzle2);
            this.Controls.Add(this.cbHozzle1);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnSelectFile);
            this.Controls.Add(this.btnZero);
            this.Controls.Add(this.btnJog);
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.btnConnect);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Agito HMI";
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Hozzle1Val)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Hozzle2Val)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblX;
        private System.Windows.Forms.ToolStripStatusLabel XVal;
        private System.Windows.Forms.ToolStripStatusLabel lblY;
        private System.Windows.Forms.ToolStripStatusLabel YVal;
        private System.Windows.Forms.ToolStripStatusLabel lblZ;
        private System.Windows.Forms.ToolStripStatusLabel ZVal;
        private System.Windows.Forms.ToolStripStatusLabel lblFile;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnJog;
        private System.Windows.Forms.Button btnZero;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.CheckBox cbHozzle1;
        private System.Windows.Forms.CheckBox cbHozzle2;
        private System.Windows.Forms.ToolStripStatusLabel fileVal;
        private System.Windows.Forms.NumericUpDown Hozzle1Val;
        private System.Windows.Forms.NumericUpDown Hozzle2Val;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}

