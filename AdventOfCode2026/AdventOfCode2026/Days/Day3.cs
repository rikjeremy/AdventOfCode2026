using AdventOfCode2026.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Text;

namespace AdventOfCode2026
{
    internal class Day3 : IDisposable
    {
        private readonly List<string> _rawData = [];
        private const char TREE = '#';

        public Day3()
        {
            // test data
            //_rawData = ["#...#", ".....", ".....", ".....", "#...#"];
            //_rawData = [".#..#", ".....", ".....", ".#..#", "....."];
            //_rawData = [".....", ".....", ".##..", ".##..", "....."];
            _rawData = ["#.###", ".##.#", "##.##", ".#.#.", ".##.#"];

            //_rawData = ["#..#", ".##.", ".##.", "#..#"];
            //_rawData = ["#...#", ".....", "..#.#", ".....", "#.#.#"];
            //_rawData = ["#...#..", ".......", "..#...#", ".......", "#...#..", ".......", "..#...#"];
            //_rawData = [".##..", ".##.#", ".....", "#.##.", "..##."];

            //_rawData = ["#.#.#", ".....", "#.#.#", ".....", "#.#.#"];

            //_rawData = ["#####", "#####", "#####", "#####", "#####"];



            //_rawData = FileImporter.ImportFile("Files/Day3.txt");
        }

        public string CalculatePt1()
        {
            var squares = 0;

            for (var currentRow = 0; currentRow < _rawData.Count - 1; currentRow++)
            {
                var row = _rawData[currentRow];
                var indexes = new List<int>();
                for (var currentColumn = 0; currentColumn < row.Length; currentColumn++)
                {
                    if (row[currentColumn] == TREE)
                    {
                        indexes.Add(currentColumn);
                    }
                }

                for (var i = 0; i < indexes.Count - 1; i++)
                {
                    var offset = indexes[i + 1] - indexes[i];
                    if (currentRow + offset < _rawData.Count && _rawData[currentRow + offset][indexes[i]] == TREE && _rawData[currentRow + offset][indexes[i+1]] == TREE)
                    {
                        squares++;
                    }
                }

            }

            return squares.ToString();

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
