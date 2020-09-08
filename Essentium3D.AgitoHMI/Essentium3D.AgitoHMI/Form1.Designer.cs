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
            this.lblX0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.X0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblY0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Y0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZ0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Z0Val = new System.Windows.Forms.ToolStripStatusLabel();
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
            this.debugText = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblX1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.X1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblY1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Y1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZ1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Z1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel8 = new System.Windows.Forms.ToolStripStatusLabel();
            this.T0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.T1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Hozzle1Val)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Hozzle2Val)).BeginInit();
            this.statusStrip1.SuspendLayout();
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
            this.T1,
            this.lblX0,
            this.X0Val,
            this.lblY0,
            this.Y0Val,
            this.lblZ0,
            this.Z0Val,
            this.fileVal});
            this.statusStrip.Location = new System.Drawing.Point(0, 295);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(655, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip1";
            // 
            // lblX0
            // 
            this.lblX0.AutoSize = false;
            this.lblX0.Name = "lblX0";
            this.lblX0.Size = new System.Drawing.Size(32, 17);
            this.lblX0.Text = "X:";
            // 
            // X0Val
            // 
            this.X0Val.AutoSize = false;
            this.X0Val.Name = "X0Val";
            this.X0Val.Size = new System.Drawing.Size(120, 17);
            this.X0Val.Text = "0";
            this.X0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblY0
            // 
            this.lblY0.AutoSize = false;
            this.lblY0.Name = "lblY0";
            this.lblY0.Size = new System.Drawing.Size(32, 17);
            this.lblY0.Text = "Y:";
            // 
            // Y0Val
            // 
            this.Y0Val.AutoSize = false;
            this.Y0Val.Name = "Y0Val";
            this.Y0Val.Size = new System.Drawing.Size(120, 17);
            this.Y0Val.Text = "0";
            this.Y0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblZ0
            // 
            this.lblZ0.AutoSize = false;
            this.lblZ0.Name = "lblZ0";
            this.lblZ0.Size = new System.Drawing.Size(32, 17);
            this.lblZ0.Text = "Z:";
            // 
            // Z0Val
            // 
            this.Z0Val.AutoSize = false;
            this.Z0Val.Name = "Z0Val";
            this.Z0Val.Size = new System.Drawing.Size(120, 17);
            this.Z0Val.Text = "0";
            this.Z0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fileVal
            // 
            this.fileVal.Name = "fileVal";
            this.fileVal.Size = new System.Drawing.Size(130, 17);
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
            // debugText
            // 
            this.debugText.Location = new System.Drawing.Point(12, 114);
            this.debugText.Multiline = true;
            this.debugText.Name = "debugText";
            this.debugText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.debugText.Size = new System.Drawing.Size(621, 141);
            this.debugText.TabIndex = 13;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.T0,
            this.lblX1,
            this.X1Val,
            this.lblY1,
            this.Y1Val,
            this.lblZ1,
            this.Z1Val,
            this.toolStripStatusLabel8});
            this.statusStrip1.Location = new System.Drawing.Point(0, 273);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(655, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 14;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblX1
            // 
            this.lblX1.AutoSize = false;
            this.lblX1.Name = "lblX1";
            this.lblX1.Size = new System.Drawing.Size(32, 17);
            this.lblX1.Text = "X:";
            // 
            // X1Val
            // 
            this.X1Val.AutoSize = false;
            this.X1Val.Name = "X1Val";
            this.X1Val.Size = new System.Drawing.Size(120, 17);
            this.X1Val.Text = "0";
            this.X1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblY1
            // 
            this.lblY1.AutoSize = false;
            this.lblY1.Name = "lblY1";
            this.lblY1.Size = new System.Drawing.Size(32, 17);
            this.lblY1.Text = "Y:";
            // 
            // Y1Val
            // 
            this.Y1Val.AutoSize = false;
            this.Y1Val.Name = "Y1Val";
            this.Y1Val.Size = new System.Drawing.Size(120, 17);
            this.Y1Val.Text = "0";
            this.Y1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblZ1
            // 
            this.lblZ1.AutoSize = false;
            this.lblZ1.Name = "lblZ1";
            this.lblZ1.Size = new System.Drawing.Size(32, 17);
            this.lblZ1.Text = "Z:";
            // 
            // Z1Val
            // 
            this.Z1Val.AutoSize = false;
            this.Z1Val.Name = "Z1Val";
            this.Z1Val.Size = new System.Drawing.Size(120, 17);
            this.Z1Val.Text = "0";
            this.Z1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel8
            // 
            this.toolStripStatusLabel8.Name = "toolStripStatusLabel8";
            this.toolStripStatusLabel8.Size = new System.Drawing.Size(161, 17);
            this.toolStripStatusLabel8.Spring = true;
            // 
            // T0
            // 
            this.T0.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.T0.ForeColor = System.Drawing.Color.Blue;
            this.T0.Name = "T0";
            this.T0.Size = new System.Drawing.Size(23, 17);
            this.T0.Text = "T0";
            // 
            // T1
            // 
            this.T1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.T1.ForeColor = System.Drawing.Color.Blue;
            this.T1.Name = "T1";
            this.T1.Size = new System.Drawing.Size(23, 17);
            this.T1.Text = "T1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(655, 317);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.debugText);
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
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblX0;
        private System.Windows.Forms.ToolStripStatusLabel X0Val;
        private System.Windows.Forms.ToolStripStatusLabel lblY0;
        private System.Windows.Forms.ToolStripStatusLabel Y0Val;
        private System.Windows.Forms.ToolStripStatusLabel lblZ0;
        private System.Windows.Forms.ToolStripStatusLabel Z0Val;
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
        private System.Windows.Forms.TextBox debugText;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblX1;
        private System.Windows.Forms.ToolStripStatusLabel X1Val;
        private System.Windows.Forms.ToolStripStatusLabel lblY1;
        private System.Windows.Forms.ToolStripStatusLabel Y1Val;
        private System.Windows.Forms.ToolStripStatusLabel lblZ1;
        private System.Windows.Forms.ToolStripStatusLabel Z1Val;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel8;
        private System.Windows.Forms.ToolStripStatusLabel T1;
        private System.Windows.Forms.ToolStripStatusLabel T0;
    }
}

