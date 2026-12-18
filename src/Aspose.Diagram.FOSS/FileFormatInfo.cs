using System;

namespace Aspose.Diagram
{
    /// <summary>
    ///Contains data returned by <see cref="FileFormatUtil"/> file format detection methods. 
    /// </summary>
    public class FileFormatInfo
    {
        internal FileFormatType m_FileFormatType = FileFormatType.Unknown;
        internal bool m_IsEncrypted;
        internal bool m_IsProtectedByRMS;
        internal Guid m_Clsid;            

        /// <summary>
        /// Gets whether the file is protected by Microsoft Rights Management Server.
        /// </summary>
        internal bool IsProtectedByRMS
        {
            get { return m_IsProtectedByRMS; }
        }
        /// <summary>
        /// Returns true if the document is encrypted and requires a password to open. 
        /// </summary>
        internal bool IsEncrypted
        {
            get { return m_IsEncrypted; }
        }
        /// <summary>
        /// Gets the detected file format. 
        /// </summary>
        public FileFormatType FileFormatType
        {
            get { return m_FileFormatType; }
        }
        


    }
}
