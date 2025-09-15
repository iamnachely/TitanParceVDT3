//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using TITan.Models;
//using System.Threading.Tasks;
//using System;
//using System.Linq;
//using System.Collections.Generic;
//using X.PagedList;
//using TITan.Helpers;
//using X.PagedList.Extensions;

//namespace TITan.Controllers
//{
//    [Authorize]
//    public class UserController : Controller
//    {
//        private readonly IRepository<UserViewModel> _repository;

//        public UserController(IRepository<UserViewModel> repository)
//        {
//            _repository = repository;
//        }

//        // GET: User/Index
//        public async Task<IActionResult> Index(int? page, string? search)
//        {
//            try
//            {
//                var users = await _repository.GetAllAsync();
//                var userList = users.ToList();

//                if (!string.IsNullOrEmpty(search))
//                {
//                    search = search.ToLower();
//                    userList = userList.Where(u =>
//                        u.Nombre.ToLower().Contains(search) ||
//                        u.Apellido.ToLower().Contains(search) ||
//                        u.Email.ToLower().Contains(search) ||
//                        u.UserName.ToLower().Contains(search)
//                    ).ToList();
//                }

//                var pageNumber = page ?? 1;
//                var pagedList = userList.ToPagedList(pageNumber, 10);
//                return View(pagedList);
//            }
//            catch (Exception ex)
//            {
//                ModelState.AddModelError("", "Error al obtener la lista de usuarios.");
//                return View();
//            }
//        }

//        // GET: User/Create
//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View(new UserViewModel());
//        }

//        // POST: User/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(UserViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    await _repository.AgregarAsync(model);
//                    return RedirectToAction(nameof(Index));
//                }
//                catch (Exception ex)
//                {
//                    ModelState.AddModelError("", "Error al crear el usuario.");
//                }
//            }
//            return View(model);
//        }

//        // GET: User/Edit/{email}
//        [HttpGet]
//        public async Task<IActionResult> Edit(string email)
//        {
//            if (string.IsNullOrEmpty(email)) return NotFound();

//            var users = await _repository.GetAllAsync();
//            var user = users.FirstOrDefault(u => u.Email == email);

//            if (user == null) return NotFound();

//            return View(user);
//        }

//        // POST: User/Edit
//        [HttpPost]
//        public async Task<IActionResult> Edit(UserViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    await _repository.ActualizarAsync(model, "Email");
//                    return RedirectToAction(nameof(Index));
//                }
//                catch (Exception ex)
//                {
//                    ModelState.AddModelError("", "Error al actualizar el usuario.");
//                }
//            }
//            return View(model);
//        }
//    }
//}

