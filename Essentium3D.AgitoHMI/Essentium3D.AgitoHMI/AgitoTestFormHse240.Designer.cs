namespace Essentium3D.AgitoHMI
{
    partial class AgitoTestFormHse240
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AgitoTestFormHse240));
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnJogRelative = new System.Windows.Forms.Button();
            this.btnZero = new System.Windows.Forms.Button();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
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
            this.btnAbort = new System.Windows.Forms.Button();
            this.btnResetLimit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnRecover = new System.Windows.Forms.Button();
            this.tbZJogSpeed = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbXYJogSpeed = new System.Windows.Forms.TextBox();
            this.numUDfirstLayer = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnBedLevel = new System.Windows.Forms.Button();
            this.lbTotalAdjustment = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.btnPark = new System.Windows.Forms.Button();
            this.btnCheckSystem = new System.Windows.Forms.Button();
            this.btnPrepareMachine = new System.Windows.Forms.Button();
            this.btnStartCalTouch = new System.Windows.Forms.Button();
            this.btnOpenLatestDataLog = new System.Windows.Forms.Button();
            this.btnStopDataLogging = new System.Windows.Forms.Button();
            this.btnStartDataLogging = new System.Windows.Forms.Button();
            this.cbAutoStartStop = new System.Windows.Forms.CheckBox();
            this.tcCanisters = new System.Windows.Forms.TabControl();
            this.tbCanister1 = new System.Windows.Forms.TabPage();
            this.btnUnloadCan1 = new System.Windows.Forms.Button();
            this.btnLoadCan1 = new System.Windows.Forms.Button();
            this.cbMaterial1 = new System.Windows.Forms.ComboBox();
            this.tbCanister2 = new System.Windows.Forms.TabPage();
            this.cbMaterial2 = new System.Windows.Forms.ComboBox();
            this.btnUnloadCan2 = new System.Windows.Forms.Button();
            this.btnLoadCan2 = new System.Windows.Forms.Button();
            this.tbCanister3 = new System.Windows.Forms.TabPage();
            this.btnUnloadCan3 = new System.Windows.Forms.Button();
            this.btnLoadCan3 = new System.Windows.Forms.Button();
            this.cbMaterial3 = new System.Windows.Forms.ComboBox();
            this.tbCanister4 = new System.Windows.Forms.TabPage();
            this.btnUnloadCan4 = new System.Windows.Forms.Button();
            this.btnLoadCan4 = new System.Windows.Forms.Button();
            this.cbMaterial4 = new System.Windows.Forms.ComboBox();
            this.yellowLight = new System.Windows.Forms.CheckBox();
            this.greenLight = new System.Windows.Forms.CheckBox();
            this.redLight = new System.Windows.Forms.CheckBox();
            this.dryerFan2 = new System.Windows.Forms.CheckBox();
            this.dryerFan1 = new System.Windows.Forms.CheckBox();
            this.checkBoxDoor = new System.Windows.Forms.CheckBox();
            this.udBuildVolumeTempManual = new System.Windows.Forms.NumericUpDown();
            this.btnBVTempManualSet = new System.Windows.Forms.Button();
            this.lblBVTempManual = new System.Windows.Forms.Label();
            this.lblBVTempScaler = new System.Windows.Forms.Label();
            this.btnBuildVolumeTempScaler = new System.Windows.Forms.Button();
            this.udBuildVolumeTempScaler = new System.Windows.Forms.NumericUpDown();
            this.lblWarningHeatOffsets = new System.Windows.Forms.Label();
            this.udBuildVolumeH3Offset = new System.Windows.Forms.NumericUpDown();
            this.lblBVH1Offset = new System.Windows.Forms.Label();
            this.lblBVH3Offset = new System.Windows.Forms.Label();
            this.udBuildVolumeH1Offset = new System.Windows.Forms.NumericUpDown();
            this.udBuildVolumeH2Offset = new System.Windows.Forms.NumericUpDown();
            this.lblBVH2Offset = new System.Windows.Forms.Label();
            this.udBedTempManual = new System.Windows.Forms.NumericUpDown();
            this.btnBedTempManualSet = new System.Windows.Forms.Button();
            this.lblBedTempManual = new System.Windows.Forms.Label();
            this.buildVolumeFanUpDown = new System.Windows.Forms.NumericUpDown();
            this.partFanUpDown = new System.Windows.Forms.NumericUpDown();
            this.btnSetBVFans = new System.Windows.Forms.Button();
            this.cbBVLights = new System.Windows.Forms.CheckBox();
            this.cbVacuumBed = new System.Windows.Forms.CheckBox();
            this.lblBVFans = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.btnSetPartFan = new System.Windows.Forms.Button();
            this.lbRelay = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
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
            this.tbAutoRefTemp1 = new System.Windows.Forms.TextBox();
            this.lblRefTemp1 = new System.Windows.Forms.Label();
            this.btnSaveCalConfig = new System.Windows.Forms.Button();
            this.T1CalType = new System.Windows.Forms.ComboBox();
            this.T0CalType = new System.Windows.Forms.ComboBox();
            this.tcCalSettings = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.tbACSmallIncFine = new System.Windows.Forms.TextBox();
            this.tbACSmallGridNFine = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.tbACSmallIncCoarse = new System.Windows.Forms.TextBox();
            this.tbACSmallGridNCoarse = new System.Windows.Forms.TextBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.tbACIncFine = new System.Windows.Forms.TextBox();
            this.tbACGridNFine = new System.Windows.Forms.TextBox();
            this.label40 = new System.Windows.Forms.Label();
            this.tbACIncCoarse = new System.Windows.Forms.TextBox();
            this.tbACGridNCoarse = new System.Windows.Forms.TextBox();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.label41 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.tbACFlatInc = new System.Windows.Forms.TextBox();
            this.tbACFlatN = new System.Windows.Forms.TextBox();
            this.btnAutoCal = new System.Windows.Forms.Button();
            this.tbAutoRefTemp0 = new System.Windows.Forms.TextBox();
            this.lblRefTemp0 = new System.Windows.Forms.Label();
            this.tbAutoMinZ = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.tbAutoT1X = new System.Windows.Forms.TextBox();
            this.tbAutoT1Y = new System.Windows.Forms.TextBox();
            this.tbAutoT1Z = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.tbAutoT0X = new System.Windows.Forms.TextBox();
            this.tbAutoT0Y = new System.Windows.Forms.TextBox();
            this.tbAutoT0Z = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnLockDistanceCalibration = new System.Windows.Forms.Button();
            this.btnTriggerDistanceCalibration = new System.Windows.Forms.Button();
            this.label34 = new System.Windows.Forms.Label();
            this.tbCSVPrefix = new System.Windows.Forms.TextBox();
            this.cbSaveGridCSV = new System.Windows.Forms.CheckBox();
            this.label35 = new System.Windows.Forms.Label();
            this.btnBedMapping = new System.Windows.Forms.Button();
            this.bgTopoControls = new System.Windows.Forms.GroupBox();
            this.rbtnEnableT0_Topo = new System.Windows.Forms.RadioButton();
            this.rbtnEnableT1_Topo = new System.Windows.Forms.RadioButton();
            this.rbtnEnable_Topo = new System.Windows.Forms.RadioButton();
            this.rbtnDisableTopo = new System.Windows.Forms.RadioButton();
            this.btnJogDown = new System.Windows.Forms.Button();
            this.btnJogUp = new System.Windows.Forms.Button();
            this.btnSwapLaneT1 = new System.Windows.Forms.Button();
            this.btnSwapLaneT0 = new System.Windows.Forms.Button();
            this.richTextBoxConsole = new System.Windows.Forms.RichTextBox();
            this.textBoxMapSettings = new System.Windows.Forms.TextBox();
            this.textBoxGainSettings = new System.Windows.Forms.TextBox();
            this.textBoxMuxConfig = new System.Windows.Forms.TextBox();
            this.buttonSaveSettings = new System.Windows.Forms.Button();
            this.buttonSetMapSettings = new System.Windows.Forms.Button();
            this.buttonSetGainSettings = new System.Windows.Forms.Button();
            this.buttonSetMux = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnBedHomeRoughTouch = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnDownFirstLayer = new System.Windows.Forms.Button();
            this.btnUpFirstLayer = new System.Windows.Forms.Button();
            this.panelFunctions = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel33 = new System.Windows.Forms.Panel();
            this.panel34 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.buttonBlowerAutoFanSpeedSet = new System.Windows.Forms.Button();
            this.label60 = new System.Windows.Forms.Label();
            this.numericUpDownBlowerAutoSpeed = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownVacuum = new System.Windows.Forms.NumericUpDown();
            this.label58 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnXAxisMaxLimitCalibration = new System.Windows.Forms.Button();
            this.btnYAxisMaxLimitCalibration = new System.Windows.Forms.Button();
            this.btnZAxisMaxLimitCalibration = new System.Windows.Forms.Button();
            this.textBoxLoopIterations = new System.Windows.Forms.TextBox();
            this.label56 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDoStep = new System.Windows.Forms.Button();
            this.btnPauseCNC = new System.Windows.Forms.Button();
            this.btnResumeCNC = new System.Windows.Forms.Button();
            this.btnStopCNC = new System.Windows.Forms.Button();
            this.cbStepMode = new System.Windows.Forms.CheckBox();
            this.tbIterations = new System.Windows.Forms.TextBox();
            this.label43 = new System.Windows.Forms.Label();
            this.LoopSwap = new System.Windows.Forms.Button();
            this.btnResetUP = new System.Windows.Forms.Button();
            this.btnStartTouch = new System.Windows.Forms.Button();
            this.btnMapBedIteration = new System.Windows.Forms.Button();
            this.btnConnectAxes = new System.Windows.Forms.Button();
            this.btnCommutateAxes = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panelSidePanel = new System.Windows.Forms.Panel();
            this.panel32 = new System.Windows.Forms.Panel();
            this.button8 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel9 = new System.Windows.Forms.Panel();
            this.panel27 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMain = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panelTabControlBottom = new System.Windows.Forms.Panel();
            this.panelTabControlRight = new System.Windows.Forms.Panel();
            this.panelTabControlLeft = new System.Windows.Forms.Panel();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.label64 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label62 = new System.Windows.Forms.Label();
            this.nudExtruderCurrent = new System.Windows.Forms.NumericUpDown();
            this.panel36 = new System.Windows.Forms.Panel();
            this.rbTouchMode = new System.Windows.Forms.RadioButton();
            this.rbPrintMode = new System.Windows.Forms.RadioButton();
            this.panel35 = new System.Windows.Forms.Panel();
            this.rbT0 = new System.Windows.Forms.RadioButton();
            this.rbT1 = new System.Windows.Forms.RadioButton();
            this.label11 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.btnSaveOffsets = new System.Windows.Forms.Button();
            this.lblSelectToolhead = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.ToolheadDropdown = new System.Windows.Forms.ComboBox();
            this.tbHoffsetT1 = new System.Windows.Forms.TextBox();
            this.btnRetract = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnExtrude = new System.Windows.Forms.Button();
            this.lblExtrusionSpeed = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.extruderUpDown = new System.Windows.Forms.NumericUpDown();
            this.tbZoffsetT1 = new System.Windows.Forms.TextBox();
            this.lblEnableSetHozzle = new System.Windows.Forms.Label();
            this.tbYoffsetT1 = new System.Windows.Forms.TextBox();
            this.HozzleSetTemp = new System.Windows.Forms.NumericUpDown();
            this.tbXoffsetT1 = new System.Windows.Forms.TextBox();
            this.tbFeedrateOverride = new System.Windows.Forms.TrackBar();
            this.btnStopDither = new System.Windows.Forms.Button();
            this.lbFeedrateOverride = new System.Windows.Forms.Label();
            this.btnSetHeaterTemp = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.btnStartDither = new System.Windows.Forms.Button();
            this.lbFeedrate = new System.Windows.Forms.Label();
            this.btnEnableHeater = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.btnTriggerSwap = new System.Windows.Forms.Button();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.tabPage9 = new System.Windows.Forms.TabPage();
            this.tabPage10 = new System.Windows.Forms.TabPage();
            this.panel25 = new System.Windows.Forms.Panel();
            this.tabPage11 = new System.Windows.Forms.TabPage();
            this.tabPage12 = new System.Windows.Forms.TabPage();
            this.panel26 = new System.Windows.Forms.Panel();
            this.tabPage13 = new System.Windows.Forms.TabPage();
            this.panel28 = new System.Windows.Forms.Panel();
            this.tabPage14 = new System.Windows.Forms.TabPage();
            this.panel29 = new System.Windows.Forms.Panel();
            this.tabPage15 = new System.Windows.Forms.TabPage();
            this.panel30 = new System.Windows.Forms.Panel();
            this.panelTabControlTop = new System.Windows.Forms.Panel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.panel31 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel10 = new System.Windows.Forms.Panel();
            this.button7 = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.lblBVH3Val = new System.Windows.Forms.Label();
            this.lblBVH1Val = new System.Windows.Forms.Label();
            this.lblBVH2Val = new System.Windows.Forms.Label();
            this.lbCalVal = new System.Windows.Forms.Label();
            this.lblBedTempVal = new System.Windows.Forms.Label();
            this.label54 = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.panel24 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel17 = new System.Windows.Forms.Panel();
            this.label57 = new System.Windows.Forms.Label();
            this.Touch0Val = new System.Windows.Forms.Label();
            this.panel18 = new System.Windows.Forms.Panel();
            this.label61 = new System.Windows.Forms.Label();
            this.T0Val = new System.Windows.Forms.Label();
            this.panel19 = new System.Windows.Forms.Panel();
            this.label65 = new System.Windows.Forms.Label();
            this.E0Val = new System.Windows.Forms.Label();
            this.panel20 = new System.Windows.Forms.Panel();
            this.label69 = new System.Windows.Forms.Label();
            this.lbZ0Home = new System.Windows.Forms.Label();
            this.label71 = new System.Windows.Forms.Label();
            this.Z0Val = new System.Windows.Forms.Label();
            this.panel21 = new System.Windows.Forms.Panel();
            this.label73 = new System.Windows.Forms.Label();
            this.lbY0Home = new System.Windows.Forms.Label();
            this.label75 = new System.Windows.Forms.Label();
            this.Y0Val = new System.Windows.Forms.Label();
            this.panel22 = new System.Windows.Forms.Panel();
            this.label77 = new System.Windows.Forms.Label();
            this.panel23 = new System.Windows.Forms.Panel();
            this.label78 = new System.Windows.Forms.Label();
            this.lbX0Home = new System.Windows.Forms.Label();
            this.label80 = new System.Windows.Forms.Label();
            this.X0Val = new System.Windows.Forms.Label();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.panel16 = new System.Windows.Forms.Panel();
            this.label67 = new System.Windows.Forms.Label();
            this.Touch1Val = new System.Windows.Forms.Label();
            this.panel15 = new System.Windows.Forms.Panel();
            this.label63 = new System.Windows.Forms.Label();
            this.T1Val = new System.Windows.Forms.Label();
            this.panel14 = new System.Windows.Forms.Panel();
            this.label59 = new System.Windows.Forms.Label();
            this.E1Val = new System.Windows.Forms.Label();
            this.panel13 = new System.Windows.Forms.Panel();
            this.label53 = new System.Windows.Forms.Label();
            this.lbZ1Home = new System.Windows.Forms.Label();
            this.label55 = new System.Windows.Forms.Label();
            this.Z1Val = new System.Windows.Forms.Label();
            this.panel11 = new System.Windows.Forms.Panel();
            this.label49 = new System.Windows.Forms.Label();
            this.lbY1Home = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.Y1Val = new System.Windows.Forms.Label();
            this.panel12 = new System.Windows.Forms.Panel();
            this.label44 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label45 = new System.Windows.Forms.Label();
            this.lbX1Home = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.X1Val = new System.Windows.Forms.Label();
            this.statusStripWorker = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDfirstLayer)).BeginInit();
            this.tcCanisters.SuspendLayout();
            this.tbCanister1.SuspendLayout();
            this.tbCanister2.SuspendLayout();
            this.tbCanister3.SuspendLayout();
            this.tbCanister4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeTempManual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeTempScaler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeH3Offset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeH1Offset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeH2Offset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBedTempManual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.buildVolumeFanUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.partFanUpDown)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tcCalSettings.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.bgTopoControls.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panelFunctions.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBlowerAutoSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownVacuum)).BeginInit();
            this.panel5.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panelSidePanel.SuspendLayout();
            this.panel32.SuspendLayout();
            this.panel27.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudExtruderCurrent)).BeginInit();
            this.panel36.SuspendLayout();
            this.panel35.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbFeedrateOverride)).BeginInit();
            this.tabPage7.SuspendLayout();
            this.tabPage8.SuspendLayout();
            this.tabPage9.SuspendLayout();
            this.tabPage10.SuspendLayout();
            this.panel25.SuspendLayout();
            this.tabPage11.SuspendLayout();
            this.tabPage12.SuspendLayout();
            this.tabPage13.SuspendLayout();
            this.tabPage14.SuspendLayout();
            this.tabPage15.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.panel10.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel24.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel17.SuspendLayout();
            this.panel18.SuspendLayout();
            this.panel19.SuspendLayout();
            this.panel20.SuspendLayout();
            this.panel21.SuspendLayout();
            this.panel22.SuspendLayout();
            this.panel23.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.panel16.SuspendLayout();
            this.panel15.SuspendLayout();
            this.panel14.SuspendLayout();
            this.panel13.SuspendLayout();
            this.panel11.SuspendLayout();
            this.panel12.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnConnect
            // 
            this.btnConnect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConnect.Location = new System.Drawing.Point(1801, 12);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnConnect.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(423, 107);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnHome
            // 
            this.btnHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnHome.Location = new System.Drawing.Point(460, 141);
            this.btnHome.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnHome.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(421, 107);
            this.btnHome.TabIndex = 2;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnJogRelative
            // 
            this.btnJogRelative.Enabled = false;
            this.btnJogRelative.Location = new System.Drawing.Point(1277, 19);
            this.btnJogRelative.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnJogRelative.Name = "btnJogRelative";
            this.btnJogRelative.Size = new System.Drawing.Size(341, 107);
            this.btnJogRelative.TabIndex = 3;
            this.btnJogRelative.Text = "Jog Relative";
            this.btnJogRelative.UseVisualStyleBackColor = true;
            this.btnJogRelative.Click += new System.EventHandler(this.btnJog_Click);
            // 
            // btnZero
            // 
            this.btnZero.Enabled = false;
            this.btnZero.Location = new System.Drawing.Point(880, 285);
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
            this.btnSelectFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSelectFile.Location = new System.Drawing.Point(1354, 141);
            this.btnSelectFile.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnSelectFile.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(421, 107);
            this.btnSelectFile.TabIndex = 5;
            this.btnSelectFile.Text = "Select File";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPrint.Location = new System.Drawing.Point(1801, 141);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnPrint.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(423, 107);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnJogToPoint
            // 
            this.btnJogToPoint.Location = new System.Drawing.Point(1637, 19);
            this.btnJogToPoint.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnJogToPoint.Name = "btnJogToPoint";
            this.btnJogToPoint.Size = new System.Drawing.Size(341, 107);
            this.btnJogToPoint.TabIndex = 17;
            this.btnJogToPoint.Text = "Jog to Point";
            this.btnJogToPoint.UseVisualStyleBackColor = true;
            this.btnJogToPoint.Click += new System.EventHandler(this.btnJogToPoint_Click);
            // 
            // lblJogRelative
            // 
            this.lblJogRelative.AutoSize = true;
            this.lblJogRelative.Location = new System.Drawing.Point(13, 36);
            this.lblJogRelative.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblJogRelative.Name = "lblJogRelative";
            this.lblJogRelative.Size = new System.Drawing.Size(311, 32);
            this.lblJogRelative.TabIndex = 18;
            this.lblJogRelative.Text = "Relative Jog Distances:";
            // 
            // lblJogToPoint
            // 
            this.lblJogToPoint.AutoSize = true;
            this.lblJogToPoint.Location = new System.Drawing.Point(13, 107);
            this.lblJogToPoint.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblJogToPoint.Name = "lblJogToPoint";
            this.lblJogToPoint.Size = new System.Drawing.Size(333, 32);
            this.lblJogToPoint.TabIndex = 19;
            this.lblJogToPoint.Text = "Jog to Point Coordinates:";
            // 
            // jogRelativeX
            // 
            this.jogRelativeX.Location = new System.Drawing.Point(395, 19);
            this.jogRelativeX.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogRelativeX.Name = "jogRelativeX";
            this.jogRelativeX.Size = new System.Drawing.Size(137, 38);
            this.jogRelativeX.TabIndex = 20;
            this.jogRelativeX.Text = "0";
            // 
            // jogRelativeY
            // 
            this.jogRelativeY.Location = new System.Drawing.Point(608, 19);
            this.jogRelativeY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogRelativeY.Name = "jogRelativeY";
            this.jogRelativeY.Size = new System.Drawing.Size(137, 38);
            this.jogRelativeY.TabIndex = 21;
            this.jogRelativeY.Text = "0";
            // 
            // jogRelativeZ
            // 
            this.jogRelativeZ.Location = new System.Drawing.Point(821, 19);
            this.jogRelativeZ.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogRelativeZ.Name = "jogRelativeZ";
            this.jogRelativeZ.Size = new System.Drawing.Size(137, 38);
            this.jogRelativeZ.TabIndex = 22;
            this.jogRelativeZ.Text = "0";
            // 
            // lblRelativeX
            // 
            this.lblRelativeX.AutoSize = true;
            this.lblRelativeX.Location = new System.Drawing.Point(341, 36);
            this.lblRelativeX.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRelativeX.Name = "lblRelativeX";
            this.lblRelativeX.Size = new System.Drawing.Size(33, 32);
            this.lblRelativeX.TabIndex = 23;
            this.lblRelativeX.Text = "X";
            // 
            // lblRelativeY
            // 
            this.lblRelativeY.AutoSize = true;
            this.lblRelativeY.Location = new System.Drawing.Point(555, 26);
            this.lblRelativeY.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRelativeY.Name = "lblRelativeY";
            this.lblRelativeY.Size = new System.Drawing.Size(33, 32);
            this.lblRelativeY.TabIndex = 24;
            this.lblRelativeY.Text = "Y";
            // 
            // lblRelativeZ
            // 
            this.lblRelativeZ.AutoSize = true;
            this.lblRelativeZ.Location = new System.Drawing.Point(768, 26);
            this.lblRelativeZ.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRelativeZ.Name = "lblRelativeZ";
            this.lblRelativeZ.Size = new System.Drawing.Size(31, 32);
            this.lblRelativeZ.TabIndex = 25;
            this.lblRelativeZ.Text = "Z";
            // 
            // lblPointZ
            // 
            this.lblPointZ.AutoSize = true;
            this.lblPointZ.Location = new System.Drawing.Point(768, 98);
            this.lblPointZ.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblPointZ.Name = "lblPointZ";
            this.lblPointZ.Size = new System.Drawing.Size(31, 32);
            this.lblPointZ.TabIndex = 31;
            this.lblPointZ.Text = "Z";
            // 
            // lblPointY
            // 
            this.lblPointY.AutoSize = true;
            this.lblPointY.Location = new System.Drawing.Point(555, 98);
            this.lblPointY.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblPointY.Name = "lblPointY";
            this.lblPointY.Size = new System.Drawing.Size(33, 32);
            this.lblPointY.TabIndex = 30;
            this.lblPointY.Text = "Y";
            // 
            // lblPointX
            // 
            this.lblPointX.AutoSize = true;
            this.lblPointX.Location = new System.Drawing.Point(341, 114);
            this.lblPointX.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblPointX.Name = "lblPointX";
            this.lblPointX.Size = new System.Drawing.Size(33, 32);
            this.lblPointX.TabIndex = 29;
            this.lblPointX.Text = "X";
            // 
            // jogPointZ
            // 
            this.jogPointZ.Location = new System.Drawing.Point(821, 91);
            this.jogPointZ.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogPointZ.Name = "jogPointZ";
            this.jogPointZ.Size = new System.Drawing.Size(137, 38);
            this.jogPointZ.TabIndex = 28;
            this.jogPointZ.Text = "200";
            // 
            // jogPointY
            // 
            this.jogPointY.Location = new System.Drawing.Point(608, 91);
            this.jogPointY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogPointY.Name = "jogPointY";
            this.jogPointY.Size = new System.Drawing.Size(137, 38);
            this.jogPointY.TabIndex = 27;
            this.jogPointY.Text = "250";
            // 
            // jogPointX
            // 
            this.jogPointX.Location = new System.Drawing.Point(395, 91);
            this.jogPointX.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.jogPointX.Name = "jogPointX";
            this.jogPointX.Size = new System.Drawing.Size(137, 38);
            this.jogPointX.TabIndex = 26;
            this.jogPointX.Text = "250";
            // 
            // ToolheadXLimit
            // 
            this.ToolheadXLimit.LargeChange = 75;
            this.ToolheadXLimit.Location = new System.Drawing.Point(395, 372);
            this.ToolheadXLimit.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.ToolheadXLimit.Maximum = 830;
            this.ToolheadXLimit.Minimum = 70;
            this.ToolheadXLimit.Name = "ToolheadXLimit";
            this.ToolheadXLimit.Size = new System.Drawing.Size(1584, 114);
            this.ToolheadXLimit.TabIndex = 32;
            this.ToolheadXLimit.TickFrequency = 10;
            this.ToolheadXLimit.Value = 75;
            this.ToolheadXLimit.Scroll += new System.EventHandler(this.ToolheadXLimit_Scroll);
            // 
            // lblLimitX
            // 
            this.lblLimitX.AutoSize = true;
            this.lblLimitX.Location = new System.Drawing.Point(13, 401);
            this.lblLimitX.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblLimitX.Name = "lblLimitX";
            this.lblLimitX.Size = new System.Drawing.Size(236, 32);
            this.lblLimitX.TabIndex = 33;
            this.lblLimitX.Text = "Toolhead X Limit:";
            // 
            // LimitValue
            // 
            this.LimitValue.AutoSize = true;
            this.LimitValue.Location = new System.Drawing.Point(251, 401);
            this.LimitValue.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.LimitValue.Name = "LimitValue";
            this.LimitValue.Size = new System.Drawing.Size(105, 32);
            this.LimitValue.TabIndex = 34;
            this.LimitValue.Text = "Default";
            // 
            // btnAbort
            // 
            this.btnAbort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnAbort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAbort.Location = new System.Drawing.Point(13, 12);
            this.btnAbort.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnAbort.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(421, 107);
            this.btnAbort.TabIndex = 36;
            this.btnAbort.Text = "ABORT";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // btnResetLimit
            // 
            this.btnResetLimit.Location = new System.Drawing.Point(1637, 262);
            this.btnResetLimit.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnResetLimit.Name = "btnResetLimit";
            this.btnResetLimit.Size = new System.Drawing.Size(341, 107);
            this.btnResetLimit.TabIndex = 44;
            this.btnResetLimit.Text = "Reset Limit";
            this.btnResetLimit.UseVisualStyleBackColor = true;
            this.btnResetLimit.Click += new System.EventHandler(this.btnResetLimit_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnReset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReset.Location = new System.Drawing.Point(13, 141);
            this.btnReset.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnReset.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(421, 107);
            this.btnReset.TabIndex = 45;
            this.btnReset.Text = "Release Abort Latch";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // btnRecover
            // 
            this.btnRecover.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRecover.Location = new System.Drawing.Point(1354, 12);
            this.btnRecover.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnRecover.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnRecover.Name = "btnRecover";
            this.btnRecover.Size = new System.Drawing.Size(421, 107);
            this.btnRecover.TabIndex = 46;
            this.btnRecover.Text = "Recover HSE";
            this.btnRecover.UseVisualStyleBackColor = true;
            this.btnRecover.Click += new System.EventHandler(this.btnRecover_Click);
            // 
            // tbZJogSpeed
            // 
            this.tbZJogSpeed.Location = new System.Drawing.Point(395, 162);
            this.tbZJogSpeed.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbZJogSpeed.Name = "tbZJogSpeed";
            this.tbZJogSpeed.Size = new System.Drawing.Size(137, 38);
            this.tbZJogSpeed.TabIndex = 56;
            this.tbZJogSpeed.Text = "30";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 179);
            this.label4.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 32);
            this.label4.TabIndex = 57;
            this.label4.Text = "Z JogSpeed";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 250);
            this.label5.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(188, 32);
            this.label5.TabIndex = 59;
            this.label5.Text = "XY JogSpeed";
            // 
            // tbXYJogSpeed
            // 
            this.tbXYJogSpeed.Location = new System.Drawing.Point(395, 234);
            this.tbXYJogSpeed.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbXYJogSpeed.Name = "tbXYJogSpeed";
            this.tbXYJogSpeed.Size = new System.Drawing.Size(137, 38);
            this.tbXYJogSpeed.TabIndex = 58;
            this.tbXYJogSpeed.Text = "50";
            // 
            // numUDfirstLayer
            // 
            this.numUDfirstLayer.DecimalPlaces = 2;
            this.numUDfirstLayer.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numUDfirstLayer.Location = new System.Drawing.Point(125, 86);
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
            this.label6.Location = new System.Drawing.Point(27, 50);
            this.label6.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 32);
            this.label6.TabIndex = 63;
            this.label6.Text = "Thinner";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(264, 50);
            this.label7.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 32);
            this.label7.TabIndex = 64;
            this.label7.Text = "Thicker";
            // 
            // btnBedLevel
            // 
            this.btnBedLevel.Location = new System.Drawing.Point(1277, 262);
            this.btnBedLevel.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnBedLevel.Name = "btnBedLevel";
            this.btnBedLevel.Size = new System.Drawing.Size(341, 107);
            this.btnBedLevel.TabIndex = 79;
            this.btnBedLevel.Text = "Manual Bed Level";
            this.btnBedLevel.UseVisualStyleBackColor = true;
            this.btnBedLevel.Click += new System.EventHandler(this.btnBedLevel_Click);
            // 
            // lbTotalAdjustment
            // 
            this.lbTotalAdjustment.AutoSize = true;
            this.lbTotalAdjustment.Location = new System.Drawing.Point(267, 155);
            this.lbTotalAdjustment.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbTotalAdjustment.Name = "lbTotalAdjustment";
            this.lbTotalAdjustment.Size = new System.Drawing.Size(30, 32);
            this.lbTotalAdjustment.TabIndex = 84;
            this.lbTotalAdjustment.Text = "0";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(75, 155);
            this.label37.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(173, 32);
            this.label37.TabIndex = 83;
            this.label37.Text = "Total Adjust:";
            // 
            // btnPark
            // 
            this.btnPark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPark.Location = new System.Drawing.Point(907, 141);
            this.btnPark.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnPark.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnPark.Name = "btnPark";
            this.btnPark.Size = new System.Drawing.Size(421, 107);
            this.btnPark.TabIndex = 60;
            this.btnPark.Text = "Park";
            this.btnPark.UseVisualStyleBackColor = true;
            this.btnPark.Click += new System.EventHandler(this.btnPark_Click);
            // 
            // btnCheckSystem
            // 
            this.btnCheckSystem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCheckSystem.Location = new System.Drawing.Point(907, 12);
            this.btnCheckSystem.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnCheckSystem.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnCheckSystem.Name = "btnCheckSystem";
            this.btnCheckSystem.Size = new System.Drawing.Size(421, 107);
            this.btnCheckSystem.TabIndex = 50;
            this.btnCheckSystem.Text = "CheckSystem";
            this.btnCheckSystem.UseVisualStyleBackColor = true;
            this.btnCheckSystem.Click += new System.EventHandler(this.btnCheckSystem_Click);
            // 
            // btnPrepareMachine
            // 
            this.btnPrepareMachine.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnPrepareMachine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPrepareMachine.Location = new System.Drawing.Point(460, 12);
            this.btnPrepareMachine.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.btnPrepareMachine.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnPrepareMachine.Name = "btnPrepareMachine";
            this.btnPrepareMachine.Size = new System.Drawing.Size(421, 107);
            this.btnPrepareMachine.TabIndex = 49;
            this.btnPrepareMachine.Text = "PrepareMachine";
            this.btnPrepareMachine.UseVisualStyleBackColor = false;
            this.btnPrepareMachine.Click += new System.EventHandler(this.btnPrepareMachine_Enter);
            // 
            // btnStartCalTouch
            // 
            this.btnStartCalTouch.Location = new System.Drawing.Point(24, 269);
            this.btnStartCalTouch.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStartCalTouch.Name = "btnStartCalTouch";
            this.btnStartCalTouch.Size = new System.Drawing.Size(253, 55);
            this.btnStartCalTouch.TabIndex = 51;
            this.btnStartCalTouch.Text = "Start Cal Touch";
            this.btnStartCalTouch.UseVisualStyleBackColor = true;
            this.btnStartCalTouch.Click += new System.EventHandler(this.btnStartCalTouch_Click);
            // 
            // btnOpenLatestDataLog
            // 
            this.btnOpenLatestDataLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOpenLatestDataLog.Location = new System.Drawing.Point(8, 249);
            this.btnOpenLatestDataLog.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnOpenLatestDataLog.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnOpenLatestDataLog.Name = "btnOpenLatestDataLog";
            this.btnOpenLatestDataLog.Size = new System.Drawing.Size(496, 107);
            this.btnOpenLatestDataLog.TabIndex = 53;
            this.btnOpenLatestDataLog.Text = "Open Log";
            this.btnOpenLatestDataLog.UseVisualStyleBackColor = true;
            this.btnOpenLatestDataLog.Click += new System.EventHandler(this.btnOpenLatestDataLog_Click);
            // 
            // btnStopDataLogging
            // 
            this.btnStopDataLogging.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStopDataLogging.Location = new System.Drawing.Point(8, 128);
            this.btnStopDataLogging.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStopDataLogging.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnStopDataLogging.Name = "btnStopDataLogging";
            this.btnStopDataLogging.Size = new System.Drawing.Size(496, 107);
            this.btnStopDataLogging.TabIndex = 52;
            this.btnStopDataLogging.Text = "Stop Logging";
            this.btnStopDataLogging.UseVisualStyleBackColor = true;
            this.btnStopDataLogging.Click += new System.EventHandler(this.btnStopDataLogging_Click);
            // 
            // btnStartDataLogging
            // 
            this.btnStartDataLogging.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStartDataLogging.Location = new System.Drawing.Point(8, 7);
            this.btnStartDataLogging.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStartDataLogging.MinimumSize = new System.Drawing.Size(341, 107);
            this.btnStartDataLogging.Name = "btnStartDataLogging";
            this.btnStartDataLogging.Size = new System.Drawing.Size(496, 107);
            this.btnStartDataLogging.TabIndex = 51;
            this.btnStartDataLogging.Text = "Start Logging";
            this.btnStartDataLogging.UseVisualStyleBackColor = true;
            this.btnStartDataLogging.Click += new System.EventHandler(this.btnStartDataLogging_Click);
            // 
            // cbAutoStartStop
            // 
            this.cbAutoStartStop.AutoSize = true;
            this.cbAutoStartStop.Checked = true;
            this.cbAutoStartStop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbAutoStartStop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbAutoStartStop.Location = new System.Drawing.Point(8, 356);
            this.cbAutoStartStop.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbAutoStartStop.MinimumSize = new System.Drawing.Size(0, 107);
            this.cbAutoStartStop.Name = "cbAutoStartStop";
            this.cbAutoStartStop.Padding = new System.Windows.Forms.Padding(53, 0, 0, 0);
            this.cbAutoStartStop.Size = new System.Drawing.Size(496, 107);
            this.cbAutoStartStop.TabIndex = 54;
            this.cbAutoStartStop.Text = "Auto Log";
            this.cbAutoStartStop.UseVisualStyleBackColor = true;
            // 
            // tcCanisters
            // 
            this.tcCanisters.Controls.Add(this.tbCanister1);
            this.tcCanisters.Controls.Add(this.tbCanister2);
            this.tcCanisters.Controls.Add(this.tbCanister3);
            this.tcCanisters.Controls.Add(this.tbCanister4);
            this.tcCanisters.Dock = System.Windows.Forms.DockStyle.Left;
            this.tcCanisters.Location = new System.Drawing.Point(0, 0);
            this.tcCanisters.Margin = new System.Windows.Forms.Padding(5);
            this.tcCanisters.Name = "tcCanisters";
            this.tcCanisters.SelectedIndex = 0;
            this.tcCanisters.Size = new System.Drawing.Size(1016, 494);
            this.tcCanisters.TabIndex = 88;
            this.tcCanisters.SelectedIndexChanged += new System.EventHandler(this.tcCanisterSelect);
            // 
            // tbCanister1
            // 
            this.tbCanister1.Controls.Add(this.btnUnloadCan1);
            this.tbCanister1.Controls.Add(this.btnLoadCan1);
            this.tbCanister1.Controls.Add(this.cbMaterial1);
            this.tbCanister1.Location = new System.Drawing.Point(10, 48);
            this.tbCanister1.Margin = new System.Windows.Forms.Padding(5);
            this.tbCanister1.Name = "tbCanister1";
            this.tbCanister1.Padding = new System.Windows.Forms.Padding(5);
            this.tbCanister1.Size = new System.Drawing.Size(996, 436);
            this.tbCanister1.TabIndex = 0;
            this.tbCanister1.Text = "Canister 1";
            this.tbCanister1.UseVisualStyleBackColor = true;
            // 
            // btnUnloadCan1
            // 
            this.btnUnloadCan1.Location = new System.Drawing.Point(653, 176);
            this.btnUnloadCan1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnUnloadCan1.Name = "btnUnloadCan1";
            this.btnUnloadCan1.Size = new System.Drawing.Size(341, 107);
            this.btnUnloadCan1.TabIndex = 4;
            this.btnUnloadCan1.Text = "Unload";
            this.btnUnloadCan1.UseVisualStyleBackColor = true;
            this.btnUnloadCan1.Click += new System.EventHandler(this.btnUnloadCan1_Click);
            // 
            // btnLoadCan1
            // 
            this.btnLoadCan1.Location = new System.Drawing.Point(296, 176);
            this.btnLoadCan1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnLoadCan1.Name = "btnLoadCan1";
            this.btnLoadCan1.Size = new System.Drawing.Size(341, 107);
            this.btnLoadCan1.TabIndex = 1;
            this.btnLoadCan1.Text = "Load";
            this.btnLoadCan1.UseVisualStyleBackColor = true;
            this.btnLoadCan1.Click += new System.EventHandler(this.btnLoadCan1_Click);
            // 
            // cbMaterial1
            // 
            this.cbMaterial1.FormattingEnabled = true;
            this.cbMaterial1.Location = new System.Drawing.Point(35, 179);
            this.cbMaterial1.Margin = new System.Windows.Forms.Padding(5);
            this.cbMaterial1.Name = "cbMaterial1";
            this.cbMaterial1.Size = new System.Drawing.Size(239, 39);
            this.cbMaterial1.TabIndex = 0;
            this.cbMaterial1.SelectionChangeCommitted += new System.EventHandler(this.cbMaterial1_SelectedIndexChanged);
            // 
            // tbCanister2
            // 
            this.tbCanister2.Controls.Add(this.cbMaterial2);
            this.tbCanister2.Controls.Add(this.btnUnloadCan2);
            this.tbCanister2.Controls.Add(this.btnLoadCan2);
            this.tbCanister2.Location = new System.Drawing.Point(10, 48);
            this.tbCanister2.Margin = new System.Windows.Forms.Padding(5);
            this.tbCanister2.Name = "tbCanister2";
            this.tbCanister2.Padding = new System.Windows.Forms.Padding(5);
            this.tbCanister2.Size = new System.Drawing.Size(996, 436);
            this.tbCanister2.TabIndex = 1;
            this.tbCanister2.Text = "Canister 2";
            this.tbCanister2.UseVisualStyleBackColor = true;
            // 
            // cbMaterial2
            // 
            this.cbMaterial2.FormattingEnabled = true;
            this.cbMaterial2.Location = new System.Drawing.Point(35, 181);
            this.cbMaterial2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbMaterial2.Name = "cbMaterial2";
            this.cbMaterial2.Size = new System.Drawing.Size(244, 39);
            this.cbMaterial2.TabIndex = 4;
            this.cbMaterial2.SelectionChangeCommitted += new System.EventHandler(this.cbMaterial2_SelectedIndexChanged);
            // 
            // btnUnloadCan2
            // 
            this.btnUnloadCan2.Location = new System.Drawing.Point(672, 181);
            this.btnUnloadCan2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnUnloadCan2.Name = "btnUnloadCan2";
            this.btnUnloadCan2.Size = new System.Drawing.Size(341, 107);
            this.btnUnloadCan2.TabIndex = 3;
            this.btnUnloadCan2.Text = "Unload";
            this.btnUnloadCan2.UseVisualStyleBackColor = true;
            this.btnUnloadCan2.Click += new System.EventHandler(this.btnUnloadCan2_Click);
            // 
            // btnLoadCan2
            // 
            this.btnLoadCan2.Location = new System.Drawing.Point(301, 181);
            this.btnLoadCan2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnLoadCan2.Name = "btnLoadCan2";
            this.btnLoadCan2.Size = new System.Drawing.Size(341, 107);
            this.btnLoadCan2.TabIndex = 2;
            this.btnLoadCan2.Text = "Load";
            this.btnLoadCan2.UseVisualStyleBackColor = true;
            this.btnLoadCan2.Click += new System.EventHandler(this.btnLoadCan2_Click);
            // 
            // tbCanister3
            // 
            this.tbCanister3.Controls.Add(this.btnUnloadCan3);
            this.tbCanister3.Controls.Add(this.btnLoadCan3);
            this.tbCanister3.Controls.Add(this.cbMaterial3);
            this.tbCanister3.Location = new System.Drawing.Point(10, 48);
            this.tbCanister3.Margin = new System.Windows.Forms.Padding(5);
            this.tbCanister3.Name = "tbCanister3";
            this.tbCanister3.Padding = new System.Windows.Forms.Padding(5);
            this.tbCanister3.Size = new System.Drawing.Size(996, 436);
            this.tbCanister3.TabIndex = 2;
            this.tbCanister3.Text = "Canister 3";
            this.tbCanister3.UseVisualStyleBackColor = true;
            // 
            // btnUnloadCan3
            // 
            this.btnUnloadCan3.Location = new System.Drawing.Point(659, 198);
            this.btnUnloadCan3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnUnloadCan3.Name = "btnUnloadCan3";
            this.btnUnloadCan3.Size = new System.Drawing.Size(341, 107);
            this.btnUnloadCan3.TabIndex = 5;
            this.btnUnloadCan3.Text = "Unload";
            this.btnUnloadCan3.UseVisualStyleBackColor = true;
            this.btnUnloadCan3.Click += new System.EventHandler(this.btnUnloadCan3_Click);
            // 
            // btnLoadCan3
            // 
            this.btnLoadCan3.Location = new System.Drawing.Point(291, 198);
            this.btnLoadCan3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnLoadCan3.Name = "btnLoadCan3";
            this.btnLoadCan3.Size = new System.Drawing.Size(341, 107);
            this.btnLoadCan3.TabIndex = 4;
            this.btnLoadCan3.Text = "Load";
            this.btnLoadCan3.UseVisualStyleBackColor = true;
            this.btnLoadCan3.Click += new System.EventHandler(this.btnLoadCan3_Click);
            // 
            // cbMaterial3
            // 
            this.cbMaterial3.FormattingEnabled = true;
            this.cbMaterial3.Location = new System.Drawing.Point(11, 198);
            this.cbMaterial3.Margin = new System.Windows.Forms.Padding(5);
            this.cbMaterial3.Name = "cbMaterial3";
            this.cbMaterial3.Size = new System.Drawing.Size(239, 39);
            this.cbMaterial3.TabIndex = 0;
            this.cbMaterial3.SelectionChangeCommitted += new System.EventHandler(this.cbMaterial3_SelectedIndexChanged);
            // 
            // tbCanister4
            // 
            this.tbCanister4.Controls.Add(this.btnUnloadCan4);
            this.tbCanister4.Controls.Add(this.btnLoadCan4);
            this.tbCanister4.Controls.Add(this.cbMaterial4);
            this.tbCanister4.Location = new System.Drawing.Point(10, 48);
            this.tbCanister4.Margin = new System.Windows.Forms.Padding(5);
            this.tbCanister4.Name = "tbCanister4";
            this.tbCanister4.Padding = new System.Windows.Forms.Padding(5);
            this.tbCanister4.Size = new System.Drawing.Size(996, 436);
            this.tbCanister4.TabIndex = 3;
            this.tbCanister4.Text = "Canister 4";
            this.tbCanister4.UseVisualStyleBackColor = true;
            // 
            // btnUnloadCan4
            // 
            this.btnUnloadCan4.Location = new System.Drawing.Point(637, 174);
            this.btnUnloadCan4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnUnloadCan4.Name = "btnUnloadCan4";
            this.btnUnloadCan4.Size = new System.Drawing.Size(341, 107);
            this.btnUnloadCan4.TabIndex = 7;
            this.btnUnloadCan4.Text = "Unload";
            this.btnUnloadCan4.UseVisualStyleBackColor = true;
            this.btnUnloadCan4.Click += new System.EventHandler(this.btnUnloadCan4_Click);
            // 
            // btnLoadCan4
            // 
            this.btnLoadCan4.Location = new System.Drawing.Point(280, 174);
            this.btnLoadCan4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnLoadCan4.Name = "btnLoadCan4";
            this.btnLoadCan4.Size = new System.Drawing.Size(341, 107);
            this.btnLoadCan4.TabIndex = 6;
            this.btnLoadCan4.Text = "Load";
            this.btnLoadCan4.UseVisualStyleBackColor = true;
            this.btnLoadCan4.Click += new System.EventHandler(this.btnLoadCan4_Click);
            // 
            // cbMaterial4
            // 
            this.cbMaterial4.FormattingEnabled = true;
            this.cbMaterial4.Location = new System.Drawing.Point(21, 184);
            this.cbMaterial4.Margin = new System.Windows.Forms.Padding(5);
            this.cbMaterial4.Name = "cbMaterial4";
            this.cbMaterial4.Size = new System.Drawing.Size(239, 39);
            this.cbMaterial4.TabIndex = 0;
            this.cbMaterial4.SelectionChangeCommitted += new System.EventHandler(this.cbMaterial4_SelectedIndexChanged);
            // 
            // yellowLight
            // 
            this.yellowLight.AutoSize = true;
            this.yellowLight.Location = new System.Drawing.Point(315, 560);
            this.yellowLight.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.yellowLight.Name = "yellowLight";
            this.yellowLight.Size = new System.Drawing.Size(200, 36);
            this.yellowLight.TabIndex = 126;
            this.yellowLight.Text = "YellowLight";
            this.yellowLight.UseVisualStyleBackColor = true;
            this.yellowLight.CheckedChanged += new System.EventHandler(this.yellowLight_CheckedChanged);
            // 
            // greenLight
            // 
            this.greenLight.AutoSize = true;
            this.greenLight.Location = new System.Drawing.Point(19, 565);
            this.greenLight.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.greenLight.Name = "greenLight";
            this.greenLight.Size = new System.Drawing.Size(201, 36);
            this.greenLight.TabIndex = 125;
            this.greenLight.Text = "Green Light";
            this.greenLight.UseVisualStyleBackColor = true;
            this.greenLight.CheckedChanged += new System.EventHandler(this.greenLight_CheckedChanged);
            // 
            // redLight
            // 
            this.redLight.AutoSize = true;
            this.redLight.Location = new System.Drawing.Point(315, 506);
            this.redLight.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.redLight.Name = "redLight";
            this.redLight.Size = new System.Drawing.Size(174, 36);
            this.redLight.TabIndex = 124;
            this.redLight.Text = "Red Light";
            this.redLight.UseVisualStyleBackColor = true;
            this.redLight.CheckedChanged += new System.EventHandler(this.redLight_CheckedChanged);
            // 
            // dryerFan2
            // 
            this.dryerFan2.AutoSize = true;
            this.dryerFan2.Location = new System.Drawing.Point(19, 508);
            this.dryerFan2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.dryerFan2.Name = "dryerFan2";
            this.dryerFan2.Size = new System.Drawing.Size(143, 36);
            this.dryerFan2.TabIndex = 123;
            this.dryerFan2.Text = "Dryer 2";
            this.dryerFan2.UseVisualStyleBackColor = true;
            this.dryerFan2.CheckedChanged += new System.EventHandler(this.dryerFan2_CheckedChanged);
            // 
            // dryerFan1
            // 
            this.dryerFan1.AutoSize = true;
            this.dryerFan1.Location = new System.Drawing.Point(315, 451);
            this.dryerFan1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.dryerFan1.Name = "dryerFan1";
            this.dryerFan1.Size = new System.Drawing.Size(143, 36);
            this.dryerFan1.TabIndex = 122;
            this.dryerFan1.Text = "Dryer 1";
            this.dryerFan1.UseVisualStyleBackColor = true;
            this.dryerFan1.CheckedChanged += new System.EventHandler(this.dryerFan1_CheckedChanged);
            // 
            // checkBoxDoor
            // 
            this.checkBoxDoor.AutoSize = true;
            this.checkBoxDoor.Location = new System.Drawing.Point(19, 451);
            this.checkBoxDoor.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.checkBoxDoor.Name = "checkBoxDoor";
            this.checkBoxDoor.Size = new System.Drawing.Size(162, 36);
            this.checkBoxDoor.TabIndex = 121;
            this.checkBoxDoor.Text = "Door Pin";
            this.checkBoxDoor.UseVisualStyleBackColor = true;
            this.checkBoxDoor.CheckedChanged += new System.EventHandler(this.checkBoxDoor_CheckedChanged);
            // 
            // udBuildVolumeTempManual
            // 
            this.udBuildVolumeTempManual.Location = new System.Drawing.Point(315, 248);
            this.udBuildVolumeTempManual.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.udBuildVolumeTempManual.Maximum = new decimal(new int[] {
            220,
            0,
            0,
            0});
            this.udBuildVolumeTempManual.Name = "udBuildVolumeTempManual";
            this.udBuildVolumeTempManual.Size = new System.Drawing.Size(107, 38);
            this.udBuildVolumeTempManual.TabIndex = 120;
            // 
            // btnBVTempManualSet
            // 
            this.btnBVTempManualSet.Location = new System.Drawing.Point(445, 250);
            this.btnBVTempManualSet.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnBVTempManualSet.Name = "btnBVTempManualSet";
            this.btnBVTempManualSet.Size = new System.Drawing.Size(131, 48);
            this.btnBVTempManualSet.TabIndex = 119;
            this.btnBVTempManualSet.Text = "Set";
            this.btnBVTempManualSet.UseVisualStyleBackColor = true;
            this.btnBVTempManualSet.Click += new System.EventHandler(this.btnBVTempManualSet_Click);
            // 
            // lblBVTempManual
            // 
            this.lblBVTempManual.AutoSize = true;
            this.lblBVTempManual.Location = new System.Drawing.Point(13, 255);
            this.lblBVTempManual.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVTempManual.Name = "lblBVTempManual";
            this.lblBVTempManual.Size = new System.Drawing.Size(307, 32);
            this.lblBVTempManual.TabIndex = 118;
            this.lblBVTempManual.Text = "Build Volume Temp (C)";
            // 
            // lblBVTempScaler
            // 
            this.lblBVTempScaler.AutoSize = true;
            this.lblBVTempScaler.Location = new System.Drawing.Point(640, 72);
            this.lblBVTempScaler.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVTempScaler.Name = "lblBVTempScaler";
            this.lblBVTempScaler.Size = new System.Drawing.Size(219, 32);
            this.lblBVTempScaler.TabIndex = 118;
            this.lblBVTempScaler.Text = "BV Temp Scaler";
            // 
            // btnBuildVolumeTempScaler
            // 
            this.btnBuildVolumeTempScaler.Location = new System.Drawing.Point(1053, 69);
            this.btnBuildVolumeTempScaler.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnBuildVolumeTempScaler.Name = "btnBuildVolumeTempScaler";
            this.btnBuildVolumeTempScaler.Size = new System.Drawing.Size(176, 229);
            this.btnBuildVolumeTempScaler.TabIndex = 119;
            this.btnBuildVolumeTempScaler.Text = "Set Scaler and Offsets";
            this.btnBuildVolumeTempScaler.UseVisualStyleBackColor = true;
            this.btnBuildVolumeTempScaler.Click += new System.EventHandler(this.btnBuildVolumeTempScaler_Click);
            // 
            // udBuildVolumeTempScaler
            // 
            this.udBuildVolumeTempScaler.DecimalPlaces = 2;
            this.udBuildVolumeTempScaler.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.udBuildVolumeTempScaler.Location = new System.Drawing.Point(925, 62);
            this.udBuildVolumeTempScaler.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.udBuildVolumeTempScaler.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            65536});
            this.udBuildVolumeTempScaler.Name = "udBuildVolumeTempScaler";
            this.udBuildVolumeTempScaler.Size = new System.Drawing.Size(112, 38);
            this.udBuildVolumeTempScaler.TabIndex = 120;
            this.udBuildVolumeTempScaler.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblWarningHeatOffsets
            // 
            this.lblWarningHeatOffsets.AutoSize = true;
            this.lblWarningHeatOffsets.BackColor = System.Drawing.Color.DarkOrange;
            this.lblWarningHeatOffsets.Location = new System.Drawing.Point(635, 24);
            this.lblWarningHeatOffsets.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblWarningHeatOffsets.Name = "lblWarningHeatOffsets";
            this.lblWarningHeatOffsets.Size = new System.Drawing.Size(585, 32);
            this.lblWarningHeatOffsets.TabIndex = 117;
            this.lblWarningHeatOffsets.Text = "Warning: Changes affect heating perfomance";
            // 
            // udBuildVolumeH3Offset
            // 
            this.udBuildVolumeH3Offset.Location = new System.Drawing.Point(925, 248);
            this.udBuildVolumeH3Offset.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.udBuildVolumeH3Offset.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udBuildVolumeH3Offset.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udBuildVolumeH3Offset.Name = "udBuildVolumeH3Offset";
            this.udBuildVolumeH3Offset.Size = new System.Drawing.Size(107, 38);
            this.udBuildVolumeH3Offset.TabIndex = 116;
            // 
            // lblBVH1Offset
            // 
            this.lblBVH1Offset.AutoSize = true;
            this.lblBVH1Offset.Location = new System.Drawing.Point(640, 134);
            this.lblBVH1Offset.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVH1Offset.Name = "lblBVH1Offset";
            this.lblBVH1Offset.Size = new System.Drawing.Size(250, 32);
            this.lblBVH1Offset.TabIndex = 108;
            this.lblBVH1Offset.Text = "Heater Offset 1 (C)";
            // 
            // lblBVH3Offset
            // 
            this.lblBVH3Offset.AutoSize = true;
            this.lblBVH3Offset.Location = new System.Drawing.Point(640, 258);
            this.lblBVH3Offset.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVH3Offset.Name = "lblBVH3Offset";
            this.lblBVH3Offset.Size = new System.Drawing.Size(250, 32);
            this.lblBVH3Offset.TabIndex = 114;
            this.lblBVH3Offset.Text = "Heater Offset 3 (C)";
            // 
            // udBuildVolumeH1Offset
            // 
            this.udBuildVolumeH1Offset.Location = new System.Drawing.Point(925, 124);
            this.udBuildVolumeH1Offset.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.udBuildVolumeH1Offset.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udBuildVolumeH1Offset.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udBuildVolumeH1Offset.Name = "udBuildVolumeH1Offset";
            this.udBuildVolumeH1Offset.Size = new System.Drawing.Size(107, 38);
            this.udBuildVolumeH1Offset.TabIndex = 110;
            // 
            // udBuildVolumeH2Offset
            // 
            this.udBuildVolumeH2Offset.Location = new System.Drawing.Point(925, 186);
            this.udBuildVolumeH2Offset.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.udBuildVolumeH2Offset.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udBuildVolumeH2Offset.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udBuildVolumeH2Offset.Name = "udBuildVolumeH2Offset";
            this.udBuildVolumeH2Offset.Size = new System.Drawing.Size(107, 38);
            this.udBuildVolumeH2Offset.TabIndex = 113;
            // 
            // lblBVH2Offset
            // 
            this.lblBVH2Offset.AutoSize = true;
            this.lblBVH2Offset.Location = new System.Drawing.Point(640, 196);
            this.lblBVH2Offset.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVH2Offset.Name = "lblBVH2Offset";
            this.lblBVH2Offset.Size = new System.Drawing.Size(250, 32);
            this.lblBVH2Offset.TabIndex = 111;
            this.lblBVH2Offset.Text = "Heater Offset 2 (C)";
            // 
            // udBedTempManual
            // 
            this.udBedTempManual.Location = new System.Drawing.Point(315, 186);
            this.udBedTempManual.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.udBedTempManual.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udBedTempManual.Name = "udBedTempManual";
            this.udBedTempManual.Size = new System.Drawing.Size(107, 38);
            this.udBedTempManual.TabIndex = 107;
            // 
            // btnBedTempManualSet
            // 
            this.btnBedTempManualSet.Location = new System.Drawing.Point(445, 186);
            this.btnBedTempManualSet.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnBedTempManualSet.Name = "btnBedTempManualSet";
            this.btnBedTempManualSet.Size = new System.Drawing.Size(131, 48);
            this.btnBedTempManualSet.TabIndex = 106;
            this.btnBedTempManualSet.Text = "Set";
            this.btnBedTempManualSet.UseVisualStyleBackColor = true;
            this.btnBedTempManualSet.Click += new System.EventHandler(this.btnBedTempManualSet_Click);
            // 
            // lblBedTempManual
            // 
            this.lblBedTempManual.AutoSize = true;
            this.lblBedTempManual.Location = new System.Drawing.Point(13, 191);
            this.lblBedTempManual.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBedTempManual.Name = "lblBedTempManual";
            this.lblBedTempManual.Size = new System.Drawing.Size(189, 32);
            this.lblBedTempManual.TabIndex = 105;
            this.lblBedTempManual.Text = "Bed Temp (C)";
            // 
            // buildVolumeFanUpDown
            // 
            this.buildVolumeFanUpDown.Location = new System.Drawing.Point(315, 117);
            this.buildVolumeFanUpDown.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.buildVolumeFanUpDown.Name = "buildVolumeFanUpDown";
            this.buildVolumeFanUpDown.Size = new System.Drawing.Size(107, 38);
            this.buildVolumeFanUpDown.TabIndex = 104;
            // 
            // partFanUpDown
            // 
            this.partFanUpDown.Location = new System.Drawing.Point(315, 48);
            this.partFanUpDown.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.partFanUpDown.Name = "partFanUpDown";
            this.partFanUpDown.Size = new System.Drawing.Size(107, 38);
            this.partFanUpDown.TabIndex = 103;
            // 
            // btnSetBVFans
            // 
            this.btnSetBVFans.Location = new System.Drawing.Point(445, 117);
            this.btnSetBVFans.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSetBVFans.Name = "btnSetBVFans";
            this.btnSetBVFans.Size = new System.Drawing.Size(131, 48);
            this.btnSetBVFans.TabIndex = 95;
            this.btnSetBVFans.Text = "Set";
            this.btnSetBVFans.UseVisualStyleBackColor = true;
            this.btnSetBVFans.Click += new System.EventHandler(this.btnSetBVFans_Click);
            // 
            // cbBVLights
            // 
            this.cbBVLights.AutoSize = true;
            this.cbBVLights.Checked = true;
            this.cbBVLights.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbBVLights.Location = new System.Drawing.Point(315, 396);
            this.cbBVLights.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbBVLights.Name = "cbBVLights";
            this.cbBVLights.Size = new System.Drawing.Size(174, 36);
            this.cbBVLights.TabIndex = 89;
            this.cbBVLights.Text = "BV Lights";
            this.cbBVLights.UseVisualStyleBackColor = true;
            this.cbBVLights.CheckedChanged += new System.EventHandler(this.cbBVLights_CheckedChanged);
            // 
            // cbVacuumBed
            // 
            this.cbVacuumBed.AutoSize = true;
            this.cbVacuumBed.Location = new System.Drawing.Point(19, 393);
            this.cbVacuumBed.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbVacuumBed.Name = "cbVacuumBed";
            this.cbVacuumBed.Size = new System.Drawing.Size(214, 36);
            this.cbVacuumBed.TabIndex = 88;
            this.cbVacuumBed.Text = "Vacuum Bed";
            this.cbVacuumBed.UseVisualStyleBackColor = true;
            this.cbVacuumBed.CheckedChanged += new System.EventHandler(this.cbVacuumBed_CheckedChanged);
            // 
            // lblBVFans
            // 
            this.lblBVFans.AutoSize = true;
            this.lblBVFans.Location = new System.Drawing.Point(11, 122);
            this.lblBVFans.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVFans.Name = "lblBVFans";
            this.lblBVFans.Size = new System.Drawing.Size(303, 32);
            this.lblBVFans.TabIndex = 93;
            this.lblBVFans.Text = "Build Volume Fans (%)";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(280, 613);
            this.label14.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(183, 32);
            this.label14.TabIndex = 79;
            this.label14.Text = "Safety Status";
            // 
            // btnSetPartFan
            // 
            this.btnSetPartFan.Location = new System.Drawing.Point(445, 48);
            this.btnSetPartFan.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSetPartFan.Name = "btnSetPartFan";
            this.btnSetPartFan.Size = new System.Drawing.Size(131, 48);
            this.btnSetPartFan.TabIndex = 92;
            this.btnSetPartFan.Text = "Set";
            this.btnSetPartFan.UseVisualStyleBackColor = true;
            this.btnSetPartFan.Click += new System.EventHandler(this.btnSetPartFan_Click);
            // 
            // lbRelay
            // 
            this.lbRelay.AutoSize = true;
            this.lbRelay.Location = new System.Drawing.Point(469, 613);
            this.lbRelay.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbRelay.Name = "lbRelay";
            this.lbRelay.Size = new System.Drawing.Size(55, 32);
            this.lbRelay.TabIndex = 79;
            this.lbRelay.Text = "OK";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(11, 55);
            this.label12.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(186, 32);
            this.label12.TabIndex = 91;
            this.label12.Text = "Part Fans (%)";
            // 
            // btnCloseRelay
            // 
            this.btnCloseRelay.Location = new System.Drawing.Point(11, 613);
            this.btnCloseRelay.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnCloseRelay.Name = "btnCloseRelay";
            this.btnCloseRelay.Size = new System.Drawing.Size(253, 55);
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
            this.tbCalSamples.Location = new System.Drawing.Point(419, 138);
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
            this.btnStartGridProbe.Size = new System.Drawing.Size(253, 55);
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
            this.tbCalIncY.Location = new System.Drawing.Point(419, 76);
            this.tbCalIncY.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbCalIncY.Name = "tbCalIncY";
            this.tbCalIncY.Size = new System.Drawing.Size(137, 38);
            this.tbCalIncY.TabIndex = 57;
            this.tbCalIncY.Text = "1.0";
            // 
            // tbCalIncX
            // 
            this.tbCalIncX.Location = new System.Drawing.Point(419, 14);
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
            this.tabControl1.Location = new System.Drawing.Point(13, 7);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(936, 470);
            this.tabControl1.TabIndex = 91;
            this.tabControl1.Tag = "center";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tbAutoRefTemp1);
            this.tabPage2.Controls.Add(this.lblRefTemp1);
            this.tabPage2.Controls.Add(this.btnSaveCalConfig);
            this.tabPage2.Controls.Add(this.T1CalType);
            this.tabPage2.Controls.Add(this.T0CalType);
            this.tabPage2.Controls.Add(this.tcCalSettings);
            this.tabPage2.Controls.Add(this.btnAutoCal);
            this.tabPage2.Controls.Add(this.tbAutoRefTemp0);
            this.tabPage2.Controls.Add(this.lblRefTemp0);
            this.tabPage2.Controls.Add(this.tbAutoMinZ);
            this.tabPage2.Controls.Add(this.label32);
            this.tabPage2.Controls.Add(this.label27);
            this.tabPage2.Controls.Add(this.tbAutoT1X);
            this.tabPage2.Controls.Add(this.tbAutoT1Y);
            this.tabPage2.Controls.Add(this.tbAutoT1Z);
            this.tabPage2.Controls.Add(this.label26);
            this.tabPage2.Controls.Add(this.label23);
            this.tabPage2.Controls.Add(this.tbAutoT0X);
            this.tabPage2.Controls.Add(this.tbAutoT0Y);
            this.tabPage2.Controls.Add(this.tbAutoT0Z);
            this.tabPage2.Controls.Add(this.label24);
            this.tabPage2.Controls.Add(this.label25);
            this.tabPage2.Location = new System.Drawing.Point(10, 48);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage2.Size = new System.Drawing.Size(916, 412);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Auto Calibration";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tbAutoRefTemp1
            // 
            this.tbAutoRefTemp1.Location = new System.Drawing.Point(752, 343);
            this.tbAutoRefTemp1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoRefTemp1.Name = "tbAutoRefTemp1";
            this.tbAutoRefTemp1.Size = new System.Drawing.Size(137, 38);
            this.tbAutoRefTemp1.TabIndex = 97;
            this.tbAutoRefTemp1.Text = "100";
            // 
            // lblRefTemp1
            // 
            this.lblRefTemp1.AutoSize = true;
            this.lblRefTemp1.Location = new System.Drawing.Point(560, 351);
            this.lblRefTemp1.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRefTemp1.Name = "lblRefTemp1";
            this.lblRefTemp1.Size = new System.Drawing.Size(177, 32);
            this.lblRefTemp1.TabIndex = 98;
            this.lblRefTemp1.Text = "Ref Temp T1";
            // 
            // btnSaveCalConfig
            // 
            this.btnSaveCalConfig.Location = new System.Drawing.Point(24, 317);
            this.btnSaveCalConfig.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSaveCalConfig.Name = "btnSaveCalConfig";
            this.btnSaveCalConfig.Size = new System.Drawing.Size(253, 55);
            this.btnSaveCalConfig.TabIndex = 96;
            this.btnSaveCalConfig.Text = "Save Cal Config";
            this.btnSaveCalConfig.UseVisualStyleBackColor = true;
            this.btnSaveCalConfig.Click += new System.EventHandler(this.btnSaveCalConfig_Click);
            // 
            // T1CalType
            // 
            this.T1CalType.FormattingEnabled = true;
            this.T1CalType.Items.AddRange(new object[] {
            "T0 0.4mm",
            "T0 0.8-1.2mm",
            "T0 Flat"});
            this.T1CalType.Location = new System.Drawing.Point(291, 308);
            this.T1CalType.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.T1CalType.Name = "T1CalType";
            this.T1CalType.Size = new System.Drawing.Size(223, 39);
            this.T1CalType.TabIndex = 95;
            // 
            // T0CalType
            // 
            this.T0CalType.FormattingEnabled = true;
            this.T0CalType.Items.AddRange(new object[] {
            "T0 0.4mm",
            "T0 0.8-1.2mm",
            "T0 Flat"});
            this.T0CalType.Location = new System.Drawing.Point(291, 253);
            this.T0CalType.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.T0CalType.Name = "T0CalType";
            this.T0CalType.Size = new System.Drawing.Size(223, 39);
            this.T0CalType.TabIndex = 94;
            // 
            // tcCalSettings
            // 
            this.tcCalSettings.Controls.Add(this.tabPage3);
            this.tcCalSettings.Controls.Add(this.tabPage4);
            this.tcCalSettings.Controls.Add(this.tabPage5);
            this.tcCalSettings.Location = new System.Drawing.Point(448, 7);
            this.tcCalSettings.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tcCalSettings.Name = "tcCalSettings";
            this.tcCalSettings.SelectedIndex = 0;
            this.tcCalSettings.Size = new System.Drawing.Size(459, 229);
            this.tcCalSettings.TabIndex = 93;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label30);
            this.tabPage3.Controls.Add(this.label31);
            this.tabPage3.Controls.Add(this.label38);
            this.tabPage3.Controls.Add(this.tbACSmallIncFine);
            this.tabPage3.Controls.Add(this.tbACSmallGridNFine);
            this.tabPage3.Controls.Add(this.label39);
            this.tabPage3.Controls.Add(this.tbACSmallIncCoarse);
            this.tabPage3.Controls.Add(this.tbACSmallGridNCoarse);
            this.tabPage3.Location = new System.Drawing.Point(10, 48);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage3.Size = new System.Drawing.Size(439, 171);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "0.4";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(37, 55);
            this.label30.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(51, 32);
            this.label30.TabIndex = 92;
            this.label30.Text = "Inc";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(-3, 117);
            this.label31.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(95, 32);
            this.label31.TabIndex = 93;
            this.label31.Text = "Grid N";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(264, 10);
            this.label38.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(70, 32);
            this.label38.TabIndex = 91;
            this.label38.Text = "Fine";
            // 
            // tbACSmallIncFine
            // 
            this.tbACSmallIncFine.Location = new System.Drawing.Point(272, 48);
            this.tbACSmallIncFine.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACSmallIncFine.Name = "tbACSmallIncFine";
            this.tbACSmallIncFine.Size = new System.Drawing.Size(137, 38);
            this.tbACSmallIncFine.TabIndex = 89;
            this.tbACSmallIncFine.Text = "0.1";
            // 
            // tbACSmallGridNFine
            // 
            this.tbACSmallGridNFine.Location = new System.Drawing.Point(272, 110);
            this.tbACSmallGridNFine.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACSmallGridNFine.Name = "tbACSmallGridNFine";
            this.tbACSmallGridNFine.Size = new System.Drawing.Size(137, 38);
            this.tbACSmallGridNFine.TabIndex = 90;
            this.tbACSmallGridNFine.Text = "11";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(104, 10);
            this.label39.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(105, 32);
            this.label39.TabIndex = 88;
            this.label39.Text = "Coarse";
            // 
            // tbACSmallIncCoarse
            // 
            this.tbACSmallIncCoarse.Location = new System.Drawing.Point(112, 48);
            this.tbACSmallIncCoarse.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACSmallIncCoarse.Name = "tbACSmallIncCoarse";
            this.tbACSmallIncCoarse.Size = new System.Drawing.Size(137, 38);
            this.tbACSmallIncCoarse.TabIndex = 86;
            this.tbACSmallIncCoarse.Text = "1";
            // 
            // tbACSmallGridNCoarse
            // 
            this.tbACSmallGridNCoarse.Location = new System.Drawing.Point(112, 110);
            this.tbACSmallGridNCoarse.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACSmallGridNCoarse.Name = "tbACSmallGridNCoarse";
            this.tbACSmallGridNCoarse.Size = new System.Drawing.Size(137, 38);
            this.tbACSmallGridNCoarse.TabIndex = 87;
            this.tbACSmallGridNCoarse.Text = "5";
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.label28);
            this.tabPage4.Controls.Add(this.label29);
            this.tabPage4.Controls.Add(this.label36);
            this.tabPage4.Controls.Add(this.tbACIncFine);
            this.tabPage4.Controls.Add(this.tbACGridNFine);
            this.tabPage4.Controls.Add(this.label40);
            this.tabPage4.Controls.Add(this.tbACIncCoarse);
            this.tabPage4.Controls.Add(this.tbACGridNCoarse);
            this.tabPage4.Location = new System.Drawing.Point(10, 48);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage4.Size = new System.Drawing.Size(439, 171);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "0.8+";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(37, 55);
            this.label28.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(51, 32);
            this.label28.TabIndex = 86;
            this.label28.Text = "Inc";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(-3, 117);
            this.label29.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(95, 32);
            this.label29.TabIndex = 87;
            this.label29.Text = "Grid N";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(264, 10);
            this.label36.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(70, 32);
            this.label36.TabIndex = 85;
            this.label36.Text = "Fine";
            // 
            // tbACIncFine
            // 
            this.tbACIncFine.Location = new System.Drawing.Point(272, 48);
            this.tbACIncFine.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACIncFine.Name = "tbACIncFine";
            this.tbACIncFine.Size = new System.Drawing.Size(137, 38);
            this.tbACIncFine.TabIndex = 83;
            this.tbACIncFine.Text = "0.1";
            // 
            // tbACGridNFine
            // 
            this.tbACGridNFine.Location = new System.Drawing.Point(272, 110);
            this.tbACGridNFine.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACGridNFine.Name = "tbACGridNFine";
            this.tbACGridNFine.Size = new System.Drawing.Size(137, 38);
            this.tbACGridNFine.TabIndex = 84;
            this.tbACGridNFine.Text = "11";
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(104, 10);
            this.label40.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(105, 32);
            this.label40.TabIndex = 82;
            this.label40.Text = "Coarse";
            // 
            // tbACIncCoarse
            // 
            this.tbACIncCoarse.Location = new System.Drawing.Point(112, 48);
            this.tbACIncCoarse.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACIncCoarse.Name = "tbACIncCoarse";
            this.tbACIncCoarse.Size = new System.Drawing.Size(137, 38);
            this.tbACIncCoarse.TabIndex = 78;
            this.tbACIncCoarse.Text = "1";
            // 
            // tbACGridNCoarse
            // 
            this.tbACGridNCoarse.Location = new System.Drawing.Point(112, 110);
            this.tbACGridNCoarse.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACGridNCoarse.Name = "tbACGridNCoarse";
            this.tbACGridNCoarse.Size = new System.Drawing.Size(137, 38);
            this.tbACGridNCoarse.TabIndex = 79;
            this.tbACGridNCoarse.Text = "5";
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.label41);
            this.tabPage5.Controls.Add(this.label42);
            this.tabPage5.Controls.Add(this.tbACFlatInc);
            this.tabPage5.Controls.Add(this.tbACFlatN);
            this.tabPage5.Location = new System.Drawing.Point(10, 48);
            this.tabPage5.Margin = new System.Windows.Forms.Padding(5);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(439, 171);
            this.tabPage5.TabIndex = 2;
            this.tabPage5.Text = "Flat";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Location = new System.Drawing.Point(37, 55);
            this.label41.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(51, 32);
            this.label41.TabIndex = 90;
            this.label41.Text = "Inc";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(-3, 117);
            this.label42.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(95, 32);
            this.label42.TabIndex = 91;
            this.label42.Text = "Grid N";
            // 
            // tbACFlatInc
            // 
            this.tbACFlatInc.Location = new System.Drawing.Point(112, 48);
            this.tbACFlatInc.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACFlatInc.Name = "tbACFlatInc";
            this.tbACFlatInc.Size = new System.Drawing.Size(137, 38);
            this.tbACFlatInc.TabIndex = 88;
            this.tbACFlatInc.Text = "1";
            // 
            // tbACFlatN
            // 
            this.tbACFlatN.Location = new System.Drawing.Point(112, 110);
            this.tbACFlatN.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbACFlatN.Name = "tbACFlatN";
            this.tbACFlatN.Size = new System.Drawing.Size(137, 38);
            this.tbACFlatN.TabIndex = 89;
            this.tbACFlatN.Text = "5";
            // 
            // btnAutoCal
            // 
            this.btnAutoCal.Location = new System.Drawing.Point(21, 241);
            this.btnAutoCal.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnAutoCal.Name = "btnAutoCal";
            this.btnAutoCal.Size = new System.Drawing.Size(253, 55);
            this.btnAutoCal.TabIndex = 51;
            this.btnAutoCal.Text = "Start AutoCal";
            this.btnAutoCal.UseVisualStyleBackColor = true;
            this.btnAutoCal.Click += new System.EventHandler(this.btnAutoCal_Click);
            // 
            // tbAutoRefTemp0
            // 
            this.tbAutoRefTemp0.Location = new System.Drawing.Point(752, 291);
            this.tbAutoRefTemp0.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoRefTemp0.Name = "tbAutoRefTemp0";
            this.tbAutoRefTemp0.Size = new System.Drawing.Size(137, 38);
            this.tbAutoRefTemp0.TabIndex = 78;
            this.tbAutoRefTemp0.Text = "100";
            // 
            // lblRefTemp0
            // 
            this.lblRefTemp0.AutoSize = true;
            this.lblRefTemp0.Location = new System.Drawing.Point(560, 298);
            this.lblRefTemp0.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblRefTemp0.Name = "lblRefTemp0";
            this.lblRefTemp0.Size = new System.Drawing.Size(177, 32);
            this.lblRefTemp0.TabIndex = 79;
            this.lblRefTemp0.Text = "Ref Temp T0";
            // 
            // tbAutoMinZ
            // 
            this.tbAutoMinZ.Location = new System.Drawing.Point(752, 236);
            this.tbAutoMinZ.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoMinZ.Name = "tbAutoMinZ";
            this.tbAutoMinZ.Size = new System.Drawing.Size(137, 38);
            this.tbAutoMinZ.TabIndex = 69;
            this.tbAutoMinZ.Text = "-1";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(651, 243);
            this.label32.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(84, 32);
            this.label32.TabIndex = 72;
            this.label32.Text = "Min Z";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(280, 7);
            this.label27.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(47, 32);
            this.label27.TabIndex = 66;
            this.label27.Text = "T1";
            // 
            // tbAutoT1X
            // 
            this.tbAutoT1X.Location = new System.Drawing.Point(288, 45);
            this.tbAutoT1X.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoT1X.Name = "tbAutoT1X";
            this.tbAutoT1X.Size = new System.Drawing.Size(137, 38);
            this.tbAutoT1X.TabIndex = 63;
            this.tbAutoT1X.Text = "315";
            // 
            // tbAutoT1Y
            // 
            this.tbAutoT1Y.Location = new System.Drawing.Point(288, 107);
            this.tbAutoT1Y.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoT1Y.Name = "tbAutoT1Y";
            this.tbAutoT1Y.Size = new System.Drawing.Size(137, 38);
            this.tbAutoT1Y.TabIndex = 64;
            this.tbAutoT1Y.Text = "-1";
            // 
            // tbAutoT1Z
            // 
            this.tbAutoT1Z.Location = new System.Drawing.Point(288, 169);
            this.tbAutoT1Z.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoT1Z.Name = "tbAutoT1Z";
            this.tbAutoT1Z.Size = new System.Drawing.Size(137, 38);
            this.tbAutoT1Z.TabIndex = 65;
            this.tbAutoT1Z.Text = "5";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(120, 7);
            this.label26.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(47, 32);
            this.label26.TabIndex = 62;
            this.label26.Text = "T0";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(13, 52);
            this.label23.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(100, 32);
            this.label23.TabIndex = 59;
            this.label23.Text = "Start X";
            // 
            // tbAutoT0X
            // 
            this.tbAutoT0X.Location = new System.Drawing.Point(128, 45);
            this.tbAutoT0X.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoT0X.Name = "tbAutoT0X";
            this.tbAutoT0X.Size = new System.Drawing.Size(137, 38);
            this.tbAutoT0X.TabIndex = 56;
            this.tbAutoT0X.Text = "325";
            // 
            // tbAutoT0Y
            // 
            this.tbAutoT0Y.Location = new System.Drawing.Point(128, 107);
            this.tbAutoT0Y.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoT0Y.Name = "tbAutoT0Y";
            this.tbAutoT0Y.Size = new System.Drawing.Size(137, 38);
            this.tbAutoT0Y.TabIndex = 57;
            this.tbAutoT0Y.Text = "-2";
            // 
            // tbAutoT0Z
            // 
            this.tbAutoT0Z.Location = new System.Drawing.Point(128, 169);
            this.tbAutoT0Z.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbAutoT0Z.Name = "tbAutoT0Z";
            this.tbAutoT0Z.Size = new System.Drawing.Size(137, 38);
            this.tbAutoT0Z.TabIndex = 58;
            this.tbAutoT0Z.Text = "5";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(13, 114);
            this.label24.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(100, 32);
            this.label24.TabIndex = 60;
            this.label24.Text = "Start Y";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(13, 176);
            this.label25.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(98, 32);
            this.label25.TabIndex = 61;
            this.label25.Text = "Start Z";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnLockDistanceCalibration);
            this.tabPage1.Controls.Add(this.btnTriggerDistanceCalibration);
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
            this.tabPage1.Controls.Add(this.btnStartCalTouch);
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
            this.tabPage1.Size = new System.Drawing.Size(916, 412);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Manual Calibration";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnLockDistanceCalibration
            // 
            this.btnLockDistanceCalibration.Location = new System.Drawing.Point(291, 334);
            this.btnLockDistanceCalibration.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnLockDistanceCalibration.Name = "btnLockDistanceCalibration";
            this.btnLockDistanceCalibration.Size = new System.Drawing.Size(253, 55);
            this.btnLockDistanceCalibration.TabIndex = 73;
            this.btnLockDistanceCalibration.Text = "Lock Dist Cal";
            this.btnLockDistanceCalibration.UseVisualStyleBackColor = true;
            this.btnLockDistanceCalibration.Click += new System.EventHandler(this.btnLockDistanceCalibration_Click);
            // 
            // btnTriggerDistanceCalibration
            // 
            this.btnTriggerDistanceCalibration.Location = new System.Drawing.Point(27, 334);
            this.btnTriggerDistanceCalibration.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnTriggerDistanceCalibration.Name = "btnTriggerDistanceCalibration";
            this.btnTriggerDistanceCalibration.Size = new System.Drawing.Size(253, 55);
            this.btnTriggerDistanceCalibration.TabIndex = 51;
            this.btnTriggerDistanceCalibration.Text = "Trigger Dist Cal";
            this.btnTriggerDistanceCalibration.UseVisualStyleBackColor = true;
            this.btnTriggerDistanceCalibration.Click += new System.EventHandler(this.btnTriggerDistanceCalibration_Click);
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(547, 262);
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
            this.btnBedMapping.Location = new System.Drawing.Point(1277, 143);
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
            this.bgTopoControls.BackColor = System.Drawing.Color.White;
            this.bgTopoControls.Controls.Add(this.rbtnEnableT0_Topo);
            this.bgTopoControls.Controls.Add(this.rbtnEnableT1_Topo);
            this.bgTopoControls.Controls.Add(this.rbtnEnable_Topo);
            this.bgTopoControls.Controls.Add(this.rbtnDisableTopo);
            this.bgTopoControls.Location = new System.Drawing.Point(1008, 19);
            this.bgTopoControls.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.bgTopoControls.Name = "bgTopoControls";
            this.bgTopoControls.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.bgTopoControls.Size = new System.Drawing.Size(229, 346);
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
            // rbtnEnableT1_Topo
            // 
            this.rbtnEnableT1_Topo.AutoSize = true;
            this.rbtnEnableT1_Topo.Location = new System.Drawing.Point(16, 215);
            this.rbtnEnableT1_Topo.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.rbtnEnableT1_Topo.Name = "rbtnEnableT1_Topo";
            this.rbtnEnableT1_Topo.Size = new System.Drawing.Size(181, 36);
            this.rbtnEnableT1_Topo.TabIndex = 2;
            this.rbtnEnableT1_Topo.Text = "Enable T1";
            this.rbtnEnableT1_Topo.UseVisualStyleBackColor = true;
            this.rbtnEnableT1_Topo.CheckedChanged += new System.EventHandler(this.rbtnEnableT1_Topo_CheckedChanged);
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
            // btnJogDown
            // 
            this.btnJogDown.Location = new System.Drawing.Point(1029, 136);
            this.btnJogDown.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnJogDown.Name = "btnJogDown";
            this.btnJogDown.Size = new System.Drawing.Size(341, 107);
            this.btnJogDown.TabIndex = 90;
            this.btnJogDown.Text = "Jog Down";
            this.btnJogDown.UseVisualStyleBackColor = true;
            this.btnJogDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnJogDownClick);
            this.btnJogDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnJogDownRelease);
            // 
            // btnJogUp
            // 
            this.btnJogUp.Location = new System.Drawing.Point(1029, 14);
            this.btnJogUp.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnJogUp.Name = "btnJogUp";
            this.btnJogUp.Size = new System.Drawing.Size(341, 107);
            this.btnJogUp.TabIndex = 89;
            this.btnJogUp.Text = "Jog Up";
            this.btnJogUp.UseVisualStyleBackColor = true;
            this.btnJogUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnJogUpClick);
            this.btnJogUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnJogUpRelease);
            // 
            // btnSwapLaneT1
            // 
            this.btnSwapLaneT1.Location = new System.Drawing.Point(1029, 379);
            this.btnSwapLaneT1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSwapLaneT1.Name = "btnSwapLaneT1";
            this.btnSwapLaneT1.Size = new System.Drawing.Size(341, 107);
            this.btnSwapLaneT1.TabIndex = 5;
            this.btnSwapLaneT1.Text = "Swap Lanes T1";
            this.btnSwapLaneT1.UseVisualStyleBackColor = true;
            this.btnSwapLaneT1.Click += new System.EventHandler(this.btnSwapLaneT1_Click);
            // 
            // btnSwapLaneT0
            // 
            this.btnSwapLaneT0.Location = new System.Drawing.Point(1029, 258);
            this.btnSwapLaneT0.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSwapLaneT0.Name = "btnSwapLaneT0";
            this.btnSwapLaneT0.Size = new System.Drawing.Size(341, 107);
            this.btnSwapLaneT0.TabIndex = 4;
            this.btnSwapLaneT0.Text = "Swap Lanes T0";
            this.btnSwapLaneT0.UseVisualStyleBackColor = true;
            this.btnSwapLaneT0.Click += new System.EventHandler(this.btnSwapLaneT0_Click);
            // 
            // richTextBoxConsole
            // 
            this.richTextBoxConsole.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBoxConsole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxConsole.Location = new System.Drawing.Point(59, 52);
            this.richTextBoxConsole.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.richTextBoxConsole.Name = "richTextBoxConsole";
            this.richTextBoxConsole.Size = new System.Drawing.Size(1892, 166);
            this.richTextBoxConsole.TabIndex = 103;
            this.richTextBoxConsole.Text = "";
            this.richTextBoxConsole.MouseClick += new System.Windows.Forms.MouseEventHandler(this.richTextBoxConsole_MouseClick);
            // 
            // textBoxMapSettings
            // 
            this.textBoxMapSettings.BackColor = System.Drawing.SystemColors.Control;
            this.textBoxMapSettings.Enabled = false;
            this.textBoxMapSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMapSettings.Location = new System.Drawing.Point(1016, 527);
            this.textBoxMapSettings.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.textBoxMapSettings.Name = "textBoxMapSettings";
            this.textBoxMapSettings.Size = new System.Drawing.Size(444, 41);
            this.textBoxMapSettings.TabIndex = 6;
            // 
            // textBoxGainSettings
            // 
            this.textBoxGainSettings.BackColor = System.Drawing.SystemColors.Control;
            this.textBoxGainSettings.Enabled = false;
            this.textBoxGainSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxGainSettings.Location = new System.Drawing.Point(1016, 458);
            this.textBoxGainSettings.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.textBoxGainSettings.Name = "textBoxGainSettings";
            this.textBoxGainSettings.Size = new System.Drawing.Size(444, 41);
            this.textBoxGainSettings.TabIndex = 5;
            // 
            // textBoxMuxConfig
            // 
            this.textBoxMuxConfig.BackColor = System.Drawing.SystemColors.Control;
            this.textBoxMuxConfig.Enabled = false;
            this.textBoxMuxConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMuxConfig.Location = new System.Drawing.Point(1016, 393);
            this.textBoxMuxConfig.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.textBoxMuxConfig.Name = "textBoxMuxConfig";
            this.textBoxMuxConfig.Size = new System.Drawing.Size(444, 41);
            this.textBoxMuxConfig.TabIndex = 4;
            // 
            // buttonSaveSettings
            // 
            this.buttonSaveSettings.Location = new System.Drawing.Point(640, 596);
            this.buttonSaveSettings.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.buttonSaveSettings.Name = "buttonSaveSettings";
            this.buttonSaveSettings.Size = new System.Drawing.Size(827, 64);
            this.buttonSaveSettings.TabIndex = 3;
            this.buttonSaveSettings.Text = "Save All";
            this.buttonSaveSettings.UseVisualStyleBackColor = true;
            this.buttonSaveSettings.Click += new System.EventHandler(this.buttonSaveSettings_Click);
            // 
            // buttonSetMapSettings
            // 
            this.buttonSetMapSettings.Location = new System.Drawing.Point(640, 527);
            this.buttonSetMapSettings.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.buttonSetMapSettings.Name = "buttonSetMapSettings";
            this.buttonSetMapSettings.Size = new System.Drawing.Size(360, 55);
            this.buttonSetMapSettings.TabIndex = 2;
            this.buttonSetMapSettings.Text = "Select Map Settings";
            this.buttonSetMapSettings.UseVisualStyleBackColor = true;
            this.buttonSetMapSettings.Click += new System.EventHandler(this.buttonSetMapSettings_Click);
            // 
            // buttonSetGainSettings
            // 
            this.buttonSetGainSettings.Location = new System.Drawing.Point(640, 458);
            this.buttonSetGainSettings.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.buttonSetGainSettings.Name = "buttonSetGainSettings";
            this.buttonSetGainSettings.Size = new System.Drawing.Size(360, 55);
            this.buttonSetGainSettings.TabIndex = 1;
            this.buttonSetGainSettings.Text = "Select Gain Settings";
            this.buttonSetGainSettings.UseVisualStyleBackColor = true;
            this.buttonSetGainSettings.Click += new System.EventHandler(this.buttonSetGainSettings_Click);
            // 
            // buttonSetMux
            // 
            this.buttonSetMux.Location = new System.Drawing.Point(640, 389);
            this.buttonSetMux.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.buttonSetMux.Name = "buttonSetMux";
            this.buttonSetMux.Size = new System.Drawing.Size(360, 55);
            this.buttonSetMux.TabIndex = 0;
            this.buttonSetMux.Text = "Select Mux Settings";
            this.buttonSetMux.UseVisualStyleBackColor = true;
            this.buttonSetMux.Click += new System.EventHandler(this.buttonSetMuxSettings_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnBedHomeRoughTouch);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.bgTopoControls);
            this.panel2.Controls.Add(this.lblJogRelative);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.tbXYJogSpeed);
            this.panel2.Controls.Add(this.btnBedMapping);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.btnJogRelative);
            this.panel2.Controls.Add(this.btnJogToPoint);
            this.panel2.Controls.Add(this.btnBedLevel);
            this.panel2.Controls.Add(this.lblJogToPoint);
            this.panel2.Controls.Add(this.tbZJogSpeed);
            this.panel2.Controls.Add(this.groupBox3);
            this.panel2.Controls.Add(this.jogRelativeX);
            this.panel2.Controls.Add(this.lblPointZ);
            this.panel2.Controls.Add(this.jogRelativeY);
            this.panel2.Controls.Add(this.lblPointY);
            this.panel2.Controls.Add(this.jogRelativeZ);
            this.panel2.Controls.Add(this.lblPointX);
            this.panel2.Controls.Add(this.lblRelativeX);
            this.panel2.Controls.Add(this.jogPointZ);
            this.panel2.Controls.Add(this.lblRelativeY);
            this.panel2.Controls.Add(this.jogPointY);
            this.panel2.Controls.Add(this.lblRelativeZ);
            this.panel2.Controls.Add(this.jogPointX);
            this.panel2.Controls.Add(this.ToolheadXLimit);
            this.panel2.Controls.Add(this.btnResetLimit);
            this.panel2.Controls.Add(this.lblLimitX);
            this.panel2.Controls.Add(this.LimitValue);
            this.panel2.Location = new System.Drawing.Point(299, 103);
            this.panel2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(2018, 503);
            this.panel2.TabIndex = 0;
            this.panel2.Tag = "center";
            // 
            // btnBedHomeRoughTouch
            // 
            this.btnBedHomeRoughTouch.Location = new System.Drawing.Point(1637, 138);
            this.btnBedHomeRoughTouch.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnBedHomeRoughTouch.Name = "btnBedHomeRoughTouch";
            this.btnBedHomeRoughTouch.Size = new System.Drawing.Size(341, 107);
            this.btnBedHomeRoughTouch.TabIndex = 37;
            this.btnBedHomeRoughTouch.Text = "Find Z Zero";
            this.btnBedHomeRoughTouch.UseVisualStyleBackColor = true;
            this.btnBedHomeRoughTouch.Click += new System.EventHandler(this.btnBedHomeRoughTouch_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 401);
            this.label8.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 32);
            this.label8.TabIndex = 98;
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
            this.groupBox3.Location = new System.Drawing.Point(568, 165);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox3.Size = new System.Drawing.Size(397, 200);
            this.groupBox3.TabIndex = 75;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Bed Adjustment";
            // 
            // btnDownFirstLayer
            // 
            this.btnDownFirstLayer.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnDownFirstLayer.Location = new System.Drawing.Point(293, 88);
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
            this.btnUpFirstLayer.Location = new System.Drawing.Point(51, 88);
            this.btnUpFirstLayer.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnUpFirstLayer.Name = "btnUpFirstLayer";
            this.btnUpFirstLayer.Size = new System.Drawing.Size(59, 38);
            this.btnUpFirstLayer.TabIndex = 60;
            this.btnUpFirstLayer.UseVisualStyleBackColor = true;
            this.btnUpFirstLayer.Click += new System.EventHandler(this.btnUpFirstLayer_Click);
            // 
            // panelFunctions
            // 
            this.panelFunctions.BackColor = System.Drawing.Color.White;
            this.panelFunctions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFunctions.Controls.Add(this.tableLayoutPanel1);
            this.panelFunctions.Controls.Add(this.panel33);
            this.panelFunctions.Controls.Add(this.panel34);
            this.panelFunctions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFunctions.Location = new System.Drawing.Point(400, 1175);
            this.panelFunctions.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panelFunctions.MinimumSize = new System.Drawing.Size(2, 260);
            this.panelFunctions.Name = "panelFunctions";
            this.panelFunctions.Size = new System.Drawing.Size(2357, 260);
            this.panelFunctions.TabIndex = 108;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Controls.Add(this.btnAbort, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnHome, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnPark, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnPrint, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnPrepareMachine, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnSelectFile, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnRecover, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnConnect, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCheckSystem, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnReset, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(59, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(2237, 258);
            this.tableLayoutPanel1.TabIndex = 114;
            // 
            // panel33
            // 
            this.panel33.BackColor = System.Drawing.Color.LightGray;
            this.panel33.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel33.Location = new System.Drawing.Point(0, 0);
            this.panel33.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel33.Name = "panel33";
            this.panel33.Size = new System.Drawing.Size(59, 258);
            this.panel33.TabIndex = 116;
            // 
            // panel34
            // 
            this.panel34.BackColor = System.Drawing.Color.LightGray;
            this.panel34.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel34.Location = new System.Drawing.Point(2296, 0);
            this.panel34.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel34.Name = "panel34";
            this.panel34.Size = new System.Drawing.Size(59, 258);
            this.panel34.TabIndex = 118;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.buttonBlowerAutoFanSpeedSet);
            this.panel4.Controls.Add(this.label60);
            this.panel4.Controls.Add(this.numericUpDownBlowerAutoSpeed);
            this.panel4.Controls.Add(this.numericUpDownVacuum);
            this.panel4.Controls.Add(this.label58);
            this.panel4.Controls.Add(this.textBoxMapSettings);
            this.panel4.Controls.Add(this.label14);
            this.panel4.Controls.Add(this.textBoxGainSettings);
            this.panel4.Controls.Add(this.lblBVTempScaler);
            this.panel4.Controls.Add(this.textBoxMuxConfig);
            this.panel4.Controls.Add(this.lbRelay);
            this.panel4.Controls.Add(this.buttonSaveSettings);
            this.panel4.Controls.Add(this.btnBuildVolumeTempScaler);
            this.panel4.Controls.Add(this.buttonSetMapSettings);
            this.panel4.Controls.Add(this.btnCloseRelay);
            this.panel4.Controls.Add(this.buttonSetGainSettings);
            this.panel4.Controls.Add(this.yellowLight);
            this.panel4.Controls.Add(this.buttonSetMux);
            this.panel4.Controls.Add(this.udBuildVolumeTempScaler);
            this.panel4.Controls.Add(this.udBuildVolumeTempManual);
            this.panel4.Controls.Add(this.lblWarningHeatOffsets);
            this.panel4.Controls.Add(this.cbVacuumBed);
            this.panel4.Controls.Add(this.btnBVTempManualSet);
            this.panel4.Controls.Add(this.udBuildVolumeH3Offset);
            this.panel4.Controls.Add(this.lblBVTempManual);
            this.panel4.Controls.Add(this.greenLight);
            this.panel4.Controls.Add(this.lblBVH1Offset);
            this.panel4.Controls.Add(this.udBedTempManual);
            this.panel4.Controls.Add(this.cbBVLights);
            this.panel4.Controls.Add(this.lblBVH3Offset);
            this.panel4.Controls.Add(this.btnBedTempManualSet);
            this.panel4.Controls.Add(this.redLight);
            this.panel4.Controls.Add(this.udBuildVolumeH1Offset);
            this.panel4.Controls.Add(this.lblBedTempManual);
            this.panel4.Controls.Add(this.udBuildVolumeH2Offset);
            this.panel4.Controls.Add(this.checkBoxDoor);
            this.panel4.Controls.Add(this.buildVolumeFanUpDown);
            this.panel4.Controls.Add(this.lblBVH2Offset);
            this.panel4.Controls.Add(this.partFanUpDown);
            this.panel4.Controls.Add(this.dryerFan2);
            this.panel4.Controls.Add(this.btnSetBVFans);
            this.panel4.Controls.Add(this.label12);
            this.panel4.Controls.Add(this.lblBVFans);
            this.panel4.Controls.Add(this.dryerFan1);
            this.panel4.Controls.Add(this.btnSetPartFan);
            this.panel4.Location = new System.Drawing.Point(405, 57);
            this.panel4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1498, 689);
            this.panel4.TabIndex = 109;
            this.panel4.Tag = "center";
            // 
            // buttonBlowerAutoFanSpeedSet
            // 
            this.buttonBlowerAutoFanSpeedSet.Location = new System.Drawing.Point(1048, 312);
            this.buttonBlowerAutoFanSpeedSet.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.buttonBlowerAutoFanSpeedSet.Name = "buttonBlowerAutoFanSpeedSet";
            this.buttonBlowerAutoFanSpeedSet.Size = new System.Drawing.Size(179, 48);
            this.buttonBlowerAutoFanSpeedSet.TabIndex = 131;
            this.buttonBlowerAutoFanSpeedSet.Text = "Set";
            this.buttonBlowerAutoFanSpeedSet.UseVisualStyleBackColor = true;
            this.buttonBlowerAutoFanSpeedSet.Click += new System.EventHandler(this.buttonBlowerAutoFanSpeedSet_Click);
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Location = new System.Drawing.Point(640, 322);
            this.label60.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(238, 32);
            this.label60.TabIndex = 130;
            this.label60.Text = "BV Auto Fans (%)";
            // 
            // numericUpDownBlowerAutoSpeed
            // 
            this.numericUpDownBlowerAutoSpeed.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownBlowerAutoSpeed.Location = new System.Drawing.Point(925, 312);
            this.numericUpDownBlowerAutoSpeed.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.numericUpDownBlowerAutoSpeed.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.numericUpDownBlowerAutoSpeed.Name = "numericUpDownBlowerAutoSpeed";
            this.numericUpDownBlowerAutoSpeed.Size = new System.Drawing.Size(107, 38);
            this.numericUpDownBlowerAutoSpeed.TabIndex = 129;
            this.numericUpDownBlowerAutoSpeed.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            // 
            // numericUpDownVacuum
            // 
            this.numericUpDownVacuum.DecimalPlaces = 2;
            this.numericUpDownVacuum.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownVacuum.Location = new System.Drawing.Point(315, 310);
            this.numericUpDownVacuum.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.numericUpDownVacuum.Minimum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numericUpDownVacuum.Name = "numericUpDownVacuum";
            this.numericUpDownVacuum.Size = new System.Drawing.Size(261, 38);
            this.numericUpDownVacuum.TabIndex = 128;
            this.numericUpDownVacuum.Value = new decimal(new int[] {
            96,
            0,
            0,
            0});
            this.numericUpDownVacuum.ValueChanged += new System.EventHandler(this.numericUpDownVacuum_ValueChanged);
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Location = new System.Drawing.Point(11, 317);
            this.label58.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(311, 32);
            this.label58.TabIndex = 127;
            this.label58.Text = "Vacuum Duty Cycle (%)";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.btnXAxisMaxLimitCalibration);
            this.panel5.Controls.Add(this.btnYAxisMaxLimitCalibration);
            this.panel5.Controls.Add(this.btnZAxisMaxLimitCalibration);
            this.panel5.Controls.Add(this.textBoxLoopIterations);
            this.panel5.Controls.Add(this.label56);
            this.panel5.Controls.Add(this.groupBox1);
            this.panel5.Controls.Add(this.cbStepMode);
            this.panel5.Controls.Add(this.tbIterations);
            this.panel5.Controls.Add(this.label43);
            this.panel5.Controls.Add(this.btnZero);
            this.panel5.Controls.Add(this.LoopSwap);
            this.panel5.Controls.Add(this.btnResetUP);
            this.panel5.Controls.Add(this.btnStartTouch);
            this.panel5.Controls.Add(this.btnMapBedIteration);
            this.panel5.Controls.Add(this.btnConnectAxes);
            this.panel5.Controls.Add(this.btnCommutateAxes);
            this.panel5.Controls.Add(this.buttonHelp);
            this.panel5.Location = new System.Drawing.Point(150, 19);
            this.panel5.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1980, 560);
            this.panel5.TabIndex = 110;
            this.panel5.Tag = "center";
            // 
            // btnXAxisMaxLimitCalibration
            // 
            this.btnXAxisMaxLimitCalibration.Location = new System.Drawing.Point(1600, 35);
            this.btnXAxisMaxLimitCalibration.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnXAxisMaxLimitCalibration.Name = "btnXAxisMaxLimitCalibration";
            this.btnXAxisMaxLimitCalibration.Size = new System.Drawing.Size(341, 107);
            this.btnXAxisMaxLimitCalibration.TabIndex = 107;
            this.btnXAxisMaxLimitCalibration.Text = "Find X Max Limit";
            this.btnXAxisMaxLimitCalibration.UseVisualStyleBackColor = true;
            this.btnXAxisMaxLimitCalibration.Click += new System.EventHandler(this.btnXAxisMaxLimitCalibration_Click_1);
            // 
            // btnYAxisMaxLimitCalibration
            // 
            this.btnYAxisMaxLimitCalibration.Location = new System.Drawing.Point(1600, 160);
            this.btnYAxisMaxLimitCalibration.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnYAxisMaxLimitCalibration.Name = "btnYAxisMaxLimitCalibration";
            this.btnYAxisMaxLimitCalibration.Size = new System.Drawing.Size(341, 107);
            this.btnYAxisMaxLimitCalibration.TabIndex = 108;
            this.btnYAxisMaxLimitCalibration.Text = "Find Y Max Limit";
            this.btnYAxisMaxLimitCalibration.UseVisualStyleBackColor = true;
            this.btnYAxisMaxLimitCalibration.Click += new System.EventHandler(this.btnYAxisMaxLimitCalibration_Click_1);
            // 
            // btnZAxisMaxLimitCalibration
            // 
            this.btnZAxisMaxLimitCalibration.Location = new System.Drawing.Point(1600, 285);
            this.btnZAxisMaxLimitCalibration.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnZAxisMaxLimitCalibration.Name = "btnZAxisMaxLimitCalibration";
            this.btnZAxisMaxLimitCalibration.Size = new System.Drawing.Size(341, 107);
            this.btnZAxisMaxLimitCalibration.TabIndex = 109;
            this.btnZAxisMaxLimitCalibration.Text = "Find Z Max Limit";
            this.btnZAxisMaxLimitCalibration.UseVisualStyleBackColor = true;
            this.btnZAxisMaxLimitCalibration.Click += new System.EventHandler(this.btnZAxisMaxLimitCalibration_Click_1);
            // 
            // textBoxLoopIterations
            // 
            this.textBoxLoopIterations.Location = new System.Drawing.Point(288, 103);
            this.textBoxLoopIterations.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.textBoxLoopIterations.Name = "textBoxLoopIterations";
            this.textBoxLoopIterations.Size = new System.Drawing.Size(137, 38);
            this.textBoxLoopIterations.TabIndex = 105;
            this.textBoxLoopIterations.Text = "10";
            // 
            // label56
            // 
            this.label56.AutoSize = true;
            this.label56.Location = new System.Drawing.Point(8, 110);
            this.label56.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(202, 32);
            this.label56.TabIndex = 106;
            this.label56.Text = "Loop Iterations";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDoStep);
            this.groupBox1.Controls.Add(this.btnPauseCNC);
            this.groupBox1.Controls.Add(this.btnResumeCNC);
            this.groupBox1.Controls.Add(this.btnStopCNC);
            this.groupBox1.Enabled = false;
            this.groupBox1.Location = new System.Drawing.Point(480, 20);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox1.Size = new System.Drawing.Size(376, 515);
            this.groupBox1.TabIndex = 104;
            this.groupBox1.TabStop = false;
            // 
            // btnDoStep
            // 
            this.btnDoStep.Location = new System.Drawing.Point(20, 15);
            this.btnDoStep.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnDoStep.Name = "btnDoStep";
            this.btnDoStep.Size = new System.Drawing.Size(341, 107);
            this.btnDoStep.TabIndex = 86;
            this.btnDoStep.Text = "Do Step";
            this.btnDoStep.UseVisualStyleBackColor = true;
            this.btnDoStep.Click += new System.EventHandler(this.btnDoStep_Click);
            // 
            // btnPauseCNC
            // 
            this.btnPauseCNC.Location = new System.Drawing.Point(20, 140);
            this.btnPauseCNC.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnPauseCNC.Name = "btnPauseCNC";
            this.btnPauseCNC.Size = new System.Drawing.Size(341, 107);
            this.btnPauseCNC.TabIndex = 79;
            this.btnPauseCNC.Text = "Pause";
            this.btnPauseCNC.UseVisualStyleBackColor = true;
            this.btnPauseCNC.Click += new System.EventHandler(this.btnPauseCNC_Click);
            // 
            // btnResumeCNC
            // 
            this.btnResumeCNC.Location = new System.Drawing.Point(20, 265);
            this.btnResumeCNC.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnResumeCNC.Name = "btnResumeCNC";
            this.btnResumeCNC.Size = new System.Drawing.Size(341, 107);
            this.btnResumeCNC.TabIndex = 80;
            this.btnResumeCNC.Text = "Resume";
            this.btnResumeCNC.UseVisualStyleBackColor = true;
            this.btnResumeCNC.Click += new System.EventHandler(this.btnResumeCNC_Click);
            // 
            // btnStopCNC
            // 
            this.btnStopCNC.Location = new System.Drawing.Point(20, 390);
            this.btnStopCNC.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStopCNC.Name = "btnStopCNC";
            this.btnStopCNC.Size = new System.Drawing.Size(341, 107);
            this.btnStopCNC.TabIndex = 51;
            this.btnStopCNC.Text = "Stop";
            this.btnStopCNC.UseVisualStyleBackColor = true;
            this.btnStopCNC.Click += new System.EventHandler(this.btnStopCNC_Click);
            // 
            // cbStepMode
            // 
            this.cbStepMode.AutoSize = true;
            this.cbStepMode.Location = new System.Drawing.Point(16, 191);
            this.cbStepMode.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cbStepMode.Name = "cbStepMode";
            this.cbStepMode.Size = new System.Drawing.Size(189, 36);
            this.cbStepMode.TabIndex = 87;
            this.cbStepMode.Text = "Step Mode";
            this.cbStepMode.UseVisualStyleBackColor = true;
            this.cbStepMode.CheckedChanged += new System.EventHandler(this.cbStepMode_CheckedChanged);
            // 
            // tbIterations
            // 
            this.tbIterations.Location = new System.Drawing.Point(288, 24);
            this.tbIterations.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbIterations.Name = "tbIterations";
            this.tbIterations.Size = new System.Drawing.Size(137, 38);
            this.tbIterations.TabIndex = 61;
            this.tbIterations.Text = "30";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(8, 24);
            this.label43.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(259, 32);
            this.label43.TabIndex = 97;
            this.label43.Text = "Map Bed Iterations:";
            // 
            // LoopSwap
            // 
            this.LoopSwap.Location = new System.Drawing.Point(880, 410);
            this.LoopSwap.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.LoopSwap.Name = "LoopSwap";
            this.LoopSwap.Size = new System.Drawing.Size(341, 107);
            this.LoopSwap.TabIndex = 102;
            this.LoopSwap.Text = "Loop Swap";
            this.LoopSwap.UseVisualStyleBackColor = true;
            this.LoopSwap.Click += new System.EventHandler(this.LoopSwap_Click);
            // 
            // btnResetUP
            // 
            this.btnResetUP.Location = new System.Drawing.Point(880, 160);
            this.btnResetUP.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnResetUP.Name = "btnResetUP";
            this.btnResetUP.Size = new System.Drawing.Size(341, 107);
            this.btnResetUP.TabIndex = 48;
            this.btnResetUP.Text = "Reset UP";
            this.btnResetUP.UseVisualStyleBackColor = true;
            this.btnResetUP.Click += new System.EventHandler(this.btnResetUP_Click);
            // 
            // btnStartTouch
            // 
            this.btnStartTouch.Location = new System.Drawing.Point(1240, 35);
            this.btnStartTouch.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStartTouch.Name = "btnStartTouch";
            this.btnStartTouch.Size = new System.Drawing.Size(341, 107);
            this.btnStartTouch.TabIndex = 47;
            this.btnStartTouch.Text = "Start Touch";
            this.btnStartTouch.UseVisualStyleBackColor = true;
            this.btnStartTouch.Click += new System.EventHandler(this.btnStartTouch_Click);
            // 
            // btnMapBedIteration
            // 
            this.btnMapBedIteration.Location = new System.Drawing.Point(880, 35);
            this.btnMapBedIteration.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnMapBedIteration.Name = "btnMapBedIteration";
            this.btnMapBedIteration.Size = new System.Drawing.Size(341, 107);
            this.btnMapBedIteration.TabIndex = 95;
            this.btnMapBedIteration.Text = "Map Bed Iterative";
            this.btnMapBedIteration.UseVisualStyleBackColor = true;
            this.btnMapBedIteration.Click += new System.EventHandler(this.btnMapBedIteration_Click);
            // 
            // btnConnectAxes
            // 
            this.btnConnectAxes.Location = new System.Drawing.Point(1240, 285);
            this.btnConnectAxes.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnConnectAxes.Name = "btnConnectAxes";
            this.btnConnectAxes.Size = new System.Drawing.Size(341, 107);
            this.btnConnectAxes.TabIndex = 51;
            this.btnConnectAxes.Text = "Connect Axes";
            this.btnConnectAxes.UseVisualStyleBackColor = true;
            this.btnConnectAxes.Click += new System.EventHandler(this.btnConnectAxes_Click);
            // 
            // btnCommutateAxes
            // 
            this.btnCommutateAxes.Location = new System.Drawing.Point(1240, 160);
            this.btnCommutateAxes.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnCommutateAxes.Name = "btnCommutateAxes";
            this.btnCommutateAxes.Size = new System.Drawing.Size(341, 107);
            this.btnCommutateAxes.TabIndex = 52;
            this.btnCommutateAxes.Text = "Phase XY Axes";
            this.btnCommutateAxes.UseVisualStyleBackColor = true;
            this.btnCommutateAxes.Click += new System.EventHandler(this.btnCommutateAxes_Click);
            // 
            // buttonHelp
            // 
            this.buttonHelp.Location = new System.Drawing.Point(1240, 410);
            this.buttonHelp.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(341, 107);
            this.buttonHelp.TabIndex = 103;
            this.buttonHelp.Text = "Help";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.White;
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel7.Controls.Add(this.tabControl1);
            this.panel7.Location = new System.Drawing.Point(635, 141);
            this.panel7.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(957, 491);
            this.panel7.TabIndex = 112;
            this.panel7.Tag = "center";
            // 
            // panelSidePanel
            // 
            this.panelSidePanel.BackColor = System.Drawing.Color.White;
            this.panelSidePanel.Controls.Add(this.panel32);
            this.panelSidePanel.Controls.Add(this.panel27);
            this.panelSidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidePanel.Location = new System.Drawing.Point(0, 0);
            this.panelSidePanel.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panelSidePanel.Name = "panelSidePanel";
            this.panelSidePanel.Size = new System.Drawing.Size(400, 1435);
            this.panelSidePanel.TabIndex = 115;
            // 
            // panel32
            // 
            this.panel32.Controls.Add(this.button8);
            this.panel32.Controls.Add(this.button6);
            this.panel32.Controls.Add(this.button4);
            this.panel32.Controls.Add(this.button5);
            this.panel32.Controls.Add(this.button3);
            this.panel32.Controls.Add(this.button2);
            this.panel32.Controls.Add(this.button1);
            this.panel32.Controls.Add(this.panel9);
            this.panel32.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel32.Location = new System.Drawing.Point(0, 277);
            this.panel32.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel32.Name = "panel32";
            this.panel32.Size = new System.Drawing.Size(400, 1467);
            this.panel32.TabIndex = 136;
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.White;
            this.button8.Dock = System.Windows.Forms.DockStyle.Top;
            this.button8.FlatAppearance.BorderSize = 0;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button8.Location = new System.Drawing.Point(0, 716);
            this.button8.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.button8.MaximumSize = new System.Drawing.Size(0, 107);
            this.button8.MinimumSize = new System.Drawing.Size(0, 107);
            this.button8.Name = "button8";
            this.button8.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
            this.button8.Size = new System.Drawing.Size(400, 107);
            this.button8.TabIndex = 138;
            this.button8.Tag = "6";
            this.button8.Text = "Console";
            this.button8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button8.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.White;
            this.button6.Dock = System.Windows.Forms.DockStyle.Top;
            this.button6.FlatAppearance.BorderSize = 0;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.Location = new System.Drawing.Point(0, 609);
            this.button6.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.button6.MaximumSize = new System.Drawing.Size(0, 107);
            this.button6.MinimumSize = new System.Drawing.Size(0, 107);
            this.button6.Name = "button6";
            this.button6.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
            this.button6.Size = new System.Drawing.Size(400, 107);
            this.button6.TabIndex = 5;
            this.button6.Tag = "5";
            this.button6.Text = "Utilities";
            this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button6.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.White;
            this.button4.Dock = System.Windows.Forms.DockStyle.Top;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(0, 502);
            this.button4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.button4.MaximumSize = new System.Drawing.Size(0, 107);
            this.button4.MinimumSize = new System.Drawing.Size(0, 107);
            this.button4.Name = "button4";
            this.button4.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
            this.button4.Size = new System.Drawing.Size(400, 107);
            this.button4.TabIndex = 4;
            this.button4.Tag = "3";
            this.button4.Text = "Calibration";
            this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.White;
            this.button5.Dock = System.Windows.Forms.DockStyle.Top;
            this.button5.FlatAppearance.BorderSize = 0;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(0, 395);
            this.button5.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.button5.MaximumSize = new System.Drawing.Size(0, 107);
            this.button5.MinimumSize = new System.Drawing.Size(0, 107);
            this.button5.Name = "button5";
            this.button5.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
            this.button5.Size = new System.Drawing.Size(400, 107);
            this.button5.TabIndex = 3;
            this.button5.Tag = "4";
            this.button5.Text = "Canisters";
            this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button5.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.Dock = System.Windows.Forms.DockStyle.Top;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(0, 288);
            this.button3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.button3.MaximumSize = new System.Drawing.Size(0, 107);
            this.button3.MinimumSize = new System.Drawing.Size(0, 107);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
            this.button3.Size = new System.Drawing.Size(400, 107);
            this.button3.TabIndex = 2;
            this.button3.Tag = "2";
            this.button3.Text = "Peripherals";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Dock = System.Windows.Forms.DockStyle.Top;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(0, 181);
            this.button2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.button2.MaximumSize = new System.Drawing.Size(0, 107);
            this.button2.MinimumSize = new System.Drawing.Size(0, 107);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(400, 107);
            this.button2.TabIndex = 1;
            this.button2.Tag = "1";
            this.button2.Text = "Jogging";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Dock = System.Windows.Forms.DockStyle.Top;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(0, 74);
            this.button1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.button1.MaximumSize = new System.Drawing.Size(0, 107);
            this.button1.MinimumSize = new System.Drawing.Size(0, 107);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(400, 107);
            this.button1.TabIndex = 0;
            this.button1.Tag = "0";
            this.button1.Text = "Toolhead";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // panel9
            // 
            this.panel9.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel9.Location = new System.Drawing.Point(0, 0);
            this.panel9.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(400, 74);
            this.panel9.TabIndex = 137;
            // 
            // panel27
            // 
            this.panel27.Controls.Add(this.pictureBox1);
            this.panel27.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel27.Location = new System.Drawing.Point(0, 0);
            this.panel27.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel27.Name = "panel27";
            this.panel27.Size = new System.Drawing.Size(400, 277);
            this.panel27.TabIndex = 128;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Essentium3D.AgitoHMI.Properties.Resources.Essentium_Logo_wide_300x216;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(400, 277);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelMain
            // 
            this.panelMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMain.Controls.Add(this.splitContainer1);
            this.panelMain.Location = new System.Drawing.Point(400, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(2357, 1173);
            this.panelMain.TabIndex = 116;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.Black;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.AutoScroll = true;
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel1.Controls.Add(this.panelTabControlBottom);
            this.splitContainer1.Panel1.Controls.Add(this.panelTabControlRight);
            this.splitContainer1.Panel1.Controls.Add(this.panelTabControlLeft);
            this.splitContainer1.Panel1.Controls.Add(this.tabControl2);
            this.splitContainer1.Panel1.Controls.Add(this.panelTabControlTop);
            this.splitContainer1.Panel1MinSize = 250;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.AutoScroll = true;
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel2.Controls.Add(this.richTextBoxConsole);
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel5);
            this.splitContainer1.Panel2.Controls.Add(this.panel31);
            this.splitContainer1.Panel2.Controls.Add(this.panel3);
            this.splitContainer1.Panel2.Controls.Add(this.panel10);
            this.splitContainer1.Panel2MinSize = 50;
            this.splitContainer1.Size = new System.Drawing.Size(2357, 1173);
            this.splitContainer1.SplitterDistance = 950;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            // 
            // panelTabControlBottom
            // 
            this.panelTabControlBottom.BackColor = System.Drawing.Color.LightGray;
            this.panelTabControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTabControlBottom.Location = new System.Drawing.Point(59, 898);
            this.panelTabControlBottom.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panelTabControlBottom.Name = "panelTabControlBottom";
            this.panelTabControlBottom.Size = new System.Drawing.Size(2239, 52);
            this.panelTabControlBottom.TabIndex = 115;
            // 
            // panelTabControlRight
            // 
            this.panelTabControlRight.BackColor = System.Drawing.Color.LightGray;
            this.panelTabControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelTabControlRight.Location = new System.Drawing.Point(2298, 52);
            this.panelTabControlRight.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panelTabControlRight.Name = "panelTabControlRight";
            this.panelTabControlRight.Size = new System.Drawing.Size(59, 898);
            this.panelTabControlRight.TabIndex = 116;
            // 
            // panelTabControlLeft
            // 
            this.panelTabControlLeft.BackColor = System.Drawing.Color.LightGray;
            this.panelTabControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTabControlLeft.Location = new System.Drawing.Point(0, 52);
            this.panelTabControlLeft.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panelTabControlLeft.Name = "panelTabControlLeft";
            this.panelTabControlLeft.Size = new System.Drawing.Size(59, 898);
            this.panelTabControlLeft.TabIndex = 112;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage6);
            this.tabControl2.Controls.Add(this.tabPage7);
            this.tabControl2.Controls.Add(this.tabPage8);
            this.tabControl2.Controls.Add(this.tabPage9);
            this.tabControl2.Controls.Add(this.tabPage10);
            this.tabControl2.Controls.Add(this.tabPage11);
            this.tabControl2.Controls.Add(this.tabPage12);
            this.tabControl2.Controls.Add(this.tabPage13);
            this.tabControl2.Controls.Add(this.tabPage14);
            this.tabControl2.Controls.Add(this.tabPage15);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(0, 52);
            this.tabControl2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(2357, 898);
            this.tabControl2.TabIndex = 114;
            this.tabControl2.Tag = "";
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.label64);
            this.tabPage6.Controls.Add(this.panel6);
            this.tabPage6.Location = new System.Drawing.Point(10, 48);
            this.tabPage6.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage6.Size = new System.Drawing.Size(2337, 840);
            this.tabPage6.TabIndex = 0;
            this.tabPage6.Text = "tabPage6";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // label64
            // 
            this.label64.AutoSize = true;
            this.label64.Location = new System.Drawing.Point(1973, 455);
            this.label64.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label64.Name = "label64";
            this.label64.Size = new System.Drawing.Size(56, 32);
            this.label64.TabIndex = 119;
            this.label64.Text = "mA";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.White;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.label62);
            this.panel6.Controls.Add(this.nudExtruderCurrent);
            this.panel6.Controls.Add(this.panel36);
            this.panel6.Controls.Add(this.panel35);
            this.panel6.Controls.Add(this.label11);
            this.panel6.Controls.Add(this.label33);
            this.panel6.Controls.Add(this.btnSaveOffsets);
            this.panel6.Controls.Add(this.lblSelectToolhead);
            this.panel6.Controls.Add(this.label15);
            this.panel6.Controls.Add(this.label13);
            this.panel6.Controls.Add(this.ToolheadDropdown);
            this.panel6.Controls.Add(this.tbHoffsetT1);
            this.panel6.Controls.Add(this.btnRetract);
            this.panel6.Controls.Add(this.label1);
            this.panel6.Controls.Add(this.label2);
            this.panel6.Controls.Add(this.btnExtrude);
            this.panel6.Controls.Add(this.lblExtrusionSpeed);
            this.panel6.Controls.Add(this.label3);
            this.panel6.Controls.Add(this.extruderUpDown);
            this.panel6.Controls.Add(this.tbZoffsetT1);
            this.panel6.Controls.Add(this.lblEnableSetHozzle);
            this.panel6.Controls.Add(this.tbYoffsetT1);
            this.panel6.Controls.Add(this.HozzleSetTemp);
            this.panel6.Controls.Add(this.tbXoffsetT1);
            this.panel6.Controls.Add(this.tbFeedrateOverride);
            this.panel6.Controls.Add(this.btnStopDither);
            this.panel6.Controls.Add(this.lbFeedrateOverride);
            this.panel6.Controls.Add(this.btnSetHeaterTemp);
            this.panel6.Controls.Add(this.label10);
            this.panel6.Controls.Add(this.btnStartDither);
            this.panel6.Controls.Add(this.lbFeedrate);
            this.panel6.Controls.Add(this.btnEnableHeater);
            this.panel6.Controls.Add(this.label9);
            this.panel6.Controls.Add(this.btnTriggerSwap);
            this.panel6.Location = new System.Drawing.Point(280, 14);
            this.panel6.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1807, 503);
            this.panel6.TabIndex = 111;
            this.panel6.Tag = "center";
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Location = new System.Drawing.Point(1467, 391);
            this.label62.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label62.Name = "label62";
            this.label62.Size = new System.Drawing.Size(294, 32);
            this.label62.TabIndex = 117;
            this.label62.Text = "Extruder Peak Current";
            // 
            // nudExtruderCurrent
            // 
            this.nudExtruderCurrent.Location = new System.Drawing.Point(1475, 434);
            this.nudExtruderCurrent.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.nudExtruderCurrent.Maximum = new decimal(new int[] {
            17000,
            0,
            0,
            0});
            this.nudExtruderCurrent.Minimum = new decimal(new int[] {
            3500,
            0,
            0,
            0});
            this.nudExtruderCurrent.Name = "nudExtruderCurrent";
            this.nudExtruderCurrent.Size = new System.Drawing.Size(213, 38);
            this.nudExtruderCurrent.TabIndex = 118;
            this.nudExtruderCurrent.Value = new decimal(new int[] {
            6000,
            0,
            0,
            0});
            this.nudExtruderCurrent.ValueChanged += new System.EventHandler(this.nudExtruderCurrent_ValueChanged);
            // 
            // panel36
            // 
            this.panel36.Controls.Add(this.rbTouchMode);
            this.panel36.Controls.Add(this.rbPrintMode);
            this.panel36.Location = new System.Drawing.Point(1147, 427);
            this.panel36.Margin = new System.Windows.Forms.Padding(5);
            this.panel36.Name = "panel36";
            this.panel36.Size = new System.Drawing.Size(283, 48);
            this.panel36.TabIndex = 116;
            // 
            // rbTouchMode
            // 
            this.rbTouchMode.AutoSize = true;
            this.rbTouchMode.Location = new System.Drawing.Point(136, 7);
            this.rbTouchMode.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.rbTouchMode.Name = "rbTouchMode";
            this.rbTouchMode.Size = new System.Drawing.Size(130, 36);
            this.rbTouchMode.TabIndex = 2;
            this.rbTouchMode.Text = "Touch";
            this.rbTouchMode.UseVisualStyleBackColor = true;
            // 
            // rbPrintMode
            // 
            this.rbPrintMode.AutoSize = true;
            this.rbPrintMode.Checked = true;
            this.rbPrintMode.Location = new System.Drawing.Point(8, 7);
            this.rbPrintMode.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.rbPrintMode.Name = "rbPrintMode";
            this.rbPrintMode.Size = new System.Drawing.Size(110, 36);
            this.rbPrintMode.TabIndex = 1;
            this.rbPrintMode.TabStop = true;
            this.rbPrintMode.Text = "Print";
            this.rbPrintMode.UseVisualStyleBackColor = true;
            // 
            // panel35
            // 
            this.panel35.Controls.Add(this.rbT0);
            this.panel35.Controls.Add(this.rbT1);
            this.panel35.Location = new System.Drawing.Point(1147, 305);
            this.panel35.Margin = new System.Windows.Forms.Padding(5);
            this.panel35.Name = "panel35";
            this.panel35.Size = new System.Drawing.Size(232, 48);
            this.panel35.TabIndex = 115;
            // 
            // rbT0
            // 
            this.rbT0.AutoSize = true;
            this.rbT0.Location = new System.Drawing.Point(5, 7);
            this.rbT0.Margin = new System.Windows.Forms.Padding(5);
            this.rbT0.Name = "rbT0";
            this.rbT0.Size = new System.Drawing.Size(84, 36);
            this.rbT0.TabIndex = 113;
            this.rbT0.TabStop = true;
            this.rbT0.Text = "T0";
            this.rbT0.UseVisualStyleBackColor = true;
            // 
            // rbT1
            // 
            this.rbT1.AutoSize = true;
            this.rbT1.Location = new System.Drawing.Point(133, 7);
            this.rbT1.Margin = new System.Windows.Forms.Padding(5);
            this.rbT1.Name = "rbT1";
            this.rbT1.Size = new System.Drawing.Size(84, 36);
            this.rbT1.TabIndex = 114;
            this.rbT1.TabStop = true;
            this.rbT1.Text = "T1";
            this.rbT1.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(13, 279);
            this.label11.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(152, 32);
            this.label11.TabIndex = 103;
            this.label11.Text = "T1 Offsets:";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(1144, 391);
            this.label33.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(212, 32);
            this.label33.TabIndex = 112;
            this.label33.Text = "Toolhead Mode";
            // 
            // btnSaveOffsets
            // 
            this.btnSaveOffsets.Location = new System.Drawing.Point(1448, 131);
            this.btnSaveOffsets.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSaveOffsets.Name = "btnSaveOffsets";
            this.btnSaveOffsets.Size = new System.Drawing.Size(341, 107);
            this.btnSaveOffsets.TabIndex = 58;
            this.btnSaveOffsets.Text = "Save T1 Offsets";
            this.btnSaveOffsets.UseVisualStyleBackColor = true;
            this.btnSaveOffsets.Click += new System.EventHandler(this.btnSaveOffsets_Click);
            // 
            // lblSelectToolhead
            // 
            this.lblSelectToolhead.AutoSize = true;
            this.lblSelectToolhead.Location = new System.Drawing.Point(13, 12);
            this.lblSelectToolhead.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblSelectToolhead.Name = "lblSelectToolhead";
            this.lblSelectToolhead.Size = new System.Drawing.Size(229, 32);
            this.lblSelectToolhead.TabIndex = 13;
            this.lblSelectToolhead.Text = "Select Toolhead:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(896, 279);
            this.label15.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(34, 32);
            this.label15.TabIndex = 57;
            this.label15.Text = "H";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(1149, 269);
            this.label13.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(219, 32);
            this.label13.TabIndex = 104;
            this.label13.Text = "Active Toolhead";
            // 
            // ToolheadDropdown
            // 
            this.ToolheadDropdown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ToolheadDropdown.FormattingEnabled = true;
            this.ToolheadDropdown.Location = new System.Drawing.Point(259, 12);
            this.ToolheadDropdown.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.ToolheadDropdown.Name = "ToolheadDropdown";
            this.ToolheadDropdown.Size = new System.Drawing.Size(247, 39);
            this.ToolheadDropdown.TabIndex = 12;
            this.ToolheadDropdown.SelectedIndexChanged += new System.EventHandler(this.ToolheadDropdown_SelectedIndexChanged);
            // 
            // tbHoffsetT1
            // 
            this.tbHoffsetT1.Location = new System.Drawing.Point(949, 269);
            this.tbHoffsetT1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbHoffsetT1.Name = "tbHoffsetT1";
            this.tbHoffsetT1.Size = new System.Drawing.Size(137, 38);
            this.tbHoffsetT1.TabIndex = 56;
            this.tbHoffsetT1.Text = "0";
            // 
            // btnRetract
            // 
            this.btnRetract.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnRetract.Location = new System.Drawing.Point(1629, 258);
            this.btnRetract.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnRetract.Name = "btnRetract";
            this.btnRetract.Size = new System.Drawing.Size(160, 107);
            this.btnRetract.TabIndex = 39;
            this.btnRetract.UseVisualStyleBackColor = true;
            this.btnRetract.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseDown);
            this.btnRetract.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseUp);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(467, 279);
            this.label1.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 32);
            this.label1.TabIndex = 55;
            this.label1.Text = "Z";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(683, 279);
            this.label2.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 32);
            this.label2.TabIndex = 54;
            this.label2.Text = "Y";
            // 
            // btnExtrude
            // 
            this.btnExtrude.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnExtrude.Location = new System.Drawing.Point(1448, 258);
            this.btnExtrude.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnExtrude.Name = "btnExtrude";
            this.btnExtrude.Size = new System.Drawing.Size(160, 107);
            this.btnExtrude.TabIndex = 40;
            this.btnExtrude.UseVisualStyleBackColor = true;
            this.btnExtrude.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseDown);
            this.btnExtrude.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseUp);
            // 
            // lblExtrusionSpeed
            // 
            this.lblExtrusionSpeed.AutoSize = true;
            this.lblExtrusionSpeed.Location = new System.Drawing.Point(13, 100);
            this.lblExtrusionSpeed.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblExtrusionSpeed.Name = "lblExtrusionSpeed";
            this.lblExtrusionSpeed.Size = new System.Drawing.Size(231, 32);
            this.lblExtrusionSpeed.TabIndex = 42;
            this.lblExtrusionSpeed.Text = "Extrusion Speed:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(253, 279);
            this.label3.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 32);
            this.label3.TabIndex = 53;
            this.label3.Text = "X";
            // 
            // extruderUpDown
            // 
            this.extruderUpDown.Location = new System.Drawing.Point(259, 100);
            this.extruderUpDown.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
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
            this.extruderUpDown.Size = new System.Drawing.Size(253, 38);
            this.extruderUpDown.TabIndex = 43;
            this.extruderUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tbZoffsetT1
            // 
            this.tbZoffsetT1.Location = new System.Drawing.Point(520, 269);
            this.tbZoffsetT1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbZoffsetT1.Name = "tbZoffsetT1";
            this.tbZoffsetT1.Size = new System.Drawing.Size(137, 38);
            this.tbZoffsetT1.TabIndex = 51;
            this.tbZoffsetT1.Text = "0";
            // 
            // lblEnableSetHozzle
            // 
            this.lblEnableSetHozzle.AutoSize = true;
            this.lblEnableSetHozzle.Location = new System.Drawing.Point(13, 188);
            this.lblEnableSetHozzle.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblEnableSetHozzle.Name = "lblEnableSetHozzle";
            this.lblEnableSetHozzle.Size = new System.Drawing.Size(188, 32);
            this.lblEnableSetHozzle.TabIndex = 16;
            this.lblEnableSetHozzle.Text = "Hozzle Temp:";
            // 
            // tbYoffsetT1
            // 
            this.tbYoffsetT1.Location = new System.Drawing.Point(736, 269);
            this.tbYoffsetT1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbYoffsetT1.Name = "tbYoffsetT1";
            this.tbYoffsetT1.Size = new System.Drawing.Size(137, 38);
            this.tbYoffsetT1.TabIndex = 50;
            this.tbYoffsetT1.Text = "0";
            // 
            // HozzleSetTemp
            // 
            this.HozzleSetTemp.Location = new System.Drawing.Point(259, 184);
            this.HozzleSetTemp.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.HozzleSetTemp.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.HozzleSetTemp.Name = "HozzleSetTemp";
            this.HozzleSetTemp.Size = new System.Drawing.Size(253, 38);
            this.HozzleSetTemp.TabIndex = 11;
            this.HozzleSetTemp.Value = new decimal(new int[] {
            220,
            0,
            0,
            0});
            // 
            // tbXoffsetT1
            // 
            this.tbXoffsetT1.Location = new System.Drawing.Point(307, 269);
            this.tbXoffsetT1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbXoffsetT1.Name = "tbXoffsetT1";
            this.tbXoffsetT1.Size = new System.Drawing.Size(137, 38);
            this.tbXoffsetT1.TabIndex = 49;
            this.tbXoffsetT1.Text = "0";
            // 
            // tbFeedrateOverride
            // 
            this.tbFeedrateOverride.LargeChange = 20;
            this.tbFeedrateOverride.Location = new System.Drawing.Point(309, 370);
            this.tbFeedrateOverride.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbFeedrateOverride.Maximum = 100;
            this.tbFeedrateOverride.Minimum = 10;
            this.tbFeedrateOverride.Name = "tbFeedrateOverride";
            this.tbFeedrateOverride.Size = new System.Drawing.Size(784, 114);
            this.tbFeedrateOverride.TabIndex = 83;
            this.tbFeedrateOverride.TickFrequency = 10;
            this.tbFeedrateOverride.Value = 100;
            this.tbFeedrateOverride.Scroll += new System.EventHandler(this.tbFeedrateOverride_Scroll);
            // 
            // btnStopDither
            // 
            this.btnStopDither.Location = new System.Drawing.Point(1088, 131);
            this.btnStopDither.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStopDither.Name = "btnStopDither";
            this.btnStopDither.Size = new System.Drawing.Size(341, 107);
            this.btnStopDither.TabIndex = 99;
            this.btnStopDither.Text = "Stop Dither";
            this.btnStopDither.UseVisualStyleBackColor = true;
            this.btnStopDither.Click += new System.EventHandler(this.btnStopDither_Click);
            // 
            // lbFeedrateOverride
            // 
            this.lbFeedrateOverride.AutoSize = true;
            this.lbFeedrateOverride.Location = new System.Drawing.Point(259, 448);
            this.lbFeedrateOverride.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbFeedrateOverride.Name = "lbFeedrateOverride";
            this.lbFeedrateOverride.Size = new System.Drawing.Size(30, 32);
            this.lbFeedrateOverride.TabIndex = 85;
            this.lbFeedrateOverride.Text = "0";
            // 
            // btnSetHeaterTemp
            // 
            this.btnSetHeaterTemp.Location = new System.Drawing.Point(723, 131);
            this.btnSetHeaterTemp.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSetHeaterTemp.Name = "btnSetHeaterTemp";
            this.btnSetHeaterTemp.Size = new System.Drawing.Size(341, 107);
            this.btnSetHeaterTemp.TabIndex = 15;
            this.btnSetHeaterTemp.Text = "Set";
            this.btnSetHeaterTemp.UseVisualStyleBackColor = true;
            this.btnSetHeaterTemp.Click += new System.EventHandler(this.SetHeaterTemp_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(13, 448);
            this.label10.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(131, 32);
            this.label10.TabIndex = 84;
            this.label10.Text = "Override:";
            // 
            // btnStartDither
            // 
            this.btnStartDither.Location = new System.Drawing.Point(1088, 10);
            this.btnStartDither.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStartDither.Name = "btnStartDither";
            this.btnStartDither.Size = new System.Drawing.Size(341, 107);
            this.btnStartDither.TabIndex = 98;
            this.btnStartDither.Text = "Start Dither";
            this.btnStartDither.UseVisualStyleBackColor = true;
            this.btnStartDither.Click += new System.EventHandler(this.btnStartDither_Click);
            // 
            // lbFeedrate
            // 
            this.lbFeedrate.AutoSize = true;
            this.lbFeedrate.Location = new System.Drawing.Point(259, 370);
            this.lbFeedrate.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbFeedrate.Name = "lbFeedrate";
            this.lbFeedrate.Size = new System.Drawing.Size(30, 32);
            this.lbFeedrate.TabIndex = 82;
            this.lbFeedrate.Text = "0";
            // 
            // btnEnableHeater
            // 
            this.btnEnableHeater.Location = new System.Drawing.Point(723, 12);
            this.btnEnableHeater.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnEnableHeater.Name = "btnEnableHeater";
            this.btnEnableHeater.Size = new System.Drawing.Size(341, 107);
            this.btnEnableHeater.TabIndex = 14;
            this.btnEnableHeater.Text = "Enable";
            this.btnEnableHeater.UseVisualStyleBackColor = true;
            this.btnEnableHeater.Click += new System.EventHandler(this.EnableHeater_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 370);
            this.label9.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(136, 32);
            this.label9.TabIndex = 81;
            this.label9.Text = "Feedrate:";
            // 
            // btnTriggerSwap
            // 
            this.btnTriggerSwap.Location = new System.Drawing.Point(1448, 12);
            this.btnTriggerSwap.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnTriggerSwap.Name = "btnTriggerSwap";
            this.btnTriggerSwap.Size = new System.Drawing.Size(341, 107);
            this.btnTriggerSwap.TabIndex = 100;
            this.btnTriggerSwap.Text = "Trigger Swap";
            this.btnTriggerSwap.UseVisualStyleBackColor = true;
            this.btnTriggerSwap.Click += new System.EventHandler(this.btnTriggerSwap_Click);
            // 
            // tabPage7
            // 
            this.tabPage7.AutoScroll = true;
            this.tabPage7.Controls.Add(this.panel2);
            this.tabPage7.Location = new System.Drawing.Point(10, 48);
            this.tabPage7.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage7.Size = new System.Drawing.Size(2337, 840);
            this.tabPage7.TabIndex = 1;
            this.tabPage7.Text = "tabPage7";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // tabPage8
            // 
            this.tabPage8.Controls.Add(this.panel4);
            this.tabPage8.Location = new System.Drawing.Point(10, 48);
            this.tabPage8.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage8.Size = new System.Drawing.Size(2337, 840);
            this.tabPage8.TabIndex = 2;
            this.tabPage8.Text = "tabPage8";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // tabPage9
            // 
            this.tabPage9.Controls.Add(this.panel7);
            this.tabPage9.Location = new System.Drawing.Point(10, 48);
            this.tabPage9.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage9.Size = new System.Drawing.Size(2337, 840);
            this.tabPage9.TabIndex = 3;
            this.tabPage9.Text = "tabPage9";
            this.tabPage9.UseVisualStyleBackColor = true;
            // 
            // tabPage10
            // 
            this.tabPage10.Controls.Add(this.panel25);
            this.tabPage10.Location = new System.Drawing.Point(10, 48);
            this.tabPage10.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage10.Name = "tabPage10";
            this.tabPage10.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage10.Size = new System.Drawing.Size(2337, 840);
            this.tabPage10.TabIndex = 4;
            this.tabPage10.Text = "tabPage10";
            this.tabPage10.UseVisualStyleBackColor = true;
            // 
            // panel25
            // 
            this.panel25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel25.Controls.Add(this.tcCanisters);
            this.panel25.Controls.Add(this.btnJogDown);
            this.panel25.Controls.Add(this.btnJogUp);
            this.panel25.Controls.Add(this.btnSwapLaneT1);
            this.panel25.Controls.Add(this.btnSwapLaneT0);
            this.panel25.Location = new System.Drawing.Point(429, 134);
            this.panel25.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel25.Name = "panel25";
            this.panel25.Size = new System.Drawing.Size(1391, 496);
            this.panel25.TabIndex = 91;
            this.panel25.Tag = "center";
            // 
            // tabPage11
            // 
            this.tabPage11.Controls.Add(this.panel5);
            this.tabPage11.Location = new System.Drawing.Point(10, 48);
            this.tabPage11.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage11.Name = "tabPage11";
            this.tabPage11.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage11.Size = new System.Drawing.Size(2337, 840);
            this.tabPage11.TabIndex = 5;
            this.tabPage11.Text = "tabPage11";
            this.tabPage11.UseVisualStyleBackColor = true;
            // 
            // tabPage12
            // 
            this.tabPage12.Controls.Add(this.panel26);
            this.tabPage12.Location = new System.Drawing.Point(10, 48);
            this.tabPage12.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage12.Name = "tabPage12";
            this.tabPage12.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage12.Size = new System.Drawing.Size(2337, 840);
            this.tabPage12.TabIndex = 6;
            this.tabPage12.Text = "tabPage12";
            this.tabPage12.UseVisualStyleBackColor = true;
            // 
            // panel26
            // 
            this.panel26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel26.Location = new System.Drawing.Point(312, 86);
            this.panel26.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel26.Name = "panel26";
            this.panel26.Size = new System.Drawing.Size(1711, 643);
            this.panel26.TabIndex = 1;
            // 
            // tabPage13
            // 
            this.tabPage13.Controls.Add(this.panel28);
            this.tabPage13.Location = new System.Drawing.Point(10, 48);
            this.tabPage13.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage13.Name = "tabPage13";
            this.tabPage13.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage13.Size = new System.Drawing.Size(2337, 840);
            this.tabPage13.TabIndex = 7;
            this.tabPage13.Text = "tabPage13";
            this.tabPage13.UseVisualStyleBackColor = true;
            // 
            // panel28
            // 
            this.panel28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel28.Location = new System.Drawing.Point(336, 143);
            this.panel28.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel28.Name = "panel28";
            this.panel28.Size = new System.Drawing.Size(1711, 643);
            this.panel28.TabIndex = 0;
            // 
            // tabPage14
            // 
            this.tabPage14.Controls.Add(this.panel29);
            this.tabPage14.Location = new System.Drawing.Point(10, 48);
            this.tabPage14.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage14.Name = "tabPage14";
            this.tabPage14.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage14.Size = new System.Drawing.Size(2337, 840);
            this.tabPage14.TabIndex = 8;
            this.tabPage14.Text = "tabPage14";
            this.tabPage14.UseVisualStyleBackColor = true;
            // 
            // panel29
            // 
            this.panel29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel29.Location = new System.Drawing.Point(485, 160);
            this.panel29.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel29.Name = "panel29";
            this.panel29.Size = new System.Drawing.Size(1711, 643);
            this.panel29.TabIndex = 1;
            // 
            // tabPage15
            // 
            this.tabPage15.Controls.Add(this.panel30);
            this.tabPage15.Location = new System.Drawing.Point(10, 48);
            this.tabPage15.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage15.Name = "tabPage15";
            this.tabPage15.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage15.Size = new System.Drawing.Size(2337, 840);
            this.tabPage15.TabIndex = 9;
            this.tabPage15.Text = "tabPage15";
            this.tabPage15.UseVisualStyleBackColor = true;
            // 
            // panel30
            // 
            this.panel30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel30.Location = new System.Drawing.Point(485, 160);
            this.panel30.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel30.Name = "panel30";
            this.panel30.Size = new System.Drawing.Size(1711, 643);
            this.panel30.TabIndex = 1;
            // 
            // panelTabControlTop
            // 
            this.panelTabControlTop.BackColor = System.Drawing.Color.LightGray;
            this.panelTabControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTabControlTop.Location = new System.Drawing.Point(0, 0);
            this.panelTabControlTop.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panelTabControlTop.Name = "panelTabControlTop";
            this.panelTabControlTop.Size = new System.Drawing.Size(2357, 52);
            this.panelTabControlTop.TabIndex = 112;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel5.Controls.Add(this.cbAutoStartStop, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.btnStartDataLogging, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.btnStopDataLogging, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnOpenLatestDataLog, 0, 3);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Right;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(1951, 52);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tableLayoutPanel5.MinimumSize = new System.Drawing.Size(347, 0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 5;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 107F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(347, 166);
            this.tableLayoutPanel5.TabIndex = 114;
            // 
            // panel31
            // 
            this.panel31.BackColor = System.Drawing.Color.LightGray;
            this.panel31.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel31.Location = new System.Drawing.Point(2298, 52);
            this.panel31.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel31.Name = "panel31";
            this.panel31.Size = new System.Drawing.Size(59, 166);
            this.panel31.TabIndex = 117;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightGray;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 52);
            this.panel3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(59, 166);
            this.panel3.TabIndex = 115;
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.LightGray;
            this.panel10.Controls.Add(this.button7);
            this.panel10.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel10.Location = new System.Drawing.Point(0, 0);
            this.panel10.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(2357, 52);
            this.panel10.TabIndex = 116;
            this.panel10.Tag = "";
            // 
            // button7
            // 
            this.button7.Dock = System.Windows.Forms.DockStyle.Right;
            this.button7.FlatAppearance.BorderSize = 0;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.Location = new System.Drawing.Point(2298, 0);
            this.button7.Margin = new System.Windows.Forms.Padding(0);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(59, 52);
            this.button7.TabIndex = 1;
            this.button7.Tag = "ignore";
            this.button7.Text = "X";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 341F));
            this.tableLayoutPanel2.Controls.Add(this.panel8, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel24, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 1435);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.MaximumSize = new System.Drawing.Size(0, 191);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(2757, 191);
            this.tableLayoutPanel2.TabIndex = 118;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.lblBVH3Val);
            this.panel8.Controls.Add(this.lblBVH1Val);
            this.panel8.Controls.Add(this.lblBVH2Val);
            this.panel8.Controls.Add(this.lbCalVal);
            this.panel8.Controls.Add(this.lblBedTempVal);
            this.panel8.Controls.Add(this.label54);
            this.panel8.Controls.Add(this.label52);
            this.panel8.Controls.Add(this.label50);
            this.panel8.Controls.Add(this.label48);
            this.panel8.Controls.Add(this.label46);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel8.Location = new System.Drawing.Point(2416, 0);
            this.panel8.Margin = new System.Windows.Forms.Padding(0);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(341, 191);
            this.panel8.TabIndex = 0;
            // 
            // lblBVH3Val
            // 
            this.lblBVH3Val.AutoSize = true;
            this.lblBVH3Val.Location = new System.Drawing.Point(181, 145);
            this.lblBVH3Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVH3Val.Name = "lblBVH3Val";
            this.lblBVH3Val.Size = new System.Drawing.Size(30, 32);
            this.lblBVH3Val.TabIndex = 9;
            this.lblBVH3Val.Text = "0";
            // 
            // lblBVH1Val
            // 
            this.lblBVH1Val.AutoSize = true;
            this.lblBVH1Val.Location = new System.Drawing.Point(181, 83);
            this.lblBVH1Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVH1Val.Name = "lblBVH1Val";
            this.lblBVH1Val.Size = new System.Drawing.Size(30, 32);
            this.lblBVH1Val.TabIndex = 8;
            this.lblBVH1Val.Text = "0";
            // 
            // lblBVH2Val
            // 
            this.lblBVH2Val.AutoSize = true;
            this.lblBVH2Val.Location = new System.Drawing.Point(181, 114);
            this.lblBVH2Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBVH2Val.Name = "lblBVH2Val";
            this.lblBVH2Val.Size = new System.Drawing.Size(30, 32);
            this.lblBVH2Val.TabIndex = 7;
            this.lblBVH2Val.Text = "0";
            // 
            // lbCalVal
            // 
            this.lbCalVal.AutoSize = true;
            this.lbCalVal.Location = new System.Drawing.Point(187, 52);
            this.lbCalVal.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbCalVal.Name = "lbCalVal";
            this.lbCalVal.Size = new System.Drawing.Size(75, 32);
            this.lbCalVal.TabIndex = 6;
            this.lbCalVal.Text = "false";
            this.lbCalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBedTempVal
            // 
            this.lblBedTempVal.AutoSize = true;
            this.lblBedTempVal.Location = new System.Drawing.Point(181, 21);
            this.lblBedTempVal.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblBedTempVal.Name = "lblBedTempVal";
            this.lblBedTempVal.Size = new System.Drawing.Size(30, 32);
            this.lblBedTempVal.TabIndex = 5;
            this.lblBedTempVal.Text = "0";
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Location = new System.Drawing.Point(8, 143);
            this.label54.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(122, 32);
            this.label54.TabIndex = 4;
            this.label54.Text = "Heater 3";
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Location = new System.Drawing.Point(8, 81);
            this.label52.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(122, 32);
            this.label52.TabIndex = 3;
            this.label52.Text = "Heater 1";
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Location = new System.Drawing.Point(8, 112);
            this.label50.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(122, 32);
            this.label50.TabIndex = 2;
            this.label50.Text = "Heater 2";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(8, 50);
            this.label48.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(152, 32);
            this.label48.TabIndex = 1;
            this.label48.Text = "Calibration";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(8, 19);
            this.label46.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(144, 32);
            this.label46.TabIndex = 0;
            this.label46.Text = "Bed Temp";
            // 
            // panel24
            // 
            this.panel24.Controls.Add(this.tableLayoutPanel3);
            this.panel24.Controls.Add(this.tableLayoutPanel4);
            this.panel24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel24.Location = new System.Drawing.Point(0, 0);
            this.panel24.Margin = new System.Windows.Forms.Padding(0);
            this.panel24.Name = "panel24";
            this.panel24.Size = new System.Drawing.Size(2416, 191);
            this.panel24.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 7;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 133F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel3.Controls.Add(this.panel17, 6, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel18, 5, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel19, 4, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel20, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel21, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel22, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel23, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tableLayoutPanel3.MaximumSize = new System.Drawing.Size(0, 95);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(2416, 95);
            this.tableLayoutPanel3.TabIndex = 117;
            // 
            // panel17
            // 
            this.panel17.Controls.Add(this.label57);
            this.panel17.Controls.Add(this.Touch0Val);
            this.panel17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel17.Location = new System.Drawing.Point(2041, 7);
            this.panel17.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel17.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(367, 81);
            this.panel17.TabIndex = 116;
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Location = new System.Drawing.Point(8, 14);
            this.label57.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(108, 32);
            this.label57.TabIndex = 2;
            this.label57.Text = "Touch: ";
            // 
            // Touch0Val
            // 
            this.Touch0Val.AutoSize = true;
            this.Touch0Val.Location = new System.Drawing.Point(125, 14);
            this.Touch0Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.Touch0Val.Name = "Touch0Val";
            this.Touch0Val.Size = new System.Drawing.Size(30, 32);
            this.Touch0Val.TabIndex = 1;
            this.Touch0Val.Text = "0";
            // 
            // panel18
            // 
            this.panel18.Controls.Add(this.label61);
            this.panel18.Controls.Add(this.T0Val);
            this.panel18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel18.Location = new System.Drawing.Point(1661, 7);
            this.panel18.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel18.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel18.Name = "panel18";
            this.panel18.Size = new System.Drawing.Size(364, 81);
            this.panel18.TabIndex = 116;
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Location = new System.Drawing.Point(8, 14);
            this.label61.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(176, 32);
            this.label61.TabIndex = 2;
            this.label61.Text = "Temperature";
            // 
            // T0Val
            // 
            this.T0Val.AutoSize = true;
            this.T0Val.Location = new System.Drawing.Point(192, 17);
            this.T0Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.T0Val.Name = "T0Val";
            this.T0Val.Size = new System.Drawing.Size(30, 32);
            this.T0Val.TabIndex = 1;
            this.T0Val.Text = "0";
            // 
            // panel19
            // 
            this.panel19.Controls.Add(this.label65);
            this.panel19.Controls.Add(this.E0Val);
            this.panel19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel19.Location = new System.Drawing.Point(1281, 7);
            this.panel19.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel19.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel19.Name = "panel19";
            this.panel19.Size = new System.Drawing.Size(364, 81);
            this.panel19.TabIndex = 116;
            // 
            // label65
            // 
            this.label65.AutoSize = true;
            this.label65.Location = new System.Drawing.Point(8, 14);
            this.label65.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label65.Name = "label65";
            this.label65.Size = new System.Drawing.Size(151, 32);
            this.label65.TabIndex = 2;
            this.label65.Text = "E Position:";
            // 
            // E0Val
            // 
            this.E0Val.AutoSize = true;
            this.E0Val.Location = new System.Drawing.Point(160, 14);
            this.E0Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.E0Val.Name = "E0Val";
            this.E0Val.Size = new System.Drawing.Size(30, 32);
            this.E0Val.TabIndex = 1;
            this.E0Val.Text = "0";
            // 
            // panel20
            // 
            this.panel20.Controls.Add(this.label69);
            this.panel20.Controls.Add(this.lbZ0Home);
            this.panel20.Controls.Add(this.label71);
            this.panel20.Controls.Add(this.Z0Val);
            this.panel20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel20.Location = new System.Drawing.Point(901, 7);
            this.panel20.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel20.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel20.Name = "panel20";
            this.panel20.Size = new System.Drawing.Size(364, 81);
            this.panel20.TabIndex = 116;
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.Location = new System.Drawing.Point(8, 55);
            this.label69.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(104, 32);
            this.label69.TabIndex = 2;
            this.label69.Text = "Home: ";
            // 
            // lbZ0Home
            // 
            this.lbZ0Home.AutoSize = true;
            this.lbZ0Home.Location = new System.Drawing.Point(160, 55);
            this.lbZ0Home.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbZ0Home.Name = "lbZ0Home";
            this.lbZ0Home.Size = new System.Drawing.Size(70, 32);
            this.lbZ0Home.TabIndex = 1;
            this.lbZ0Home.Text = "OFF";
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.Location = new System.Drawing.Point(8, 14);
            this.label71.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(149, 32);
            this.label71.TabIndex = 2;
            this.label71.Text = "Z Position:";
            // 
            // Z0Val
            // 
            this.Z0Val.AutoSize = true;
            this.Z0Val.Location = new System.Drawing.Point(197, 14);
            this.Z0Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.Z0Val.Name = "Z0Val";
            this.Z0Val.Size = new System.Drawing.Size(30, 32);
            this.Z0Val.TabIndex = 1;
            this.Z0Val.Text = "0";
            // 
            // panel21
            // 
            this.panel21.Controls.Add(this.label73);
            this.panel21.Controls.Add(this.lbY0Home);
            this.panel21.Controls.Add(this.label75);
            this.panel21.Controls.Add(this.Y0Val);
            this.panel21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel21.Location = new System.Drawing.Point(521, 7);
            this.panel21.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel21.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel21.Name = "panel21";
            this.panel21.Size = new System.Drawing.Size(364, 81);
            this.panel21.TabIndex = 116;
            // 
            // label73
            // 
            this.label73.AutoSize = true;
            this.label73.Location = new System.Drawing.Point(8, 55);
            this.label73.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label73.Name = "label73";
            this.label73.Size = new System.Drawing.Size(104, 32);
            this.label73.TabIndex = 2;
            this.label73.Text = "Home: ";
            // 
            // lbY0Home
            // 
            this.lbY0Home.AutoSize = true;
            this.lbY0Home.Location = new System.Drawing.Point(160, 55);
            this.lbY0Home.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbY0Home.Name = "lbY0Home";
            this.lbY0Home.Size = new System.Drawing.Size(70, 32);
            this.lbY0Home.TabIndex = 1;
            this.lbY0Home.Text = "OFF";
            // 
            // label75
            // 
            this.label75.AutoSize = true;
            this.label75.Location = new System.Drawing.Point(8, 14);
            this.label75.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label75.Name = "label75";
            this.label75.Size = new System.Drawing.Size(151, 32);
            this.label75.TabIndex = 2;
            this.label75.Text = "Y Position:";
            // 
            // Y0Val
            // 
            this.Y0Val.AutoSize = true;
            this.Y0Val.Location = new System.Drawing.Point(197, 14);
            this.Y0Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.Y0Val.Name = "Y0Val";
            this.Y0Val.Size = new System.Drawing.Size(30, 32);
            this.Y0Val.TabIndex = 1;
            this.Y0Val.Text = "0";
            // 
            // panel22
            // 
            this.panel22.Controls.Add(this.label77);
            this.panel22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel22.Location = new System.Drawing.Point(8, 7);
            this.panel22.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel22.Name = "panel22";
            this.panel22.Size = new System.Drawing.Size(117, 81);
            this.panel22.TabIndex = 115;
            // 
            // label77
            // 
            this.label77.AutoSize = true;
            this.label77.Location = new System.Drawing.Point(5, 2);
            this.label77.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label77.Name = "label77";
            this.label77.Padding = new System.Windows.Forms.Padding(27, 24, 27, 24);
            this.label77.Size = new System.Drawing.Size(101, 80);
            this.label77.TabIndex = 0;
            this.label77.Text = "T0";
            // 
            // panel23
            // 
            this.panel23.Controls.Add(this.label78);
            this.panel23.Controls.Add(this.lbX0Home);
            this.panel23.Controls.Add(this.label80);
            this.panel23.Controls.Add(this.X0Val);
            this.panel23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel23.Location = new System.Drawing.Point(141, 7);
            this.panel23.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel23.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel23.Name = "panel23";
            this.panel23.Size = new System.Drawing.Size(364, 81);
            this.panel23.TabIndex = 115;
            // 
            // label78
            // 
            this.label78.AutoSize = true;
            this.label78.Location = new System.Drawing.Point(8, 55);
            this.label78.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label78.Name = "label78";
            this.label78.Size = new System.Drawing.Size(104, 32);
            this.label78.TabIndex = 2;
            this.label78.Text = "Home: ";
            // 
            // lbX0Home
            // 
            this.lbX0Home.AutoSize = true;
            this.lbX0Home.Location = new System.Drawing.Point(160, 55);
            this.lbX0Home.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbX0Home.Name = "lbX0Home";
            this.lbX0Home.Size = new System.Drawing.Size(70, 32);
            this.lbX0Home.TabIndex = 1;
            this.lbX0Home.Text = "OFF";
            // 
            // label80
            // 
            this.label80.AutoSize = true;
            this.label80.Location = new System.Drawing.Point(8, 14);
            this.label80.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label80.Name = "label80";
            this.label80.Size = new System.Drawing.Size(151, 32);
            this.label80.TabIndex = 2;
            this.label80.Text = "X Position:";
            // 
            // X0Val
            // 
            this.X0Val.AutoSize = true;
            this.X0Val.Location = new System.Drawing.Point(197, 14);
            this.X0Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.X0Val.Name = "X0Val";
            this.X0Val.Size = new System.Drawing.Size(30, 32);
            this.X0Val.TabIndex = 1;
            this.X0Val.Text = "0";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 7;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 133F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel4.Controls.Add(this.panel16, 6, 0);
            this.tableLayoutPanel4.Controls.Add(this.panel15, 5, 0);
            this.tableLayoutPanel4.Controls.Add(this.panel14, 4, 0);
            this.tableLayoutPanel4.Controls.Add(this.panel13, 3, 0);
            this.tableLayoutPanel4.Controls.Add(this.panel11, 2, 0);
            this.tableLayoutPanel4.Controls.Add(this.panel12, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.panel1, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 96);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tableLayoutPanel4.MaximumSize = new System.Drawing.Size(0, 95);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(2416, 95);
            this.tableLayoutPanel4.TabIndex = 115;
            // 
            // panel16
            // 
            this.panel16.Controls.Add(this.label67);
            this.panel16.Controls.Add(this.Touch1Val);
            this.panel16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel16.Location = new System.Drawing.Point(2041, 7);
            this.panel16.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel16.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(367, 81);
            this.panel16.TabIndex = 116;
            // 
            // label67
            // 
            this.label67.AutoSize = true;
            this.label67.Location = new System.Drawing.Point(8, 14);
            this.label67.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label67.Name = "label67";
            this.label67.Size = new System.Drawing.Size(108, 32);
            this.label67.TabIndex = 2;
            this.label67.Text = "Touch: ";
            // 
            // Touch1Val
            // 
            this.Touch1Val.AutoSize = true;
            this.Touch1Val.Location = new System.Drawing.Point(125, 14);
            this.Touch1Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.Touch1Val.Name = "Touch1Val";
            this.Touch1Val.Size = new System.Drawing.Size(30, 32);
            this.Touch1Val.TabIndex = 1;
            this.Touch1Val.Text = "0";
            // 
            // panel15
            // 
            this.panel15.Controls.Add(this.label63);
            this.panel15.Controls.Add(this.T1Val);
            this.panel15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel15.Location = new System.Drawing.Point(1661, 7);
            this.panel15.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel15.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(364, 81);
            this.panel15.TabIndex = 116;
            // 
            // label63
            // 
            this.label63.AutoSize = true;
            this.label63.Location = new System.Drawing.Point(8, 14);
            this.label63.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label63.Name = "label63";
            this.label63.Size = new System.Drawing.Size(176, 32);
            this.label63.TabIndex = 2;
            this.label63.Text = "Temperature";
            // 
            // T1Val
            // 
            this.T1Val.AutoSize = true;
            this.T1Val.Location = new System.Drawing.Point(192, 17);
            this.T1Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.T1Val.Name = "T1Val";
            this.T1Val.Size = new System.Drawing.Size(30, 32);
            this.T1Val.TabIndex = 1;
            this.T1Val.Text = "0";
            // 
            // panel14
            // 
            this.panel14.Controls.Add(this.label59);
            this.panel14.Controls.Add(this.E1Val);
            this.panel14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel14.Location = new System.Drawing.Point(1281, 7);
            this.panel14.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel14.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(364, 81);
            this.panel14.TabIndex = 116;
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Location = new System.Drawing.Point(8, 14);
            this.label59.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(151, 32);
            this.label59.TabIndex = 2;
            this.label59.Text = "E Position:";
            // 
            // E1Val
            // 
            this.E1Val.AutoSize = true;
            this.E1Val.Location = new System.Drawing.Point(160, 14);
            this.E1Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.E1Val.Name = "E1Val";
            this.E1Val.Size = new System.Drawing.Size(30, 32);
            this.E1Val.TabIndex = 1;
            this.E1Val.Text = "0";
            // 
            // panel13
            // 
            this.panel13.Controls.Add(this.label53);
            this.panel13.Controls.Add(this.lbZ1Home);
            this.panel13.Controls.Add(this.label55);
            this.panel13.Controls.Add(this.Z1Val);
            this.panel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel13.Location = new System.Drawing.Point(901, 7);
            this.panel13.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel13.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(364, 81);
            this.panel13.TabIndex = 116;
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Location = new System.Drawing.Point(8, 55);
            this.label53.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(104, 32);
            this.label53.TabIndex = 2;
            this.label53.Text = "Home: ";
            // 
            // lbZ1Home
            // 
            this.lbZ1Home.AutoSize = true;
            this.lbZ1Home.Location = new System.Drawing.Point(160, 55);
            this.lbZ1Home.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbZ1Home.Name = "lbZ1Home";
            this.lbZ1Home.Size = new System.Drawing.Size(70, 32);
            this.lbZ1Home.TabIndex = 1;
            this.lbZ1Home.Text = "OFF";
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.Location = new System.Drawing.Point(8, 14);
            this.label55.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(149, 32);
            this.label55.TabIndex = 2;
            this.label55.Text = "Z Position:";
            // 
            // Z1Val
            // 
            this.Z1Val.AutoSize = true;
            this.Z1Val.Location = new System.Drawing.Point(197, 14);
            this.Z1Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.Z1Val.Name = "Z1Val";
            this.Z1Val.Size = new System.Drawing.Size(30, 32);
            this.Z1Val.TabIndex = 1;
            this.Z1Val.Text = "0";
            // 
            // panel11
            // 
            this.panel11.Controls.Add(this.label49);
            this.panel11.Controls.Add(this.lbY1Home);
            this.panel11.Controls.Add(this.label51);
            this.panel11.Controls.Add(this.Y1Val);
            this.panel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel11.Location = new System.Drawing.Point(521, 7);
            this.panel11.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel11.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(364, 81);
            this.panel11.TabIndex = 116;
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Location = new System.Drawing.Point(8, 55);
            this.label49.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(104, 32);
            this.label49.TabIndex = 2;
            this.label49.Text = "Home: ";
            // 
            // lbY1Home
            // 
            this.lbY1Home.AutoSize = true;
            this.lbY1Home.Location = new System.Drawing.Point(160, 55);
            this.lbY1Home.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbY1Home.Name = "lbY1Home";
            this.lbY1Home.Size = new System.Drawing.Size(70, 32);
            this.lbY1Home.TabIndex = 1;
            this.lbY1Home.Text = "OFF";
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Location = new System.Drawing.Point(8, 14);
            this.label51.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(151, 32);
            this.label51.TabIndex = 2;
            this.label51.Text = "Y Position:";
            // 
            // Y1Val
            // 
            this.Y1Val.AutoSize = true;
            this.Y1Val.Location = new System.Drawing.Point(197, 14);
            this.Y1Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.Y1Val.Name = "Y1Val";
            this.Y1Val.Size = new System.Drawing.Size(30, 32);
            this.Y1Val.TabIndex = 1;
            this.Y1Val.Text = "0";
            // 
            // panel12
            // 
            this.panel12.Controls.Add(this.label44);
            this.panel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel12.Location = new System.Drawing.Point(8, 7);
            this.panel12.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(117, 81);
            this.panel12.TabIndex = 115;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(5, 2);
            this.label44.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label44.Name = "label44";
            this.label44.Padding = new System.Windows.Forms.Padding(27, 24, 27, 24);
            this.label44.Size = new System.Drawing.Size(101, 80);
            this.label44.TabIndex = 0;
            this.label44.Text = "T1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label45);
            this.panel1.Controls.Add(this.lbX1Home);
            this.panel1.Controls.Add(this.label47);
            this.panel1.Controls.Add(this.X1Val);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(141, 7);
            this.panel1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel1.MinimumSize = new System.Drawing.Size(267, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(364, 81);
            this.panel1.TabIndex = 115;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Location = new System.Drawing.Point(8, 55);
            this.label45.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(104, 32);
            this.label45.TabIndex = 2;
            this.label45.Text = "Home: ";
            // 
            // lbX1Home
            // 
            this.lbX1Home.AutoSize = true;
            this.lbX1Home.Location = new System.Drawing.Point(160, 55);
            this.lbX1Home.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbX1Home.Name = "lbX1Home";
            this.lbX1Home.Size = new System.Drawing.Size(70, 32);
            this.lbX1Home.TabIndex = 1;
            this.lbX1Home.Text = "OFF";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(8, 14);
            this.label47.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(151, 32);
            this.label47.TabIndex = 2;
            this.label47.Text = "X Position:";
            // 
            // X1Val
            // 
            this.X1Val.AutoSize = true;
            this.X1Val.Location = new System.Drawing.Point(197, 14);
            this.X1Val.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.X1Val.Name = "X1Val";
            this.X1Val.Size = new System.Drawing.Size(30, 32);
            this.X1Val.TabIndex = 1;
            this.X1Val.Text = "0";
            // 
            // statusStripWorker
            // 
            this.statusStripWorker.WorkerReportsProgress = true;
            this.statusStripWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.MonProc);
            // 
            // AgitoTestFormHse240
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(2757, 1626);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelFunctions);
            this.Controls.Add(this.panelSidePanel);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.MinimumSize = new System.Drawing.Size(2739, 1485);
            this.Name = "AgitoTestFormHse240";
            this.Text = "Agito HAL HMI Version: 0.0.0";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AgitoTestFormHse240_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDoubleClick);
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDfirstLayer)).EndInit();
            this.tcCanisters.ResumeLayout(false);
            this.tbCanister1.ResumeLayout(false);
            this.tbCanister2.ResumeLayout(false);
            this.tbCanister3.ResumeLayout(false);
            this.tbCanister4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeTempManual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeTempScaler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeH3Offset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeH1Offset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBuildVolumeH2Offset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udBedTempManual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.buildVolumeFanUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.partFanUpDown)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tcCalSettings.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.bgTopoControls.ResumeLayout(false);
            this.bgTopoControls.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panelFunctions.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBlowerAutoSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownVacuum)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panelSidePanel.ResumeLayout(false);
            this.panel32.ResumeLayout(false);
            this.panel27.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudExtruderCurrent)).EndInit();
            this.panel36.ResumeLayout(false);
            this.panel36.PerformLayout();
            this.panel35.ResumeLayout(false);
            this.panel35.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbFeedrateOverride)).EndInit();
            this.tabPage7.ResumeLayout(false);
            this.tabPage8.ResumeLayout(false);
            this.tabPage9.ResumeLayout(false);
            this.tabPage10.ResumeLayout(false);
            this.panel25.ResumeLayout(false);
            this.tabPage11.ResumeLayout(false);
            this.tabPage12.ResumeLayout(false);
            this.tabPage13.ResumeLayout(false);
            this.tabPage14.ResumeLayout(false);
            this.tabPage15.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.panel10.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel24.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel17.ResumeLayout(false);
            this.panel17.PerformLayout();
            this.panel18.ResumeLayout(false);
            this.panel18.PerformLayout();
            this.panel19.ResumeLayout(false);
            this.panel19.PerformLayout();
            this.panel20.ResumeLayout(false);
            this.panel20.PerformLayout();
            this.panel21.ResumeLayout(false);
            this.panel21.PerformLayout();
            this.panel22.ResumeLayout(false);
            this.panel22.PerformLayout();
            this.panel23.ResumeLayout(false);
            this.panel23.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.panel16.ResumeLayout(false);
            this.panel16.PerformLayout();
            this.panel15.ResumeLayout(false);
            this.panel15.PerformLayout();
            this.panel14.ResumeLayout(false);
            this.panel14.PerformLayout();
            this.panel13.ResumeLayout(false);
            this.panel13.PerformLayout();
            this.panel11.ResumeLayout(false);
            this.panel11.PerformLayout();
            this.panel12.ResumeLayout(false);
            this.panel12.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnJogRelative;
        private System.Windows.Forms.Button btnZero;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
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
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Button btnResetLimit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRecover;
        private System.Windows.Forms.TextBox tbZJogSpeed;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbXYJogSpeed;
        private System.Windows.Forms.Button btnDownFirstLayer;
        private System.Windows.Forms.Button btnUpFirstLayer;
        private System.Windows.Forms.NumericUpDown numUDfirstLayer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnCheckSystem;
        private System.Windows.Forms.Button btnPrepareMachine;
        private System.Windows.Forms.Button btnOpenLatestDataLog;
        private System.Windows.Forms.Button btnStopDataLogging;
        private System.Windows.Forms.Button btnStartDataLogging;
        private System.Windows.Forms.Button btnCloseRelay;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lbRelay;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnSetPartFan;
        private System.Windows.Forms.Button btnStartCalTouch;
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
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox tbAutoT1X;
        private System.Windows.Forms.TextBox tbAutoT1Y;
        private System.Windows.Forms.TextBox tbAutoT1Z;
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
        private System.Windows.Forms.TabControl tcCalSettings;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.TextBox tbACSmallIncFine;
        private System.Windows.Forms.TextBox tbACSmallGridNFine;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.TextBox tbACSmallIncCoarse;
        private System.Windows.Forms.TextBox tbACSmallGridNCoarse;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox tbACIncFine;
        private System.Windows.Forms.TextBox tbACGridNFine;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.TextBox tbACIncCoarse;
        private System.Windows.Forms.TextBox tbACGridNCoarse;
        private System.Windows.Forms.Button btnBedMapping;
        private System.Windows.Forms.ComboBox T1CalType;
        private System.Windows.Forms.ComboBox T0CalType;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.TextBox tbACFlatInc;
        private System.Windows.Forms.TextBox tbACFlatN;
        private System.Windows.Forms.Button btnSaveCalConfig;
        private System.Windows.Forms.CheckBox cbVacuumBed;
        private System.Windows.Forms.GroupBox bgTopoControls;
        private System.Windows.Forms.RadioButton rbtnEnableT1_Topo;
        private System.Windows.Forms.RadioButton rbtnEnable_Topo;
        private System.Windows.Forms.RadioButton rbtnDisableTopo;
        private System.Windows.Forms.Button btnTriggerDistanceCalibration;
        private System.Windows.Forms.CheckBox cbBVLights;
        private System.Windows.Forms.Button btnPark;
        private System.Windows.Forms.Button btnSwapLaneT1;
        private System.Windows.Forms.Button btnSwapLaneT0;
        private System.Windows.Forms.TextBox tbAutoRefTemp1;
        private System.Windows.Forms.Label lblRefTemp1;
        private System.Windows.Forms.Button btnLockDistanceCalibration;
        private System.Windows.Forms.TabControl tcCanisters;
        private System.Windows.Forms.TabPage tbCanister1;
        private System.Windows.Forms.ComboBox cbMaterial1;
        private System.Windows.Forms.TabPage tbCanister2;
        private System.Windows.Forms.TabPage tbCanister3;
        private System.Windows.Forms.ComboBox cbMaterial3;
        private System.Windows.Forms.TabPage tbCanister4;
        private System.Windows.Forms.ComboBox cbMaterial4;
        private System.Windows.Forms.Button btnUnloadCan1;
        private System.Windows.Forms.Button btnLoadCan1;
        private System.Windows.Forms.Button btnUnloadCan2;
        private System.Windows.Forms.Button btnLoadCan2;
        private System.Windows.Forms.Button btnUnloadCan3;
        private System.Windows.Forms.Button btnLoadCan3;
        private System.Windows.Forms.Button btnUnloadCan4;
        private System.Windows.Forms.Button btnLoadCan4;
        private System.Windows.Forms.RadioButton rbtnEnableT0_Topo;
        private System.Windows.Forms.Button btnBedLevel;
        private System.Windows.Forms.CheckBox cbAutoStartStop;
        private System.Windows.Forms.Button btnJogDown;
        private System.Windows.Forms.Button btnJogUp;
        private System.Windows.Forms.ComboBox cbMaterial2;
        private System.Windows.Forms.Button btnSetBVFans;
        private System.Windows.Forms.Label lblBVFans;
        private System.Windows.Forms.NumericUpDown buildVolumeFanUpDown;
        private System.Windows.Forms.NumericUpDown partFanUpDown;
        private System.Windows.Forms.NumericUpDown udBuildVolumeH3Offset;
        private System.Windows.Forms.Label lblBVH3Offset;
        private System.Windows.Forms.NumericUpDown udBuildVolumeH2Offset;
        private System.Windows.Forms.Label lblBVH2Offset;
        private System.Windows.Forms.NumericUpDown udBuildVolumeH1Offset;
        private System.Windows.Forms.Label lblBVH1Offset;
        private System.Windows.Forms.NumericUpDown udBedTempManual;
        private System.Windows.Forms.Button btnBedTempManualSet;
        private System.Windows.Forms.Label lblBedTempManual;
        private System.Windows.Forms.NumericUpDown udBuildVolumeTempManual;
        private System.Windows.Forms.Button btnBVTempManualSet;
        private System.Windows.Forms.Label lblBVTempManual;
        private System.Windows.Forms.Label lblWarningHeatOffsets;
        private System.Windows.Forms.RichTextBox richTextBoxConsole;
        private System.Windows.Forms.CheckBox checkBoxDoor;
        private System.Windows.Forms.Label lblBVTempScaler;
        private System.Windows.Forms.Button btnBuildVolumeTempScaler;
        private System.Windows.Forms.NumericUpDown udBuildVolumeTempScaler;
        private System.Windows.Forms.CheckBox dryerFan2;
        private System.Windows.Forms.CheckBox dryerFan1;
        private System.Windows.Forms.CheckBox yellowLight;
        private System.Windows.Forms.CheckBox greenLight;
        private System.Windows.Forms.CheckBox redLight;
        private System.Windows.Forms.TextBox textBoxMapSettings;
        private System.Windows.Forms.TextBox textBoxGainSettings;
        private System.Windows.Forms.TextBox textBoxMuxConfig;
        private System.Windows.Forms.Button buttonSaveSettings;
        private System.Windows.Forms.Button buttonSetMapSettings;
        private System.Windows.Forms.Button buttonSetGainSettings;
        private System.Windows.Forms.Button buttonSetMux;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelFunctions;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panelSidePanel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.TabPage tabPage8;
        private System.Windows.Forms.TabPage tabPage9;
        private System.Windows.Forms.TabPage tabPage10;
        private System.Windows.Forms.TabPage tabPage11;
        private System.Windows.Forms.TabPage tabPage12;
        private System.Windows.Forms.TabPage tabPage13;
        private System.Windows.Forms.TabPage tabPage14;
        private System.Windows.Forms.TabPage tabPage15;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panelTabControlTop;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel17;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.Label Touch0Val;
        private System.Windows.Forms.Panel panel18;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.Label T0Val;
        private System.Windows.Forms.Panel panel19;
        private System.Windows.Forms.Label label65;
        private System.Windows.Forms.Label E0Val;
        private System.Windows.Forms.Panel panel20;
        private System.Windows.Forms.Label label69;
        private System.Windows.Forms.Label lbZ0Home;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.Label Z0Val;
        private System.Windows.Forms.Panel panel21;
        private System.Windows.Forms.Label label73;
        private System.Windows.Forms.Label lbY0Home;
        private System.Windows.Forms.Label label75;
        private System.Windows.Forms.Label Y0Val;
        private System.Windows.Forms.Panel panel22;
        private System.Windows.Forms.Label label77;
        private System.Windows.Forms.Panel panel23;
        private System.Windows.Forms.Label label78;
        private System.Windows.Forms.Label lbX0Home;
        private System.Windows.Forms.Label label80;
        private System.Windows.Forms.Label X0Val;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Panel panel16;
        private System.Windows.Forms.Label label67;
        private System.Windows.Forms.Label Touch1Val;
        private System.Windows.Forms.Panel panel15;
        private System.Windows.Forms.Label label63;
        private System.Windows.Forms.Label T1Val;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.Label E1Val;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.Label lbZ1Home;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.Label Z1Val;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.Label lbY1Home;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.Label Y1Val;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label lbX1Home;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label X1Val;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Panel panel24;
        private System.Windows.Forms.Label lblBVH3Val;
        private System.Windows.Forms.Label lblBVH1Val;
        private System.Windows.Forms.Label lblBVH2Val;
        private System.Windows.Forms.Label lbCalVal;
        private System.Windows.Forms.Label lblBedTempVal;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.Panel panelTabControlRight;
        private System.Windows.Forms.Panel panelTabControlBottom;
        private System.Windows.Forms.Panel panelTabControlLeft;
        private System.Windows.Forms.Panel panel25;
        private System.Windows.Forms.Panel panel27;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Panel panel28;
        private System.Windows.Forms.Panel panel29;
        private System.Windows.Forms.Panel panel30;
        private System.Windows.Forms.Panel panel31;
        private System.Windows.Forms.Panel panel32;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Panel panel26;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.RadioButton rbTouchMode;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.RadioButton rbPrintMode;
        private System.Windows.Forms.Button btnSaveOffsets;
        private System.Windows.Forms.Label lblSelectToolhead;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox ToolheadDropdown;
        private System.Windows.Forms.TextBox tbHoffsetT1;
        private System.Windows.Forms.Button btnRetract;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnExtrude;
        private System.Windows.Forms.Label lblExtrusionSpeed;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown extruderUpDown;
        private System.Windows.Forms.TextBox tbZoffsetT1;
        private System.Windows.Forms.Label lblEnableSetHozzle;
        private System.Windows.Forms.TextBox tbYoffsetT1;
        private System.Windows.Forms.NumericUpDown HozzleSetTemp;
        private System.Windows.Forms.TextBox tbXoffsetT1;
        private System.Windows.Forms.TrackBar tbFeedrateOverride;
        private System.Windows.Forms.Button btnStopDither;
        private System.Windows.Forms.Label lbFeedrateOverride;
        private System.Windows.Forms.Button btnSetHeaterTemp;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnStartDither;
        private System.Windows.Forms.Label lbFeedrate;
        private System.Windows.Forms.Button btnEnableHeater;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnTriggerSwap;
        private System.Windows.Forms.Panel panel33;
        private System.Windows.Forms.Panel panel34;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDoStep;
        private System.Windows.Forms.Button btnPauseCNC;
        private System.Windows.Forms.Button btnResumeCNC;
        private System.Windows.Forms.Button btnStopCNC;
        private System.Windows.Forms.CheckBox cbStepMode;
        private System.Windows.Forms.TextBox tbIterations;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Button LoopSwap;
        private System.Windows.Forms.Button btnResetUP;
        private System.Windows.Forms.Button btnBedHomeRoughTouch;
        private System.Windows.Forms.Button btnStartTouch;
        private System.Windows.Forms.Button btnMapBedIteration;
        private System.Windows.Forms.Button btnConnectAxes;
        private System.Windows.Forms.Button btnCommutateAxes;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.RadioButton rbT1;
        private System.Windows.Forms.RadioButton rbT0;
        private System.Windows.Forms.Panel panel36;
        private System.Windows.Forms.Panel panel35;
        private System.Windows.Forms.TextBox textBoxLoopIterations;
        private System.Windows.Forms.Label label56;
        private System.ComponentModel.BackgroundWorker statusStripWorker;
        private System.Windows.Forms.NumericUpDown numericUpDownVacuum;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.NumericUpDown numericUpDownBlowerAutoSpeed;
        private System.Windows.Forms.Button buttonBlowerAutoFanSpeedSet;
        private System.Windows.Forms.Label label64;
        private System.Windows.Forms.Label label62;
        private System.Windows.Forms.NumericUpDown nudExtruderCurrent;
        private System.Windows.Forms.Button btnXAxisMaxLimitCalibration;
        private System.Windows.Forms.Button btnYAxisMaxLimitCalibration;
        private System.Windows.Forms.Button btnZAxisMaxLimitCalibration;
    }
}

