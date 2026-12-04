using AdventOfCode2026.Helpers;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Day2 : IDisposable
    {
        
        private readonly List<char> _waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
        private readonly List<string> _rawData = [];

        public Day2()
        {
            // test data
            //_rawData = ["obbvb"];
            //_rawData = ["roygbv"];
            //_rawData = ["vbgyor"];
            //_rawData = ["vvvvvv"];

            //_rawData = ["vrvbvg"];
            //_rawData = ["groovyyoyo"];
            //_rawData = ["roygbvroygbvroygbv"];

            _rawData = FileImporter.ImportFile("Files/Day2.txt");
        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            long totalCount = 0;
            char currentChar = _waypoints[0];
            foreach (char c in _rawData[0])
            {
                totalCount += CountToNext(currentChar, c);
                currentChar = c;
            }
            sw.Stop();
            return $"{totalCount} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();
            List<char> used = [];
            long totalDist = 0;
            char currentChar = _waypoints[0];
            char lastChar = _waypoints[0];

            while (used.Count < _waypoints.Count)
            {
                var distFirst = CountToNext(lastChar, currentChar);
                var distRest = _waypoints.Count;

                var currentCount = _rawData[0].Count(o => o == currentChar);
                if (currentCount > 0)
                {
                    totalDist += distFirst + (distRest * (currentCount - 1));
                    lastChar = currentChar;
                }
                used.Add(currentChar);
                currentChar = GetNextLongest(currentChar);
            }

            sw.Stop();
            return $"{totalDist} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        private int CountToNext(char current, char next)
        {
            int currentIndex = _waypoints.IndexOf(current);
            int nextIndex = _waypoints.IndexOf(next);

            return (nextIndex - currentIndex) switch
            {
                < 0 => (_waypoints.Count - 1 - currentIndex) + (nextIndex + 1),
                0 => _waypoints.Count,
                > 0 => nextIndex - currentIndex
            };
        }

        private char GetNextLongest(char current)
        {
            var currentIndex = _waypoints.IndexOf(current);
            var nextIndex = currentIndex - 1;
            if (nextIndex < 0)
            {
                nextIndex = _waypoints.Count - 1;
            }

            return _waypoints[nextIndex];
        }

        #region IDisposable
        private bool disposedValue;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    _rawData.Clear();
                    _waypoints.Clear();
                }
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
