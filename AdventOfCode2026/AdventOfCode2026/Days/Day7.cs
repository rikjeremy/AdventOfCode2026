using AdventOfCode2026.Helpers;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Day7 : IDisposable
    {
        private readonly List<string> _rawData = [];
        
        public Day7()
        {
            // test data
            

            _rawData = FileImporter.ImportFile("Files/Day7.txt");
            
        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var answer = 0;

            

            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();
            var answer = 0;


            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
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
                    _buttons.Clear();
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
