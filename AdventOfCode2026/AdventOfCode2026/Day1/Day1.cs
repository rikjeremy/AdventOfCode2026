using AdventOfCode2026.Helpers;

namespace AdventOfCode2026
{
    internal class Day1
    {

        private readonly List<string> _rawData = [];

        public Day1()
        {
            _rawData = FileImporter.ImportFile("Files/Day1.txt");
        }

        public string CalculatePt1()
        {

            Dictionary<string, int> itemCodes = _rawData.GroupBy(o => o).ToDictionary(g => g.Key, g => g.Count());

            var top3 = itemCodes.OrderByDescending(o => o.Value).Select(o => long.Parse(o.Key)).Take(3).ToList();

            var answer = top3[0] * top3[1] * top3[2];

            return answer.ToString();

        }
    }
}
