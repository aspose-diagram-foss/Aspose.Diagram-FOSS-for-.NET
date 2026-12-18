using System;
using System.Text;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// We need this class because we sometimes need to write different line breaks
    /// to match what MS Word is writing. Yet .NET only allows one type of line breaks in the Convert class.
    /// </summary>
    internal class Base64Splitter
    {
        public Base64Splitter(byte[] data, int index, int count)
        {
            mBase64Data = System.Convert.ToBase64String(data, index, count);
        }

        public string GetNext()
        {
            int length = Math.Min(LineLength, mBase64Data.Length - mCurPos);
            string result = mBase64Data.Substring(mCurPos, length);
            mCurPos += length;
            return result;
        }

        public bool IsEof
        {
            get { return mCurPos >= mBase64Data.Length; }
        }

        
            
        private readonly string mBase64Data;
        private int mCurPos;

        private const int LineLength = 76;
    }

}
