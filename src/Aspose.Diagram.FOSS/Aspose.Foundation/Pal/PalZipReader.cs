using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace Aspose.Diagram.Pal
{
    /// <summary>
    ///
    /// This class abstracts the ZIP library.
    /// </summary>
    internal class PalZipReader
    {
        public PalZipReader(Stream stream)
        {
            mZipFile = new ZipArchive(stream, ZipArchiveMode.Read, true);
            mZipEntriesEnumerator = mZipFile.Entries.GetEnumerator();
        }

        public bool MoveToNextEntry()
        {
            return mZipEntriesEnumerator.MoveNext();
        }

        public string EntryFileName
        {
            get { return CurrentEntry.FullName; }
        }

        /// <summary>
        /// Extract content of the current zip entry into the specified stream.
        /// </summary>
        public Stream ExtractEntryToStream()
        {
            Stream stream = new MemoryStream();
            using (Stream entryStream = CurrentEntry.Open())
                entryStream.CopyTo(stream);
            return stream;
            //return mZipFile.GetInputStream(CurrentEntry);

        }

        private ZipArchiveEntry CurrentEntry
        {
            get { return (ZipArchiveEntry)mZipEntriesEnumerator.Current; }
        }

        /// <summary>
        /// Although <see cref="ZipArchive"/> is IDisposable, it is not responsible for any resources in our case hence we don't dispose it.
        /// </summary>
        private readonly ZipArchive mZipFile;
        private readonly IEnumerator<ZipArchiveEntry> mZipEntriesEnumerator;
    }
}
