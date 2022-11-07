using Essentium3D.Support.Forms.Extensions;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essentium3D.Support.Forms.Controls
{
    public class TransparentPanel : Panel
    {
        private static readonly int WS_EX_TRANSPARENT = 0x00000020;

        protected override CreateParams CreateParams
        {
            get
            {
                var parameters = base.CreateParams;

                parameters.ExStyle |= WS_EX_TRANSPARENT;

                return parameters;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // base.OnPaintBackground(e);
        }

        public static TransparentPanel FromPanel(Control control)
        {
            var parent = control.Parent;
            var panel = new TransparentPanel()
            {
                Location = control.Location,
                Size = control.Size,
                Tag = control.Tag,
            };

            foreach (var c in control.Controls.ToList(false))
            {
                if (c == control)
                {
                    continue;
                }

                c.Parent = panel;

                panel.Controls.Add(c);
            }

            parent.Controls.Remove(control);
            parent.Controls.Add(panel);

            return panel;
        }
    }
}
