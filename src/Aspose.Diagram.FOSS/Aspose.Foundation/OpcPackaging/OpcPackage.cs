using System.Collections;
using System.IO;
using Aspose.Diagram.Pal;
namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Reads and writes OPC packages. 
    /// Keeps all parts of the package in memory at all times.
    /// </summary>
    internal class OpcPackage : OpcPackageBase
	{
        /// <summary>
        /// Creates a new empty package.
        /// </summary>
        public OpcPackage() { }

        /// <summary>
        /// Opens a package from a file and loads all parts into memory, reads content types and relationships.
        /// </summary>
        public OpcPackage(string filename)
        {
            using (Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                LoadCore(stream);
            }

        }

        /// <summary>
        /// Opens a package from a file and loads all parts into memory, reads content types and relationships.
        /// </summary>
        /// <param name="stream">It is the responsibility of the caller to close the stream.</param>
        public OpcPackage(Stream stream)
        {
            LoadCore(stream);
        }

        /// <summary>
        /// Saves the package into the stream.
        /// </summary>
        /// <param name="stream"></param>
        public override void Save(Stream stream)
        {
            PalZipWriter zipWriter = new PalZipWriter(stream);
            foreach (OpcPackagePart part in Parts)
            {
                part.Stream.Position = 0;
                zipWriter.AddEntry(PartNameToZipName(part.Name), part.Stream);
            }
            zipWriter.Finish();
        }

        /// <summary>
        /// Opens a package from a file and loads all parts into memory, reads content types and relationships.
        /// </summary>
        private void LoadCore(Stream stream)
        {
            LoadParts(stream);
            
            Hashtable contentTypes = ReadContentTypes();
            AssignContentTypesToParts(contentTypes);

            LoadRelationships();
        }

        /// <summary>
        /// Just loads all parts into the parts collection. 
        /// When quits, content types are not yet resolved and relationships are not read.
        /// </summary>
        private void LoadParts(Stream stream)
        {
            PalZipReader zipReader = new PalZipReader(stream);
            
            while (zipReader.MoveToNextEntry())
            {
                OpcPackagePart part = new OpcPackagePart(ZipNameToPartName(zipReader.EntryFileName), "");
                Parts.Add(part);

                part.Stream = zipReader.ExtractEntryToStream();

                part.Stream.Position = 0;
            }
        }

        /// <summary>
        /// Returns a hashtable where the key is either extension or explicit part name and 
        /// the value is the content type.
        /// </summary>
        private Hashtable ReadContentTypes()
        {
            Hashtable contentTypes = new Hashtable();

            OpcPackagePart part = FetchPartByName("/[Content_Types].xml");
            if (part == null)
            {
                return contentTypes;
            }
            AnyXmlReader partReader = new AnyXmlReader(part.Stream);
            while (partReader.ReadChild("Types"))
            {
                switch (partReader.LocalName)
                {
                    case "Default":
                        ReadDefaultContentType(partReader, contentTypes);
                        break;
                    case "Override":
                        ReadOverrideContentType(partReader, contentTypes);
                        break;
                    default:
                        partReader.IgnoreElement();
                        break;
                }
            }

            return contentTypes;
        }

        /// <summary>
        /// Reads a default content type entry and adds it to the hashtable.
        /// </summary>
        private static void ReadDefaultContentType(AnyXmlReader partReader, Hashtable contentTypes)
        {
            string contentType = null;
            string extension = null;

            while (partReader.MoveToNextAttribute())
            {
                switch (partReader.LocalName)
                {
                    case "Extension":
                        extension = partReader.Value;
                        break;
                    case "ContentType":
                        contentType = partReader.Value;
                        break;
                }
            }

            if (MiscUtils.HasChars(contentType) && MiscUtils.HasChars(extension))
                contentTypes[extension] = contentType;
        }

        /// <summary>
        /// Reads an override content type entry and adds it to the hashtable.
        /// </summary>
        private static void ReadOverrideContentType(AnyXmlReader partReader, Hashtable contentTypes)
        {
            string contentType = null;
            string partName = null;

            while (partReader.MoveToNextAttribute())
            {
                switch (partReader.LocalName)
                {
                    case "PartName":
                        partName = partReader.Value;
                        break;
                    case "ContentType":
                        contentType = partReader.Value;
                        break;
                }
            }

            if (MiscUtils.HasChars(contentType) && MiscUtils.HasChars(partName))
                contentTypes[partName] = contentType;
        }

        private void AssignContentTypesToParts(Hashtable contentTypes)
        {
            foreach (OpcPackagePart part in Parts)
            {
                // First try to get content type for the part name (if it was specified using an override).
                string contentType = (string)contentTypes[part.Name];
               
                // Then try to get content type for the part extension (if it was specified using a default).
                if (!MiscUtils.HasChars(contentType))
                    contentType = (string)contentTypes[part.Extension];

                part.ContentType = contentType;
            }
        }

        /// <summary>
        /// According to the OPC specification there is a quite complex algorithm to map
        /// from a ZIP entry name to a part name. It is complex because ZIP entry names
        /// are ASCII characters, whereas part names can contain Unicode characters,
        /// some characters need escaping and so on.
        /// These methods map from part name to zip name and back.
        /// 
        /// So far there is a very simplistic implementation.
        /// 
        /// RK We have to test with image file names containing Unicode characters and finish these methods.
        /// </summary>
        private static string PartNameToZipName(string partName)
        {
            return partName.TrimStart('/');
        }

        private static string ZipNameToPartName(string zipName)
        {
            // FIX 6582 - The problem occured because paths to parts are separated by back-slash.
            // Fixed by replacing back-slash with slash during loading OPC package.
            return "/" + zipName.Replace(@"\", @"/");
        }
    }
}
