using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Essentium3D.Support.Forms.Extensions
{
    public static class ControlExtensions
    {

        public static SplitContainer Format(this SplitContainer container, int width, Color color)
        {
            // Work around for poor split container support in winforms. 

            var originalColor = container.Panel1.BackColor;
            var dummyColor = Color.Yellow;

            container.Panel1.BackColor = dummyColor;
            container.Panel2.BackColor = dummyColor;
            container.BackColor = color;
            container.SplitterWidth = width;
            container.Panel1.BackColor = originalColor;
            container.Panel2.BackColor = originalColor;

            return container;
        }

        /// <summary>
        /// Returns a list of all controls
        /// </summary>
        public static List<Control> ToList(this Control.ControlCollection collection, bool deep)
        {
            var list = new List<Control>() { collection.Owner };

            foreach (var control in collection.Cast<Control>())
            {
                if (deep)
                {
                    list.AddRange(control.Controls.ToList(deep));

                    continue;
                }

                list.Add(control);
            }

            return list;
        }

        public static RichTextBox Append(this RichTextBox richTextBox, string text)
        {
            richTextBox.TryInvoke(() =>
            {
                richTextBox.AppendText(text);
                richTextBox.ScrollToEnd();
            });

            return richTextBox;
        }

        public static TextBox Append(this TextBox textBox, string text)
        {
            textBox.TryInvoke(() =>
            {
                textBox.AppendText(text);
                textBox.ScrollToEnd();
            });

            return textBox;
        }

        public static RichTextBox ScrollToEnd(this RichTextBox richTextBox)
        {
            richTextBox.TryInvoke(() =>
            {
                richTextBox.SelectionStart = richTextBox.Text.Length;
                richTextBox.ScrollToCaret();
            });

            return richTextBox;
        }

        public static TextBox ScrollToEnd(this TextBox textBox)
        {
            textBox.TryInvoke(() =>
            {
                textBox.SelectionStart = textBox.Text.Length;
                textBox.ScrollToCaret();
            });

            return textBox;
        }

        public static bool TryInvoke(this Control control, Action action)
        {
            try
            {
                if (control.InvokeRequired)
                {
                    control.Invoke(action);

                    return true;
                }

                action();

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
