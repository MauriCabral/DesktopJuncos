using Juncos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juncos.Services
{
    public interface IUserService
    {
        User Login(string userName, string password);
    }
}
