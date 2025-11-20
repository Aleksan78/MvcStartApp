using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcStartApp.Models.Db;
using MvcStartApp.Repositories;
using System;
using System.Threading.Tasks;

namespace MvcStartApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly IBlogRepository _repo;

        public UsersController(IBlogRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        //public async Task<IActionResult> Register()
        //{
        //    return View();
        //}
        public IActionResult Register()
        {
            return View();
        }


        //[HttpPost]
        //public async Task Register(User user)
        //{
        //    user.JoinDate = DateTime.Now;
        //    user.Id = Guid.NewGuid();

        //    // Добавление пользователя
        //    var entry = _context.Entry(user);
        //    if (entry.State == EntityState.Detached)
        //        await _context.Users.AddAsync(user);

        //    // Сохранение изменений
        //    await _context.SaveChangesAsync();
        //    return Content($"Registration successful, {user.FirstName}");
        //}

        [HttpPost]
        //public async Task<IActionResult> Register(User user)
        //{
        //    await _repo.RegisterUser(user);

        //    return RedirectToAction("RegisterSuccess", new { name = user.FirstName });
        //    //return Content($"Registration successful, {user.FirstName}");
        //}

        public async Task<IActionResult> Register(User newUser)
        {
            await _repo.AddUser(newUser);
            return View(newUser);
        }

        public IActionResult RegisterSuccess(string name)
        {
            return Content($"Registration successful, {name}");
        }


        public async Task<IActionResult> Index()
        {
            var authors = await _repo.GetUsers();
            return View(authors);
        }
    }
}
