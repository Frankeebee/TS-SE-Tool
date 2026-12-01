using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

using TS_SE_Tool.Save.Items;
namespace TS_SE_Tool.Save.DataFormat
{
    class SCS_Color
    {
        internal Color color { get; set; } = Color.FromArgb(0, 0, 0, 0);

        private string rawValue = null;

        internal SCS_Color()
        { }

        public SCS_Color Clone()
        {
            return (SCS_Color) MemberwiseClone();
        }

        internal SCS_Color(int colorInt)
        {
            color = Color.FromArgb(colorInt);
        }

        internal SCS_Color(int alpha, int red, int green, int blue)
        {
            color = Color.FromArgb(alpha, red, green, blue);
        }

        internal SCS_Color(string _input)
        {
            if (_input == "0") return;

            rawValue = _input;
            string text = _input == "nil" ? "4294967295" : _input;
            System.Numerics.BigInteger parsed;
            if (!SaveNumber.TryParseInteger(text, out parsed)) return;
            if (parsed < System.Numerics.BigInteger.Zero) parsed = System.Numerics.BigInteger.Zero;
            if (parsed > new System.Numerics.BigInteger(uint.MaxValue)) parsed = new System.Numerics.BigInteger(uint.MaxValue);
            uint bits = (uint)parsed;
            byte[] bytes = BitConverter.GetBytes(bits);
            color = Color.FromArgb(bytes[3], bytes[0], bytes[1], bytes[2]);
        }

        override public string ToString()
        {
            if (rawValue != null && rawValue != "0") return rawValue;

            string outColorS = "0";

            if (color != Color.FromArgb(0, 0, 0, 0))
                if (color == Color.FromArgb(255, 255, 255, 255))
                    outColorS = "nil";
                else
                {
                    Byte[] bytes = new Byte[] { color.R, color.G, color.B, 255 };
                    uint temp = BitConverter.ToUInt32(bytes, 0);

                    outColorS = temp.ToString();
                }

            return outColorS;
        }
    }
}
