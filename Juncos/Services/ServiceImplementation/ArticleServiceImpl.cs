using Juncos.Dto;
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
            return _articleRepository.updateArticle(oArticle);
        }

        public DataSet getAllArticles(string code, string description)
        {
            DataSet ds = _articleRepository.getAllArticles(code, description);
            return ds;
        }

        public ArticleDto articleSearch(int articleID)
        {
            return _articleRepository.articleSearch(articleID);
        }

        public int deleteArticle(int articleID)
        {
            return _articleRepository.deleteArticle(articleID);
        }
    }
}
