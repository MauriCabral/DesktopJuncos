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
        private FlowLayoutPanel pnlTabs;
        private const int MIN_TAB_WIDTH = 120;
        private const int MAX_TAB_WIDTH = 200;
        private const int TAB_HEIGHT = 32;

        public frmMenu(User oUser)
        {
            InitializeComponent();
            InitializeTabsSystem();
        }

        private void InitializeTabsSystem()
        {
            // Crear sistema de pestañas con estilo moderno
            pnlTabs = new FlowLayoutPanel();
            pnlTabs.Dock = DockStyle.Left;
            pnlTabs.Height = TAB_HEIGHT;
            pnlTabs.Location = new Point(5, 5);
            pnlTabs.AutoScroll = false;
            pnlTabs.WrapContents = false;
            pnlTabs.Visible = false;
            pnlTabs.BackColor = Color.FromArgb(240, 240, 240);

            // Calcular ancho dinámico basado en el espacio disponible
            UpdateTabsContainerWidth();

            panel1.Controls.Add(pnlTabs);
            pnlTabs.BringToFront();
        }

        private void UpdateTabsContainerWidth()
        {
            int availableWidth = panel1.Width - btnClose.Width - 30;
            pnlTabs.Width = Math.Max(availableWidth, MIN_TAB_WIDTH);
        }

        private void subArticulos_Click(object sender, EventArgs e)
        {
            OpenFormWithTab(new frmArticle(), "Artículos");
        }

        private void proveedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormWithTab(new frmSupplier(), "Proveedores");
        }

        private void OpenFormWithTab(Form form, string baseTitle)
        {
            // Generar título único
            string title = GenerateUniqueTitle(form, baseTitle);

            form.Text = title;
            form.MdiParent = this;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            // Crear pestaña
            Panel tabPanel = CreateTabPanel(form, title);
            pnlTabs.Controls.Add(tabPanel);
            pnlTabs.Visible = true;

            // Conectar evento FormClosed para remover la pestaña cuando se cierre el formulario
            form.FormClosed += (s, e) => RemoveTab(form);

            // Recalcular tamaños de pestañas
            UpdateTabSizes();

            // Traer al frente y activar
            pnlTabs.BringToFront();
            form.Show();
            HighlightActiveTab(form);
        }

        private string GenerateUniqueTitle(Form form, string baseTitle)
        {
            int instanceCount = this.MdiChildren
                .Count(f => f.GetType() == form.GetType() && !f.IsDisposed);

            return instanceCount == 0 ? baseTitle : $"{baseTitle} ({instanceCount + 1})";
        }

        private Panel CreateTabPanel(Form form, string title)
        {
            Panel panel = new Panel();
            panel.Size = new Size(MAX_TAB_WIDTH, TAB_HEIGHT);
            panel.BackColor = Color.FromArgb(230, 230, 230);
            panel.BorderStyle = BorderStyle.None;
            panel.Margin = new Padding(1, 3, 0, 0);
            panel.Tag = form;
            panel.Cursor = Cursors.Hand;

            // Título (click para activar) - con efecto hover
            Label lblTitle = new Label();
            lblTitle.Text = title.Trim();
            lblTitle.Location = new Point(8, 8);
            lblTitle.Size = new Size(MAX_TAB_WIDTH - 28, 16);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Cursor = Cursors.Hand;
            lblTitle.ForeColor = Color.FromArgb(64, 64, 64);
            lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblTitle.Click += (s, e) => ActivateForm(form);

            // Efecto hover para el label
            lblTitle.MouseEnter += (s, e) => {
                if (panel.Tag != this.ActiveMdiChild)
                    panel.BackColor = Color.FromArgb(220, 220, 220);
            };
            lblTitle.MouseLeave += (s, e) => {
                if (panel.Tag != this.ActiveMdiChild)
                    panel.BackColor = Color.FromArgb(230, 230, 230);
            };

            panel.Controls.Add(lblTitle);

            // Botón Cerrar (X) - con estilo moderno
            Button btnCloseTab = new Button();
            btnCloseTab.Text = "×";
            btnCloseTab.Size = new Size(22, 22);
            btnClose.TextAlign = ContentAlignment.MiddleCenter;
            btnCloseTab.Location = new Point(panel.Width - 25, 5);
            btnCloseTab.BackColor = Color.Transparent;
            btnCloseTab.FlatStyle = FlatStyle.Flat;
            btnCloseTab.FlatAppearance.BorderSize = 0;
            btnCloseTab.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 100, 100);
            btnCloseTab.Cursor = Cursors.Hand;
            btnCloseTab.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCloseTab.ForeColor = Color.FromArgb(120, 120, 120);
            btnCloseTab.Click += (s, e) =>
            {
                // Cerrar el formulario asociado a esta pestaña
                Form formToClose = panel.Tag as Form;
                if (formToClose != null && !formToClose.IsDisposed)
                {
                    formToClose.Close();
                }
            };

            // Efecto hover para el botón
            btnCloseTab.MouseEnter += (s, e) =>
            {
                btnCloseTab.ForeColor = Color.White;
                btnCloseTab.BackColor = Color.FromArgb(255, 100, 100);
            };
            btnCloseTab.MouseLeave += (s, e) =>
            {
                btnCloseTab.ForeColor = Color.FromArgb(120, 120, 120);
                btnCloseTab.BackColor = Color.Transparent;
            };

            panel.Controls.Add(btnCloseTab);

            // Efecto hover para el panel completo
            panel.MouseEnter += (s, e) => {
                if (panel.Tag != this.ActiveMdiChild)
                    panel.BackColor = Color.FromArgb(220, 220, 220);
            };
            panel.MouseLeave += (s, e) => {
                if (panel.Tag != this.ActiveMdiChild)
                    panel.BackColor = Color.FromArgb(230, 230, 230);
            };
            panel.Click += (s, e) => ActivateForm(form);

            return panel;
        }

        private void UpdateTabSizes()
        {
            if (pnlTabs.Controls.Count == 0) return;

            // Calcular ancho disponible
            int availableWidth = pnlTabs.Width - 10;
            int tabCount = pnlTabs.Controls.Count;

            // Calcular ancho por pestaña (mínimo MIN_TAB_WIDTH, máximo MAX_TAB_WIDTH)
            int calculatedWidth = availableWidth / tabCount;
            int finalWidth = Math.Max(MIN_TAB_WIDTH, Math.Min(MAX_TAB_WIDTH, calculatedWidth));

            // Aplicar nuevo tamaño a todas las pestañas
            foreach (Control control in pnlTabs.Controls)
            {
                if (control is Panel panel)
                {
                    panel.Width = finalWidth;

                    // Ajustar posición del botón cerrar
                    Button btnClose = panel.Controls.OfType<Button>().FirstOrDefault();
                    if (btnClose != null)
                    {
                        btnClose.Location = new Point(panel.Width - 25, 5);
                    }

                    // Ajustar tamaño del label
                    Label lblTitle = panel.Controls.OfType<Label>().FirstOrDefault();
                    if (lblTitle != null)
                    {
                        lblTitle.Width = panel.Width - 30;
                    }
                }
            }
        }

        private void ActivateForm(Form form)
        {
            if (form != null && !form.IsDisposed)
            {
                form.BringToFront();
                form.Focus();
                HighlightActiveTab(form);
            }
        }

        private void CloseForm(Form form)
        {
            form?.Close();
        }

        private void HighlightActiveTab(Form activeForm)
        {
            foreach (Control control in pnlTabs.Controls)
            {
                if (control is Panel panel)
                {
                    bool isActive = panel.Tag == activeForm;

                    if (isActive)
                    {
                        // Pestaña activa - estilo destacado
                        panel.BackColor = Color.FromArgb(0, 120, 215);
                        panel.BorderStyle = BorderStyle.None;

                        foreach (Control ctrl in panel.Controls)
                        {
                            if (ctrl is Label lbl)
                            {
                                lbl.ForeColor = Color.White;
                                lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                            }
                            else if (ctrl is Button btn)
                            {
                                btn.ForeColor = Color.White;
                                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 80, 80);
                            }
                        }
                    }
                    else
                    {
                        // Pestaña inactiva - estilo normal
                        panel.BackColor = Color.FromArgb(230, 230, 230);
                        panel.BorderStyle = BorderStyle.None;

                        foreach (Control ctrl in panel.Controls)
                        {
                            if (ctrl is Label lbl)
                            {
                                lbl.ForeColor = Color.FromArgb(64, 64, 64);
                                lbl.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                            }
                            else if (ctrl is Button btn)
                            {
                                btn.ForeColor = Color.FromArgb(120, 120, 120);
                                btn.BackColor = Color.Transparent;
                            }
                        }
                    }
                }
            }
        }

        private void UpdateTabsVisibility()
        {
            pnlTabs.Visible = pnlTabs.Controls.Count > 0;
            if (pnlTabs.Visible)
            {
                UpdateTabSizes();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Form activeForm = this.ActiveMdiChild;
            if (activeForm == null)
            {
                this.Close();
            }
            else
            {
                activeForm.Close();
            }
        }

        private void frmMenu_MdiChildActivate(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                HighlightActiveTab(this.ActiveMdiChild);
            }
        }

        // Redimensionar pestañas cuando cambia el tamaño del formulario
        private void frmMenu_Resize(object sender, EventArgs e)
        {
            UpdateTabsContainerWidth();
            UpdateTabSizes();
        }

        // Remover pestaña cuando se cierra formulario
        private void RemoveTab(Form form)
        {
            if (form == null) return;

            Panel tabToRemove = null;
            foreach (Control control in pnlTabs.Controls)
            {
                if (control is Panel panel && panel.Tag == form)
                {
                    tabToRemove = panel;
                    break;
                }
            }

            if (tabToRemove != null)
            {
                pnlTabs.Controls.Remove(tabToRemove);
                tabToRemove.Dispose();
                UpdateTabsVisibility();
                UpdateTabSizes();
            }
        }

        private void comprasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenFormWithTab(new frmPurchase(), "Compras");
        }
    }
}