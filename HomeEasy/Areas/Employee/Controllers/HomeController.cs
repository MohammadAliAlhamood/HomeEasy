using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HomeEasy.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = SD.Role_Employee)]

    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Display services provided by the employee
        public IActionResult Index()
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(employeeId))
            {
                TempData["error"] = "Unable to identify the employee. Please log in again.";
                return RedirectToAction("Index", "Home");
            }

            var services = _unitOfWork.service.GetAll(includeProperties: "Category")
                                             .Where(s => s.ProviderId == employeeId)
                                             .ToList();
            return View(services);
        }

        // GET: Show form to create a new service
        public IActionResult Create()
        {
            ViewBag.Categories = _unitOfWork.Category.GetAll();
            return View();
        }

        // POST: Create a new service
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Service service)
        {
            //if (!ModelState.IsValid)
            //{
            //    TempData["error"] = "Invalid data. Please check your input.";
            //    ViewBag.Categories = _unitOfWork.Category.GetAll();
            //    return View(service);
            //}

            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(employeeId))
            {
                TempData["error"] = "Unable to identify the employee. Please log in again.";
                return RedirectToAction("Index", "Home");
            }

            service.ProviderId = employeeId;
            service.IsAvailable = true; // Ensure new services are set as available
            service.Title = service.Title.Trim(); // Optional: trim title

            _unitOfWork.service.Add(service);
            _unitOfWork.Save();

            TempData["success"] = "Service created successfully!";
            return RedirectToAction(nameof(Index));
        }
    }


}
