using Juncos.Controllers;
using Juncos.Dto;
using Juncos.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Juncos.Views
{
    public partial class frmArticle : Form
    {
        ArticleController articleController = new ArticleController();
        Article oArticle = new Article();
        ArticleDto oArticleDto = new ArticleDto();

        private readonly ComboController _comboController = new ComboController();

        public bool newO, edit, consult, update;

        public frmArticle()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmArticle_Load(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            newO = false;
            edit = false;
            consult = false;
            update = false;

            startButtons();
            startControls();
            loadCombo();
            ClearAllControls();
            loadGridViewArticles("", "");
        }

        private void loadCombo()
        {
            _comboController.LoadSuppliersCombo(cboSupplier);
        }

        private void ClearAllControls()
        {
            txtCode.Text = "";
            txtDescription.Text = "";
            txtNewCode.Text = "";
            txtNewDescription.Text = "";
            txtNewCost.Text = "0.00";
            txtNewPrice.Text = "0.00";
            chkActive.Checked = true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Length > 0 || txtDescription.Text.Length > 0)
            {
                loadGridViewArticles(txtCode.Text.Trim(), txtDescription.Text.Trim());
            }
            else
            {
                loadGridViewArticles("", "");
            }
        }

        private void startButtons()
        {
            btnNew.Enabled = false;
            btnClean.Enabled = true; 
            btnSave.Enabled = false;
            btnSearch.Enabled = false;
            btnDelete.Enabled = false;
            btnEdit.Enabled = false;
            gbNew.Enabled = false;

            if (newO)
            {
                btnSave.Enabled = true;
                gbNew.Enabled = true;
            }
            else if (edit)
            {
                btnSave.Enabled = true;
                gbNew.Enabled = true;
            }
            else if (consult)
            {
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
            }
            else
            {
                btnNew.Enabled = true;
                btnSearch.Enabled = true;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            newO = true;
            edit = false;
            consult = false;
            update = false;
            oArticle = new Article(); 
            startButtons();
            startControls();
            ClearGroupBox();
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            ResetForm();
            txtCode.Focus();
            txtCode.SelectAll();
        }

        private void ClearGroupBox()
        {
            txtNewCode.Text = "";
            txtNewDescription.Text = "";
            txtNewCost.Text = "0.00";
            txtNewPrice.Text = "0.00";
            chkActive.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                if (newO)
                {
                    oArticle = new Article();
                    loadArticle();
                    if (articleController.createdArticle(this.oArticle) > 0)
                    {
                        MessageBox.Show("Artículo creado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
                else if (edit || update)
                {
                    loadArticle();
                    if (articleController.createdArticle(this.oArticle) > 0)
                    {
                        MessageBox.Show("Artículo actualizado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtNewCode.Text))
            {
                MessageBox.Show("El código es requerido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNewDescription.Text))
            {
                MessageBox.Show("La descripción es requerida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewDescription.Focus();
                return false;
            }

            if (!decimal.TryParse(txtNewCost.Text, out decimal cost) || cost < 0)
            {
                MessageBox.Show("El costo debe ser un valor numérico válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewCost.Focus();
                return false;
            }

            if (!decimal.TryParse(txtNewPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("El precio debe ser un valor numérico válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewPrice.Focus();
                return false;
            }

            return true;
        }

        private void startControls()
        {
            chkActive.Visible = true;
            lblDateCreated.Visible = false;
            lblUserCreated.Visible = false;
            txtDateCreated.Visible = false;
            txtUserCreated.Visible = false;

            if (newO || edit)
            {
                txtCode.Enabled = false;
                txtDescription.Enabled = false;
                gbNew.Enabled = true;

                if (newO)
                {
                    chkActive.Visible = false;
                }
                else
                {
                    chkActive.Visible = true; 
                }
                if (edit)
                {
                    lblDateCreated.Visible = true;
                    lblUserCreated.Visible = true;
                    txtDateCreated.Visible = true;
                    txtUserCreated.Visible = true;

                    lblDateCreated.Enabled = false;
                    lblUserCreated.Enabled = false;
                    txtDateCreated.Enabled = false;
                    txtUserCreated.Enabled = false;
                }
            }
            else if (consult)
            {
                txtCode.Enabled = false;
                txtDescription.Enabled = false;
                gbNew.Enabled = false;
            }
            else
            {
                txtCode.Enabled = true;
                txtDescription.Enabled = true;
                txtCode.BackColor = Color.White;
                txtDescription.BackColor = Color.White;
                gbNew.Enabled = false;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvArticles.SelectedRows.Count > 0 && consult)
            {
                int articleId = Convert.ToInt32(dgvArticles.SelectedRows[0].Cells["ARTICLEID"].Value);
                oArticleDto = articleController.articleSearch(articleId);
                if (oArticle != null)
                {
                    edit = true;
                    consult = false;
                    newO = false;
                    update = false;
                    startButtons();
                    startControls();
                    loadArticleToControls();
                }
            }
        }

        private void dgvArticles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !newO) //&& !edit)
            {
                int articleId = Convert.ToInt32(dgvArticles.Rows[e.RowIndex].Cells["ARTICLEID"].Value);
                oArticleDto = articleController.articleSearch(articleId);
                if (oArticle != null)
                {
                    edit = true;
                    consult = false;
                    newO = false;
                    update = false;
                    startButtons();
                    startControls();
                    loadArticleToControls();
                }
            }
        }

        private void dgvArticles_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !newO && !edit)
            {
                consult = true;
                edit = false;
                newO = false;
                update = false;
                startButtons();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvArticles.SelectedRows.Count > 0 && consult)
            {
                if (MessageBox.Show("¿Estás seguro que deseas eliminar este artículo?", "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int articleId = Convert.ToInt32(dgvArticles.SelectedRows[0].Cells["ARTICLEID"].Value);
                    if (articleController.deleteArticle(articleId) == 1)
                    { 
                        MessageBox.Show("Artículo eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
            }
        }

        private void btnSupplierSearch_Click(object sender, EventArgs e)
        {
            frmSupplier frmSupplier = new frmSupplier();
            frmSupplier.consult = true;
            frmSupplier.fromArticle = true;
            frmSupplier.MdiParent = this.MdiParent;
            frmSupplier.FormBorderStyle = FormBorderStyle.None;
            frmSupplier.Dock = DockStyle.Fill;
            frmSupplier.FormClosed += (s, args) =>
            {
                if (frmSupplier.DialogResult == DialogResult.OK)
                {
                    cboSupplier.SelectedValue = frmSupplier.lSupplierID;
                }
            };

            frmSupplier.Show();
        }

        private void loadArticleToControls()
        {
            if (oArticleDto != null) 
            {
                txtNewCode.Text = oArticleDto.Code;
                txtNewDescription.Text = oArticleDto.Description;
                txtNewCost.Text = oArticleDto.Cost.ToString("0.00");
                txtNewPrice.Text = oArticleDto.Price.ToString("0.00");
                cboSupplier.SelectedValue = oArticleDto.SupplierID ?? -1;
                chkActive.Checked = oArticleDto.Active;
                txtDateCreated.Text = oArticleDto.DateCreated.ToString("dd/MM/yyyy HH:mm");
                txtUserCreated.Text = oArticleDto.CreatedUserName;
            }
        }

        private void loadArticle()
        {
            if (edit || update)
            {
                oArticle.Code = txtNewCode.Text.Trim();
                oArticle.Description = txtNewDescription.Text.Trim();
                oArticle.SupplierID = null;
                oArticle.Cost = Decimal.Parse(txtNewCost.Text.Trim());
                oArticle.Price = Decimal.Parse(txtNewPrice.Text.Trim());
                oArticle.Active = chkActive.Checked;
                oArticle.SupplierID = (int)cboSupplier.SelectedValue;
            }
            else if (newO)
            {
                oArticle.ArticleID = 0;
                oArticle.Code = txtNewCode.Text.Trim();
                oArticle.Description = txtNewDescription.Text.Trim();
                oArticle.SupplierID = null;
                oArticle.Cost = Decimal.Parse(txtNewCost.Text.Trim());
                oArticle.Price = Decimal.Parse(txtNewPrice.Text.Trim());
                oArticle.Active = true;
                oArticle.SupplierID = (int)cboSupplier.SelectedValue;
                oArticle.CreatedUserID = Session.CurrentUser.UserID;
            }
        }

        private void loadGridViewArticles(string code, string description)
        {
            dgvArticles.DataSource = null;

            DataSet dsArticles = articleController.getAllArticles(code, description);

            if (dsArticles != null && dsArticles.Tables.Count > 0 && dsArticles.Tables[0].Rows.Count > 0)
            {
                dgvArticles.DataSource = dsArticles.Tables[0];

                if (dgvArticles.Columns.Contains("ARTICLEID"))
                    dgvArticles.Columns["ARTICLEID"].Visible = false;

                if (dgvArticles.Columns.Contains("CODE"))
                {
                    dgvArticles.Columns["CODE"].HeaderText = "Código";
                    dgvArticles.Columns["CODE"].Width = 50;
                }

                if (dgvArticles.Columns.Contains("DESCRIPTION"))
                {
                    dgvArticles.Columns["DESCRIPTION"].HeaderText = "Descripción";
                    dgvArticles.Columns["DESCRIPTION"].Width = 250;
                }

                dgvArticles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvArticles.MultiSelect = false;
                dgvArticles.AllowUserToAddRows = false;
                dgvArticles.AllowUserToDeleteRows = false;
                dgvArticles.ReadOnly = true;

                dgvArticles.RowHeadersVisible = false;
                dgvArticles.RowsDefaultCellStyle.BackColor = Color.White;
                dgvArticles.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

                dgvArticles.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                dgvArticles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            }
            else
            {
                dgvArticles.DataSource = null;
            }

            dgvArticles.ClearSelection();
        }
    }
}