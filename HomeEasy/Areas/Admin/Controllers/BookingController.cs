namespace HomeEasy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class BookingController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public BookingController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            List<Booking> objBookingList = _unitOfWork.booking.GetAll(includeProperties: "Customer,Service").ToList();
            return View(objBookingList);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Booking obj)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.booking.Add(obj);
                _unitOfWork.Save();
                TempData["success"] = "Booking created successfully";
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
            Booking? bookingFromDb = _unitOfWork.booking.Get(u => u.Id == id, includeProperties: "Customer,Service");
            if (bookingFromDb == null)
            {
                return NotFound();
            }
            return View(bookingFromDb);
        }
        [HttpPost]
        public IActionResult Edit(Booking obj)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.booking.Update(obj);
                _unitOfWork.Save();
                TempData["success"] = "Booking updated successfully";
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
            Booking? bookingFromDb = _unitOfWork.booking.Get(u => u.Id == id, includeProperties: "Customer,Service");
            if (bookingFromDb == null)
            {
                return NotFound();
            }
            return View(bookingFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            Booking? obj = _unitOfWork.booking.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            _unitOfWork.booking.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "Booking deleted successfully";
            return RedirectToAction("Index");
        }
    }
}
