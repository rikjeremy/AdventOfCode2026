using AdventOfCode2026.Helpers;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Day5 : IDisposable
    {
        private readonly List<string> _rawData = [];
        private readonly List<string> _buttons = [];

        private int _currentDepth;

        public Day5()
        {
            // test data
            //_rawData = ["[9] [*9] [/2] [1->9] [oct] [bksp]"];


            _rawData = FileImporter.ImportFile("Files/Day5.txt");
            _buttons = [.. _rawData[0].Split(' ', StringSplitOptions.TrimEntries).Select(o => o.Replace("[", "").Replace("]", ""))];

        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var answer = 0;

            Dictionary<string, bool> modifiesZero = _buttons.ToDictionary(k => k, v => ExecuteButton(0, v) != 0);
            HashSet<int> permValues = [];

            // Start at 0, with no max single value but a 3 button depth limit.
            CalculatePermutations(0, permValues, 0, 3);

            answer = permValues.Sum();

            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();
            long answer;

            HashSet<int> permValues = [];

            // Start at 0, with a max single value of 9999 and no depth limit.
            CalculatePermutations(0,  permValues, 9999, 0);

            answer = permValues.Sum();

            sw.Stop();
            return $"{answer} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        private void CalculatePermutations(int startingValue, HashSet<int> values, int maxValue, int maxDepth)
        {
            _currentDepth++;
            if (maxDepth > 0 && _currentDepth > maxDepth)
            {
                // Too deep ... away with you
                _currentDepth--;
                return;
            }

            foreach (var button in _buttons)
            {
                var newValue = ExecuteButton(startingValue, button);

                if (maxValue > 0 && newValue > maxValue)
                {
                    // Too big ... move along.
                    _currentDepth--;
                    continue;
                }

                if (maxDepth <= 0 && values.Contains(newValue))
                {
                    //If we don't have a max depth, then this limits the recursion depth by stopping paths we have seen
                    //If max depth is set - it excludes based on paths that haven't been fully explored causing valid paths to be missed
                    _currentDepth--;
                    continue;
                }

                values.Add(newValue);
                CalculatePermutations(newValue, values, maxValue, maxDepth);
            }
            _currentDepth--;
        }

        private int ExecuteButton(int start, string button)
        {
            int res = start;

            if (button.Length == 1)
            {
                if (res == 0)
                {
                    res = int.Parse(button);
                    return res;
                }

                res = (res * 10) + int.Parse(button);
                return res;
            }

            if (button.Length == 2)
            {
                int value = int.Parse(button[1].ToString());

                res = button[0] switch
                {
                    '*' => res * value,
                    '/' => (int)Math.Floor((decimal)res / value),
                    _ => res
                };

                return res;
            }

            if (button.Length == 3)
            {
                res = int.Parse(Convert.ToString(res, 8));
                return res;
            }

            if (button.Length == 4)
            {
                // both these are easier as string manipulations
                var resStr = res.ToString();

                if (button == "bksp")
                {
                    res = resStr.Length switch
                    {
                        1 => 0,
                        > 1 => int.Parse(resStr[..^1]),
                        _ => 0
                    };

                    return res;
                }

                if (button[1..3] == "->")
                {
                    return int.Parse(resStr.Replace(button[0], button[^1]));
                }
            }

            return 0;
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
                    _buttons.Clear();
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
