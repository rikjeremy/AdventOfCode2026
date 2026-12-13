using AdventOfCode2026.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Day9 : IDisposable
    {
        private readonly List<string> _rawData = [];


        public Day9()
        {
            // test data
            //_rawData = ["..........", ".|.F..|...", "..|....-..", "...L.F-..J", "L...#...-.", ".....-...|", "..7#L..|..", "|.........", "..||..-.-.", ".........."];

            _rawData = FileImporter.ImportFile("Files/Day9.txt");


        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var answer = 0L;

            List<List<char>> grid = [];

            for (var row = 0; row < _rawData.Count; row++)
            {
                List<char> rowArr = [.. _rawData[row]];
                grid.Add(rowArr);
            }

            // corners
            if (grid[0][0] == '.') grid[0][0] = 'F'; //TL
            if (grid[0][_rawData[0].Length - 1] == '.') grid[0][_rawData[0].Length - 1] = '7'; //TR
            if (grid[_rawData.Count - 1][0] == '.') grid[_rawData.Count - 1][0] = 'L'; //BL
            if (grid[_rawData.Count - 1][_rawData[0].Length - 1] == '.') grid[_rawData.Count - 1][_rawData[0].Length - 1] = 'J'; //BR

            HashSet<char> bottomConnection = ['F', '7', '|'];
            HashSet<char> topConnection = ['L', 'J', '|'];
            HashSet<char> rightConnection = ['L', 'F', '-'];
            HashSet<char> leftConnection = ['7', 'J', '-'];


            int tracksChanged;
            do
            {
                tracksChanged = 0;


                for (var row = 0; row < _rawData.Count; row++)
                {
                    for (var col = 0; col < _rawData[0].Length; col++)
                    {
                        if (grid[row][col] == '.')
                        {

                            // get the orthoganal neighbours
                            var rowup = row - 1;
                            var rowdown = row + 1;
                            var colleft = col - 1;
                            var colright = col + 1;

                            char left = colleft >= 0 ? grid[row][colleft] : 'X';
                            char right = colright < _rawData[0].Length ? grid[row][colright] : 'X';
                            char above = rowup >= 0 ? grid[rowup][col] : 'X';
                            char below = rowdown < _rawData.Count ? grid[rowdown][col] : 'X';

                            bool canconnectUp = bottomConnection.Contains(above);
                            bool canconnectDown = topConnection.Contains(below);
                            bool canconnectLeft = rightConnection.Contains(left);
                            bool canconnectRight = leftConnection.Contains(right);

                            bool maybeConnectUp = above == '.';
                            bool maybeConnectDown = below == '.';
                            bool maybeConnectLeft = left == '.';
                            bool maybeConnectRight = right == '.';

                            bool[] definite = [canconnectUp, canconnectDown, canconnectLeft, canconnectRight];
                            bool[] maybe = [maybeConnectUp, maybeConnectDown, maybeConnectLeft, maybeConnectRight];
                            if (definite.Count(o=>o) == 2 || definite.Count(o => o) + maybe.Count(o => o) == 2)
                            {
                                if (definite.Count(o => o) != 2)
                                {
                                    canconnectUp = canconnectUp | maybeConnectUp;
                                    canconnectDown = canconnectDown | maybeConnectDown;
                                    canconnectLeft = canconnectLeft | maybeConnectLeft;
                                    canconnectRight = canconnectRight | maybeConnectRight;
                                }

                                var newTrack = (canconnectUp, canconnectDown, canconnectLeft, canconnectRight) switch
                                {
                                    (true, true, false, false) => '|',
                                    (true, false, true, false) => 'J',
                                    (true, false, false, true) => 'L',
                                    (false, true, true, false) => '7',
                                    (false, true, false, true) => 'F',
                                    (false, false, true, true) => '-',
                                    _ => '.'
                                };

                                if (newTrack != '.')
                                {
                                    grid[row][col] = newTrack;
                                    tracksChanged++;
                                }
                            }

                        }
                    }
                }

            } while (tracksChanged > 0);

            long totalTime = 0;
            var vertPos = -1;
            foreach (var row in grid)
            {
                vertPos++;
                var hozPos = -1000;
                foreach (var c in row)
                {
                    hozPos += 1000;
                    var fact = 1 + vertPos + hozPos;

                    var start = c switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0
                    };

                    totalTime += start * fact;
                }
            }

            answer = totalTime;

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
