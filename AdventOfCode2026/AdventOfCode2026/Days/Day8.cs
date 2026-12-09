using AdventOfCode2026.Helpers;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Day8 : IDisposable
    {
        private readonly List<string> _rawData = [];

        private int _currentDepth;

        public Day8()
        {
            // test data
             //_rawData = ["Seed: abcde", "Password start: 60", "Password length: 8"];
            //_rawData = ["Seed: abcdefgh", "Password start: 1334", "Password length: 16"];

            _rawData = FileImporter.ImportFile("Files/Day8.txt");

        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var answer = "";

            var seed = _rawData.First(o => o.StartsWith("Seed:")).TrimStart("Seed:").Trim().ToArray();
            var pwStart = int.Parse(_rawData.First(o => o.StartsWith("Password start:")).TrimStart("Password start:").Trim());
            var pwLength = int.Parse(_rawData.First(o => o.StartsWith("Password length:")).TrimStart("Password length:").Trim());

            var minLength = pwStart + pwLength;

            List<char> work = [.. seed];

            var step = 1;
            do
            {
                work.AddRange(work[(step - 1)..(step - 1 + step)].AsEnumerable().Reverse());
                step++;
            } while (work.Count < minLength);

            answer = string.Concat(work[(pwStart - 1)..(pwStart - 1 + pwLength)]);

            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();
            var answer = "";

            var seed = _rawData.First(o => o.StartsWith("Seed:")).TrimStart("Seed:").Trim().ToString();
            var pwStart = int.Parse(_rawData.First(o => o.StartsWith("Password start:")).TrimStart("Password start:").Trim());
            long modifier = 100_000_000_000_000;
            var pwLength = int.Parse(_rawData.First(o => o.StartsWith("Password length:")).TrimStart("Password length:").Trim());

            var minLength = pwStart + pwLength;

            List<char> chars = [];
            for (int i = pwStart; i < pwStart+pwLength; i++)
            {
                long pos = i + modifier;

                chars.Add(GetCharacter(pos, seed));
            }
                   
            answer = string.Concat(chars);

            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        private char GetCharacter(long pos, string seed)
        {
            var wrkPos = pos;

            while (wrkPos > seed.Length)
            {
                var step = SmallestStepForSum(wrkPos - seed.Length);
                var lenAtStep = ((step * (step + 1)) / 2) + seed.Length;
                var distIntoStep = lenAtStep - wrkPos;
                wrkPos = step + distIntoStep;
            }
            return seed[(int)wrkPos -1];
        }

        private long SmallestStepForSum(long pos)
        {
            if (pos <= 0)
            {
                return 0;
            }

            return (((long)Math.Sqrt(8 * pos - 7)) + 1) / 2;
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
