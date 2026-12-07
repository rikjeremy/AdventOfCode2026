using AdventOfCode2026.Helpers;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Day7 : IDisposable
    {
        private readonly List<string> _rawData = [];
        private readonly Dictionary<string, PointInstruction> _parsedInstructions = [];

        public Day7()
        {
            // test data
            //_rawData = [
            //    "A is at 10606,13707",
            //    "B is +17,-161 from A",
            //    "C is -91,+60 from D",
            //    "E is at 10379,13888",
            //    "G is +0,-0 from H",
            //    "SHOVEL is between F and C",
            //    "F is at 9960,13817",
            //    "D is between E and B",
            //];

            _rawData = FileImporter.ImportFile("Files/Day7.txt");

            foreach (var instruction in _rawData)
            {
                var parsed = ParsePointInstruction(instruction);
                if (parsed != null)
                {
                    _parsedInstructions.Add(parsed.PointName, parsed);
                }
            }
        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var answer = "";

            answer = CalculatePoint("SHOVEL");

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


        private string CalculatePoint(string name)
        {
            var currPoint = _parsedInstructions[name];

            if (currPoint.ResolvedLocation != "")
            {
                return currPoint.ResolvedLocation;
            }

            if (currPoint.Action == PointAction.Offset)
            {
                string[] paramSplit = currPoint.Parameter.Split(",", StringSplitOptions.TrimEntries);
                (int x, int y, string from) parameters = (int.Parse(paramSplit[0]), int.Parse(paramSplit[1]), paramSplit[2]);
                var nextPointStr = CalculatePoint(parameters.from);
                string[] pointSplit = nextPointStr.Split(",", StringSplitOptions.TrimEntries);
                (int x, int y) nextPoint = (int.Parse(pointSplit[0]), int.Parse(pointSplit[1]));
                currPoint.ResolvedLocation = $"{nextPoint.x + parameters.x}, {nextPoint.y + parameters.y}";
            }

            if (currPoint.Action == PointAction.Between)
            {
                string[] paramSplit = currPoint.Parameter.Split(",", StringSplitOptions.TrimEntries);
                (string first, string second) parameters = (paramSplit[0], paramSplit[1]);
                var firstPointStr = CalculatePoint(parameters.first);
                var secondPointStr = CalculatePoint(parameters.second);

                string[] firstPointSplit = firstPointStr.Split(",", StringSplitOptions.TrimEntries);
                (int x, int y) firstPoint = (int.Parse(firstPointSplit[0]), int.Parse(firstPointSplit[1]));

                string[] secondPointSplit = secondPointStr.Split(",", StringSplitOptions.TrimEntries);
                (int x, int y) secondPoint = (int.Parse(secondPointSplit[0]), int.Parse(secondPointSplit[1]));

                int x = Math.Min(firstPoint.x, secondPoint.x) + (Math.Abs(firstPoint.x - secondPoint.x) / 2);
                int y = Math.Min(firstPoint.y, secondPoint.y) + (Math.Abs(firstPoint.y - secondPoint.y) / 2);

                currPoint.ResolvedLocation = $"{x},{y}";
            }
            return currPoint.ResolvedLocation;

        }


        private static PointInstruction? ParsePointInstruction(string pointString)
        {
            string[] tokens = pointString.Split(" ");

            PointInstruction point = new () { PointName = tokens[0] };

            if (tokens[2] == "at")
            {
                point.Action = PointAction.Exact;
                point.ResolvedLocation = tokens[3];
                return point;
            }

            if (tokens[2] == "between")
            {
                point.Action = PointAction.Between;
                point.Parameter = $"{tokens[3]},{tokens[5]}";
                return point;
            }

            if (tokens[3] == "from")
            {
                point.Action = PointAction.Offset;
                point.Parameter = $"{tokens[2]},{tokens[4]}";
                return point;
            }

            return null;
            
        }


        private class PointInstruction
        {
            public string PointName { get; set; } = string.Empty;
            public PointAction Action { get; set; }
            public string Parameter { get; set; } = string.Empty;
            public string ResolvedLocation { get; set; } = string.Empty;
        }

        private enum PointAction
        {
            Exact,
            Offset,
            Between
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
                    _parsedInstructions.Clear();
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
