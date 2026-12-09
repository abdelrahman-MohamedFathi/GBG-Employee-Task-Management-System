using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BLL.Helpers
{
    public class FileHelper
    {
        List<string> AllowedExtensions = new List<string> { ".jpg", ".png", ".jpeg" }; // list of allowed image extensions
        long MaxFileSize = 1048576 * 5; // 5 MB
        public string UploadImage(IFormFile? file)
        {

            // 1.Check Extension
            var extension = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(extension.ToLower())) return null;


            // 2.Check Size
            if (file.Length > MaxFileSize || file.Length == 0) return null;

            // 3.Get Located Folder Path
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "Images");


            // 4.Make Attachment Name Unique-- GUID
            var FileName = $"{Guid.NewGuid()}_{file.FileName}";


            // 5.Get File Path
            var filePath = Path.Combine(folderPath, FileName);

            // 6.Create File Stream To Copy File[Unmanaged]
            using FileStream stream = new FileStream(filePath, FileMode.Create);

            // 7.Use Stream To Copy File
            file.CopyTo(stream);

            // 8.Return FileName To Store In Database
            return FileName;
        }

        public bool Delete(string filepath)
        {
            if (!System.IO.File.Exists(filepath)) { return false; }
            else { System.IO.File.Delete(filepath); return true; }
        }


    }
}
