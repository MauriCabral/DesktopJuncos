using Juncos.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Services
{
    public interface IArticleService
    {
        Article ArticleSearch(int articleID);
        int createdArticle(Article oArticle);
        void DeleteArticle(int articleID);
        DataSet getAllArticles(string code, string description);
    }
}
