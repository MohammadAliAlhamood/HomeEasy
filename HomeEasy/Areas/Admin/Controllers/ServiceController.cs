namespace HomeEasy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]

    public class ServiceController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public ServiceController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            List<Service> objServiceList = _unitOfWork.service.GetAll(includeProperties: "Category,Provider").ToList();
            return View(objServiceList);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Service obj)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.service.Add(obj);
                _unitOfWork.Save();
                TempData["success"] = "Service created successfully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Service? serviceFromDb = _unitOfWork.service.Get(u => u.Id == id, includeProperties: "Category,Provider");
            if (serviceFromDb == null)
            {
                return NotFound();
            }
            return View(serviceFromDb);
        }
        [HttpPost]
        public IActionResult Edit(Service obj)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.service.Update(obj);
                _unitOfWork.Save();
                TempData["success"] = "Service updated successfully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Service? serviceFromDb = _unitOfWork.service.Get(u => u.Id == id, includeProperties: "Category,Provider");
            if (serviceFromDb == null)
            {
                return NotFound();
            }
            return View(serviceFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            Service? obj = _unitOfWork.service.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            _unitOfWork.service.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "Service deleted successfully";
            return RedirectToAction("Index");
        }
    }
}
