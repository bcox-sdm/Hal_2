using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Essentium3D.Agito.Domain.Utilities
{
    public class ConsoleRedirect : TextWriter
    {
        private Control TextBox;

        public ConsoleRedirect(Control textbox)
        {
            TextBox = textbox;
        }

        public override void Write(char value)
        {
            if (TextBox.InvokeRequired)
                TextBox.Invoke(new MethodInvoker(() => { Write(value); }));
            else
            {
                TextBox.Text += value;
            }
        }

        public override void Write(string value)
        {
            TextBox.Text += value;
        }

        public override Encoding Encoding
        {
            get { return Encoding.ASCII; }
        }
    }
}