using Juncos.Dto;
using Juncos.Models;
using Juncos.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Controllers
{
    public class ArticleController
    {
        private readonly IArticleService _articleService;

        public ArticleController()
        {
            _articleService = new ArticleServiceImpl();
        }

        public int createdArticle(Article oArticle)
        {
            return _articleService.createdArticle(oArticle);
        }

        public DataSet getAllArticles(string code, string description)
        {
            return _articleService.getAllArticles(code, description);
        }

        public ArticleDto articleSearch(int articleID)
        {
            return _articleService.articleSearch(articleID);
        }

        public int deleteArticle(int articleId)
        {
            return _articleService.deleteArticle(articleId);
        }
    }
}
