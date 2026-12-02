using AdventOfCode2026.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026
{
    internal class Day3 : IDisposable
    {   
        private readonly List<string> _rawData = [];

        public Day3()
        {
            // test data
            

            _rawData = FileImporter.ImportFile("Files/Day3.txt");
        }

        public string CalculatePt1()
        {
            throw new NotImplementedException();
        }

        public string CalculatePt2()
        {
            throw new NotImplementedException();
        }

        #region IDisposable
        private bool disposedValue;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    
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
