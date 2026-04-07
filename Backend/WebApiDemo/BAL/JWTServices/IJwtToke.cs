using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.JWTServices
{
    public interface IJwtToke
    {
      Task<string> GenerateToken(int userId, string email, string role);
    }
}
