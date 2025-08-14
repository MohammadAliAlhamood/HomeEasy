using Microsoft.AspNetCore.Mvc;
 
namespace HomeEasy.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize(Roles = SD.Role_Customer)]

    public class TopProvidersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public TopProvidersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Display top providers by rating
        public IActionResult Index()
        {
            var topProviders = _unitOfWork.review
                .GetAll(includeProperties: "Service.Provider")
                .GroupBy(r => r.Service.ProviderId)
                .Select(group => new
                {
                    ProviderId = group.Key,
                    ProviderName = group.First().Service.Provider.Name,
                    AverageRating = group.Average(r => r.Rating),
                    ReviewCount = group.Count()
                })
                .OrderByDescending(p => p.AverageRating)
                .ThenByDescending(p => p.ReviewCount)
                .Take(5) // Get top 5 providers
                .ToList();

            return View(topProviders);
        }
    }
}

