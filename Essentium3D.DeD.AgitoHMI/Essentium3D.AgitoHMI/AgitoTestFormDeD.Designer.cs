namespace Essentium3D.AgitoHMI
{
    partial class AgitoTestFormDeD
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
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.E0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblT0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.T0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbTouch0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Touch0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbCalVal = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblBedTemp = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblBedTempVal = new System.Windows.Forms.ToolStripStatusLabel();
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
            this.tbZJogSpeed = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbXYJogSpeed = new System.Windows.Forms.TextBox();
            this.btnDownFirstLayer = new System.Windows.Forms.Button();
            this.btnUpFirstLayer = new System.Windows.Forms.Button();
            this.numUDfirstLayer = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnBedLevel = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnForceZPos = new System.Windows.Forms.Button();
            this.nupForceZPosition = new System.Windows.Forms.NumericUpDown();
            this.lbTotalAdjustment = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnPark = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btnCommutateAxes = new System.Windows.Forms.Button();
            this.btnConnectAxes = new System.Windows.Forms.Button();
            this.btnCheckSystem = new System.Windows.Forms.Button();
            this.btnPrepareMachine = new System.Windows.Forms.Button();
            this.btnOpenLatestDataLog = new System.Windows.Forms.Button();
            this.btnStopDataLogging = new System.Windows.Forms.Button();
            this.btnStartDataLogging = new System.Windows.Forms.Button();
            this.statusStripWorker = new System.ComponentModel.BackgroundWorker();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.cbAutoStartStop = new System.Windows.Forms.CheckBox();
            this.btnStopCNC = new System.Windows.Forms.Button();
            this.btnPauseCNC = new System.Windows.Forms.Button();
            this.btnResumeCNC = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.lbFeedrate = new System.Windows.Forms.Label();
            this.tbFeedrateOverride = new System.Windows.Forms.TrackBar();
            this.label10 = new System.Windows.Forms.Label();
            this.lbFeedrateOverride = new System.Windows.Forms.Label();
            this.btnDoStep = new System.Windows.Forms.Button();
            this.cbStepMode = new System.Windows.Forms.CheckBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.lbLaserOverride = new System.Windows.Forms.Label();
            this.tbarLaserOverride = new System.Windows.Forms.TrackBar();
            this.label31 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbVolts = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudTestTime = new System.Windows.Forms.NumericUpDown();
            this.lbWarningStatus = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lbLaserStatus = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbLaserErrorSignal = new System.Windows.Forms.Label();
            this.cbLaserAiming = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbLaserPower = new System.Windows.Forms.Label();
            this.btnStartLaser = new System.Windows.Forms.Button();
            this.tbLaserPower = new System.Windows.Forms.TrackBar();
            this.cbEnableLaser = new System.Windows.Forms.CheckBox();
            this.cbBVLights = new System.Windows.Forms.CheckBox();
            this.cbArgonValve = new System.Windows.Forms.CheckBox();
            this.label14 = new System.Windows.Forms.Label();
            this.lbRelay = new System.Windows.Forms.Label();
            this.btnCloseRelay = new System.Windows.Forms.Button();
            this.label22 = new System.Windows.Forms.Label();
            this.tbCalSamples = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.tbCalMinZ = new System.Windows.Forms.TextBox();
            this.btnStartGridProbe = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.tbCalGridY = new System.Windows.Forms.TextBox();
            this.tbCalGridX = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.tbCalIncY = new System.Windows.Forms.TextBox();
            this.tbCalIncX = new System.Windows.Forms.TextBox();
            this.labelGridStartZ = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.tbCalStartZ = new System.Windows.Forms.TextBox();
            this.tbCalStartY = new System.Windows.Forms.TextBox();
            this.tbCalStartX = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnSaveOffset = new System.Windows.Forms.Button();
            this.label26 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.tbT0offsetX = new System.Windows.Forms.TextBox();
            this.tbT0offsetY = new System.Windows.Forms.TextBox();
            this.tbT0offsetZ = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label34 = new System.Windows.Forms.Label();
            this.tbCSVPrefix = new System.Windows.Forms.TextBox();
            this.cbSaveGridCSV = new System.Windows.Forms.CheckBox();
            this.label35 = new System.Windows.Forms.Label();
            this.btnBedMapping = new System.Windows.Forms.Button();
            this.bgTopoControls = new System.Windows.Forms.GroupBox();
            this.rbtnEnableT0_Topo = new System.Windows.Forms.RadioButton();
            this.rbtnEnable_Topo = new System.Windows.Forms.RadioButton();
            this.rbtnDisableTopo = new System.Windows.Forms.RadioButton();
            this.btnMapBedIteration = new System.Windows.Forms.Button();
            this.tbIterations = new System.Windows.Forms.TextBox();
            this.label43 = new System.Windows.Forms.Label();
            this.btnDisable = new System.Windows.Forms.Button();
            this.btnCreateABLPoints = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.tbP00y = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.tbP00x = new System.Windows.Forms.TextBox();
            this.tbP11x = new System.Windows.Forms.TextBox();
            this.tbP11y = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnDeployBLT = new System.Windows.Forms.Button();
            this.btnStowBLT = new System.Windows.Forms.Button();
            this.label29 = new System.Windows.Forms.Label();
            this.lbWireCounter = new System.Windows.Forms.Label();
            this.btnResetWire = new System.Windows.Forms.Button();
            this.CurrentFile = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            richTextBox1 = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).BeginInit();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDfirstLayer)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupForceZPosition)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbFeedrateOverride)).BeginInit();
            this.groupBox7.SuspendLayout();
            this.groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbarLaserOverride)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbLaserPower)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.bgTopoControls.SuspendLayout();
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
            this.btnJogRelative.Location = new System.Drawing.Point(382, 15);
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
            this.btnZero.Location = new System.Drawing.Point(12, 59);
            this.btnZero.Name = "btnZero";
            this.btnZero.Size = new System.Drawing.Size(128, 45);
            this.btnZero.TabIndex = 4;
            this.btnZero.Text = "Zero Bed";
            this.btnZero.UseVisualStyleBackColor = true;
            this.btnZero.Click += new System.EventHandler(this.btnZero_Click);
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Location = new System.Drawing.Point(146, 59);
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
            this.btnPrint.Location = new System.Drawing.Point(146, 107);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(128, 45);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // HozzleSetTemp
            // 
            this.HozzleSetTemp.Location = new System.Drawing.Point(478, 29);
            this.HozzleSetTemp.Maximum = new decimal(new int[] {
            600,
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
            this.ToolheadDropdown.Size = new System.Drawing.Size(126, 21);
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
            this.lblEnableSetHozzle.Location = new System.Drawing.Point(478, 12);
            this.lblEnableSetHozzle.Name = "lblEnableSetHozzle";
            this.lblEnableSetHozzle.Size = new System.Drawing.Size(135, 13);
            this.lblEnableSetHozzle.TabIndex = 16;
            this.lblEnableSetHozzle.Text = "Enable / Set Hozzle Temp:";
            // 
            // btnJogToPoint
            // 
            this.btnJogToPoint.Location = new System.Drawing.Point(382, 52);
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
            this.lblJogRelative.Location = new System.Drawing.Point(10, 20);
            this.lblJogRelative.Name = "lblJogRelative";
            this.lblJogRelative.Size = new System.Drawing.Size(119, 13);
            this.lblJogRelative.TabIndex = 18;
            this.lblJogRelative.Text = "Relative Jog Distances:";
            // 
            // lblJogToPoint
            // 
            this.lblJogToPoint.AutoSize = true;
            this.lblJogToPoint.Location = new System.Drawing.Point(10, 57);
            this.lblJogToPoint.Name = "lblJogToPoint";
            this.lblJogToPoint.Size = new System.Drawing.Size(125, 13);
            this.lblJogToPoint.TabIndex = 19;
            this.lblJogToPoint.Text = "Jog to Point Coordinates:";
            // 
            // jogRelativeX
            // 
            this.jogRelativeX.Location = new System.Drawing.Point(154, 17);
            this.jogRelativeX.Name = "jogRelativeX";
            this.jogRelativeX.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeX.TabIndex = 20;
            this.jogRelativeX.Text = "0";
            // 
            // jogRelativeY
            // 
            this.jogRelativeY.Location = new System.Drawing.Point(235, 17);
            this.jogRelativeY.Name = "jogRelativeY";
            this.jogRelativeY.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeY.TabIndex = 21;
            this.jogRelativeY.Text = "0";
            // 
            // jogRelativeZ
            // 
            this.jogRelativeZ.Location = new System.Drawing.Point(315, 17);
            this.jogRelativeZ.Name = "jogRelativeZ";
            this.jogRelativeZ.Size = new System.Drawing.Size(54, 20);
            this.jogRelativeZ.TabIndex = 22;
            this.jogRelativeZ.Text = "0";
            // 
            // lblRelativeX
            // 
            this.lblRelativeX.AutoSize = true;
            this.lblRelativeX.Location = new System.Drawing.Point(135, 20);
            this.lblRelativeX.Name = "lblRelativeX";
            this.lblRelativeX.Size = new System.Drawing.Size(14, 13);
            this.lblRelativeX.TabIndex = 23;
            this.lblRelativeX.Text = "X";
            // 
            // lblRelativeY
            // 
            this.lblRelativeY.AutoSize = true;
            this.lblRelativeY.Location = new System.Drawing.Point(214, 20);
            this.lblRelativeY.Name = "lblRelativeY";
            this.lblRelativeY.Size = new System.Drawing.Size(14, 13);
            this.lblRelativeY.TabIndex = 24;
            this.lblRelativeY.Text = "Y";
            // 
            // lblRelativeZ
            // 
            this.lblRelativeZ.AutoSize = true;
            this.lblRelativeZ.Location = new System.Drawing.Point(295, 20);
            this.lblRelativeZ.Name = "lblRelativeZ";
            this.lblRelativeZ.Size = new System.Drawing.Size(14, 13);
            this.lblRelativeZ.TabIndex = 25;
            this.lblRelativeZ.Text = "Z";
            // 
            // lblPointZ
            // 
            this.lblPointZ.AutoSize = true;
            this.lblPointZ.Location = new System.Drawing.Point(295, 57);
            this.lblPointZ.Name = "lblPointZ";
            this.lblPointZ.Size = new System.Drawing.Size(14, 13);
            this.lblPointZ.TabIndex = 31;
            this.lblPointZ.Text = "Z";
            // 
            // lblPointY
            // 
            this.lblPointY.AutoSize = true;
            this.lblPointY.Location = new System.Drawing.Point(214, 57);
            this.lblPointY.Name = "lblPointY";
            this.lblPointY.Size = new System.Drawing.Size(14, 13);
            this.lblPointY.TabIndex = 30;
            this.lblPointY.Text = "Y";
            // 
            // lblPointX
            // 
            this.lblPointX.AutoSize = true;
            this.lblPointX.Location = new System.Drawing.Point(135, 58);
            this.lblPointX.Name = "lblPointX";
            this.lblPointX.Size = new System.Drawing.Size(14, 13);
            this.lblPointX.TabIndex = 29;
            this.lblPointX.Text = "X";
            // 
            // jogPointZ
            // 
            this.jogPointZ.Location = new System.Drawing.Point(315, 54);
            this.jogPointZ.Name = "jogPointZ";
            this.jogPointZ.Size = new System.Drawing.Size(54, 20);
            this.jogPointZ.TabIndex = 28;
            this.jogPointZ.Text = "0";
            // 
            // jogPointY
            // 
            this.jogPointY.Location = new System.Drawing.Point(235, 54);
            this.jogPointY.Name = "jogPointY";
            this.jogPointY.Size = new System.Drawing.Size(54, 20);
            this.jogPointY.TabIndex = 27;
            this.jogPointY.Text = "0";
            // 
            // jogPointX
            // 
            this.jogPointX.Location = new System.Drawing.Point(154, 54);
            this.jogPointX.Name = "jogPointX";
            this.jogPointX.Size = new System.Drawing.Size(54, 20);
            this.jogPointX.TabIndex = 26;
            this.jogPointX.Text = "0";
            // 
            // ToolheadXLimit
            // 
            this.ToolheadXLimit.LargeChange = 75;
            this.ToolheadXLimit.Location = new System.Drawing.Point(14, 250);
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
            this.lblLimitX.Location = new System.Drawing.Point(679, 250);
            this.lblLimitX.Name = "lblLimitX";
            this.lblLimitX.Size = new System.Drawing.Size(31, 13);
            this.lblLimitX.TabIndex = 33;
            this.lblLimitX.Text = "Limit:";
            // 
            // LimitValue
            // 
            this.LimitValue.AutoSize = true;
            this.LimitValue.Location = new System.Drawing.Point(708, 250);
            this.LimitValue.Name = "LimitValue";
            this.LimitValue.Size = new System.Drawing.Size(41, 13);
            this.LimitValue.TabIndex = 34;
            this.LimitValue.Text = "Default";
            // 
            // debugText
            // 
            this.debugText.Location = new System.Drawing.Point(12, 295);
            this.debugText.Multiline = true;
            this.debugText.Name = "debugText";
            this.debugText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.debugText.Size = new System.Drawing.Size(734, 261);
            this.debugText.TabIndex = 13;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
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
            this.toolStripStatusLabel2,
            this.E0Val,
            this.lblT0,
            this.T0Val,
            this.lbTouch0,
            this.Touch0Val,
            this.toolStripStatusLabel1,
            this.lbCalVal,
            this.lblBedTemp,
            this.lblBedTempVal});
            this.statusStrip1.Location = new System.Drawing.Point(0, 555);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 14, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1517, 54);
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
            this.T0.Size = new System.Drawing.Size(22, 49);
            this.T0.Text = "T0";
            // 
            // lblX0
            // 
            this.lblX0.AutoSize = false;
            this.lblX0.Name = "lblX0";
            this.lblX0.Size = new System.Drawing.Size(32, 49);
            this.lblX0.Text = "X:";
            // 
            // X0Val
            // 
            this.X0Val.AutoSize = false;
            this.X0Val.Name = "X0Val";
            this.X0Val.Size = new System.Drawing.Size(50, 49);
            this.X0Val.Text = "0";
            this.X0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbX0Home
            // 
            this.lbX0Home.AutoSize = false;
            this.lbX0Home.Name = "lbX0Home";
            this.lbX0Home.Size = new System.Drawing.Size(140, 49);
            this.lbX0Home.Text = "Home: OFF";
            // 
            // lblY0
            // 
            this.lblY0.AutoSize = false;
            this.lblY0.Name = "lblY0";
            this.lblY0.Size = new System.Drawing.Size(32, 49);
            this.lblY0.Text = "Y:";
            // 
            // Y0Val
            // 
            this.Y0Val.AutoSize = false;
            this.Y0Val.Name = "Y0Val";
            this.Y0Val.Size = new System.Drawing.Size(50, 49);
            this.Y0Val.Text = "0";
            this.Y0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbY0Home
            // 
            this.lbY0Home.AutoSize = false;
            this.lbY0Home.Name = "lbY0Home";
            this.lbY0Home.Size = new System.Drawing.Size(140, 49);
            this.lbY0Home.Text = "Home: OFF";
            // 
            // lblZ0
            // 
            this.lblZ0.AutoSize = false;
            this.lblZ0.Name = "lblZ0";
            this.lblZ0.Size = new System.Drawing.Size(32, 49);
            this.lblZ0.Text = "Z:";
            // 
            // Z0Val
            // 
            this.Z0Val.AutoSize = false;
            this.Z0Val.Name = "Z0Val";
            this.Z0Val.Size = new System.Drawing.Size(50, 49);
            this.Z0Val.Text = "0";
            this.Z0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbZ1Home
            // 
            this.lbZ1Home.AutoSize = false;
            this.lbZ1Home.Name = "lbZ1Home";
            this.lbZ1Home.Size = new System.Drawing.Size(140, 49);
            this.lbZ1Home.Text = "Home: OFF";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(16, 49);
            this.toolStripStatusLabel2.Text = "E:";
            // 
            // E0Val
            // 
            this.E0Val.AutoSize = false;
            this.E0Val.Name = "E0Val";
            this.E0Val.Size = new System.Drawing.Size(100, 49);
            this.E0Val.Text = "0";
            this.E0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblT0
            // 
            this.lblT0.Name = "lblT0";
            this.lblT0.Size = new System.Drawing.Size(16, 49);
            this.lblT0.Text = "T:";
            // 
            // T0Val
            // 
            this.T0Val.AutoSize = false;
            this.T0Val.Name = "T0Val";
            this.T0Val.Size = new System.Drawing.Size(120, 49);
            // 
            // lbTouch0
            // 
            this.lbTouch0.Name = "lbTouch0";
            this.lbTouch0.Size = new System.Drawing.Size(39, 49);
            this.lbTouch0.Text = "Touch";
            // 
            // Touch0Val
            // 
            this.Touch0Val.AutoSize = false;
            this.Touch0Val.Name = "Touch0Val";
            this.Touch0Val.Size = new System.Drawing.Size(50, 49);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(65, 49);
            this.toolStripStatusLabel1.Text = "Calibration";
            // 
            // lbCalVal
            // 
            this.lbCalVal.AutoSize = false;
            this.lbCalVal.Name = "lbCalVal";
            this.lbCalVal.Size = new System.Drawing.Size(110, 49);
            // 
            // lblBedTemp
            // 
            this.lblBedTemp.Name = "lblBedTemp";
            this.lblBedTemp.Size = new System.Drawing.Size(62, 49);
            this.lblBedTemp.Text = "Bed Temp:";
            // 
            // lblBedTempVal
            // 
            this.lblBedTempVal.AutoSize = false;
            this.lblBedTempVal.Name = "lblBedTempVal";
            this.lblBedTempVal.Size = new System.Drawing.Size(80, 49);
            // 
            // btnAbort
            // 
            this.btnAbort.BackColor = System.Drawing.Color.Red;
            this.btnAbort.Location = new System.Drawing.Point(12, 202);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(262, 45);
            this.btnAbort.TabIndex = 36;
            this.btnAbort.Text = "ABORT";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // btnAutoBedLevel
            // 
            this.btnAutoBedLevel.Location = new System.Drawing.Point(12, 107);
            this.btnAutoBedLevel.Name = "btnAutoBedLevel";
            this.btnAutoBedLevel.Size = new System.Drawing.Size(128, 45);
            this.btnAutoBedLevel.TabIndex = 37;
            this.btnAutoBedLevel.Text = "Auto Bed Level";
            this.btnAutoBedLevel.UseVisualStyleBackColor = true;
            this.btnAutoBedLevel.Click += new System.EventHandler(this.btnAutoBedLevel_Click);
            // 
            // lblRetract
            // 
            this.lblRetract.AutoSize = true;
            this.lblRetract.Location = new System.Drawing.Point(607, 64);
            this.lblRetract.Name = "lblRetract";
            this.lblRetract.Size = new System.Drawing.Size(42, 13);
            this.lblRetract.TabIndex = 38;
            this.lblRetract.Text = "Retract";
            // 
            // btnRetract
            // 
            this.btnRetract.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnRetract.Location = new System.Drawing.Point(598, 80);
            this.btnRetract.Name = "btnRetract";
            this.btnRetract.Size = new System.Drawing.Size(62, 49);
            this.btnRetract.TabIndex = 39;
            this.btnRetract.UseVisualStyleBackColor = true;
            this.btnRetract.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseDown);
            this.btnRetract.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseUp);
            // 
            // btnExtrude
            // 
            this.btnExtrude.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnExtrude.Location = new System.Drawing.Point(679, 80);
            this.btnExtrude.Name = "btnExtrude";
            this.btnExtrude.Size = new System.Drawing.Size(62, 49);
            this.btnExtrude.TabIndex = 40;
            this.btnExtrude.UseVisualStyleBackColor = true;
            this.btnExtrude.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseDown);
            this.btnExtrude.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseUp);
            // 
            // lblExtrude
            // 
            this.lblExtrude.AutoSize = true;
            this.lblExtrude.Location = new System.Drawing.Point(688, 64);
            this.lblExtrude.Name = "lblExtrude";
            this.lblExtrude.Size = new System.Drawing.Size(43, 13);
            this.lblExtrude.TabIndex = 41;
            this.lblExtrude.Text = "Extrude";
            // 
            // lblExtrusionSpeed
            // 
            this.lblExtrusionSpeed.AutoSize = true;
            this.lblExtrusionSpeed.Location = new System.Drawing.Point(476, 64);
            this.lblExtrusionSpeed.Name = "lblExtrusionSpeed";
            this.lblExtrusionSpeed.Size = new System.Drawing.Size(87, 13);
            this.lblExtrusionSpeed.TabIndex = 42;
            this.lblExtrusionSpeed.Text = "Extrusion Speed:";
            // 
            // extruderUpDown
            // 
            this.extruderUpDown.Location = new System.Drawing.Point(478, 80);
            this.extruderUpDown.Maximum = new decimal(new int[] {
            110,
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
            this.btnResetLimit.Location = new System.Drawing.Point(680, 266);
            this.btnResetLimit.Name = "btnResetLimit";
            this.btnResetLimit.Size = new System.Drawing.Size(67, 23);
            this.btnResetLimit.TabIndex = 44;
            this.btnResetLimit.Text = "Reset Limit";
            this.btnResetLimit.UseVisualStyleBackColor = true;
            this.btnResetLimit.Click += new System.EventHandler(this.btnResetLimit_Click);
            // 
            // BtnReset
            // 
            this.BtnReset.Location = new System.Drawing.Point(147, 154);
            this.BtnReset.Name = "BtnReset";
            this.BtnReset.Size = new System.Drawing.Size(127, 45);
            this.BtnReset.TabIndex = 45;
            this.BtnReset.Text = "Release Abort Latch";
            this.BtnReset.UseVisualStyleBackColor = true;
            this.BtnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // btnRecover
            // 
            this.btnRecover.Location = new System.Drawing.Point(40, 20);
            this.btnRecover.Name = "btnRecover";
            this.btnRecover.Size = new System.Drawing.Size(94, 23);
            this.btnRecover.TabIndex = 46;
            this.btnRecover.Text = "Recover HSE";
            this.btnRecover.UseVisualStyleBackColor = true;
            this.btnRecover.Click += new System.EventHandler(this.btnRecover_Click);
            // 
            // btnStartTouch
            // 
            this.btnStartTouch.Location = new System.Drawing.Point(40, 188);
            this.btnStartTouch.Name = "btnStartTouch";
            this.btnStartTouch.Size = new System.Drawing.Size(94, 23);
            this.btnStartTouch.TabIndex = 47;
            this.btnStartTouch.Text = "Start Touch";
            this.btnStartTouch.UseVisualStyleBackColor = true;
            this.btnStartTouch.Click += new System.EventHandler(this.btnStartTouch_Click);
            // 
            // btnResetUP
            // 
            this.btnResetUP.Location = new System.Drawing.Point(40, 104);
            this.btnResetUP.Name = "btnResetUP";
            this.btnResetUP.Size = new System.Drawing.Size(94, 23);
            this.btnResetUP.TabIndex = 48;
            this.btnResetUP.Text = "Reset UP";
            this.btnResetUP.UseVisualStyleBackColor = true;
            this.btnResetUP.Click += new System.EventHandler(this.btnResetUP_Click);
            // 
            // tbZJogSpeed
            // 
            this.tbZJogSpeed.Location = new System.Drawing.Point(622, 18);
            this.tbZJogSpeed.Name = "tbZJogSpeed";
            this.tbZJogSpeed.Size = new System.Drawing.Size(54, 20);
            this.tbZJogSpeed.TabIndex = 56;
            this.tbZJogSpeed.Text = "30";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(545, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 13);
            this.label4.TabIndex = 57;
            this.label4.Text = "Z JogSpeed";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(545, 58);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 59;
            this.label5.Text = "XY JogSpeed";
            // 
            // tbXYJogSpeed
            // 
            this.tbXYJogSpeed.Location = new System.Drawing.Point(622, 55);
            this.tbXYJogSpeed.Name = "tbXYJogSpeed";
            this.tbXYJogSpeed.Size = new System.Drawing.Size(54, 20);
            this.tbXYJogSpeed.TabIndex = 58;
            this.tbXYJogSpeed.Text = "50";
            // 
            // btnDownFirstLayer
            // 
            this.btnDownFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnDownFirstLayer.Location = new System.Drawing.Point(128, 34);
            this.btnDownFirstLayer.Name = "btnDownFirstLayer";
            this.btnDownFirstLayer.Size = new System.Drawing.Size(22, 16);
            this.btnDownFirstLayer.TabIndex = 61;
            this.btnDownFirstLayer.UseVisualStyleBackColor = true;
            this.btnDownFirstLayer.Click += new System.EventHandler(this.btnDownFirstLayer_Click);
            // 
            // btnUpFirstLayer
            // 
            this.btnUpFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnUpFirstLayer.Location = new System.Drawing.Point(37, 34);
            this.btnUpFirstLayer.Name = "btnUpFirstLayer";
            this.btnUpFirstLayer.Size = new System.Drawing.Size(22, 16);
            this.btnUpFirstLayer.TabIndex = 60;
            this.btnUpFirstLayer.UseVisualStyleBackColor = true;
            this.btnUpFirstLayer.Click += new System.EventHandler(this.btnUpFirstLayer_Click);
            // 
            // numUDfirstLayer
            // 
            this.numUDfirstLayer.DecimalPlaces = 2;
            this.numUDfirstLayer.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numUDfirstLayer.Location = new System.Drawing.Point(65, 33);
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
            this.label6.Location = new System.Drawing.Point(28, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 13);
            this.label6.TabIndex = 63;
            this.label6.Text = "Thinner";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(118, 18);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 13);
            this.label7.TabIndex = 64;
            this.label7.Text = "Thicker";
            // 
            // btnBedLevel
            // 
            this.btnBedLevel.Location = new System.Drawing.Point(1341, 110);
            this.btnBedLevel.Name = "btnBedLevel";
            this.btnBedLevel.Size = new System.Drawing.Size(144, 24);
            this.btnBedLevel.TabIndex = 79;
            this.btnBedLevel.Text = "Manual Bed Level";
            this.btnBedLevel.UseVisualStyleBackColor = true;
            this.btnBedLevel.Click += new System.EventHandler(this.btnBedLevel_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnForceZPos);
            this.groupBox3.Controls.Add(this.nupForceZPosition);
            this.groupBox3.Controls.Add(this.lbTotalAdjustment);
            this.groupBox3.Controls.Add(this.label37);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.numUDfirstLayer);
            this.groupBox3.Controls.Add(this.btnDownFirstLayer);
            this.groupBox3.Controls.Add(this.btnUpFirstLayer);
            this.groupBox3.Location = new System.Drawing.Point(986, 18);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(171, 117);
            this.groupBox3.TabIndex = 75;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Bed Adjustment";
            // 
            // btnForceZPos
            // 
            this.btnForceZPos.Location = new System.Drawing.Point(71, 88);
            this.btnForceZPos.Name = "btnForceZPos";
            this.btnForceZPos.Size = new System.Drawing.Size(90, 23);
            this.btnForceZPos.TabIndex = 99;
            this.btnForceZPos.Text = "Force Z Pos";
            this.btnForceZPos.UseVisualStyleBackColor = true;
            this.btnForceZPos.Click += new System.EventHandler(this.btnForceZPos_Click);
            // 
            // nupForceZPosition
            // 
            this.nupForceZPosition.DecimalPlaces = 2;
            this.nupForceZPosition.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.nupForceZPosition.Location = new System.Drawing.Point(8, 89);
            this.nupForceZPosition.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupForceZPosition.Name = "nupForceZPosition";
            this.nupForceZPosition.Size = new System.Drawing.Size(57, 20);
            this.nupForceZPosition.TabIndex = 85;
            this.nupForceZPosition.Value = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            // 
            // lbTotalAdjustment
            // 
            this.lbTotalAdjustment.AutoSize = true;
            this.lbTotalAdjustment.Location = new System.Drawing.Point(118, 62);
            this.lbTotalAdjustment.Name = "lbTotalAdjustment";
            this.lbTotalAdjustment.Size = new System.Drawing.Size(13, 13);
            this.lbTotalAdjustment.TabIndex = 84;
            this.lbTotalAdjustment.Text = "0";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(46, 62);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(66, 13);
            this.label37.TabIndex = 83;
            this.label37.Text = "Total Adjust:";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnPark);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.tbXYJogSpeed);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.tbZJogSpeed);
            this.groupBox4.Controls.Add(this.lblPointZ);
            this.groupBox4.Controls.Add(this.lblPointY);
            this.groupBox4.Controls.Add(this.lblPointX);
            this.groupBox4.Controls.Add(this.jogPointZ);
            this.groupBox4.Controls.Add(this.jogPointY);
            this.groupBox4.Controls.Add(this.jogPointX);
            this.groupBox4.Controls.Add(this.lblRelativeZ);
            this.groupBox4.Controls.Add(this.lblRelativeY);
            this.groupBox4.Controls.Add(this.lblRelativeX);
            this.groupBox4.Controls.Add(this.jogRelativeZ);
            this.groupBox4.Controls.Add(this.jogRelativeY);
            this.groupBox4.Controls.Add(this.jogRelativeX);
            this.groupBox4.Controls.Add(this.lblJogToPoint);
            this.groupBox4.Controls.Add(this.lblJogRelative);
            this.groupBox4.Controls.Add(this.btnJogToPoint);
            this.groupBox4.Controls.Add(this.btnJogRelative);
            this.groupBox4.Location = new System.Drawing.Point(290, 160);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(688, 87);
            this.groupBox4.TabIndex = 76;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Jog Controls";
            // 
            // btnPark
            // 
            this.btnPark.Location = new System.Drawing.Point(464, 15);
            this.btnPark.Name = "btnPark";
            this.btnPark.Size = new System.Drawing.Size(75, 60);
            this.btnPark.TabIndex = 60;
            this.btnPark.Text = "Park";
            this.btnPark.UseVisualStyleBackColor = true;
            this.btnPark.Click += new System.EventHandler(this.btnPark_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btnCommutateAxes);
            this.groupBox5.Controls.Add(this.btnConnectAxes);
            this.groupBox5.Controls.Add(this.btnCheckSystem);
            this.groupBox5.Controls.Add(this.btnPrepareMachine);
            this.groupBox5.Controls.Add(this.btnResetUP);
            this.groupBox5.Controls.Add(this.btnStartTouch);
            this.groupBox5.Controls.Add(this.btnRecover);
            this.groupBox5.Location = new System.Drawing.Point(986, 140);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(171, 219);
            this.groupBox5.TabIndex = 77;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Utilities";
            // 
            // btnCommutateAxes
            // 
            this.btnCommutateAxes.Location = new System.Drawing.Point(40, 160);
            this.btnCommutateAxes.Name = "btnCommutateAxes";
            this.btnCommutateAxes.Size = new System.Drawing.Size(94, 23);
            this.btnCommutateAxes.TabIndex = 52;
            this.btnCommutateAxes.Text = "Phase XY Axes";
            this.btnCommutateAxes.UseVisualStyleBackColor = true;
            this.btnCommutateAxes.Click += new System.EventHandler(this.btnCommutateAxes_Click);
            // 
            // btnConnectAxes
            // 
            this.btnConnectAxes.Location = new System.Drawing.Point(40, 132);
            this.btnConnectAxes.Name = "btnConnectAxes";
            this.btnConnectAxes.Size = new System.Drawing.Size(94, 23);
            this.btnConnectAxes.TabIndex = 51;
            this.btnConnectAxes.Text = "Connect Axes";
            this.btnConnectAxes.UseVisualStyleBackColor = true;
            this.btnConnectAxes.Click += new System.EventHandler(this.btnConnectAxes_Click);
            // 
            // btnCheckSystem
            // 
            this.btnCheckSystem.Location = new System.Drawing.Point(40, 48);
            this.btnCheckSystem.Name = "btnCheckSystem";
            this.btnCheckSystem.Size = new System.Drawing.Size(94, 23);
            this.btnCheckSystem.TabIndex = 50;
            this.btnCheckSystem.Text = "CheckSystem";
            this.btnCheckSystem.UseVisualStyleBackColor = true;
            this.btnCheckSystem.Click += new System.EventHandler(this.btnCheckSystem_Click);
            // 
            // btnPrepareMachine
            // 
            this.btnPrepareMachine.Location = new System.Drawing.Point(40, 76);
            this.btnPrepareMachine.Name = "btnPrepareMachine";
            this.btnPrepareMachine.Size = new System.Drawing.Size(94, 23);
            this.btnPrepareMachine.TabIndex = 49;
            this.btnPrepareMachine.Text = "PrepareMachine";
            this.btnPrepareMachine.UseVisualStyleBackColor = true;
            this.btnPrepareMachine.Click += new System.EventHandler(this.btnPrepareMachine_Click);
            // 
            // btnOpenLatestDataLog
            // 
            this.btnOpenLatestDataLog.Location = new System.Drawing.Point(41, 69);
            this.btnOpenLatestDataLog.Name = "btnOpenLatestDataLog";
            this.btnOpenLatestDataLog.Size = new System.Drawing.Size(94, 23);
            this.btnOpenLatestDataLog.TabIndex = 53;
            this.btnOpenLatestDataLog.Text = "OpenLatestDataLog";
            this.btnOpenLatestDataLog.UseVisualStyleBackColor = true;
            this.btnOpenLatestDataLog.Click += new System.EventHandler(this.btnOpenLatestDataLog_Click);
            // 
            // btnStopDataLogging
            // 
            this.btnStopDataLogging.Location = new System.Drawing.Point(41, 44);
            this.btnStopDataLogging.Name = "btnStopDataLogging";
            this.btnStopDataLogging.Size = new System.Drawing.Size(94, 23);
            this.btnStopDataLogging.TabIndex = 52;
            this.btnStopDataLogging.Text = "StopDataLogging";
            this.btnStopDataLogging.UseVisualStyleBackColor = true;
            this.btnStopDataLogging.Click += new System.EventHandler(this.btnStopDataLogging_Click);
            // 
            // btnStartDataLogging
            // 
            this.btnStartDataLogging.Location = new System.Drawing.Point(41, 18);
            this.btnStartDataLogging.Name = "btnStartDataLogging";
            this.btnStartDataLogging.Size = new System.Drawing.Size(94, 23);
            this.btnStartDataLogging.TabIndex = 51;
            this.btnStartDataLogging.Text = "StartDataLogging";
            this.btnStartDataLogging.UseVisualStyleBackColor = true;
            this.btnStartDataLogging.Click += new System.EventHandler(this.btnStartDataLogging_Click);
            // 
            // statusStripWorker
            // 
            this.statusStripWorker.WorkerReportsProgress = true;
            this.statusStripWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.MonProc);
            this.statusStripWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.updateStatusBar);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.cbAutoStartStop);
            this.groupBox6.Controls.Add(this.btnOpenLatestDataLog);
            this.groupBox6.Controls.Add(this.btnStopDataLogging);
            this.groupBox6.Controls.Add(this.btnStartDataLogging);
            this.groupBox6.Location = new System.Drawing.Point(1162, 18);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(173, 117);
            this.groupBox6.TabIndex = 78;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Data Logging";
            // 
            // cbAutoStartStop
            // 
            this.cbAutoStartStop.AutoSize = true;
            this.cbAutoStartStop.Checked = true;
            this.cbAutoStartStop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbAutoStartStop.Location = new System.Drawing.Point(41, 94);
            this.cbAutoStartStop.Name = "cbAutoStartStop";
            this.cbAutoStartStop.Size = new System.Drawing.Size(100, 17);
            this.cbAutoStartStop.TabIndex = 54;
            this.cbAutoStartStop.Text = "Auto Start/Stop";
            this.cbAutoStartStop.UseVisualStyleBackColor = true;
            // 
            // btnStopCNC
            // 
            this.btnStopCNC.Location = new System.Drawing.Point(36, 17);
            this.btnStopCNC.Name = "btnStopCNC";
            this.btnStopCNC.Size = new System.Drawing.Size(94, 23);
            this.btnStopCNC.TabIndex = 51;
            this.btnStopCNC.Text = "Stop";
            this.btnStopCNC.UseVisualStyleBackColor = true;
            this.btnStopCNC.Click += new System.EventHandler(this.btnStopCNC_Click);
            // 
            // btnPauseCNC
            // 
            this.btnPauseCNC.Location = new System.Drawing.Point(36, 46);
            this.btnPauseCNC.Name = "btnPauseCNC";
            this.btnPauseCNC.Size = new System.Drawing.Size(94, 23);
            this.btnPauseCNC.TabIndex = 79;
            this.btnPauseCNC.Text = "Pause";
            this.btnPauseCNC.UseVisualStyleBackColor = true;
            this.btnPauseCNC.Click += new System.EventHandler(this.btnPauseCNC_Click);
            // 
            // btnResumeCNC
            // 
            this.btnResumeCNC.Location = new System.Drawing.Point(36, 75);
            this.btnResumeCNC.Name = "btnResumeCNC";
            this.btnResumeCNC.Size = new System.Drawing.Size(94, 23);
            this.btnResumeCNC.TabIndex = 80;
            this.btnResumeCNC.Text = "Resume";
            this.btnResumeCNC.UseVisualStyleBackColor = true;
            this.btnResumeCNC.Click += new System.EventHandler(this.btnResumeCNC_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(303, 63);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 13);
            this.label9.TabIndex = 81;
            this.label9.Text = "Feedrate:";
            // 
            // lbFeedrate
            // 
            this.lbFeedrate.AutoSize = true;
            this.lbFeedrate.Location = new System.Drawing.Point(362, 63);
            this.lbFeedrate.Name = "lbFeedrate";
            this.lbFeedrate.Size = new System.Drawing.Size(13, 13);
            this.lbFeedrate.TabIndex = 82;
            this.lbFeedrate.Text = "0";
            // 
            // tbFeedrateOverride
            // 
            this.tbFeedrateOverride.LargeChange = 20;
            this.tbFeedrateOverride.Location = new System.Drawing.Point(298, 101);
            this.tbFeedrateOverride.Maximum = 200;
            this.tbFeedrateOverride.Minimum = 10;
            this.tbFeedrateOverride.Name = "tbFeedrateOverride";
            this.tbFeedrateOverride.Size = new System.Drawing.Size(129, 45);
            this.tbFeedrateOverride.TabIndex = 83;
            this.tbFeedrateOverride.TickFrequency = 10;
            this.tbFeedrateOverride.Value = 100;
            this.tbFeedrateOverride.Scroll += new System.EventHandler(this.tbFeedrateOverride_Scroll);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(303, 82);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 13);
            this.label10.TabIndex = 84;
            this.label10.Text = "Override:";
            // 
            // lbFeedrateOverride
            // 
            this.lbFeedrateOverride.AutoSize = true;
            this.lbFeedrateOverride.Location = new System.Drawing.Point(362, 81);
            this.lbFeedrateOverride.Name = "lbFeedrateOverride";
            this.lbFeedrateOverride.Size = new System.Drawing.Size(13, 13);
            this.lbFeedrateOverride.TabIndex = 85;
            this.lbFeedrateOverride.Text = "0";
            // 
            // btnDoStep
            // 
            this.btnDoStep.Location = new System.Drawing.Point(7, 105);
            this.btnDoStep.Name = "btnDoStep";
            this.btnDoStep.Size = new System.Drawing.Size(58, 23);
            this.btnDoStep.TabIndex = 86;
            this.btnDoStep.Text = "Do Step";
            this.btnDoStep.UseVisualStyleBackColor = true;
            this.btnDoStep.Click += new System.EventHandler(this.btnDoStep_Click);
            // 
            // cbStepMode
            // 
            this.cbStepMode.AutoSize = true;
            this.cbStepMode.Location = new System.Drawing.Point(72, 108);
            this.cbStepMode.Name = "cbStepMode";
            this.cbStepMode.Size = new System.Drawing.Size(78, 17);
            this.cbStepMode.TabIndex = 87;
            this.cbStepMode.Text = "Step Mode";
            this.cbStepMode.UseVisualStyleBackColor = true;
            this.cbStepMode.CheckedChanged += new System.EventHandler(this.cbStepMode_CheckedChanged);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.buttonHelp);
            this.groupBox7.Controls.Add(this.cbStepMode);
            this.groupBox7.Controls.Add(this.btnDoStep);
            this.groupBox7.Controls.Add(this.btnResumeCNC);
            this.groupBox7.Controls.Add(this.btnPauseCNC);
            this.groupBox7.Controls.Add(this.btnStopCNC);
            this.groupBox7.Location = new System.Drawing.Point(1162, 140);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(168, 219);
            this.groupBox7.TabIndex = 88;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "CNC controls";
            // 
            // buttonHelp
            // 
            this.buttonHelp.Location = new System.Drawing.Point(7, 155);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(161, 45);
            this.buttonHelp.TabIndex = 103;
            this.buttonHelp.Text = "Help";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.lbLaserOverride);
            this.groupBox8.Controls.Add(this.tbarLaserOverride);
            this.groupBox8.Controls.Add(this.label31);
            this.groupBox8.Controls.Add(this.label11);
            this.groupBox8.Controls.Add(this.lbVolts);
            this.groupBox8.Controls.Add(this.label3);
            this.groupBox8.Controls.Add(this.nudTestTime);
            this.groupBox8.Controls.Add(this.lbWarningStatus);
            this.groupBox8.Controls.Add(this.label13);
            this.groupBox8.Controls.Add(this.lbLaserStatus);
            this.groupBox8.Controls.Add(this.label8);
            this.groupBox8.Controls.Add(this.label1);
            this.groupBox8.Controls.Add(this.lbLaserErrorSignal);
            this.groupBox8.Controls.Add(this.cbLaserAiming);
            this.groupBox8.Controls.Add(this.label2);
            this.groupBox8.Controls.Add(this.lbLaserPower);
            this.groupBox8.Controls.Add(this.btnStartLaser);
            this.groupBox8.Controls.Add(this.tbLaserPower);
            this.groupBox8.Controls.Add(this.cbEnableLaser);
            this.groupBox8.Controls.Add(this.cbBVLights);
            this.groupBox8.Controls.Add(this.cbArgonValve);
            this.groupBox8.Controls.Add(this.label14);
            this.groupBox8.Controls.Add(this.lbRelay);
            this.groupBox8.Controls.Add(this.btnCloseRelay);
            this.groupBox8.Location = new System.Drawing.Point(758, 250);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(220, 344);
            this.groupBox8.TabIndex = 89;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Peripherals";
            // 
            // lbLaserOverride
            // 
            this.lbLaserOverride.AutoSize = true;
            this.lbLaserOverride.Location = new System.Drawing.Point(199, 267);
            this.lbLaserOverride.Name = "lbLaserOverride";
            this.lbLaserOverride.Size = new System.Drawing.Size(25, 13);
            this.lbLaserOverride.TabIndex = 114;
            this.lbLaserOverride.Text = "100";
            // 
            // tbarLaserOverride
            // 
            this.tbarLaserOverride.LargeChange = 20;
            this.tbarLaserOverride.Location = new System.Drawing.Point(13, 291);
            this.tbarLaserOverride.Maximum = 200;
            this.tbarLaserOverride.Minimum = 10;
            this.tbarLaserOverride.Name = "tbarLaserOverride";
            this.tbarLaserOverride.Size = new System.Drawing.Size(193, 45);
            this.tbarLaserOverride.TabIndex = 113;
            this.tbarLaserOverride.TickFrequency = 10;
            this.tbarLaserOverride.Value = 100;
            this.tbarLaserOverride.Scroll += new System.EventHandler(this.tbarLaserOverride_Scroll);
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(140, 268);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(50, 13);
            this.label31.TabIndex = 113;
            this.label31.Text = "Override:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(181, 211);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(30, 13);
            this.label11.TabIndex = 109;
            this.label11.Text = "Volts";
            // 
            // lbVolts
            // 
            this.lbVolts.AutoSize = true;
            this.lbVolts.Location = new System.Drawing.Point(151, 211);
            this.lbVolts.Name = "lbVolts";
            this.lbVolts.Size = new System.Drawing.Size(13, 13);
            this.lbVolts.TabIndex = 108;
            this.lbVolts.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(186, 159);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(20, 13);
            this.label3.TabIndex = 98;
            this.label3.Text = "ms";
            // 
            // nudTestTime
            // 
            this.nudTestTime.Location = new System.Drawing.Point(95, 159);
            this.nudTestTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudTestTime.Name = "nudTestTime";
            this.nudTestTime.Size = new System.Drawing.Size(82, 20);
            this.nudTestTime.TabIndex = 98;
            this.nudTestTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lbWarningStatus
            // 
            this.lbWarningStatus.AutoSize = true;
            this.lbWarningStatus.Location = new System.Drawing.Point(93, 268);
            this.lbWarningStatus.Name = "lbWarningStatus";
            this.lbWarningStatus.Size = new System.Drawing.Size(29, 13);
            this.lbWarningStatus.TabIndex = 107;
            this.lbWarningStatus.Text = "True";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(10, 268);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(79, 13);
            this.label13.TabIndex = 106;
            this.label13.Text = "Warning Signal";
            // 
            // lbLaserStatus
            // 
            this.lbLaserStatus.AutoSize = true;
            this.lbLaserStatus.Location = new System.Drawing.Point(93, 245);
            this.lbLaserStatus.Name = "lbLaserStatus";
            this.lbLaserStatus.Size = new System.Drawing.Size(23, 13);
            this.lbLaserStatus.TabIndex = 105;
            this.lbLaserStatus.Text = "ON";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 245);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 13);
            this.label8.TabIndex = 104;
            this.label8.Text = "Laser Status";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 225);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 102;
            this.label1.Text = "Error Signal";
            // 
            // lbLaserErrorSignal
            // 
            this.lbLaserErrorSignal.AutoSize = true;
            this.lbLaserErrorSignal.Location = new System.Drawing.Point(93, 225);
            this.lbLaserErrorSignal.Name = "lbLaserErrorSignal";
            this.lbLaserErrorSignal.Size = new System.Drawing.Size(29, 13);
            this.lbLaserErrorSignal.TabIndex = 103;
            this.lbLaserErrorSignal.Text = "True";
            // 
            // cbLaserAiming
            // 
            this.cbLaserAiming.AutoSize = true;
            this.cbLaserAiming.Location = new System.Drawing.Point(104, 128);
            this.cbLaserAiming.Name = "cbLaserAiming";
            this.cbLaserAiming.Size = new System.Drawing.Size(93, 17);
            this.cbLaserAiming.TabIndex = 101;
            this.cbLaserAiming.Text = "Enable Aiming";
            this.cbLaserAiming.UseVisualStyleBackColor = true;
            this.cbLaserAiming.CheckedChanged += new System.EventHandler(this.cbLaserAiming_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(182, 190);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 100;
            this.label2.Text = "Watts";
            // 
            // lbLaserPower
            // 
            this.lbLaserPower.AutoSize = true;
            this.lbLaserPower.Location = new System.Drawing.Point(151, 190);
            this.lbLaserPower.Name = "lbLaserPower";
            this.lbLaserPower.Size = new System.Drawing.Size(13, 13);
            this.lbLaserPower.TabIndex = 98;
            this.lbLaserPower.Text = "0";
            // 
            // btnStartLaser
            // 
            this.btnStartLaser.Location = new System.Drawing.Point(12, 155);
            this.btnStartLaser.Name = "btnStartLaser";
            this.btnStartLaser.Size = new System.Drawing.Size(75, 23);
            this.btnStartLaser.TabIndex = 98;
            this.btnStartLaser.Text = "Test Fire";
            this.btnStartLaser.UseVisualStyleBackColor = true;
            this.btnStartLaser.Click += new System.EventHandler(this.btnStartLaser_Click);
            // 
            // tbLaserPower
            // 
            this.tbLaserPower.Location = new System.Drawing.Point(8, 190);
            this.tbLaserPower.Maximum = 100;
            this.tbLaserPower.Name = "tbLaserPower";
            this.tbLaserPower.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tbLaserPower.Size = new System.Drawing.Size(141, 45);
            this.tbLaserPower.TabIndex = 98;
            this.tbLaserPower.TickFrequency = 10;
            this.tbLaserPower.Scroll += new System.EventHandler(this.tbLaserPower_Scroll);
            // 
            // cbEnableLaser
            // 
            this.cbEnableLaser.AutoSize = true;
            this.cbEnableLaser.Location = new System.Drawing.Point(12, 129);
            this.cbEnableLaser.Name = "cbEnableLaser";
            this.cbEnableLaser.Size = new System.Drawing.Size(88, 17);
            this.cbEnableLaser.TabIndex = 90;
            this.cbEnableLaser.Text = "Enable Laser";
            this.cbEnableLaser.UseVisualStyleBackColor = true;
            this.cbEnableLaser.CheckedChanged += new System.EventHandler(this.cbEnableLaser_CheckedChanged);
            // 
            // cbBVLights
            // 
            this.cbBVLights.AutoSize = true;
            this.cbBVLights.Checked = true;
            this.cbBVLights.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbBVLights.Location = new System.Drawing.Point(111, 62);
            this.cbBVLights.Name = "cbBVLights";
            this.cbBVLights.Size = new System.Drawing.Size(71, 17);
            this.cbBVLights.TabIndex = 89;
            this.cbBVLights.Text = "BV Lights";
            this.cbBVLights.UseVisualStyleBackColor = true;
            this.cbBVLights.CheckedChanged += new System.EventHandler(this.cbBVLights_CheckedChanged);
            // 
            // cbArgonValve
            // 
            this.cbArgonValve.AutoSize = true;
            this.cbArgonValve.Location = new System.Drawing.Point(15, 62);
            this.cbArgonValve.Name = "cbArgonValve";
            this.cbArgonValve.Size = new System.Drawing.Size(84, 17);
            this.cbArgonValve.TabIndex = 88;
            this.cbArgonValve.Text = "Argon Valve";
            this.cbArgonValve.UseVisualStyleBackColor = true;
            this.cbArgonValve.CheckedChanged += new System.EventHandler(this.cbArgonValve_CheckedChange);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(104, 32);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(70, 13);
            this.label14.TabIndex = 79;
            this.label14.Text = "Safety Status";
            // 
            // lbRelay
            // 
            this.lbRelay.AutoSize = true;
            this.lbRelay.Location = new System.Drawing.Point(180, 32);
            this.lbRelay.Name = "lbRelay";
            this.lbRelay.Size = new System.Drawing.Size(22, 13);
            this.lbRelay.TabIndex = 79;
            this.lbRelay.Text = "OK";
            // 
            // btnCloseRelay
            // 
            this.btnCloseRelay.Location = new System.Drawing.Point(6, 27);
            this.btnCloseRelay.Name = "btnCloseRelay";
            this.btnCloseRelay.Size = new System.Drawing.Size(94, 23);
            this.btnCloseRelay.TabIndex = 51;
            this.btnCloseRelay.Text = "Close Relay";
            this.btnCloseRelay.UseVisualStyleBackColor = true;
            this.btnCloseRelay.Click += new System.EventHandler(this.btnCloseRelay_Click);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(105, 61);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(47, 13);
            this.label22.TabIndex = 69;
            this.label22.Text = "Samples";
            // 
            // tbCalSamples
            // 
            this.tbCalSamples.Location = new System.Drawing.Point(158, 58);
            this.tbCalSamples.Name = "tbCalSamples";
            this.tbCalSamples.Size = new System.Drawing.Size(54, 20);
            this.tbCalSamples.TabIndex = 68;
            this.tbCalSamples.Text = "3";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(230, 61);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(34, 13);
            this.label21.TabIndex = 67;
            this.label21.Text = "Min Z";
            // 
            // tbCalMinZ
            // 
            this.tbCalMinZ.Location = new System.Drawing.Point(268, 58);
            this.tbCalMinZ.Name = "tbCalMinZ";
            this.tbCalMinZ.Size = new System.Drawing.Size(54, 20);
            this.tbCalMinZ.TabIndex = 66;
            this.tbCalMinZ.Text = "-1";
            // 
            // btnStartGridProbe
            // 
            this.btnStartGridProbe.Location = new System.Drawing.Point(9, 84);
            this.btnStartGridProbe.Name = "btnStartGridProbe";
            this.btnStartGridProbe.Size = new System.Drawing.Size(94, 23);
            this.btnStartGridProbe.TabIndex = 65;
            this.btnStartGridProbe.Text = "Start Grid Probe";
            this.btnStartGridProbe.UseVisualStyleBackColor = true;
            this.btnStartGridProbe.Click += new System.EventHandler(this.btnStartGridProbe_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(225, 35);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(39, 13);
            this.label17.TabIndex = 64;
            this.label17.Text = "Y Num";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(225, 9);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(39, 13);
            this.label20.TabIndex = 63;
            this.label20.Text = "X Num";
            // 
            // tbCalGridY
            // 
            this.tbCalGridY.Location = new System.Drawing.Point(268, 32);
            this.tbCalGridY.Name = "tbCalGridY";
            this.tbCalGridY.Size = new System.Drawing.Size(54, 20);
            this.tbCalGridY.TabIndex = 62;
            this.tbCalGridY.Text = "5";
            // 
            // tbCalGridX
            // 
            this.tbCalGridX.Location = new System.Drawing.Point(268, 6);
            this.tbCalGridX.Name = "tbCalGridX";
            this.tbCalGridX.Size = new System.Drawing.Size(54, 20);
            this.tbCalGridX.TabIndex = 61;
            this.tbCalGridX.Text = "5";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(120, 35);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(32, 13);
            this.label18.TabIndex = 60;
            this.label18.Text = "Y Inc";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(120, 9);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(32, 13);
            this.label19.TabIndex = 59;
            this.label19.Text = "X Inc";
            // 
            // tbCalIncY
            // 
            this.tbCalIncY.Location = new System.Drawing.Point(158, 32);
            this.tbCalIncY.Name = "tbCalIncY";
            this.tbCalIncY.Size = new System.Drawing.Size(54, 20);
            this.tbCalIncY.TabIndex = 57;
            this.tbCalIncY.Text = "1.0";
            // 
            // tbCalIncX
            // 
            this.tbCalIncX.Location = new System.Drawing.Point(158, 6);
            this.tbCalIncX.Name = "tbCalIncX";
            this.tbCalIncX.Size = new System.Drawing.Size(54, 20);
            this.tbCalIncX.TabIndex = 56;
            this.tbCalIncX.Text = "1.0";
            // 
            // labelGridStartZ
            // 
            this.labelGridStartZ.AutoSize = true;
            this.labelGridStartZ.Location = new System.Drawing.Point(7, 61);
            this.labelGridStartZ.Name = "labelGridStartZ";
            this.labelGridStartZ.Size = new System.Drawing.Size(39, 13);
            this.labelGridStartZ.TabIndex = 55;
            this.labelGridStartZ.Text = "Start Z";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(7, 9);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(39, 13);
            this.label16.TabIndex = 53;
            this.label16.Text = "Start X";
            // 
            // tbCalStartZ
            // 
            this.tbCalStartZ.Location = new System.Drawing.Point(50, 58);
            this.tbCalStartZ.Name = "tbCalStartZ";
            this.tbCalStartZ.Size = new System.Drawing.Size(54, 20);
            this.tbCalStartZ.TabIndex = 51;
            this.tbCalStartZ.Text = "0";
            // 
            // tbCalStartY
            // 
            this.tbCalStartY.Location = new System.Drawing.Point(50, 32);
            this.tbCalStartY.Name = "tbCalStartY";
            this.tbCalStartY.Size = new System.Drawing.Size(54, 20);
            this.tbCalStartY.TabIndex = 50;
            this.tbCalStartY.Text = "0";
            // 
            // tbCalStartX
            // 
            this.tbCalStartX.Location = new System.Drawing.Point(50, 6);
            this.tbCalStartX.Name = "tbCalStartX";
            this.tbCalStartX.Size = new System.Drawing.Size(54, 20);
            this.tbCalStartX.TabIndex = 49;
            this.tbCalStartX.Text = "100";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(981, 365);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(354, 192);
            this.tabControl1.TabIndex = 91;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnSaveOffset);
            this.tabPage2.Controls.Add(this.label26);
            this.tabPage2.Controls.Add(this.label23);
            this.tabPage2.Controls.Add(this.tbT0offsetX);
            this.tabPage2.Controls.Add(this.tbT0offsetY);
            this.tabPage2.Controls.Add(this.tbT0offsetZ);
            this.tabPage2.Controls.Add(this.label24);
            this.tabPage2.Controls.Add(this.label25);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(346, 166);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Toolhead 0";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSaveOffset
            // 
            this.btnSaveOffset.Location = new System.Drawing.Point(8, 101);
            this.btnSaveOffset.Name = "btnSaveOffset";
            this.btnSaveOffset.Size = new System.Drawing.Size(94, 23);
            this.btnSaveOffset.TabIndex = 51;
            this.btnSaveOffset.Text = "Save Offsets";
            this.btnSaveOffset.UseVisualStyleBackColor = true;
            this.btnSaveOffset.Click += new System.EventHandler(this.btnSaveOffsets_Click);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(45, 3);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(60, 13);
            this.label26.TabIndex = 62;
            this.label26.Text = "CNC Offset";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(5, 22);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(14, 13);
            this.label23.TabIndex = 59;
            this.label23.Text = "X";
            // 
            // tbT0offsetX
            // 
            this.tbT0offsetX.Location = new System.Drawing.Point(48, 19);
            this.tbT0offsetX.Name = "tbT0offsetX";
            this.tbT0offsetX.Size = new System.Drawing.Size(54, 20);
            this.tbT0offsetX.TabIndex = 56;
            this.tbT0offsetX.Text = "0";
            // 
            // tbT0offsetY
            // 
            this.tbT0offsetY.Location = new System.Drawing.Point(48, 45);
            this.tbT0offsetY.Name = "tbT0offsetY";
            this.tbT0offsetY.Size = new System.Drawing.Size(54, 20);
            this.tbT0offsetY.TabIndex = 57;
            this.tbT0offsetY.Text = "0";
            // 
            // tbT0offsetZ
            // 
            this.tbT0offsetZ.Location = new System.Drawing.Point(48, 71);
            this.tbT0offsetZ.Name = "tbT0offsetZ";
            this.tbT0offsetZ.Size = new System.Drawing.Size(54, 20);
            this.tbT0offsetZ.TabIndex = 58;
            this.tbT0offsetZ.Text = "0";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(5, 48);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(14, 13);
            this.label24.TabIndex = 60;
            this.label24.Text = "Y";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(5, 74);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(14, 13);
            this.label25.TabIndex = 61;
            this.label25.Text = "Z";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label34);
            this.tabPage1.Controls.Add(this.tbCSVPrefix);
            this.tabPage1.Controls.Add(this.cbSaveGridCSV);
            this.tabPage1.Controls.Add(this.label16);
            this.tabPage1.Controls.Add(this.label22);
            this.tabPage1.Controls.Add(this.tbCalStartX);
            this.tabPage1.Controls.Add(this.tbCalSamples);
            this.tabPage1.Controls.Add(this.tbCalStartY);
            this.tabPage1.Controls.Add(this.label21);
            this.tabPage1.Controls.Add(this.tbCalStartZ);
            this.tabPage1.Controls.Add(this.tbCalMinZ);
            this.tabPage1.Controls.Add(this.label35);
            this.tabPage1.Controls.Add(this.labelGridStartZ);
            this.tabPage1.Controls.Add(this.btnStartGridProbe);
            this.tabPage1.Controls.Add(this.tbCalIncX);
            this.tabPage1.Controls.Add(this.label17);
            this.tabPage1.Controls.Add(this.tbCalIncY);
            this.tabPage1.Controls.Add(this.label20);
            this.tabPage1.Controls.Add(this.label19);
            this.tabPage1.Controls.Add(this.tbCalGridY);
            this.tabPage1.Controls.Add(this.label18);
            this.tabPage1.Controls.Add(this.tbCalGridX);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(346, 166);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Manual Calibration";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(206, 110);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(57, 13);
            this.label34.TabIndex = 72;
            this.label34.Text = "CSV Prefix";
            // 
            // tbCSVPrefix
            // 
            this.tbCSVPrefix.Location = new System.Drawing.Point(268, 107);
            this.tbCSVPrefix.Name = "tbCSVPrefix";
            this.tbCSVPrefix.Size = new System.Drawing.Size(54, 20);
            this.tbCSVPrefix.TabIndex = 71;
            this.tbCSVPrefix.Text = "3";
            // 
            // cbSaveGridCSV
            // 
            this.cbSaveGridCSV.AutoSize = true;
            this.cbSaveGridCSV.Location = new System.Drawing.Point(208, 84);
            this.cbSaveGridCSV.Name = "cbSaveGridCSV";
            this.cbSaveGridCSV.Size = new System.Drawing.Size(97, 17);
            this.cbSaveGridCSV.TabIndex = 70;
            this.cbSaveGridCSV.Text = "Save Grid CSV";
            this.cbSaveGridCSV.UseVisualStyleBackColor = true;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(7, 35);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(39, 13);
            this.label35.TabIndex = 54;
            this.label35.Text = "Start Y";
            // 
            // btnBedMapping
            // 
            this.btnBedMapping.Location = new System.Drawing.Point(14, 154);
            this.btnBedMapping.Name = "btnBedMapping";
            this.btnBedMapping.Size = new System.Drawing.Size(128, 45);
            this.btnBedMapping.TabIndex = 93;
            this.btnBedMapping.Text = "Map Bed";
            this.btnBedMapping.UseVisualStyleBackColor = true;
            this.btnBedMapping.Click += new System.EventHandler(this.btnBedMapping_Click);
            // 
            // bgTopoControls
            // 
            this.bgTopoControls.Controls.Add(this.rbtnEnableT0_Topo);
            this.bgTopoControls.Controls.Add(this.rbtnEnable_Topo);
            this.bgTopoControls.Controls.Add(this.rbtnDisableTopo);
            this.bgTopoControls.Location = new System.Drawing.Point(872, 18);
            this.bgTopoControls.Name = "bgTopoControls";
            this.bgTopoControls.Size = new System.Drawing.Size(106, 117);
            this.bgTopoControls.TabIndex = 94;
            this.bgTopoControls.TabStop = false;
            this.bgTopoControls.Text = "Topo Enable";
            // 
            // rbtnEnableT0_Topo
            // 
            this.rbtnEnableT0_Topo.AutoSize = true;
            this.rbtnEnableT0_Topo.Location = new System.Drawing.Point(7, 67);
            this.rbtnEnableT0_Topo.Name = "rbtnEnableT0_Topo";
            this.rbtnEnableT0_Topo.Size = new System.Drawing.Size(74, 17);
            this.rbtnEnableT0_Topo.TabIndex = 3;
            this.rbtnEnableT0_Topo.Text = "Enable T0";
            this.rbtnEnableT0_Topo.UseVisualStyleBackColor = true;
            this.rbtnEnableT0_Topo.CheckedChanged += new System.EventHandler(this.rbtnEnableT0_Topo_CheckedChanged);
            // 
            // rbtnEnable_Topo
            // 
            this.rbtnEnable_Topo.AutoSize = true;
            this.rbtnEnable_Topo.Enabled = false;
            this.rbtnEnable_Topo.Location = new System.Drawing.Point(6, 44);
            this.rbtnEnable_Topo.Name = "rbtnEnable_Topo";
            this.rbtnEnable_Topo.Size = new System.Drawing.Size(58, 17);
            this.rbtnEnable_Topo.TabIndex = 1;
            this.rbtnEnable_Topo.Text = "Enable";
            this.rbtnEnable_Topo.UseVisualStyleBackColor = true;
            this.rbtnEnable_Topo.CheckedChanged += new System.EventHandler(this.rbtnEnable_Topo_CheckedChanged);
            // 
            // rbtnDisableTopo
            // 
            this.rbtnDisableTopo.AutoSize = true;
            this.rbtnDisableTopo.Cursor = System.Windows.Forms.Cursors.Default;
            this.rbtnDisableTopo.Enabled = false;
            this.rbtnDisableTopo.Location = new System.Drawing.Point(7, 23);
            this.rbtnDisableTopo.Name = "rbtnDisableTopo";
            this.rbtnDisableTopo.Size = new System.Drawing.Size(60, 17);
            this.rbtnDisableTopo.TabIndex = 0;
            this.rbtnDisableTopo.TabStop = true;
            this.rbtnDisableTopo.Text = "Disable";
            this.rbtnDisableTopo.UseVisualStyleBackColor = true;
            this.rbtnDisableTopo.CheckedChanged += new System.EventHandler(this.rbtnDisableTopo_CheckedChanged);
            // 
            // btnMapBedIteration
            // 
            this.btnMapBedIteration.Location = new System.Drawing.Point(1341, 28);
            this.btnMapBedIteration.Name = "btnMapBedIteration";
            this.btnMapBedIteration.Size = new System.Drawing.Size(142, 45);
            this.btnMapBedIteration.TabIndex = 95;
            this.btnMapBedIteration.Text = "Map Bed Iterative";
            this.btnMapBedIteration.UseVisualStyleBackColor = true;
            this.btnMapBedIteration.Click += new System.EventHandler(this.btnMapBedIteration_Click);
            // 
            // tbIterations
            // 
            this.tbIterations.Location = new System.Drawing.Point(1430, 84);
            this.tbIterations.Name = "tbIterations";
            this.tbIterations.Size = new System.Drawing.Size(54, 20);
            this.tbIterations.TabIndex = 61;
            this.tbIterations.Text = "30";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(1359, 87);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(50, 13);
            this.label43.TabIndex = 97;
            this.label43.Text = "Iterations";
            // 
            // btnDisable
            // 
            this.btnDisable.Location = new System.Drawing.Point(758, 80);
            this.btnDisable.Name = "btnDisable";
            this.btnDisable.Size = new System.Drawing.Size(62, 49);
            this.btnDisable.TabIndex = 98;
            this.btnDisable.Text = "Disable";
            this.btnDisable.UseVisualStyleBackColor = true;
            this.btnDisable.Click += new System.EventHandler(this.btnDisable_Click);
            // 
            // btnCreateABLPoints
            // 
            this.btnCreateABLPoints.Location = new System.Drawing.Point(1342, 250);
            this.btnCreateABLPoints.Name = "btnCreateABLPoints";
            this.btnCreateABLPoints.Size = new System.Drawing.Size(144, 24);
            this.btnCreateABLPoints.TabIndex = 100;
            this.btnCreateABLPoints.Text = "Create ABL Points";
            this.btnCreateABLPoints.UseVisualStyleBackColor = true;
            this.btnCreateABLPoints.Click += new System.EventHandler(this.btnCreateABLPoints_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(1348, 226);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(25, 13);
            this.label12.TabIndex = 101;
            this.label12.Text = "p11";
            // 
            // tbP00y
            // 
            this.tbP00y.Location = new System.Drawing.Point(1439, 198);
            this.tbP00y.Name = "tbP00y";
            this.tbP00y.Size = new System.Drawing.Size(54, 20);
            this.tbP00y.TabIndex = 99;
            this.tbP00y.Text = "1";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(1348, 201);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(25, 13);
            this.label15.TabIndex = 103;
            this.label15.Text = "p00";
            // 
            // tbP00x
            // 
            this.tbP00x.Location = new System.Drawing.Point(1379, 198);
            this.tbP00x.Name = "tbP00x";
            this.tbP00x.Size = new System.Drawing.Size(54, 20);
            this.tbP00x.TabIndex = 102;
            this.tbP00x.Text = "160";
            // 
            // tbP11x
            // 
            this.tbP11x.Location = new System.Drawing.Point(1379, 223);
            this.tbP11x.Name = "tbP11x";
            this.tbP11x.Size = new System.Drawing.Size(54, 20);
            this.tbP11x.TabIndex = 105;
            this.tbP11x.Text = "270";
            // 
            // tbP11y
            // 
            this.tbP11y.Location = new System.Drawing.Point(1439, 223);
            this.tbP11y.Name = "tbP11y";
            this.tbP11y.Size = new System.Drawing.Size(54, 20);
            this.tbP11y.TabIndex = 104;
            this.tbP11y.Text = "170";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(1393, 177);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(12, 13);
            this.label27.TabIndex = 106;
            this.label27.Text = "x";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(1458, 177);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(12, 13);
            this.label28.TabIndex = 107;
            this.label28.Text = "y";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1342, 312);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(143, 23);
            this.button1.TabIndex = 53;
            this.button1.Text = "Find 0 Bed";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnFind0Bed_Click);
            // 
            // btnDeployBLT
            // 
            this.btnDeployBLT.Location = new System.Drawing.Point(1340, 365);
            this.btnDeployBLT.Name = "btnDeployBLT";
            this.btnDeployBLT.Size = new System.Drawing.Size(143, 23);
            this.btnDeployBLT.TabIndex = 108;
            this.btnDeployBLT.Text = "Deploy BLT";
            this.btnDeployBLT.UseVisualStyleBackColor = true;
            this.btnDeployBLT.Click += new System.EventHandler(this.btnDeployBLT_Click);
            // 
            // btnStowBLT
            // 
            this.btnStowBLT.Location = new System.Drawing.Point(1341, 399);
            this.btnStowBLT.Name = "btnStowBLT";
            this.btnStowBLT.Size = new System.Drawing.Size(143, 23);
            this.btnStowBLT.TabIndex = 109;
            this.btnStowBLT.Text = "Stow BLT";
            this.btnStowBLT.UseVisualStyleBackColor = true;
            this.btnStowBLT.Click += new System.EventHandler(this.btnStowBLT_Click);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(1341, 475);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(82, 13);
            this.label29.TabIndex = 111;
            this.label29.Text = "Used Wire (mm)";
            // 
            // lbWireCounter
            // 
            this.lbWireCounter.AutoSize = true;
            this.lbWireCounter.Location = new System.Drawing.Point(1376, 495);
            this.lbWireCounter.Name = "lbWireCounter";
            this.lbWireCounter.Size = new System.Drawing.Size(13, 13);
            this.lbWireCounter.TabIndex = 110;
            this.lbWireCounter.Text = "0";
            // 
            // btnResetWire
            // 
            this.btnResetWire.Location = new System.Drawing.Point(1430, 488);
            this.btnResetWire.Name = "btnResetWire";
            this.btnResetWire.Size = new System.Drawing.Size(72, 23);
            this.btnResetWire.TabIndex = 112;
            this.btnResetWire.Text = "Reset";
            this.btnResetWire.UseVisualStyleBackColor = true;
            this.btnResetWire.Click += new System.EventHandler(this.btnResetWire_Click);
            // 
            // CurrentFile
            // 
            this.CurrentFile.AutoSize = true;
            this.CurrentFile.Location = new System.Drawing.Point(386, 137);
            this.CurrentFile.Name = "label30";
            this.CurrentFile.Size = new System.Drawing.Size(33, 13);
            this.CurrentFile.TabIndex = 101;
            this.CurrentFile.Text = "None";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(300, 137);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(90, 13);
            this.label32.TabIndex = 100;
            this.label32.Text = "File name loaded:";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(16, 358);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(754, 234);
            this.richTextBox1.TabIndex = 113;
            this.richTextBox1.Text = "";
            // 
            // AgitoTestFormDeD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1517, 609);
            this.Controls.Add(richTextBox1);
            this.Controls.Add(this.CurrentFile);
            this.Controls.Add(this.btnResetWire);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.lbWireCounter);
            this.Controls.Add(this.btnStowBLT);
            this.Controls.Add(this.btnDeployBLT);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.tbP11x);
            this.Controls.Add(this.tbP11y);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.tbP00x);
            this.Controls.Add(this.btnCreateABLPoints);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.tbP00y);
            this.Controls.Add(this.btnDisable);
            this.Controls.Add(this.btnBedLevel);
            this.Controls.Add(this.label43);
            this.Controls.Add(this.tbIterations);
            this.Controls.Add(this.btnMapBedIteration);
            this.Controls.Add(this.bgTopoControls);
            this.Controls.Add(this.btnBedMapping);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.BtnReset);
            this.Controls.Add(this.groupBox8);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.lbFeedrateOverride);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tbFeedrateOverride);
            this.Controls.Add(this.lbFeedrate);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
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
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.btnConnect);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AgitoTestFormDeD";
            this.Text = "Agito HAL HMI Version: 0.0.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDfirstLayer)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupForceZPosition)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbFeedrateOverride)).EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbarLaserOverride)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbLaserPower)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.bgTopoControls.ResumeLayout(false);
            this.bgTopoControls.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConnect;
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
        private System.Windows.Forms.ToolStripStatusLabel T0;
        private System.Windows.Forms.ToolStripStatusLabel lblT0;
        private System.Windows.Forms.ToolStripStatusLabel T0Val;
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
        private System.Windows.Forms.ToolStripStatusLabel lbY0Home;
        private System.Windows.Forms.ToolStripStatusLabel lbZ1Home;
        private System.Windows.Forms.ToolStripStatusLabel Touch0Val;
        private System.Windows.Forms.Button btnRecover;
        private System.Windows.Forms.Button btnStartTouch;
        private System.Windows.Forms.Button btnResetUP;
        private System.Windows.Forms.TextBox tbZJogSpeed;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbXYJogSpeed;
        private System.Windows.Forms.Button btnDownFirstLayer;
        private System.Windows.Forms.Button btnUpFirstLayer;
        private System.Windows.Forms.NumericUpDown numUDfirstLayer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ToolStripStatusLabel lbTouch0;
        private System.Windows.Forms.Button btnCheckSystem;
        private System.Windows.Forms.Button btnPrepareMachine;
        private System.Windows.Forms.Button btnOpenLatestDataLog;
        private System.Windows.Forms.Button btnStopDataLogging;
        private System.Windows.Forms.Button btnStartDataLogging;
        private System.ComponentModel.BackgroundWorker statusStripWorker;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel E0Val;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Button btnStopCNC;
        private System.Windows.Forms.Button btnPauseCNC;
        private System.Windows.Forms.Button btnResumeCNC;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbFeedrate;
        private System.Windows.Forms.TrackBar tbFeedrateOverride;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lbFeedrateOverride;
        private System.Windows.Forms.Button btnDoStep;
        private System.Windows.Forms.CheckBox cbStepMode;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.Button btnCloseRelay;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lbRelay;
        private System.Windows.Forms.Label labelGridStartZ;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox tbCalStartZ;
        private System.Windows.Forms.TextBox tbCalStartY;
        private System.Windows.Forms.TextBox tbCalStartX;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox tbCalMinZ;
        private System.Windows.Forms.Button btnStartGridProbe;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox tbCalGridY;
        private System.Windows.Forms.TextBox tbCalGridX;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox tbCalIncY;
        private System.Windows.Forms.TextBox tbCalIncX;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox tbCalSamples;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnSaveOffset;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox tbT0offsetX;
        private System.Windows.Forms.TextBox tbT0offsetY;
        private System.Windows.Forms.TextBox tbT0offsetZ;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.TextBox tbCSVPrefix;
        private System.Windows.Forms.CheckBox cbSaveGridCSV;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label lbTotalAdjustment;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Button btnBedMapping;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lbCalVal;
        private System.Windows.Forms.CheckBox cbArgonValve;
        private System.Windows.Forms.GroupBox bgTopoControls;
        private System.Windows.Forms.RadioButton rbtnEnable_Topo;
        private System.Windows.Forms.RadioButton rbtnDisableTopo;
        private System.Windows.Forms.CheckBox cbBVLights;
        private System.Windows.Forms.Button btnPark;
        private System.Windows.Forms.Button btnConnectAxes;
        private System.Windows.Forms.Button btnCommutateAxes;
        private System.Windows.Forms.Button btnMapBedIteration;
        private System.Windows.Forms.TextBox tbIterations;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.RadioButton rbtnEnableT0_Topo;
        private System.Windows.Forms.Button btnBedLevel;
        private System.Windows.Forms.CheckBox cbAutoStartStop;
        private System.Windows.Forms.ToolStripStatusLabel lblBedTemp;
        private System.Windows.Forms.ToolStripStatusLabel lblBedTempVal;
        private System.Windows.Forms.CheckBox cbEnableLaser;
        private System.Windows.Forms.Button btnStartLaser;
        private System.Windows.Forms.TrackBar tbLaserPower;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbLaserPower;
        private System.Windows.Forms.CheckBox cbLaserAiming;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbLaserErrorSignal;
        private System.Windows.Forms.Label lbWarningStatus;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lbLaserStatus;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudTestTime;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbVolts;
        private System.Windows.Forms.Button btnDisable;
        private System.Windows.Forms.Button btnForceZPos;
        private System.Windows.Forms.NumericUpDown nupForceZPosition;
        private System.Windows.Forms.Button btnCreateABLPoints;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbP00y;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox tbP00x;
        private System.Windows.Forms.TextBox tbP11x;
        private System.Windows.Forms.TextBox tbP11y;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnDeployBLT;
        private System.Windows.Forms.Button btnStowBLT;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label lbWireCounter;
        private System.Windows.Forms.Button btnResetWire;
        private System.Windows.Forms.TrackBar tbarLaserOverride;
        private System.Windows.Forms.Label lbLaserOverride;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label CurrentFile;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.RichTextBox richTextBox1;
    }
}

