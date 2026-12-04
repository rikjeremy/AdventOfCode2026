using AdventOfCode2026.Helpers;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Day1 : IDisposable
    {

        private readonly List<string> _rawData = [];
        private readonly List<long> _ordered = [];
        private bool disposedValue;

        public Day1()
        {
            _rawData = FileImporter.ImportFile("Files/Day1.txt");
            _ordered = [.. _rawData.GroupBy(o => o).OrderByDescending(o => o.Count()).Select(o => long.Parse(o.Key))];
        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var answer = _ordered
                .Take(3)
                .Aggregate(0, (long total, long next) => total != 0 ? total * next : next);

            // As we're multiplying I could have seeded with 1 and removed the ternary, but that will return 1 if the take operation returns an empty list.
            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();
            var answer = _ordered
                .TakeLast(3)
                .Aggregate(0, (long total, long next) => total != 0 ? total * next : next);

            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        #region IDisposable
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    _rawData.Clear();
                    _ordered.Clear();
                }
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
