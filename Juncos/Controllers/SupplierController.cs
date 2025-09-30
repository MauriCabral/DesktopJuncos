using Juncos.Dto;
using Juncos.Models;
using Juncos.Services;
using Juncos.Services.ServiceImplementation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Controllers
{
    public class SupplierController
    {
        private readonly ISupplierService _supplierService;

        public SupplierController()
        {
            _supplierService = new SupplierServiceImpl();
        }

        public int createdSupplier(Supplier oSupplier)
        {
            return _supplierService.createdSupplier(oSupplier);
        }

        public DataSet getAllSuppliers(string accountNumber, string name)
        {
            return _supplierService.getAllSuppliers(accountNumber, name);
        }

        public SupplierDto supplierSearch(int supplierID)
        {
            return _supplierService.supplierSearch(supplierID);
        }

        public int deleteSupplier(int supplierId)
        {
            return _supplierService.deleteSupplier(supplierId);
        }
    }
}
