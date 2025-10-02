using Microsoft.AspNetCore.Mvc;
using TestTaskForBitsOrchestra.Models;
using TestTaskForBitsOrchestra.Services;

namespace TestTaskForBitsOrchestra.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        public async Task<IActionResult> Index()
        {
            var contacts = await _contactService.GetAllAsync();
            return View(contacts);
        }

        [HttpPost]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "CSV файл не завантажений");
                return RedirectToAction("Index");
            }

            var contacts = new List<ContactDto>();

            using var reader = new StreamReader(file.OpenReadStream());
            string? line;
            bool isHeader = true;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (isHeader)
                {
                    isHeader = false; // пропускаємо заголовок
                    continue;
                }

                var parts = line.Split(',');

                if (parts.Length != 5) continue; // Пропускаємо некоректні рядки

                if (!DateTime.TryParse(parts[1], out var dob)) continue;
                if (!bool.TryParse(parts[2], out var married)) continue;
                if (!decimal.TryParse(parts[4], out var salary)) continue;

                contacts.Add(new ContactDto
                {
                    Name = parts[0],
                    DateOfBirth = dob,
                    Married = married,
                    Phone = parts[3],
                    Salary = salary

                });
            }

            if (contacts.Count > 0)
            {
                await _contactService.ImportFromCsvAsync(contacts);
            }

            return RedirectToAction("Index");
        }

    }
}
