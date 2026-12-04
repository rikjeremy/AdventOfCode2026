using AdventOfCode2026.Helpers;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Day4 : IDisposable
    {
        private readonly List<string> _rawData = [];


        public Day4()
        {
            // test data
            //_rawData = ["rgbrgbrgbr"];
            //_rawData = ["?rv"];
            //_rawData = ["o??v???y"];
            //_rawData = ["??bg?v??"];
            //_rawData = ["??b?????"];
            //_rawData = ["???"];

            //_rawData = ["rro??", "?g", "?g???", "??r?????", "??g?", "??", "yy?v?o", "???v", "b?g??", "?y??v?or", "????r?o", "??", "?????", "?r??v?r"];

            _rawData = FileImporter.ImportFile("Files/Day4.txt");
        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var instructions = 0;


            foreach (var barcode in _rawData)
            {

                var uniqueChars = barcode.Where(o => o != '?').Distinct().Count();

                // we can shortcut if there is only 1 fixed character or there are no fixed characters
                if (uniqueChars < 2)
                {
                    instructions++;
                    continue;
                }

                // otherwise we need to find the shortest length where each unique character have moduli that no _different_ character has.
                for (var i = uniqueChars; i <= barcode.Length; i++)
                {
                    HashSet<(char letter, int modulus)> moduli = [.. barcode.Index().Where(o => o.Item != '?').Select(o => (o.Item, o.Index % i))];

                    if (moduli.Select(o => o.modulus).Distinct().Count() == moduli.Count)
                    {
                        instructions += i;
                        break;
                    }
                }
            }

            sw.Stop();
            return $"{instructions} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();
            var instructions = 0;

            var barcode = string.Concat(_rawData.Select(o => o.Trim()));
            var uniqueChars = barcode.Where(o => o != '?').Distinct().Count();

            // we can shortcut if there is only 1 fixed character or there are no fixed characters
            if (uniqueChars < 2)
            {
                instructions++;
                sw.Stop();
                return $"{instructions} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
            }

            for (var i = uniqueChars; i <= barcode.Length; i++)
            {
                HashSet<(char letter, int modulus)> moduli = [.. barcode.Index().Where(o => o.Item != '?').Select(o => (o.Item, o.Index % i))];

                if (moduli.Select(o => o.modulus).Distinct().Count() == moduli.Count)
                {
                    instructions += i;
                    break;
                }
            }

            sw.Stop();
            return $"{instructions} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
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
