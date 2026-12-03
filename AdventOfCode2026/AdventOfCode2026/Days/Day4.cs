using AdventOfCode2026.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Numerics;
using System.Text;

namespace AdventOfCode2026
{
    internal class Day4 : IDisposable
    {
        private readonly List<string> _rawData = [];
        private const char TREE = '#';

        public Day4()
        {
            // test data
            

            //_rawData = FileImporter.ImportFile("Files/Day4.txt");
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
