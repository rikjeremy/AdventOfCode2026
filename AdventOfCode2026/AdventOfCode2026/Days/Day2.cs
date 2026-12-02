using AdventOfCode2026.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026
{
    internal class Day2 : IDisposable
    {
        private bool disposedValue;
        private readonly List<char> _waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
        private readonly List<string> _rawData = [];

        public Day2()
        {
            // test data
            //_rawData = ["obbvb"];
            //_rawData = ["roygbv"];
            //_rawData = ["vbgyor"];
            //_rawData = ["vvvvvv"];

            _rawData = FileImporter.ImportFile("Files/Day2.txt");
        }

        public string CalculatePt1()
        {
            long totalCount = 0;
            char currentChar = _waypoints[0];
            foreach (char c in _rawData[0])
            {
                totalCount += CountToNext(currentChar, c);
                currentChar = c;
            }
            return totalCount.ToString();
        }

        public string CalculatePt2()
        {
            throw new NotImplementedException();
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

        #region IDisposable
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
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
