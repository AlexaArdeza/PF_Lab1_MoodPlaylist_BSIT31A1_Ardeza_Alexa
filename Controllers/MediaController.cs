using Microsoft.AspNetCore.Mvc;
using MoodPlaylistGenerator.Data;
using MoodPlaylistGenerator.Models;
using System.IO;
using System.Threading.Tasks;

namespace MoodPlaylistGenerator.Controllers
{
    public class MediaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MediaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file, string title)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file selected.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var media = new Media
            {
                Title = title,
                FilePath = "/uploads/" + file.FileName,
                MediaType = file.ContentType.StartsWith("audio") ? "audio" : "video"
            };

            _context.Media.Add(media);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Songs");
        }
    }
}
