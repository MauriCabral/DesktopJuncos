using Juncos.Models;
using Juncos.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Controllers
{
    public class UserController
    {
        private readonly IUserService _userService;

        public UserController()
        {
            _userService = new UserServiceImpl(); 
        }

        public User Login(string userName, string password)
        {
            return _userService.Login(userName, password);
        }
    }
}
