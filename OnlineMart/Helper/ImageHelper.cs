namespace OnlineMart.Helper
{
    public static class ImageHelper
    {
        public static string UploadImage(IFormFile imageFile, IWebHostEnvironment env, string existingImagePath = null)
        {
            if (imageFile == null || imageFile.Length == 0)
                return existingImagePath;

            string uploadDir = Path.Combine(env.WebRootPath, "images/products");

            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            string filePath = Path.Combine(uploadDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            if (!string.IsNullOrEmpty(existingImagePath))
            {
                string oldPath = Path.Combine(env.WebRootPath, existingImagePath.TrimStart('/'));
                if (File.Exists(oldPath))
                    File.Delete(oldPath);
            }

            return "/images/products/" + fileName;
        }
    }
}
