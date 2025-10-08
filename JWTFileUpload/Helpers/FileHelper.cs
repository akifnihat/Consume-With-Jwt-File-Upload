namespace JWTFileUpload.Helpers
{
    public class FileHelper
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FileHelper> _logger;
        private readonly string _rootFolder;

        public FileHelper(IWebHostEnvironment env, ILogger<FileHelper> logger)
        {
            _env = env;
            _logger = logger;
            _rootFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "images");
            Directory.CreateDirectory(_rootFolder);
        }

        public async Task<string> SaveAsync(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName);
            var safeName = $"{Guid.NewGuid():N}{ext}";
            var path = Path.Combine(_rootFolder, safeName);
            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return safeName;
        }

        public void Delete(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return;
            var path = Path.Combine(_rootFolder, fileName);
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file {File}", fileName);
            }
        }
    }
}
