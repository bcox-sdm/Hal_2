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
            btnConnect = new System.Windows.Forms.Button();
            btnHome = new System.Windows.Forms.Button();
            btnJogRelative = new System.Windows.Forms.Button();
            btnZero = new System.Windows.Forms.Button();
            btnSelectFile = new System.Windows.Forms.Button();
            btnPrint = new System.Windows.Forms.Button();
            HozzleSetTemp = new System.Windows.Forms.NumericUpDown();
            openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ToolheadDropdown = new System.Windows.Forms.ComboBox();
            lblSelectToolhead = new System.Windows.Forms.Label();
            btnEnableHeater = new System.Windows.Forms.Button();
            btnSetHeaterTemp = new System.Windows.Forms.Button();
            lblEnableSetHozzle = new System.Windows.Forms.Label();
            btnJogToPoint = new System.Windows.Forms.Button();
            lblJogRelative = new System.Windows.Forms.Label();
            lblJogToPoint = new System.Windows.Forms.Label();
            jogRelativeX = new System.Windows.Forms.TextBox();
            jogRelativeY = new System.Windows.Forms.TextBox();
            jogRelativeZ = new System.Windows.Forms.TextBox();
            lblRelativeX = new System.Windows.Forms.Label();
            lblRelativeY = new System.Windows.Forms.Label();
            lblRelativeZ = new System.Windows.Forms.Label();
            lblPointZ = new System.Windows.Forms.Label();
            lblPointY = new System.Windows.Forms.Label();
            lblPointX = new System.Windows.Forms.Label();
            jogPointZ = new System.Windows.Forms.TextBox();
            jogPointY = new System.Windows.Forms.TextBox();
            jogPointX = new System.Windows.Forms.TextBox();
            ToolheadXLimit = new System.Windows.Forms.TrackBar();
            lblLimitX = new System.Windows.Forms.Label();
            LimitValue = new System.Windows.Forms.Label();
            debugText = new System.Windows.Forms.TextBox();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            T0 = new System.Windows.Forms.ToolStripStatusLabel();
            lblX0 = new System.Windows.Forms.ToolStripStatusLabel();
            X0Val = new System.Windows.Forms.ToolStripStatusLabel();
            lbX0Home = new System.Windows.Forms.ToolStripStatusLabel();
            lblY0 = new System.Windows.Forms.ToolStripStatusLabel();
            Y0Val = new System.Windows.Forms.ToolStripStatusLabel();
            lbY0Home = new System.Windows.Forms.ToolStripStatusLabel();
            lblZ0 = new System.Windows.Forms.ToolStripStatusLabel();
            Z0Val = new System.Windows.Forms.ToolStripStatusLabel();
            lbZ1Home = new System.Windows.Forms.ToolStripStatusLabel();
            toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            E0Val = new System.Windows.Forms.ToolStripStatusLabel();
            lblT0 = new System.Windows.Forms.ToolStripStatusLabel();
            T0Val = new System.Windows.Forms.ToolStripStatusLabel();
            lbTouch0 = new System.Windows.Forms.ToolStripStatusLabel();
            Touch0Val = new System.Windows.Forms.ToolStripStatusLabel();
            toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            lbCalVal = new System.Windows.Forms.ToolStripStatusLabel();
            lblBedTemp = new System.Windows.Forms.ToolStripStatusLabel();
            lblBedTempVal = new System.Windows.Forms.ToolStripStatusLabel();
            lblWireTouch = new System.Windows.Forms.ToolStripStatusLabel();
            WireTouchVal = new System.Windows.Forms.ToolStripStatusLabel();
            lblEStopPressed = new System.Windows.Forms.ToolStripStatusLabel();
            EStopPressed = new System.Windows.Forms.ToolStripStatusLabel();
            btnAbort = new System.Windows.Forms.Button();
            btnAutoBedLevel = new System.Windows.Forms.Button();
            lblRetract = new System.Windows.Forms.Label();
            btnRetract = new System.Windows.Forms.Button();
            btnExtrude = new System.Windows.Forms.Button();
            lblExtrude = new System.Windows.Forms.Label();
            lblExtrusionSpeed = new System.Windows.Forms.Label();
            extruderUpDown = new System.Windows.Forms.NumericUpDown();
            btnResetLimit = new System.Windows.Forms.Button();
            BtnReset = new System.Windows.Forms.Button();
            btnRecover = new System.Windows.Forms.Button();
            btnStartTouch = new System.Windows.Forms.Button();
            btnResetUP = new System.Windows.Forms.Button();
            tbZJogSpeed = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            tbXYJogSpeed = new System.Windows.Forms.TextBox();
            btnDownFirstLayer = new System.Windows.Forms.Button();
            btnUpFirstLayer = new System.Windows.Forms.Button();
            numUDfirstLayer = new System.Windows.Forms.NumericUpDown();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            btnBedLevel = new System.Windows.Forms.Button();
            groupBox3 = new System.Windows.Forms.GroupBox();
            btnForceZPos = new System.Windows.Forms.Button();
            nupForceZPosition = new System.Windows.Forms.NumericUpDown();
            lbTotalAdjustment = new System.Windows.Forms.Label();
            label37 = new System.Windows.Forms.Label();
            CurrentLayerText = new System.Windows.Forms.Label();
            label36 = new System.Windows.Forms.Label();
            groupBox4 = new System.Windows.Forms.GroupBox();
            btnPark = new System.Windows.Forms.Button();
            groupBox5 = new System.Windows.Forms.GroupBox();
            btnCommutateAxes = new System.Windows.Forms.Button();
            btnConnectAxes = new System.Windows.Forms.Button();
            btnCheckSystem = new System.Windows.Forms.Button();
            btnPrepareMachine = new System.Windows.Forms.Button();
            btnOpenLatestDataLog = new System.Windows.Forms.Button();
            btnStopDataLogging = new System.Windows.Forms.Button();
            btnStartDataLogging = new System.Windows.Forms.Button();
            statusStripWorker = new System.ComponentModel.BackgroundWorker();
            groupBox6 = new System.Windows.Forms.GroupBox();
            cbAutoStartStop = new System.Windows.Forms.CheckBox();
            btnStopCNC = new System.Windows.Forms.Button();
            btnPauseCNC = new System.Windows.Forms.Button();
            btnResumeCNC = new System.Windows.Forms.Button();
            label9 = new System.Windows.Forms.Label();
            lbFeedrate = new System.Windows.Forms.Label();
            tbFeedrateOverride = new System.Windows.Forms.TrackBar();
            label10 = new System.Windows.Forms.Label();
            lbFeedrateOverride = new System.Windows.Forms.Label();
            btnDoStep = new System.Windows.Forms.Button();
            cbStepMode = new System.Windows.Forms.CheckBox();
            groupBox7 = new System.Windows.Forms.GroupBox();
            buttonHelp = new System.Windows.Forms.Button();
            groupBox8 = new System.Windows.Forms.GroupBox();
            lbLaserOverride = new System.Windows.Forms.Label();
            tbarLaserOverride = new System.Windows.Forms.TrackBar();
            label31 = new System.Windows.Forms.Label();
            label11 = new System.Windows.Forms.Label();
            lbVolts = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            nudTestTime = new System.Windows.Forms.NumericUpDown();
            lbWarningStatus = new System.Windows.Forms.Label();
            label13 = new System.Windows.Forms.Label();
            lbLaserStatus = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            lbLaserErrorSignal = new System.Windows.Forms.Label();
            cbLaserAiming = new System.Windows.Forms.CheckBox();
            label2 = new System.Windows.Forms.Label();
            lbLaserPower = new System.Windows.Forms.Label();
            btnStartLaser = new System.Windows.Forms.Button();
            tbLaserPower = new System.Windows.Forms.TrackBar();
            cbEnableLaser = new System.Windows.Forms.CheckBox();
            cbBVLights = new System.Windows.Forms.CheckBox();
            cbArgonValve = new System.Windows.Forms.CheckBox();
            label14 = new System.Windows.Forms.Label();
            lbRelay = new System.Windows.Forms.Label();
            btnCloseRelay = new System.Windows.Forms.Button();
            label22 = new System.Windows.Forms.Label();
            tbCalSamples = new System.Windows.Forms.TextBox();
            label21 = new System.Windows.Forms.Label();
            tbCalMinZ = new System.Windows.Forms.TextBox();
            btnStartGridProbe = new System.Windows.Forms.Button();
            label17 = new System.Windows.Forms.Label();
            label20 = new System.Windows.Forms.Label();
            tbCalGridY = new System.Windows.Forms.TextBox();
            tbCalGridX = new System.Windows.Forms.TextBox();
            label18 = new System.Windows.Forms.Label();
            label19 = new System.Windows.Forms.Label();
            tbCalIncY = new System.Windows.Forms.TextBox();
            tbCalIncX = new System.Windows.Forms.TextBox();
            labelGridStartZ = new System.Windows.Forms.Label();
            label16 = new System.Windows.Forms.Label();
            tbCalStartZ = new System.Windows.Forms.TextBox();
            tbCalStartY = new System.Windows.Forms.TextBox();
            tbCalStartX = new System.Windows.Forms.TextBox();
            MeltPool = new System.Windows.Forms.TabControl();
            tabPage2 = new System.Windows.Forms.TabPage();
            btnSetOrigin = new System.Windows.Forms.Button();
            tbToolOffset = new System.Windows.Forms.TextBox();
            lblToolOffset = new System.Windows.Forms.Label();
            label30 = new System.Windows.Forms.Label();
            TouchOffsetX = new System.Windows.Forms.TextBox();
            TouchOffsetY = new System.Windows.Forms.TextBox();
            TouchOffsetZ = new System.Windows.Forms.TextBox();
            btnSaveOffset = new System.Windows.Forms.Button();
            label26 = new System.Windows.Forms.Label();
            label23 = new System.Windows.Forms.Label();
            tbT0offsetX = new System.Windows.Forms.TextBox();
            tbT0offsetY = new System.Windows.Forms.TextBox();
            tbT0offsetZ = new System.Windows.Forms.TextBox();
            label24 = new System.Windows.Forms.Label();
            label25 = new System.Windows.Forms.Label();
            tabPage1 = new System.Windows.Forms.TabPage();
            label34 = new System.Windows.Forms.Label();
            tbCSVPrefix = new System.Windows.Forms.TextBox();
            cbSaveGridCSV = new System.Windows.Forms.CheckBox();
            label35 = new System.Windows.Forms.Label();
            tabPage3 = new System.Windows.Forms.TabPage();
            label38 = new System.Windows.Forms.Label();
            btnSaveMeltPoolConstants = new System.Windows.Forms.Button();
            label39 = new System.Windows.Forms.Label();
            tbxMeltPoolCorrectionFactor = new System.Windows.Forms.TextBox();
            label33 = new System.Windows.Forms.Label();
            tbxDesiredMeltPoolD = new System.Windows.Forms.TextBox();
            btnBedMapping = new System.Windows.Forms.Button();
            bgTopoControls = new System.Windows.Forms.GroupBox();
            rbtnEnableT0_Topo = new System.Windows.Forms.RadioButton();
            rbtnEnable_Topo = new System.Windows.Forms.RadioButton();
            rbtnDisableTopo = new System.Windows.Forms.RadioButton();
            btnMapBedIteration = new System.Windows.Forms.Button();
            tbIterations = new System.Windows.Forms.TextBox();
            label43 = new System.Windows.Forms.Label();
            btnDisable = new System.Windows.Forms.Button();
            btnCreateABLPoints = new System.Windows.Forms.Button();
            label12 = new System.Windows.Forms.Label();
            tbP00y = new System.Windows.Forms.TextBox();
            label15 = new System.Windows.Forms.Label();
            tbP00x = new System.Windows.Forms.TextBox();
            tbP11x = new System.Windows.Forms.TextBox();
            tbP11y = new System.Windows.Forms.TextBox();
            label27 = new System.Windows.Forms.Label();
            label28 = new System.Windows.Forms.Label();
            button1 = new System.Windows.Forms.Button();
            btnDeployBLT = new System.Windows.Forms.Button();
            btnStowBLT = new System.Windows.Forms.Button();
            label29 = new System.Windows.Forms.Label();
            lbWireCounter = new System.Windows.Forms.Label();
            btnResetWire = new System.Windows.Forms.Button();
            CurrentFile = new System.Windows.Forms.Label();
            label32 = new System.Windows.Forms.Label();
            richTextBox1 = new System.Windows.Forms.RichTextBox();
            btnMoveToHead = new System.Windows.Forms.Button();
            btnMoveToBLTouchSensor = new System.Windows.Forms.Button();
            PartHeight = new System.Windows.Forms.Label();
            btnMeasureHeight = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)HozzleSetTemp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ToolheadXLimit).BeginInit();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)extruderUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUDfirstLayer).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nupForceZPosition).BeginInit();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbFeedrateOverride).BeginInit();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbarLaserOverride).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTestTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbLaserPower).BeginInit();
            MeltPool.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage3.SuspendLayout();
            bgTopoControls.SuspendLayout();
            SuspendLayout();
            // 
            // btnConnect
            // 
            btnConnect.Location = new System.Drawing.Point(14, 14);
            btnConnect.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new System.Drawing.Size(149, 52);
            btnConnect.TabIndex = 0;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnHome
            // 
            btnHome.Enabled = false;
            btnHome.Location = new System.Drawing.Point(170, 14);
            btnHome.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnHome.Name = "btnHome";
            btnHome.Size = new System.Drawing.Size(149, 52);
            btnHome.TabIndex = 2;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // btnJogRelative
            // 
            btnJogRelative.Enabled = false;
            btnJogRelative.Location = new System.Drawing.Point(446, 17);
            btnJogRelative.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnJogRelative.Name = "btnJogRelative";
            btnJogRelative.Size = new System.Drawing.Size(88, 27);
            btnJogRelative.TabIndex = 3;
            btnJogRelative.Text = "Jog Relative";
            btnJogRelative.UseVisualStyleBackColor = true;
            btnJogRelative.Click += btnJog_Click;
            // 
            // btnZero
            // 
            btnZero.Enabled = false;
            btnZero.Location = new System.Drawing.Point(14, 68);
            btnZero.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnZero.Name = "btnZero";
            btnZero.Size = new System.Drawing.Size(149, 52);
            btnZero.TabIndex = 4;
            btnZero.Text = "Zero Bed";
            btnZero.UseVisualStyleBackColor = true;
            btnZero.Click += btnZero_Click;
            // 
            // btnSelectFile
            // 
            btnSelectFile.Location = new System.Drawing.Point(170, 68);
            btnSelectFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSelectFile.Name = "btnSelectFile";
            btnSelectFile.Size = new System.Drawing.Size(149, 52);
            btnSelectFile.TabIndex = 5;
            btnSelectFile.Text = "Select File";
            btnSelectFile.UseVisualStyleBackColor = true;
            btnSelectFile.Click += btnSelectFile_Click;
            // 
            // btnPrint
            // 
            btnPrint.Enabled = false;
            btnPrint.Location = new System.Drawing.Point(170, 123);
            btnPrint.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new System.Drawing.Size(149, 52);
            btnPrint.TabIndex = 6;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // HozzleSetTemp
            // 
            HozzleSetTemp.Location = new System.Drawing.Point(558, 33);
            HozzleSetTemp.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            HozzleSetTemp.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            HozzleSetTemp.Name = "HozzleSetTemp";
            HozzleSetTemp.Size = new System.Drawing.Size(117, 23);
            HozzleSetTemp.TabIndex = 11;
            HozzleSetTemp.Value = new decimal(new int[] { 220, 0, 0, 0 });
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // ToolheadDropdown
            // 
            ToolheadDropdown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            ToolheadDropdown.FormattingEnabled = true;
            ToolheadDropdown.Location = new System.Drawing.Point(354, 32);
            ToolheadDropdown.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ToolheadDropdown.Name = "ToolheadDropdown";
            ToolheadDropdown.Size = new System.Drawing.Size(146, 23);
            ToolheadDropdown.TabIndex = 12;
            ToolheadDropdown.SelectedIndexChanged += ToolheadDropdown_SelectedIndexChanged;
            // 
            // lblSelectToolhead
            // 
            lblSelectToolhead.AutoSize = true;
            lblSelectToolhead.Location = new System.Drawing.Point(350, 14);
            lblSelectToolhead.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSelectToolhead.Name = "lblSelectToolhead";
            lblSelectToolhead.Size = new System.Drawing.Size(92, 15);
            lblSelectToolhead.TabIndex = 13;
            lblSelectToolhead.Text = "Select Toolhead:";
            // 
            // btnEnableHeater
            // 
            btnEnableHeater.Location = new System.Drawing.Point(690, 32);
            btnEnableHeater.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEnableHeater.Name = "btnEnableHeater";
            btnEnableHeater.Size = new System.Drawing.Size(88, 27);
            btnEnableHeater.TabIndex = 14;
            btnEnableHeater.Text = "Enable";
            btnEnableHeater.UseVisualStyleBackColor = true;
            btnEnableHeater.Click += EnableHeater_Click;
            // 
            // btnSetHeaterTemp
            // 
            btnSetHeaterTemp.Location = new System.Drawing.Point(784, 32);
            btnSetHeaterTemp.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSetHeaterTemp.Name = "btnSetHeaterTemp";
            btnSetHeaterTemp.Size = new System.Drawing.Size(88, 27);
            btnSetHeaterTemp.TabIndex = 15;
            btnSetHeaterTemp.Text = "Set";
            btnSetHeaterTemp.UseVisualStyleBackColor = true;
            btnSetHeaterTemp.Click += SetHeaterTemp_Click;
            // 
            // lblEnableSetHozzle
            // 
            lblEnableSetHozzle.AutoSize = true;
            lblEnableSetHozzle.Location = new System.Drawing.Point(558, 14);
            lblEnableSetHozzle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblEnableSetHozzle.Name = "lblEnableSetHozzle";
            lblEnableSetHozzle.Size = new System.Drawing.Size(142, 15);
            lblEnableSetHozzle.TabIndex = 16;
            lblEnableSetHozzle.Text = "Enable / Set Hozzle Temp:";
            // 
            // btnJogToPoint
            // 
            btnJogToPoint.Location = new System.Drawing.Point(446, 60);
            btnJogToPoint.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnJogToPoint.Name = "btnJogToPoint";
            btnJogToPoint.Size = new System.Drawing.Size(88, 27);
            btnJogToPoint.TabIndex = 17;
            btnJogToPoint.Text = "Jog to Point";
            btnJogToPoint.UseVisualStyleBackColor = true;
            btnJogToPoint.Click += btnJogToPoint_Click;
            // 
            // lblJogRelative
            // 
            lblJogRelative.AutoSize = true;
            lblJogRelative.Location = new System.Drawing.Point(12, 23);
            lblJogRelative.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblJogRelative.Name = "lblJogRelative";
            lblJogRelative.Size = new System.Drawing.Size(125, 15);
            lblJogRelative.TabIndex = 18;
            lblJogRelative.Text = "Relative Jog Distances:";
            // 
            // lblJogToPoint
            // 
            lblJogToPoint.AutoSize = true;
            lblJogToPoint.Location = new System.Drawing.Point(12, 66);
            lblJogToPoint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblJogToPoint.Name = "lblJogToPoint";
            lblJogToPoint.Size = new System.Drawing.Size(140, 15);
            lblJogToPoint.TabIndex = 19;
            lblJogToPoint.Text = "Jog to Point Coordinates:";
            // 
            // jogRelativeX
            // 
            jogRelativeX.Location = new System.Drawing.Point(180, 20);
            jogRelativeX.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            jogRelativeX.Name = "jogRelativeX";
            jogRelativeX.Size = new System.Drawing.Size(62, 23);
            jogRelativeX.TabIndex = 20;
            jogRelativeX.Text = "0";
            // 
            // jogRelativeY
            // 
            jogRelativeY.Location = new System.Drawing.Point(274, 20);
            jogRelativeY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            jogRelativeY.Name = "jogRelativeY";
            jogRelativeY.Size = new System.Drawing.Size(62, 23);
            jogRelativeY.TabIndex = 21;
            jogRelativeY.Text = "0";
            // 
            // jogRelativeZ
            // 
            jogRelativeZ.Location = new System.Drawing.Point(368, 20);
            jogRelativeZ.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            jogRelativeZ.Name = "jogRelativeZ";
            jogRelativeZ.Size = new System.Drawing.Size(62, 23);
            jogRelativeZ.TabIndex = 22;
            jogRelativeZ.Text = "0";
            // 
            // lblRelativeX
            // 
            lblRelativeX.AutoSize = true;
            lblRelativeX.Location = new System.Drawing.Point(158, 23);
            lblRelativeX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblRelativeX.Name = "lblRelativeX";
            lblRelativeX.Size = new System.Drawing.Size(14, 15);
            lblRelativeX.TabIndex = 23;
            lblRelativeX.Text = "X";
            // 
            // lblRelativeY
            // 
            lblRelativeY.AutoSize = true;
            lblRelativeY.Location = new System.Drawing.Point(250, 23);
            lblRelativeY.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblRelativeY.Name = "lblRelativeY";
            lblRelativeY.Size = new System.Drawing.Size(14, 15);
            lblRelativeY.TabIndex = 24;
            lblRelativeY.Text = "Y";
            // 
            // lblRelativeZ
            // 
            lblRelativeZ.AutoSize = true;
            lblRelativeZ.Location = new System.Drawing.Point(344, 23);
            lblRelativeZ.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblRelativeZ.Name = "lblRelativeZ";
            lblRelativeZ.Size = new System.Drawing.Size(14, 15);
            lblRelativeZ.TabIndex = 25;
            lblRelativeZ.Text = "Z";
            // 
            // lblPointZ
            // 
            lblPointZ.AutoSize = true;
            lblPointZ.Location = new System.Drawing.Point(344, 66);
            lblPointZ.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblPointZ.Name = "lblPointZ";
            lblPointZ.Size = new System.Drawing.Size(14, 15);
            lblPointZ.TabIndex = 31;
            lblPointZ.Text = "Z";
            // 
            // lblPointY
            // 
            lblPointY.AutoSize = true;
            lblPointY.Location = new System.Drawing.Point(250, 66);
            lblPointY.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblPointY.Name = "lblPointY";
            lblPointY.Size = new System.Drawing.Size(14, 15);
            lblPointY.TabIndex = 30;
            lblPointY.Text = "Y";
            // 
            // lblPointX
            // 
            lblPointX.AutoSize = true;
            lblPointX.Location = new System.Drawing.Point(158, 67);
            lblPointX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblPointX.Name = "lblPointX";
            lblPointX.Size = new System.Drawing.Size(14, 15);
            lblPointX.TabIndex = 29;
            lblPointX.Text = "X";
            // 
            // jogPointZ
            // 
            jogPointZ.Location = new System.Drawing.Point(368, 62);
            jogPointZ.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            jogPointZ.Name = "jogPointZ";
            jogPointZ.Size = new System.Drawing.Size(62, 23);
            jogPointZ.TabIndex = 28;
            jogPointZ.Text = "0";
            // 
            // jogPointY
            // 
            jogPointY.Location = new System.Drawing.Point(274, 62);
            jogPointY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            jogPointY.Name = "jogPointY";
            jogPointY.Size = new System.Drawing.Size(62, 23);
            jogPointY.TabIndex = 27;
            jogPointY.Text = "0";
            // 
            // jogPointX
            // 
            jogPointX.Location = new System.Drawing.Point(180, 62);
            jogPointX.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            jogPointX.Name = "jogPointX";
            jogPointX.Size = new System.Drawing.Size(62, 23);
            jogPointX.TabIndex = 26;
            jogPointX.Text = "0";
            // 
            // ToolheadXLimit
            // 
            ToolheadXLimit.LargeChange = 75;
            ToolheadXLimit.Location = new System.Drawing.Point(16, 288);
            ToolheadXLimit.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ToolheadXLimit.Maximum = 830;
            ToolheadXLimit.Minimum = 70;
            ToolheadXLimit.Name = "ToolheadXLimit";
            ToolheadXLimit.Size = new System.Drawing.Size(779, 45);
            ToolheadXLimit.TabIndex = 32;
            ToolheadXLimit.TickFrequency = 10;
            ToolheadXLimit.Value = 75;
            ToolheadXLimit.Scroll += ToolheadXLimit_Scroll;
            // 
            // lblLimitX
            // 
            lblLimitX.AutoSize = true;
            lblLimitX.Location = new System.Drawing.Point(792, 288);
            lblLimitX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblLimitX.Name = "lblLimitX";
            lblLimitX.Size = new System.Drawing.Size(37, 15);
            lblLimitX.TabIndex = 33;
            lblLimitX.Text = "Limit:";
            // 
            // LimitValue
            // 
            LimitValue.AutoSize = true;
            LimitValue.Location = new System.Drawing.Point(826, 288);
            LimitValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LimitValue.Name = "LimitValue";
            LimitValue.Size = new System.Drawing.Size(45, 15);
            LimitValue.TabIndex = 34;
            LimitValue.Text = "Default";
            // 
            // debugText
            // 
            debugText.Location = new System.Drawing.Point(14, 340);
            debugText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            debugText.Multiline = true;
            debugText.Name = "debugText";
            debugText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            debugText.Size = new System.Drawing.Size(856, 301);
            debugText.TabIndex = 13;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { T0, lblX0, X0Val, lbX0Home, lblY0, Y0Val, lbY0Home, lblZ0, Z0Val, lbZ1Home, toolStripStatusLabel2, E0Val, lblT0, T0Val, lbTouch0, Touch0Val, toolStripStatusLabel1, lbCalVal, lblBedTemp, lblBedTempVal, lblWireTouch, WireTouchVal, lblEStopPressed, EStopPressed });
            statusStrip1.Location = new System.Drawing.Point(0, 649);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 16, 0);
            statusStrip1.Size = new System.Drawing.Size(1770, 54);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 14;
            statusStrip1.Text = "statusStrip1";
            // 
            // T0
            // 
            T0.AutoSize = false;
            T0.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            T0.ForeColor = System.Drawing.Color.Blue;
            T0.Name = "T0";
            T0.Size = new System.Drawing.Size(22, 49);
            T0.Text = "T0";
            // 
            // lblX0
            // 
            lblX0.AutoSize = false;
            lblX0.Name = "lblX0";
            lblX0.Size = new System.Drawing.Size(32, 49);
            lblX0.Text = "X:";
            // 
            // X0Val
            // 
            X0Val.AutoSize = false;
            X0Val.Name = "X0Val";
            X0Val.Size = new System.Drawing.Size(50, 49);
            X0Val.Text = "0";
            X0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbX0Home
            // 
            lbX0Home.AutoSize = false;
            lbX0Home.Name = "lbX0Home";
            lbX0Home.Size = new System.Drawing.Size(140, 49);
            lbX0Home.Text = "Home: OFF";
            // 
            // lblY0
            // 
            lblY0.AutoSize = false;
            lblY0.Name = "lblY0";
            lblY0.Size = new System.Drawing.Size(32, 49);
            lblY0.Text = "Y:";
            // 
            // Y0Val
            // 
            Y0Val.AutoSize = false;
            Y0Val.Name = "Y0Val";
            Y0Val.Size = new System.Drawing.Size(50, 49);
            Y0Val.Text = "0";
            Y0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbY0Home
            // 
            lbY0Home.AutoSize = false;
            lbY0Home.Name = "lbY0Home";
            lbY0Home.Size = new System.Drawing.Size(140, 49);
            lbY0Home.Text = "Home: OFF";
            // 
            // lblZ0
            // 
            lblZ0.AutoSize = false;
            lblZ0.Name = "lblZ0";
            lblZ0.Size = new System.Drawing.Size(32, 49);
            lblZ0.Text = "Z:";
            // 
            // Z0Val
            // 
            Z0Val.AutoSize = false;
            Z0Val.Name = "Z0Val";
            Z0Val.Size = new System.Drawing.Size(50, 49);
            Z0Val.Text = "0";
            Z0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbZ1Home
            // 
            lbZ1Home.AutoSize = false;
            lbZ1Home.Name = "lbZ1Home";
            lbZ1Home.Size = new System.Drawing.Size(140, 49);
            lbZ1Home.Text = "Home: OFF";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new System.Drawing.Size(16, 49);
            toolStripStatusLabel2.Text = "E:";
            // 
            // E0Val
            // 
            E0Val.AutoSize = false;
            E0Val.Name = "E0Val";
            E0Val.Size = new System.Drawing.Size(100, 49);
            E0Val.Text = "0";
            E0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblT0
            // 
            lblT0.Name = "lblT0";
            lblT0.Size = new System.Drawing.Size(16, 49);
            lblT0.Text = "T:";
            // 
            // T0Val
            // 
            T0Val.AutoSize = false;
            T0Val.Name = "T0Val";
            T0Val.Size = new System.Drawing.Size(120, 49);
            // 
            // lbTouch0
            // 
            lbTouch0.Name = "lbTouch0";
            lbTouch0.Size = new System.Drawing.Size(54, 49);
            lbTouch0.Text = "BLTouch:";
            // 
            // Touch0Val
            // 
            Touch0Val.AutoSize = false;
            Touch0Val.Name = "Touch0Val";
            Touch0Val.Size = new System.Drawing.Size(50, 49);
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new System.Drawing.Size(65, 49);
            toolStripStatusLabel1.Text = "Calibration";
            // 
            // lbCalVal
            // 
            lbCalVal.AutoSize = false;
            lbCalVal.Name = "lbCalVal";
            lbCalVal.Size = new System.Drawing.Size(110, 49);
            // 
            // lblBedTemp
            // 
            lblBedTemp.Name = "lblBedTemp";
            lblBedTemp.Size = new System.Drawing.Size(62, 49);
            lblBedTemp.Text = "Bed Temp:";
            // 
            // lblBedTempVal
            // 
            lblBedTempVal.AutoSize = false;
            lblBedTempVal.Name = "lblBedTempVal";
            lblBedTempVal.Size = new System.Drawing.Size(80, 49);
            // 
            // lblWireTouch
            // 
            lblWireTouch.Name = "lblWireTouch";
            lblWireTouch.Size = new System.Drawing.Size(69, 49);
            lblWireTouch.Text = "Wire Touch:";
            // 
            // WireTouchVal
            // 
            WireTouchVal.AutoSize = false;
            WireTouchVal.Name = "WireTouchVal";
            WireTouchVal.Size = new System.Drawing.Size(50, 49);
            // 
            // lblEStopPressed
            // 
            lblEStopPressed.Name = "lblEStopPressed";
            lblEStopPressed.Size = new System.Drawing.Size(83, 49);
            lblEStopPressed.Text = "EStop Pressed:";
            // 
            // EStopPressed
            // 
            EStopPressed.AutoSize = false;
            EStopPressed.Name = "EStopPressed";
            EStopPressed.Size = new System.Drawing.Size(50, 49);
            EStopPressed.Text = "False";
            // 
            // btnAbort
            // 
            btnAbort.BackColor = System.Drawing.Color.Red;
            btnAbort.Location = new System.Drawing.Point(14, 233);
            btnAbort.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAbort.Name = "btnAbort";
            btnAbort.Size = new System.Drawing.Size(306, 52);
            btnAbort.TabIndex = 36;
            btnAbort.Text = "ABORT";
            btnAbort.UseVisualStyleBackColor = false;
            btnAbort.Click += btnAbort_Click;
            // 
            // btnAutoBedLevel
            // 
            btnAutoBedLevel.Location = new System.Drawing.Point(14, 123);
            btnAutoBedLevel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAutoBedLevel.Name = "btnAutoBedLevel";
            btnAutoBedLevel.Size = new System.Drawing.Size(149, 52);
            btnAutoBedLevel.TabIndex = 37;
            btnAutoBedLevel.Text = "Auto Bed Level";
            btnAutoBedLevel.UseVisualStyleBackColor = true;
            btnAutoBedLevel.Click += btnAutoBedLevel_Click;
            // 
            // lblRetract
            // 
            lblRetract.AutoSize = true;
            lblRetract.Location = new System.Drawing.Point(708, 74);
            lblRetract.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblRetract.Name = "lblRetract";
            lblRetract.Size = new System.Drawing.Size(44, 15);
            lblRetract.TabIndex = 38;
            lblRetract.Text = "Retract";
            // 
            // btnRetract
            // 
            btnRetract.Image = Properties.Resources.up;
            btnRetract.Location = new System.Drawing.Point(698, 92);
            btnRetract.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnRetract.Name = "btnRetract";
            btnRetract.Size = new System.Drawing.Size(72, 57);
            btnRetract.TabIndex = 39;
            btnRetract.UseVisualStyleBackColor = true;
            btnRetract.MouseDown += btnRetract_MouseDown;
            btnRetract.MouseUp += btnRetract_MouseUp;
            // 
            // btnExtrude
            // 
            btnExtrude.Image = Properties.Resources.down;
            btnExtrude.Location = new System.Drawing.Point(792, 92);
            btnExtrude.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnExtrude.Name = "btnExtrude";
            btnExtrude.Size = new System.Drawing.Size(72, 57);
            btnExtrude.TabIndex = 40;
            btnExtrude.UseVisualStyleBackColor = true;
            btnExtrude.MouseDown += btnExtrude_MouseDown;
            btnExtrude.MouseUp += btnExtrude_MouseUp;
            // 
            // lblExtrude
            // 
            lblExtrude.AutoSize = true;
            lblExtrude.Location = new System.Drawing.Point(803, 74);
            lblExtrude.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblExtrude.Name = "lblExtrude";
            lblExtrude.Size = new System.Drawing.Size(47, 15);
            lblExtrude.TabIndex = 41;
            lblExtrude.Text = "Extrude";
            // 
            // lblExtrusionSpeed
            // 
            lblExtrusionSpeed.AutoSize = true;
            lblExtrusionSpeed.Location = new System.Drawing.Point(555, 74);
            lblExtrusionSpeed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblExtrusionSpeed.Name = "lblExtrusionSpeed";
            lblExtrusionSpeed.Size = new System.Drawing.Size(94, 15);
            lblExtrusionSpeed.TabIndex = 42;
            lblExtrusionSpeed.Text = "Extrusion Speed:";
            // 
            // extruderUpDown
            // 
            extruderUpDown.Location = new System.Drawing.Point(558, 92);
            extruderUpDown.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            extruderUpDown.Maximum = new decimal(new int[] { 110, 0, 0, 0 });
            extruderUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            extruderUpDown.Name = "extruderUpDown";
            extruderUpDown.Size = new System.Drawing.Size(117, 23);
            extruderUpDown.TabIndex = 43;
            extruderUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnResetLimit
            // 
            btnResetLimit.Location = new System.Drawing.Point(793, 307);
            btnResetLimit.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnResetLimit.Name = "btnResetLimit";
            btnResetLimit.Size = new System.Drawing.Size(78, 27);
            btnResetLimit.TabIndex = 44;
            btnResetLimit.Text = "Reset Limit";
            btnResetLimit.UseVisualStyleBackColor = true;
            btnResetLimit.Click += btnResetLimit_Click;
            // 
            // BtnReset
            // 
            BtnReset.Location = new System.Drawing.Point(172, 178);
            BtnReset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnReset.Name = "BtnReset";
            BtnReset.Size = new System.Drawing.Size(148, 52);
            BtnReset.TabIndex = 45;
            BtnReset.Text = "Release Abort Latch";
            BtnReset.UseVisualStyleBackColor = true;
            BtnReset.Click += BtnReset_Click;
            // 
            // btnRecover
            // 
            btnRecover.Location = new System.Drawing.Point(47, 23);
            btnRecover.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnRecover.Name = "btnRecover";
            btnRecover.Size = new System.Drawing.Size(110, 27);
            btnRecover.TabIndex = 46;
            btnRecover.Text = "Recover HSE";
            btnRecover.UseVisualStyleBackColor = true;
            btnRecover.Click += btnRecover_Click;
            // 
            // btnStartTouch
            // 
            btnStartTouch.Location = new System.Drawing.Point(47, 217);
            btnStartTouch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStartTouch.Name = "btnStartTouch";
            btnStartTouch.Size = new System.Drawing.Size(110, 27);
            btnStartTouch.TabIndex = 47;
            btnStartTouch.Text = "Start Touch";
            btnStartTouch.UseVisualStyleBackColor = true;
            btnStartTouch.Click += btnStartTouch_Click;
            // 
            // btnResetUP
            // 
            btnResetUP.Location = new System.Drawing.Point(47, 120);
            btnResetUP.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnResetUP.Name = "btnResetUP";
            btnResetUP.Size = new System.Drawing.Size(110, 27);
            btnResetUP.TabIndex = 48;
            btnResetUP.Text = "Reset UP";
            btnResetUP.UseVisualStyleBackColor = true;
            btnResetUP.Click += btnResetUP_Click;
            // 
            // tbZJogSpeed
            // 
            tbZJogSpeed.Location = new System.Drawing.Point(726, 21);
            tbZJogSpeed.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbZJogSpeed.Name = "tbZJogSpeed";
            tbZJogSpeed.Size = new System.Drawing.Size(62, 23);
            tbZJogSpeed.TabIndex = 56;
            tbZJogSpeed.Text = "30";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(636, 24);
            label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(67, 15);
            label4.TabIndex = 57;
            label4.Text = "Z JogSpeed";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(636, 67);
            label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(74, 15);
            label5.TabIndex = 59;
            label5.Text = "XY JogSpeed";
            // 
            // tbXYJogSpeed
            // 
            tbXYJogSpeed.Location = new System.Drawing.Point(726, 63);
            tbXYJogSpeed.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbXYJogSpeed.Name = "tbXYJogSpeed";
            tbXYJogSpeed.Size = new System.Drawing.Size(62, 23);
            tbXYJogSpeed.TabIndex = 58;
            tbXYJogSpeed.Text = "50";
            // 
            // btnDownFirstLayer
            // 
            btnDownFirstLayer.Image = Properties.Resources.down;
            btnDownFirstLayer.Location = new System.Drawing.Point(149, 39);
            btnDownFirstLayer.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDownFirstLayer.Name = "btnDownFirstLayer";
            btnDownFirstLayer.Size = new System.Drawing.Size(26, 18);
            btnDownFirstLayer.TabIndex = 61;
            btnDownFirstLayer.UseVisualStyleBackColor = true;
            btnDownFirstLayer.Click += btnDownFirstLayer_Click;
            // 
            // btnUpFirstLayer
            // 
            btnUpFirstLayer.Image = Properties.Resources.up;
            btnUpFirstLayer.Location = new System.Drawing.Point(43, 39);
            btnUpFirstLayer.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnUpFirstLayer.Name = "btnUpFirstLayer";
            btnUpFirstLayer.Size = new System.Drawing.Size(26, 18);
            btnUpFirstLayer.TabIndex = 60;
            btnUpFirstLayer.UseVisualStyleBackColor = true;
            btnUpFirstLayer.Click += btnUpFirstLayer_Click;
            // 
            // numUDfirstLayer
            // 
            numUDfirstLayer.DecimalPlaces = 2;
            numUDfirstLayer.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numUDfirstLayer.Location = new System.Drawing.Point(76, 38);
            numUDfirstLayer.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            numUDfirstLayer.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numUDfirstLayer.Name = "numUDfirstLayer";
            numUDfirstLayer.Size = new System.Drawing.Size(66, 23);
            numUDfirstLayer.TabIndex = 62;
            numUDfirstLayer.Value = new decimal(new int[] { 5, 0, 0, 131072 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(33, 21);
            label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(47, 15);
            label6.TabIndex = 63;
            label6.Text = "Thinner";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(138, 21);
            label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(45, 15);
            label7.TabIndex = 64;
            label7.Text = "Thicker";
            // 
            // btnBedLevel
            // 
            btnBedLevel.Location = new System.Drawing.Point(1564, 127);
            btnBedLevel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnBedLevel.Name = "btnBedLevel";
            btnBedLevel.Size = new System.Drawing.Size(168, 28);
            btnBedLevel.TabIndex = 79;
            btnBedLevel.Text = "Manual Bed Level";
            btnBedLevel.UseVisualStyleBackColor = true;
            btnBedLevel.Click += btnBedLevel_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnForceZPos);
            groupBox3.Controls.Add(nupForceZPosition);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(numUDfirstLayer);
            groupBox3.Controls.Add(btnDownFirstLayer);
            groupBox3.Controls.Add(lbTotalAdjustment);
            groupBox3.Controls.Add(btnUpFirstLayer);
            groupBox3.Controls.Add(label37);
            groupBox3.Location = new System.Drawing.Point(1150, 21);
            groupBox3.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox3.Size = new System.Drawing.Size(200, 135);
            groupBox3.TabIndex = 75;
            groupBox3.TabStop = false;
            groupBox3.Text = "Bed Adjustment";
            // 
            // btnForceZPos
            // 
            btnForceZPos.Location = new System.Drawing.Point(83, 102);
            btnForceZPos.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnForceZPos.Name = "btnForceZPos";
            btnForceZPos.Size = new System.Drawing.Size(105, 27);
            btnForceZPos.TabIndex = 99;
            btnForceZPos.Text = "Force Z Pos";
            btnForceZPos.UseVisualStyleBackColor = true;
            btnForceZPos.Click += btnForceZPos_Click;
            // 
            // nupForceZPosition
            // 
            nupForceZPosition.DecimalPlaces = 2;
            nupForceZPosition.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nupForceZPosition.Location = new System.Drawing.Point(9, 103);
            nupForceZPosition.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            nupForceZPosition.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nupForceZPosition.Name = "nupForceZPosition";
            nupForceZPosition.Size = new System.Drawing.Size(66, 23);
            nupForceZPosition.TabIndex = 85;
            nupForceZPosition.Value = new decimal(new int[] { 5, 0, 0, 131072 });
            // 
            // lbTotalAdjustment
            // 
            lbTotalAdjustment.AutoSize = true;
            lbTotalAdjustment.Location = new System.Drawing.Point(110, 73);
            lbTotalAdjustment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbTotalAdjustment.Name = "lbTotalAdjustment";
            lbTotalAdjustment.Size = new System.Drawing.Size(13, 15);
            lbTotalAdjustment.TabIndex = 84;
            lbTotalAdjustment.Text = "0";
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Location = new System.Drawing.Point(33, 73);
            label37.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label37.Name = "label37";
            label37.Size = new System.Drawing.Size(72, 15);
            label37.TabIndex = 83;
            label37.Text = "Total Adjust:";
            // 
            // CurrentLayerText
            // 
            CurrentLayerText.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            CurrentLayerText.AutoSize = true;
            CurrentLayerText.Location = new System.Drawing.Point(1101, 158);
            CurrentLayerText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            CurrentLayerText.Name = "CurrentLayerText";
            CurrentLayerText.Size = new System.Drawing.Size(13, 15);
            CurrentLayerText.TabIndex = 101;
            CurrentLayerText.Text = "0";
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Location = new System.Drawing.Point(1017, 158);
            label36.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label36.Name = "label36";
            label36.Size = new System.Drawing.Size(81, 15);
            label36.TabIndex = 100;
            label36.Text = "Current Layer:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnPark);
            groupBox4.Controls.Add(label5);
            groupBox4.Controls.Add(tbXYJogSpeed);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(tbZJogSpeed);
            groupBox4.Controls.Add(lblPointZ);
            groupBox4.Controls.Add(lblPointY);
            groupBox4.Controls.Add(lblPointX);
            groupBox4.Controls.Add(jogPointZ);
            groupBox4.Controls.Add(jogPointY);
            groupBox4.Controls.Add(jogPointX);
            groupBox4.Controls.Add(lblRelativeZ);
            groupBox4.Controls.Add(lblRelativeY);
            groupBox4.Controls.Add(lblRelativeX);
            groupBox4.Controls.Add(jogRelativeZ);
            groupBox4.Controls.Add(jogRelativeY);
            groupBox4.Controls.Add(jogRelativeX);
            groupBox4.Controls.Add(lblJogToPoint);
            groupBox4.Controls.Add(lblJogRelative);
            groupBox4.Controls.Add(btnJogToPoint);
            groupBox4.Controls.Add(btnJogRelative);
            groupBox4.Location = new System.Drawing.Point(338, 185);
            groupBox4.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox4.Size = new System.Drawing.Size(803, 100);
            groupBox4.TabIndex = 76;
            groupBox4.TabStop = false;
            groupBox4.Text = "Jog Controls";
            // 
            // btnPark
            // 
            btnPark.Location = new System.Drawing.Point(541, 17);
            btnPark.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPark.Name = "btnPark";
            btnPark.Size = new System.Drawing.Size(88, 69);
            btnPark.TabIndex = 60;
            btnPark.Text = "Park";
            btnPark.UseVisualStyleBackColor = true;
            btnPark.Click += btnPark_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(btnCommutateAxes);
            groupBox5.Controls.Add(btnConnectAxes);
            groupBox5.Controls.Add(btnCheckSystem);
            groupBox5.Controls.Add(btnPrepareMachine);
            groupBox5.Controls.Add(btnResetUP);
            groupBox5.Controls.Add(btnStartTouch);
            groupBox5.Controls.Add(btnRecover);
            groupBox5.Location = new System.Drawing.Point(1150, 162);
            groupBox5.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox5.Size = new System.Drawing.Size(200, 253);
            groupBox5.TabIndex = 77;
            groupBox5.TabStop = false;
            groupBox5.Text = "Utilities";
            // 
            // btnCommutateAxes
            // 
            btnCommutateAxes.Location = new System.Drawing.Point(47, 185);
            btnCommutateAxes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCommutateAxes.Name = "btnCommutateAxes";
            btnCommutateAxes.Size = new System.Drawing.Size(110, 27);
            btnCommutateAxes.TabIndex = 52;
            btnCommutateAxes.Text = "Phase XY Axes";
            btnCommutateAxes.UseVisualStyleBackColor = true;
            btnCommutateAxes.Click += btnCommutateAxes_Click;
            // 
            // btnConnectAxes
            // 
            btnConnectAxes.Location = new System.Drawing.Point(47, 152);
            btnConnectAxes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnConnectAxes.Name = "btnConnectAxes";
            btnConnectAxes.Size = new System.Drawing.Size(110, 27);
            btnConnectAxes.TabIndex = 51;
            btnConnectAxes.Text = "Connect Axes";
            btnConnectAxes.UseVisualStyleBackColor = true;
            btnConnectAxes.Click += btnConnectAxes_Click;
            // 
            // btnCheckSystem
            // 
            btnCheckSystem.Location = new System.Drawing.Point(47, 55);
            btnCheckSystem.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCheckSystem.Name = "btnCheckSystem";
            btnCheckSystem.Size = new System.Drawing.Size(110, 27);
            btnCheckSystem.TabIndex = 50;
            btnCheckSystem.Text = "CheckSystem";
            btnCheckSystem.UseVisualStyleBackColor = true;
            btnCheckSystem.Click += btnCheckSystem_Click;
            // 
            // btnPrepareMachine
            // 
            btnPrepareMachine.Location = new System.Drawing.Point(47, 88);
            btnPrepareMachine.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPrepareMachine.Name = "btnPrepareMachine";
            btnPrepareMachine.Size = new System.Drawing.Size(110, 27);
            btnPrepareMachine.TabIndex = 49;
            btnPrepareMachine.Text = "PrepareMachine";
            btnPrepareMachine.UseVisualStyleBackColor = true;
            btnPrepareMachine.Click += btnPrepareMachine_Click;
            // 
            // btnOpenLatestDataLog
            // 
            btnOpenLatestDataLog.Location = new System.Drawing.Point(48, 80);
            btnOpenLatestDataLog.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnOpenLatestDataLog.Name = "btnOpenLatestDataLog";
            btnOpenLatestDataLog.Size = new System.Drawing.Size(110, 27);
            btnOpenLatestDataLog.TabIndex = 53;
            btnOpenLatestDataLog.Text = "OpenLatestDataLog";
            btnOpenLatestDataLog.UseVisualStyleBackColor = true;
            btnOpenLatestDataLog.Click += btnOpenLatestDataLog_Click;
            // 
            // btnStopDataLogging
            // 
            btnStopDataLogging.Location = new System.Drawing.Point(48, 51);
            btnStopDataLogging.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStopDataLogging.Name = "btnStopDataLogging";
            btnStopDataLogging.Size = new System.Drawing.Size(110, 27);
            btnStopDataLogging.TabIndex = 52;
            btnStopDataLogging.Text = "StopDataLogging";
            btnStopDataLogging.UseVisualStyleBackColor = true;
            btnStopDataLogging.Click += btnStopDataLogging_Click;
            // 
            // btnStartDataLogging
            // 
            btnStartDataLogging.Location = new System.Drawing.Point(48, 21);
            btnStartDataLogging.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStartDataLogging.Name = "btnStartDataLogging";
            btnStartDataLogging.Size = new System.Drawing.Size(110, 27);
            btnStartDataLogging.TabIndex = 51;
            btnStartDataLogging.Text = "StartDataLogging";
            btnStartDataLogging.UseVisualStyleBackColor = true;
            btnStartDataLogging.Click += btnStartDataLogging_Click;
            // 
            // statusStripWorker
            // 
            statusStripWorker.WorkerReportsProgress = true;
            statusStripWorker.DoWork += MonProc;
            statusStripWorker.ProgressChanged += updateStatusBar;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(cbAutoStartStop);
            groupBox6.Controls.Add(btnOpenLatestDataLog);
            groupBox6.Controls.Add(btnStopDataLogging);
            groupBox6.Controls.Add(btnStartDataLogging);
            groupBox6.Location = new System.Drawing.Point(1356, 21);
            groupBox6.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox6.Name = "groupBox6";
            groupBox6.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox6.Size = new System.Drawing.Size(202, 135);
            groupBox6.TabIndex = 78;
            groupBox6.TabStop = false;
            groupBox6.Text = "Data Logging";
            // 
            // cbAutoStartStop
            // 
            cbAutoStartStop.AutoSize = true;
            cbAutoStartStop.Checked = true;
            cbAutoStartStop.CheckState = System.Windows.Forms.CheckState.Checked;
            cbAutoStartStop.Location = new System.Drawing.Point(48, 108);
            cbAutoStartStop.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbAutoStartStop.Name = "cbAutoStartStop";
            cbAutoStartStop.Size = new System.Drawing.Size(108, 19);
            cbAutoStartStop.TabIndex = 54;
            cbAutoStartStop.Text = "Auto Start/Stop";
            cbAutoStartStop.UseVisualStyleBackColor = true;
            // 
            // btnStopCNC
            // 
            btnStopCNC.Location = new System.Drawing.Point(42, 20);
            btnStopCNC.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStopCNC.Name = "btnStopCNC";
            btnStopCNC.Size = new System.Drawing.Size(110, 27);
            btnStopCNC.TabIndex = 51;
            btnStopCNC.Text = "Stop";
            btnStopCNC.UseVisualStyleBackColor = true;
            btnStopCNC.Click += btnStopCNC_Click;
            // 
            // btnPauseCNC
            // 
            btnPauseCNC.Location = new System.Drawing.Point(42, 53);
            btnPauseCNC.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPauseCNC.Name = "btnPauseCNC";
            btnPauseCNC.Size = new System.Drawing.Size(110, 27);
            btnPauseCNC.TabIndex = 79;
            btnPauseCNC.Text = "Pause";
            btnPauseCNC.UseVisualStyleBackColor = true;
            btnPauseCNC.Click += btnPauseCNC_Click;
            // 
            // btnResumeCNC
            // 
            btnResumeCNC.Location = new System.Drawing.Point(42, 87);
            btnResumeCNC.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnResumeCNC.Name = "btnResumeCNC";
            btnResumeCNC.Size = new System.Drawing.Size(110, 27);
            btnResumeCNC.TabIndex = 80;
            btnResumeCNC.Text = "Resume";
            btnResumeCNC.UseVisualStyleBackColor = true;
            btnResumeCNC.Click += btnResumeCNC_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(354, 73);
            label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(55, 15);
            label9.TabIndex = 81;
            label9.Text = "Feedrate:";
            // 
            // lbFeedrate
            // 
            lbFeedrate.AutoSize = true;
            lbFeedrate.Location = new System.Drawing.Point(422, 73);
            lbFeedrate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbFeedrate.Name = "lbFeedrate";
            lbFeedrate.Size = new System.Drawing.Size(13, 15);
            lbFeedrate.TabIndex = 82;
            lbFeedrate.Text = "0";
            // 
            // tbFeedrateOverride
            // 
            tbFeedrateOverride.LargeChange = 20;
            tbFeedrateOverride.Location = new System.Drawing.Point(348, 117);
            tbFeedrateOverride.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbFeedrateOverride.Maximum = 200;
            tbFeedrateOverride.Minimum = 10;
            tbFeedrateOverride.Name = "tbFeedrateOverride";
            tbFeedrateOverride.Size = new System.Drawing.Size(150, 45);
            tbFeedrateOverride.TabIndex = 83;
            tbFeedrateOverride.TickFrequency = 10;
            tbFeedrateOverride.Value = 100;
            tbFeedrateOverride.Scroll += tbFeedrateOverride_Scroll;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new System.Drawing.Point(354, 95);
            label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(55, 15);
            label10.TabIndex = 84;
            label10.Text = "Override:";
            // 
            // lbFeedrateOverride
            // 
            lbFeedrateOverride.AutoSize = true;
            lbFeedrateOverride.Location = new System.Drawing.Point(422, 93);
            lbFeedrateOverride.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbFeedrateOverride.Name = "lbFeedrateOverride";
            lbFeedrateOverride.Size = new System.Drawing.Size(13, 15);
            lbFeedrateOverride.TabIndex = 85;
            lbFeedrateOverride.Text = "0";
            // 
            // btnDoStep
            // 
            btnDoStep.Location = new System.Drawing.Point(8, 121);
            btnDoStep.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDoStep.Name = "btnDoStep";
            btnDoStep.Size = new System.Drawing.Size(68, 27);
            btnDoStep.TabIndex = 86;
            btnDoStep.Text = "Do Step";
            btnDoStep.UseVisualStyleBackColor = true;
            btnDoStep.Click += btnDoStep_Click;
            // 
            // cbStepMode
            // 
            cbStepMode.AutoSize = true;
            cbStepMode.Location = new System.Drawing.Point(84, 125);
            cbStepMode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbStepMode.Name = "cbStepMode";
            cbStepMode.Size = new System.Drawing.Size(83, 19);
            cbStepMode.TabIndex = 87;
            cbStepMode.Text = "Step Mode";
            cbStepMode.UseVisualStyleBackColor = true;
            cbStepMode.CheckedChanged += cbStepMode_CheckedChanged;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(buttonHelp);
            groupBox7.Controls.Add(cbStepMode);
            groupBox7.Controls.Add(btnDoStep);
            groupBox7.Controls.Add(btnResumeCNC);
            groupBox7.Controls.Add(btnPauseCNC);
            groupBox7.Controls.Add(btnStopCNC);
            groupBox7.Location = new System.Drawing.Point(1356, 162);
            groupBox7.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox7.Name = "groupBox7";
            groupBox7.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox7.Size = new System.Drawing.Size(196, 253);
            groupBox7.TabIndex = 88;
            groupBox7.TabStop = false;
            groupBox7.Text = "CNC controls";
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new System.Drawing.Point(8, 179);
            buttonHelp.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new System.Drawing.Size(188, 52);
            buttonHelp.TabIndex = 103;
            buttonHelp.Text = "Help";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(lbLaserOverride);
            groupBox8.Controls.Add(tbarLaserOverride);
            groupBox8.Controls.Add(label31);
            groupBox8.Controls.Add(label11);
            groupBox8.Controls.Add(lbVolts);
            groupBox8.Controls.Add(label3);
            groupBox8.Controls.Add(nudTestTime);
            groupBox8.Controls.Add(lbWarningStatus);
            groupBox8.Controls.Add(label13);
            groupBox8.Controls.Add(lbLaserStatus);
            groupBox8.Controls.Add(label8);
            groupBox8.Controls.Add(label1);
            groupBox8.Controls.Add(lbLaserErrorSignal);
            groupBox8.Controls.Add(cbLaserAiming);
            groupBox8.Controls.Add(label2);
            groupBox8.Controls.Add(lbLaserPower);
            groupBox8.Controls.Add(btnStartLaser);
            groupBox8.Controls.Add(tbLaserPower);
            groupBox8.Controls.Add(cbEnableLaser);
            groupBox8.Controls.Add(cbBVLights);
            groupBox8.Controls.Add(cbArgonValve);
            groupBox8.Controls.Add(label14);
            groupBox8.Controls.Add(lbRelay);
            groupBox8.Controls.Add(btnCloseRelay);
            groupBox8.Location = new System.Drawing.Point(884, 288);
            groupBox8.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox8.Name = "groupBox8";
            groupBox8.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox8.Size = new System.Drawing.Size(257, 355);
            groupBox8.TabIndex = 89;
            groupBox8.TabStop = false;
            groupBox8.Text = "Peripherals";
            // 
            // lbLaserOverride
            // 
            lbLaserOverride.AutoSize = true;
            lbLaserOverride.Location = new System.Drawing.Point(224, 277);
            lbLaserOverride.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbLaserOverride.Name = "lbLaserOverride";
            lbLaserOverride.Size = new System.Drawing.Size(25, 15);
            lbLaserOverride.TabIndex = 114;
            lbLaserOverride.Text = "100";
            // 
            // tbarLaserOverride
            // 
            tbarLaserOverride.LargeChange = 20;
            tbarLaserOverride.Location = new System.Drawing.Point(7, 305);
            tbarLaserOverride.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbarLaserOverride.Maximum = 200;
            tbarLaserOverride.Minimum = 10;
            tbarLaserOverride.Name = "tbarLaserOverride";
            tbarLaserOverride.Size = new System.Drawing.Size(225, 45);
            tbarLaserOverride.TabIndex = 113;
            tbarLaserOverride.TickFrequency = 10;
            tbarLaserOverride.Value = 100;
            tbarLaserOverride.Scroll += tbarLaserOverride_Scroll;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new System.Drawing.Point(155, 278);
            label31.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label31.Name = "label31";
            label31.Size = new System.Drawing.Size(55, 15);
            label31.TabIndex = 113;
            label31.Text = "Override:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new System.Drawing.Point(203, 212);
            label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(32, 15);
            label11.TabIndex = 109;
            label11.Text = "Volts";
            // 
            // lbVolts
            // 
            lbVolts.AutoSize = true;
            lbVolts.Location = new System.Drawing.Point(168, 212);
            lbVolts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbVolts.Name = "lbVolts";
            lbVolts.Size = new System.Drawing.Size(13, 15);
            lbVolts.TabIndex = 108;
            lbVolts.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(209, 152);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(23, 15);
            label3.TabIndex = 98;
            label3.Text = "ms";
            // 
            // nudTestTime
            // 
            nudTestTime.Location = new System.Drawing.Point(103, 152);
            nudTestTime.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            nudTestTime.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudTestTime.Name = "nudTestTime";
            nudTestTime.Size = new System.Drawing.Size(96, 23);
            nudTestTime.TabIndex = 98;
            nudTestTime.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lbWarningStatus
            // 
            lbWarningStatus.AutoSize = true;
            lbWarningStatus.Location = new System.Drawing.Point(100, 278);
            lbWarningStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbWarningStatus.Name = "lbWarningStatus";
            lbWarningStatus.Size = new System.Drawing.Size(29, 15);
            lbWarningStatus.TabIndex = 107;
            lbWarningStatus.Text = "True";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new System.Drawing.Point(4, 278);
            label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(87, 15);
            label13.TabIndex = 106;
            label13.Text = "Warning Signal";
            // 
            // lbLaserStatus
            // 
            lbLaserStatus.AutoSize = true;
            lbLaserStatus.Location = new System.Drawing.Point(100, 252);
            lbLaserStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbLaserStatus.Name = "lbLaserStatus";
            lbLaserStatus.Size = new System.Drawing.Size(25, 15);
            lbLaserStatus.TabIndex = 105;
            lbLaserStatus.Text = "ON";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(4, 252);
            label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(69, 15);
            label8.TabIndex = 104;
            label8.Text = "Laser Status";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(4, 229);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(67, 15);
            label1.TabIndex = 102;
            label1.Text = "Error Signal";
            // 
            // lbLaserErrorSignal
            // 
            lbLaserErrorSignal.AutoSize = true;
            lbLaserErrorSignal.Location = new System.Drawing.Point(100, 229);
            lbLaserErrorSignal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbLaserErrorSignal.Name = "lbLaserErrorSignal";
            lbLaserErrorSignal.Size = new System.Drawing.Size(29, 15);
            lbLaserErrorSignal.TabIndex = 103;
            lbLaserErrorSignal.Text = "True";
            // 
            // cbLaserAiming
            // 
            cbLaserAiming.AutoSize = true;
            cbLaserAiming.Location = new System.Drawing.Point(113, 117);
            cbLaserAiming.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbLaserAiming.Name = "cbLaserAiming";
            cbLaserAiming.Size = new System.Drawing.Size(103, 19);
            cbLaserAiming.TabIndex = 101;
            cbLaserAiming.Text = "Enable Aiming";
            cbLaserAiming.UseVisualStyleBackColor = true;
            cbLaserAiming.CheckedChanged += cbLaserAiming_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(204, 188);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(37, 15);
            label2.TabIndex = 100;
            label2.Text = "Watts";
            // 
            // lbLaserPower
            // 
            lbLaserPower.AutoSize = true;
            lbLaserPower.Location = new System.Drawing.Point(168, 188);
            lbLaserPower.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbLaserPower.Name = "lbLaserPower";
            lbLaserPower.Size = new System.Drawing.Size(13, 15);
            lbLaserPower.TabIndex = 98;
            lbLaserPower.Text = "0";
            // 
            // btnStartLaser
            // 
            btnStartLaser.Location = new System.Drawing.Point(6, 148);
            btnStartLaser.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStartLaser.Name = "btnStartLaser";
            btnStartLaser.Size = new System.Drawing.Size(88, 27);
            btnStartLaser.TabIndex = 98;
            btnStartLaser.Text = "Test Fire";
            btnStartLaser.UseVisualStyleBackColor = true;
            btnStartLaser.Click += btnStartLaser_Click;
            // 
            // tbLaserPower
            // 
            tbLaserPower.Location = new System.Drawing.Point(1, 188);
            tbLaserPower.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbLaserPower.Maximum = 100;
            tbLaserPower.Name = "tbLaserPower";
            tbLaserPower.RightToLeft = System.Windows.Forms.RightToLeft.No;
            tbLaserPower.Size = new System.Drawing.Size(164, 45);
            tbLaserPower.TabIndex = 98;
            tbLaserPower.TickFrequency = 10;
            tbLaserPower.Scroll += tbLaserPower_Scroll;
            // 
            // cbEnableLaser
            // 
            cbEnableLaser.AutoSize = true;
            cbEnableLaser.Location = new System.Drawing.Point(6, 118);
            cbEnableLaser.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbEnableLaser.Name = "cbEnableLaser";
            cbEnableLaser.Size = new System.Drawing.Size(91, 19);
            cbEnableLaser.TabIndex = 90;
            cbEnableLaser.Text = "Enable Laser";
            cbEnableLaser.UseVisualStyleBackColor = true;
            cbEnableLaser.CheckedChanged += cbEnableLaser_CheckedChanged;
            // 
            // cbBVLights
            // 
            cbBVLights.AutoSize = true;
            cbBVLights.Checked = true;
            cbBVLights.CheckState = System.Windows.Forms.CheckState.Checked;
            cbBVLights.Location = new System.Drawing.Point(120, 77);
            cbBVLights.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbBVLights.Name = "cbBVLights";
            cbBVLights.Size = new System.Drawing.Size(75, 19);
            cbBVLights.TabIndex = 89;
            cbBVLights.Text = "BV Lights";
            cbBVLights.UseVisualStyleBackColor = true;
            cbBVLights.CheckedChanged += cbBVLights_CheckedChanged;
            // 
            // cbArgonValve
            // 
            cbArgonValve.AutoSize = true;
            cbArgonValve.Location = new System.Drawing.Point(8, 77);
            cbArgonValve.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbArgonValve.Name = "cbArgonValve";
            cbArgonValve.Size = new System.Drawing.Size(89, 19);
            cbArgonValve.TabIndex = 88;
            cbArgonValve.Text = "Argon Valve";
            cbArgonValve.UseVisualStyleBackColor = true;
            cbArgonValve.CheckedChanged += cbArgonValve_CheckedChange;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new System.Drawing.Point(121, 37);
            label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new System.Drawing.Size(74, 15);
            label14.TabIndex = 79;
            label14.Text = "Safety Status";
            // 
            // lbRelay
            // 
            lbRelay.AutoSize = true;
            lbRelay.Location = new System.Drawing.Point(210, 37);
            lbRelay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbRelay.Name = "lbRelay";
            lbRelay.Size = new System.Drawing.Size(23, 15);
            lbRelay.TabIndex = 79;
            lbRelay.Text = "OK";
            // 
            // btnCloseRelay
            // 
            btnCloseRelay.Location = new System.Drawing.Point(7, 31);
            btnCloseRelay.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCloseRelay.Name = "btnCloseRelay";
            btnCloseRelay.Size = new System.Drawing.Size(110, 27);
            btnCloseRelay.TabIndex = 51;
            btnCloseRelay.Text = "Close Relay";
            btnCloseRelay.UseVisualStyleBackColor = true;
            btnCloseRelay.Click += btnCloseRelay_Click;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new System.Drawing.Point(122, 70);
            label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new System.Drawing.Size(51, 15);
            label22.TabIndex = 69;
            label22.Text = "Samples";
            // 
            // tbCalSamples
            // 
            tbCalSamples.Location = new System.Drawing.Point(184, 67);
            tbCalSamples.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalSamples.Name = "tbCalSamples";
            tbCalSamples.Size = new System.Drawing.Size(62, 23);
            tbCalSamples.TabIndex = 68;
            tbCalSamples.Text = "3";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new System.Drawing.Point(268, 70);
            label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label21.Name = "label21";
            label21.Size = new System.Drawing.Size(38, 15);
            label21.TabIndex = 67;
            label21.Text = "Min Z";
            // 
            // tbCalMinZ
            // 
            tbCalMinZ.Location = new System.Drawing.Point(313, 67);
            tbCalMinZ.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalMinZ.Name = "tbCalMinZ";
            tbCalMinZ.Size = new System.Drawing.Size(62, 23);
            tbCalMinZ.TabIndex = 66;
            tbCalMinZ.Text = "-1";
            // 
            // btnStartGridProbe
            // 
            btnStartGridProbe.Location = new System.Drawing.Point(10, 97);
            btnStartGridProbe.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStartGridProbe.Name = "btnStartGridProbe";
            btnStartGridProbe.Size = new System.Drawing.Size(110, 27);
            btnStartGridProbe.TabIndex = 65;
            btnStartGridProbe.Text = "Start Grid Probe";
            btnStartGridProbe.UseVisualStyleBackColor = true;
            btnStartGridProbe.Click += btnStartGridProbe_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new System.Drawing.Point(262, 40);
            label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new System.Drawing.Size(44, 15);
            label17.TabIndex = 64;
            label17.Text = "Y Num";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new System.Drawing.Point(262, 10);
            label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label20.Name = "label20";
            label20.Size = new System.Drawing.Size(44, 15);
            label20.TabIndex = 63;
            label20.Text = "X Num";
            // 
            // tbCalGridY
            // 
            tbCalGridY.Location = new System.Drawing.Point(313, 37);
            tbCalGridY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalGridY.Name = "tbCalGridY";
            tbCalGridY.Size = new System.Drawing.Size(62, 23);
            tbCalGridY.TabIndex = 62;
            tbCalGridY.Text = "5";
            // 
            // tbCalGridX
            // 
            tbCalGridX.Location = new System.Drawing.Point(313, 7);
            tbCalGridX.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalGridX.Name = "tbCalGridX";
            tbCalGridX.Size = new System.Drawing.Size(62, 23);
            tbCalGridX.TabIndex = 61;
            tbCalGridX.Text = "5";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new System.Drawing.Point(140, 40);
            label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new System.Drawing.Size(33, 15);
            label18.TabIndex = 60;
            label18.Text = "Y Inc";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new System.Drawing.Point(140, 10);
            label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new System.Drawing.Size(33, 15);
            label19.TabIndex = 59;
            label19.Text = "X Inc";
            // 
            // tbCalIncY
            // 
            tbCalIncY.Location = new System.Drawing.Point(184, 37);
            tbCalIncY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalIncY.Name = "tbCalIncY";
            tbCalIncY.Size = new System.Drawing.Size(62, 23);
            tbCalIncY.TabIndex = 57;
            tbCalIncY.Text = "1.0";
            // 
            // tbCalIncX
            // 
            tbCalIncX.Location = new System.Drawing.Point(184, 7);
            tbCalIncX.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalIncX.Name = "tbCalIncX";
            tbCalIncX.Size = new System.Drawing.Size(62, 23);
            tbCalIncX.TabIndex = 56;
            tbCalIncX.Text = "1.0";
            // 
            // labelGridStartZ
            // 
            labelGridStartZ.AutoSize = true;
            labelGridStartZ.Location = new System.Drawing.Point(8, 70);
            labelGridStartZ.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelGridStartZ.Name = "labelGridStartZ";
            labelGridStartZ.Size = new System.Drawing.Size(41, 15);
            labelGridStartZ.TabIndex = 55;
            labelGridStartZ.Text = "Start Z";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new System.Drawing.Point(8, 10);
            label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new System.Drawing.Size(41, 15);
            label16.TabIndex = 53;
            label16.Text = "Start X";
            // 
            // tbCalStartZ
            // 
            tbCalStartZ.Location = new System.Drawing.Point(58, 67);
            tbCalStartZ.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalStartZ.Name = "tbCalStartZ";
            tbCalStartZ.Size = new System.Drawing.Size(62, 23);
            tbCalStartZ.TabIndex = 51;
            tbCalStartZ.Text = "0";
            // 
            // tbCalStartY
            // 
            tbCalStartY.Location = new System.Drawing.Point(58, 37);
            tbCalStartY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalStartY.Name = "tbCalStartY";
            tbCalStartY.Size = new System.Drawing.Size(62, 23);
            tbCalStartY.TabIndex = 50;
            tbCalStartY.Text = "0";
            // 
            // tbCalStartX
            // 
            tbCalStartX.Location = new System.Drawing.Point(58, 7);
            tbCalStartX.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCalStartX.Name = "tbCalStartX";
            tbCalStartX.Size = new System.Drawing.Size(62, 23);
            tbCalStartX.TabIndex = 49;
            tbCalStartX.Text = "100";
            // 
            // MeltPool
            // 
            MeltPool.Controls.Add(tabPage2);
            MeltPool.Controls.Add(tabPage1);
            MeltPool.Controls.Add(tabPage3);
            MeltPool.Location = new System.Drawing.Point(1144, 421);
            MeltPool.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MeltPool.Name = "MeltPool";
            MeltPool.SelectedIndex = 0;
            MeltPool.Size = new System.Drawing.Size(413, 222);
            MeltPool.TabIndex = 91;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnSetOrigin);
            tabPage2.Controls.Add(tbToolOffset);
            tabPage2.Controls.Add(lblToolOffset);
            tabPage2.Controls.Add(label30);
            tabPage2.Controls.Add(TouchOffsetX);
            tabPage2.Controls.Add(TouchOffsetY);
            tabPage2.Controls.Add(TouchOffsetZ);
            tabPage2.Controls.Add(btnSaveOffset);
            tabPage2.Controls.Add(label26);
            tabPage2.Controls.Add(label23);
            tabPage2.Controls.Add(tbT0offsetX);
            tabPage2.Controls.Add(tbT0offsetY);
            tabPage2.Controls.Add(tbT0offsetZ);
            tabPage2.Controls.Add(label24);
            tabPage2.Controls.Add(label25);
            tabPage2.Location = new System.Drawing.Point(4, 24);
            tabPage2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage2.Size = new System.Drawing.Size(405, 194);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Toolhead 0";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSetOrigin
            // 
            btnSetOrigin.Location = new System.Drawing.Point(50, 142);
            btnSetOrigin.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSetOrigin.Name = "btnSetOrigin";
            btnSetOrigin.Size = new System.Drawing.Size(75, 40);
            btnSetOrigin.TabIndex = 69;
            btnSetOrigin.Text = "Set Origin";
            btnSetOrigin.UseVisualStyleBackColor = true;
            btnSetOrigin.Click += btnSetOrigin_Click;
            // 
            // tbToolOffset
            // 
            tbToolOffset.Location = new System.Drawing.Point(57, 113);
            tbToolOffset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbToolOffset.Name = "tbToolOffset";
            tbToolOffset.Size = new System.Drawing.Size(62, 23);
            tbToolOffset.TabIndex = 67;
            tbToolOffset.Text = "0";
            // 
            // lblToolOffset
            // 
            lblToolOffset.AutoSize = true;
            lblToolOffset.Location = new System.Drawing.Point(7, 116);
            lblToolOffset.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblToolOffset.Name = "lblToolOffset";
            lblToolOffset.Size = new System.Drawing.Size(39, 15);
            lblToolOffset.TabIndex = 68;
            lblToolOffset.Text = "Offset";
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new System.Drawing.Point(124, 3);
            label30.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label30.Name = "label30";
            label30.Size = new System.Drawing.Size(81, 15);
            label30.TabIndex = 66;
            label30.Text = "Height Sensor";
            // 
            // TouchOffsetX
            // 
            TouchOffsetX.Location = new System.Drawing.Point(128, 22);
            TouchOffsetX.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TouchOffsetX.Name = "TouchOffsetX";
            TouchOffsetX.Size = new System.Drawing.Size(62, 23);
            TouchOffsetX.TabIndex = 63;
            TouchOffsetX.Text = "0";
            // 
            // TouchOffsetY
            // 
            TouchOffsetY.Location = new System.Drawing.Point(128, 52);
            TouchOffsetY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TouchOffsetY.Name = "TouchOffsetY";
            TouchOffsetY.Size = new System.Drawing.Size(62, 23);
            TouchOffsetY.TabIndex = 64;
            TouchOffsetY.Text = "0";
            // 
            // TouchOffsetZ
            // 
            TouchOffsetZ.Location = new System.Drawing.Point(128, 82);
            TouchOffsetZ.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TouchOffsetZ.Name = "TouchOffsetZ";
            TouchOffsetZ.Size = new System.Drawing.Size(62, 23);
            TouchOffsetZ.TabIndex = 65;
            TouchOffsetZ.Text = "0";
            // 
            // btnSaveOffset
            // 
            btnSaveOffset.Location = new System.Drawing.Point(310, 142);
            btnSaveOffset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSaveOffset.Name = "btnSaveOffset";
            btnSaveOffset.Size = new System.Drawing.Size(75, 40);
            btnSaveOffset.TabIndex = 51;
            btnSaveOffset.Text = "Save";
            btnSaveOffset.UseVisualStyleBackColor = true;
            btnSaveOffset.Click += btnSaveOffsets_Click;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new System.Drawing.Point(52, 3);
            label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label26.Name = "label26";
            label26.Size = new System.Drawing.Size(67, 15);
            label26.TabIndex = 62;
            label26.Text = "CNC Offset";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new System.Drawing.Point(6, 25);
            label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label23.Name = "label23";
            label23.Size = new System.Drawing.Size(14, 15);
            label23.TabIndex = 59;
            label23.Text = "X";
            // 
            // tbT0offsetX
            // 
            tbT0offsetX.Location = new System.Drawing.Point(56, 22);
            tbT0offsetX.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbT0offsetX.Name = "tbT0offsetX";
            tbT0offsetX.Size = new System.Drawing.Size(62, 23);
            tbT0offsetX.TabIndex = 56;
            tbT0offsetX.Text = "0";
            // 
            // tbT0offsetY
            // 
            tbT0offsetY.Location = new System.Drawing.Point(56, 52);
            tbT0offsetY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbT0offsetY.Name = "tbT0offsetY";
            tbT0offsetY.Size = new System.Drawing.Size(62, 23);
            tbT0offsetY.TabIndex = 57;
            tbT0offsetY.Text = "0";
            // 
            // tbT0offsetZ
            // 
            tbT0offsetZ.Location = new System.Drawing.Point(56, 82);
            tbT0offsetZ.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbT0offsetZ.Name = "tbT0offsetZ";
            tbT0offsetZ.Size = new System.Drawing.Size(62, 23);
            tbT0offsetZ.TabIndex = 58;
            tbT0offsetZ.Text = "0";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new System.Drawing.Point(6, 55);
            label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label24.Name = "label24";
            label24.Size = new System.Drawing.Size(14, 15);
            label24.TabIndex = 60;
            label24.Text = "Y";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new System.Drawing.Point(6, 85);
            label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label25.Name = "label25";
            label25.Size = new System.Drawing.Size(14, 15);
            label25.TabIndex = 61;
            label25.Text = "Z";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label34);
            tabPage1.Controls.Add(tbCSVPrefix);
            tabPage1.Controls.Add(cbSaveGridCSV);
            tabPage1.Controls.Add(label16);
            tabPage1.Controls.Add(label22);
            tabPage1.Controls.Add(tbCalStartX);
            tabPage1.Controls.Add(tbCalSamples);
            tabPage1.Controls.Add(tbCalStartY);
            tabPage1.Controls.Add(label21);
            tabPage1.Controls.Add(tbCalStartZ);
            tabPage1.Controls.Add(tbCalMinZ);
            tabPage1.Controls.Add(label35);
            tabPage1.Controls.Add(labelGridStartZ);
            tabPage1.Controls.Add(btnStartGridProbe);
            tabPage1.Controls.Add(tbCalIncX);
            tabPage1.Controls.Add(label17);
            tabPage1.Controls.Add(tbCalIncY);
            tabPage1.Controls.Add(label20);
            tabPage1.Controls.Add(label19);
            tabPage1.Controls.Add(tbCalGridY);
            tabPage1.Controls.Add(label18);
            tabPage1.Controls.Add(tbCalGridX);
            tabPage1.Location = new System.Drawing.Point(4, 24);
            tabPage1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage1.Size = new System.Drawing.Size(405, 194);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Manual Calibration";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new System.Drawing.Point(240, 127);
            label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label34.Name = "label34";
            label34.Size = new System.Drawing.Size(61, 15);
            label34.TabIndex = 72;
            label34.Text = "CSV Prefix";
            // 
            // tbCSVPrefix
            // 
            tbCSVPrefix.Location = new System.Drawing.Point(313, 123);
            tbCSVPrefix.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbCSVPrefix.Name = "tbCSVPrefix";
            tbCSVPrefix.Size = new System.Drawing.Size(62, 23);
            tbCSVPrefix.TabIndex = 71;
            tbCSVPrefix.Text = "3";
            // 
            // cbSaveGridCSV
            // 
            cbSaveGridCSV.AutoSize = true;
            cbSaveGridCSV.Location = new System.Drawing.Point(243, 97);
            cbSaveGridCSV.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbSaveGridCSV.Name = "cbSaveGridCSV";
            cbSaveGridCSV.Size = new System.Drawing.Size(99, 19);
            cbSaveGridCSV.TabIndex = 70;
            cbSaveGridCSV.Text = "Save Grid CSV";
            cbSaveGridCSV.UseVisualStyleBackColor = true;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Location = new System.Drawing.Point(8, 40);
            label35.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label35.Name = "label35";
            label35.Size = new System.Drawing.Size(41, 15);
            label35.TabIndex = 54;
            label35.Text = "Start Y";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(label38);
            tabPage3.Controls.Add(btnSaveMeltPoolConstants);
            tabPage3.Controls.Add(label39);
            tabPage3.Controls.Add(tbxMeltPoolCorrectionFactor);
            tabPage3.Controls.Add(label33);
            tabPage3.Controls.Add(tbxDesiredMeltPoolD);
            tabPage3.Location = new System.Drawing.Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new System.Windows.Forms.Padding(3);
            tabPage3.Size = new System.Drawing.Size(405, 194);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Melt Pool";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Location = new System.Drawing.Point(156, 15);
            label38.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label38.Name = "label38";
            label38.Size = new System.Drawing.Size(29, 15);
            label38.TabIndex = 65;
            label38.Text = "mm";
            // 
            // btnSaveMeltPoolConstants
            // 
            btnSaveMeltPoolConstants.Location = new System.Drawing.Point(18, 151);
            btnSaveMeltPoolConstants.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSaveMeltPoolConstants.Name = "btnSaveMeltPoolConstants";
            btnSaveMeltPoolConstants.Size = new System.Drawing.Size(71, 27);
            btnSaveMeltPoolConstants.TabIndex = 64;
            btnSaveMeltPoolConstants.Text = "Save";
            btnSaveMeltPoolConstants.UseVisualStyleBackColor = true;
            btnSaveMeltPoolConstants.Click += btnSaveMeltPoolConstants_Click;
            // 
            // label39
            // 
            label39.AutoSize = true;
            label39.Location = new System.Drawing.Point(11, 44);
            label39.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label39.Name = "label39";
            label39.Size = new System.Drawing.Size(99, 15);
            label39.TabIndex = 63;
            label39.Text = "Correction Factor";
            // 
            // tbxMeltPoolCorrectionFactor
            // 
            tbxMeltPoolCorrectionFactor.Location = new System.Drawing.Point(116, 40);
            tbxMeltPoolCorrectionFactor.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbxMeltPoolCorrectionFactor.Name = "tbxMeltPoolCorrectionFactor";
            tbxMeltPoolCorrectionFactor.Size = new System.Drawing.Size(37, 23);
            tbxMeltPoolCorrectionFactor.TabIndex = 62;
            tbxMeltPoolCorrectionFactor.Text = "400";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new System.Drawing.Point(11, 15);
            label33.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label33.Name = "label33";
            label33.Size = new System.Drawing.Size(97, 15);
            label33.TabIndex = 61;
            label33.Text = "Desired Diameter";
            // 
            // tbxDesiredMeltPoolD
            // 
            tbxDesiredMeltPoolD.Location = new System.Drawing.Point(116, 11);
            tbxDesiredMeltPoolD.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbxDesiredMeltPoolD.Name = "tbxDesiredMeltPoolD";
            tbxDesiredMeltPoolD.Size = new System.Drawing.Size(37, 23);
            tbxDesiredMeltPoolD.TabIndex = 60;
            tbxDesiredMeltPoolD.Text = "0.5";
            // 
            // btnBedMapping
            // 
            btnBedMapping.Location = new System.Drawing.Point(16, 178);
            btnBedMapping.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnBedMapping.Name = "btnBedMapping";
            btnBedMapping.Size = new System.Drawing.Size(149, 52);
            btnBedMapping.TabIndex = 93;
            btnBedMapping.Text = "Map Bed";
            btnBedMapping.UseVisualStyleBackColor = true;
            btnBedMapping.Click += btnBedMapping_Click;
            // 
            // bgTopoControls
            // 
            bgTopoControls.Controls.Add(rbtnEnableT0_Topo);
            bgTopoControls.Controls.Add(rbtnEnable_Topo);
            bgTopoControls.Controls.Add(rbtnDisableTopo);
            bgTopoControls.Location = new System.Drawing.Point(1017, 21);
            bgTopoControls.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            bgTopoControls.Name = "bgTopoControls";
            bgTopoControls.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            bgTopoControls.Size = new System.Drawing.Size(124, 107);
            bgTopoControls.TabIndex = 94;
            bgTopoControls.TabStop = false;
            bgTopoControls.Text = "Topo Enable";
            // 
            // rbtnEnableT0_Topo
            // 
            rbtnEnableT0_Topo.AutoSize = true;
            rbtnEnableT0_Topo.Location = new System.Drawing.Point(8, 77);
            rbtnEnableT0_Topo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            rbtnEnableT0_Topo.Name = "rbtnEnableT0_Topo";
            rbtnEnableT0_Topo.Size = new System.Drawing.Size(75, 19);
            rbtnEnableT0_Topo.TabIndex = 3;
            rbtnEnableT0_Topo.Text = "Enable T0";
            rbtnEnableT0_Topo.UseVisualStyleBackColor = true;
            rbtnEnableT0_Topo.CheckedChanged += rbtnEnableT0_Topo_CheckedChanged;
            // 
            // rbtnEnable_Topo
            // 
            rbtnEnable_Topo.AutoSize = true;
            rbtnEnable_Topo.Enabled = false;
            rbtnEnable_Topo.Location = new System.Drawing.Point(7, 51);
            rbtnEnable_Topo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            rbtnEnable_Topo.Name = "rbtnEnable_Topo";
            rbtnEnable_Topo.Size = new System.Drawing.Size(60, 19);
            rbtnEnable_Topo.TabIndex = 1;
            rbtnEnable_Topo.Text = "Enable";
            rbtnEnable_Topo.UseVisualStyleBackColor = true;
            rbtnEnable_Topo.CheckedChanged += rbtnEnable_Topo_CheckedChanged;
            // 
            // rbtnDisableTopo
            // 
            rbtnDisableTopo.AutoSize = true;
            rbtnDisableTopo.Enabled = false;
            rbtnDisableTopo.Location = new System.Drawing.Point(8, 27);
            rbtnDisableTopo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            rbtnDisableTopo.Name = "rbtnDisableTopo";
            rbtnDisableTopo.Size = new System.Drawing.Size(63, 19);
            rbtnDisableTopo.TabIndex = 0;
            rbtnDisableTopo.TabStop = true;
            rbtnDisableTopo.Text = "Disable";
            rbtnDisableTopo.UseVisualStyleBackColor = true;
            rbtnDisableTopo.CheckedChanged += rbtnDisableTopo_CheckedChanged;
            // 
            // btnMapBedIteration
            // 
            btnMapBedIteration.Location = new System.Drawing.Point(1564, 32);
            btnMapBedIteration.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnMapBedIteration.Name = "btnMapBedIteration";
            btnMapBedIteration.Size = new System.Drawing.Size(166, 52);
            btnMapBedIteration.TabIndex = 95;
            btnMapBedIteration.Text = "Map Bed Iterative";
            btnMapBedIteration.UseVisualStyleBackColor = true;
            btnMapBedIteration.Click += btnMapBedIteration_Click;
            // 
            // tbIterations
            // 
            tbIterations.Location = new System.Drawing.Point(1668, 97);
            tbIterations.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbIterations.Name = "tbIterations";
            tbIterations.Size = new System.Drawing.Size(62, 23);
            tbIterations.TabIndex = 61;
            tbIterations.Text = "30";
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Location = new System.Drawing.Point(1586, 100);
            label43.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label43.Name = "label43";
            label43.Size = new System.Drawing.Size(56, 15);
            label43.TabIndex = 97;
            label43.Text = "Iterations";
            // 
            // btnDisable
            // 
            btnDisable.Location = new System.Drawing.Point(884, 92);
            btnDisable.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDisable.Name = "btnDisable";
            btnDisable.Size = new System.Drawing.Size(72, 57);
            btnDisable.TabIndex = 98;
            btnDisable.Text = "Disable";
            btnDisable.UseVisualStyleBackColor = true;
            btnDisable.Click += btnDisable_Click;
            // 
            // btnCreateABLPoints
            // 
            btnCreateABLPoints.Location = new System.Drawing.Point(1566, 288);
            btnCreateABLPoints.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCreateABLPoints.Name = "btnCreateABLPoints";
            btnCreateABLPoints.Size = new System.Drawing.Size(168, 28);
            btnCreateABLPoints.TabIndex = 100;
            btnCreateABLPoints.Text = "Create ABL Points";
            btnCreateABLPoints.UseVisualStyleBackColor = true;
            btnCreateABLPoints.Click += btnCreateABLPoints_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new System.Drawing.Point(1573, 261);
            label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new System.Drawing.Size(26, 15);
            label12.TabIndex = 101;
            label12.Text = "p11";
            // 
            // tbP00y
            // 
            tbP00y.Location = new System.Drawing.Point(1679, 228);
            tbP00y.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbP00y.Name = "tbP00y";
            tbP00y.Size = new System.Drawing.Size(62, 23);
            tbP00y.TabIndex = 99;
            tbP00y.Text = "1";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new System.Drawing.Point(1573, 232);
            label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new System.Drawing.Size(26, 15);
            label15.TabIndex = 103;
            label15.Text = "p00";
            // 
            // tbP00x
            // 
            tbP00x.Location = new System.Drawing.Point(1609, 228);
            tbP00x.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbP00x.Name = "tbP00x";
            tbP00x.Size = new System.Drawing.Size(62, 23);
            tbP00x.TabIndex = 102;
            tbP00x.Text = "160";
            // 
            // tbP11x
            // 
            tbP11x.Location = new System.Drawing.Point(1609, 257);
            tbP11x.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbP11x.Name = "tbP11x";
            tbP11x.Size = new System.Drawing.Size(62, 23);
            tbP11x.TabIndex = 105;
            tbP11x.Text = "270";
            // 
            // tbP11y
            // 
            tbP11y.Location = new System.Drawing.Point(1679, 257);
            tbP11y.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tbP11y.Name = "tbP11y";
            tbP11y.Size = new System.Drawing.Size(62, 23);
            tbP11y.TabIndex = 104;
            tbP11y.Text = "170";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new System.Drawing.Point(1625, 204);
            label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label27.Name = "label27";
            label27.Size = new System.Drawing.Size(13, 15);
            label27.TabIndex = 106;
            label27.Text = "x";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new System.Drawing.Point(1701, 204);
            label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label28.Name = "label28";
            label28.Size = new System.Drawing.Size(13, 15);
            label28.TabIndex = 107;
            label28.Text = "y";
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(1566, 360);
            button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(167, 27);
            button1.TabIndex = 53;
            button1.Text = "Find 0 Bed";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnFind0Bed_Click;
            // 
            // btnDeployBLT
            // 
            btnDeployBLT.Location = new System.Drawing.Point(1563, 421);
            btnDeployBLT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDeployBLT.Name = "btnDeployBLT";
            btnDeployBLT.Size = new System.Drawing.Size(167, 27);
            btnDeployBLT.TabIndex = 108;
            btnDeployBLT.Text = "Deploy Height Sensor";
            btnDeployBLT.UseVisualStyleBackColor = true;
            btnDeployBLT.Click += btnDeployBLT_Click;
            // 
            // btnStowBLT
            // 
            btnStowBLT.Location = new System.Drawing.Point(1564, 455);
            btnStowBLT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStowBLT.Name = "btnStowBLT";
            btnStowBLT.Size = new System.Drawing.Size(167, 27);
            btnStowBLT.TabIndex = 109;
            btnStowBLT.Text = "Stow Height Sensor";
            btnStowBLT.UseVisualStyleBackColor = true;
            btnStowBLT.Click += btnStowBLT_Click;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new System.Drawing.Point(1564, 597);
            label29.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label29.Name = "label29";
            label29.Size = new System.Drawing.Size(93, 15);
            label29.TabIndex = 111;
            label29.Text = "Used Wire (mm)";
            // 
            // lbWireCounter
            // 
            lbWireCounter.AutoSize = true;
            lbWireCounter.Location = new System.Drawing.Point(1605, 620);
            lbWireCounter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbWireCounter.Name = "lbWireCounter";
            lbWireCounter.Size = new System.Drawing.Size(13, 15);
            lbWireCounter.TabIndex = 110;
            lbWireCounter.Text = "0";
            // 
            // btnResetWire
            // 
            btnResetWire.Location = new System.Drawing.Point(1668, 612);
            btnResetWire.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnResetWire.Name = "btnResetWire";
            btnResetWire.Size = new System.Drawing.Size(84, 27);
            btnResetWire.TabIndex = 112;
            btnResetWire.Text = "Reset";
            btnResetWire.UseVisualStyleBackColor = true;
            btnResetWire.Click += btnResetWire_Click;
            // 
            // CurrentFile
            // 
            CurrentFile.AutoSize = true;
            CurrentFile.Location = new System.Drawing.Point(450, 158);
            CurrentFile.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            CurrentFile.Name = "CurrentFile";
            CurrentFile.Size = new System.Drawing.Size(36, 15);
            CurrentFile.TabIndex = 101;
            CurrentFile.Text = "None";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new System.Drawing.Point(350, 158);
            label32.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label32.Name = "label32";
            label32.Size = new System.Drawing.Size(100, 15);
            label32.TabIndex = 100;
            label32.Text = "File name loaded:";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new System.Drawing.Point(16, 341);
            richTextBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new System.Drawing.Size(836, 299);
            richTextBox1.TabIndex = 113;
            richTextBox1.Text = "";
            // 
            // btnMoveToHead
            // 
            btnMoveToHead.Location = new System.Drawing.Point(1565, 488);
            btnMoveToHead.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnMoveToHead.Name = "btnMoveToHead";
            btnMoveToHead.Size = new System.Drawing.Size(165, 27);
            btnMoveToHead.TabIndex = 67;
            btnMoveToHead.Text = "Move to Head";
            btnMoveToHead.UseVisualStyleBackColor = true;
            btnMoveToHead.Click += btnMoveToHead_Click;
            // 
            // btnMoveToBLTouchSensor
            // 
            btnMoveToBLTouchSensor.Location = new System.Drawing.Point(1565, 521);
            btnMoveToBLTouchSensor.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnMoveToBLTouchSensor.Name = "btnMoveToBLTouchSensor";
            btnMoveToBLTouchSensor.Size = new System.Drawing.Size(165, 27);
            btnMoveToBLTouchSensor.TabIndex = 68;
            btnMoveToBLTouchSensor.Text = "Move to Height Sensor";
            btnMoveToBLTouchSensor.UseVisualStyleBackColor = true;
            btnMoveToBLTouchSensor.Click += btnMoveToBLTouch_Click;
            // 
            // PartHeight
            // 
            PartHeight.AutoSize = true;
            PartHeight.Location = new System.Drawing.Point(1658, 561);
            PartHeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            PartHeight.Name = "PartHeight";
            PartHeight.Size = new System.Drawing.Size(13, 15);
            PartHeight.TabIndex = 114;
            PartHeight.Text = "0";
            // 
            // btnMeasureHeight
            // 
            btnMeasureHeight.Location = new System.Drawing.Point(1565, 555);
            btnMeasureHeight.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnMeasureHeight.Name = "btnMeasureHeight";
            btnMeasureHeight.Size = new System.Drawing.Size(77, 27);
            btnMeasureHeight.TabIndex = 115;
            btnMeasureHeight.Text = "Measure";
            btnMeasureHeight.UseVisualStyleBackColor = true;
            btnMeasureHeight.Click += btnMeasureHeight_Click;
            // 
            // AgitoTestFormDeD
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1770, 703);
            Controls.Add(btnMeasureHeight);
            Controls.Add(PartHeight);
            Controls.Add(btnMoveToBLTouchSensor);
            Controls.Add(CurrentLayerText);
            Controls.Add(btnMoveToHead);
            Controls.Add(richTextBox1);
            Controls.Add(label36);
            Controls.Add(CurrentFile);
            Controls.Add(btnResetWire);
            Controls.Add(label32);
            Controls.Add(label29);
            Controls.Add(lbWireCounter);
            Controls.Add(btnStowBLT);
            Controls.Add(btnDeployBLT);
            Controls.Add(button1);
            Controls.Add(label28);
            Controls.Add(label27);
            Controls.Add(tbP11x);
            Controls.Add(tbP11y);
            Controls.Add(label15);
            Controls.Add(tbP00x);
            Controls.Add(btnCreateABLPoints);
            Controls.Add(label12);
            Controls.Add(tbP00y);
            Controls.Add(btnDisable);
            Controls.Add(btnBedLevel);
            Controls.Add(label43);
            Controls.Add(tbIterations);
            Controls.Add(btnMapBedIteration);
            Controls.Add(bgTopoControls);
            Controls.Add(btnBedMapping);
            Controls.Add(MeltPool);
            Controls.Add(BtnReset);
            Controls.Add(groupBox8);
            Controls.Add(groupBox7);
            Controls.Add(lbFeedrateOverride);
            Controls.Add(label10);
            Controls.Add(tbFeedrateOverride);
            Controls.Add(lbFeedrate);
            Controls.Add(label9);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(btnResetLimit);
            Controls.Add(extruderUpDown);
            Controls.Add(lblExtrusionSpeed);
            Controls.Add(lblExtrude);
            Controls.Add(btnExtrude);
            Controls.Add(btnRetract);
            Controls.Add(lblRetract);
            Controls.Add(btnAutoBedLevel);
            Controls.Add(btnAbort);
            Controls.Add(LimitValue);
            Controls.Add(lblLimitX);
            Controls.Add(ToolheadXLimit);
            Controls.Add(lblEnableSetHozzle);
            Controls.Add(btnSetHeaterTemp);
            Controls.Add(btnEnableHeater);
            Controls.Add(lblSelectToolhead);
            Controls.Add(ToolheadDropdown);
            Controls.Add(HozzleSetTemp);
            Controls.Add(statusStrip1);
            Controls.Add(debugText);
            Controls.Add(btnPrint);
            Controls.Add(btnSelectFile);
            Controls.Add(btnZero);
            Controls.Add(btnHome);
            Controls.Add(btnConnect);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "AgitoTestFormDeD";
            Text = "Agito HAL HMI Version: 0.0.0";
            FormClosing += Form1_Closing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)HozzleSetTemp).EndInit();
            ((System.ComponentModel.ISupportInitialize)ToolheadXLimit).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)extruderUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUDfirstLayer).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nupForceZPosition).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbFeedrateOverride).EndInit();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbarLaserOverride).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTestTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbLaserPower).EndInit();
            MeltPool.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            bgTopoControls.ResumeLayout(false);
            bgTopoControls.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
        private System.Windows.Forms.TabControl MeltPool;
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
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox TouchOffsetX;
        private System.Windows.Forms.TextBox TouchOffsetY;
        private System.Windows.Forms.TextBox TouchOffsetZ;
        private System.Windows.Forms.Label CurrentLayerText;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.TextBox tbxDesiredMeltPoolD;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.TextBox tbxMeltPoolCorrectionFactor;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Button btnSaveMeltPoolConstants;
        private System.Windows.Forms.Button btnMoveToBLTouchSensor;
        private System.Windows.Forms.Button btnMoveToHead;
        private System.Windows.Forms.ToolStripStatusLabel lblWireTouch;
        private System.Windows.Forms.ToolStripStatusLabel WireTouchVal;
        private System.Windows.Forms.ToolStripStatusLabel lblEStopPressed;
        private System.Windows.Forms.ToolStripStatusLabel EStopPressed;
        private System.Windows.Forms.TextBox tbToolOffset;
        private System.Windows.Forms.Label lblToolOffset;
        private System.Windows.Forms.Button btnSetOrigin;
        private System.Windows.Forms.Label PartHeight;
        private System.Windows.Forms.Button btnMeasureHeight;
    }
}

