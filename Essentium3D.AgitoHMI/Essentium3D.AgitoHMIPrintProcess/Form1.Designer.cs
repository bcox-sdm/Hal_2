namespace Essentium3D.AgitoHMIPrintProcess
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
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.E1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Touch1Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblPrintStatus = new System.Windows.Forms.ToolStripStatusLabel();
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
            this.lblY0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Y0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZ0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Z0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblT0 = new System.Windows.Forms.ToolStripStatusLabel();
            this.T0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.E0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Touch0Val = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblState = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnAbort = new System.Windows.Forms.Button();
            this.btnAutoBedLevel = new System.Windows.Forms.Button();
            this.lblRetract = new System.Windows.Forms.Label();
            this.btnRetract = new System.Windows.Forms.Button();
            this.btnExtrude = new System.Windows.Forms.Button();
            this.lblExtrude = new System.Windows.Forms.Label();
            this.lblExtrusionSpeed = new System.Windows.Forms.Label();
            this.extruderUpDown = new System.Windows.Forms.NumericUpDown();
            this.btnResetLimit = new System.Windows.Forms.Button();
            this.ImageDumpButton = new System.Windows.Forms.Button();
            this.btnRecover = new System.Windows.Forms.Button();
            this.btnResetErrMsg = new System.Windows.Forms.Button();
            this.btnUserProgReset = new System.Windows.Forms.Button();
            this.statusStripWorker = new System.ComponentModel.BackgroundWorker();
            this.btnPausePrint = new System.Windows.Forms.Button();
            this.btnResumePrint = new System.Windows.Forms.Button();
            this.btnCancelPrint = new System.Windows.Forms.Button();
            this.btnGoToReady = new System.Windows.Forms.Button();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).BeginInit();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(24, 23);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(6);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(256, 87);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.T1,
            this.lblX1,
            this.X1Val,
            this.lblY1,
            this.Y1Val,
            this.lblZ1,
            this.Z1Val,
            this.lblT1,
            this.T1Val,
            this.toolStripStatusLabel1,
            this.E1Val,
            this.toolStripStatusLabel3,
            this.Touch1Val,
            this.lblPrintStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 937);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(2, 0, 28, 0);
            this.statusStrip.Size = new System.Drawing.Size(1994, 42);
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
            this.T1.Size = new System.Drawing.Size(22, 32);
            this.T1.Text = "T1";
            // 
            // lblX1
            // 
            this.lblX1.AutoSize = false;
            this.lblX1.Name = "lblX1";
            this.lblX1.Size = new System.Drawing.Size(32, 32);
            this.lblX1.Text = "X:";
            // 
            // X1Val
            // 
            this.X1Val.AutoSize = false;
            this.X1Val.Name = "X1Val";
            this.X1Val.Size = new System.Drawing.Size(70, 32);
            this.X1Val.Text = "0";
            this.X1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblY1
            // 
            this.lblY1.AutoSize = false;
            this.lblY1.Name = "lblY1";
            this.lblY1.Size = new System.Drawing.Size(32, 32);
            this.lblY1.Text = "Y:";
            // 
            // Y1Val
            // 
            this.Y1Val.AutoSize = false;
            this.Y1Val.Name = "Y1Val";
            this.Y1Val.Size = new System.Drawing.Size(70, 32);
            this.Y1Val.Text = "0";
            this.Y1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblZ1
            // 
            this.lblZ1.AutoSize = false;
            this.lblZ1.Name = "lblZ1";
            this.lblZ1.Size = new System.Drawing.Size(32, 32);
            this.lblZ1.Text = "Z:";
            // 
            // Z1Val
            // 
            this.Z1Val.AutoSize = false;
            this.Z1Val.Name = "Z1Val";
            this.Z1Val.Size = new System.Drawing.Size(70, 32);
            this.Z1Val.Text = "0";
            this.Z1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblT1
            // 
            this.lblT1.Name = "lblT1";
            this.lblT1.Size = new System.Drawing.Size(33, 32);
            this.lblT1.Text = "T:";
            // 
            // T1Val
            // 
            this.T1Val.AutoSize = false;
            this.T1Val.Name = "T1Val";
            this.T1Val.Size = new System.Drawing.Size(70, 32);
            this.T1Val.Text = "0";
            this.T1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(32, 32);
            this.toolStripStatusLabel1.Text = "E:";
            // 
            // E1Val
            // 
            this.E1Val.AutoSize = false;
            this.E1Val.Name = "E1Val";
            this.E1Val.Size = new System.Drawing.Size(70, 32);
            this.E1Val.Text = "0";
            this.E1Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(84, 32);
            this.toolStripStatusLabel3.Text = "Touch:";
            // 
            // Touch1Val
            // 
            this.Touch1Val.AutoSize = false;
            this.Touch1Val.Name = "Touch1Val";
            this.Touch1Val.Size = new System.Drawing.Size(70, 32);
            // 
            // lblPrintStatus
            // 
            this.lblPrintStatus.AutoSize = false;
            this.lblPrintStatus.Name = "lblPrintStatus";
            this.lblPrintStatus.Size = new System.Drawing.Size(160, 32);
            // 
            // btnHome
            // 
            this.btnHome.Enabled = false;
            this.btnHome.Location = new System.Drawing.Point(292, 23);
            this.btnHome.Margin = new System.Windows.Forms.Padding(6);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(256, 87);
            this.btnHome.TabIndex = 2;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnJogRelative
            // 
            this.btnJogRelative.Enabled = false;
            this.btnJogRelative.Location = new System.Drawing.Point(1342, 287);
            this.btnJogRelative.Margin = new System.Windows.Forms.Padding(6);
            this.btnJogRelative.Name = "btnJogRelative";
            this.btnJogRelative.Size = new System.Drawing.Size(150, 44);
            this.btnJogRelative.TabIndex = 3;
            this.btnJogRelative.Text = "Jog Relative";
            this.btnJogRelative.UseVisualStyleBackColor = true;
            this.btnJogRelative.Click += new System.EventHandler(this.btnJog_Click);
            // 
            // btnZero
            // 
            this.btnZero.Enabled = false;
            this.btnZero.Location = new System.Drawing.Point(24, 121);
            this.btnZero.Margin = new System.Windows.Forms.Padding(6);
            this.btnZero.Name = "btnZero";
            this.btnZero.Size = new System.Drawing.Size(256, 87);
            this.btnZero.TabIndex = 4;
            this.btnZero.Text = "Zero Bed";
            this.btnZero.UseVisualStyleBackColor = true;
            this.btnZero.Click += new System.EventHandler(this.btnZero_Click);
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Location = new System.Drawing.Point(292, 121);
            this.btnSelectFile.Margin = new System.Windows.Forms.Padding(6);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(256, 87);
            this.btnSelectFile.TabIndex = 5;
            this.btnSelectFile.Text = "Select File";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Enabled = false;
            this.btnPrint.Location = new System.Drawing.Point(292, 219);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(6);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(256, 87);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // HozzleSetTemp
            // 
            this.HozzleSetTemp.Enabled = false;
            this.HozzleSetTemp.Location = new System.Drawing.Point(958, 56);
            this.HozzleSetTemp.Margin = new System.Windows.Forms.Padding(6);
            this.HozzleSetTemp.Maximum = new decimal(new int[] {
            400,
            0,
            0,
            0});
            this.HozzleSetTemp.Name = "HozzleSetTemp";
            this.HozzleSetTemp.Size = new System.Drawing.Size(200, 31);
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
            this.ToolheadDropdown.Location = new System.Drawing.Point(606, 54);
            this.ToolheadDropdown.Margin = new System.Windows.Forms.Padding(6);
            this.ToolheadDropdown.Name = "ToolheadDropdown";
            this.ToolheadDropdown.Size = new System.Drawing.Size(246, 33);
            this.ToolheadDropdown.TabIndex = 12;
            this.ToolheadDropdown.SelectedIndexChanged += new System.EventHandler(this.ToolheadDropdown_SelectedIndexChanged);
            // 
            // lblSelectToolhead
            // 
            this.lblSelectToolhead.AutoSize = true;
            this.lblSelectToolhead.Location = new System.Drawing.Point(600, 23);
            this.lblSelectToolhead.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSelectToolhead.Name = "lblSelectToolhead";
            this.lblSelectToolhead.Size = new System.Drawing.Size(174, 25);
            this.lblSelectToolhead.TabIndex = 13;
            this.lblSelectToolhead.Text = "Select Toolhead:";
            // 
            // btnEnableHeater
            // 
            this.btnEnableHeater.Location = new System.Drawing.Point(1182, 54);
            this.btnEnableHeater.Margin = new System.Windows.Forms.Padding(6);
            this.btnEnableHeater.Name = "btnEnableHeater";
            this.btnEnableHeater.Size = new System.Drawing.Size(150, 44);
            this.btnEnableHeater.TabIndex = 14;
            this.btnEnableHeater.Text = "Enable";
            this.btnEnableHeater.UseVisualStyleBackColor = true;
            this.btnEnableHeater.Click += new System.EventHandler(this.EnableHeater_Click);
            // 
            // btnSetHeaterTemp
            // 
            this.btnSetHeaterTemp.Location = new System.Drawing.Point(1344, 54);
            this.btnSetHeaterTemp.Margin = new System.Windows.Forms.Padding(6);
            this.btnSetHeaterTemp.Name = "btnSetHeaterTemp";
            this.btnSetHeaterTemp.Size = new System.Drawing.Size(150, 44);
            this.btnSetHeaterTemp.TabIndex = 15;
            this.btnSetHeaterTemp.Text = "Set";
            this.btnSetHeaterTemp.UseVisualStyleBackColor = true;
            this.btnSetHeaterTemp.Click += new System.EventHandler(this.SetHeaterTemp_Click);
            // 
            // lblEnableSetHozzle
            // 
            this.lblEnableSetHozzle.AutoSize = true;
            this.lblEnableSetHozzle.Location = new System.Drawing.Point(952, 23);
            this.lblEnableSetHozzle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEnableSetHozzle.Name = "lblEnableSetHozzle";
            this.lblEnableSetHozzle.Size = new System.Drawing.Size(267, 25);
            this.lblEnableSetHozzle.TabIndex = 16;
            this.lblEnableSetHozzle.Text = "Enable / Set Hozzle Temp:";
            // 
            // btnJogToPoint
            // 
            this.btnJogToPoint.Location = new System.Drawing.Point(1342, 358);
            this.btnJogToPoint.Margin = new System.Windows.Forms.Padding(6);
            this.btnJogToPoint.Name = "btnJogToPoint";
            this.btnJogToPoint.Size = new System.Drawing.Size(150, 44);
            this.btnJogToPoint.TabIndex = 17;
            this.btnJogToPoint.Text = "Jog to Point";
            this.btnJogToPoint.UseVisualStyleBackColor = true;
            this.btnJogToPoint.Click += new System.EventHandler(this.btnJogToPoint_Click);
            // 
            // lblJogRelative
            // 
            this.lblJogRelative.AutoSize = true;
            this.lblJogRelative.Location = new System.Drawing.Point(598, 296);
            this.lblJogRelative.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblJogRelative.Name = "lblJogRelative";
            this.lblJogRelative.Size = new System.Drawing.Size(238, 25);
            this.lblJogRelative.TabIndex = 18;
            this.lblJogRelative.Text = "Relative Jog Distances:";
            // 
            // lblJogToPoint
            // 
            this.lblJogToPoint.AutoSize = true;
            this.lblJogToPoint.Location = new System.Drawing.Point(598, 367);
            this.lblJogToPoint.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblJogToPoint.Name = "lblJogToPoint";
            this.lblJogToPoint.Size = new System.Drawing.Size(254, 25);
            this.lblJogToPoint.TabIndex = 19;
            this.lblJogToPoint.Text = "Jog to Point Coordinates:";
            // 
            // jogRelativeX
            // 
            this.jogRelativeX.Location = new System.Drawing.Point(888, 290);
            this.jogRelativeX.Margin = new System.Windows.Forms.Padding(6);
            this.jogRelativeX.Name = "jogRelativeX";
            this.jogRelativeX.Size = new System.Drawing.Size(104, 31);
            this.jogRelativeX.TabIndex = 20;
            this.jogRelativeX.Text = "0";
            // 
            // jogRelativeY
            // 
            this.jogRelativeY.Location = new System.Drawing.Point(1048, 290);
            this.jogRelativeY.Margin = new System.Windows.Forms.Padding(6);
            this.jogRelativeY.Name = "jogRelativeY";
            this.jogRelativeY.Size = new System.Drawing.Size(104, 31);
            this.jogRelativeY.TabIndex = 21;
            this.jogRelativeY.Text = "0";
            // 
            // jogRelativeZ
            // 
            this.jogRelativeZ.Location = new System.Drawing.Point(1208, 290);
            this.jogRelativeZ.Margin = new System.Windows.Forms.Padding(6);
            this.jogRelativeZ.Name = "jogRelativeZ";
            this.jogRelativeZ.Size = new System.Drawing.Size(104, 31);
            this.jogRelativeZ.TabIndex = 22;
            this.jogRelativeZ.Text = "0";
            // 
            // lblRelativeX
            // 
            this.lblRelativeX.AutoSize = true;
            this.lblRelativeX.Location = new System.Drawing.Point(848, 296);
            this.lblRelativeX.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRelativeX.Name = "lblRelativeX";
            this.lblRelativeX.Size = new System.Drawing.Size(26, 25);
            this.lblRelativeX.TabIndex = 23;
            this.lblRelativeX.Text = "X";
            // 
            // lblRelativeY
            // 
            this.lblRelativeY.AutoSize = true;
            this.lblRelativeY.Location = new System.Drawing.Point(1008, 296);
            this.lblRelativeY.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRelativeY.Name = "lblRelativeY";
            this.lblRelativeY.Size = new System.Drawing.Size(27, 25);
            this.lblRelativeY.TabIndex = 24;
            this.lblRelativeY.Text = "Y";
            // 
            // lblRelativeZ
            // 
            this.lblRelativeZ.AutoSize = true;
            this.lblRelativeZ.Location = new System.Drawing.Point(1168, 296);
            this.lblRelativeZ.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRelativeZ.Name = "lblRelativeZ";
            this.lblRelativeZ.Size = new System.Drawing.Size(25, 25);
            this.lblRelativeZ.TabIndex = 25;
            this.lblRelativeZ.Text = "Z";
            // 
            // lblPointZ
            // 
            this.lblPointZ.AutoSize = true;
            this.lblPointZ.Location = new System.Drawing.Point(1168, 367);
            this.lblPointZ.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPointZ.Name = "lblPointZ";
            this.lblPointZ.Size = new System.Drawing.Size(25, 25);
            this.lblPointZ.TabIndex = 31;
            this.lblPointZ.Text = "Z";
            // 
            // lblPointY
            // 
            this.lblPointY.AutoSize = true;
            this.lblPointY.Location = new System.Drawing.Point(1008, 367);
            this.lblPointY.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPointY.Name = "lblPointY";
            this.lblPointY.Size = new System.Drawing.Size(27, 25);
            this.lblPointY.TabIndex = 30;
            this.lblPointY.Text = "Y";
            // 
            // lblPointX
            // 
            this.lblPointX.AutoSize = true;
            this.lblPointX.Location = new System.Drawing.Point(848, 367);
            this.lblPointX.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPointX.Name = "lblPointX";
            this.lblPointX.Size = new System.Drawing.Size(26, 25);
            this.lblPointX.TabIndex = 29;
            this.lblPointX.Text = "X";
            // 
            // jogPointZ
            // 
            this.jogPointZ.Location = new System.Drawing.Point(1208, 362);
            this.jogPointZ.Margin = new System.Windows.Forms.Padding(6);
            this.jogPointZ.Name = "jogPointZ";
            this.jogPointZ.Size = new System.Drawing.Size(104, 31);
            this.jogPointZ.TabIndex = 28;
            this.jogPointZ.Text = "0";
            // 
            // jogPointY
            // 
            this.jogPointY.Location = new System.Drawing.Point(1048, 362);
            this.jogPointY.Margin = new System.Windows.Forms.Padding(6);
            this.jogPointY.Name = "jogPointY";
            this.jogPointY.Size = new System.Drawing.Size(104, 31);
            this.jogPointY.TabIndex = 27;
            this.jogPointY.Text = "0";
            // 
            // jogPointX
            // 
            this.jogPointX.Location = new System.Drawing.Point(888, 362);
            this.jogPointX.Margin = new System.Windows.Forms.Padding(6);
            this.jogPointX.Name = "jogPointX";
            this.jogPointX.Size = new System.Drawing.Size(104, 31);
            this.jogPointX.TabIndex = 26;
            this.jogPointX.Text = "0";
            // 
            // ToolheadXLimit
            // 
            this.ToolheadXLimit.LargeChange = 75;
            this.ToolheadXLimit.Location = new System.Drawing.Point(24, 435);
            this.ToolheadXLimit.Margin = new System.Windows.Forms.Padding(6);
            this.ToolheadXLimit.Maximum = 830;
            this.ToolheadXLimit.Minimum = 70;
            this.ToolheadXLimit.Name = "ToolheadXLimit";
            this.ToolheadXLimit.Size = new System.Drawing.Size(1336, 90);
            this.ToolheadXLimit.TabIndex = 32;
            this.ToolheadXLimit.TickFrequency = 10;
            this.ToolheadXLimit.Value = 75;
            this.ToolheadXLimit.Scroll += new System.EventHandler(this.ToolheadXLimit_Scroll);
            // 
            // lblLimitX
            // 
            this.lblLimitX.AutoSize = true;
            this.lblLimitX.Location = new System.Drawing.Point(1356, 435);
            this.lblLimitX.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblLimitX.Name = "lblLimitX";
            this.lblLimitX.Size = new System.Drawing.Size(63, 25);
            this.lblLimitX.TabIndex = 33;
            this.lblLimitX.Text = "Limit:";
            // 
            // LimitValue
            // 
            this.LimitValue.AutoSize = true;
            this.LimitValue.Location = new System.Drawing.Point(1414, 435);
            this.LimitValue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.LimitValue.Name = "LimitValue";
            this.LimitValue.Size = new System.Drawing.Size(80, 25);
            this.LimitValue.TabIndex = 34;
            this.LimitValue.Text = "Default";
            // 
            // debugText
            // 
            this.debugText.Location = new System.Drawing.Point(24, 533);
            this.debugText.Margin = new System.Windows.Forms.Padding(6);
            this.debugText.Multiline = true;
            this.debugText.Name = "debugText";
            this.debugText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.debugText.Size = new System.Drawing.Size(1955, 352);
            this.debugText.TabIndex = 13;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.T0,
            this.lblX0,
            this.X0Val,
            this.lblY0,
            this.Y0Val,
            this.lblZ0,
            this.Z0Val,
            this.lblT0,
            this.T0Val,
            this.toolStripStatusLabel2,
            this.E0Val,
            this.toolStripStatusLabel4,
            this.Touch0Val,
            this.lblState});
            this.statusStrip1.Location = new System.Drawing.Point(0, 895);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 28, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1994, 42);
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
            this.T0.Size = new System.Drawing.Size(22, 32);
            this.T0.Text = "T0";
            // 
            // lblX0
            // 
            this.lblX0.AutoSize = false;
            this.lblX0.Name = "lblX0";
            this.lblX0.Size = new System.Drawing.Size(32, 32);
            this.lblX0.Text = "X:";
            // 
            // X0Val
            // 
            this.X0Val.AutoSize = false;
            this.X0Val.Name = "X0Val";
            this.X0Val.Size = new System.Drawing.Size(70, 32);
            this.X0Val.Text = "0";
            this.X0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblY0
            // 
            this.lblY0.AutoSize = false;
            this.lblY0.Name = "lblY0";
            this.lblY0.Size = new System.Drawing.Size(32, 32);
            this.lblY0.Text = "Y:";
            // 
            // Y0Val
            // 
            this.Y0Val.AutoSize = false;
            this.Y0Val.Name = "Y0Val";
            this.Y0Val.Size = new System.Drawing.Size(70, 32);
            this.Y0Val.Text = "0";
            this.Y0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblZ0
            // 
            this.lblZ0.AutoSize = false;
            this.lblZ0.Name = "lblZ0";
            this.lblZ0.Size = new System.Drawing.Size(32, 32);
            this.lblZ0.Text = "Z:";
            // 
            // Z0Val
            // 
            this.Z0Val.AutoSize = false;
            this.Z0Val.Name = "Z0Val";
            this.Z0Val.Size = new System.Drawing.Size(70, 32);
            this.Z0Val.Text = "0";
            this.Z0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblT0
            // 
            this.lblT0.Name = "lblT0";
            this.lblT0.Size = new System.Drawing.Size(33, 32);
            this.lblT0.Text = "T:";
            // 
            // T0Val
            // 
            this.T0Val.AutoSize = false;
            this.T0Val.Name = "T0Val";
            this.T0Val.Size = new System.Drawing.Size(70, 32);
            this.T0Val.Text = "0";
            this.T0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(32, 32);
            this.toolStripStatusLabel2.Text = "E:";
            // 
            // E0Val
            // 
            this.E0Val.AutoSize = false;
            this.E0Val.Name = "E0Val";
            this.E0Val.Size = new System.Drawing.Size(70, 32);
            this.E0Val.Text = "0";
            this.E0Val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            this.toolStripStatusLabel4.Size = new System.Drawing.Size(84, 32);
            this.toolStripStatusLabel4.Text = "Touch:";
            // 
            // Touch0Val
            // 
            this.Touch0Val.AutoSize = false;
            this.Touch0Val.Name = "Touch0Val";
            this.Touch0Val.Size = new System.Drawing.Size(70, 32);
            // 
            // lblState
            // 
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(89, 32);
            this.lblState.Text = "STATE: ";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnAbort
            // 
            this.btnAbort.BackColor = System.Drawing.Color.Red;
            this.btnAbort.Location = new System.Drawing.Point(292, 317);
            this.btnAbort.Margin = new System.Windows.Forms.Padding(6);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(256, 87);
            this.btnAbort.TabIndex = 36;
            this.btnAbort.Text = "ABORT";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // btnAutoBedLevel
            // 
            this.btnAutoBedLevel.Location = new System.Drawing.Point(24, 219);
            this.btnAutoBedLevel.Margin = new System.Windows.Forms.Padding(6);
            this.btnAutoBedLevel.Name = "btnAutoBedLevel";
            this.btnAutoBedLevel.Size = new System.Drawing.Size(256, 87);
            this.btnAutoBedLevel.TabIndex = 37;
            this.btnAutoBedLevel.Text = "AutoBedLevel";
            this.btnAutoBedLevel.UseVisualStyleBackColor = true;
            this.btnAutoBedLevel.Click += new System.EventHandler(this.btnAutoBedLevel_Click);
            // 
            // lblRetract
            // 
            this.lblRetract.AutoSize = true;
            this.lblRetract.Location = new System.Drawing.Point(1214, 127);
            this.lblRetract.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRetract.Name = "lblRetract";
            this.lblRetract.Size = new System.Drawing.Size(81, 25);
            this.lblRetract.TabIndex = 38;
            this.lblRetract.Text = "Retract";
            // 
            // btnRetract
            // 
            this.btnRetract.Image = global::Essentium3D.AgitoHMIPrintProcess.Properties.Resources.up;
            this.btnRetract.Location = new System.Drawing.Point(1196, 158);
            this.btnRetract.Margin = new System.Windows.Forms.Padding(6);
            this.btnRetract.Name = "btnRetract";
            this.btnRetract.Size = new System.Drawing.Size(122, 94);
            this.btnRetract.TabIndex = 39;
            this.btnRetract.UseVisualStyleBackColor = true;
            this.btnRetract.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseDown);
            this.btnRetract.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRetract_MouseUp);
            // 
            // btnExtrude
            // 
            this.btnExtrude.Image = global::Essentium3D.AgitoHMIPrintProcess.Properties.Resources.down;
            this.btnExtrude.Location = new System.Drawing.Point(1358, 158);
            this.btnExtrude.Margin = new System.Windows.Forms.Padding(6);
            this.btnExtrude.Name = "btnExtrude";
            this.btnExtrude.Size = new System.Drawing.Size(122, 94);
            this.btnExtrude.TabIndex = 40;
            this.btnExtrude.UseVisualStyleBackColor = true;
            this.btnExtrude.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseDown);
            this.btnExtrude.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnExtrude_MouseUp);
            // 
            // lblExtrude
            // 
            this.lblExtrude.AutoSize = true;
            this.lblExtrude.Location = new System.Drawing.Point(1376, 127);
            this.lblExtrude.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExtrude.Name = "lblExtrude";
            this.lblExtrude.Size = new System.Drawing.Size(86, 25);
            this.lblExtrude.TabIndex = 41;
            this.lblExtrude.Text = "Extrude";
            // 
            // lblExtrusionSpeed
            // 
            this.lblExtrusionSpeed.AutoSize = true;
            this.lblExtrusionSpeed.Location = new System.Drawing.Point(952, 158);
            this.lblExtrusionSpeed.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExtrusionSpeed.Name = "lblExtrusionSpeed";
            this.lblExtrusionSpeed.Size = new System.Drawing.Size(176, 25);
            this.lblExtrusionSpeed.TabIndex = 42;
            this.lblExtrusionSpeed.Text = "Extrusion Speed:";
            // 
            // extruderUpDown
            // 
            this.extruderUpDown.Location = new System.Drawing.Point(958, 194);
            this.extruderUpDown.Margin = new System.Windows.Forms.Padding(6);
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
            this.extruderUpDown.Size = new System.Drawing.Size(200, 31);
            this.extruderUpDown.TabIndex = 43;
            this.extruderUpDown.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnResetLimit
            // 
            this.btnResetLimit.Location = new System.Drawing.Point(1358, 465);
            this.btnResetLimit.Margin = new System.Windows.Forms.Padding(6);
            this.btnResetLimit.Name = "btnResetLimit";
            this.btnResetLimit.Size = new System.Drawing.Size(134, 44);
            this.btnResetLimit.TabIndex = 44;
            this.btnResetLimit.Text = "Reset Limit";
            this.btnResetLimit.UseVisualStyleBackColor = true;
            this.btnResetLimit.Click += new System.EventHandler(this.btnResetLimit_Click);
            // 
            // ImageDumpButton
            // 
            this.ImageDumpButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImageDumpButton.Location = new System.Drawing.Point(24, 488);
            this.ImageDumpButton.Margin = new System.Windows.Forms.Padding(4);
            this.ImageDumpButton.Name = "ImageDumpButton";
            this.ImageDumpButton.Size = new System.Drawing.Size(148, 35);
            this.ImageDumpButton.TabIndex = 45;
            this.ImageDumpButton.Text = "ImageDump";
            this.ImageDumpButton.UseVisualStyleBackColor = true;
            this.ImageDumpButton.Click += new System.EventHandler(this.ImageDumpButton_Click);
            // 
            // btnRecover
            // 
            this.btnRecover.Location = new System.Drawing.Point(24, 317);
            this.btnRecover.Margin = new System.Windows.Forms.Padding(6);
            this.btnRecover.Name = "btnRecover";
            this.btnRecover.Size = new System.Drawing.Size(256, 87);
            this.btnRecover.TabIndex = 46;
            this.btnRecover.Text = "Recover";
            this.btnRecover.UseVisualStyleBackColor = true;
            this.btnRecover.Click += new System.EventHandler(this.btnRecover_Click);
            // 
            // btnResetErrMsg
            // 
            this.btnResetErrMsg.Location = new System.Drawing.Point(604, 133);
            this.btnResetErrMsg.Margin = new System.Windows.Forms.Padding(6);
            this.btnResetErrMsg.Name = "btnResetErrMsg";
            this.btnResetErrMsg.Size = new System.Drawing.Size(250, 44);
            this.btnResetErrMsg.TabIndex = 47;
            this.btnResetErrMsg.Text = "Reset Latched AllStat";
            this.btnResetErrMsg.UseVisualStyleBackColor = true;
            this.btnResetErrMsg.Click += new System.EventHandler(this.btnResetErrMsg_Click);
            // 
            // btnUserProgReset
            // 
            this.btnUserProgReset.Location = new System.Drawing.Point(606, 188);
            this.btnUserProgReset.Margin = new System.Windows.Forms.Padding(6);
            this.btnUserProgReset.Name = "btnUserProgReset";
            this.btnUserProgReset.Size = new System.Drawing.Size(250, 44);
            this.btnUserProgReset.TabIndex = 48;
            this.btnUserProgReset.Text = "Reset User Programs";
            this.btnUserProgReset.UseVisualStyleBackColor = true;
            this.btnUserProgReset.Click += new System.EventHandler(this.btnUserProgReset_Click);
            // 
            // statusStripWorker
            // 
            this.statusStripWorker.WorkerReportsProgress = true;
            this.statusStripWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.MonProc);
            this.statusStripWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.updateStatusBar);
            // 
            // btnPausePrint
            // 
            this.btnPausePrint.Location = new System.Drawing.Point(1515, 23);
            this.btnPausePrint.Margin = new System.Windows.Forms.Padding(6);
            this.btnPausePrint.Name = "btnPausePrint";
            this.btnPausePrint.Size = new System.Drawing.Size(256, 87);
            this.btnPausePrint.TabIndex = 49;
            this.btnPausePrint.Text = "Pause";
            this.btnPausePrint.UseVisualStyleBackColor = true;
            this.btnPausePrint.Click += new System.EventHandler(this.btnPausePrint_Click);
            // 
            // btnResumePrint
            // 
            this.btnResumePrint.Location = new System.Drawing.Point(1515, 121);
            this.btnResumePrint.Margin = new System.Windows.Forms.Padding(6);
            this.btnResumePrint.Name = "btnResumePrint";
            this.btnResumePrint.Size = new System.Drawing.Size(256, 87);
            this.btnResumePrint.TabIndex = 50;
            this.btnResumePrint.Text = "Resume";
            this.btnResumePrint.UseVisualStyleBackColor = true;
            this.btnResumePrint.Click += new System.EventHandler(this.btnResumePrint_Click);
            // 
            // btnCancelPrint
            // 
            this.btnCancelPrint.Location = new System.Drawing.Point(1515, 219);
            this.btnCancelPrint.Margin = new System.Windows.Forms.Padding(6);
            this.btnCancelPrint.Name = "btnCancelPrint";
            this.btnCancelPrint.Size = new System.Drawing.Size(256, 87);
            this.btnCancelPrint.TabIndex = 51;
            this.btnCancelPrint.Text = "Cancel Print";
            this.btnCancelPrint.UseVisualStyleBackColor = true;
            this.btnCancelPrint.Click += new System.EventHandler(this.btn_CancelPrint_Click);
            // 
            // btnGoToReady
            // 
            this.btnGoToReady.Location = new System.Drawing.Point(1515, 362);
            this.btnGoToReady.Margin = new System.Windows.Forms.Padding(6);
            this.btnGoToReady.Name = "btnGoToReady";
            this.btnGoToReady.Size = new System.Drawing.Size(256, 87);
            this.btnGoToReady.TabIndex = 52;
            this.btnGoToReady.Text = "Go To Ready";
            this.btnGoToReady.UseMnemonic = false;
            this.btnGoToReady.UseVisualStyleBackColor = true;
            this.btnGoToReady.Click += new System.EventHandler(this.btnGoToReady_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1994, 979);
            this.Controls.Add(this.btnGoToReady);
            this.Controls.Add(this.btnCancelPrint);
            this.Controls.Add(this.btnResumePrint);
            this.Controls.Add(this.btnPausePrint);
            this.Controls.Add(this.btnUserProgReset);
            this.Controls.Add(this.btnResetErrMsg);
            this.Controls.Add(this.btnRecover);
            this.Controls.Add(this.ImageDumpButton);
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
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Agito HMI";
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDoubleClick);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HozzleSetTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToolheadXLimit)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).EndInit();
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
        private System.Windows.Forms.Button ImageDumpButton;
        private System.Windows.Forms.Button btnRecover;
        private System.Windows.Forms.Button btnResetErrMsg;
        private System.Windows.Forms.ToolStripStatusLabel lblState;
        private System.Windows.Forms.ToolStripStatusLabel lblPrintStatus;
        private System.Windows.Forms.Button btnUserProgReset;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel E1Val;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel E0Val;
        private System.ComponentModel.BackgroundWorker statusStripWorker;
        private System.Windows.Forms.ToolStripStatusLabel Touch0Val;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel Touch1Val;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
        private System.Windows.Forms.Button btnPausePrint;
        private System.Windows.Forms.Button btnResumePrint;
        private System.Windows.Forms.Button btnCancelPrint;
        private System.Windows.Forms.Button btnGoToReady;
    }
}

