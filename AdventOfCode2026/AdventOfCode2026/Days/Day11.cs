using AdventOfCode2026.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.NetworkInformation;

namespace AdventOfCode2026
{
    internal class Day11 : IDisposable
    {
        private readonly List<string> _rawData = [];

        private readonly List<Instruction> _program = [];


        public Day11()
        {
            // test data
            //_rawData = [
            //    "acc = acc + 48 if acc < 460",
            //    "acc = 1538 - acc",
            //    "acc = 2109 - acc if acc > 1055",
            //    "acc = acc + 513",
            //    "acc = acc + -8 if acc > 1554",
            //    "acc = 3937 - acc",
            //    "acc = 4773 - acc if acc > 2385",
            //    "acc = acc + 1 if acc > 2380",
            //    "acc = 4765 - acc if acc < 2382",
            //    "acc = acc + -1 if acc < 2384",
            //    "acc = 4769 - acc if acc < 2385",
            //    "acc = acc + -359"
            //];


            _rawData = FileImporter.ImportFile("Files/Day11.txt");

            foreach (var instruction in _rawData)
            {
                _program.Add(TokeniseInstruction(instruction));
            }

        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var answer = 0L;

            var acc = 2026L;

            foreach (var instruction in _program)
            {
                var skip = instruction.Comparator switch
                {
                    Comp.GT => acc <= instruction.Parameter3,
                    Comp.LT => acc >= instruction.Parameter3,
                    _ => false
                };

                if (skip)
                {
                    continue;
                }

                long p1 = instruction.Parameter1.HasValue ? instruction.Parameter1.Value : acc;
                long p2 = instruction.Parameter2.HasValue ? instruction.Parameter2.Value : acc;

                acc = instruction.Operation switch
                {
                    Op.Add => p1 + p2,
                    Op.Subtract => p1 - p2,
                    _ => acc
                };
            }

            answer = acc;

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

        private Instruction TokeniseInstruction(string instruction)
        {
            string[] tokens = instruction.Split(' ');

            var ins = new Instruction();

            if (tokens[2] != "acc")
            {
                ins.Parameter1 = long.Parse(tokens[2]);
            }

            ins.Operation = tokens[3] switch
            {
                "+" => Op.Add,
                "-" => Op.Subtract,
                _ => Op.Noop
            };

            if (tokens[4] != "acc")
            {
                ins.Parameter2 = long.Parse(tokens[4]);
            }

            if (tokens.Length == 5)
            {
                return ins;
            }

            ins.Comparator = tokens[7] switch
            {
                "<" => Comp.LT,
                ">" => Comp.GT,
                _ => Comp.Noop
            };

            ins.Parameter3 = long.Parse(tokens[8]);

            return ins;
        }



        private enum Op
        {
            Add,
            Subtract,
            Noop
        }

        private enum Comp
        {
            GT,
            LT,
            Noop
        }

        private class Instruction
        {
            public long? Parameter1 { get; set; }
            public long? Parameter2 { get; set; }
            public Op Operation { get; set; } = Op.Noop;
            public Comp Comparator { get; set; } = Comp.Noop;
            public long? Parameter3 { get; set; }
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
