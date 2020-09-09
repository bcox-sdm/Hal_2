namespace Essentium3D.AgitoHMI
{
    partial class ExtruderForm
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
            this.btnDown = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.extruderUpDown = new System.Windows.Forms.NumericUpDown();
            this.ToolheadDropdown = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDown
            // 
            this.btnDown.Image = global::Essentium3D.AgitoHMI.Properties.Resources.down;
            this.btnDown.Location = new System.Drawing.Point(64, 149);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(61, 49);
            this.btnDown.TabIndex = 1;
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnDown_MouseDown);
            this.btnDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnDown_MouseUp);
            // 
            // btnUp
            // 
            this.btnUp.Image = global::Essentium3D.AgitoHMI.Properties.Resources.up;
            this.btnUp.Location = new System.Drawing.Point(64, 68);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(61, 49);
            this.btnUp.TabIndex = 0;
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnUp_MouseDown);
            this.btnUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnUp_MouseUp);
            // 
            // extruderUpDown
            // 
            this.extruderUpDown.Location = new System.Drawing.Point(35, 123);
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
            this.extruderUpDown.Size = new System.Drawing.Size(120, 20);
            this.extruderUpDown.TabIndex = 2;
            this.extruderUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // ToolheadDropdown
            // 
            this.ToolheadDropdown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ToolheadDropdown.FormattingEnabled = true;
            this.ToolheadDropdown.Items.AddRange(new object[] {
            "Toolhead1",
            "Toolhead2"});
            this.ToolheadDropdown.Location = new System.Drawing.Point(34, 21);
            this.ToolheadDropdown.Name = "ToolheadDropdown";
            this.ToolheadDropdown.Size = new System.Drawing.Size(121, 21);
            this.ToolheadDropdown.TabIndex = 3;
            this.ToolheadDropdown.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // ExtruderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(195, 210);
            this.Controls.Add(this.ToolheadDropdown);
            this.Controls.Add(this.extruderUpDown);
            this.Controls.Add(this.btnDown);
            this.Controls.Add(this.btnUp);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ExtruderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Extruder";
            this.Load += new System.EventHandler(this.ExtruderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.extruderUpDown)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.NumericUpDown extruderUpDown;
        private System.Windows.Forms.ComboBox ToolheadDropdown;
    }
}