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
    public interface IArticleService
    {
        ArticleDto articleSearch(int articleID);
        int createdArticle(Article oArticle);
        int deleteArticle(int articleID);
        DataSet getAllArticles(string code, string description);
    }
}
