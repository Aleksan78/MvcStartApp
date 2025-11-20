using MvcStartApp.Models.Db;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MvcStartApp.Repositories
{
    public interface IRequestRepository
    {
        Task Add(Request request);
        Task<List<Request>> GetRequests();
    }
}
