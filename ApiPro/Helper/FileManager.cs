namespace ApiPro.Helper
{
    public static class FileManager
    {
        public static string SaveFile(this IFormFile file, string folderName)
        {
            if (!Directory.Exists(folderName))
            {
                Directory.CreateDirectory(folderName);
            }
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName, fileName);
            using (var stream = new FileStream(savePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            return fileName;
        }
    public static void DeleteFile(string folderName, string fileName)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName, fileName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
