using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Juncos.Controllers;
using Juncos.Models;
using Juncos.Views;

namespace Juncos
{
    public partial class frmLogin : Form
    {
        User oUser = new User();
        UserController oUserController = new UserController();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Ingrese usuario y contraseña.");
                return;
            }

            User oUser = oUserController.Login(usuario, password);

            if (oUser != null)
            {

                Session.CurrentUser = oUser;

                this.Hide(); 
                frmMenu frmMenu = new frmMenu(oUser);
                frmMenu.ShowDialog();
                this.Close(); 
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsuario.Focus();
            }
        }
    }
}
