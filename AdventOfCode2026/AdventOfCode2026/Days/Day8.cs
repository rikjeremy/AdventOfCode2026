using AdventOfCode2026.Helpers;
using Microsoft.Win32.SafeHandles;
using System.Collections;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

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

            var seed = _rawData.First(o => o.StartsWith("Seed:")).TrimStart("Seed:").Trim().ToArray();
            long pwStart = 100000000000000 + int.Parse(_rawData.First(o => o.StartsWith("Password start:")).TrimStart("Password start:").Trim());
            var pwLength = int.Parse(_rawData.First(o => o.StartsWith("Password length:")).TrimStart("Password length:").Trim());

            var minLength = pwStart + pwLength;

            List<char> work = [.. seed];

            using (SafeFileHandle handle = File.OpenHandle(@"c:\temp\day7.bin", FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            {

                // write the seed to the file
                var seedPayload = Encoding.ASCII.GetBytes(seed);

                RandomAccess.Write(handle, seedPayload, 0);

                var step = 1;
                do
                {
                    var bytesToRead = step;
                    Span<byte>


                    work.AddRange(work[(step - 1)..(step - 1 + step)].AsEnumerable().Reverse());
                    step++;
                } while (work.Count < minLength);




            }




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
