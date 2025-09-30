using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Juncos.Respositories;


namespace Juncos.Controllers
{
    public class ComboController
    {
        private readonly ComboRepository _repository;

        public ComboController()
        {
            _repository = new ComboRepository();
        }

        public void LoadIvaCombo(ComboBox combo)
        {
            DataTable dt = _repository.GetIvaCombo();

            DataRow emptyRow = dt.NewRow();
            emptyRow["IvaID"] = 0;
            emptyRow["Name"] = "";
            dt.Rows.InsertAt(emptyRow, 0);

            combo.DataSource = dt;
            combo.DisplayMember = "Name";  
            combo.ValueMember = "IvaID";   
            combo.SelectedIndex = 0;   
        }

        public void LoadSuppliersCombo(ComboBox cboSupplier)
        {
            DataTable dt = _repository.GetSuppliersCombo();

            DataRow emptyRow = dt.NewRow();
            emptyRow["SupplierID"] = 0;
            emptyRow["SupplierName"] = "";
            dt.Rows.InsertAt(emptyRow, 0);

            cboSupplier.DataSource = dt;
            cboSupplier.DisplayMember = "SupplierName";
            cboSupplier.ValueMember = "SupplierID";
            cboSupplier.SelectedIndex = 0;
        }
    }
}
