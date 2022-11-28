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
            this.tbarLaserOverride = new System.Windows.Forms.TrackBar();
            this.lbLaserOverride = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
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
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbLaserPower)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.bgTopoControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbarLaserOverride)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(32, 29);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(341, 107);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnHome
            // 
            this.btnHome.Enabled = false;
            this.btnHome.Location = new System.Drawing.Point(389, 29);
            this.btnHome.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(341, 107);
            this.btnHome.TabIndex = 2;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnJogRelative
            // 
            this.btnJogRelative.Enabled = false;
            this.btnJogRelative.Location = new System.Drawing.Point(1019, 36);
            this.btnJogRelative.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnJogRelative.Name = "btnJogRelative";
            this.btnJogRelative.Size = new System.Drawing.Size(200, 55);
            this.btnJogRelative.TabIndex = 3;
            this.btnJogRelative.Text = "Jog Relative";
            this.btnJogRelative.UseVisualStyleBackColor = true;
            this.btnJogRelative.Click += new System.EventHandler(this.btnJog_Click);
            // 
            // btnZero
            // 
            this.btnZero.Enabled = false;
            this.btnZero.Location = new System.Drawing.Point(32, 141);
            this.btnZero.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnZero.Name = "btnZero";
            this.btnZero.Size = new System.Drawing.Size(341, 107);
            this.btnZero.TabIndex = 4;
            this.btnZero.Text = "Zero Bed";
            this.btnZero.UseVisualStyleBackColor = true;
            this.btnZero.Click += new System.EventHandler(this.btnZero_Click);
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Location = new System.Drawing.Point(389, 141);
            this.btnSelectFile.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(341, 107);
            this.btnSelectFile.TabIndex = 5;
            this.btnSelectFile.Text = "Select File";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Enabled = false;
            this.btnPrint.Location = new System.Drawing.Point(389, 255);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(341, 107);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // HozzleSetTemp
            // 
            this.HozzleSetTemp.Location = new System.Drawing.Point(1275, 69);
            this.HozzleSetTemp.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.HozzleSetTemp.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.HozzleSetTemp.Name = "HozzleSetTemp";
            this.HozzleSetTemp.Size = new System.Drawing.Size(267, 38);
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
            this.ToolheadDropdown.Location = new System.Drawing.Point(808, 67);
            this.ToolheadDropdown.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.ToolheadDropdown.Name = "ToolheadDropdown";
            this.ToolheadDropdown.Size = new System.Drawing.Size(329, 39);
            this.ToolheadDropdown.TabIndex = 12;
            this.ToolheadDropdown.SelectedIndexChanged += new System.EventHandler(this.ToolheadDropdown_SelectedIndexChanged);
            // 
            // lblSelectToolhead
            // 
            this.lblSelectToolhead.AutoSize = true;
            this.lblSelectToolhead.Location = new System.Drawing.Point(800, 29);
            this.lblSelectToolhead.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblSelectToolhead.Name = "lblSelectToolhead";
            this.lblSelectToolhead.Size = new System.Drawing.Size(229, 32);
            this.lblSelectToolhead.TabIndex = 13;
            this.lblSelectToolhead.Text = "Select Toolhead:";
            // 
            // btnEnableHeater
            // 
            this.btnEnableHeater.Location = new System.Drawing.Point(1576, 67);
            this.btnEnableHeater.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnEnableHeater.Name = "btnEnableHeater";
            this.btnEnableHeater.Size = new System.Drawing.Size(200, 55);
            this.btnEnableHeater.TabIndex = 14;
            this.btnEnableHeater.Text = "Enable";
            this.btnEnableHeater.UseVisualStyleBackColor = true;
            this.btnEnableHeater.Click += new System.EventHandler(this.EnableHeater_Click);
            // 
            // btnSetHeaterTemp
            // 
            this.btnSetHeaterTemp.Location = new System.Drawing.Point(1792, 67);
            this.btnSetHeaterTemp.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSetHeaterTemp.Name = "btnSetHeaterTemp";
            this.btnSetHeaterTemp.Size = new System.Drawing.Size(200, 55);
            this.btnSetHeaterTemp.TabIndex = 15;
            this.btnSetHeaterTemp.Text = "Set";
            this.btnSetHeaterTemp.UseVisualStyleBackColor = true;
            this.btnSetHeaterTemp.Click += new System.EventHandler(this.SetHeaterTemp_Click);
            // 
            // lblEnableSetHozzle
            // 
            this.lblEnableSetHozzle.AutoSize = true;
            this.lblEnableSetHozzle.Location = new System.Drawing.Point(1275, 29);
            this.lblEnableSetHozzle.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblEnableSetHozzle.Name = "lblEnableSetHozzle";
            this.lblEnableSetHozzle.Size = new System.Drawing.Size(350, 32);
            this.lblEnableSetHozzle.TabIndex = 16;
            this.lblEnableSetHozzle.Text = "Enable / Set Hozzle Temp:";
            // 
            // btnJogToPoint
            // 
            this.btnJogToPoint.Location = new System.Drawing.Point(1019, 124);
            this.btnJogToPoint.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnJogToPoint.Name = "btnJogToPoint";
            this.btnJogToPoint.Size = new System.Drawing.Size(200, 55);
            this.btnJogToPoint.TabIndex = 17;
            this.btnJogToPoint.Text = "Jog to Point";
            this.btnJogToPoint.UseVisualStyleBackColor = true;
            this.btnJogToPoint.Click += new System.EventHandler(this.btnJogToPoint_Click);
            // 
            // lblJogRelative
            // 
            this.lblJogRelative.AutoSize = true;
            this.lblJogRelative.Location = new System.Drawing.Point(27, 48);
            this.lblJogRelative.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblJogRelative.Name = "lblJogRelative";
            this.lblJogRelative.Size = new System.Drawing.Size(311, 32);
            this.lblJogRelative.TabIndex = 18;
            this.lblJogRelative.Text = "Relative Jog Distances:";
            // 
            // lblJogToPoint
            // 
            this.lblJogToPoint.AutoSize = true;
            this.lblJogToPoint.Location = new System.Drawing.Point(27, 136);
            this.lblJogToPoint.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblJogToPoint.Name = "lblJogToPoint";
            this.lblJogToPoint.Size = new System.Drawing.Size(333, 32);
            this.lblJogToPoint.TabIndex = 19;
            this.lblJogToPoint.Text = "Jog to Point Coordinates:";
            // 
            // jogRelativeX
            // 
            this.jogRelativeX.Location = new System.Drawing.Point(411, 41);
            this.jogRelativeX.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogRelativeX.Name = "jogRelativeX";
            this.jogRelativeX.Size = new System.Drawing.Size(137, 38);
            this.jogRelativeX.TabIndex = 20;
            this.jogRelativeX.Text = "0";
            // 
            // jogRelativeY
            // 
            this.jogRelativeY.Location = new System.Drawing.Point(627, 41);
            this.jogRelativeY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogRelativeY.Name = "jogRelativeY";
            this.jogRelativeY.Size = new System.Drawing.Size(137, 38);
            this.jogRelativeY.TabIndex = 21;
            this.jogRelativeY.Text = "0";
            // 
            // jogRelativeZ
            // 
            this.jogRelativeZ.Location = new System.Drawing.Point(840, 41);
            this.jogRelativeZ.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogRelativeZ.Name = "jogRelativeZ";
            this.jogRelativeZ.Size = new System.Drawing.Size(137, 38);
            this.jogRelativeZ.TabIndex = 22;
            this.jogRelativeZ.Text = "0";
            // 
            // lblRelativeX
            // 
            this.lblRelativeX.AutoSize = true;
            this.lblRelativeX.Location = new System.Drawing.Point(360, 48);
            this.lblRelativeX.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRelativeX.Name = "lblRelativeX";
            this.lblRelativeX.Size = new System.Drawing.Size(33, 32);
            this.lblRelativeX.TabIndex = 23;
            this.lblRelativeX.Text = "X";
            // 
            // lblRelativeY
            // 
            this.lblRelativeY.AutoSize = true;
            this.lblRelativeY.Location = new System.Drawing.Point(571, 48);
            this.lblRelativeY.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRelativeY.Name = "lblRelativeY";
            this.lblRelativeY.Size = new System.Drawing.Size(33, 32);
            this.lblRelativeY.TabIndex = 24;
            this.lblRelativeY.Text = "Y";
            // 
            // lblRelativeZ
            // 
            this.lblRelativeZ.AutoSize = true;
            this.lblRelativeZ.Location = new System.Drawing.Point(787, 48);
            this.lblRelativeZ.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRelativeZ.Name = "lblRelativeZ";
            this.lblRelativeZ.Size = new System.Drawing.Size(31, 32);
            this.lblRelativeZ.TabIndex = 25;
            this.lblRelativeZ.Text = "Z";
            // 
            // lblPointZ
            // 
            this.lblPointZ.AutoSize = true;
            this.lblPointZ.Location = new System.Drawing.Point(787, 136);
            this.lblPointZ.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblPointZ.Name = "lblPointZ";
            this.lblPointZ.Size = new System.Drawing.Size(31, 32);
            this.lblPointZ.TabIndex = 31;
            this.lblPointZ.Text = "Z";
            // 
            // lblPointY
            // 
            this.lblPointY.AutoSize = true;
            this.lblPointY.Location = new System.Drawing.Point(571, 136);
            this.lblPointY.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblPointY.Name = "lblPointY";
            this.lblPointY.Size = new System.Drawing.Size(33, 32);
            this.lblPointY.TabIndex = 30;
            this.lblPointY.Text = "Y";
            // 
            // lblPointX
            // 
            this.lblPointX.AutoSize = true;
            this.lblPointX.Location = new System.Drawing.Point(360, 138);
            this.lblPointX.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblPointX.Name = "lblPointX";
            this.lblPointX.Size = new System.Drawing.Size(33, 32);
            this.lblPointX.TabIndex = 29;
            this.lblPointX.Text = "X";
            // 
            // jogPointZ
            // 
            this.jogPointZ.Location = new System.Drawing.Point(840, 129);
            this.jogPointZ.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogPointZ.Name = "jogPointZ";
            this.jogPointZ.Size = new System.Drawing.Size(137, 38);
            this.jogPointZ.TabIndex = 28;
            this.jogPointZ.Text = "0";
            // 
            // jogPointY
            // 
            this.jogPointY.Location = new System.Drawing.Point(627, 129);
            this.jogPointY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogPointY.Name = "jogPointY";
            this.jogPointY.Size = new System.Drawing.Size(137, 38);
            this.jogPointY.TabIndex = 27;
            this.jogPointY.Text = "0";
            // 
            // jogPointX
            // 
            this.jogPointX.Location = new System.Drawing.Point(411, 129);
            this.jogPointX.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogPointX.Name = "jogPointX";
            this.jogPointX.Size = new System.Drawing.Size(137, 38);
            this.jogPointX.TabIndex = 26;
            this.jogPointX.Text = "0";
            // 
            // ToolheadXLimit
            // 
            this.ToolheadXLimit.LargeChange = 75;
            this.ToolheadXLimit.Location = new System.Drawing.Point(37, 596);
            this.ToolheadXLimit.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.ToolheadXLimit.Maximum = 830;
            this.ToolheadXLimit.Minimum = 70;
            this.ToolheadXLimit.Name = "ToolheadXLimit";
            this.ToolheadXLimit.Size = new System.Drawing.Size(1781, 114);
            this.ToolheadXLimit.TabIndex = 32;
            this.ToolheadXLimit.TickFrequency = 10;
            this.ToolheadXLimit.Value = 75;
            this.ToolheadXLimit.Scroll += new System.EventHandler(this.ToolheadXLimit_Scroll);
            // 
            // lblLimitX
            // 
            this.lblLimitX.AutoSize = true;
            this.lblLimitX.Location = new System.Drawing.Point(1811, 596);
            this.lblLimitX.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblLimitX.Name = "lblLimitX";
            this.lblLimitX.Size = new System.Drawing.Size(83, 32);
            this.lblLimitX.TabIndex = 33;
            this.lblLimitX.Text = "Limit:";
            // 
            // LimitValue
            // 
            this.LimitValue.AutoSize = true;
            this.LimitValue.Location = new System.Drawing.Point(1888, 596);
            this.LimitValue.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.LimitValue.Name = "LimitValue";
            this.LimitValue.Size = new System.Drawing.Size(105, 32);
            this.LimitValue.TabIndex = 34;
            this.LimitValue.Text = "Default";
            // 
            // debugText
            // 
            this.debugText.Location = new System.Drawing.Point(32, 703);
            this.debugText.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.debugText.Multiline = true;
            this.debugText.Name = "debugText";
            this.debugText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.debugText.Size = new System.Drawing.Size(1951, 617);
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 1424);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(5, 0, 37, 0);
            this.statusStrip1.Size = new System.Drawing.Size(4029, 54);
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
            this.T0.Size = new System.Drawing.Size(22, 41);
            this.T0.Text = "T0";
            // 
            // lblX0
            // 
            this.lblX0.AutoSize = false;
            this.lblX0.Name = "lblX0";
            this.lblX0.Size = new System.Drawing.Size(32, 41);
            this.lblX0.Text = "X:";
            // 
            // X0Val
            // 
            this.X0Val.AutoSize = false;
            this.X0Val.Name = "X0Val";
            this.X0Val.Size = new System.Drawing.Size(50, 41);
            this.X0Val.Text = "0";
            this.X0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbX0Home
            // 
            this.lbX0Home.AutoSize = false;
            this.lbX0Home.Name = "lbX0Home";
            this.lbX0Home.Size = new System.Drawing.Size(140, 41);
            this.lbX0Home.Text = "Home: OFF";
            // 
            // lblY0
            // 
            this.lblY0.AutoSize = false;
            this.lblY0.Name = "lblY0";
            this.lblY0.Size = new System.Drawing.Size(32, 41);
            this.lblY0.Text = "Y:";
            // 
            // Y0Val
            // 
            this.Y0Val.AutoSize = false;
            this.Y0Val.Name = "Y0Val";
            this.Y0Val.Size = new System.Drawing.Size(50, 41);
            this.Y0Val.Text = "0";
            this.Y0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbY0Home
            // 
            this.lbY0Home.AutoSize = false;
            this.lbY0Home.Name = "lbY0Home";
            this.lbY0Home.Size = new System.Drawing.Size(140, 41);
            this.lbY0Home.Text = "Home: OFF";
            // 
            // lblZ0
            // 
            this.lblZ0.AutoSize = false;
            this.lblZ0.Name = "lblZ0";
            this.lblZ0.Size = new System.Drawing.Size(32, 41);
            this.lblZ0.Text = "Z:";
            // 
            // Z0Val
            // 
            this.Z0Val.AutoSize = false;
            this.Z0Val.Name = "Z0Val";
            this.Z0Val.Size = new System.Drawing.Size(50, 41);
            this.Z0Val.Text = "0";
            this.Z0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbZ1Home
            // 
            this.lbZ1Home.AutoSize = false;
            this.lbZ1Home.Name = "lbZ1Home";
            this.lbZ1Home.Size = new System.Drawing.Size(140, 41);
            this.lbZ1Home.Text = "Home: OFF";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(40, 41);
            this.toolStripStatusLabel2.Text = "E:";
            // 
            // E0Val
            // 
            this.E0Val.AutoSize = false;
            this.E0Val.Name = "E0Val";
            this.E0Val.Size = new System.Drawing.Size(100, 41);
            this.E0Val.Text = "0";
            this.E0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblT0
            // 
            this.lblT0.Name = "lblT0";
            this.lblT0.Size = new System.Drawing.Size(41, 41);
            this.lblT0.Text = "T:";
            // 
            // T0Val
            // 
            this.T0Val.AutoSize = false;
            this.T0Val.Name = "T0Val";
            this.T0Val.Size = new System.Drawing.Size(120, 41);
            // 
            // lbTouch0
            // 
            this.lbTouch0.Name = "lbTouch0";
            this.lbTouch0.Size = new System.Drawing.Size(97, 41);
            this.lbTouch0.Text = "Touch";
            // 
            // Touch0Val
            // 
            this.Touch0Val.AutoSize = false;
            this.Touch0Val.Name = "Touch0Val";
            this.Touch0Val.Size = new System.Drawing.Size(50, 41);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(161, 41);
            this.toolStripStatusLabel1.Text = "Calibration";
            // 
            // lbCalVal
            // 
            this.lbCalVal.AutoSize = false;
            this.lbCalVal.Name = "lbCalVal";
            this.lbCalVal.Size = new System.Drawing.Size(110, 41);
            // 
            // lblBedTemp
            // 
            this.lblBedTemp.Name = "lblBedTemp";
            this.lblBedTemp.Size = new System.Drawing.Size(157, 41);
            this.lblBedTemp.Text = "Bed Temp:";
            // 
            // lblBedTempVal
            // 
            this.lblBedTempVal.AutoSize = false;
            this.lblBedTempVal.Name = "lblBedTempVal";
            this.lblBedTempVal.Size = new System.Drawing.Size(80, 41);
            // 
            // btnAbort
            // 
            this.btnAbort.BackColor = System.Drawing.Color.Red;
            this.btnAbort.Location = new System.Drawing.Point(32, 482);
            this.btnAbort.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(699, 107);
            this.btnAbort.TabIndex = 36;
            this.btnAbort.Text = "ABORT";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // btnAutoBedLevel
            // 
            this.btnAutoBedLevel.Location = new System.Drawing.Point(32, 255);
            this.btnAutoBedLevel.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnAutoBedLevel.Name = "btnAutoBedLevel";
            this.btnAutoBedLevel.Size = new System.Drawing.Size(341, 107);
            this.btnAutoBedLevel.TabIndex = 37;
            this.btnAutoBedLevel.Text = "Auto Bed Level";
            this.btnAutoBedLevel.UseVisualStyleBackColor = true;
            this.btnAutoBedLevel.Click += new System.EventHandler(this.btnAutoBedLevel_Click);
            // 
            // lblRetract
            // 
            this.lblRetract.AutoSize = true;
            this.lblRetract.Location = new System.Drawing.Point(1619, 153);
            this.lblRetract.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRetract.Name = "lblRetract";
            this.lblRetract.Size = new System.Drawing.Size(105, 32);
            this.lblRetract.TabIndex = 38;
            this.lblRetract.Text = "Retract";
            // 
            // btnRetract
            // 
            this.btnRetract.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnRetract.Location = new System.Drawing.Point(1595, 191);
            this.btnRetract.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnRetract.Name = "btnRetract";
            this.btnRetract.Size = new System.Drawing.Size(165, 117);
            this.btnRetract.TabIndex = 39;
            this.btnRetract.UseVisualStyleBackColor = true;
            this.btnRetract.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseDown);
            this.btnRetract.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseUp);
            // 
            // btnExtrude
            // 
            this.btnExtrude.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnExtrude.Location = new System.Drawing.Point(1811, 191);
            this.btnExtrude.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnExtrude.Name = "btnExtrude";
            this.btnExtrude.Size = new System.Drawing.Size(165, 117);
            this.btnExtrude.TabIndex = 40;
            this.btnExtrude.UseVisualStyleBackColor = true;
            this.btnExtrude.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseDown);
            this.btnExtrude.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseUp);
            // 
            // lblExtrude
            // 
            this.lblExtrude.AutoSize = true;
            this.lblExtrude.Location = new System.Drawing.Point(1835, 153);
            this.lblExtrude.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblExtrude.Name = "lblExtrude";
            this.lblExtrude.Size = new System.Drawing.Size(112, 32);
            this.lblExtrude.TabIndex = 41;
            this.lblExtrude.Text = "Extrude";
            // 
            // lblExtrusionSpeed
            // 
            this.lblExtrusionSpeed.AutoSize = true;
            this.lblExtrusionSpeed.Location = new System.Drawing.Point(1269, 153);
            this.lblExtrusionSpeed.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblExtrusionSpeed.Name = "lblExtrusionSpeed";
            this.lblExtrusionSpeed.Size = new System.Drawing.Size(231, 32);
            this.lblExtrusionSpeed.TabIndex = 42;
            this.lblExtrusionSpeed.Text = "Extrusion Speed:";
            // 
            // extruderUpDown
            // 
            this.extruderUpDown.Location = new System.Drawing.Point(1275, 191);
            this.extruderUpDown.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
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
            this.extruderUpDown.Size = new System.Drawing.Size(267, 38);
            this.extruderUpDown.TabIndex = 43;
            this.extruderUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnResetLimit
            // 
            this.btnResetLimit.Location = new System.Drawing.Point(1813, 634);
            this.btnResetLimit.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnResetLimit.Name = "btnResetLimit";
            this.btnResetLimit.Size = new System.Drawing.Size(179, 55);
            this.btnResetLimit.TabIndex = 44;
            this.btnResetLimit.Text = "Reset Limit";
            this.btnResetLimit.UseVisualStyleBackColor = true;
            this.btnResetLimit.Click += new System.EventHandler(this.btnResetLimit_Click);
            // 
            // BtnReset
            // 
            this.BtnReset.Location = new System.Drawing.Point(392, 367);
            this.BtnReset.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.BtnReset.Name = "BtnReset";
            this.BtnReset.Size = new System.Drawing.Size(339, 107);
            this.BtnReset.TabIndex = 45;
            this.BtnReset.Text = "Release Abort Latch";
            this.BtnReset.UseVisualStyleBackColor = true;
            this.BtnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // btnRecover
            // 
            this.btnRecover.Location = new System.Drawing.Point(107, 48);
            this.btnRecover.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnRecover.Name = "btnRecover";
            this.btnRecover.Size = new System.Drawing.Size(251, 55);
            this.btnRecover.TabIndex = 46;
            this.btnRecover.Text = "Recover HSE";
            this.btnRecover.UseVisualStyleBackColor = true;
            this.btnRecover.Click += new System.EventHandler(this.btnRecover_Click);
            // 
            // btnStartTouch
            // 
            this.btnStartTouch.Location = new System.Drawing.Point(107, 448);
            this.btnStartTouch.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStartTouch.Name = "btnStartTouch";
            this.btnStartTouch.Size = new System.Drawing.Size(251, 55);
            this.btnStartTouch.TabIndex = 47;
            this.btnStartTouch.Text = "Start Touch";
            this.btnStartTouch.UseVisualStyleBackColor = true;
            this.btnStartTouch.Click += new System.EventHandler(this.btnStartTouch_Click);
            // 
            // btnResetUP
            // 
            this.btnResetUP.Location = new System.Drawing.Point(107, 248);
            this.btnResetUP.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnResetUP.Name = "btnResetUP";
            this.btnResetUP.Size = new System.Drawing.Size(251, 55);
            this.btnResetUP.TabIndex = 48;
            this.btnResetUP.Text = "Reset UP";
            this.btnResetUP.UseVisualStyleBackColor = true;
            this.btnResetUP.Click += new System.EventHandler(this.btnResetUP_Click);
            // 
            // tbZJogSpeed
            // 
            this.tbZJogSpeed.Location = new System.Drawing.Point(1659, 43);
            this.tbZJogSpeed.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbZJogSpeed.Name = "tbZJogSpeed";
            this.tbZJogSpeed.Size = new System.Drawing.Size(137, 38);
            this.tbZJogSpeed.TabIndex = 56;
            this.tbZJogSpeed.Text = "30";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1453, 50);
            this.label4.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 32);
            this.label4.TabIndex = 57;
            this.label4.Text = "Z JogSpeed";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1453, 138);
            this.label5.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(188, 32);
            this.label5.TabIndex = 59;
            this.label5.Text = "XY JogSpeed";
            // 
            // tbXYJogSpeed
            // 
            this.tbXYJogSpeed.Location = new System.Drawing.Point(1659, 131);
            this.tbXYJogSpeed.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbXYJogSpeed.Name = "tbXYJogSpeed";
            this.tbXYJogSpeed.Size = new System.Drawing.Size(137, 38);
            this.tbXYJogSpeed.TabIndex = 58;
            this.tbXYJogSpeed.Text = "50";
            // 
            // btnDownFirstLayer
            // 
            this.btnDownFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnDownFirstLayer.Location = new System.Drawing.Point(341, 81);
            this.btnDownFirstLayer.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnDownFirstLayer.Name = "btnDownFirstLayer";
            this.btnDownFirstLayer.Size = new System.Drawing.Size(59, 38);
            this.btnDownFirstLayer.TabIndex = 61;
            this.btnDownFirstLayer.UseVisualStyleBackColor = true;
            this.btnDownFirstLayer.Click += new System.EventHandler(this.btnDownFirstLayer_Click);
            // 
            // btnUpFirstLayer
            // 
            this.btnUpFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnUpFirstLayer.Location = new System.Drawing.Point(99, 81);
            this.btnUpFirstLayer.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnUpFirstLayer.Name = "btnUpFirstLayer";
            this.btnUpFirstLayer.Size = new System.Drawing.Size(59, 38);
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
            this.numUDfirstLayer.Location = new System.Drawing.Point(173, 79);
            this.numUDfirstLayer.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.numUDfirstLayer.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numUDfirstLayer.Name = "numUDfirstLayer";
            this.numUDfirstLayer.Size = new System.Drawing.Size(152, 38);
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
            this.label6.Location = new System.Drawing.Point(75, 43);
            this.label6.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 32);
            this.label6.TabIndex = 63;
            this.label6.Text = "Thinner";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(315, 43);
            this.label7.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 32);
            this.label7.TabIndex = 64;
            this.label7.Text = "Thicker";
            // 
            // btnBedLevel
            // 
            this.btnBedLevel.Location = new System.Drawing.Point(3576, 262);
            this.btnBedLevel.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnBedLevel.Name = "btnBedLevel";
            this.btnBedLevel.Size = new System.Drawing.Size(384, 57);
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
            this.groupBox3.Location = new System.Drawing.Point(2629, 43);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox3.Size = new System.Drawing.Size(456, 279);
            this.groupBox3.TabIndex = 75;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Bed Adjustment";
            // 
            // btnForceZPos
            // 
            this.btnForceZPos.Location = new System.Drawing.Point(189, 210);
            this.btnForceZPos.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnForceZPos.Name = "btnForceZPos";
            this.btnForceZPos.Size = new System.Drawing.Size(240, 55);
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
            this.nupForceZPosition.Location = new System.Drawing.Point(21, 212);
            this.nupForceZPosition.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.nupForceZPosition.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupForceZPosition.Name = "nupForceZPosition";
            this.nupForceZPosition.Size = new System.Drawing.Size(152, 38);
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
            this.lbTotalAdjustment.Location = new System.Drawing.Point(315, 148);
            this.lbTotalAdjustment.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbTotalAdjustment.Name = "lbTotalAdjustment";
            this.lbTotalAdjustment.Size = new System.Drawing.Size(30, 32);
            this.lbTotalAdjustment.TabIndex = 84;
            this.lbTotalAdjustment.Text = "0";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(123, 148);
            this.label37.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(173, 32);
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
            this.groupBox4.Location = new System.Drawing.Point(773, 362);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox4.Size = new System.Drawing.Size(1829, 227);
            this.groupBox4.TabIndex = 76;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Jog Controls";
            // 
            // btnPark
            // 
            this.btnPark.Location = new System.Drawing.Point(1237, 36);
            this.btnPark.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnPark.Name = "btnPark";
            this.btnPark.Size = new System.Drawing.Size(200, 143);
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
            this.groupBox5.Location = new System.Drawing.Point(2629, 334);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox5.Size = new System.Drawing.Size(456, 522);
            this.groupBox5.TabIndex = 77;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Utilities";
            // 
            // btnCommutateAxes
            // 
            this.btnCommutateAxes.Location = new System.Drawing.Point(107, 382);
            this.btnCommutateAxes.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnCommutateAxes.Name = "btnCommutateAxes";
            this.btnCommutateAxes.Size = new System.Drawing.Size(251, 55);
            this.btnCommutateAxes.TabIndex = 52;
            this.btnCommutateAxes.Text = "Phase XY Axes";
            this.btnCommutateAxes.UseVisualStyleBackColor = true;
            this.btnCommutateAxes.Click += new System.EventHandler(this.btnCommutateAxes_Click);
            // 
            // btnConnectAxes
            // 
            this.btnConnectAxes.Location = new System.Drawing.Point(107, 315);
            this.btnConnectAxes.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnConnectAxes.Name = "btnConnectAxes";
            this.btnConnectAxes.Size = new System.Drawing.Size(251, 55);
            this.btnConnectAxes.TabIndex = 51;
            this.btnConnectAxes.Text = "Connect Axes";
            this.btnConnectAxes.UseVisualStyleBackColor = true;
            this.btnConnectAxes.Click += new System.EventHandler(this.btnConnectAxes_Click);
            // 
            // btnCheckSystem
            // 
            this.btnCheckSystem.Location = new System.Drawing.Point(107, 114);
            this.btnCheckSystem.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnCheckSystem.Name = "btnCheckSystem";
            this.btnCheckSystem.Size = new System.Drawing.Size(251, 55);
            this.btnCheckSystem.TabIndex = 50;
            this.btnCheckSystem.Text = "CheckSystem";
            this.btnCheckSystem.UseVisualStyleBackColor = true;
            this.btnCheckSystem.Click += new System.EventHandler(this.btnCheckSystem_Click);
            // 
            // btnPrepareMachine
            // 
            this.btnPrepareMachine.Location = new System.Drawing.Point(107, 181);
            this.btnPrepareMachine.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnPrepareMachine.Name = "btnPrepareMachine";
            this.btnPrepareMachine.Size = new System.Drawing.Size(251, 55);
            this.btnPrepareMachine.TabIndex = 49;
            this.btnPrepareMachine.Text = "PrepareMachine";
            this.btnPrepareMachine.UseVisualStyleBackColor = true;
            this.btnPrepareMachine.Click += new System.EventHandler(this.btnPrepareMachine_Click);
            // 
            // btnOpenLatestDataLog
            // 
            this.btnOpenLatestDataLog.Location = new System.Drawing.Point(109, 165);
            this.btnOpenLatestDataLog.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnOpenLatestDataLog.Name = "btnOpenLatestDataLog";
            this.btnOpenLatestDataLog.Size = new System.Drawing.Size(251, 55);
            this.btnOpenLatestDataLog.TabIndex = 53;
            this.btnOpenLatestDataLog.Text = "OpenLatestDataLog";
            this.btnOpenLatestDataLog.UseVisualStyleBackColor = true;
            this.btnOpenLatestDataLog.Click += new System.EventHandler(this.btnOpenLatestDataLog_Click);
            // 
            // btnStopDataLogging
            // 
            this.btnStopDataLogging.Location = new System.Drawing.Point(109, 105);
            this.btnStopDataLogging.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStopDataLogging.Name = "btnStopDataLogging";
            this.btnStopDataLogging.Size = new System.Drawing.Size(251, 55);
            this.btnStopDataLogging.TabIndex = 52;
            this.btnStopDataLogging.Text = "StopDataLogging";
            this.btnStopDataLogging.UseVisualStyleBackColor = true;
            this.btnStopDataLogging.Click += new System.EventHandler(this.btnStopDataLogging_Click);
            // 
            // btnStartDataLogging
            // 
            this.btnStartDataLogging.Location = new System.Drawing.Point(109, 43);
            this.btnStartDataLogging.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStartDataLogging.Name = "btnStartDataLogging";
            this.btnStartDataLogging.Size = new System.Drawing.Size(251, 55);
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
            this.groupBox6.Location = new System.Drawing.Point(3099, 43);
            this.groupBox6.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox6.Size = new System.Drawing.Size(461, 279);
            this.groupBox6.TabIndex = 78;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Data Logging";
            // 
            // cbAutoStartStop
            // 
            this.cbAutoStartStop.AutoSize = true;
            this.cbAutoStartStop.Checked = true;
            this.cbAutoStartStop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbAutoStartStop.Location = new System.Drawing.Point(109, 224);
            this.cbAutoStartStop.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbAutoStartStop.Name = "cbAutoStartStop";
            this.cbAutoStartStop.Size = new System.Drawing.Size(245, 36);
            this.cbAutoStartStop.TabIndex = 54;
            this.cbAutoStartStop.Text = "Auto Start/Stop";
            this.cbAutoStartStop.UseVisualStyleBackColor = true;
            // 
            // btnStopCNC
            // 
            this.btnStopCNC.Location = new System.Drawing.Point(96, 41);
            this.btnStopCNC.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStopCNC.Name = "btnStopCNC";
            this.btnStopCNC.Size = new System.Drawing.Size(251, 55);
            this.btnStopCNC.TabIndex = 51;
            this.btnStopCNC.Text = "Stop";
            this.btnStopCNC.UseVisualStyleBackColor = true;
            this.btnStopCNC.Click += new System.EventHandler(this.btnStopCNC_Click);
            // 
            // btnPauseCNC
            // 
            this.btnPauseCNC.Location = new System.Drawing.Point(96, 110);
            this.btnPauseCNC.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnPauseCNC.Name = "btnPauseCNC";
            this.btnPauseCNC.Size = new System.Drawing.Size(251, 55);
            this.btnPauseCNC.TabIndex = 79;
            this.btnPauseCNC.Text = "Pause";
            this.btnPauseCNC.UseVisualStyleBackColor = true;
            this.btnPauseCNC.Click += new System.EventHandler(this.btnPauseCNC_Click);
            // 
            // btnResumeCNC
            // 
            this.btnResumeCNC.Location = new System.Drawing.Point(96, 179);
            this.btnResumeCNC.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnResumeCNC.Name = "btnResumeCNC";
            this.btnResumeCNC.Size = new System.Drawing.Size(251, 55);
            this.btnResumeCNC.TabIndex = 80;
            this.btnResumeCNC.Text = "Resume";
            this.btnResumeCNC.UseVisualStyleBackColor = true;
            this.btnResumeCNC.Click += new System.EventHandler(this.btnResumeCNC_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(808, 150);
            this.label9.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(136, 32);
            this.label9.TabIndex = 81;
            this.label9.Text = "Feedrate:";
            // 
            // lbFeedrate
            // 
            this.lbFeedrate.AutoSize = true;
            this.lbFeedrate.Location = new System.Drawing.Point(965, 150);
            this.lbFeedrate.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbFeedrate.Name = "lbFeedrate";
            this.lbFeedrate.Size = new System.Drawing.Size(30, 32);
            this.lbFeedrate.TabIndex = 82;
            this.lbFeedrate.Text = "0";
            // 
            // tbFeedrateOverride
            // 
            this.tbFeedrateOverride.LargeChange = 20;
            this.tbFeedrateOverride.Location = new System.Drawing.Point(795, 241);
            this.tbFeedrateOverride.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbFeedrateOverride.Maximum = 200;
            this.tbFeedrateOverride.Minimum = 10;
            this.tbFeedrateOverride.Name = "tbFeedrateOverride";
            this.tbFeedrateOverride.Size = new System.Drawing.Size(344, 114);
            this.tbFeedrateOverride.TabIndex = 83;
            this.tbFeedrateOverride.TickFrequency = 10;
            this.tbFeedrateOverride.Value = 100;
            this.tbFeedrateOverride.Scroll += new System.EventHandler(this.tbFeedrateOverride_Scroll);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(808, 196);
            this.label10.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(131, 32);
            this.label10.TabIndex = 84;
            this.label10.Text = "Override:";
            // 
            // lbFeedrateOverride
            // 
            this.lbFeedrateOverride.AutoSize = true;
            this.lbFeedrateOverride.Location = new System.Drawing.Point(965, 193);
            this.lbFeedrateOverride.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbFeedrateOverride.Name = "lbFeedrateOverride";
            this.lbFeedrateOverride.Size = new System.Drawing.Size(30, 32);
            this.lbFeedrateOverride.TabIndex = 85;
            this.lbFeedrateOverride.Text = "0";
            // 
            // btnDoStep
            // 
            this.btnDoStep.Location = new System.Drawing.Point(19, 250);
            this.btnDoStep.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnDoStep.Name = "btnDoStep";
            this.btnDoStep.Size = new System.Drawing.Size(155, 55);
            this.btnDoStep.TabIndex = 86;
            this.btnDoStep.Text = "Do Step";
            this.btnDoStep.UseVisualStyleBackColor = true;
            this.btnDoStep.Click += new System.EventHandler(this.btnDoStep_Click);
            // 
            // cbStepMode
            // 
            this.cbStepMode.AutoSize = true;
            this.cbStepMode.Location = new System.Drawing.Point(192, 258);
            this.cbStepMode.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbStepMode.Name = "cbStepMode";
            this.cbStepMode.Size = new System.Drawing.Size(189, 36);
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
            this.groupBox7.Location = new System.Drawing.Point(3099, 334);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox7.Size = new System.Drawing.Size(448, 522);
            this.groupBox7.TabIndex = 88;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "CNC controls";
            // 
            // buttonHelp
            // 
            this.buttonHelp.Location = new System.Drawing.Point(19, 370);
            this.buttonHelp.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(429, 107);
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
            this.groupBox8.Location = new System.Drawing.Point(2021, 596);
            this.groupBox8.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox8.Size = new System.Drawing.Size(587, 821);
            this.groupBox8.TabIndex = 89;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Peripherals";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(483, 503);
            this.label11.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(78, 32);
            this.label11.TabIndex = 109;
            this.label11.Text = "Volts";
            // 
            // lbVolts
            // 
            this.lbVolts.AutoSize = true;
            this.lbVolts.Location = new System.Drawing.Point(403, 503);
            this.lbVolts.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbVolts.Name = "lbVolts";
            this.lbVolts.Size = new System.Drawing.Size(30, 32);
            this.lbVolts.TabIndex = 108;
            this.lbVolts.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(496, 379);
            this.label3.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 32);
            this.label3.TabIndex = 98;
            this.label3.Text = "ms";
            // 
            // nudTestTime
            // 
            this.nudTestTime.Location = new System.Drawing.Point(253, 379);
            this.nudTestTime.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.nudTestTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudTestTime.Name = "nudTestTime";
            this.nudTestTime.Size = new System.Drawing.Size(219, 38);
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
            this.lbWarningStatus.Location = new System.Drawing.Point(248, 639);
            this.lbWarningStatus.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbWarningStatus.Name = "lbWarningStatus";
            this.lbWarningStatus.Size = new System.Drawing.Size(72, 32);
            this.lbWarningStatus.TabIndex = 107;
            this.lbWarningStatus.Text = "True";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(27, 639);
            this.label13.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(208, 32);
            this.label13.TabIndex = 106;
            this.label13.Text = "Warning Signal";
            // 
            // lbLaserStatus
            // 
            this.lbLaserStatus.AutoSize = true;
            this.lbLaserStatus.Location = new System.Drawing.Point(248, 584);
            this.lbLaserStatus.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbLaserStatus.Name = "lbLaserStatus";
            this.lbLaserStatus.Size = new System.Drawing.Size(56, 32);
            this.lbLaserStatus.TabIndex = 105;
            this.lbLaserStatus.Text = "ON";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(27, 584);
            this.label8.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(173, 32);
            this.label8.TabIndex = 104;
            this.label8.Text = "Laser Status";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 537);
            this.label1.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 32);
            this.label1.TabIndex = 102;
            this.label1.Text = "Error Signal";
            // 
            // lbLaserErrorSignal
            // 
            this.lbLaserErrorSignal.AutoSize = true;
            this.lbLaserErrorSignal.Location = new System.Drawing.Point(248, 537);
            this.lbLaserErrorSignal.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbLaserErrorSignal.Name = "lbLaserErrorSignal";
            this.lbLaserErrorSignal.Size = new System.Drawing.Size(72, 32);
            this.lbLaserErrorSignal.TabIndex = 103;
            this.lbLaserErrorSignal.Text = "True";
            // 
            // cbLaserAiming
            // 
            this.cbLaserAiming.AutoSize = true;
            this.cbLaserAiming.Location = new System.Drawing.Point(277, 305);
            this.cbLaserAiming.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbLaserAiming.Name = "cbLaserAiming";
            this.cbLaserAiming.Size = new System.Drawing.Size(237, 36);
            this.cbLaserAiming.TabIndex = 101;
            this.cbLaserAiming.Text = "Enable Aiming";
            this.cbLaserAiming.UseVisualStyleBackColor = true;
            this.cbLaserAiming.CheckedChanged += new System.EventHandler(this.cbLaserAiming_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(485, 453);
            this.label2.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 32);
            this.label2.TabIndex = 100;
            this.label2.Text = "Watts";
            // 
            // lbLaserPower
            // 
            this.lbLaserPower.AutoSize = true;
            this.lbLaserPower.Location = new System.Drawing.Point(403, 453);
            this.lbLaserPower.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbLaserPower.Name = "lbLaserPower";
            this.lbLaserPower.Size = new System.Drawing.Size(30, 32);
            this.lbLaserPower.TabIndex = 98;
            this.lbLaserPower.Text = "0";
            // 
            // btnStartLaser
            // 
            this.btnStartLaser.Location = new System.Drawing.Point(32, 370);
            this.btnStartLaser.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStartLaser.Name = "btnStartLaser";
            this.btnStartLaser.Size = new System.Drawing.Size(200, 55);
            this.btnStartLaser.TabIndex = 98;
            this.btnStartLaser.Text = "Test Fire";
            this.btnStartLaser.UseVisualStyleBackColor = true;
            this.btnStartLaser.Click += new System.EventHandler(this.btnStartLaser_Click);
            // 
            // tbLaserPower
            // 
            this.tbLaserPower.Location = new System.Drawing.Point(21, 453);
            this.tbLaserPower.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbLaserPower.Maximum = 100;
            this.tbLaserPower.Name = "tbLaserPower";
            this.tbLaserPower.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tbLaserPower.Size = new System.Drawing.Size(376, 114);
            this.tbLaserPower.TabIndex = 98;
            this.tbLaserPower.TickFrequency = 10;
            this.tbLaserPower.Scroll += new System.EventHandler(this.tbLaserPower_Scroll);
            // 
            // cbEnableLaser
            // 
            this.cbEnableLaser.AutoSize = true;
            this.cbEnableLaser.Location = new System.Drawing.Point(32, 308);
            this.cbEnableLaser.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbEnableLaser.Name = "cbEnableLaser";
            this.cbEnableLaser.Size = new System.Drawing.Size(220, 36);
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
            this.cbBVLights.Location = new System.Drawing.Point(296, 148);
            this.cbBVLights.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbBVLights.Name = "cbBVLights";
            this.cbBVLights.Size = new System.Drawing.Size(174, 36);
            this.cbBVLights.TabIndex = 89;
            this.cbBVLights.Text = "BV Lights";
            this.cbBVLights.UseVisualStyleBackColor = true;
            this.cbBVLights.CheckedChanged += new System.EventHandler(this.cbBVLights_CheckedChanged);
            // 
            // cbArgonValve
            // 
            this.cbArgonValve.AutoSize = true;
            this.cbArgonValve.Location = new System.Drawing.Point(40, 148);
            this.cbArgonValve.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbArgonValve.Name = "cbArgonValve";
            this.cbArgonValve.Size = new System.Drawing.Size(207, 36);
            this.cbArgonValve.TabIndex = 88;
            this.cbArgonValve.Text = "Argon Valve";
            this.cbArgonValve.UseVisualStyleBackColor = true;
            this.cbArgonValve.CheckedChanged += new System.EventHandler(this.cbArgonValve_CheckedChange);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(277, 76);
            this.label14.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(183, 32);
            this.label14.TabIndex = 79;
            this.label14.Text = "Safety Status";
            // 
            // lbRelay
            // 
            this.lbRelay.AutoSize = true;
            this.lbRelay.Location = new System.Drawing.Point(480, 76);
            this.lbRelay.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbRelay.Name = "lbRelay";
            this.lbRelay.Size = new System.Drawing.Size(55, 32);
            this.lbRelay.TabIndex = 79;
            this.lbRelay.Text = "OK";
            // 
            // btnCloseRelay
            // 
            this.btnCloseRelay.Location = new System.Drawing.Point(16, 64);
            this.btnCloseRelay.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnCloseRelay.Name = "btnCloseRelay";
            this.btnCloseRelay.Size = new System.Drawing.Size(251, 55);
            this.btnCloseRelay.TabIndex = 51;
            this.btnCloseRelay.Text = "Close Relay";
            this.btnCloseRelay.UseVisualStyleBackColor = true;
            this.btnCloseRelay.Click += new System.EventHandler(this.btnCloseRelay_Click);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(280, 145);
            this.label22.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(125, 32);
            this.label22.TabIndex = 69;
            this.label22.Text = "Samples";
            // 
            // tbCalSamples
            // 
            this.tbCalSamples.Location = new System.Drawing.Point(421, 138);
            this.tbCalSamples.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalSamples.Name = "tbCalSamples";
            this.tbCalSamples.Size = new System.Drawing.Size(137, 38);
            this.tbCalSamples.TabIndex = 68;
            this.tbCalSamples.Text = "3";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(613, 145);
            this.label21.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(84, 32);
            this.label21.TabIndex = 67;
            this.label21.Text = "Min Z";
            // 
            // tbCalMinZ
            // 
            this.tbCalMinZ.Location = new System.Drawing.Point(715, 138);
            this.tbCalMinZ.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalMinZ.Name = "tbCalMinZ";
            this.tbCalMinZ.Size = new System.Drawing.Size(137, 38);
            this.tbCalMinZ.TabIndex = 66;
            this.tbCalMinZ.Text = "-1";
            // 
            // btnStartGridProbe
            // 
            this.btnStartGridProbe.Location = new System.Drawing.Point(24, 200);
            this.btnStartGridProbe.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStartGridProbe.Name = "btnStartGridProbe";
            this.btnStartGridProbe.Size = new System.Drawing.Size(251, 55);
            this.btnStartGridProbe.TabIndex = 65;
            this.btnStartGridProbe.Text = "Start Grid Probe";
            this.btnStartGridProbe.UseVisualStyleBackColor = true;
            this.btnStartGridProbe.Click += new System.EventHandler(this.btnStartGridProbe_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(600, 83);
            this.label17.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(99, 32);
            this.label17.TabIndex = 64;
            this.label17.Text = "Y Num";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(600, 21);
            this.label20.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(99, 32);
            this.label20.TabIndex = 63;
            this.label20.Text = "X Num";
            // 
            // tbCalGridY
            // 
            this.tbCalGridY.Location = new System.Drawing.Point(715, 76);
            this.tbCalGridY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalGridY.Name = "tbCalGridY";
            this.tbCalGridY.Size = new System.Drawing.Size(137, 38);
            this.tbCalGridY.TabIndex = 62;
            this.tbCalGridY.Text = "5";
            // 
            // tbCalGridX
            // 
            this.tbCalGridX.Location = new System.Drawing.Point(715, 14);
            this.tbCalGridX.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalGridX.Name = "tbCalGridX";
            this.tbCalGridX.Size = new System.Drawing.Size(137, 38);
            this.tbCalGridX.TabIndex = 61;
            this.tbCalGridX.Text = "5";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(320, 83);
            this.label18.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(77, 32);
            this.label18.TabIndex = 60;
            this.label18.Text = "Y Inc";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(320, 21);
            this.label19.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(77, 32);
            this.label19.TabIndex = 59;
            this.label19.Text = "X Inc";
            // 
            // tbCalIncY
            // 
            this.tbCalIncY.Location = new System.Drawing.Point(421, 76);
            this.tbCalIncY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalIncY.Name = "tbCalIncY";
            this.tbCalIncY.Size = new System.Drawing.Size(137, 38);
            this.tbCalIncY.TabIndex = 57;
            this.tbCalIncY.Text = "1.0";
            // 
            // tbCalIncX
            // 
            this.tbCalIncX.Location = new System.Drawing.Point(421, 14);
            this.tbCalIncX.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalIncX.Name = "tbCalIncX";
            this.tbCalIncX.Size = new System.Drawing.Size(137, 38);
            this.tbCalIncX.TabIndex = 56;
            this.tbCalIncX.Text = "1.0";
            // 
            // labelGridStartZ
            // 
            this.labelGridStartZ.AutoSize = true;
            this.labelGridStartZ.Location = new System.Drawing.Point(19, 145);
            this.labelGridStartZ.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.labelGridStartZ.Name = "labelGridStartZ";
            this.labelGridStartZ.Size = new System.Drawing.Size(98, 32);
            this.labelGridStartZ.TabIndex = 55;
            this.labelGridStartZ.Text = "Start Z";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(19, 21);
            this.label16.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(100, 32);
            this.label16.TabIndex = 53;
            this.label16.Text = "Start X";
            // 
            // tbCalStartZ
            // 
            this.tbCalStartZ.Location = new System.Drawing.Point(133, 138);
            this.tbCalStartZ.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalStartZ.Name = "tbCalStartZ";
            this.tbCalStartZ.Size = new System.Drawing.Size(137, 38);
            this.tbCalStartZ.TabIndex = 51;
            this.tbCalStartZ.Text = "0";
            // 
            // tbCalStartY
            // 
            this.tbCalStartY.Location = new System.Drawing.Point(133, 76);
            this.tbCalStartY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalStartY.Name = "tbCalStartY";
            this.tbCalStartY.Size = new System.Drawing.Size(137, 38);
            this.tbCalStartY.TabIndex = 50;
            this.tbCalStartY.Text = "0";
            // 
            // tbCalStartX
            // 
            this.tbCalStartX.Location = new System.Drawing.Point(133, 14);
            this.tbCalStartX.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalStartX.Name = "tbCalStartX";
            this.tbCalStartX.Size = new System.Drawing.Size(137, 38);
            this.tbCalStartX.TabIndex = 49;
            this.tbCalStartX.Text = "100";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(2616, 870);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(944, 458);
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
            this.tabPage2.Location = new System.Drawing.Point(10, 48);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage2.Size = new System.Drawing.Size(924, 400);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Toolhead 0";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSaveOffset
            // 
            this.btnSaveOffset.Location = new System.Drawing.Point(21, 241);
            this.btnSaveOffset.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSaveOffset.Name = "btnSaveOffset";
            this.btnSaveOffset.Size = new System.Drawing.Size(251, 55);
            this.btnSaveOffset.TabIndex = 51;
            this.btnSaveOffset.Text = "Save Offsets";
            this.btnSaveOffset.UseVisualStyleBackColor = true;
            this.btnSaveOffset.Click += new System.EventHandler(this.btnSaveOffsets_Click);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(120, 7);
            this.label26.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(157, 32);
            this.label26.TabIndex = 62;
            this.label26.Text = "CNC Offset";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(13, 52);
            this.label23.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(33, 32);
            this.label23.TabIndex = 59;
            this.label23.Text = "X";
            // 
            // tbT0offsetX
            // 
            this.tbT0offsetX.Location = new System.Drawing.Point(128, 45);
            this.tbT0offsetX.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbT0offsetX.Name = "tbT0offsetX";
            this.tbT0offsetX.Size = new System.Drawing.Size(137, 38);
            this.tbT0offsetX.TabIndex = 56;
            this.tbT0offsetX.Text = "0";
            // 
            // tbT0offsetY
            // 
            this.tbT0offsetY.Location = new System.Drawing.Point(128, 107);
            this.tbT0offsetY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbT0offsetY.Name = "tbT0offsetY";
            this.tbT0offsetY.Size = new System.Drawing.Size(137, 38);
            this.tbT0offsetY.TabIndex = 57;
            this.tbT0offsetY.Text = "0";
            // 
            // tbT0offsetZ
            // 
            this.tbT0offsetZ.Location = new System.Drawing.Point(128, 169);
            this.tbT0offsetZ.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbT0offsetZ.Name = "tbT0offsetZ";
            this.tbT0offsetZ.Size = new System.Drawing.Size(137, 38);
            this.tbT0offsetZ.TabIndex = 58;
            this.tbT0offsetZ.Text = "0";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(13, 114);
            this.label24.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(33, 32);
            this.label24.TabIndex = 60;
            this.label24.Text = "Y";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(13, 176);
            this.label25.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(31, 32);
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
            this.tabPage1.Location = new System.Drawing.Point(10, 48);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage1.Size = new System.Drawing.Size(924, 400);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Manual Calibration";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(549, 262);
            this.label34.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(152, 32);
            this.label34.TabIndex = 72;
            this.label34.Text = "CSV Prefix";
            // 
            // tbCSVPrefix
            // 
            this.tbCSVPrefix.Location = new System.Drawing.Point(715, 255);
            this.tbCSVPrefix.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCSVPrefix.Name = "tbCSVPrefix";
            this.tbCSVPrefix.Size = new System.Drawing.Size(137, 38);
            this.tbCSVPrefix.TabIndex = 71;
            this.tbCSVPrefix.Text = "3";
            // 
            // cbSaveGridCSV
            // 
            this.cbSaveGridCSV.AutoSize = true;
            this.cbSaveGridCSV.Location = new System.Drawing.Point(555, 200);
            this.cbSaveGridCSV.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbSaveGridCSV.Name = "cbSaveGridCSV";
            this.cbSaveGridCSV.Size = new System.Drawing.Size(243, 36);
            this.cbSaveGridCSV.TabIndex = 70;
            this.cbSaveGridCSV.Text = "Save Grid CSV";
            this.cbSaveGridCSV.UseVisualStyleBackColor = true;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(19, 83);
            this.label35.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(100, 32);
            this.label35.TabIndex = 54;
            this.label35.Text = "Start Y";
            // 
            // btnBedMapping
            // 
            this.btnBedMapping.Location = new System.Drawing.Point(37, 367);
            this.btnBedMapping.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnBedMapping.Name = "btnBedMapping";
            this.btnBedMapping.Size = new System.Drawing.Size(341, 107);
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
            this.bgTopoControls.Location = new System.Drawing.Point(2325, 43);
            this.bgTopoControls.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.bgTopoControls.Name = "bgTopoControls";
            this.bgTopoControls.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.bgTopoControls.Size = new System.Drawing.Size(283, 279);
            this.bgTopoControls.TabIndex = 94;
            this.bgTopoControls.TabStop = false;
            this.bgTopoControls.Text = "Topo Enable";
            // 
            // rbtnEnableT0_Topo
            // 
            this.rbtnEnableT0_Topo.AutoSize = true;
            this.rbtnEnableT0_Topo.Location = new System.Drawing.Point(19, 160);
            this.rbtnEnableT0_Topo.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.rbtnEnableT0_Topo.Name = "rbtnEnableT0_Topo";
            this.rbtnEnableT0_Topo.Size = new System.Drawing.Size(181, 36);
            this.rbtnEnableT0_Topo.TabIndex = 3;
            this.rbtnEnableT0_Topo.Text = "Enable T0";
            this.rbtnEnableT0_Topo.UseVisualStyleBackColor = true;
            this.rbtnEnableT0_Topo.CheckedChanged += new System.EventHandler(this.rbtnEnableT0_Topo_CheckedChanged);
            // 
            // rbtnEnable_Topo
            // 
            this.rbtnEnable_Topo.AutoSize = true;
            this.rbtnEnable_Topo.Enabled = false;
            this.rbtnEnable_Topo.Location = new System.Drawing.Point(16, 105);
            this.rbtnEnable_Topo.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.rbtnEnable_Topo.Name = "rbtnEnable_Topo";
            this.rbtnEnable_Topo.Size = new System.Drawing.Size(141, 36);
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
            this.rbtnDisableTopo.Location = new System.Drawing.Point(19, 55);
            this.rbtnDisableTopo.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.rbtnDisableTopo.Name = "rbtnDisableTopo";
            this.rbtnDisableTopo.Size = new System.Drawing.Size(147, 36);
            this.rbtnDisableTopo.TabIndex = 0;
            this.rbtnDisableTopo.TabStop = true;
            this.rbtnDisableTopo.Text = "Disable";
            this.rbtnDisableTopo.UseVisualStyleBackColor = true;
            this.rbtnDisableTopo.CheckedChanged += new System.EventHandler(this.rbtnDisableTopo_CheckedChanged);
            // 
            // btnMapBedIteration
            // 
            this.btnMapBedIteration.Location = new System.Drawing.Point(3576, 67);
            this.btnMapBedIteration.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnMapBedIteration.Name = "btnMapBedIteration";
            this.btnMapBedIteration.Size = new System.Drawing.Size(379, 107);
            this.btnMapBedIteration.TabIndex = 95;
            this.btnMapBedIteration.Text = "Map Bed Iterative";
            this.btnMapBedIteration.UseVisualStyleBackColor = true;
            this.btnMapBedIteration.Click += new System.EventHandler(this.btnMapBedIteration_Click);
            // 
            // tbIterations
            // 
            this.tbIterations.Location = new System.Drawing.Point(3813, 200);
            this.tbIterations.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbIterations.Name = "tbIterations";
            this.tbIterations.Size = new System.Drawing.Size(137, 38);
            this.tbIterations.TabIndex = 61;
            this.tbIterations.Text = "30";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(3624, 207);
            this.label43.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(131, 32);
            this.label43.TabIndex = 97;
            this.label43.Text = "Iterations";
            // 
            // btnDisable
            // 
            this.btnDisable.Location = new System.Drawing.Point(2021, 191);
            this.btnDisable.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnDisable.Name = "btnDisable";
            this.btnDisable.Size = new System.Drawing.Size(165, 117);
            this.btnDisable.TabIndex = 98;
            this.btnDisable.Text = "Disable";
            this.btnDisable.UseVisualStyleBackColor = true;
            this.btnDisable.Click += new System.EventHandler(this.btnDisable_Click);
            // 
            // btnCreateABLPoints
            // 
            this.btnCreateABLPoints.Location = new System.Drawing.Point(3579, 596);
            this.btnCreateABLPoints.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnCreateABLPoints.Name = "btnCreateABLPoints";
            this.btnCreateABLPoints.Size = new System.Drawing.Size(384, 57);
            this.btnCreateABLPoints.TabIndex = 100;
            this.btnCreateABLPoints.Text = "Create ABL Points";
            this.btnCreateABLPoints.UseVisualStyleBackColor = true;
            this.btnCreateABLPoints.Click += new System.EventHandler(this.btnCreateABLPoints_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(3595, 539);
            this.label12.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 32);
            this.label12.TabIndex = 101;
            this.label12.Text = "p11";
            // 
            // tbP00y
            // 
            this.tbP00y.Location = new System.Drawing.Point(3837, 472);
            this.tbP00y.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbP00y.Name = "tbP00y";
            this.tbP00y.Size = new System.Drawing.Size(137, 38);
            this.tbP00y.TabIndex = 99;
            this.tbP00y.Text = "1";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(3595, 479);
            this.label15.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(62, 32);
            this.label15.TabIndex = 103;
            this.label15.Text = "p00";
            // 
            // tbP00x
            // 
            this.tbP00x.Location = new System.Drawing.Point(3677, 472);
            this.tbP00x.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbP00x.Name = "tbP00x";
            this.tbP00x.Size = new System.Drawing.Size(137, 38);
            this.tbP00x.TabIndex = 102;
            this.tbP00x.Text = "160";
            // 
            // tbP11x
            // 
            this.tbP11x.Location = new System.Drawing.Point(3677, 532);
            this.tbP11x.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbP11x.Name = "tbP11x";
            this.tbP11x.Size = new System.Drawing.Size(137, 38);
            this.tbP11x.TabIndex = 105;
            this.tbP11x.Text = "270";
            // 
            // tbP11y
            // 
            this.tbP11y.Location = new System.Drawing.Point(3837, 532);
            this.tbP11y.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbP11y.Name = "tbP11y";
            this.tbP11y.Size = new System.Drawing.Size(137, 38);
            this.tbP11y.TabIndex = 104;
            this.tbP11y.Text = "170";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(3715, 422);
            this.label27.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(28, 32);
            this.label27.TabIndex = 106;
            this.label27.Text = "x";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(3888, 422);
            this.label28.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(28, 32);
            this.label28.TabIndex = 107;
            this.label28.Text = "y";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(3579, 744);
            this.button1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(381, 55);
            this.button1.TabIndex = 53;
            this.button1.Text = "Find 0 Bed";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnFind0Bed_Click);
            // 
            // btnDeployBLT
            // 
            this.btnDeployBLT.Location = new System.Drawing.Point(3573, 870);
            this.btnDeployBLT.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnDeployBLT.Name = "btnDeployBLT";
            this.btnDeployBLT.Size = new System.Drawing.Size(381, 55);
            this.btnDeployBLT.TabIndex = 108;
            this.btnDeployBLT.Text = "Deploy BLT";
            this.btnDeployBLT.UseVisualStyleBackColor = true;
            this.btnDeployBLT.Click += new System.EventHandler(this.btnDeployBLT_Click);
            // 
            // btnStowBLT
            // 
            this.btnStowBLT.Location = new System.Drawing.Point(3576, 951);
            this.btnStowBLT.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStowBLT.Name = "btnStowBLT";
            this.btnStowBLT.Size = new System.Drawing.Size(381, 55);
            this.btnStowBLT.TabIndex = 109;
            this.btnStowBLT.Text = "Stow BLT";
            this.btnStowBLT.UseVisualStyleBackColor = true;
            this.btnStowBLT.Click += new System.EventHandler(this.btnStowBLT_Click);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(3576, 1133);
            this.label29.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(216, 32);
            this.label29.TabIndex = 111;
            this.label29.Text = "Used Wire (mm)";
            // 
            // lbWireCounter
            // 
            this.lbWireCounter.AutoSize = true;
            this.lbWireCounter.Location = new System.Drawing.Point(3669, 1180);
            this.lbWireCounter.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbWireCounter.Name = "lbWireCounter";
            this.lbWireCounter.Size = new System.Drawing.Size(30, 32);
            this.lbWireCounter.TabIndex = 110;
            this.lbWireCounter.Text = "0";
            // 
            // btnResetWire
            // 
            this.btnResetWire.Location = new System.Drawing.Point(3813, 1164);
            this.btnResetWire.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnResetWire.Name = "btnResetWire";
            this.btnResetWire.Size = new System.Drawing.Size(192, 55);
            this.btnResetWire.TabIndex = 112;
            this.btnResetWire.Text = "Reset";
            this.btnResetWire.UseVisualStyleBackColor = true;
            this.btnResetWire.Click += new System.EventHandler(this.btnResetWire_Click);
            // 
            // tbarLaserOverride
            // 
            this.tbarLaserOverride.LargeChange = 20;
            this.tbarLaserOverride.Location = new System.Drawing.Point(34, 693);
            this.tbarLaserOverride.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbarLaserOverride.Maximum = 200;
            this.tbarLaserOverride.Minimum = 10;
            this.tbarLaserOverride.Name = "tbarLaserOverride";
            this.tbarLaserOverride.Size = new System.Drawing.Size(514, 114);
            this.tbarLaserOverride.TabIndex = 113;
            this.tbarLaserOverride.TickFrequency = 10;
            this.tbarLaserOverride.Value = 100;
            this.tbarLaserOverride.Scroll += new System.EventHandler(this.tbarLaserOverride_Scroll);
            // 
            // lbLaserOverride
            // 
            this.lbLaserOverride.AutoSize = true;
            this.lbLaserOverride.Location = new System.Drawing.Point(530, 636);
            this.lbLaserOverride.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbLaserOverride.Name = "lbLaserOverride";
            this.lbLaserOverride.Size = new System.Drawing.Size(30, 32);
            this.lbLaserOverride.TabIndex = 114;
            this.lbLaserOverride.Text = "0";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(373, 639);
            this.label31.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(131, 32);
            this.label31.TabIndex = 113;
            this.label31.Text = "Override:";
            // 
            // AgitoTestFormDeD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(4029, 1478);
            this.Controls.Add(this.btnResetWire);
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
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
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
            ((System.ComponentModel.ISupportInitialize)(this.nudTestTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbLaserPower)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.bgTopoControls.ResumeLayout(false);
            this.bgTopoControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbarLaserOverride)).EndInit();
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
    }
}

