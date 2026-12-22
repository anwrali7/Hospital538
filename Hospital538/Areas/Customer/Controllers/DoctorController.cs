using Hospital538.Data;
using Hospital538.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hospital538.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class DoctorController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        // Doctors page: filter + pagination (8 doctors in each page)
        public IActionResult Index(DoctorFilterVM filter, int page = 1)
        {
            // Include brings the specialization name with each doctor
            var query = context.Doctors
                .Include(d => d.Specialization)
                .Where(d => d.Status)
                .AsQueryable();

            // Filter by doctor name if the user wrote something
            if (!string.IsNullOrWhiteSpace(filter.SearchName))
            {
                query = query.Where(d => d.Name.Contains(filter.SearchName));
            }

            // Filter by specialization if the user selected one
            if (filter.SpecializationId.HasValue)
            {
                query = query.Where(d => d.SpecializationId == filter.SpecializationId.Value);
            }

            int pageSize = 8;
            int totalCount = query.Count();
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Just to be safe if the page number is wrong
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            // Skip the previous pages, then take only 8 doctors
            var doctors = query
                .OrderBy(d => d.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Send the filter data to the view
            ViewBag.Specializations = context.Specializations
                .Where(s => s.Status)
                .OrderBy(s => s.Id)
                .ToList();
            ViewBag.Filter = filter;
            ViewBag.TotalCount = totalCount;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(doctors);
        }
    }
}
