using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Dto
{
    public class SupplierDto
    {
        public int SupplierID { get; set; }
        public string AccountNumber { get; set; }

        public string SupplierName { get; set; }
        public string Alias { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string PhoneNumbers { get; set; }
        public string BankDetails { get; set; }
        public int? IvaID { get; set; }
        public string DGR { get; set; }
        public string CUIT { get; set; }
        public string DNI { get; set; }
        public string Rubro { get; set; }
        public string Reference { get; set; }
        public bool Active { get; set; }
        public int CreatedUserID { get; set; }
        public DateTime DateCreated { get; set; }
        public int? UpdateUserID { get; set; }
        public DateTime? DateUpdated { get; set; }
        public string CreatedUserName { get; set; } 
        public string UpdateUserName { get; set; }

        public SupplierDto() { }
        public SupplierDto(int supplierID, string accountNumber, string supplierName, string alias, string email, string address, string phoneNumbers, string bankDetails, int ivaID, string dgr, string cuit, string dni, string rubro, string reference, bool active, int createdUserID, DateTime dateCreated, int? updateUserID, DateTime? dateUpdated, string createdUserName, string updateUserName)
        {
            SupplierID = supplierID;
            AccountNumber = accountNumber;
            SupplierName = supplierName;
            Alias = alias;
            Email = email;
            Address = address;
            PhoneNumbers = phoneNumbers;
            BankDetails = bankDetails;
            IvaID = ivaID;
            DGR = dgr;
            CUIT = cuit;
            DNI = dni;
            Rubro = rubro;
            Reference = reference;
            Active = active;
            CreatedUserID = createdUserID;
            DateCreated = dateCreated;
            UpdateUserID = updateUserID;
            DateUpdated = dateUpdated;
            CreatedUserName = createdUserName;
            UpdateUserName = updateUserName;
        }
    }
}
