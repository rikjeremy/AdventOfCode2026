using AdventOfCode2026.Helpers;
using System.Diagnostics;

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
            //_rawData = ["#.###", ".##.#", "##.##", ".#.#.", ".##.#"];

            //_rawData = ["#..#", ".##.", ".##.", "#..#"];
            //_rawData = ["#...#", ".....", "..#.#", ".....", "#.#.#"];
            //_rawData = ["#...#..", ".......", "..#...#", ".......", "#...#..", ".......", "..#...#"];
            //_rawData = [".##..", ".##.#", ".....", "#.##.", "..##."];

            //_rawData = ["#.#.#", ".....", "#.#.#", ".....", "#.#.#"];

            //_rawData = ["#####", "#####", "#####", "#####", "#####"];

            //_rawData = ["#...#", ".....", ".....", ".....", "#...#"];
            //_rawData = [".#...", "....#", ".....", "#....", "...#."];
            //_rawData = ["..#..", ".....", "#...#", ".....", "..#.."];
            //_rawData = ["....#..", ".......", "#......", ".......", "......#", ".......", "..#...."];

            //_rawData = ["#..#..#", ".......", ".......", "#..#..#", ".......", ".......", "#..#..#"];
            //_rawData = ["..#....", "....#..", ".#....#", "...#...", "#....#.", "..#....", "....#.."];

            //_rawData = ["#.###", ".##.#", "##.##", ".#.#.", ".##.#"];

            //_rawData = ["#######", "#######", "#######", "#######", "#######", "#######", "#######"];

            _rawData = FileImporter.ImportFile("Files/Day3.txt");
        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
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
                    for (var o = i + 1; o < indexes.Count; o++)
                    {
                        var offset = indexes[o] - indexes[i];
                        if (currentRow + offset < _rawData.Count && _rawData[currentRow + offset][indexes[i]] == TREE && _rawData[currentRow + offset][indexes[o]] == TREE)
                        {
                            squares++;
                        }
                    }
                }

            }

            sw.Stop();
            return $"{squares} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();
            var squares = 0;

            var xUpper = _rawData[0].Length - 1;
            var yUpper = _rawData.Count - 1;

            HashSet<(int x, int y)> trees = [];
            HashSet<(int x, int y)> used = [];

            // get coords for every tree
            for (var rowIndex = 0; rowIndex < _rawData.Count; rowIndex++)
            {
                var row = _rawData[rowIndex];
                for (var colIndex = 0; colIndex < row.Length; colIndex++)
                {
                    if (row[colIndex] == TREE)
                    {
                        trees.Add((colIndex, rowIndex));
                    }
                }
            }

            foreach (var tree in trees)
            {
                var maxRow = tree.y + tree.x;
                var potentialFirsts = trees.Where(o => o.x > tree.x && o.y >= tree.y).ToList();
                used.Add(tree);

                foreach (var potTree in potentialFirsts)
                {
                    var xOffset = potTree.x - tree.x;
                    var yOffset = potTree.y - tree.y;

                    var x2 = potTree.x - yOffset;
                    var y2 = potTree.y + xOffset;

                    var x3 = x2 - xOffset;
                    var y3 = y2 - yOffset;

                    if (y2 > yUpper || x3 < 0 || used.Overlaps([(x2, y2), (x3, y3)]))
                    {
                        continue;
                    }

                    if (_rawData[y2][x2] == TREE && _rawData[y3][x3] == TREE)
                    {
                        squares++;
                    }
                }
                
            }

            sw.Stop();
            return $"{squares} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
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
