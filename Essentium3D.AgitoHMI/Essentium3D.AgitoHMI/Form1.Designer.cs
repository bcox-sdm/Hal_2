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
            this.T1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblX1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.X1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblY1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Y1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZ1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Z1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblT1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.T1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnJogRelative = new System.Windows.Forms.Button();
            this.btnZero = new System.Windows.Forms.Button();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.HozzleSetTemp = new System.Windows.Forms.NumericUpDown();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.ToolheadDropdown = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEnableHeater = new System.Windows.Forms.Button();
            this.btnSetHeaterTemp = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnJogToPoint = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.jogRelativeX = new System.Windows.Forms.TextBox();
            this.jogRelativeY = new System.Windows.Forms.TextBox();
            this.jogRelativeZ = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.jogPointZ = new System.Windows.Forms.TextBox();
            this.jogPointY = new System.Windows.Forms.TextBox();
            this.jogPointX = new System.Windows.Forms.TextBox();
            this.ToolheadXLimit = new System.Windows.Forms.TrackBar();
            this.label11 = new System.Windows.Forms.Label();
            this.LimitValue = new System.Windows.Forms.Label();
            this.debugText = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.T0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblX0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.X0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblY0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Y0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZ0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Z0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblT0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.T0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnExtruder = new System.Windows.Forms.Button();
            this.btnAbort = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).BeginInit();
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
            this.lblX1,
            this.X1Val,
            this.lblY1,
            this.Y1Val,
            this.lblZ1,
            this.Z1Val,
            this.lblT1,
            this.T1Val});
            this.statusStrip.Location = new System.Drawing.Point(0, 397);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(758, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip1";
            // 
            // T1
            // 
            this.T1.AutoSize = false;
            this.T1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.T1.ForeColor = System.Drawing.Color.Blue;
            this.T1.Name = "T1";
            this.T1.Size = new System.Drawing.Size(22, 17);
            this.T1.Text = "T1";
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
            // lblT1
            // 
            this.lblT1.Name = "lblT1";
            this.lblT1.Size = new System.Drawing.Size(16, 17);
            this.lblT1.Text = "T:";
            // 
            // T1Val
            // 
            this.T1Val.AutoSize = false;
            this.T1Val.Name = "T1Val";
            this.T1Val.Size = new System.Drawing.Size(120, 17);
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
            // btnJogRelative
            // 
            this.btnJogRelative.Enabled = false;
            this.btnJogRelative.Location = new System.Drawing.Point(672, 57);
            this.btnJogRelative.Name = "btnJogRelative";
            this.btnJogRelative.Size = new System.Drawing.Size(75, 23);
            this.btnJogRelative.TabIndex = 3;
            this.btnJogRelative.Text = "Jog Relative";
            this.btnJogRelative.UseVisualStyleBackColor = true;
            this.btnJogRelative.Click += new System.EventHandler(this.btnJog_Click);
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
            this.btnPrint.Location = new System.Drawing.Point(146, 114);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(128, 45);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // HozzleSetTemp
            // 
            this.HozzleSetTemp.Enabled = false;
            this.HozzleSetTemp.Location = new System.Drawing.Point(479, 29);
            this.HozzleSetTemp.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.HozzleSetTemp.Name = "HozzleSetTemp";
            this.HozzleSetTemp.Size = new System.Drawing.Size(100, 20);
            this.HozzleSetTemp.TabIndex = 11;
            this.HozzleSetTemp.Value = new decimal(new int[] {
            220,
            0,
            0,
            0});
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // ToolheadDropdown
            // 
            this.ToolheadDropdown.FormattingEnabled = true;
            this.ToolheadDropdown.Location = new System.Drawing.Point(303, 28);
            this.ToolheadDropdown.Name = "ToolheadDropdown";
            this.ToolheadDropdown.Size = new System.Drawing.Size(125, 21);
            this.ToolheadDropdown.TabIndex = 12;
            this.ToolheadDropdown.SelectedIndexChanged += new System.EventHandler(this.ToolheadDropdown_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(300, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Select Toolhead:";
            // 
            // btnEnableHeater
            // 
            this.btnEnableHeater.Location = new System.Drawing.Point(591, 28);
            this.btnEnableHeater.Name = "btnEnableHeater";
            this.btnEnableHeater.Size = new System.Drawing.Size(75, 23);
            this.btnEnableHeater.TabIndex = 14;
            this.btnEnableHeater.Text = "Enable";
            this.btnEnableHeater.UseVisualStyleBackColor = true;
            this.btnEnableHeater.Click += new System.EventHandler(this.EnableHeater_Click);
            // 
            // btnSetHeaterTemp
            // 
            this.btnSetHeaterTemp.Location = new System.Drawing.Point(672, 28);
            this.btnSetHeaterTemp.Name = "btnSetHeaterTemp";
            this.btnSetHeaterTemp.Size = new System.Drawing.Size(75, 23);
            this.btnSetHeaterTemp.TabIndex = 15;
            this.btnSetHeaterTemp.Text = "Set";
            this.btnSetHeaterTemp.UseVisualStyleBackColor = true;
            this.btnSetHeaterTemp.Click += new System.EventHandler(this.SetHeaterTemp_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(476, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "Enable / Set Hozzle Temp:";
            // 
            // btnJogToPoint
            // 
            this.btnJogToPoint.Location = new System.Drawing.Point(672, 86);
            this.btnJogToPoint.Name = "btnJogToPoint";
            this.btnJogToPoint.Size = new System.Drawing.Size(75, 23);
            this.btnJogToPoint.TabIndex = 17;
            this.btnJogToPoint.Text = "Jog to Point";
            this.btnJogToPoint.UseVisualStyleBackColor = true;
            this.btnJogToPoint.Click += new System.EventHandler(this.btnJogToPoint_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(300, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Relative Jog Distances:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(300, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 13);
            this.label4.TabIndex = 19;
            this.label4.Text = "Jog to Point Coordinates:";
            // 
            // jogRelativeX
            // 
            this.jogRelativeX.Location = new System.Drawing.Point(445, 59);
            this.jogRelativeX.Name = "jogRelativeX";
            this.jogRelativeX.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeX.TabIndex = 20;
            this.jogRelativeX.Text = "0";
            // 
            // jogRelativeY
            // 
            this.jogRelativeY.Location = new System.Drawing.Point(525, 59);
            this.jogRelativeY.Name = "jogRelativeY";
            this.jogRelativeY.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeY.TabIndex = 21;
            this.jogRelativeY.Text = "0";
            // 
            // jogRelativeZ
            // 
            this.jogRelativeZ.Location = new System.Drawing.Point(605, 59);
            this.jogRelativeZ.Name = "jogRelativeZ";
            this.jogRelativeZ.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeZ.TabIndex = 22;
            this.jogRelativeZ.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(425, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(14, 13);
            this.label5.TabIndex = 23;
            this.label5.Text = "X";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(505, 62);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(14, 13);
            this.label6.TabIndex = 24;
            this.label6.Text = "Y";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(585, 62);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(14, 13);
            this.label7.TabIndex = 25;
            this.label7.Text = "Z";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(585, 91);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(14, 13);
            this.label8.TabIndex = 31;
            this.label8.Text = "Z";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(505, 91);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(14, 13);
            this.label9.TabIndex = 30;
            this.label9.Text = "Y";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(425, 91);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(14, 13);
            this.label10.TabIndex = 29;
            this.label10.Text = "X";
            // 
            // jogPointZ
            // 
            this.jogPointZ.Location = new System.Drawing.Point(605, 88);
            this.jogPointZ.Name = "jogPointZ";
            this.jogPointZ.Size = new System.Drawing.Size(54, 20);
            this.jogPointZ.TabIndex = 28;
            this.jogPointZ.Text = "0";
            // 
            // jogPointY
            // 
            this.jogPointY.Location = new System.Drawing.Point(525, 88);
            this.jogPointY.Name = "jogPointY";
            this.jogPointY.Size = new System.Drawing.Size(54, 20);
            this.jogPointY.TabIndex = 27;
            this.jogPointY.Text = "0";
            // 
            // jogPointX
            // 
            this.jogPointX.Location = new System.Drawing.Point(445, 88);
            this.jogPointX.Name = "jogPointX";
            this.jogPointX.Size = new System.Drawing.Size(54, 20);
            this.jogPointX.TabIndex = 26;
            this.jogPointX.Text = "0";
            // 
            // ToolheadXLimit
            // 
            this.ToolheadXLimit.LargeChange = 75;
            this.ToolheadXLimit.Location = new System.Drawing.Point(303, 124);
            this.ToolheadXLimit.Maximum = 830;
            this.ToolheadXLimit.Minimum = 70;
            this.ToolheadXLimit.Name = "ToolheadXLimit";
            this.ToolheadXLimit.Size = new System.Drawing.Size(276, 45);
            this.ToolheadXLimit.TabIndex = 32;
            this.ToolheadXLimit.TickFrequency = 10;
            this.ToolheadXLimit.Value = 75;
            this.ToolheadXLimit.Scroll += new System.EventHandler(this.ToolheadXLimit_Scroll);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(588, 130);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(31, 13);
            this.label11.TabIndex = 33;
            this.label11.Text = "Limit:";
            // 
            // LimitValue
            // 
            this.LimitValue.AutoSize = true;
            this.LimitValue.Location = new System.Drawing.Point(625, 130);
            this.LimitValue.Name = "LimitValue";
            this.LimitValue.Size = new System.Drawing.Size(13, 13);
            this.LimitValue.TabIndex = 34;
            this.LimitValue.Text = "0";
            // 
            // debugText
            // 
            this.debugText.Location = new System.Drawing.Point(13, 216);
            this.debugText.Multiline = true;
            this.debugText.Name = "debugText";
            this.debugText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.debugText.Size = new System.Drawing.Size(734, 145);
            this.debugText.TabIndex = 13;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.T0,
            this.lblX0,
            this.X0Val,
            this.lblY0,
            this.Y0Val,
            this.lblZ0,
            this.Z0Val,
            this.lblT0,
            this.T0Val});
            this.statusStrip1.Location = new System.Drawing.Point(0, 375);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(758, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 14;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // T0
            // 
            this.T0.AutoSize = false;
            this.T0.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.T0.ForeColor = System.Drawing.Color.Blue;
            this.T0.Name = "T0";
            this.T0.Size = new System.Drawing.Size(22, 17);
            this.T0.Text = "T0";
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
            // lblT0
            // 
            this.lblT0.Name = "lblT0";
            this.lblT0.Size = new System.Drawing.Size(16, 17);
            this.lblT0.Text = "T:";
            // 
            // T0Val
            // 
            this.T0Val.AutoSize = false;
            this.T0Val.Name = "T0Val";
            this.T0Val.Size = new System.Drawing.Size(120, 17);
            // 
            // btnExtruder
            // 
            this.btnExtruder.Location = new System.Drawing.Point(672, 124);
            this.btnExtruder.Name = "btnExtruder";
            this.btnExtruder.Size = new System.Drawing.Size(75, 23);
            this.btnExtruder.TabIndex = 35;
            this.btnExtruder.Text = "Extruder";
            this.btnExtruder.UseVisualStyleBackColor = true;
            this.btnExtruder.Click += new System.EventHandler(this.btnExtruder_Click);
            // 
            // btnAbort
            // 
            this.btnAbort.BackColor = System.Drawing.Color.Red;
            this.btnAbort.Location = new System.Drawing.Point(13, 114);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(127, 45);
            this.btnAbort.TabIndex = 36;
            this.btnAbort.Text = "ABORT";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(13, 165);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(127, 45);
            this.button1.TabIndex = 37;
            this.button1.Text = "AutoBedLevel";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.AutoBedLevel_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(758, 419);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnAbort);
            this.Controls.Add(this.btnExtruder);
            this.Controls.Add(this.LimitValue);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.ToolheadXLimit);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.jogPointZ);
            this.Controls.Add(this.jogPointY);
            this.Controls.Add(this.jogPointX);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.jogRelativeZ);
            this.Controls.Add(this.jogRelativeY);
            this.Controls.Add(this.jogRelativeX);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnJogToPoint);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSetHeaterTemp);
            this.Controls.Add(this.btnEnableHeater);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ToolheadDropdown);
            this.Controls.Add(this.HozzleSetTemp);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.debugText);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnSelectFile);
            this.Controls.Add(this.btnZero);
            this.Controls.Add(this.btnJogRelative);
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.btnConnect);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Agito HMI";
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblX1;
        private System.Windows.Forms.ToolStripStatusLabel X1Val;
        private System.Windows.Forms.ToolStripStatusLabel lblY1;
        private System.Windows.Forms.ToolStripStatusLabel Y1Val;
        private System.Windows.Forms.ToolStripStatusLabel lblZ1;
        private System.Windows.Forms.ToolStripStatusLabel Z1Val;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnJogRelative;
        private System.Windows.Forms.Button btnZero;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.NumericUpDown HozzleSetTemp;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ComboBox ToolheadDropdown;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEnableHeater;
        private System.Windows.Forms.Button btnSetHeaterTemp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnJogToPoint;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox jogRelativeX;
        private System.Windows.Forms.TextBox jogRelativeY;
        private System.Windows.Forms.TextBox jogRelativeZ;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox jogPointZ;
        private System.Windows.Forms.TextBox jogPointY;
        private System.Windows.Forms.TextBox jogPointX;
        private System.Windows.Forms.TrackBar ToolheadXLimit;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label LimitValue;
        private System.Windows.Forms.TextBox debugText;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblX0;
        private System.Windows.Forms.ToolStripStatusLabel X0Val;
        private System.Windows.Forms.ToolStripStatusLabel lblY0;
        private System.Windows.Forms.ToolStripStatusLabel Y0Val;
        private System.Windows.Forms.ToolStripStatusLabel lblZ0;
        private System.Windows.Forms.ToolStripStatusLabel Z0Val;
        private System.Windows.Forms.ToolStripStatusLabel T1;
        private System.Windows.Forms.ToolStripStatusLabel T0;
        private System.Windows.Forms.ToolStripStatusLabel lblT0;
        private System.Windows.Forms.ToolStripStatusLabel T0Val;
        private System.Windows.Forms.ToolStripStatusLabel lblT1;
        private System.Windows.Forms.ToolStripStatusLabel T1Val;
        private System.Windows.Forms.Button btnExtruder;
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Button button1;
    }
}

