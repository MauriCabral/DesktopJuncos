using Juncos.Data;
using Juncos.Dto;
using Juncos.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Juncos.Respositories
{
    public class ArticleRepository
    {
        DataSet dsArticles = new DataSet();
        public int updateArticle(Article oArticle)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SpArticleUpdate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ARTICLEID", oArticle.ArticleID);
                    cmd.Parameters.AddWithValue("@CODE", oArticle.Code);
                    cmd.Parameters.AddWithValue("@DESCRIPTION", oArticle.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@SUPPLIERID", oArticle.SupplierID.HasValue ? (object)oArticle.SupplierID.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@COST", oArticle.Cost);
                    cmd.Parameters.AddWithValue("@PRICE", oArticle.Price);
                    cmd.Parameters.AddWithValue("@ACTIVE", oArticle.Active);
                    cmd.Parameters.AddWithValue("@CREATEDUSERID", oArticle.CreatedUserID);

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

        public DataSet getAllArticles(string code, string description)
        {
            DataSet dsArticles = new DataSet();

            string query = "SELECT ARTICLEID, CODE, DESCRIPTION FROM ARTICLES";
            query += " WHERE 1=1";

            if (!string.IsNullOrEmpty(code))
            {
                query += " AND CODE LIKE @code";
            }
            if (!string.IsNullOrEmpty(description)) 
            {
                query += " AND DESCRIPTION LIKE @description";  
            }

            query += " ORDER BY ARTICLEID DESC";

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(code))
                        cmd.Parameters.AddWithValue("@code", "%" + code + "%");

                    if (!string.IsNullOrEmpty(description))
                        cmd.Parameters.AddWithValue("@description", "%" + description + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dsArticles, "Articles");
                    }
                }
            }
            return dsArticles;
        }

        public ArticleDto articleSearch(int articleID)
        {
            string query = "SELECT ARTICLEID, CODE, DESCRIPTION, SUPPLIERID, COST, PRICE, ACTIVE, CREATEDUSERNAME, CREATEDUSERID, DATECREATED, UPDATEUSERNAME, UPDATEUSERID, DATEUPDATE";
            query += " FROM VARTICLESEARCH WHERE ARTICLEID=@ARTICLEID";

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ARTICLEID", articleID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ArticleDto
                            {
                                ArticleID = reader.GetInt32(0),
                                Code = reader.GetString(1),
                                Description = reader.GetString(2),
                                SupplierID = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                                Cost = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                                Price = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5),
                                Active = reader.IsDBNull(6) ? false : reader.GetBoolean(6),
                                CreatedUserName = reader.IsDBNull(7) ? null : reader.GetString(7),
                                CreatedUserID = reader.GetInt32(8),
                                DateCreated = reader.GetDateTime(9),
                                UpdateUserName = reader.IsDBNull(10) ? null : reader.GetString(10),
                                UpdateUserID = reader.IsDBNull(11) ? (int?)null : reader.GetInt32(11),
                                DateUpdated = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12)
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

        public int deleteArticle(int articleID)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SpArticleDelete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ARTICLEID", articleID);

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
