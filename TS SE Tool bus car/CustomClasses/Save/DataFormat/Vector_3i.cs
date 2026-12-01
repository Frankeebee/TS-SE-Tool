using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TS_SE_Tool.Save.Items;
namespace TS_SE_Tool.Save.DataFormat
{
    class Vector_3i
    {
        SaveNumber X { get; set; } = 0;
        SaveNumber Y { get; set; } = 0;
        SaveNumber Z { get; set; } = 0;

        internal Vector_3i()
        { }

        internal Vector_3i(string _input)
        {
            string[] parts = _input.Split(new char[] { '(', ')', ';', ',' }, 4, StringSplitOptions.RemoveEmptyEntries);

            X = SaveNumber.Parse(parts[0].Trim());
            Y = SaveNumber.Parse(parts[1].Trim());
            Z = SaveNumber.Parse(parts[2].Trim());
        }

        override public string ToString()
        {
            // (2147483647, 2147483647, 2147483647)
            return "(" + X.ToString() + ", " + Y.ToString() + ", " + Z.ToString() + ")";
        }

    }
}
