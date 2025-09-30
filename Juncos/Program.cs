using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Juncos
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }

        /*static void ApplyTextBoxStyle()
        {
            foreach (Form form in Application.OpenForms)
            {
                SetTextBoxStyle(form);
            }
        }

        static void SetTextBoxStyle(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox txt)
                {
                    txt.Multiline = true;
                    txt.Height = 25;  
                    txt.Font = new Font("Segoe UI", 12);
                }

                if (ctrl.HasChildren)
                    SetTextBoxStyle(ctrl);
            }
        }*/
    }
}
