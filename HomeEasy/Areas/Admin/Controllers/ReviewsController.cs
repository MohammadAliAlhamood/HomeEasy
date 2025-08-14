namespace HomeEasy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]

    public class ReviewsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public ReviewsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            List<Review> objReviewList = _unitOfWork.review.GetAll(includeProperties: "User,Service").ToList();
            return View(objReviewList);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Review obj)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.review.Add(obj);
                _unitOfWork.Save();
                TempData["success"] = "Review created successfully";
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
            Review? reviewFromDb = _unitOfWork.review.Get(u => u.Id == id, includeProperties: "User,Service");
            if (reviewFromDb == null)
            {
                return NotFound();
            }
            return View(reviewFromDb);
        }
        [HttpPost]
        public IActionResult Edit(Review obj)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.review.Update(obj);
                _unitOfWork.Save();
                TempData["success"] = "Review updated successfully";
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
            Review? reviewFromDb = _unitOfWork.review.Get(u => u.Id == id, includeProperties: "User,Service");
            if (reviewFromDb == null)
            {
                return NotFound();
            }
            return View(reviewFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            Review? obj = _unitOfWork.review.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            _unitOfWork.review.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "Review deleted successfully";
            return RedirectToAction("Index");
        }
    }
}
