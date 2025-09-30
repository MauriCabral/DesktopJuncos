using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Dto
{
    public class ArticleDto
    {
        public int ArticleID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int? SupplierID { get; set; }
        public Decimal Cost { get; set; }
        public Decimal Price { get; set; }
        public bool Active { get; set; }
        public int CreatedUserID { get; set; }
        public DateTime DateCreated { get; set; }
        public int? UpdateUserID { get; set; }
        public DateTime? DateUpdated { get; set; }
        public string CreatedUserName {  get; set; }
        public string UpdateUserName { get; set; }


        public ArticleDto() { }

        public ArticleDto(int articleID, string code, string description, int supplierID, Decimal cost, Decimal price, bool active, int createdUserID, DateTime dateCreated, int updateUserID, DateTime dateUpdated, string createdUserName, string updateUserName)
        {
            ArticleID = articleID;
            Code = code;
            Description = description;
            SupplierID = supplierID;
            Cost = cost;
            Price = price;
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
