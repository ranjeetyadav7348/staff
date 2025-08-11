using System;
using System.Threading.Tasks;

namespace AuthenticationModule.Models
{
    public interface IConnectionService
    {
        Task<bool> IsUserConnectedAsync(int userId);
    }
}
