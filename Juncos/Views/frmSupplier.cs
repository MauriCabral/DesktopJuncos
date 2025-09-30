using Juncos.Controllers;
using Juncos.Dto;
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
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace Juncos.Views
{
    public partial class frmSupplier : Form
    {
        Supplier oSupplier = new Supplier();
        SupplierDto oSupplierDto = new SupplierDto();
        SupplierController supplierControler = new SupplierController();

        private readonly ComboController _comboController = new ComboController();

        public bool newO, edit, consult, update;

        public bool fromArticle = false;

        public int lSupplierID;

        public frmSupplier()
        {
            InitializeComponent();
        }

        private void frmSupplier_Load(object sender, EventArgs e)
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
            loadGridViewSuppliers("", "");
        }

        private void loadGridViewSuppliers(string accountNumber, string name)
        {
            dgvSuppliers.DataSource = null;

            DataSet dsSuppliers = supplierControler.getAllSuppliers(accountNumber, name);

            if (dsSuppliers != null && dsSuppliers.Tables.Count > 0 && dsSuppliers.Tables[0].Rows.Count > 0)
            {
                dgvSuppliers.DataSource = dsSuppliers.Tables[0];

                if (dgvSuppliers.Columns.Contains("SUPPLIERID"))
                    dgvSuppliers.Columns["SUPPLIERID"].Visible = false;

                if (dgvSuppliers.Columns.Contains("ACCOUNTNUMBER"))
                {
                    dgvSuppliers.Columns["ACCOUNTNUMBER"].HeaderText = "Cuenta";
                    dgvSuppliers.Columns["ACCOUNTNUMBER"].Width = 100;
                }

                if (dgvSuppliers.Columns.Contains("SUPPLIERNAME"))
                {
                    dgvSuppliers.Columns["SUPPLIERNAME"].HeaderText = "Proveedor";
                    dgvSuppliers.Columns["SUPPLIERNAME"].Width = 200;
                }

                if (dgvSuppliers.Columns.Contains("ALIAS"))
                {
                    dgvSuppliers.Columns["ALIAS"].HeaderText = "Alias";
                    dgvSuppliers.Columns["ALIAS"].Width = 150;
                }

                dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSuppliers.MultiSelect = false;
                dgvSuppliers.AllowUserToAddRows = false;
                dgvSuppliers.AllowUserToDeleteRows = false;
                dgvSuppliers.ReadOnly = true;

                dgvSuppliers.RowHeadersVisible = false;
                dgvSuppliers.RowsDefaultCellStyle.BackColor = Color.White;
                dgvSuppliers.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

                dgvSuppliers.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                dgvSuppliers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            }
            else
            {
                dgvSuppliers.DataSource = null;
            }

            dgvSuppliers.ClearSelection();
        }

        private void loadCombo()
        {
            _comboController.LoadIvaCombo(cboIva);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            newO = true;
            edit = false;
            consult = false;
            update = false;
            oSupplier = new Supplier();
            startButtons();
            startControls();
            ClearGroupBox();
        }

        private void ClearGroupBox()
        {
            txtNumberAccount.Text = "";
            txtSupplierName.Text = "";
            txtNewNumberAccount.Text = "";
            txtNewSupplierName.Text = "";
            txtAddress.Text = "";
            txtAlias.Text = "";
            chkActive.Checked = true;
            txtCuit.Text = "";
            txtDgr.Text = "";
            txtDni.Text = "";
            txtEmail.Text = "";
            txtReference.Text = "";
            txtBankDetails.Text = "";
            txtPhoneNumbers.Text = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                if (newO)
                {
                    oSupplier = new Supplier();
                    loadSupplier();
                    if (supplierControler.createdSupplier(this.oSupplier) > 0)
                    {
                        MessageBox.Show("Proveedor creado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
                else if (edit || update)
                {
                    loadSupplier();
                    if (supplierControler.createdSupplier(this.oSupplier) > 0)
                    {
                        MessageBox.Show("Proveedor actualizado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
            }
        }

        private void loadSupplier()
        {
            if (edit || update)
            {
                oSupplier.AccountNumber = txtNewNumberAccount.Text.Trim();
                oSupplier.SupplierName = txtSupplierName.Text.Trim();
                oSupplier.Alias = txtAlias.Text.Trim();
                oSupplier.Email = txtEmail.Text.Trim();
                oSupplier.Address = txtAddress.Text.Trim();
                oSupplier.PhoneNumbers = txtPhoneNumbers.Text.Trim();
                oSupplier.BankDetails = txtBankDetails.Text.Trim();
                oSupplier.IvaID = Convert.ToInt32(cboIva.SelectedValue);
                oSupplier.DGR = txtDgr.Text.Trim();
                oSupplier.CUIT = txtCuit.Text.Trim();
                oSupplier.DNI = txtDni.Text.Trim();
                oSupplier.Rubro = cboRubro.SelectedText;
                oSupplier.Reference = txtReference.Text.Trim();
                oSupplier.Active = chkActive.Checked;
            }
            else if (newO)
            {
                oSupplier.SupplierID = 0;
                oSupplier.AccountNumber = txtNewNumberAccount.Text.Trim();
                oSupplier.SupplierName = txtNewSupplierName.Text.Trim();
                oSupplier.Alias = txtAlias.Text.Trim();
                oSupplier.Email = txtEmail.Text.Trim();
                oSupplier.Address = txtAddress.Text.Trim();
                oSupplier.PhoneNumbers = txtPhoneNumbers.Text.Trim();
                oSupplier.BankDetails = txtBankDetails.Text.Trim();
                oSupplier.IvaID = Convert.ToInt32(cboIva.SelectedValue);
                oSupplier.DGR = txtDgr.Text.Trim();
                oSupplier.CUIT = txtCuit.Text.Trim();
                oSupplier.DNI = txtDni.Text.Trim();
                oSupplier.Rubro = cboRubro.SelectedText;
                oSupplier.Reference = txtReference.Text.Trim();
                oSupplier.Active = true;
                oSupplier.CreatedUserID = Session.CurrentUser.UserID;
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtNewNumberAccount.Text))
            {
                MessageBox.Show("El Numero de cuenta es requerido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewNumberAccount.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNewSupplierName.Text))
            {
                MessageBox.Show("El nombre del proveedor es requerida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewSupplierName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAlias.Text))
            {
                MessageBox.Show("El alias es requerida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAlias.Focus();
                return false;
            }
            
            /*if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("El email es requerida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("La direccion es requerida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAddress.Focus();
                return false;
            }*/

            //seguir con el resto

            /*if (!decimal.TryParse(txtAlias.Text, out decimal cost) || cost < 0)
            {
                MessageBox.Show("El costo debe ser un valor numérico válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAlias.Focus();
                return false;
            }

            if (!decimal.TryParse(txtNewPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("El precio debe ser un valor numérico válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewPrice.Focus();
                return false;
            }*/

            return true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtNumberAccount.Text.Length > 0 || txtSupplierName.Text.Length > 0)
            {
                loadGridViewSuppliers(txtNumberAccount.Text.Trim(), txtSupplierName.Text.Trim());
            }
            else
            {
                loadGridViewSuppliers("", "");
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            ResetForm();
            txtNumberAccount.Focus();
            txtNumberAccount.SelectAll();
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (fromArticle)
            {
                btnAccept.Visible = true;
            }
            else if (e.RowIndex >= 0 && !newO && !edit)
            {
                consult = true;
                edit = false;
                newO = false;
                update = false;
                startButtons();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count > 0 && consult)
            {
                int supplierId = Convert.ToInt32(dgvSuppliers.SelectedRows[0].Cells["SUPPLIERID"].Value);
                oSupplierDto = supplierControler.supplierSearch(supplierId);
                if (oSupplier != null)
                {
                    edit = true;
                    consult = false;
                    newO = false;
                    update = false;
                    startButtons();
                    startControls();
                    loadSupplierToControls();
                }
            }
        }

        private void loadSupplierToControls()
        {
            if (oSupplierDto != null)
            {
                txtNumberAccount.Text = oSupplierDto.AccountNumber ?? "";
                txtSupplierName.Text = oSupplierDto.SupplierName ?? "";
                txtNewNumberAccount.Text = oSupplierDto.AccountNumber ?? "";
                txtNewSupplierName.Text = oSupplierDto.SupplierName ?? "";
                txtAddress.Text = oSupplierDto.Address ?? "";
                txtAlias.Text = oSupplierDto.Alias ?? "";
                chkActive.Checked = oSupplierDto.Active;
                txtCuit.Text = oSupplierDto.CUIT ?? "";
                txtDgr.Text = oSupplierDto.DGR ?? "";
                txtDni.Text = oSupplierDto.DNI ?? "";
                txtEmail.Text = oSupplierDto.Email ?? "";
                txtReference.Text = oSupplierDto.Reference ?? "";
                txtBankDetails.Text = oSupplierDto.BankDetails ?? "";
                txtPhoneNumbers.Text = oSupplierDto.PhoneNumbers ?? "";
                cboIva.SelectedValue = oSupplierDto.IvaID ?? -1;
                cboRubro.SelectedText = oSupplierDto.Rubro;
                txtDateCreated.Text = oSupplierDto.DateCreated.ToString("dd/MM/yyyy HH:mm");
                txtUserCreated.Text = oSupplierDto.CreatedUserName;
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count > 0)
            {
                lSupplierID = Convert.ToInt32(dgvSuppliers.SelectedRows[0].Cells["SUPPLIERID"].Value);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void dgvSuppliers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !newO) //&& !edit)
            {
                int articleId = Convert.ToInt32(dgvSuppliers.Rows[e.RowIndex].Cells["SUPPLIERID"].Value);
                oSupplierDto = supplierControler.supplierSearch(articleId);
                if (oSupplier != null)
                {
                    edit = true;
                    consult = false;
                    newO = false;
                    update = false;
                    startButtons();
                    startControls();
                    loadSupplierToControls();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count > 0 && consult)
            {
                if (MessageBox.Show("¿Estás seguro que deseas eliminar este proveedor?", "Confirmar eliminación",MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int supplierId = Convert.ToInt32(dgvSuppliers.SelectedRows[0].Cells["SUPPLIERID"].Value);
                    if (supplierControler.deleteSupplier(supplierId) == 1)
                    {
                        MessageBox.Show("Artículo eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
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
            btnAccept.Visible = false;

            lblDateCreated.Visible = false;
            lblUserCreated.Visible = false;
            txtDateCreated.Visible = false;
            txtUserCreated.Visible = false;

            if (newO)
            {
                btnSave.Enabled = true;
                gbNew.Enabled = true;
            }
            else if (edit)
            {
                btnSave.Enabled = true;
                gbNew.Enabled = true;

                lblDateCreated.Visible = true;
                lblUserCreated.Visible = true;
                txtDateCreated.Visible = true;
                txtUserCreated.Visible = true;

                lblDateCreated.Enabled = false;
                lblUserCreated.Enabled = false;
                txtDateCreated.Enabled = false;
                txtUserCreated.Enabled = false;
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

        private void startControls()
        {
            chkActive.Visible = true;

            if (newO || edit)
            {
                txtNumberAccount.Enabled = false;
                txtSupplierName.Enabled = false;
                gbNew.Enabled = true;

                if (newO)
                {
                    chkActive.Visible = false;
                }
                else
                {
                    chkActive.Visible = true;
                }
                cboRubro.SelectedIndex = 1;
            }
            else if (consult)
            {
                txtNumberAccount.Enabled = false;
                txtSupplierName.Enabled = false;
                gbNew.Enabled = false;
            }
            else
            {
                txtNumberAccount.Enabled = true;
                txtSupplierName.Enabled = true;
                txtNumberAccount.BackColor = Color.White;
                txtSupplierName.BackColor = Color.White;
                gbNew.Enabled = false;
            }
        }

        private void ClearAllControls()
        {
            txtNumberAccount.Text = "";
            txtSupplierName.Text = "";
            txtNewNumberAccount.Text = "";
            txtNewSupplierName.Text = "";
            txtAddress.Text = "";
            txtAlias.Text = "";
            chkActive.Checked = true;
            txtCuit.Text = "";
            txtDgr.Text = "";
            txtDni.Text = "";
            txtEmail.Text = "";
            txtReference.Text = "";
            txtBankDetails.Text = "";
            txtPhoneNumbers.Text = "";
            cboIva.SelectedIndex = 0;
            cboRubro.SelectedIndex = 0;
        }
    }
}
