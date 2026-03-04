namespace IngestionEngine.Api.Services
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _storagePath;

        public LocalFileStorage(string storagePath)
        {
            _storagePath = storagePath ?? throw new ArgumentNullException(nameof(storagePath));
        }

        public async Task<string> SaveFileAsync(Stream fileStream, string fileName)
        {
            // Create directory if it doesn't exist
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }

            // Generate unique filename with timestamp
            string uniqueFileName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{fileName}";
            string filePath = Path.Combine(_storagePath, uniqueFileName);

            // Save file to disk
            using (var file = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                await fileStream.CopyToAsync(file);
            }

            return filePath;
        }

        public async Task<Stream> GetFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return await Task.FromResult(fileStream);
        }

        public async Task DeleteFileAsync(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            await Task.CompletedTask;
        }
    }
}
