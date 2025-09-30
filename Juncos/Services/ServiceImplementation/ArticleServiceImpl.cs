using Juncos.Models;
using Juncos.Respositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Services
{
    public class ArticleServiceImpl : IArticleService
    {
        private readonly ArticleRepository _articleRepository;
        public ArticleServiceImpl()
        {
            _articleRepository = new ArticleRepository();
        }
        public int createdArticle(Article oArticle)
        {
            return _articleRepository.UpdateArticle(oArticle);
        }

        public DataSet getAllArticles(string code, string description)
        {
            DataSet ds = _articleRepository.getAllArticles(code, description);
            return ds;
        }

        public Article ArticleSearch(int articleID)
        {
            return _articleRepository.ArticleSearch(articleID);
        }

        public void DeleteArticle(int articleID)
        {
            _articleRepository.DeleteArticle(articleID);
        }
    }
}
