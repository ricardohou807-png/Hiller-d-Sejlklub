using System;
using System.Linq;
using System.IO;

namespace Hillerød_Sejlklub.Shared
{



    public class ImageService
    {
        private readonly string _imageFolder = "Images";

        // Tilladte billedformater
        private readonly string[] _allowedExtensions =
        {
        ".jpg", ".jpeg", ".png", ".webp"
    };

        // Constructor
        public ImageService()
        {
            // Opret Images-mappen, hvis den ikke findes
            Directory.CreateDirectory(_imageFolder);
        }

        // Kopierer billede til Images-mappen
        public string UploadImage(string sourcePath)
        {
            // Kontroller om filen eksisterer
            if (!File.Exists(sourcePath))
            {
                throw new FileNotFoundException("Billedet blev ikke fundet.");
            }

            // Hent filtypen
            string extension = Path.GetExtension(sourcePath).ToLower();

            // Kontroller filtypen
            if (!_allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Filtypen er ikke tilladt.");
            }

            // Opret et unikt filnavn
            string fileName = Guid.NewGuid().ToString() + extension;

            // Find destinationen
            string destinationPath = Path.Combine(_imageFolder, fileName);

            // Kopier billedet
            File.Copy(sourcePath, destinationPath);

            // Returner billedets placering
            return destinationPath;
        }
    }
}

