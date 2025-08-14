using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using HomeEasy.Models;
using System.Linq;
using System;

namespace HomeEasy.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]

    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IUnitOfWork unitOfWork, ILogger<HomeController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // GET: Display list of services
        public IActionResult Index()
        {
            try
            {
                var services = _unitOfWork.service
                    .GetAll(includeProperties: "Category,Provider")
                    .Where(s => s.IsAvailable)
                    .ToList();

                return View(services);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching services.");
                TempData["error"] = "An error occurred while loading services.";
                return View(Enumerable.Empty<Service>());
            }
        }

        // POST: Book a service
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BookService(int serviceId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    TempData["error"] = "User not authenticated.";
                    return RedirectToAction(nameof(Index));
                }

                var service = _unitOfWork.service.Get(s => s.Id == serviceId && s.IsAvailable, includeProperties: "Provider");
                if (service == null)
                {
                    TempData["error"] = "Service not available or not found.";
                    return RedirectToAction(nameof(Index));
                }

                var existingBooking = _unitOfWork.booking.Get(b => b.ServiceId == serviceId && b.CustomerId == userId && b.Status != "Cancelled");
                if (existingBooking != null)
                {
                    TempData["error"] = "You already have a booking for this service.";
                    return RedirectToAction(nameof(Index));
                }

                var booking = new Booking
                {
                    ServiceId = serviceId,
                    CustomerId = userId,
                    BookingDate = DateTime.Now,
                    ServiceDate = DateTime.Now.AddDays(1),
                    Status = "Pending"
                };

                service.IsAvailable = false;
                _unitOfWork.service.Update(service);
                _unitOfWork.booking.Add(booking);
                _unitOfWork.Save();

                TempData["success"] = "Service booked successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error booking service with ID: {ServiceId}", serviceId);
                TempData["error"] = "An error occurred while booking the service.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Add a review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddReview(int serviceId, int rating, string comment)
        {
            try
            {
                if (rating < 1 || rating > 5)
                {
                    TempData["error"] = "Invalid rating. Rating must be between 1 and 5.";
                    return RedirectToAction(nameof(Index));
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    TempData["error"] = "User not authenticated.";
                    return RedirectToAction(nameof(Index));
                }

                var service = _unitOfWork.service.Get(s => s.Id == serviceId);
                if (service == null)
                {
                    TempData["error"] = "Service not found.";
                    return RedirectToAction(nameof(Index));
                }

                var existingReview = _unitOfWork.review.Get(r => r.ServiceId == serviceId && r.UserId == userId);
                if (existingReview != null)
                {
                    TempData["error"] = "You have already reviewed this service.";
                    return RedirectToAction(nameof(Index));
                }

                var review = new Review
                {
                    ServiceId = serviceId,
                    UserId = userId,
                    Rating = rating,
                    Comment = comment,
                    ReviewDate = DateTime.Now
                };

                _unitOfWork.review.Add(review);
                _unitOfWork.Save();

                TempData["success"] = "Review added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding review for service ID: {ServiceId}", serviceId);
                TempData["error"] = "An error occurred while adding the review.";
                return RedirectToAction(nameof(Index));
            }
        }


        // GET: Privacy Policy
        public IActionResult Privacy()
        {
            return View();
        }

    }
}
