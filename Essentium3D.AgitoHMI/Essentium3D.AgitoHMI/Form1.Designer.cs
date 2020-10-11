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
            this.lbX1Home = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblY1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Y1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbY1Home = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZ1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Z1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel6 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblT1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.T1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbTouch1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Touch1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnJogRelative = new System.Windows.Forms.Button();
            this.btnZero = new System.Windows.Forms.Button();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.HozzleSetTemp = new System.Windows.Forms.NumericUpDown();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.ToolheadDropdown = new System.Windows.Forms.ComboBox();
            this.lblSelectToolhead = new System.Windows.Forms.Label();
            this.btnEnableHeater = new System.Windows.Forms.Button();
            this.btnSetHeaterTemp = new System.Windows.Forms.Button();
            this.lblEnableSetHozzle = new System.Windows.Forms.Label();
            this.btnJogToPoint = new System.Windows.Forms.Button();
            this.lblJogRelative = new System.Windows.Forms.Label();
            this.lblJogToPoint = new System.Windows.Forms.Label();
            this.jogRelativeX = new System.Windows.Forms.TextBox();
            this.jogRelativeY = new System.Windows.Forms.TextBox();
            this.jogRelativeZ = new System.Windows.Forms.TextBox();
            this.lblRelativeX = new System.Windows.Forms.Label();
            this.lblRelativeY = new System.Windows.Forms.Label();
            this.lblRelativeZ = new System.Windows.Forms.Label();
            this.lblPointZ = new System.Windows.Forms.Label();
            this.lblPointY = new System.Windows.Forms.Label();
            this.lblPointX = new System.Windows.Forms.Label();
            this.jogPointZ = new System.Windows.Forms.TextBox();
            this.jogPointY = new System.Windows.Forms.TextBox();
            this.jogPointX = new System.Windows.Forms.TextBox();
            this.ToolheadXLimit = new System.Windows.Forms.TrackBar();
            this.lblLimitX = new System.Windows.Forms.Label();
            this.LimitValue = new System.Windows.Forms.Label();
            this.debugText = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.T0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblX0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.X0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbX0Home = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblY0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Y0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbY0Home = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZ0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Z0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbZ1Home = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblT0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.T0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbTouch0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Touch0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbCalVal = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnAbort = new System.Windows.Forms.Button();
            this.btnAutoBedLevel = new System.Windows.Forms.Button();
            this.lblRetract = new System.Windows.Forms.Label();
            this.btnRetract = new System.Windows.Forms.Button();
            this.btnExtrude = new System.Windows.Forms.Button();
            this.lblExtrude = new System.Windows.Forms.Label();
            this.lblExtrusionSpeed = new System.Windows.Forms.Label();
            this.extruderUpDown = new System.Windows.Forms.NumericUpDown();
            this.btnResetLimit = new System.Windows.Forms.Button();
            this.BtnReset = new System.Windows.Forms.Button();
            this.btnRecover = new System.Windows.Forms.Button();
            this.btnStartTouch = new System.Windows.Forms.Button();
            this.btnResetUP = new System.Windows.Forms.Button();
            this.tbXoffsetT1 = new System.Windows.Forms.TextBox();
            this.tbYoffsetT1 = new System.Windows.Forms.TextBox();
            this.tbZoffsetT1 = new System.Windows.Forms.TextBox();
            this.lbT1Offset = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbZJogSpeed = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbXYJogSpeed = new System.Windows.Forms.TextBox();
            this.btnDownFirstLayer = new System.Windows.Forms.Button();
            this.btnUpFirstLayer = new System.Windows.Forms.Button();
            this.numUDfirstLayer = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).BeginInit();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDfirstLayer)).BeginInit();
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
            this.lbX1Home,
            this.lblY1,
            this.Y1Val,
            this.lbY1Home,
            this.lblZ1,
            this.Z1Val,
            this.toolStripStatusLabel6,
            this.lblT1,
            this.T1Val,
            this.lbTouch1,
            this.Touch1Val});
            this.statusStrip.Location = new System.Drawing.Point(0, 455);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(975, 22);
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
            this.X1Val.Size = new System.Drawing.Size(100, 17);
            this.X1Val.Text = "0";
            this.X1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbX1Home
            // 
            this.lbX1Home.AutoSize = false;
            this.lbX1Home.Name = "lbX1Home";
            this.lbX1Home.Size = new System.Drawing.Size(67, 17);
            this.lbX1Home.Text = "Home: OFF";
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
            this.Y1Val.Size = new System.Drawing.Size(100, 17);
            this.Y1Val.Text = "0";
            this.Y1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbY1Home
            // 
            this.lbY1Home.AutoSize = false;
            this.lbY1Home.Name = "lbY1Home";
            this.lbY1Home.Size = new System.Drawing.Size(67, 17);
            this.lbY1Home.Text = "Home: OFF";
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
            this.Z1Val.Size = new System.Drawing.Size(100, 17);
            this.Z1Val.Text = "0";
            this.Z1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel6
            // 
            this.toolStripStatusLabel6.AutoSize = false;
            this.toolStripStatusLabel6.Name = "toolStripStatusLabel6";
            this.toolStripStatusLabel6.Size = new System.Drawing.Size(67, 17);
            // 
            // lblT1
            // 
            this.lblT1.Name = "lblT1";
            this.lblT1.Size = new System.Drawing.Size(17, 17);
            this.lblT1.Text = "T:";
            // 
            // T1Val
            // 
            this.T1Val.AutoSize = false;
            this.T1Val.Name = "T1Val";
            this.T1Val.Size = new System.Drawing.Size(120, 17);
            // 
            // lbTouch1
            // 
            this.lbTouch1.Name = "lbTouch1";
            this.lbTouch1.Size = new System.Drawing.Size(40, 17);
            this.lbTouch1.Text = "Touch";
            // 
            // Touch1Val
            // 
            this.Touch1Val.AutoSize = false;
            this.Touch1Val.Name = "Touch1Val";
            this.Touch1Val.Size = new System.Drawing.Size(40, 17);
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
            this.btnJogRelative.Location = new System.Drawing.Point(671, 149);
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
            this.ToolheadDropdown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ToolheadDropdown.FormattingEnabled = true;
            this.ToolheadDropdown.Location = new System.Drawing.Point(303, 28);
            this.ToolheadDropdown.Name = "ToolheadDropdown";
            this.ToolheadDropdown.Size = new System.Drawing.Size(125, 21);
            this.ToolheadDropdown.TabIndex = 12;
            this.ToolheadDropdown.SelectedIndexChanged += new System.EventHandler(this.ToolheadDropdown_SelectedIndexChanged);
            // 
            // lblSelectToolhead
            // 
            this.lblSelectToolhead.AutoSize = true;
            this.lblSelectToolhead.Location = new System.Drawing.Point(300, 12);
            this.lblSelectToolhead.Name = "lblSelectToolhead";
            this.lblSelectToolhead.Size = new System.Drawing.Size(88, 13);
            this.lblSelectToolhead.TabIndex = 13;
            this.lblSelectToolhead.Text = "Select Toolhead:";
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
            // lblEnableSetHozzle
            // 
            this.lblEnableSetHozzle.AutoSize = true;
            this.lblEnableSetHozzle.Location = new System.Drawing.Point(476, 12);
            this.lblEnableSetHozzle.Name = "lblEnableSetHozzle";
            this.lblEnableSetHozzle.Size = new System.Drawing.Size(135, 13);
            this.lblEnableSetHozzle.TabIndex = 16;
            this.lblEnableSetHozzle.Text = "Enable / Set Hozzle Temp:";
            // 
            // btnJogToPoint
            // 
            this.btnJogToPoint.Location = new System.Drawing.Point(671, 186);
            this.btnJogToPoint.Name = "btnJogToPoint";
            this.btnJogToPoint.Size = new System.Drawing.Size(75, 23);
            this.btnJogToPoint.TabIndex = 17;
            this.btnJogToPoint.Text = "Jog to Point";
            this.btnJogToPoint.UseVisualStyleBackColor = true;
            this.btnJogToPoint.Click += new System.EventHandler(this.btnJogToPoint_Click);
            // 
            // lblJogRelative
            // 
            this.lblJogRelative.AutoSize = true;
            this.lblJogRelative.Location = new System.Drawing.Point(299, 154);
            this.lblJogRelative.Name = "lblJogRelative";
            this.lblJogRelative.Size = new System.Drawing.Size(119, 13);
            this.lblJogRelative.TabIndex = 18;
            this.lblJogRelative.Text = "Relative Jog Distances:";
            // 
            // lblJogToPoint
            // 
            this.lblJogToPoint.AutoSize = true;
            this.lblJogToPoint.Location = new System.Drawing.Point(299, 191);
            this.lblJogToPoint.Name = "lblJogToPoint";
            this.lblJogToPoint.Size = new System.Drawing.Size(125, 13);
            this.lblJogToPoint.TabIndex = 19;
            this.lblJogToPoint.Text = "Jog to Point Coordinates:";
            // 
            // jogRelativeX
            // 
            this.jogRelativeX.Location = new System.Drawing.Point(444, 151);
            this.jogRelativeX.Name = "jogRelativeX";
            this.jogRelativeX.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeX.TabIndex = 20;
            this.jogRelativeX.Text = "0";
            // 
            // jogRelativeY
            // 
            this.jogRelativeY.Location = new System.Drawing.Point(524, 151);
            this.jogRelativeY.Name = "jogRelativeY";
            this.jogRelativeY.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeY.TabIndex = 21;
            this.jogRelativeY.Text = "0";
            // 
            // jogRelativeZ
            // 
            this.jogRelativeZ.Location = new System.Drawing.Point(604, 151);
            this.jogRelativeZ.Name = "jogRelativeZ";
            this.jogRelativeZ.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeZ.TabIndex = 22;
            this.jogRelativeZ.Text = "0";
            // 
            // lblRelativeX
            // 
            this.lblRelativeX.AutoSize = true;
            this.lblRelativeX.Location = new System.Drawing.Point(424, 154);
            this.lblRelativeX.Name = "lblRelativeX";
            this.lblRelativeX.Size = new System.Drawing.Size(14, 13);
            this.lblRelativeX.TabIndex = 23;
            this.lblRelativeX.Text = "X";
            // 
            // lblRelativeY
            // 
            this.lblRelativeY.AutoSize = true;
            this.lblRelativeY.Location = new System.Drawing.Point(504, 154);
            this.lblRelativeY.Name = "lblRelativeY";
            this.lblRelativeY.Size = new System.Drawing.Size(14, 13);
            this.lblRelativeY.TabIndex = 24;
            this.lblRelativeY.Text = "Y";
            // 
            // lblRelativeZ
            // 
            this.lblRelativeZ.AutoSize = true;
            this.lblRelativeZ.Location = new System.Drawing.Point(584, 154);
            this.lblRelativeZ.Name = "lblRelativeZ";
            this.lblRelativeZ.Size = new System.Drawing.Size(14, 13);
            this.lblRelativeZ.TabIndex = 25;
            this.lblRelativeZ.Text = "Z";
            // 
            // lblPointZ
            // 
            this.lblPointZ.AutoSize = true;
            this.lblPointZ.Location = new System.Drawing.Point(584, 191);
            this.lblPointZ.Name = "lblPointZ";
            this.lblPointZ.Size = new System.Drawing.Size(14, 13);
            this.lblPointZ.TabIndex = 31;
            this.lblPointZ.Text = "Z";
            // 
            // lblPointY
            // 
            this.lblPointY.AutoSize = true;
            this.lblPointY.Location = new System.Drawing.Point(504, 191);
            this.lblPointY.Name = "lblPointY";
            this.lblPointY.Size = new System.Drawing.Size(14, 13);
            this.lblPointY.TabIndex = 30;
            this.lblPointY.Text = "Y";
            // 
            // lblPointX
            // 
            this.lblPointX.AutoSize = true;
            this.lblPointX.Location = new System.Drawing.Point(424, 191);
            this.lblPointX.Name = "lblPointX";
            this.lblPointX.Size = new System.Drawing.Size(14, 13);
            this.lblPointX.TabIndex = 29;
            this.lblPointX.Text = "X";
            // 
            // jogPointZ
            // 
            this.jogPointZ.Location = new System.Drawing.Point(604, 188);
            this.jogPointZ.Name = "jogPointZ";
            this.jogPointZ.Size = new System.Drawing.Size(54, 20);
            this.jogPointZ.TabIndex = 28;
            this.jogPointZ.Text = "0";
            // 
            // jogPointY
            // 
            this.jogPointY.Location = new System.Drawing.Point(524, 188);
            this.jogPointY.Name = "jogPointY";
            this.jogPointY.Size = new System.Drawing.Size(54, 20);
            this.jogPointY.TabIndex = 27;
            this.jogPointY.Text = "0";
            // 
            // jogPointX
            // 
            this.jogPointX.Location = new System.Drawing.Point(444, 188);
            this.jogPointX.Name = "jogPointX";
            this.jogPointX.Size = new System.Drawing.Size(54, 20);
            this.jogPointX.TabIndex = 26;
            this.jogPointX.Text = "0";
            // 
            // ToolheadXLimit
            // 
            this.ToolheadXLimit.LargeChange = 75;
            this.ToolheadXLimit.Location = new System.Drawing.Point(12, 226);
            this.ToolheadXLimit.Maximum = 830;
            this.ToolheadXLimit.Minimum = 70;
            this.ToolheadXLimit.Name = "ToolheadXLimit";
            this.ToolheadXLimit.Size = new System.Drawing.Size(668, 45);
            this.ToolheadXLimit.TabIndex = 32;
            this.ToolheadXLimit.TickFrequency = 10;
            this.ToolheadXLimit.Value = 75;
            this.ToolheadXLimit.Scroll += new System.EventHandler(this.ToolheadXLimit_Scroll);
            // 
            // lblLimitX
            // 
            this.lblLimitX.AutoSize = true;
            this.lblLimitX.Location = new System.Drawing.Point(678, 226);
            this.lblLimitX.Name = "lblLimitX";
            this.lblLimitX.Size = new System.Drawing.Size(31, 13);
            this.lblLimitX.TabIndex = 33;
            this.lblLimitX.Text = "Limit:";
            // 
            // LimitValue
            // 
            this.LimitValue.AutoSize = true;
            this.LimitValue.Location = new System.Drawing.Point(707, 226);
            this.LimitValue.Name = "LimitValue";
            this.LimitValue.Size = new System.Drawing.Size(41, 13);
            this.LimitValue.TabIndex = 34;
            this.LimitValue.Text = "Default";
            // 
            // debugText
            // 
            this.debugText.Location = new System.Drawing.Point(12, 277);
            this.debugText.Multiline = true;
            this.debugText.Name = "debugText";
            this.debugText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.debugText.Size = new System.Drawing.Size(734, 143);
            this.debugText.TabIndex = 13;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.T0,
            this.lblX0,
            this.X0Val,
            this.lbX0Home,
            this.lblY0,
            this.Y0Val,
            this.lbY0Home,
            this.lblZ0,
            this.Z0Val,
            this.lbZ1Home,
            this.lblT0,
            this.T0Val,
            this.lbTouch0,
            this.Touch0Val,
            this.toolStripStatusLabel1,
            this.lbCalVal});
            this.statusStrip1.Location = new System.Drawing.Point(0, 433);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(975, 22);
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
            this.X0Val.Size = new System.Drawing.Size(100, 17);
            this.X0Val.Text = "0";
            this.X0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbX0Home
            // 
            this.lbX0Home.AutoSize = false;
            this.lbX0Home.Name = "lbX0Home";
            this.lbX0Home.Size = new System.Drawing.Size(67, 17);
            this.lbX0Home.Text = "Home: OFF";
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
            this.Y0Val.Size = new System.Drawing.Size(100, 17);
            this.Y0Val.Text = "0";
            this.Y0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbY0Home
            // 
            this.lbY0Home.AutoSize = false;
            this.lbY0Home.Name = "lbY0Home";
            this.lbY0Home.Size = new System.Drawing.Size(67, 17);
            this.lbY0Home.Text = "Home: OFF";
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
            this.Z0Val.Size = new System.Drawing.Size(100, 17);
            this.Z0Val.Text = "0";
            this.Z0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbZ1Home
            // 
            this.lbZ1Home.AutoSize = false;
            this.lbZ1Home.Name = "lbZ1Home";
            this.lbZ1Home.Size = new System.Drawing.Size(67, 17);
            this.lbZ1Home.Text = "Home: OFF";
            // 
            // lblT0
            // 
            this.lblT0.Name = "lblT0";
            this.lblT0.Size = new System.Drawing.Size(17, 17);
            this.lblT0.Text = "T:";
            // 
            // T0Val
            // 
            this.T0Val.AutoSize = false;
            this.T0Val.Name = "T0Val";
            this.T0Val.Size = new System.Drawing.Size(120, 17);
            // 
            // lbTouch0
            // 
            this.lbTouch0.Name = "lbTouch0";
            this.lbTouch0.Size = new System.Drawing.Size(40, 17);
            this.lbTouch0.Text = "Touch";
            // 
            // Touch0Val
            // 
            this.Touch0Val.AutoSize = false;
            this.Touch0Val.Name = "Touch0Val";
            this.Touch0Val.Size = new System.Drawing.Size(40, 17);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(65, 17);
            this.toolStripStatusLabel1.Text = "Calibration";
            // 
            // lbCalVal
            // 
            this.lbCalVal.AutoSize = false;
            this.lbCalVal.Name = "lbCalVal";
            this.lbCalVal.Size = new System.Drawing.Size(40, 17);
            // 
            // btnAbort
            // 
            this.btnAbort.BackColor = System.Drawing.Color.Red;
            this.btnAbort.Location = new System.Drawing.Point(12, 165);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(262, 45);
            this.btnAbort.TabIndex = 36;
            this.btnAbort.Text = "ABORT";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // btnAutoBedLevel
            // 
            this.btnAutoBedLevel.Location = new System.Drawing.Point(12, 114);
            this.btnAutoBedLevel.Name = "btnAutoBedLevel";
            this.btnAutoBedLevel.Size = new System.Drawing.Size(128, 45);
            this.btnAutoBedLevel.TabIndex = 37;
            this.btnAutoBedLevel.Text = "AutoBedLevel";
            this.btnAutoBedLevel.UseVisualStyleBackColor = true;
            this.btnAutoBedLevel.Click += new System.EventHandler(this.btnAutoBedLevel_Click);
            // 
            // lblRetract
            // 
            this.lblRetract.AutoSize = true;
            this.lblRetract.Location = new System.Drawing.Point(607, 66);
            this.lblRetract.Name = "lblRetract";
            this.lblRetract.Size = new System.Drawing.Size(42, 13);
            this.lblRetract.TabIndex = 38;
            this.lblRetract.Text = "Retract";
            // 
            // btnRetract
            // 
            this.btnRetract.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnRetract.Location = new System.Drawing.Point(598, 82);
            this.btnRetract.Name = "btnRetract";
            this.btnRetract.Size = new System.Drawing.Size(61, 49);
            this.btnRetract.TabIndex = 39;
            this.btnRetract.UseVisualStyleBackColor = true;
            this.btnRetract.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseDown);
            this.btnRetract.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseUp);
            // 
            // btnExtrude
            // 
            this.btnExtrude.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnExtrude.Location = new System.Drawing.Point(679, 82);
            this.btnExtrude.Name = "btnExtrude";
            this.btnExtrude.Size = new System.Drawing.Size(61, 49);
            this.btnExtrude.TabIndex = 40;
            this.btnExtrude.UseVisualStyleBackColor = true;
            this.btnExtrude.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseDown);
            this.btnExtrude.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseUp);
            // 
            // lblExtrude
            // 
            this.lblExtrude.AutoSize = true;
            this.lblExtrude.Location = new System.Drawing.Point(688, 66);
            this.lblExtrude.Name = "lblExtrude";
            this.lblExtrude.Size = new System.Drawing.Size(43, 13);
            this.lblExtrude.TabIndex = 41;
            this.lblExtrude.Text = "Extrude";
            // 
            // lblExtrusionSpeed
            // 
            this.lblExtrusionSpeed.AutoSize = true;
            this.lblExtrusionSpeed.Location = new System.Drawing.Point(476, 82);
            this.lblExtrusionSpeed.Name = "lblExtrusionSpeed";
            this.lblExtrusionSpeed.Size = new System.Drawing.Size(87, 13);
            this.lblExtrusionSpeed.TabIndex = 42;
            this.lblExtrusionSpeed.Text = "Extrusion Speed:";
            // 
            // extruderUpDown
            // 
            this.extruderUpDown.Location = new System.Drawing.Point(479, 101);
            this.extruderUpDown.Maximum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.extruderUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.extruderUpDown.Name = "extruderUpDown";
            this.extruderUpDown.Size = new System.Drawing.Size(100, 20);
            this.extruderUpDown.TabIndex = 43;
            this.extruderUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnResetLimit
            // 
            this.btnResetLimit.Location = new System.Drawing.Point(679, 242);
            this.btnResetLimit.Name = "btnResetLimit";
            this.btnResetLimit.Size = new System.Drawing.Size(67, 23);
            this.btnResetLimit.TabIndex = 44;
            this.btnResetLimit.Text = "Reset Limit";
            this.btnResetLimit.UseVisualStyleBackColor = true;
            this.btnResetLimit.Click += new System.EventHandler(this.btnResetLimit_Click);
            // 
            // BtnReset
            // 
            this.BtnReset.Location = new System.Drawing.Point(764, 397);
            this.BtnReset.Name = "BtnReset";
            this.BtnReset.Size = new System.Drawing.Size(95, 23);
            this.BtnReset.TabIndex = 45;
            this.BtnReset.Text = "Reset Errors";
            this.BtnReset.UseVisualStyleBackColor = true;
            this.BtnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // btnRecover
            // 
            this.btnRecover.Location = new System.Drawing.Point(764, 368);
            this.btnRecover.Name = "btnRecover";
            this.btnRecover.Size = new System.Drawing.Size(95, 23);
            this.btnRecover.TabIndex = 46;
            this.btnRecover.Text = "Recover HSE";
            this.btnRecover.UseVisualStyleBackColor = true;
            this.btnRecover.Click += new System.EventHandler(this.btnRecover_Click);
            // 
            // btnStartTouch
            // 
            this.btnStartTouch.Location = new System.Drawing.Point(764, 339);
            this.btnStartTouch.Name = "btnStartTouch";
            this.btnStartTouch.Size = new System.Drawing.Size(95, 23);
            this.btnStartTouch.TabIndex = 47;
            this.btnStartTouch.Text = "Start Touch";
            this.btnStartTouch.UseVisualStyleBackColor = true;
            this.btnStartTouch.Click += new System.EventHandler(this.btnStartTouch_Click);
            // 
            // btnResetUP
            // 
            this.btnResetUP.Location = new System.Drawing.Point(764, 310);
            this.btnResetUP.Name = "btnResetUP";
            this.btnResetUP.Size = new System.Drawing.Size(95, 23);
            this.btnResetUP.TabIndex = 48;
            this.btnResetUP.Text = "Reset UP";
            this.btnResetUP.UseVisualStyleBackColor = true;
            this.btnResetUP.Click += new System.EventHandler(this.btnResetUP_Click);
            // 
            // tbXoffsetT1
            // 
            this.tbXoffsetT1.Location = new System.Drawing.Point(905, 58);
            this.tbXoffsetT1.Name = "tbXoffsetT1";
            this.tbXoffsetT1.Size = new System.Drawing.Size(54, 20);
            this.tbXoffsetT1.TabIndex = 49;
            this.tbXoffsetT1.Text = "0";
            // 
            // tbYoffsetT1
            // 
            this.tbYoffsetT1.Location = new System.Drawing.Point(905, 84);
            this.tbYoffsetT1.Name = "tbYoffsetT1";
            this.tbYoffsetT1.Size = new System.Drawing.Size(54, 20);
            this.tbYoffsetT1.TabIndex = 50;
            this.tbYoffsetT1.Text = "0";
            // 
            // tbZoffsetT1
            // 
            this.tbZoffsetT1.Location = new System.Drawing.Point(905, 110);
            this.tbZoffsetT1.Name = "tbZoffsetT1";
            this.tbZoffsetT1.Size = new System.Drawing.Size(54, 20);
            this.tbZoffsetT1.TabIndex = 51;
            this.tbZoffsetT1.Text = "0";
            // 
            // lbT1Offset
            // 
            this.lbT1Offset.AutoSize = true;
            this.lbT1Offset.Location = new System.Drawing.Point(902, 34);
            this.lbT1Offset.Name = "lbT1Offset";
            this.lbT1Offset.Size = new System.Drawing.Size(56, 13);
            this.lbT1Offset.TabIndex = 52;
            this.lbT1Offset.Text = "T1 Offsets";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(885, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 13);
            this.label1.TabIndex = 55;
            this.label1.Text = "Z";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(885, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 54;
            this.label2.Text = "Y";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(885, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 13);
            this.label3.TabIndex = 53;
            this.label3.Text = "X";
            // 
            // tbZJogSpeed
            // 
            this.tbZJogSpeed.Location = new System.Drawing.Point(904, 226);
            this.tbZJogSpeed.Name = "tbZJogSpeed";
            this.tbZJogSpeed.Size = new System.Drawing.Size(54, 20);
            this.tbZJogSpeed.TabIndex = 56;
            this.tbZJogSpeed.Text = "30";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(823, 229);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 13);
            this.label4.TabIndex = 57;
            this.label4.Text = "Z JogSpeed";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(823, 254);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 59;
            this.label5.Text = "XY JogSpeed";
            // 
            // tbXYJogSpeed
            // 
            this.tbXYJogSpeed.Location = new System.Drawing.Point(904, 251);
            this.tbXYJogSpeed.Name = "tbXYJogSpeed";
            this.tbXYJogSpeed.Size = new System.Drawing.Size(54, 20);
            this.tbXYJogSpeed.TabIndex = 58;
            this.tbXYJogSpeed.Text = "50";
            // 
            // btnDownFirstLayer
            // 
            this.btnDownFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnDownFirstLayer.Location = new System.Drawing.Point(937, 189);
            this.btnDownFirstLayer.Name = "btnDownFirstLayer";
            this.btnDownFirstLayer.Size = new System.Drawing.Size(22, 16);
            this.btnDownFirstLayer.TabIndex = 61;
            this.btnDownFirstLayer.UseVisualStyleBackColor = true;
            this.btnDownFirstLayer.Click += new System.EventHandler(this.btnDownFirstLayer_Click);
            // 
            // btnUpFirstLayer
            // 
            this.btnUpFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnUpFirstLayer.Location = new System.Drawing.Point(846, 189);
            this.btnUpFirstLayer.Name = "btnUpFirstLayer";
            this.btnUpFirstLayer.Size = new System.Drawing.Size(22, 16);
            this.btnUpFirstLayer.TabIndex = 60;
            this.btnUpFirstLayer.UseVisualStyleBackColor = true;
            this.btnUpFirstLayer.Click += new System.EventHandler(this.btnUpFirstLayer_Click);
            // 
            // numUDfirstLayer
            // 
            this.numUDfirstLayer.DecimalPlaces = 2;
            this.numUDfirstLayer.Enabled = false;
            this.numUDfirstLayer.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numUDfirstLayer.Location = new System.Drawing.Point(874, 188);
            this.numUDfirstLayer.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numUDfirstLayer.Name = "numUDfirstLayer";
            this.numUDfirstLayer.Size = new System.Drawing.Size(57, 20);
            this.numUDfirstLayer.TabIndex = 62;
            this.numUDfirstLayer.Value = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(837, 173);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 13);
            this.label6.TabIndex = 63;
            this.label6.Text = "Thinner";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(926, 173);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 13);
            this.label7.TabIndex = 64;
            this.label7.Text = "Thicker";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(975, 477);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numUDfirstLayer);
            this.Controls.Add(this.btnDownFirstLayer);
            this.Controls.Add(this.btnUpFirstLayer);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbXYJogSpeed);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbZJogSpeed);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbT1Offset);
            this.Controls.Add(this.tbZoffsetT1);
            this.Controls.Add(this.tbYoffsetT1);
            this.Controls.Add(this.tbXoffsetT1);
            this.Controls.Add(this.btnResetUP);
            this.Controls.Add(this.btnStartTouch);
            this.Controls.Add(this.btnRecover);
            this.Controls.Add(this.BtnReset);
            this.Controls.Add(this.btnResetLimit);
            this.Controls.Add(this.extruderUpDown);
            this.Controls.Add(this.lblExtrusionSpeed);
            this.Controls.Add(this.lblExtrude);
            this.Controls.Add(this.btnExtrude);
            this.Controls.Add(this.btnRetract);
            this.Controls.Add(this.lblRetract);
            this.Controls.Add(this.btnAutoBedLevel);
            this.Controls.Add(this.btnAbort);
            this.Controls.Add(this.LimitValue);
            this.Controls.Add(this.lblLimitX);
            this.Controls.Add(this.ToolheadXLimit);
            this.Controls.Add(this.lblPointZ);
            this.Controls.Add(this.lblPointY);
            this.Controls.Add(this.lblPointX);
            this.Controls.Add(this.jogPointZ);
            this.Controls.Add(this.jogPointY);
            this.Controls.Add(this.jogPointX);
            this.Controls.Add(this.lblRelativeZ);
            this.Controls.Add(this.lblRelativeY);
            this.Controls.Add(this.lblRelativeX);
            this.Controls.Add(this.jogRelativeZ);
            this.Controls.Add(this.jogRelativeY);
            this.Controls.Add(this.jogRelativeX);
            this.Controls.Add(this.lblJogToPoint);
            this.Controls.Add(this.lblJogRelative);
            this.Controls.Add(this.btnJogToPoint);
            this.Controls.Add(this.lblEnableSetHozzle);
            this.Controls.Add(this.btnSetHeaterTemp);
            this.Controls.Add(this.btnEnableHeater);
            this.Controls.Add(this.lblSelectToolhead);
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
            this.Text = "Home: OFF";
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDoubleClick);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDfirstLayer)).EndInit();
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
        private System.Windows.Forms.Label lblSelectToolhead;
        private System.Windows.Forms.Button btnEnableHeater;
        private System.Windows.Forms.Button btnSetHeaterTemp;
        private System.Windows.Forms.Label lblEnableSetHozzle;
        private System.Windows.Forms.Button btnJogToPoint;
        private System.Windows.Forms.Label lblJogRelative;
        private System.Windows.Forms.Label lblJogToPoint;
        private System.Windows.Forms.TextBox jogRelativeX;
        private System.Windows.Forms.TextBox jogRelativeY;
        private System.Windows.Forms.TextBox jogRelativeZ;
        private System.Windows.Forms.Label lblRelativeX;
        private System.Windows.Forms.Label lblRelativeY;
        private System.Windows.Forms.Label lblRelativeZ;
        private System.Windows.Forms.Label lblPointZ;
        private System.Windows.Forms.Label lblPointY;
        private System.Windows.Forms.Label lblPointX;
        private System.Windows.Forms.TextBox jogPointZ;
        private System.Windows.Forms.TextBox jogPointY;
        private System.Windows.Forms.TextBox jogPointX;
        private System.Windows.Forms.TrackBar ToolheadXLimit;
        private System.Windows.Forms.Label lblLimitX;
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
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Button btnAutoBedLevel;
        private System.Windows.Forms.Label lblRetract;
        private System.Windows.Forms.Button btnRetract;
        private System.Windows.Forms.Button btnExtrude;
        private System.Windows.Forms.Label lblExtrude;
        private System.Windows.Forms.Label lblExtrusionSpeed;
        private System.Windows.Forms.NumericUpDown extruderUpDown;
        private System.Windows.Forms.Button btnResetLimit;
        private System.Windows.Forms.Button BtnReset;
        private System.Windows.Forms.ToolStripStatusLabel lbX0Home;
        private System.Windows.Forms.ToolStripStatusLabel lbX1Home;
        private System.Windows.Forms.ToolStripStatusLabel lbY1Home;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel6;
        private System.Windows.Forms.ToolStripStatusLabel lbY0Home;
        private System.Windows.Forms.ToolStripStatusLabel lbZ1Home;
        private System.Windows.Forms.ToolStripStatusLabel lbTouch0;
        private System.Windows.Forms.ToolStripStatusLabel Touch0Val;
        private System.Windows.Forms.ToolStripStatusLabel lbTouch1;
        private System.Windows.Forms.ToolStripStatusLabel Touch1Val;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lbCalVal;
        private System.Windows.Forms.Button btnRecover;
        private System.Windows.Forms.Button btnStartTouch;
        private System.Windows.Forms.Button btnResetUP;
        private System.Windows.Forms.TextBox tbXoffsetT1;
        private System.Windows.Forms.TextBox tbYoffsetT1;
        private System.Windows.Forms.TextBox tbZoffsetT1;
        private System.Windows.Forms.Label lbT1Offset;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbZJogSpeed;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbXYJogSpeed;
        private System.Windows.Forms.Button btnDownFirstLayer;
        private System.Windows.Forms.Button btnUpFirstLayer;
        private System.Windows.Forms.NumericUpDown numUDfirstLayer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}

