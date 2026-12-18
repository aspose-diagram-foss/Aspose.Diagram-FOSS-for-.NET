using System.IO;
using System.IO.Compression;

namespace Aspose.Diagram.Pal
{
    /// <summary>
    ///
    /// This class abstracts the ZIP library.
    /// </summary>
    internal class PalZipWriter
    {
        public PalZipWriter(Stream dstStream)
        {
            mZipFile = new ZipArchive(dstStream, ZipArchiveMode.Create, true);
        }

        /// <summary>
        /// Adds a new entry to the zip archive.
        /// The caller needs to keep the entry stream open until your call <see cref="Finish"/>.
        /// The caller is responsible for disposing the entry stream after that.
        /// </summary>
        public void AddEntry(string fileName, Stream srcStream)
        {
            ZipArchiveEntry entry = mZipFile.CreateEntry(fileName, CompressionLevel.Optimal);
            using (Stream entryStream = entry.Open())
                srcStream.CopyTo(entryStream);
        }


        /// <summary>
        /// Finalizes writing of the zip archive.
        /// </summary>
        public void Finish()
        {
            mZipFile.Dispose();
        }

        /// <summary>
        /// Although <see cref="ZipArchive"/> is IDisposable, it is not responsible for any resources in our case hence we don't dispose it.
        /// </summary>
        private readonly ZipArchive mZipFile;
    }
}
