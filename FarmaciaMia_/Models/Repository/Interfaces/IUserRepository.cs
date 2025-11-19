using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaMia_.Models.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<string> ValidateCredentialsAsync(string username, string password);
    }
}
