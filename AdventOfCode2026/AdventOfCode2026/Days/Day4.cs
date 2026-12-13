using AdventOfCode2026.Helpers;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace AdventOfCode2026
{
    internal class Day4 : IDisposable
    {
        private readonly List<string> _rawData = [];


        public Day4()
        {
            // test data
            //_rawData = ["rgbrgbrgbr"];
            //_rawData = ["?rv"];
            //_rawData = ["o??v???y"];
            //_rawData = ["??bg?v??"];
            //_rawData = ["??b?????"];
            //_rawData = ["???"];

            //_rawData = ["rro??", "?g", "?g???", "??r?????", "??g?", "??", "yy?v?o", "???v", "b?g??", "?y??v?or", "????r?o", "??", "?????", "?r??v?r"];

            _rawData = FileImporter.ImportFile("Files/Day4.txt");
        }

        public string CalculatePt1()
        {
            var sw = Stopwatch.StartNew();
            var instructions = 0;


            foreach (var barcode in _rawData)
            {
                instructions += GetInstructionCount(barcode);
            }

            sw.Stop();
            return $"{instructions} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        public string CalculatePt2()
        {
            var sw = Stopwatch.StartNew();

            var barcode = string.Concat(_rawData.Select(o => o.Trim()));

            var instructions = GetInstructionCount(barcode);

            sw.Stop();
            return $"{instructions} in {sw.Elapsed.TotalMilliseconds:#,##0.00}ms";
        }

        private static int GetInstructionCount(string barcode)
        {
            //convert to ascii bytes for 1 byte per char
            var bytes = Encoding.ASCII.GetBytes(barcode);

            // charcters we've seen by byte so we don't have to keep reallocating
            // we'll only use a small subset 
            var seen = new bool[256];
            var uniqueCount = 0;
            List<(int index, byte b)> fixedPositions = [];

            // store information about characters we know about and count the unique ones
            foreach (var idx in bytes.Index())
            {
                if (idx.Item != (byte)'?')
                {
                    if (!seen[idx.Item])
                    {
                        seen[idx.Item] = true;
                        uniqueCount++;
                    }
                    fixedPositions.Add((idx.Index, idx.Item));
                }
            }

            // we can shortcut if there is only 1 fixed character or there are no fixed characters
            // both these can be fulfilled by 1 instruction (just the fixed one or a random one if no fixed)
            if (uniqueCount < 2)
            {
                return 1;
            }

            // otherwise we need to find the shortest length where each unique character have moduli that no _different_ character has.
            // ownerAtMod track which character has been first detected at each modulus
            // give it an allocation of the maximum possible length
            List<byte> ownerAtMod = [.. Enumerable.Repeat((byte)0, bytes.Length)];

            // step through the code - we can skip the count of unique characters as it will never be shorter than that.
            for (var i = uniqueCount; i <= barcode.Length; i++)
            {
                // control in case we shortcut the inner loop c#14 doesn't support labelled breaks & continues
                var contloop = false;

                // reset the ownerAtMod collection - this keeps the allocation but resets the contents to default value (0 for a byte)
                CollectionsMarshal.AsSpan(ownerAtMod).Clear();

                // go through the known characters
                foreach (var f in fixedPositions)
                {
                    var rem = f.index % i;
                    var existing = ownerAtMod[rem];

                    if (existing == 0)
                    {
                        // we haven't seen it yet... claim the modulus!
                        ownerAtMod[rem] = f.b;
                    }
                    else if (existing != f.b)
                    {
                        // we have a collision (different char same modulus)
                        // go to the next iteration of the outer loop
                        contloop = true;
                        break;
                    }
                }

                // we don't want to return unless we got here naturally
                if (!contloop)
                    return i;

            }
            // if we got here there is no real answer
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
