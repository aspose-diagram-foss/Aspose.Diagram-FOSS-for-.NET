using System.IO;
using System.Collections;
using System.Text;

namespace Aspose.Diagram.Ss
{
    /// <summary>
    /// Typed collection of structured storage directory entries.
    /// </summary>
    /// <remarks>
    /// There is no load method here because reading directory is done sector by sector.
    /// </remarks>
    internal class DirEntryCollection
    {
        internal DirEntry this[uint index]
        {
            get { return (DirEntry)mItems[(int)index]; }
            set { mItems[(int)index] = value; }
        }

        internal int Count
        {
            get { return mItems.Count; }
        }

        internal void Add(DirEntry dirEntry)
        {
            mItems.Add(dirEntry);
        }

        /// <summary>
        /// Finds an entry with the specified name among the direct children of the root storage.
        /// </summary>
        internal DirEntry GetEntryInRoot(string name)
        {
            DirEntry child = GetSafe(this[0], this[0].Child);
            return FindEntryInSiblings(child, name);
        }

        private DirEntry FindEntryInSiblings(DirEntry entry, string name)
        {
            if (entry.Name == name)
                return entry;

            DirEntry left = GetSafe(entry, entry.LeftSib);
            if (left != null)
            {
                DirEntry result = FindEntryInSiblings(left, name);
                if (result != null)
                    return result;
            }

            DirEntry right = GetSafe(entry, entry.RightSib);
            if (right != null)
            {
                DirEntry result = FindEntryInSiblings(right, name);
                if (result != null)
                    return result;
            }

            return null;
        }

        /// <summary>
        /// Gets a dir entry if index is not a NoStream value and if index is within the range.
        /// Otherwise returns null.
        /// FIX 15829 - added checking that item's child is not item itself, so preventing endless looping.
        /// </summary>
        internal DirEntry GetSafe(DirEntry parentEntry, uint childIndex)
        {
            if ((childIndex != DirEntry.NoStream) && (childIndex >= 0) && (childIndex < mItems.Count) && 
                (parentEntry != this[childIndex]))
                return this[childIndex];
            else
                return null;
        }

        /// <summary>
        /// Saves directory into a stream, pads it with empty directory entries to a sector boundary.
        /// </summary>
        /// <returns></returns>
        internal MemoryStream ToMemoryStream()
        {
            MemoryStream stream = new MemoryStream();
            BinaryWriter writer = new BinaryWriter(stream, Encoding.Unicode);

            for (uint i = 0; i < mItems.Count; i++)
                this[i].Write(writer);

            //Pad with empty dir entries to the sector boundary.
            DirEntry emptyDirEntry = new DirEntry();
            while (stream.Length % Sector.SectorSize != 0)
                emptyDirEntry.Write(writer);

            return stream;
        }

        private readonly ArrayList mItems = new ArrayList();
    }
}
