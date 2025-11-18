namespace FolderToTxt
{
    class Program
    {
        static void Main()
        {
            string repoPath = @"C:\Users\bkaraca\Desktop\CSharp-.Net";
            string outputFile = @"C:\Users\bkaraca\Desktop\CSharp_Notes_Export.txt";

            // Hariç tutulacak klasörler
            string[] excludedFolders = { "bin", "obj", ".vs", ".git" };

            // Dahil edilecek uzantılar
            string[] allowedExtensions = { ".txt", ".md", ".cs" };

            // Seçici olarak dahil edilecek JSON dosyaları
            string[] specialJsonFiles = { "appsettings.json", "launchSettings.json" };

            if (File.Exists(outputFile))
                File.Delete(outputFile);

            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                var allFiles = Directory.GetFiles(repoPath, "*.*", SearchOption.AllDirectories)
                    .Where(file =>
                    {
                        // Klasör filtreleme
                        if (excludedFolders.Any(folder => file.Contains("\\" + folder + "\\")))
                            return false;

                        string ext = Path.GetExtension(file).ToLower();
                        string fileName = Path.GetFileName(file).ToLower();

                        // JSON: sadece 2 özel dosya dahil
                        if (ext == ".json")
                            return specialJsonFiles.Contains(fileName);

                        // XML, HTML, CSS, JS tamamen hariç
                        if (ext == ".xml" || ext == ".html" || ext == ".css" || ext == ".js")
                            return false;

                        // Normal dosya tipleri
                        return allowedExtensions.Contains(ext);
                    });

                foreach (var file in allFiles)
                {
                    writer.WriteLine("================DOSYA: " + file + "=======================");

                    try
                    {
                        string content = File.ReadAllText(file);
                        writer.WriteLine(content);
                    }
                    catch
                    {
                        writer.WriteLine("[Dosya okunamadı]");
                    }

                    writer.WriteLine();
                }
            }

            Console.WriteLine("İşlem tamamlandı:");
            Console.WriteLine(outputFile);
        }
    }

}
