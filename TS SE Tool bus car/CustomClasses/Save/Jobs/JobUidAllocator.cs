using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace TS_SE_Tool.Save.Jobs
{
    /// <summary>
    /// Allocates fresh <c>_nameless.x.y.z</c> ids for blocks that did not exist when
    /// the savefile was loaded (new job offers).
    ///
    /// The id layout is three groups of hex numbers. <see cref="TS_SE_Tool.FormMain.GetSpareNameless"/>
    /// does the same for vehicle accessories, but it needs an open window - this
    /// version works on a plain <see cref="Items.SiiNunit"/> so probes can use it.
    /// </summary>
    internal static class JobUidAllocator
    {
        private const string Prefix = "_nameless.";

        /// <summary>Next unused id. Never collides with an id already in the savefile.</summary>
        internal static string Next(Items.SiiNunit _sii, int _step = 0x10)
        {
            if (_sii == null) throw new ArgumentNullException("_sii");

            string highest = "";
            BigInteger highestValue = BigInteger.MinusOne;
            int groups = 3;

            foreach (string key in _sii.SiiNitems.Keys)
            {
                BigInteger value;
                if (!TryParse(key, out value)) continue;

                if (value > highestValue)
                {
                    highestValue = value;
                    highest = key;
                    groups = key.Substring(Prefix.Length).Split('.').Length;
                }
            }

            if (highest.Length == 0)
            {
                // Empty savefile - start from a value far away from the reserved low ids.
                return Prefix + "1.0.0";
            }

            string[] parts = highest.Substring(Prefix.Length).Split('.');
            long[] numbers = new long[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                long parsed;
                numbers[i] = long.TryParse(parts[i], System.Globalization.NumberStyles.HexNumber,
                                           System.Globalization.CultureInfo.InvariantCulture, out parsed)
                             ? parsed : 0;
            }

            // Increment the last group, carrying into the previous ones on overflow.
            int index = numbers.Length - 1;
            numbers[index] += _step;

            while (index > 0 && numbers[index] > 0xFFFF)
            {
                numbers[index] -= 0x10000;
                numbers[index - 1] += 1;
                index--;
            }

            StringBuilder sb = new StringBuilder(Prefix);
            for (int i = 0; i < numbers.Length; i++)
            {
                if (i > 0) sb.Append('.');
                sb.Append(numbers[i].ToString("x"));
            }

            string candidate = sb.ToString();

            // Extremely unlikely, but never hand out an id that is already taken.
            while (_sii.SiiNitems.ContainsKey(candidate))
            {
                numbers[numbers.Length - 1] += _step;
                sb.Length = Prefix.Length;
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (i > 0) sb.Append('.');
                    sb.Append(numbers[i].ToString("x"));
                }
                candidate = sb.ToString();
            }

            return candidate;
        }

        private static bool TryParse(string _key, out BigInteger _value)
        {
            _value = BigInteger.MinusOne;

            if (string.IsNullOrEmpty(_key)) return false;
            if (!_key.StartsWith(Prefix, StringComparison.Ordinal)) return false;

            string[] parts = _key.Substring(Prefix.Length).Split('.');

            if (parts.Length < 1 || parts.Length > 4) return false;

            BigInteger acc = BigInteger.Zero;

            foreach (string part in parts)
            {
                if (part.Length == 0 || part.Length > 8) return false;

                BigInteger group;
                if (!BigInteger.TryParse(part, System.Globalization.NumberStyles.HexNumber,
                                         System.Globalization.CultureInfo.InvariantCulture, out group))
                    return false;

                acc = (acc << 16) + group;
            }

            _value = acc;
            return true;
        }
    }
}
