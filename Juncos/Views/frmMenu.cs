using Juncos.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Juncos.Views
{
    public partial class frmMenu : Form
    {
        public frmMenu(User oUser)
        {
            InitializeComponent();
        }

        private void subArticulos_Click(object sender, EventArgs e)
        {
            frmArticle frm = new frmArticle();
            frm.MdiParent = this;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            frm.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Form frm2 = (Form)this.ActiveMdiChild;
            if (frm2 == null)
            {
                this.Close();
            }
            else
            {
                frm2.Close();
            }
        }
    }
}
