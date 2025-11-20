using Microsoft.AspNetCore.Mvc;
using MvcStartApp.Repositories;
using System.Threading.Tasks;

namespace MvcStartApp.Controllers
{
    public class LogsController : Controller
    {
        private readonly IRequestRepository _repository;

        public LogsController(IRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var logs = await _repository.GetRequests();
            return View(logs);
        }
    }
}
