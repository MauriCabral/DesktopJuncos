using Juncos.Data;
using Juncos.Dto;
using Juncos.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Respositories
{
    public class SupplierRepository
    {
        DataSet dsArticles = new DataSet();
        public int updateSupplier(Supplier oSupplier)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("SpSupplierUpdate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SUPPLIERID", oSupplier.SupplierID);

                    cmd.Parameters.AddWithValue("@ACCOUNTNUMBER", string.IsNullOrWhiteSpace(oSupplier.AccountNumber) ? (object)DBNull.Value : oSupplier.AccountNumber);
                    cmd.Parameters.AddWithValue("@SUPPLIERNAME", string.IsNullOrWhiteSpace(oSupplier.SupplierName) ? (object)DBNull.Value : oSupplier.SupplierName);
                    cmd.Parameters.AddWithValue("@ALIAS", string.IsNullOrWhiteSpace(oSupplier.Alias) ? "" : oSupplier.Alias);
                    cmd.Parameters.AddWithValue("@EMAIL", string.IsNullOrWhiteSpace(oSupplier.Email) ? "" : oSupplier.Email);
                    cmd.Parameters.AddWithValue("@ADDRESS", string.IsNullOrWhiteSpace(oSupplier.Address) ? "" : oSupplier.Address);
                    cmd.Parameters.AddWithValue("@PHONENUMBERS", string.IsNullOrWhiteSpace(oSupplier.PhoneNumbers) ? "" : oSupplier.PhoneNumbers);
                    cmd.Parameters.AddWithValue("@BANKDETAILS", string.IsNullOrWhiteSpace(oSupplier.BankDetails) ? "" : oSupplier.BankDetails);

                    cmd.Parameters.AddWithValue("@IVAID", oSupplier.IvaID != 0 ? (object)oSupplier.IvaID : DBNull.Value);
                    cmd.Parameters.AddWithValue("@DGR", string.IsNullOrWhiteSpace(oSupplier.DGR) ? "" : oSupplier.DGR);
                    cmd.Parameters.AddWithValue("@CUIT", string.IsNullOrWhiteSpace(oSupplier.CUIT) ? "" : oSupplier.CUIT);
                    cmd.Parameters.AddWithValue("@DNI", string.IsNullOrWhiteSpace(oSupplier.DNI) ? "" : oSupplier.DNI);
                    cmd.Parameters.AddWithValue("@RUBRO", string.IsNullOrWhiteSpace(oSupplier.Rubro) ? (object)oSupplier.Rubro : DBNull.Value);
                    cmd.Parameters.AddWithValue("@REFERENCE", string.IsNullOrWhiteSpace(oSupplier.Reference) ? "" : oSupplier.Reference);

                    cmd.Parameters.AddWithValue("@ACTIVE", oSupplier.Active ? 1 : 0);
                    cmd.Parameters.AddWithValue("@CREATEDUSERID", oSupplier.CreatedUserID != 0 ? (object)oSupplier.CreatedUserID : DBNull.Value);

                    SqlParameter outputIdParam = new SqlParameter("@ID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputIdParam);

                    cmd.ExecuteNonQuery();

                    return (int)outputIdParam.Value;
                }
            }
        }

        public DataSet getAllSuppliers(string accountNumber, string name)
        {
            DataSet dsSuppliers = new DataSet();

            string query = "SELECT SUPPLIERID, ACCOUNTNUMBER, SUPPLIERNAME, ALIAS FROM SUPPLIERS";
            query += " WHERE 1=1";

            if (!string.IsNullOrEmpty(accountNumber))
            {
                query += " AND ACCOUNTNUMBER LIKE @accountnumber";
            }
            if (!string.IsNullOrEmpty(name))
            {
                query += " AND SUPPLIERNAME LIKE @suppliername";
            }

            query += " ORDER BY SUPPLIERID DESC";

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(accountNumber))
                        cmd.Parameters.AddWithValue("@accountnumber", "%" + accountNumber + "%");

                    if (!string.IsNullOrEmpty(name))
                        cmd.Parameters.AddWithValue("@suppliername", "%" + name + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dsSuppliers, "Suppliers");
                    }
                }
            }
            return dsSuppliers;
        }

        public SupplierDto supplierSearch(int supplierID)
        {
            string query = "SELECT SUPPLIERID, ACCOUNTNUMBER, SUPPLIERNAME, ALIAS, EMAIL, ADDRESS, PHONENUMBERS, BANKDETAILS, IVAID, DGR, CUIT, DNI, RUBRO, REFERENCE, ACTIVE, CREATEDUSERNAME, CREATEDUSERID, DATECREATED, UPDATEUSERNAME, UPDATEUSERID, DATEUPDATE";
            query += " FROM VSUPPLIERSEARCH WHERE SUPPLIERID=@SUPPLIERID";

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SUPPLIERID", supplierID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new SupplierDto
                            {
                                SupplierID = reader.GetInt32(reader.GetOrdinal("SUPPLIERID")),
                                AccountNumber = reader.IsDBNull(reader.GetOrdinal("ACCOUNTNUMBER")) ? null : reader.GetString(reader.GetOrdinal("ACCOUNTNUMBER")),
                                SupplierName = reader.IsDBNull(reader.GetOrdinal("SUPPLIERNAME")) ? null : reader.GetString(reader.GetOrdinal("SUPPLIERNAME")),
                                Alias = reader.IsDBNull(reader.GetOrdinal("ALIAS")) ? null : reader.GetString(reader.GetOrdinal("ALIAS")),
                                Email = reader.IsDBNull(reader.GetOrdinal("EMAIL")) ? null : reader.GetString(reader.GetOrdinal("EMAIL")),
                                Address = reader.IsDBNull(reader.GetOrdinal("ADDRESS")) ? null : reader.GetString(reader.GetOrdinal("ADDRESS")),
                                PhoneNumbers = reader.IsDBNull(reader.GetOrdinal("PHONENUMBERS")) ? null : reader.GetString(reader.GetOrdinal("PHONENUMBERS")),
                                BankDetails = reader.IsDBNull(reader.GetOrdinal("BANKDETAILS")) ? null : reader.GetString(reader.GetOrdinal("BANKDETAILS")),
                                IvaID = reader.IsDBNull(reader.GetOrdinal("IVAID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("IVAID")),
                                DGR = reader.IsDBNull(reader.GetOrdinal("DGR")) ? null : reader.GetString(reader.GetOrdinal("DGR")),
                                CUIT = reader.IsDBNull(reader.GetOrdinal("CUIT")) ? null : reader.GetString(reader.GetOrdinal("CUIT")),
                                DNI = reader.IsDBNull(reader.GetOrdinal("DNI")) ? null : reader.GetString(reader.GetOrdinal("DNI")),
                                Rubro = reader.IsDBNull(reader.GetOrdinal("RUBRO")) ? null : reader.GetString(reader.GetOrdinal("RUBRO")),
                                Reference = reader.IsDBNull(reader.GetOrdinal("REFERENCE")) ? null : reader.GetString(reader.GetOrdinal("REFERENCE")),
                                Active = reader.IsDBNull(reader.GetOrdinal("ACTIVE")) ? true : reader.GetBoolean(reader.GetOrdinal("ACTIVE")),
                                CreatedUserID = reader.IsDBNull(reader.GetOrdinal("CREATEDUSERID")) ? 0 : reader.GetInt32(reader.GetOrdinal("CREATEDUSERID")),
                                DateCreated = reader.IsDBNull(reader.GetOrdinal("DATECREATED")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("DATECREATED")),
                                UpdateUserID = reader.IsDBNull(reader.GetOrdinal("UPDATEUSERID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("UPDATEUSERID")),
                                DateUpdated = reader.IsDBNull(reader.GetOrdinal("DATEUPDATE")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DATEUPDATE")),
                                CreatedUserName = reader.IsDBNull(reader.GetOrdinal("CREATEDUSERNAME")) ? null : reader.GetString(reader.GetOrdinal("CREATEDUSERNAME")),
                                UpdateUserName = reader.IsDBNull(reader.GetOrdinal("UPDATEUSERNAME")) ? null : reader.GetString(reader.GetOrdinal("UPDATEUSERNAME"))

                            };
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public int deleteSupplier(int supplierID)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SpSupplierDelete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SUPPLIERID", supplierID);

                    SqlParameter outputParam = new SqlParameter("@RES", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    cmd.ExecuteNonQuery();

                    return (int)outputParam.Value;
                }
            }
        }
    }
}
