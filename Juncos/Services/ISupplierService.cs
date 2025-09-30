using Juncos.Dto;
using Juncos.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Services
{
    public interface ISupplierService
    {
        int createdSupplier(Supplier oSupplier);
        int deleteSupplier(int supplierId);
        DataSet getAllSuppliers(string accountNumber, string name);
        SupplierDto supplierSearch(int supplierID);
    }
}
