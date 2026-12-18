using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Class reads/writes Flat Opc packages.
    /// Keeps all parts of the package in memory at all times.
    /// </summary>
    internal class OpcFlatPackage : OpcPackageBase
    {
        /// <summary>
        /// Creates a new empty package.
        /// </summary>
        public OpcFlatPackage() { }

        /// <summary>
        /// Opens a package from a file and loads all parts into memory, reads content types and relationships.
        /// </summary>
        public OpcFlatPackage(string filename)
        {
            using (Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read))
                LoadCore(stream);
        }

        /// <summary>
        /// Opens a package from a file and loads all parts into memory, reads content types and relationships.
        /// </summary>
        /// <param name="stream">It is the responsibility of the caller to close the stream.</param>
        public OpcFlatPackage(Stream stream)
        {
            LoadCore(stream);
        }

        /// <summary>
        /// Opens a package from a file and loads all parts into memory, reads content types and relationships.
        /// </summary>
        private void LoadCore(Stream stream)
        {
            LoadParts(stream);
            LoadRelationships();
        }

        /// <summary>
        /// Just loads all parts into the parts collection. 
        /// When quits, content types are already resolved, but relationships are not read.
        /// </summary>
        private void LoadParts(Stream stream)
        {
            AnyXmlReader flatOpcReader = new AnyXmlReader(stream);
            while (flatOpcReader.ReadChild("package"))
            {
                // Child elements of package should be part elements. 
                // If some other element is encountered, just ignore it.
                if (flatOpcReader.LocalName != "part")
                {
                    flatOpcReader.IgnoreElement();
                    continue;
                }

                OpcPackagePart part = ReadFlatOpcPackagePart(flatOpcReader);
                Parts.Add(part);
            }
        }

        /// <summary>
        /// Reads part from the Flat Opc package.
        /// </summary>
        private static OpcPackagePart ReadFlatOpcPackagePart(AnyXmlReader flatOpcReader)
        {
            // Read name and content type attributes.
            string partName = flatOpcReader.ReadAttribute("name", "");
            string contentType = flatOpcReader.ReadAttribute("contentType", "");

            // Read compression attribute, it is present only when part contains binary data.
            // It is not used yet. I am not sure whether it is needed at all.
            flatOpcReader.ReadAttribute("compression", "store");    //  compression

            OpcPackagePart part = new OpcPackagePart(partName, contentType);

            // Read part data. It can be XML data or binary data.
            flatOpcReader.ReadChild("part");
            switch (flatOpcReader.LocalName)
            {
                case "xmlData":
                {
                    StreamWriter xmlDataWriter = new StreamWriter(part.Stream);
                    flatOpcReader.ReadChild("xmlData");
                    xmlDataWriter.Write(flatOpcReader.ReadOuterXml());
                    xmlDataWriter.Flush();
                    break;
                }
                case "binaryData":
                {
                    string base64text = flatOpcReader.ReadString();
                    byte[] binData = Convert.FromBase64String(base64text);
                    part.Stream.Write(binData, 0, binData.Length);
                    break;
                }
            }

            part.Stream.Position = 0;

            return part;
        }

        public override void Save(Stream stream)
        {
            AnyXmlBuilder xmlBuilder = new AnyXmlBuilder(stream, true);

            xmlBuilder.XmlWriter.WriteStartDocument(true);
            xmlBuilder.XmlWriter.WriteProcessingInstruction("mso-application", "progid=\"Word.Document\"");

            // Start document's root element - package.
            xmlBuilder.StartElement("pkg:package");
            xmlBuilder.WriteAttributeString("xmlns:pkg", "http://schemas.microsoft.com/office/2006/xmlPackage");

            foreach (OpcPackagePart part in Parts)
            {
                part.Stream.Position = 0;

                xmlBuilder.StartElement("pkg:part");
                xmlBuilder.WriteAttributeString("pkg:name", part.Name);
                xmlBuilder.WriteAttributeString("pkg:contentType", part.ContentType);

                // ContentType of package parts, which contain XML data normally ends with "+xml" or equals "application/xml".
                // So if ContentType does not end with "xml", we can assume this is binary data.
                if(!part.ContentType.EndsWith("xml"))
                {
                    // If we write binaryData, we should also add compression attribute.
                    xmlBuilder.WriteAttributeString("pkg:compression", "store");
                    
                    xmlBuilder.StartElement("pkg:binaryData");
                    xmlBuilder.WriteBase64(part.Stream);
                    xmlBuilder.EndElement();
                }
                else
                {
                    StreamReader xmlStringReader = new StreamReader(part.Stream);
                    string xmlText = xmlStringReader.ReadToEnd();

                    // Use regular expression to remove XML definition from the beggining of the XML string.
                    // If the output XML document contains few XML definitions, it will be invalid.
                    Regex regex = new Regex(@"<\?.*\?>");
                    xmlText = regex.Replace(xmlText, "");

                    xmlBuilder.StartElement("pkg:xmlData");
                    xmlBuilder.WriteRaw(xmlText);
                    xmlBuilder.EndElement();
                }
                xmlBuilder.EndElement();
            }

            xmlBuilder.EndDocument();
        }
    }
}
