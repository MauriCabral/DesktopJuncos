using Juncos.Models;
using Juncos.Respositories;
using Juncos.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Services
{
    public class UserServiceImpl : IUserService
    {
        private readonly UserRepository _userRepository;
        public UserServiceImpl()
        {
            _userRepository = new UserRepository();
        }
        public User Login(string userName, string password)
        {
            return _userRepository.GetUserByCredentials(userName, password);
        }
    }
}
