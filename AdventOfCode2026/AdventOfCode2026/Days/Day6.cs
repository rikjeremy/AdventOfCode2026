using AdventOfCode2026.Helpers;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace AdventOfCode2026
{
    internal class Day6 : IDisposable
    {
        private readonly List<string> _rawData = [];

        public Day6()
        {
            // test data

            //_rawData = ["7-8", "6-9,8", "1-4,6", "5-7,6,2", "9-2,4", "3-1", "8-3"];


            _rawData = FileImporter.ImportFile("Files/Day6.txt");

        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var answer = 0;

            Dictionary<int, HashSet<int>> connections = GetAllConnections(_rawData);

            var gridSize = (((int)Math.Sqrt(connections.Count) - 1) / 2) + 1;
            int[,] grid = new int[gridSize, gridSize];

            // pick a random corner to start with
            grid[0, 0] = connections.First(o => o.Value.Count == 2).Key;

            HashSet<int> used = [grid[0, 0]];

            int lcd = 0;
            //walk diagonally to the middle
            do
            {
                // calulate 1 down and 1 left
                var nextOrth = connections.Where(o => o.Value.Contains(grid[lcd, lcd]) && !used.Contains(o.Key)).ToList();

                // we can place these randomly because we're not constructing the full grid we just need to know neighbours
                grid[lcd, lcd + 1] = nextOrth[0].Key;
                grid[lcd + 1, lcd] = nextOrth[1].Key;

                used.UnionWith(nextOrth.Select(o => o.Key));

                //get the next diagonal

                grid[lcd + 1, lcd + 1] = connections.First(o => o.Value.IsProperSupersetOf(nextOrth.Select(o => o.Key)) && !used.Contains(o.Key)).Key;
                used.Add(grid[lcd + 1, lcd + 1]);
                lcd++;


            } while (grid[gridSize - 1, gridSize - 1] == 0);

            answer = grid[gridSize - 1, gridSize - 1];

            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();
            var answer = string.Empty;

            Dictionary<int, HashSet<int>> connections = GetAllConnections(_rawData);
            var gridSize = (int)Math.Sqrt(connections.Count - 1) + 1;
            int[,] grid = new int[gridSize, gridSize];

            Dictionary<int, (int x, int y)> referencePoints = [];

            // we're probably going to need the whole grid this time
            // pick a random corner to start with
            grid[0, 0] = connections.First(o => o.Value.Count == 2).Key;

            HashSet<int> used = [grid[0, 0]];

            // top row
            for (int i = 1; i < gridSize; i++)
            {
                grid[i, 0] = connections.First(o => o.Value.Count < 4 && o.Value.Contains(grid[i - 1, 0]) && !used.Contains(o.Key)).Key;
                used.Add(grid[i, 0]);
            }

            // rest of the rows
            for (int y = 1; y < gridSize; y++)
            {
                for (int x = 0; x < gridSize; x++)
                {
                    List<int> links = [grid[x, y - 1]];

                    if (x != 0)
                    {
                        links.Add(grid[x - 1, y]);
                    }

                    grid[x, y] = connections.First(o => o.Value.IsProperSupersetOf(links) && !used.Contains(o.Key)).Key;
                    used.Add(grid[x, y]);

                    if (Enumerable.Range(1,3).Contains(grid[x,y]) || grid[x,y] == 2026)
                    {
                        referencePoints.Add(grid[x, y], (x, y));
                    }
                    if (referencePoints.Count == 4)
                    {
                        break;
                    }
                }
                if (referencePoints.Count == 4)
                {
                    break;
                }
            }

            // does it need to be flipped?

            var angle12 = Math.Atan2(referencePoints[1].y - referencePoints[2].y, referencePoints[1].x - referencePoints[2].x) * (180 / Math.PI);
            var angle13 = Math.Atan2(referencePoints[1].y - referencePoints[3].y, referencePoints[1].x - referencePoints[3].x) * (180 / Math.PI);
            var clockwiseLights = IsClockwise(angle12, angle13);
            
            var targetAngle12 = Math.Atan2(30 - 59, 47 - 29) * (180 / Math.PI);
            var targetAngle13 = Math.Atan2(30 - 35, 47 - 56) * (180 / Math.PI);
            
            var clockwiseTarget = IsClockwise(targetAngle12, targetAngle13);

            if (clockwiseLights != clockwiseTarget)
            {
                // points reversed - needs to be flipped
                // flip it on the vertical axis - we can rotate it if necessary afterwards

                var centreline = (int)Math.Ceiling(gridSize / 2m);

                foreach (var point in referencePoints)
                {
                    if (point.Value.x == centreline)
                    {
                        continue;
                    }

                    var newPoint = (centreline + -(point.Value.x - centreline), point.Value.y);

                    referencePoints[point.Key] = newPoint;
                }
            }

            // We can imply that scaling is not an issue from the wording
            //"Directly connected lights are all the same distance apart, and the wires neatly form squares with lights at the corners."

            //Do we need to rotate?
            //compare the angles again.
            angle12 = Math.Atan2(referencePoints[1].y - referencePoints[2].y, referencePoints[1].x - referencePoints[2].x) * (180 / Math.PI);
            
            if (angle12 != targetAngle12)
            {
                // we need to rotate
                var diffAngle12 = Math.Abs(angle12 - targetAngle12);

                // it's a square, we can use this for both x and y
                var centreline = (int)Math.Ceiling(gridSize / 2m);

                //we're restricted to 90deg rotations on a square grid
                // it's also an odd sized grid so we don't have to compensate for a half centrepoint
                foreach (var point in referencePoints)
                {

                    var dx = point.Value.x - centreline;
                    var dy = point.Value.y - centreline;

                    var newCoord = diffAngle12 switch
                    {
                        90 => (centreline - dy, centreline + dx),
                        180 => (centreline - dx, centreline - dy),
                        270 => (centreline + dy, centreline - dx),
                        _ => (point.Value.x, point.Value.y)
                    };
                }
            }

            // do we need to translate?
            if (referencePoints[1] != (47, 30))
            {
                // yes... yes we do
                var dx = 47 - referencePoints[1].x;
                var dy = 30 - referencePoints[1].y;

                foreach (var point in referencePoints)
                {
                    var newPoint = (point.Value.x + dx, point.Value.y + dy);
                    referencePoints[point.Key] = newPoint;
                }

            }

            answer = $"{referencePoints[2026].x},{referencePoints[2026].y}";



            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        private static bool IsClockwise(double angle12, double angle13)
        {
            var backAngle12 = angle12 >= 0 ? angle12 - 180 : angle12 + 180;
            return angle12 >= 0 ? angle13 > angle12 || angle13 < backAngle12 : angle13 > angle12 && angle13 < backAngle12;
        }

        private static Dictionary<int, HashSet<int>> GetAllConnections(List<string> data)
        {
            Dictionary<int, HashSet<int>> connections = [];

            foreach (var connection in data)
            {
                var currRecord = connection.Split('-');
                var currNode = int.Parse(currRecord[0]);
                var currNodeConns = currRecord[1].Split(',').Select(o => int.Parse(o)).ToList();

                if (!connections.ContainsKey(currNode))
                {
                    connections.Add(currNode, []);
                }

                // primary connection
                connections[currNode].UnionWith(currNodeConns);

                //reciprocal connections
                foreach (var conn in currNodeConns)
                {
                    if (!connections.ContainsKey(conn))
                    {
                        connections.Add(conn, []);
                    }

                    connections[conn].Add(currNode);
                }
            }

            return connections;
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
