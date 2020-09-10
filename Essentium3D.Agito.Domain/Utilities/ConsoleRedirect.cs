using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Essentium3D.Agito.Domain.Utilities
{
    public class ConsoleRedirect : TextWriter
    {
        private TextBox TextBox;

        public ConsoleRedirect(TextBox textbox)
        {
            TextBox = textbox;
        }

        public override void Write(string value)
        {
            if (TextBox.InvokeRequired)
                TextBox.Invoke(new MethodInvoker(() => { Write(value); }));
            else
            {
                TextBox.AppendText(value);
            }
        }

        public override Encoding Encoding
        {
            get { return Encoding.ASCII; }
        }
    }
}