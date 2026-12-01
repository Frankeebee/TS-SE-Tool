using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TS_SE_Tool.Save.Items
{
    internal class SiiNBlockCore
    {
        internal List<string> UnidentifiedLines = new List<string>();

        private readonly HashSet<string> RawPreservedTags = new HashSet<string>(StringComparer.Ordinal);

        internal bool IsRawPreserved(string tagLine)
        {
            return !string.IsNullOrEmpty(tagLine) && RawPreservedTags.Contains(tagLine);
        }

        internal void removeWritenBlock(string _input)
        {
            TSSET_Help.fmRemoveWritenBlock(_input);
        }

        /// <summary>
        /// Keeps the original line when a value cannot be represented by the tool's
        /// in-memory model. OriginalBlockMerge gives the final duplicate tag priority.
        /// </summary>
        /// <remarks>
        /// Every block class marks the two 1.62 adaptations with a bare tag so the pattern
        /// stays greppable without repeating the explanation in ~100 places:
        /// <c>[fallback]</c> - the tag is unknown to this class, so the entire original line
        /// is parked in <see cref="UnidentifiedLines"/> and written back verbatim by PrintOut.
        /// <c>[fix]</c> - one unparsable attribute no longer aborts the rest of the block
        /// (upstream used break, which silently dropped every following field).
        /// The same rules are described once more in SiiNunit.PrintOut.
        /// </remarks>
        internal void PreserveRawLine(string currentLine)
        {
            if (string.IsNullOrEmpty(currentLine)) return;

            int separator = currentLine.IndexOf(':');
            if (separator > 0)
            {
                RawPreservedTags.Add(currentLine.Substring(0, separator).Trim());
            }

            if (!UnidentifiedLines.Contains(currentLine))
            {
                UnidentifiedLines.Add(currentLine);
            }
        }

        internal string WriteUnidentifiedLines()
        {
            return String.Join(Environment.NewLine, UnidentifiedLines);
        }

        internal string WriteErrorMsg(string _message, string _tagLine, string _dataLine)
        {
            return _message + Environment.NewLine + this.GetType().Name.ToLower() + " | " + _tagLine + " = " + _dataLine;
        }

        internal string WriteErrorMsg( string _tagLine, string _dataLine)
        {
            return this.GetType().Name.ToLower() + " | " + _tagLine + " = " + _dataLine;
        }
    }
}
