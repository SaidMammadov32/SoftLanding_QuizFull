namespace SoftLanding.Services.Interfaces
{
    public interface IFileService
    {
        string GenerateUniqueFileName(string filename);
        string GeneratePath(string folder, string filename);
        Task UpdateAsync(IFormFile file, string path);
        void Delete(string path);
    }
}
