
using ImageLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace ImageLibrary.Pages
{
    public class UploadModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public UploadModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        } 

        [BindProperty]
        public string Title { get; set; } = string.Empty;

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public string Message { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                Message = "Please enter an image title.";
                return Page();
            }

            if (ImageFile == null || ImageFile.Length == 0)
            {
                Message = "Please select an image.";
                return Page();
            }

            if (ImageFile.Length >= 2 * 1024 * 1024)
            {
                Message = "Image must be smaller than 2 MB.";
                return Page();
            }

            string extension =
                Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

            if (extension != ".jpg" && extension != ".png")
            {
                Message = "Only JPG and PNG files are allowed.";
                return Page();
            }

             string uploadsFolder = Path.Combine(
                 _environment.WebRootPath,
                    "uploads"
             );

            Directory.CreateDirectory(uploadsFolder);

            string fileName = $"{Guid.NewGuid()}{extension}";

            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await ImageFile.CopyToAsync(stream);
            }

            string dataFolder = Path.Combine(
                 _environment.ContentRootPath,
                 "data"
            );

            Directory.CreateDirectory(dataFolder);

            string jsonPath = Path.Combine(dataFolder, "images.json");

            List<ImageRecord> images = new List<ImageRecord>();

            if (System.IO.File.Exists(jsonPath))
            {
                string existingJson =
                    await System.IO.File.ReadAllTextAsync(jsonPath);

                images = JsonSerializer.Deserialize<List<ImageRecord>>(
                    existingJson
                ) ?? new List<ImageRecord>();
            }

            images.Add(new ImageRecord
            {
                FileName = fileName,
                Title = Title
            });

            string updatedJson = JsonSerializer.Serialize(
                images,
                new JsonSerializerOptions { WriteIndented = true }
            );

            await System.IO.File.WriteAllTextAsync(jsonPath, updatedJson);

            Message = "Image uploaded successfully!";

            return Page();
        }
    }
}
