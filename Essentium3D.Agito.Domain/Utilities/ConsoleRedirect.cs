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
                lock (TextBox)
                {
                    (TextBox as TextBox).AppendText(value.ToString());
                    (TextBox as TextBox).SelectionStart = TextBox.Text.Length;
                    (TextBox as TextBox).ScrollToCaret();
                }
            }
        }

        public override void Write(string value)
        {
            (TextBox as TextBox).AppendText(value);
        }

        public override Encoding Encoding
        {
            get { return Encoding.ASCII; }
        }
    }
}