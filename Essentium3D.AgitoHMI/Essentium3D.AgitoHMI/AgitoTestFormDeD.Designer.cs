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
            this.cbBVLights = new System.Windows.Forms.CheckBox();
            this.cbVacuumBed = new System.Windows.Forms.CheckBox();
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
            this.btnSaveCalConfig = new System.Windows.Forms.Button();
            this.T0CalType = new System.Windows.Forms.ComboBox();
            this.btnAutoCal = new System.Windows.Forms.Button();
            this.tbAutoRefTemp0 = new System.Windows.Forms.TextBox();
            this.lblRefTemp0 = new System.Windows.Forms.Label();
            this.tbAutoMinZ = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.tbAutoT0X = new System.Windows.Forms.TextBox();
            this.tbAutoT0Y = new System.Windows.Forms.TextBox();
            this.tbAutoT0Z = new System.Windows.Forms.TextBox();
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
            this.btnDeployTouch = new System.Windows.Forms.Button();
            this.btnStowPin = new System.Windows.Forms.Button();
            this.btnReleaseAlarm = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).BeginInit();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDfirstLayer)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbFeedrateOverride)).BeginInit();
            this.groupBox7.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.bgTopoControls.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(18, 18);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(192, 69);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnHome
            // 
            this.btnHome.Enabled = false;
            this.btnHome.Location = new System.Drawing.Point(219, 18);
            this.btnHome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(192, 69);
            this.btnHome.TabIndex = 2;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnJogRelative
            // 
            this.btnJogRelative.Enabled = false;
            this.btnJogRelative.Location = new System.Drawing.Point(573, 23);
            this.btnJogRelative.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnJogRelative.Name = "btnJogRelative";
            this.btnJogRelative.Size = new System.Drawing.Size(112, 35);
            this.btnJogRelative.TabIndex = 3;
            this.btnJogRelative.Text = "Jog Relative";
            this.btnJogRelative.UseVisualStyleBackColor = true;
            this.btnJogRelative.Click += new System.EventHandler(this.btnJog_Click);
            // 
            // btnZero
            // 
            this.btnZero.Enabled = false;
            this.btnZero.Location = new System.Drawing.Point(18, 91);
            this.btnZero.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnZero.Name = "btnZero";
            this.btnZero.Size = new System.Drawing.Size(192, 69);
            this.btnZero.TabIndex = 4;
            this.btnZero.Text = "Zero Bed";
            this.btnZero.UseVisualStyleBackColor = true;
            this.btnZero.Click += new System.EventHandler(this.btnZero_Click);
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Location = new System.Drawing.Point(219, 91);
            this.btnSelectFile.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(192, 69);
            this.btnSelectFile.TabIndex = 5;
            this.btnSelectFile.Text = "Select File";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Enabled = false;
            this.btnPrint.Location = new System.Drawing.Point(219, 165);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(192, 69);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // HozzleSetTemp
            // 
            this.HozzleSetTemp.Location = new System.Drawing.Point(718, 45);
            this.HozzleSetTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.HozzleSetTemp.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.HozzleSetTemp.Name = "HozzleSetTemp";
            this.HozzleSetTemp.Size = new System.Drawing.Size(150, 26);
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
            this.ToolheadDropdown.Location = new System.Drawing.Point(454, 43);
            this.ToolheadDropdown.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ToolheadDropdown.Name = "ToolheadDropdown";
            this.ToolheadDropdown.Size = new System.Drawing.Size(186, 28);
            this.ToolheadDropdown.TabIndex = 12;
            this.ToolheadDropdown.SelectedIndexChanged += new System.EventHandler(this.ToolheadDropdown_SelectedIndexChanged);
            // 
            // lblSelectToolhead
            // 
            this.lblSelectToolhead.AutoSize = true;
            this.lblSelectToolhead.Location = new System.Drawing.Point(450, 18);
            this.lblSelectToolhead.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelectToolhead.Name = "lblSelectToolhead";
            this.lblSelectToolhead.Size = new System.Drawing.Size(128, 20);
            this.lblSelectToolhead.TabIndex = 13;
            this.lblSelectToolhead.Text = "Select Toolhead:";
            // 
            // btnEnableHeater
            // 
            this.btnEnableHeater.Location = new System.Drawing.Point(886, 43);
            this.btnEnableHeater.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEnableHeater.Name = "btnEnableHeater";
            this.btnEnableHeater.Size = new System.Drawing.Size(112, 35);
            this.btnEnableHeater.TabIndex = 14;
            this.btnEnableHeater.Text = "Enable";
            this.btnEnableHeater.UseVisualStyleBackColor = true;
            this.btnEnableHeater.Click += new System.EventHandler(this.EnableHeater_Click);
            // 
            // btnSetHeaterTemp
            // 
            this.btnSetHeaterTemp.Location = new System.Drawing.Point(1008, 43);
            this.btnSetHeaterTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSetHeaterTemp.Name = "btnSetHeaterTemp";
            this.btnSetHeaterTemp.Size = new System.Drawing.Size(112, 35);
            this.btnSetHeaterTemp.TabIndex = 15;
            this.btnSetHeaterTemp.Text = "Set";
            this.btnSetHeaterTemp.UseVisualStyleBackColor = true;
            this.btnSetHeaterTemp.Click += new System.EventHandler(this.SetHeaterTemp_Click);
            // 
            // lblEnableSetHozzle
            // 
            this.lblEnableSetHozzle.AutoSize = true;
            this.lblEnableSetHozzle.Location = new System.Drawing.Point(717, 18);
            this.lblEnableSetHozzle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEnableSetHozzle.Name = "lblEnableSetHozzle";
            this.lblEnableSetHozzle.Size = new System.Drawing.Size(197, 20);
            this.lblEnableSetHozzle.TabIndex = 16;
            this.lblEnableSetHozzle.Text = "Enable / Set Hozzle Temp:";
            // 
            // btnJogToPoint
            // 
            this.btnJogToPoint.Location = new System.Drawing.Point(573, 80);
            this.btnJogToPoint.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnJogToPoint.Name = "btnJogToPoint";
            this.btnJogToPoint.Size = new System.Drawing.Size(112, 35);
            this.btnJogToPoint.TabIndex = 17;
            this.btnJogToPoint.Text = "Jog to Point";
            this.btnJogToPoint.UseVisualStyleBackColor = true;
            this.btnJogToPoint.Click += new System.EventHandler(this.btnJogToPoint_Click);
            // 
            // lblJogRelative
            // 
            this.lblJogRelative.AutoSize = true;
            this.lblJogRelative.Location = new System.Drawing.Point(15, 31);
            this.lblJogRelative.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblJogRelative.Name = "lblJogRelative";
            this.lblJogRelative.Size = new System.Drawing.Size(175, 20);
            this.lblJogRelative.TabIndex = 18;
            this.lblJogRelative.Text = "Relative Jog Distances:";
            // 
            // lblJogToPoint
            // 
            this.lblJogToPoint.AutoSize = true;
            this.lblJogToPoint.Location = new System.Drawing.Point(15, 88);
            this.lblJogToPoint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblJogToPoint.Name = "lblJogToPoint";
            this.lblJogToPoint.Size = new System.Drawing.Size(187, 20);
            this.lblJogToPoint.TabIndex = 19;
            this.lblJogToPoint.Text = "Jog to Point Coordinates:";
            // 
            // jogRelativeX
            // 
            this.jogRelativeX.Location = new System.Drawing.Point(232, 26);
            this.jogRelativeX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.jogRelativeX.Name = "jogRelativeX";
            this.jogRelativeX.Size = new System.Drawing.Size(79, 26);
            this.jogRelativeX.TabIndex = 20;
            this.jogRelativeX.Text = "0";
            // 
            // jogRelativeY
            // 
            this.jogRelativeY.Location = new System.Drawing.Point(352, 26);
            this.jogRelativeY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.jogRelativeY.Name = "jogRelativeY";
            this.jogRelativeY.Size = new System.Drawing.Size(79, 26);
            this.jogRelativeY.TabIndex = 21;
            this.jogRelativeY.Text = "0";
            // 
            // jogRelativeZ
            // 
            this.jogRelativeZ.Location = new System.Drawing.Point(472, 26);
            this.jogRelativeZ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.jogRelativeZ.Name = "jogRelativeZ";
            this.jogRelativeZ.Size = new System.Drawing.Size(79, 26);
            this.jogRelativeZ.TabIndex = 22;
            this.jogRelativeZ.Text = "0";
            // 
            // lblRelativeX
            // 
            this.lblRelativeX.AutoSize = true;
            this.lblRelativeX.Location = new System.Drawing.Point(202, 31);
            this.lblRelativeX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRelativeX.Name = "lblRelativeX";
            this.lblRelativeX.Size = new System.Drawing.Size(20, 20);
            this.lblRelativeX.TabIndex = 23;
            this.lblRelativeX.Text = "X";
            // 
            // lblRelativeY
            // 
            this.lblRelativeY.AutoSize = true;
            this.lblRelativeY.Location = new System.Drawing.Point(322, 31);
            this.lblRelativeY.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRelativeY.Name = "lblRelativeY";
            this.lblRelativeY.Size = new System.Drawing.Size(20, 20);
            this.lblRelativeY.TabIndex = 24;
            this.lblRelativeY.Text = "Y";
            // 
            // lblRelativeZ
            // 
            this.lblRelativeZ.AutoSize = true;
            this.lblRelativeZ.Location = new System.Drawing.Point(442, 31);
            this.lblRelativeZ.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRelativeZ.Name = "lblRelativeZ";
            this.lblRelativeZ.Size = new System.Drawing.Size(19, 20);
            this.lblRelativeZ.TabIndex = 25;
            this.lblRelativeZ.Text = "Z";
            // 
            // lblPointZ
            // 
            this.lblPointZ.AutoSize = true;
            this.lblPointZ.Location = new System.Drawing.Point(442, 88);
            this.lblPointZ.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPointZ.Name = "lblPointZ";
            this.lblPointZ.Size = new System.Drawing.Size(19, 20);
            this.lblPointZ.TabIndex = 31;
            this.lblPointZ.Text = "Z";
            // 
            // lblPointY
            // 
            this.lblPointY.AutoSize = true;
            this.lblPointY.Location = new System.Drawing.Point(322, 88);
            this.lblPointY.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPointY.Name = "lblPointY";
            this.lblPointY.Size = new System.Drawing.Size(20, 20);
            this.lblPointY.TabIndex = 30;
            this.lblPointY.Text = "Y";
            // 
            // lblPointX
            // 
            this.lblPointX.AutoSize = true;
            this.lblPointX.Location = new System.Drawing.Point(202, 89);
            this.lblPointX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPointX.Name = "lblPointX";
            this.lblPointX.Size = new System.Drawing.Size(20, 20);
            this.lblPointX.TabIndex = 29;
            this.lblPointX.Text = "X";
            // 
            // jogPointZ
            // 
            this.jogPointZ.Location = new System.Drawing.Point(472, 83);
            this.jogPointZ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.jogPointZ.Name = "jogPointZ";
            this.jogPointZ.Size = new System.Drawing.Size(79, 26);
            this.jogPointZ.TabIndex = 28;
            this.jogPointZ.Text = "0";
            // 
            // jogPointY
            // 
            this.jogPointY.Location = new System.Drawing.Point(352, 83);
            this.jogPointY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.jogPointY.Name = "jogPointY";
            this.jogPointY.Size = new System.Drawing.Size(79, 26);
            this.jogPointY.TabIndex = 27;
            this.jogPointY.Text = "0";
            // 
            // jogPointX
            // 
            this.jogPointX.Location = new System.Drawing.Point(232, 83);
            this.jogPointX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.jogPointX.Name = "jogPointX";
            this.jogPointX.Size = new System.Drawing.Size(79, 26);
            this.jogPointX.TabIndex = 26;
            this.jogPointX.Text = "0";
            // 
            // ToolheadXLimit
            // 
            this.ToolheadXLimit.LargeChange = 75;
            this.ToolheadXLimit.Location = new System.Drawing.Point(20, 385);
            this.ToolheadXLimit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ToolheadXLimit.Maximum = 830;
            this.ToolheadXLimit.Minimum = 70;
            this.ToolheadXLimit.Name = "ToolheadXLimit";
            this.ToolheadXLimit.Size = new System.Drawing.Size(1002, 69);
            this.ToolheadXLimit.TabIndex = 32;
            this.ToolheadXLimit.TickFrequency = 10;
            this.ToolheadXLimit.Value = 75;
            this.ToolheadXLimit.Scroll += new System.EventHandler(this.ToolheadXLimit_Scroll);
            // 
            // lblLimitX
            // 
            this.lblLimitX.AutoSize = true;
            this.lblLimitX.Location = new System.Drawing.Point(1018, 385);
            this.lblLimitX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLimitX.Name = "lblLimitX";
            this.lblLimitX.Size = new System.Drawing.Size(46, 20);
            this.lblLimitX.TabIndex = 33;
            this.lblLimitX.Text = "Limit:";
            // 
            // LimitValue
            // 
            this.LimitValue.AutoSize = true;
            this.LimitValue.Location = new System.Drawing.Point(1062, 385);
            this.LimitValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LimitValue.Name = "LimitValue";
            this.LimitValue.Size = new System.Drawing.Size(61, 20);
            this.LimitValue.TabIndex = 34;
            this.LimitValue.Text = "Default";
            // 
            // debugText
            // 
            this.debugText.Location = new System.Drawing.Point(18, 454);
            this.debugText.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.debugText.Multiline = true;
            this.debugText.Name = "debugText";
            this.debugText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.debugText.Size = new System.Drawing.Size(1099, 399);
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 926);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 21, 0);
            this.statusStrip1.Size = new System.Drawing.Size(2241, 54);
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
            this.T0.Size = new System.Drawing.Size(22, 47);
            this.T0.Text = "T0";
            // 
            // lblX0
            // 
            this.lblX0.AutoSize = false;
            this.lblX0.Name = "lblX0";
            this.lblX0.Size = new System.Drawing.Size(32, 47);
            this.lblX0.Text = "X:";
            // 
            // X0Val
            // 
            this.X0Val.AutoSize = false;
            this.X0Val.Name = "X0Val";
            this.X0Val.Size = new System.Drawing.Size(50, 47);
            this.X0Val.Text = "0";
            this.X0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbX0Home
            // 
            this.lbX0Home.AutoSize = false;
            this.lbX0Home.Name = "lbX0Home";
            this.lbX0Home.Size = new System.Drawing.Size(140, 47);
            this.lbX0Home.Text = "Home: OFF";
            // 
            // lblY0
            // 
            this.lblY0.AutoSize = false;
            this.lblY0.Name = "lblY0";
            this.lblY0.Size = new System.Drawing.Size(32, 47);
            this.lblY0.Text = "Y:";
            // 
            // Y0Val
            // 
            this.Y0Val.AutoSize = false;
            this.Y0Val.Name = "Y0Val";
            this.Y0Val.Size = new System.Drawing.Size(50, 47);
            this.Y0Val.Text = "0";
            this.Y0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbY0Home
            // 
            this.lbY0Home.AutoSize = false;
            this.lbY0Home.Name = "lbY0Home";
            this.lbY0Home.Size = new System.Drawing.Size(140, 47);
            this.lbY0Home.Text = "Home: OFF";
            // 
            // lblZ0
            // 
            this.lblZ0.AutoSize = false;
            this.lblZ0.Name = "lblZ0";
            this.lblZ0.Size = new System.Drawing.Size(32, 47);
            this.lblZ0.Text = "Z:";
            // 
            // Z0Val
            // 
            this.Z0Val.AutoSize = false;
            this.Z0Val.Name = "Z0Val";
            this.Z0Val.Size = new System.Drawing.Size(50, 47);
            this.Z0Val.Text = "0";
            this.Z0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbZ1Home
            // 
            this.lbZ1Home.AutoSize = false;
            this.lbZ1Home.Name = "lbZ1Home";
            this.lbZ1Home.Size = new System.Drawing.Size(140, 47);
            this.lbZ1Home.Text = "Home: OFF";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(25, 47);
            this.toolStripStatusLabel2.Text = "E:";
            // 
            // E0Val
            // 
            this.E0Val.AutoSize = false;
            this.E0Val.Name = "E0Val";
            this.E0Val.Size = new System.Drawing.Size(100, 47);
            this.E0Val.Text = "0";
            this.E0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblT0
            // 
            this.lblT0.Name = "lblT0";
            this.lblT0.Size = new System.Drawing.Size(25, 47);
            this.lblT0.Text = "T:";
            // 
            // T0Val
            // 
            this.T0Val.AutoSize = false;
            this.T0Val.Name = "T0Val";
            this.T0Val.Size = new System.Drawing.Size(120, 47);
            // 
            // lbTouch0
            // 
            this.lbTouch0.Name = "lbTouch0";
            this.lbTouch0.Size = new System.Drawing.Size(58, 47);
            this.lbTouch0.Text = "Touch";
            // 
            // Touch0Val
            // 
            this.Touch0Val.AutoSize = false;
            this.Touch0Val.Name = "Touch0Val";
            this.Touch0Val.Size = new System.Drawing.Size(50, 47);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(97, 47);
            this.toolStripStatusLabel1.Text = "Calibration";
            // 
            // lbCalVal
            // 
            this.lbCalVal.AutoSize = false;
            this.lbCalVal.Name = "lbCalVal";
            this.lbCalVal.Size = new System.Drawing.Size(110, 47);
            // 
            // lblBedTemp
            // 
            this.lblBedTemp.Name = "lblBedTemp";
            this.lblBedTemp.Size = new System.Drawing.Size(94, 47);
            this.lblBedTemp.Text = "Bed Temp:";
            // 
            // lblBedTempVal
            // 
            this.lblBedTempVal.AutoSize = false;
            this.lblBedTempVal.Name = "lblBedTempVal";
            this.lblBedTempVal.Size = new System.Drawing.Size(80, 47);
            // 
            // btnAbort
            // 
            this.btnAbort.BackColor = System.Drawing.Color.Red;
            this.btnAbort.Location = new System.Drawing.Point(18, 311);
            this.btnAbort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(393, 69);
            this.btnAbort.TabIndex = 36;
            this.btnAbort.Text = "ABORT";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // btnAutoBedLevel
            // 
            this.btnAutoBedLevel.Location = new System.Drawing.Point(18, 165);
            this.btnAutoBedLevel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAutoBedLevel.Name = "btnAutoBedLevel";
            this.btnAutoBedLevel.Size = new System.Drawing.Size(192, 69);
            this.btnAutoBedLevel.TabIndex = 37;
            this.btnAutoBedLevel.Text = "Auto Bed Level";
            this.btnAutoBedLevel.UseVisualStyleBackColor = true;
            this.btnAutoBedLevel.Click += new System.EventHandler(this.btnAutoBedLevel_Click);
            // 
            // lblRetract
            // 
            this.lblRetract.AutoSize = true;
            this.lblRetract.Location = new System.Drawing.Point(910, 98);
            this.lblRetract.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRetract.Name = "lblRetract";
            this.lblRetract.Size = new System.Drawing.Size(62, 20);
            this.lblRetract.TabIndex = 38;
            this.lblRetract.Text = "Retract";
            // 
            // btnRetract
            // 
            this.btnRetract.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnRetract.Location = new System.Drawing.Point(897, 123);
            this.btnRetract.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRetract.Name = "btnRetract";
            this.btnRetract.Size = new System.Drawing.Size(92, 75);
            this.btnRetract.TabIndex = 39;
            this.btnRetract.UseVisualStyleBackColor = true;
            this.btnRetract.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseDown);
            this.btnRetract.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseUp);
            // 
            // btnExtrude
            // 
            this.btnExtrude.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnExtrude.Location = new System.Drawing.Point(1018, 123);
            this.btnExtrude.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnExtrude.Name = "btnExtrude";
            this.btnExtrude.Size = new System.Drawing.Size(92, 75);
            this.btnExtrude.TabIndex = 40;
            this.btnExtrude.UseVisualStyleBackColor = true;
            this.btnExtrude.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseDown);
            this.btnExtrude.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseUp);
            // 
            // lblExtrude
            // 
            this.lblExtrude.AutoSize = true;
            this.lblExtrude.Location = new System.Drawing.Point(1032, 98);
            this.lblExtrude.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExtrude.Name = "lblExtrude";
            this.lblExtrude.Size = new System.Drawing.Size(64, 20);
            this.lblExtrude.TabIndex = 41;
            this.lblExtrude.Text = "Extrude";
            // 
            // lblExtrusionSpeed
            // 
            this.lblExtrusionSpeed.AutoSize = true;
            this.lblExtrusionSpeed.Location = new System.Drawing.Point(714, 98);
            this.lblExtrusionSpeed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExtrusionSpeed.Name = "lblExtrusionSpeed";
            this.lblExtrusionSpeed.Size = new System.Drawing.Size(130, 20);
            this.lblExtrusionSpeed.TabIndex = 42;
            this.lblExtrusionSpeed.Text = "Extrusion Speed:";
            // 
            // extruderUpDown
            // 
            this.extruderUpDown.Location = new System.Drawing.Point(717, 123);
            this.extruderUpDown.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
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
            this.extruderUpDown.Size = new System.Drawing.Size(150, 26);
            this.extruderUpDown.TabIndex = 43;
            this.extruderUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnResetLimit
            // 
            this.btnResetLimit.Location = new System.Drawing.Point(1020, 409);
            this.btnResetLimit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnResetLimit.Name = "btnResetLimit";
            this.btnResetLimit.Size = new System.Drawing.Size(100, 35);
            this.btnResetLimit.TabIndex = 44;
            this.btnResetLimit.Text = "Reset Limit";
            this.btnResetLimit.UseVisualStyleBackColor = true;
            this.btnResetLimit.Click += new System.EventHandler(this.btnResetLimit_Click);
            // 
            // BtnReset
            // 
            this.BtnReset.Location = new System.Drawing.Point(220, 237);
            this.BtnReset.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnReset.Name = "BtnReset";
            this.BtnReset.Size = new System.Drawing.Size(190, 69);
            this.BtnReset.TabIndex = 45;
            this.BtnReset.Text = "Release Abort Latch";
            this.BtnReset.UseVisualStyleBackColor = true;
            this.BtnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // btnRecover
            // 
            this.btnRecover.Location = new System.Drawing.Point(60, 31);
            this.btnRecover.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRecover.Name = "btnRecover";
            this.btnRecover.Size = new System.Drawing.Size(142, 35);
            this.btnRecover.TabIndex = 46;
            this.btnRecover.Text = "Recover HSE";
            this.btnRecover.UseVisualStyleBackColor = true;
            this.btnRecover.Click += new System.EventHandler(this.btnRecover_Click);
            // 
            // btnStartTouch
            // 
            this.btnStartTouch.Location = new System.Drawing.Point(60, 289);
            this.btnStartTouch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStartTouch.Name = "btnStartTouch";
            this.btnStartTouch.Size = new System.Drawing.Size(142, 35);
            this.btnStartTouch.TabIndex = 47;
            this.btnStartTouch.Text = "Start Touch";
            this.btnStartTouch.UseVisualStyleBackColor = true;
            this.btnStartTouch.Click += new System.EventHandler(this.btnStartTouch_Click);
            // 
            // btnResetUP
            // 
            this.btnResetUP.Location = new System.Drawing.Point(60, 160);
            this.btnResetUP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnResetUP.Name = "btnResetUP";
            this.btnResetUP.Size = new System.Drawing.Size(142, 35);
            this.btnResetUP.TabIndex = 48;
            this.btnResetUP.Text = "Reset UP";
            this.btnResetUP.UseVisualStyleBackColor = true;
            this.btnResetUP.Click += new System.EventHandler(this.btnResetUP_Click);
            // 
            // tbZJogSpeed
            // 
            this.tbZJogSpeed.Location = new System.Drawing.Point(934, 28);
            this.tbZJogSpeed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbZJogSpeed.Name = "tbZJogSpeed";
            this.tbZJogSpeed.Size = new System.Drawing.Size(79, 26);
            this.tbZJogSpeed.TabIndex = 56;
            this.tbZJogSpeed.Text = "30";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(818, 32);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 20);
            this.label4.TabIndex = 57;
            this.label4.Text = "Z JogSpeed";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(818, 89);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 20);
            this.label5.TabIndex = 59;
            this.label5.Text = "XY JogSpeed";
            // 
            // tbXYJogSpeed
            // 
            this.tbXYJogSpeed.Location = new System.Drawing.Point(934, 85);
            this.tbXYJogSpeed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbXYJogSpeed.Name = "tbXYJogSpeed";
            this.tbXYJogSpeed.Size = new System.Drawing.Size(79, 26);
            this.tbXYJogSpeed.TabIndex = 58;
            this.tbXYJogSpeed.Text = "50";
            // 
            // btnDownFirstLayer
            // 
            this.btnDownFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnDownFirstLayer.Location = new System.Drawing.Point(180, 78);
            this.btnDownFirstLayer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDownFirstLayer.Name = "btnDownFirstLayer";
            this.btnDownFirstLayer.Size = new System.Drawing.Size(33, 25);
            this.btnDownFirstLayer.TabIndex = 61;
            this.btnDownFirstLayer.UseVisualStyleBackColor = true;
            this.btnDownFirstLayer.Click += new System.EventHandler(this.btnDownFirstLayer_Click);
            // 
            // btnUpFirstLayer
            // 
            this.btnUpFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnUpFirstLayer.Location = new System.Drawing.Point(44, 78);
            this.btnUpFirstLayer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnUpFirstLayer.Name = "btnUpFirstLayer";
            this.btnUpFirstLayer.Size = new System.Drawing.Size(33, 25);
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
            this.numUDfirstLayer.Location = new System.Drawing.Point(86, 77);
            this.numUDfirstLayer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numUDfirstLayer.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numUDfirstLayer.Name = "numUDfirstLayer";
            this.numUDfirstLayer.Size = new System.Drawing.Size(86, 26);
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
            this.label6.Location = new System.Drawing.Point(30, 54);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 20);
            this.label6.TabIndex = 63;
            this.label6.Text = "Thinner";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(164, 54);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 20);
            this.label7.TabIndex = 64;
            this.label7.Text = "Thicker";
            // 
            // btnBedLevel
            // 
            this.btnBedLevel.Location = new System.Drawing.Point(2012, 169);
            this.btnBedLevel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBedLevel.Name = "btnBedLevel";
            this.btnBedLevel.Size = new System.Drawing.Size(216, 37);
            this.btnBedLevel.TabIndex = 79;
            this.btnBedLevel.Text = "Manual Bed Level";
            this.btnBedLevel.UseVisualStyleBackColor = true;
            this.btnBedLevel.Click += new System.EventHandler(this.btnBedLevel_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lbTotalAdjustment);
            this.groupBox3.Controls.Add(this.label37);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.numUDfirstLayer);
            this.groupBox3.Controls.Add(this.btnDownFirstLayer);
            this.groupBox3.Controls.Add(this.btnUpFirstLayer);
            this.groupBox3.Location = new System.Drawing.Point(1478, 28);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Size = new System.Drawing.Size(256, 180);
            this.groupBox3.TabIndex = 75;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Bed Adjustment";
            // 
            // lbTotalAdjustment
            // 
            this.lbTotalAdjustment.AutoSize = true;
            this.lbTotalAdjustment.Location = new System.Drawing.Point(165, 122);
            this.lbTotalAdjustment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTotalAdjustment.Name = "lbTotalAdjustment";
            this.lbTotalAdjustment.Size = new System.Drawing.Size(18, 20);
            this.lbTotalAdjustment.TabIndex = 84;
            this.lbTotalAdjustment.Text = "0";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(57, 122);
            this.label37.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(97, 20);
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
            this.groupBox4.Location = new System.Drawing.Point(435, 234);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox4.Size = new System.Drawing.Size(1029, 146);
            this.groupBox4.TabIndex = 76;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Jog Controls";
            // 
            // btnPark
            // 
            this.btnPark.Location = new System.Drawing.Point(696, 23);
            this.btnPark.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPark.Name = "btnPark";
            this.btnPark.Size = new System.Drawing.Size(112, 92);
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
            this.groupBox5.Location = new System.Drawing.Point(1479, 215);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox5.Size = new System.Drawing.Size(256, 337);
            this.groupBox5.TabIndex = 77;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Utilities";
            // 
            // btnCommutateAxes
            // 
            this.btnCommutateAxes.Location = new System.Drawing.Point(60, 246);
            this.btnCommutateAxes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCommutateAxes.Name = "btnCommutateAxes";
            this.btnCommutateAxes.Size = new System.Drawing.Size(142, 35);
            this.btnCommutateAxes.TabIndex = 52;
            this.btnCommutateAxes.Text = "Phase XY Axes";
            this.btnCommutateAxes.UseVisualStyleBackColor = true;
            this.btnCommutateAxes.Click += new System.EventHandler(this.btnCommutateAxes_Click);
            // 
            // btnConnectAxes
            // 
            this.btnConnectAxes.Location = new System.Drawing.Point(60, 203);
            this.btnConnectAxes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnConnectAxes.Name = "btnConnectAxes";
            this.btnConnectAxes.Size = new System.Drawing.Size(142, 35);
            this.btnConnectAxes.TabIndex = 51;
            this.btnConnectAxes.Text = "Connect Axes";
            this.btnConnectAxes.UseVisualStyleBackColor = true;
            this.btnConnectAxes.Click += new System.EventHandler(this.btnConnectAxes_Click);
            // 
            // btnCheckSystem
            // 
            this.btnCheckSystem.Location = new System.Drawing.Point(60, 74);
            this.btnCheckSystem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCheckSystem.Name = "btnCheckSystem";
            this.btnCheckSystem.Size = new System.Drawing.Size(142, 35);
            this.btnCheckSystem.TabIndex = 50;
            this.btnCheckSystem.Text = "CheckSystem";
            this.btnCheckSystem.UseVisualStyleBackColor = true;
            this.btnCheckSystem.Click += new System.EventHandler(this.btnCheckSystem_Click);
            // 
            // btnPrepareMachine
            // 
            this.btnPrepareMachine.Location = new System.Drawing.Point(60, 117);
            this.btnPrepareMachine.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPrepareMachine.Name = "btnPrepareMachine";
            this.btnPrepareMachine.Size = new System.Drawing.Size(142, 35);
            this.btnPrepareMachine.TabIndex = 49;
            this.btnPrepareMachine.Text = "PrepareMachine";
            this.btnPrepareMachine.UseVisualStyleBackColor = true;
            this.btnPrepareMachine.Click += new System.EventHandler(this.btnPrepareMachine_Click);
            // 
            // btnOpenLatestDataLog
            // 
            this.btnOpenLatestDataLog.Location = new System.Drawing.Point(62, 106);
            this.btnOpenLatestDataLog.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnOpenLatestDataLog.Name = "btnOpenLatestDataLog";
            this.btnOpenLatestDataLog.Size = new System.Drawing.Size(142, 35);
            this.btnOpenLatestDataLog.TabIndex = 53;
            this.btnOpenLatestDataLog.Text = "OpenLatestDataLog";
            this.btnOpenLatestDataLog.UseVisualStyleBackColor = true;
            this.btnOpenLatestDataLog.Click += new System.EventHandler(this.btnOpenLatestDataLog_Click);
            // 
            // btnStopDataLogging
            // 
            this.btnStopDataLogging.Location = new System.Drawing.Point(62, 68);
            this.btnStopDataLogging.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStopDataLogging.Name = "btnStopDataLogging";
            this.btnStopDataLogging.Size = new System.Drawing.Size(142, 35);
            this.btnStopDataLogging.TabIndex = 52;
            this.btnStopDataLogging.Text = "StopDataLogging";
            this.btnStopDataLogging.UseVisualStyleBackColor = true;
            this.btnStopDataLogging.Click += new System.EventHandler(this.btnStopDataLogging_Click);
            // 
            // btnStartDataLogging
            // 
            this.btnStartDataLogging.Location = new System.Drawing.Point(62, 28);
            this.btnStartDataLogging.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStartDataLogging.Name = "btnStartDataLogging";
            this.btnStartDataLogging.Size = new System.Drawing.Size(142, 35);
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
            this.groupBox6.Location = new System.Drawing.Point(1743, 28);
            this.groupBox6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox6.Size = new System.Drawing.Size(260, 180);
            this.groupBox6.TabIndex = 78;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Data Logging";
            // 
            // cbAutoStartStop
            // 
            this.cbAutoStartStop.AutoSize = true;
            this.cbAutoStartStop.Checked = true;
            this.cbAutoStartStop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbAutoStartStop.Location = new System.Drawing.Point(62, 145);
            this.cbAutoStartStop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbAutoStartStop.Name = "cbAutoStartStop";
            this.cbAutoStartStop.Size = new System.Drawing.Size(146, 24);
            this.cbAutoStartStop.TabIndex = 54;
            this.cbAutoStartStop.Text = "Auto Start/Stop";
            this.cbAutoStartStop.UseVisualStyleBackColor = true;
            // 
            // btnStopCNC
            // 
            this.btnStopCNC.Location = new System.Drawing.Point(54, 26);
            this.btnStopCNC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStopCNC.Name = "btnStopCNC";
            this.btnStopCNC.Size = new System.Drawing.Size(142, 35);
            this.btnStopCNC.TabIndex = 51;
            this.btnStopCNC.Text = "Stop";
            this.btnStopCNC.UseVisualStyleBackColor = true;
            this.btnStopCNC.Click += new System.EventHandler(this.btnStopCNC_Click);
            // 
            // btnPauseCNC
            // 
            this.btnPauseCNC.Location = new System.Drawing.Point(54, 71);
            this.btnPauseCNC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPauseCNC.Name = "btnPauseCNC";
            this.btnPauseCNC.Size = new System.Drawing.Size(142, 35);
            this.btnPauseCNC.TabIndex = 79;
            this.btnPauseCNC.Text = "Pause";
            this.btnPauseCNC.UseVisualStyleBackColor = true;
            this.btnPauseCNC.Click += new System.EventHandler(this.btnPauseCNC_Click);
            // 
            // btnResumeCNC
            // 
            this.btnResumeCNC.Location = new System.Drawing.Point(54, 115);
            this.btnResumeCNC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnResumeCNC.Name = "btnResumeCNC";
            this.btnResumeCNC.Size = new System.Drawing.Size(142, 35);
            this.btnResumeCNC.TabIndex = 80;
            this.btnResumeCNC.Text = "Resume";
            this.btnResumeCNC.UseVisualStyleBackColor = true;
            this.btnResumeCNC.Click += new System.EventHandler(this.btnResumeCNC_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(454, 97);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 20);
            this.label9.TabIndex = 81;
            this.label9.Text = "Feedrate:";
            // 
            // lbFeedrate
            // 
            this.lbFeedrate.AutoSize = true;
            this.lbFeedrate.Location = new System.Drawing.Point(542, 97);
            this.lbFeedrate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbFeedrate.Name = "lbFeedrate";
            this.lbFeedrate.Size = new System.Drawing.Size(18, 20);
            this.lbFeedrate.TabIndex = 82;
            this.lbFeedrate.Text = "0";
            // 
            // tbFeedrateOverride
            // 
            this.tbFeedrateOverride.LargeChange = 20;
            this.tbFeedrateOverride.Location = new System.Drawing.Point(448, 155);
            this.tbFeedrateOverride.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbFeedrateOverride.Maximum = 200;
            this.tbFeedrateOverride.Minimum = 10;
            this.tbFeedrateOverride.Name = "tbFeedrateOverride";
            this.tbFeedrateOverride.Size = new System.Drawing.Size(194, 69);
            this.tbFeedrateOverride.TabIndex = 83;
            this.tbFeedrateOverride.TickFrequency = 10;
            this.tbFeedrateOverride.Value = 100;
            this.tbFeedrateOverride.Scroll += new System.EventHandler(this.tbFeedrateOverride_Scroll);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(454, 126);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(72, 20);
            this.label10.TabIndex = 84;
            this.label10.Text = "Override:";
            // 
            // lbFeedrateOverride
            // 
            this.lbFeedrateOverride.AutoSize = true;
            this.lbFeedrateOverride.Location = new System.Drawing.Point(542, 125);
            this.lbFeedrateOverride.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbFeedrateOverride.Name = "lbFeedrateOverride";
            this.lbFeedrateOverride.Size = new System.Drawing.Size(18, 20);
            this.lbFeedrateOverride.TabIndex = 85;
            this.lbFeedrateOverride.Text = "0";
            // 
            // btnDoStep
            // 
            this.btnDoStep.Location = new System.Drawing.Point(10, 162);
            this.btnDoStep.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDoStep.Name = "btnDoStep";
            this.btnDoStep.Size = new System.Drawing.Size(88, 35);
            this.btnDoStep.TabIndex = 86;
            this.btnDoStep.Text = "Do Step";
            this.btnDoStep.UseVisualStyleBackColor = true;
            this.btnDoStep.Click += new System.EventHandler(this.btnDoStep_Click);
            // 
            // cbStepMode
            // 
            this.cbStepMode.AutoSize = true;
            this.cbStepMode.Location = new System.Drawing.Point(108, 166);
            this.cbStepMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbStepMode.Name = "cbStepMode";
            this.cbStepMode.Size = new System.Drawing.Size(113, 24);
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
            this.groupBox7.Location = new System.Drawing.Point(1744, 215);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox7.Size = new System.Drawing.Size(252, 337);
            this.groupBox7.TabIndex = 88;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "CNC controls";
            // 
            // buttonHelp
            // 
            this.buttonHelp.Location = new System.Drawing.Point(10, 238);
            this.buttonHelp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(242, 69);
            this.buttonHelp.TabIndex = 103;
            this.buttonHelp.Text = "Help";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.cbBVLights);
            this.groupBox8.Controls.Add(this.cbVacuumBed);
            this.groupBox8.Controls.Add(this.label14);
            this.groupBox8.Controls.Add(this.lbRelay);
            this.groupBox8.Controls.Add(this.btnCloseRelay);
            this.groupBox8.Location = new System.Drawing.Point(1136, 385);
            this.groupBox8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox8.Size = new System.Drawing.Size(330, 471);
            this.groupBox8.TabIndex = 89;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Peripherals";
            // 
            // cbBVLights
            // 
            this.cbBVLights.AutoSize = true;
            this.cbBVLights.Checked = true;
            this.cbBVLights.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbBVLights.Location = new System.Drawing.Point(22, 131);
            this.cbBVLights.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbBVLights.Name = "cbBVLights";
            this.cbBVLights.Size = new System.Drawing.Size(104, 24);
            this.cbBVLights.TabIndex = 89;
            this.cbBVLights.Text = "BV Lights";
            this.cbBVLights.UseVisualStyleBackColor = true;
            this.cbBVLights.CheckedChanged += new System.EventHandler(this.cbBVLights_CheckedChanged);
            // 
            // cbVacuumBed
            // 
            this.cbVacuumBed.AutoSize = true;
            this.cbVacuumBed.Location = new System.Drawing.Point(22, 95);
            this.cbVacuumBed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbVacuumBed.Name = "cbVacuumBed";
            this.cbVacuumBed.Size = new System.Drawing.Size(127, 24);
            this.cbVacuumBed.TabIndex = 88;
            this.cbVacuumBed.Text = "Vacuum Bed";
            this.cbVacuumBed.UseVisualStyleBackColor = true;
            this.cbVacuumBed.CheckedChanged += new System.EventHandler(this.cbVacuumBed_CheckedChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(156, 49);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(106, 20);
            this.label14.TabIndex = 79;
            this.label14.Text = "Safety Status";
            // 
            // lbRelay
            // 
            this.lbRelay.AutoSize = true;
            this.lbRelay.Location = new System.Drawing.Point(270, 49);
            this.lbRelay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbRelay.Name = "lbRelay";
            this.lbRelay.Size = new System.Drawing.Size(31, 20);
            this.lbRelay.TabIndex = 79;
            this.lbRelay.Text = "OK";
            // 
            // btnCloseRelay
            // 
            this.btnCloseRelay.Location = new System.Drawing.Point(9, 42);
            this.btnCloseRelay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCloseRelay.Name = "btnCloseRelay";
            this.btnCloseRelay.Size = new System.Drawing.Size(142, 35);
            this.btnCloseRelay.TabIndex = 51;
            this.btnCloseRelay.Text = "Close Relay";
            this.btnCloseRelay.UseVisualStyleBackColor = true;
            this.btnCloseRelay.Click += new System.EventHandler(this.btnCloseRelay_Click);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(158, 94);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(71, 20);
            this.label22.TabIndex = 69;
            this.label22.Text = "Samples";
            // 
            // tbCalSamples
            // 
            this.tbCalSamples.Location = new System.Drawing.Point(236, 89);
            this.tbCalSamples.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalSamples.Name = "tbCalSamples";
            this.tbCalSamples.Size = new System.Drawing.Size(79, 26);
            this.tbCalSamples.TabIndex = 68;
            this.tbCalSamples.Text = "3";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(345, 94);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(48, 20);
            this.label21.TabIndex = 67;
            this.label21.Text = "Min Z";
            // 
            // tbCalMinZ
            // 
            this.tbCalMinZ.Location = new System.Drawing.Point(402, 89);
            this.tbCalMinZ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalMinZ.Name = "tbCalMinZ";
            this.tbCalMinZ.Size = new System.Drawing.Size(79, 26);
            this.tbCalMinZ.TabIndex = 66;
            this.tbCalMinZ.Text = "-1";
            // 
            // btnStartGridProbe
            // 
            this.btnStartGridProbe.Location = new System.Drawing.Point(14, 129);
            this.btnStartGridProbe.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStartGridProbe.Name = "btnStartGridProbe";
            this.btnStartGridProbe.Size = new System.Drawing.Size(142, 35);
            this.btnStartGridProbe.TabIndex = 65;
            this.btnStartGridProbe.Text = "Start Grid Probe";
            this.btnStartGridProbe.UseVisualStyleBackColor = true;
            this.btnStartGridProbe.Click += new System.EventHandler(this.btnStartGridProbe_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(338, 54);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(57, 20);
            this.label17.TabIndex = 64;
            this.label17.Text = "Y Num";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(338, 14);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(57, 20);
            this.label20.TabIndex = 63;
            this.label20.Text = "X Num";
            // 
            // tbCalGridY
            // 
            this.tbCalGridY.Location = new System.Drawing.Point(402, 49);
            this.tbCalGridY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalGridY.Name = "tbCalGridY";
            this.tbCalGridY.Size = new System.Drawing.Size(79, 26);
            this.tbCalGridY.TabIndex = 62;
            this.tbCalGridY.Text = "5";
            // 
            // tbCalGridX
            // 
            this.tbCalGridX.Location = new System.Drawing.Point(402, 9);
            this.tbCalGridX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalGridX.Name = "tbCalGridX";
            this.tbCalGridX.Size = new System.Drawing.Size(79, 26);
            this.tbCalGridX.TabIndex = 61;
            this.tbCalGridX.Text = "5";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(180, 54);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(46, 20);
            this.label18.TabIndex = 60;
            this.label18.Text = "Y Inc";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(180, 14);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(46, 20);
            this.label19.TabIndex = 59;
            this.label19.Text = "X Inc";
            // 
            // tbCalIncY
            // 
            this.tbCalIncY.Location = new System.Drawing.Point(236, 49);
            this.tbCalIncY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalIncY.Name = "tbCalIncY";
            this.tbCalIncY.Size = new System.Drawing.Size(79, 26);
            this.tbCalIncY.TabIndex = 57;
            this.tbCalIncY.Text = "1.0";
            // 
            // tbCalIncX
            // 
            this.tbCalIncX.Location = new System.Drawing.Point(236, 9);
            this.tbCalIncX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalIncX.Name = "tbCalIncX";
            this.tbCalIncX.Size = new System.Drawing.Size(79, 26);
            this.tbCalIncX.TabIndex = 56;
            this.tbCalIncX.Text = "1.0";
            // 
            // labelGridStartZ
            // 
            this.labelGridStartZ.AutoSize = true;
            this.labelGridStartZ.Location = new System.Drawing.Point(10, 94);
            this.labelGridStartZ.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelGridStartZ.Name = "labelGridStartZ";
            this.labelGridStartZ.Size = new System.Drawing.Size(58, 20);
            this.labelGridStartZ.TabIndex = 55;
            this.labelGridStartZ.Text = "Start Z";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(10, 14);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(59, 20);
            this.label16.TabIndex = 53;
            this.label16.Text = "Start X";
            // 
            // tbCalStartZ
            // 
            this.tbCalStartZ.Location = new System.Drawing.Point(75, 89);
            this.tbCalStartZ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalStartZ.Name = "tbCalStartZ";
            this.tbCalStartZ.Size = new System.Drawing.Size(79, 26);
            this.tbCalStartZ.TabIndex = 51;
            this.tbCalStartZ.Text = "0";
            // 
            // tbCalStartY
            // 
            this.tbCalStartY.Location = new System.Drawing.Point(75, 49);
            this.tbCalStartY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalStartY.Name = "tbCalStartY";
            this.tbCalStartY.Size = new System.Drawing.Size(79, 26);
            this.tbCalStartY.TabIndex = 50;
            this.tbCalStartY.Text = "0";
            // 
            // tbCalStartX
            // 
            this.tbCalStartX.Location = new System.Drawing.Point(75, 9);
            this.tbCalStartX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCalStartX.Name = "tbCalStartX";
            this.tbCalStartX.Size = new System.Drawing.Size(79, 26);
            this.tbCalStartX.TabIndex = 49;
            this.tbCalStartX.Text = "100";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(1472, 562);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(531, 295);
            this.tabControl1.TabIndex = 91;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnSaveCalConfig);
            this.tabPage2.Controls.Add(this.T0CalType);
            this.tabPage2.Controls.Add(this.btnAutoCal);
            this.tabPage2.Controls.Add(this.tbAutoRefTemp0);
            this.tabPage2.Controls.Add(this.lblRefTemp0);
            this.tabPage2.Controls.Add(this.tbAutoMinZ);
            this.tabPage2.Controls.Add(this.label32);
            this.tabPage2.Controls.Add(this.label26);
            this.tabPage2.Controls.Add(this.label23);
            this.tabPage2.Controls.Add(this.tbAutoT0X);
            this.tabPage2.Controls.Add(this.tbAutoT0Y);
            this.tabPage2.Controls.Add(this.tbAutoT0Z);
            this.tabPage2.Controls.Add(this.label24);
            this.tabPage2.Controls.Add(this.label25);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage2.Size = new System.Drawing.Size(523, 262);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Auto Calibration";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSaveCalConfig
            // 
            this.btnSaveCalConfig.Location = new System.Drawing.Point(14, 205);
            this.btnSaveCalConfig.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSaveCalConfig.Name = "btnSaveCalConfig";
            this.btnSaveCalConfig.Size = new System.Drawing.Size(142, 35);
            this.btnSaveCalConfig.TabIndex = 96;
            this.btnSaveCalConfig.Text = "Save Cal Config";
            this.btnSaveCalConfig.UseVisualStyleBackColor = true;
            this.btnSaveCalConfig.Click += new System.EventHandler(this.btnSaveCalConfig_Click);
            // 
            // T0CalType
            // 
            this.T0CalType.FormattingEnabled = true;
            this.T0CalType.Items.AddRange(new object[] {
            "T0 0.4mm",
            "T0 0.8-1.2mm",
            "T0 Flat"});
            this.T0CalType.Location = new System.Drawing.Point(164, 163);
            this.T0CalType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.T0CalType.Name = "T0CalType";
            this.T0CalType.Size = new System.Drawing.Size(127, 28);
            this.T0CalType.TabIndex = 94;
            // 
            // btnAutoCal
            // 
            this.btnAutoCal.Location = new System.Drawing.Point(12, 155);
            this.btnAutoCal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAutoCal.Name = "btnAutoCal";
            this.btnAutoCal.Size = new System.Drawing.Size(142, 35);
            this.btnAutoCal.TabIndex = 51;
            this.btnAutoCal.Text = "Start AutoCal";
            this.btnAutoCal.UseVisualStyleBackColor = true;
            this.btnAutoCal.Click += new System.EventHandler(this.btnAutoCal_Click);
            // 
            // tbAutoRefTemp0
            // 
            this.tbAutoRefTemp0.Location = new System.Drawing.Point(423, 188);
            this.tbAutoRefTemp0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbAutoRefTemp0.Name = "tbAutoRefTemp0";
            this.tbAutoRefTemp0.Size = new System.Drawing.Size(79, 26);
            this.tbAutoRefTemp0.TabIndex = 78;
            this.tbAutoRefTemp0.Text = "100";
            // 
            // lblRefTemp0
            // 
            this.lblRefTemp0.AutoSize = true;
            this.lblRefTemp0.Location = new System.Drawing.Point(315, 192);
            this.lblRefTemp0.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRefTemp0.Name = "lblRefTemp0";
            this.lblRefTemp0.Size = new System.Drawing.Size(101, 20);
            this.lblRefTemp0.TabIndex = 79;
            this.lblRefTemp0.Text = "Ref Temp T0";
            // 
            // tbAutoMinZ
            // 
            this.tbAutoMinZ.Location = new System.Drawing.Point(423, 152);
            this.tbAutoMinZ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbAutoMinZ.Name = "tbAutoMinZ";
            this.tbAutoMinZ.Size = new System.Drawing.Size(79, 26);
            this.tbAutoMinZ.TabIndex = 69;
            this.tbAutoMinZ.Text = "-1";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(366, 157);
            this.label32.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(48, 20);
            this.label32.TabIndex = 72;
            this.label32.Text = "Min Z";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(68, 5);
            this.label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(27, 20);
            this.label26.TabIndex = 62;
            this.label26.Text = "T0";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(8, 34);
            this.label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(59, 20);
            this.label23.TabIndex = 59;
            this.label23.Text = "Start X";
            // 
            // tbAutoT0X
            // 
            this.tbAutoT0X.Location = new System.Drawing.Point(72, 29);
            this.tbAutoT0X.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbAutoT0X.Name = "tbAutoT0X";
            this.tbAutoT0X.Size = new System.Drawing.Size(79, 26);
            this.tbAutoT0X.TabIndex = 56;
            this.tbAutoT0X.Text = "325";
            // 
            // tbAutoT0Y
            // 
            this.tbAutoT0Y.Location = new System.Drawing.Point(72, 69);
            this.tbAutoT0Y.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbAutoT0Y.Name = "tbAutoT0Y";
            this.tbAutoT0Y.Size = new System.Drawing.Size(79, 26);
            this.tbAutoT0Y.TabIndex = 57;
            this.tbAutoT0Y.Text = "-2";
            // 
            // tbAutoT0Z
            // 
            this.tbAutoT0Z.Location = new System.Drawing.Point(72, 109);
            this.tbAutoT0Z.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbAutoT0Z.Name = "tbAutoT0Z";
            this.tbAutoT0Z.Size = new System.Drawing.Size(79, 26);
            this.tbAutoT0Z.TabIndex = 58;
            this.tbAutoT0Z.Text = "5";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(8, 74);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(59, 20);
            this.label24.TabIndex = 60;
            this.label24.Text = "Start Y";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(8, 114);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(58, 20);
            this.label25.TabIndex = 61;
            this.label25.Text = "Start Z";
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
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Size = new System.Drawing.Size(523, 262);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Manual Calibration";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(308, 169);
            this.label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(85, 20);
            this.label34.TabIndex = 72;
            this.label34.Text = "CSV Prefix";
            // 
            // tbCSVPrefix
            // 
            this.tbCSVPrefix.Location = new System.Drawing.Point(402, 165);
            this.tbCSVPrefix.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCSVPrefix.Name = "tbCSVPrefix";
            this.tbCSVPrefix.Size = new System.Drawing.Size(79, 26);
            this.tbCSVPrefix.TabIndex = 71;
            this.tbCSVPrefix.Text = "3";
            // 
            // cbSaveGridCSV
            // 
            this.cbSaveGridCSV.AutoSize = true;
            this.cbSaveGridCSV.Location = new System.Drawing.Point(312, 129);
            this.cbSaveGridCSV.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbSaveGridCSV.Name = "cbSaveGridCSV";
            this.cbSaveGridCSV.Size = new System.Drawing.Size(142, 24);
            this.cbSaveGridCSV.TabIndex = 70;
            this.cbSaveGridCSV.Text = "Save Grid CSV";
            this.cbSaveGridCSV.UseVisualStyleBackColor = true;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(10, 54);
            this.label35.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(59, 20);
            this.label35.TabIndex = 54;
            this.label35.Text = "Start Y";
            // 
            // btnBedMapping
            // 
            this.btnBedMapping.Location = new System.Drawing.Point(20, 237);
            this.btnBedMapping.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBedMapping.Name = "btnBedMapping";
            this.btnBedMapping.Size = new System.Drawing.Size(192, 69);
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
            this.bgTopoControls.Location = new System.Drawing.Point(1308, 28);
            this.bgTopoControls.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bgTopoControls.Name = "bgTopoControls";
            this.bgTopoControls.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bgTopoControls.Size = new System.Drawing.Size(160, 180);
            this.bgTopoControls.TabIndex = 94;
            this.bgTopoControls.TabStop = false;
            this.bgTopoControls.Text = "Topo Enable";
            // 
            // rbtnEnableT0_Topo
            // 
            this.rbtnEnableT0_Topo.AutoSize = true;
            this.rbtnEnableT0_Topo.Location = new System.Drawing.Point(10, 103);
            this.rbtnEnableT0_Topo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbtnEnableT0_Topo.Name = "rbtnEnableT0_Topo";
            this.rbtnEnableT0_Topo.Size = new System.Drawing.Size(106, 24);
            this.rbtnEnableT0_Topo.TabIndex = 3;
            this.rbtnEnableT0_Topo.Text = "Enable T0";
            this.rbtnEnableT0_Topo.UseVisualStyleBackColor = true;
            this.rbtnEnableT0_Topo.CheckedChanged += new System.EventHandler(this.rbtnEnableT0_Topo_CheckedChanged);
            // 
            // rbtnEnable_Topo
            // 
            this.rbtnEnable_Topo.AutoSize = true;
            this.rbtnEnable_Topo.Enabled = false;
            this.rbtnEnable_Topo.Location = new System.Drawing.Point(9, 68);
            this.rbtnEnable_Topo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbtnEnable_Topo.Name = "rbtnEnable_Topo";
            this.rbtnEnable_Topo.Size = new System.Drawing.Size(84, 24);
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
            this.rbtnDisableTopo.Location = new System.Drawing.Point(10, 35);
            this.rbtnDisableTopo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbtnDisableTopo.Name = "rbtnDisableTopo";
            this.rbtnDisableTopo.Size = new System.Drawing.Size(87, 24);
            this.rbtnDisableTopo.TabIndex = 0;
            this.rbtnDisableTopo.TabStop = true;
            this.rbtnDisableTopo.Text = "Disable";
            this.rbtnDisableTopo.UseVisualStyleBackColor = true;
            this.rbtnDisableTopo.CheckedChanged += new System.EventHandler(this.rbtnDisableTopo_CheckedChanged);
            // 
            // btnMapBedIteration
            // 
            this.btnMapBedIteration.Location = new System.Drawing.Point(2012, 43);
            this.btnMapBedIteration.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnMapBedIteration.Name = "btnMapBedIteration";
            this.btnMapBedIteration.Size = new System.Drawing.Size(213, 69);
            this.btnMapBedIteration.TabIndex = 95;
            this.btnMapBedIteration.Text = "Map Bed Iterative";
            this.btnMapBedIteration.UseVisualStyleBackColor = true;
            this.btnMapBedIteration.Click += new System.EventHandler(this.btnMapBedIteration_Click);
            // 
            // tbIterations
            // 
            this.tbIterations.Location = new System.Drawing.Point(2145, 129);
            this.tbIterations.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbIterations.Name = "tbIterations";
            this.tbIterations.Size = new System.Drawing.Size(79, 26);
            this.tbIterations.TabIndex = 61;
            this.tbIterations.Text = "30";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(2038, 134);
            this.label43.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(76, 20);
            this.label43.TabIndex = 97;
            this.label43.Text = "Iterations";
            // 
            // btnDeployTouch
            // 
            this.btnDeployTouch.Location = new System.Drawing.Point(40, 36);
            this.btnDeployTouch.Name = "btnDeployTouch";
            this.btnDeployTouch.Size = new System.Drawing.Size(136, 37);
            this.btnDeployTouch.TabIndex = 98;
            this.btnDeployTouch.Text = "Deploy Touch";
            this.btnDeployTouch.UseVisualStyleBackColor = true;
            this.btnDeployTouch.Click += new System.EventHandler(this.btnDeployTouch_Click);
            // 
            // btnStowPin
            // 
            this.btnStowPin.Location = new System.Drawing.Point(40, 79);
            this.btnStowPin.Name = "btnStowPin";
            this.btnStowPin.Size = new System.Drawing.Size(136, 37);
            this.btnStowPin.TabIndex = 99;
            this.btnStowPin.Text = "Stow Pin";
            this.btnStowPin.UseVisualStyleBackColor = true;
            this.btnStowPin.Click += new System.EventHandler(this.btnStowPin_Click);
            // 
            // btnReleaseAlarm
            // 
            this.btnReleaseAlarm.Location = new System.Drawing.Point(40, 122);
            this.btnReleaseAlarm.Name = "btnReleaseAlarm";
            this.btnReleaseAlarm.Size = new System.Drawing.Size(136, 37);
            this.btnReleaseAlarm.TabIndex = 100;
            this.btnReleaseAlarm.Text = "Release Alarm";
            this.btnReleaseAlarm.UseVisualStyleBackColor = true;
            this.btnReleaseAlarm.Click += new System.EventHandler(this.btnReleaseAlarm_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDeployTouch);
            this.groupBox1.Controls.Add(this.btnReleaseAlarm);
            this.groupBox1.Controls.Add(this.btnStowPin);
            this.groupBox1.Location = new System.Drawing.Point(2012, 223);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(217, 171);
            this.groupBox1.TabIndex = 101;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "BLTouch Controls";
            // 
            // AgitoTestFormDeD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2241, 980);
            this.Controls.Add(this.groupBox1);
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
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "AgitoTestFormDeD";
            this.Text = "Agito HAL HMI Version: 0.0.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDoubleClick);
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDfirstLayer)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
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
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.bgTopoControls.ResumeLayout(false);
            this.bgTopoControls.PerformLayout();
            this.groupBox1.ResumeLayout(false);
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
        private System.Windows.Forms.Button btnAutoCal;
        private System.Windows.Forms.TextBox tbAutoRefTemp0;
        private System.Windows.Forms.Label lblRefTemp0;
        private System.Windows.Forms.TextBox tbAutoMinZ;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox tbAutoT0X;
        private System.Windows.Forms.TextBox tbAutoT0Y;
        private System.Windows.Forms.TextBox tbAutoT0Z;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.TextBox tbCSVPrefix;
        private System.Windows.Forms.CheckBox cbSaveGridCSV;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label lbTotalAdjustment;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Button btnBedMapping;
        private System.Windows.Forms.ComboBox T0CalType;
        private System.Windows.Forms.Button btnSaveCalConfig;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lbCalVal;
        private System.Windows.Forms.CheckBox cbVacuumBed;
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
        private System.Windows.Forms.Button btnDeployTouch;
        private System.Windows.Forms.Button btnStowPin;
        private System.Windows.Forms.Button btnReleaseAlarm;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}

