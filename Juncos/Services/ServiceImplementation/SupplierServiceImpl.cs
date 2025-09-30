using Juncos.Dto;
using Juncos.Models;
using Juncos.Respositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Services.ServiceImplementation
{
    public class SupplierServiceImpl : ISupplierService
    {
        private readonly SupplierRepository _supplierRepository;
        public SupplierServiceImpl()
        {
            _supplierRepository = new SupplierRepository();
        }
        public int createdSupplier(Supplier oSupplier)
        {
            return _supplierRepository.updateSupplier(oSupplier);
        }

        public DataSet getAllSuppliers(string accountNumber, string name)
        {
            DataSet ds = _supplierRepository.getAllSuppliers(accountNumber, name);
            return ds;
        }

        public SupplierDto supplierSearch(int supplierID)
        {
            return _supplierRepository.supplierSearch(supplierID);
        }

        public int deleteSupplier(int supplierID)
        {
            return _supplierRepository.deleteSupplier(supplierID);
        }
    }
}
