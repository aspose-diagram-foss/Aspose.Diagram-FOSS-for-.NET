using System;
using System.IO;

namespace Aspose.Diagram.Ss
{
    /// <summary>
    /// Structured storage sector related constants and functions.
    /// </summary>
    internal class Sector
    {
        /// <summary>
        /// Converts sector index into offset in the structured storage.
        /// </summary>
        internal static long SectorToOffset(uint sect, bool isNormalSector)
        {
            if (isNormalSector)
                return ((sect + 1) * SectorSize);
            else
                return (sect * MiniSectorSize);
        }

        internal static uint OffsetToSector(long offset, bool isNormalSector)
        {
            if (isNormalSector)
                return (uint)((offset / SectorSize) - 1);
            else
                return (uint)(offset / MiniSectorSize);
        }

        /// <summary>
        /// Writes free sector fat entries to pad to sector size.
        /// </summary>
        internal static void PadFreeSect(BinaryWriter writer)
        {
            while (writer.BaseStream.Position % SectorSize != 0)
                writer.Write((UInt32)FatEntryType.FreeSect);
        }

        /// <summary>
        /// Normal sector size.
        /// </summary>
        internal const int SectorSize = 512;
        /// <summary>
        /// Mini stream sector size.
        /// </summary>
        internal const int MiniSectorSize = 64;
        /// <summary>
        /// Size of one entry (sect) in fat or in difat.
        /// </summary>
        internal const int EntrySize = 4;
        /// <summary>
        /// How many entries in a FAT sector.
        /// </summary>
        internal const int FatEntriesInSector = SectorSize / EntrySize;
        /// <summary>
        /// One entry at the end is used to chain to next DIFAT block.
        /// </summary>
        internal const int DifatEntriesInSector = FatEntriesInSector - 1;
    }
}
