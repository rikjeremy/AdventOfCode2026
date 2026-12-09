using AdventOfCode2026.Helpers;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace AdventOfCode2026
{
    internal class Day7 : IDisposable
    {
        private readonly List<string> _rawData = [];
        private readonly Dictionary<string, List<PointInstruction>> _parsedInstructions = [];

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

                    if (!_parsedInstructions.ContainsKey(parsed.PointName))
                    {
                        _parsedInstructions.Add(parsed.PointName, []);
                    }

                    _parsedInstructions[parsed.PointName].Add(parsed);


                    if (_parsedInstructions[parsed.PointName].Count > 1 && _parsedInstructions[parsed.PointName].Any(o=>o.ResolvedLocation != string.Empty))
                    {
                        var loc = _parsedInstructions[parsed.PointName].First(o => o.ResolvedLocation != string.Empty).ResolvedLocation;

                        foreach (var ins in _parsedInstructions[parsed.PointName].Where(o => o.ResolvedLocation == string.Empty))
                        {
                            ins.ResolvedLocation = loc;
                        }
                    }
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
            var answer = "";

            FixGaps();



            answer = CalculatePoint("X");

            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }


        private void FixGaps()
        {

            HashSet<string> knownPoints = [.. _parsedInstructions.Where(o => o.Value.Any(p => p.ResolvedLocation != string.Empty)).Select(o => o.Key)];
            HashSet<string> noPrimary = [.. _parsedInstructions.Values.SelectMany(o => o.Where(p => p.Action == PointAction.Between)).SelectMany(q => q.Parameter.Split(',')).Where(o => !_parsedInstructions.ContainsKey(o))];
            noPrimary.UnionWith([.. _parsedInstructions.Values.SelectMany(o => o.Where(p => p.Action == PointAction.Offset)).Select(q => q.Parameter.Split(',')[2]).Where(o => !_parsedInstructions.ContainsKey(o))]);
            HashSet<string> unknownPrimaries = [.. _parsedInstructions.Keys.Where(o => !knownPoints.Contains(o))];

            HashSet<string> updated = [];

            do
            {
                updated.Clear();

                foreach (var point in unknownPrimaries)
                {
                    var primary = _parsedInstructions[point];

                    foreach (var p in primary)
                    {
                        List<string> attached = p.Action switch
                        {
                            PointAction.Offset => [p.Parameter.Split(',')[2]],
                            PointAction.Between => [.. p.Parameter.Split(',')],
                            _ => []
                        };

                        if (attached.All(o => knownPoints.Contains(o)))
                        {
                            CalculateIsolated(p);
                            updated.Add(point);
                            break;
                        }
                    }
                    
                    if (primary.Count > 1 && updated.Contains(point))
                    {
                        var loc = primary.First(o => o.ResolvedLocation != string.Empty).ResolvedLocation;
                        foreach (var p in primary.Where(o => o.ResolvedLocation == string.Empty))
                        {
                            p.ResolvedLocation = loc;
                        }
                    }

                }

                foreach (var point in updated)
                {

                    knownPoints.UnionWith(updated);
                    unknownPrimaries.ExceptWith(updated);
                }
            } while (updated.Count > 0);



            //foreach (var point in noPrimary)
            //{
                



            //}



            //Debugger.Break();


        }

        private void CalculateIsolated(PointInstruction instruction)
        {

            if (instruction.Action == PointAction.Offset)
            {
                string[] paramSplit = instruction.Parameter.Split(",", StringSplitOptions.TrimEntries);
                (int x, int y, string from) parameters = (int.Parse(paramSplit[0]), int.Parse(paramSplit[1]), paramSplit[2]);
                var nextPointStr = _parsedInstructions[parameters.from][0].ResolvedLocation;
                string[] pointSplit = nextPointStr.Split(",", StringSplitOptions.TrimEntries);
                (int x, int y) nextPoint = (int.Parse(pointSplit[0]), int.Parse(pointSplit[1]));
                instruction.ResolvedLocation = $"{nextPoint.x + parameters.x}, {nextPoint.y + parameters.y}";
            }

            if (instruction.Action == PointAction.Between)
            {
                string[] paramSplit = instruction.Parameter.Split(",", StringSplitOptions.TrimEntries);
                (string first, string second) parameters = (paramSplit[0], paramSplit[1]);
                var firstPointStr = _parsedInstructions[parameters.first][0].ResolvedLocation;
                var secondPointStr = _parsedInstructions[parameters.second][0].ResolvedLocation;

                string[] firstPointSplit = firstPointStr.Split(",", StringSplitOptions.TrimEntries);
                (int x, int y) firstPoint = (int.Parse(firstPointSplit[0]), int.Parse(firstPointSplit[1]));

                string[] secondPointSplit = secondPointStr.Split(",", StringSplitOptions.TrimEntries);
                (int x, int y) secondPoint = (int.Parse(secondPointSplit[0]), int.Parse(secondPointSplit[1]));

                int x = Math.Min(firstPoint.x, secondPoint.x) + (Math.Abs(firstPoint.x - secondPoint.x) / 2);
                int y = Math.Min(firstPoint.y, secondPoint.y) + (Math.Abs(firstPoint.y - secondPoint.y) / 2);

                instruction.ResolvedLocation = $"{x},{y}";
            }
        }


        private string CalculatePoint(string name)
        {
            // start of part 2 - will come back to this
            //if(!_parsedInstructions.TryGetValue(name, out var currPoints))
            //{
            //    currPoints = FixBreak(name);
            //    _parsedInstructions.Add(name, currPoints);
            //}

            var currPoints = _parsedInstructions[name];

            foreach (var currPoint in currPoints)
            {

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
            }

            if (currPoints.Select(o=>o.ResolvedLocation).Distinct().Count() != 1)
            {
                Debugger.Break();
            }



            return currPoints[0].ResolvedLocation;

        }

        //private List<PointInstruction> FixBreak(string name)
        //{
        //     List<KeyValuePair<string,List<PointInstruction>>> LinkedInstructions = [.. _parsedInstructions.Where(o=>o.Value.Any(p=>p.Parameter.Split(',').Contains(name)))];

        //    //WIP


        //    Debugger.Break();

        //    return [];
        //}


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
