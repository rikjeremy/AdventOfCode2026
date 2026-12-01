namespace AdventOfCode2026.Helpers
{
    internal class FileImporter
    {

        private readonly string _filePath;

        public FileImporter(string filePath)
        {
            _filePath = filePath;
        }

        public static List<string> ImportFile(string filePath)
        {
            List<string> lines = new List<string>();
            try
            {
                using (var reader = new StreamReader(filePath))
                {
                    string? line;
                    while ((line = reader.ReadLine()) is not null)
                    {
                        lines.Add(line);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }
            return lines;
        }
    }
}
