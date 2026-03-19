
namespace POSChatGPT.Services
{
    public class ImageStorageService
    {

        private readonly string _imageFolder;

        public ImageStorageService()
        {
            _imageFolder = Path.Combine(FileSystem.AppDataDirectory, "menu-images");
            if (!Directory.Exists(_imageFolder))
                Directory.CreateDirectory(_imageFolder);
        }

        public async Task<string> SaveImageAsync(FileResult fileResult)
        {
            if (fileResult is null)
                return string.Empty;

            string extension = Path.GetExtension(fileResult.FileName);
            string fileName = $"{Guid.NewGuid():N}{extension}";
            string destinationPath = Path.Combine(_imageFolder, fileName);

            await using var sourceStream = await fileResult.OpenReadAsync();
            await using var destinationStream = File.Create(destinationPath);
            await sourceStream.CopyToAsync(destinationStream);

            return destinationPath;
        }

        public void DeleteImageIfExists(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return;

            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
                // intentionally ignore
            }
        }

    }
}
