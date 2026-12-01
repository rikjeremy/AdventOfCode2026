namespace AdventOfCode2026.Helpers
{
    internal class FileImporter
    {
        public static List<string> ImportFile(string filePath)
        {
            List<string> lines = new List<string>();
            try
            {
                using var reader = new StreamReader(filePath);
                string? line = reader.ReadLine();
                while (line is not null)
                {
                    lines.Add(line);
                    line = reader.ReadLine();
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
