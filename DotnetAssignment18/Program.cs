using System.Drawing;


internal class Program
{
    private static void Main(string[] args)
    {
        string inputFolderPath = @"C:\Images";
        string outputFolderPath = @"C:\Thumbnails";

        // Create output folder if not exists
        if (!Directory.Exists(outputFolderPath))
        {
            Directory.CreateDirectory(outputFolderPath);
        }

        // Get all image file paths
        string[] imageFiles = Directory.GetFiles(inputFolderPath, "*.*")
                                       .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                                   f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                                   f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                                       .ToArray();

        Console.WriteLine($"Total Images Found: {imageFiles.Length}");

        // Process images in parallel
        Parallel.ForEach(imageFiles, (imagePath) =>
        {
            try
            {
                using (Image img = Image.FromFile(imagePath))
                {
                    // thumbnail size
                    int width = 150;
                    int height = 150;

                    using (Image thumbnail = img.GetThumbnailImage(width, height, () => false, nint.Zero))
                    {
                        string fileName = Path.GetFileName(imagePath);
                        string outputPath = Path.Combine(outputFolderPath, fileName);
                        thumbnail.Save(outputPath);
                    }
                }

                Console.WriteLine($"Processed: {Path.GetFileName(imagePath)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {imagePath}: {ex.Message}");
            }
        });

        Console.WriteLine("Image Processing Completed!");
    }
}