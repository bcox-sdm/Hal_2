using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Essentium3D.AgitoHMI
{
    public partial class Help : Form
    {
        private static string _file = $@"c:\Essentium\Agito240Hmi_Readme.cs";

        public Help()
        {
            InitializeComponent();

            richTextBox1.Enabled = false;
        }

        private void Help_Load(object sender, EventArgs e)
        {
            if (File.Exists(_file))
            {
                var text = File.ReadAllText(_file);

                if (text.Length > 0)
                {
                    richTextBox1.Text = text;
                }
            }
        }

        protected override void OnShown(EventArgs e)
        {
            TopLevel = true;
            TopMost = true;

            BringToFront();

            base.OnShown(e);
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            var directory = Path.GetDirectoryName(_file);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_file, richTextBox1.Text);

            MessageBox.Show($"Saved to: {_file}", "Success!", MessageBoxButtons.OK);

            richTextBox1.Enabled = false;
        }

        private void buttonRead_Click(object sender, EventArgs e)
        {
            Help_Load(this, new EventArgs());
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            richTextBox1.Enabled = true;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (File.Exists(_file))
            {
                File.Delete(_file);
             
                richTextBox1.Clear();
            }
        }
    }
}
