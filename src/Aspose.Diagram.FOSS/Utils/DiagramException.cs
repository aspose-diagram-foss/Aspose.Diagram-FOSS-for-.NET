using System;
namespace Aspose.Diagram
{
    /// <summary>
    /// Base class for all Aspose.Diagram exceptions
    /// </summary>
    public class DiagramException : Exception
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="msg"></param>
        public DiagramException(string msg)
            : base(msg)
        {

        }
    }
}