using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml;
using Aspose.Diagram.Pal;
using XmlTextWriter = Aspose.Diagram.OpenXML.XmlTextWriter;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Specifies (in an autoportable way) how text, ignorable and significant whitespace
    /// will be returned by <see cref="AnyXmlReader"/>.
    /// </summary>
    [Flags]
    internal enum AnyXmlTextHandling
    {
        /// <summary>
        /// No text and whitespace is returned to the caller. Only elements are returned.
        /// </summary>
        None = 0x0000,
        Text = 0x0001,
        SignificantWhitespace = 0x0002,
        Whitespace = 0x0004,

        /// <summary>
        /// Text and significant whitespace is returned.
        /// This is the mode to read most of the "normal" XML documents.
        /// </summary>
        TextAndSignificant = Text | SignificantWhitespace,
        /// <summary>
        /// Text, significant and ignorable whitespace is returned to the caller.
        /// Returning ignorable whitespace to the caller is used when reading ODT because ODT rules for whitespace are different from .NET.
        /// </summary>
        TextAndSignificantAndIgnorable = Text | SignificantWhitespace | Whitespace,

    }

    /// <summary>
    /// Provides useful methods to read any XML file (DOCX, WordML, ODF or whatever).
    /// Do not put any MS Word specific methods here.
    ///
    /// This class is implemented as a wrapper over System.Xml.XmlReader.
    /// Wrapping reduces the interface exposed to the client classes and makes easier porting to Java.
    /// </summary>
    internal class AnyXmlReader
    {
        /// <summary>
        /// Initializes XML reader, positions to the first content node.
        /// </summary>
        public AnyXmlReader(Stream stream)
        {
            // Some DOCX documents might require reading the same part twice (for example same footer is referenced
            // twice), therefore the stream's position must be reset to start. I am putting this here, not in DOCX
            // because it covers more cases and it looks like always have to read from stream start.
            stream.Position = 0;

            mReader = XmlReader.Create(stream);
            mReader.MoveToContent();
        }

        /// <summary>
        /// Reads to the start of the next element in the stream.
        /// Stops reading when reaches the end of the specified element or the end of file.
        /// Used to read child elements of the specified element.
        ///
        /// Reader should already be positioned on the specified element
        /// (or on an attribute of the element).
        /// </summary>
        /// <param name="parentElement">The local name of an element,
        /// end of which limits the scope of the operation.</param>
        /// <returns>Returns true if the element was read.
        /// Returns false if reached the end of the specified element or the end of file.</returns>
        public bool ReadChild(string parentElement)
        {
            return ReadChildWithTextValues(parentElement, AnyXmlTextHandling.None);
        }

        /// <summary>
        /// Reads to the start of the next element in the stream.
        /// Stops reading when reaches the end of the specified element, or the end of file.
        ///
        /// Used to read child elements of the specified element.
        ///
        /// Reader should already be positioned on the specified element
        /// (or on an attribute of the element).
        /// </summary>
        /// <param name="parentElement">The local name of an element,
        /// end of which limits the scope of the operation.</param>
        /// <param name="textHandling">Specifies how to return text and whitespace nodes to the handler.</param>
        /// <returns>Returns true if the element was read. Returns false if reached the end of the specified element or the end of file.</returns>
        public bool ReadChildWithTextValues(string parentElement, AnyXmlTextHandling textHandling)
        {
            // Move to element in case we are positioned on one of its attributes.
            mReader.MoveToElement();

            // Signal the caller to stop if we have an empty element.
            if (IsEmptyElement && (LocalName == parentElement))
                return false;

            // This loop skips XML nodes that are not elements (comments etc).
            while (mReader.Read())
            {
                switch (mReader.NodeType)
                {
                    case XmlNodeType.Element:
                    {
                        // Found a child element, return it to the caller.
                        return true;
                    }
                    case XmlNodeType.EndElement:
                    {
                        // If reached the end of the parent element, signal the caller to stop.
                        if (IsEndElement(parentElement))
                            return false;
                        break;
                    }
                    case XmlNodeType.Text:
                    {
                        // Found a text value, return it to the caller.
                        if ((textHandling & AnyXmlTextHandling.Text) != 0)
                            return true;
                        break;
                    }
                    case XmlNodeType.SignificantWhitespace:
                    {
                        // Found a text value, return it to the caller.
                        if ((textHandling & AnyXmlTextHandling.SignificantWhitespace) != 0)
                            return true;
                        break;
                    }
                    case XmlNodeType.Whitespace:
                    {
                        // If the caller requests, we have to return ignorable whitespace too, because in ODT such whitespace can be significant.
                        if ((textHandling & AnyXmlTextHandling.Whitespace) != 0)
                            return true;
                        break;
                    }
                    default:
                        // Do nothing and it will skip.
                        break;
                }
            }

            // If reached end of file, signal the caller to stop.
            return false;
        }

        /// <summary>
        /// Skips the current element content and positions reader to the element's end.
        /// Reader should already be positioned on the specified element
        /// (or on an attribute of the element).
        /// </summary>
        public void IgnoreElement()
        {
            // Move to element in case we are positioned on one of its attributes.
            mReader.MoveToElement();

            // There is nothing to skip if the element is empty.
            if (IsEmptyElement)
                return;

            // This is the name of the element we are skipping.
            string tagName = LocalName;
            while (!IsEndElement(tagName))
            {
                mReader.Read();

                // This skips child elements nicely.
                if (mReader.NodeType == XmlNodeType.Element)
                    mReader.Skip();
            }
        }

        public bool IsEndElement(string elemName)
        {
            return (mReader.NodeType == XmlNodeType.EndElement) && (LocalName == elemName);
        }

        /// <summary>
        /// Reads a value of the attribute with the specified name.
        /// If the attribute is not found returns the default value.
        /// </summary>
        public string ReadAttribute(string localName, string defaultValue)
        {
            string result = defaultValue;

            // RK We are using MoveToNextAttribute, not GetAttribute because we are looking up using local name.
            // GetAttribute takes either a qualified name or a local name and namespace uri.
            // In the future I actually want to rework all xml reading code to specify the namespace everywhere.
            while (mReader.MoveToNextAttribute())
            {
                if (LocalName == localName)
                {
                    result = mReader.Value;
                    break;
                }
            }

            // RK Reset the position so we can read attributes of this element again.
            mReader.MoveToElement();

            return result;
        }

        /// <summary>
        /// Reads a value of the attribute with the specified name.
        /// If the attribute is not found returns the default value.
        /// </summary>
        public int ReadIntAttribute(string localName, int defaultValue)
        {
            string s = ReadAttribute(localName, null);
            return (s != null) ? PalFormatter.XmlToInt(s) : defaultValue;
        }

        /// <summary>
        /// Reads a value of the attribute with the specified name.
        /// If the attribute is not found returns the default value.
        /// </summary>
        public double ReadDoubleAttribute(string localName, double defaultValue)
        {
            string s = ReadAttribute(localName, null);
            return (s != null) ? PalFormatter.ParseDouble(s) : defaultValue;
        }

        /// <summary>
        /// Reads a value of the attribute with the specified name.
        /// If the attribute is not found returns the default value.
        /// </summary>
        public bool ReadBoolAttribute(string localName, bool defaultValue)
        {
            string s = ReadAttribute(localName, null);
            if (s == null)
                return defaultValue;
            //XML Schema Part 2: Datatypes
            //3.2.2.1 Lexical representation
            // An instance of a datatype that is defined as boolean can have the following literals {true, false, 1, 0}.
            // Practice shows {t} can be used instead of {true} also.
            return ConvertToBool(s);
        }

        private bool ConvertToBool(string s)
        {
            return s == "1" || s == "true" || s == "t";
        }

        /// <summary>
        /// Reads a value of the attribute with the specified name.
        /// If the attribute is not found returns the default value.
        /// </summary>
        public Guid ReadGuidAttribute(string localName, Guid defaultValue)
        {
            string s = ReadAttribute(localName, null);
            return (s != null) ? new Guid(s) : defaultValue;
        }

        /// <summary>
        /// Moves to the element that contains the current attribute node.
        /// </summary>
        public bool MoveToElement()
        {
            return mReader.MoveToElement();
        }

        /// <summary>
        /// Moves to the next attribute of the current element.
        ///
        /// RK Note, this method skips attributes with the "xmlns" prefix e.g "xmlns:w" because at the moment
        /// our readers look at the local name only and we don't want "xmlns:w" to be parsed as "w".
        /// In the future I should fix parsers to somehow take namespace into account too.
        /// </summary>
        public bool MoveToNextAttribute()
        {
            while (mReader.MoveToNextAttribute())
            {
                if (mReader.Prefix != "xmlns")
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Reads the contents of an element or text node as a string.
        /// </summary>
        public string ReadString()
        {
            return mReader.ReadString();
        }

        public int ReadStringAsInt()
        {
            return PalFormatter.XmlToInt(ReadString());
        }

        /// <summary>
        /// Recognizes only case-insensitive "true" and "false".
        /// </summary>
        public bool ReadStringAsBool()
        {
            return PalFormatter.ParseBoolTrueFalse(ReadString());
        }

        /// <summary>
        /// Reads the contents, including markup, representing the current node and all its children.
        /// Skips ignorable whitespace after the end till the next node.
        /// </summary>
        public string ReadOuterXml()
        {
            string result = mReader.ReadOuterXml();

            // Ideally, we only need to skip ignorable whitespace after the end till the next node.
            // But if there is a line break, then Java reports it and further indentation as text, whereas .NET skips it as whitespace.
            // This is a reasonably safe autoportable hack that has no effect in .NET but helps Java to skip till the next node correctly.
            while ((mReader.NodeType == XmlNodeType.Whitespace) || (mReader.NodeType == XmlNodeType.Text))
                mReader.Read();

            return result;
        }

        /// <summary>
        /// Gets the namespace prefix associated with the current node.
        /// </summary>
        public string Prefix
        {
            get { return mReader.Prefix; }
        }

        /// <summary>
        /// Gets the local name of the current node.
        /// </summary>
        public string LocalName
        {
            get { return mReader.LocalName; }
        }

        private bool IsEmptyElement
        {
            get { return mReader.IsEmptyElement; }
        }

        /// <summary>
        /// Gets the text value of the current node.
        /// </summary>
        public string Value
        {
            get { return mReader.Value; }
        }

        /// <summary>
        /// Parses the text value of the current node into an integer.
        /// </summary>
        public int ValueAsInt
        {
            get { return PalFormatter.XmlToInt(Value); }
        }

        public double ValueAsDouble
        {
            get { return PalFormatter.ParseDouble(Value); }
        }

        internal virtual bool ValueAsBool
        {
            get { return ConvertToBool(Value); }
        }

        /// <summary>
        /// Inner XmlReader.
        /// </summary>
        private readonly XmlReader mReader;
    }

    /// <summary>
    /// Provides useful methods to write any XML file. Implemented as a wrapper over System.Xml.
    /// </summary>
    internal class AnyXmlBuilder
    {
        /// <summary>
        /// Ctor.
        /// </summary>
        /// <param name="stream">Stream to write to.</param>
        /// <param name="encoding">Encoding to use.</param>
        /// <param name="isPrettyFormat">True to use pretty formatting for the output XML.</param>
        public AnyXmlBuilder(Stream stream, Encoding encoding, bool isPrettyFormat)
        {
            // .NET does not seem to write a preamble when writing in the UTF-7 encoding.
            // We write it ourselves here, but before writing check - .NET might have it fixed one day and we don't write in that case.
            if (encoding.CodePage == CodePage.CodePageUtf7)
            {
                byte[] bom = encoding.GetPreamble();
                if (bom.Length == 0)
                {
                    bom = CodePage.Utf7Bom;
                    stream.Write(bom, 0, bom.Length);
                }
            }

            mXmlWriter = new XmlTextWriter(stream, encoding);

            mXmlCharsFilter = new StringBuilder(2048);

            DebugInitStackOfNames();

            // SPEED RK: This makes export in .NET almost twice as fast. We take care about namespaces in our code ourselves.
            mXmlWriter.Namespaces = false;

            if (isPrettyFormat)
            {
                mXmlWriter.Formatting = Formatting.Indented;
                mXmlWriter.Indentation = 1;
                mXmlWriter.IndentChar = '\t';
            }
        }

        /// <summary>
        /// Ctor. Uses UTF8 encoding.
        /// </summary>
        public AnyXmlBuilder(Stream stream, bool isPrettyFormat) :
            this(stream, Encoding.UTF8, isPrettyFormat)
        {
        }

        /// <summary>
        /// Provides access to the underlying XmlWriter object.
        /// </summary>
        public XmlTextWriter XmlWriter
        {
            get { return mXmlWriter; }
        }

        /// <summary>
        /// Starts the XML document and the root element.
        /// </summary>
        public void StartDocument(string rootElementName)
        {
            mXmlWriter.WriteStartDocument(true);
            StartElement(rootElementName);
        }

        /// <summary>
        /// Ends the root element and the XML document itself and flushes it to the stream.
        /// </summary>
        public void EndDocument()
        {
            mXmlWriter.WriteEndElement();
            mXmlWriter.WriteEndDocument();
            mXmlWriter.Flush();
        }

        /// <summary>
        /// Writes start of the element with the specified name.
        /// </summary>
        public void StartElement(string elementName)
        {
            mXmlWriter.WriteStartElement(elementName);
            DebugPushElementName(elementName);
        }

        /// <summary>
        /// Writes end of the current element.
        /// </summary>
        public void EndElement()
        {
            DebugPopElementName(null);
            mXmlWriter.WriteEndElement();
        }

        /// <summary>
        /// Writes end of the current element.
        /// In debug mode checks the closing element name.
        /// </summary>
        public void EndElement(string elementName)
        {
            DebugPopElementName(elementName);
            mXmlWriter.WriteEndElement();
        }

        /// <summary>
        /// Writes the full end tag of the current element.
        /// </summary>
        public void FullEndElement()
        {
            DebugPopElementName(null);
            mXmlWriter.WriteFullEndElement();
        }

        /// <summary>
        /// Writes the full end tag of the current element.
        /// In debug mode checks the closing element name.
        /// </summary>
        public void FullEndElement(string elementName)
        {
            DebugPopElementName(elementName);
            mXmlWriter.WriteFullEndElement();
        }

        /// <summary>
        /// Writes text as is without entetizing or filtering invalid chars.
        /// </summary>
        public void WriteRaw(string text)
        {
            mXmlWriter.WriteRaw(text);
        }

        /// <summary>
        /// Writes empty element with the specified name.
        /// </summary>
        public void WriteEmptyElement(string elementName)
        {
            WriteElement(elementName, null);
        }

        /// <summary>
        /// Writes element with the specified name and value.
        /// </summary>
        public void WriteElement(string elementName, string value)
        {
            StartElement(elementName);
            WriteString(value);
            EndElement();
        }

        /// <summary>
        /// Writes element with the specified name and a string value if the string is not null or empty.
        /// </summary>
        public void WriteOptionalElement(string elementName, string value)
        {
            if (MiscUtils.HasChars(value))
                WriteElement(elementName, value);
        }

        /// <summary>
        /// Writes element with the specified name and a DateTime value.
        /// DateTime is validated (year value should be greater than 1).
        /// If DateTime is invalid the element is not written.
        /// </summary>
        public void WriteOptionalElement(string elementName, DateTime value)
        {
            if (value.Year > 1)
                WriteElement(elementName, PalFormatter.DateTimeToXml(value));
        }

        /// <summary>
        /// Writes element with the specified name and an integer value.
        /// </summary>
        public void WriteElement(string elementName, int value)
        {
            WriteElement(elementName, PalFormatter.IntToXml(value));
        }

        /// <summary>
        /// Writes the given text content. Filters out invalid characters.
        /// </summary>
        public void WriteString(string value)
        {
            mXmlWriter.WriteString(FilterInvalidXmlChars(value));
        }

        /// <summary>
        /// Writes an attribute string. Always. Filters out invalid characters.
        /// </summary>
        public void WriteAttributeString(string name, string value)
        {
            mXmlWriter.WriteAttributeString(name, FilterInvalidXmlChars(value));
        }

        /// <summary>
        /// Writes MIME-compliant Base64 data. Compliance means that Base64 string is broken into lines, containing
        /// exactly 76 characters each. Only the last line of base64 data can contain less than 76 characters.
        /// </summary>
        public void WriteBase64(Stream stream)
        {
            // Little optimization. In case of MemoryStream lets access bytes directly.
            if (stream is MemoryStream)
                WriteBase64(((MemoryStream)stream).GetBuffer(), 0, (int)stream.Length);
            else
                WriteBase64(MiscUtils.CopyStreamToByteArray(stream), 0, (int)stream.Length);
        }

        /// <summary>
        /// Writes MIME-compliant Base64 data. Compliance means that Base64 string is broken into lines, containing
        /// exactly 76 characters each. Only the last line of base64 data can contain less than 76 characters.
        /// </summary>
        public void WriteBase64(byte[] buffer, int index, int count)
        {
            Base64Splitter splitter = new Base64Splitter(buffer, index, count);
            while (!splitter.IsEof)
            {
                WriteString(splitter.GetNext());
                mXmlWriter.WriteWhitespace("\r\n");
            }
        }

        /// <summary>
        /// Removes all characters that are invalid in XML.
        /// </summary>
        public string FilterInvalidXmlChars(string text)
        {
            // RK Performance optimization.
            if (!HasInvalidChars(text))
                return text;

            mXmlCharsFilter.Length = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (IsValidXmlChar(c))
                    mXmlCharsFilter.Append(c);
            }
            return mXmlCharsFilter.ToString();
        }

        private static bool HasInvalidChars(string text)
        {
            if (!MiscUtils.HasChars(text))
                return false;

            for (int i = 0; i < text.Length; i++)
            {
                if (!IsValidXmlChar(text[i]))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// According to the XML specification valid characters are:
        /// #x9 | #xA | #xD | [#x20-#xD7FF] | [#xE000-#xFFFD] | [#x10000-#x10FFFF]
        /// </summary>
        private static bool IsValidXmlChar(char c)
        {
            return
                ((c == 0x0009) ||
                (c == 0x000a) ||
                (c == 0x000d) ||
                ((c >= 0x0020) && (c <= 0xd7ff)) ||
                ((c >= 0xe000) && (c <= 0xfffd)));
        }

        /// <summary>
        /// Translates any given set of unique IDs to set of IDs valid for XML.
        /// See this specification:
        /// http://www.w3.org/TR/REC-xml/#NT-Name
        /// If an ID doesn't match criteria then adds mapping to the output dictionary.
        /// </summary>
        /// <param name="source">Key is case insensitive string with original ID, value is anything</param>
        /// <returns>Key is case insensitive string with original ID, value is string with new ID.
        /// If all IDs are already good and mapping is not needed then returns null.</returns>
        public static IDictionary TranslateToXmlIds(IDictionary source)
        {
            IDictionary result = null;
            StringBuilder sb = new StringBuilder(1024);

            foreach (string origId in source.Keys)
            {
                if (!IsValidId(origId))
                {
                    if (result == null)
                        result = PalCollectionsUtil.CreateCaseInsensitiveHashtable();

                    TranslateToXmlId(origId, sb);
                    string newIdBase = sb.ToString();
                    string newId = newIdBase;

                    // If 1000 is not enough then don't add...
                    for (int i = 1; i < 1000; ++i)
                    {
                        if (!source.Contains(newId) && !result.Contains(newId))
                        {
                            result.Add(origId, newId);
                            break;
                        }
                        newId = string.Format("{0}_{1}", newIdBase, i);
                    }
                }
            }

            return result;
        }

        private static bool IsValidId(string id)
        {
            if ((id.Length == 0) || !IsValidFirstCharInId(id[0]))
                return false;

            for (int i = 1; i < id.Length; ++i)
                if (!IsValidSubsequentCharInId(id[i]))
                    return false;

            return true;
        }

        private static void TranslateToXmlId(string id, StringBuilder sb)
        {
            sb.Length = 0;
            if (id.Length == 0)
                return;

            sb.Append(IsValidFirstCharInId(id[0]) ? id[0] : '_');

            for (int i = 1; i < id.Length; ++i)
                sb.Append(IsValidSubsequentCharInId(id[i]) ? id[i] : '_');
        }

        private static bool IsValidFirstCharInId(char c)
        {
            // NameStartChar    ::=    ":" | [A-Z] | "_" | [a-z] | [#xC0-#xD6] | [#xD8-#xF6] | [#xF8-#x2FF] | [#x370-#x37D] | [#x37F-#x1FFF] |
            // [#x200C-#x200D] | [#x2070-#x218F] | [#x2C00-#x2FEF] | [#x3001-#xD7FF] | [#xF900-#xFDCF] | [#xFDF0-#xFFFD] | [#x10000-#xEFFFF]
            //
            // See #21646: ':' is present in the RFC but for some reason is not good. Let's don't include it here but keep it in mind.
            // Range [#x10000-#xEFFFF] is not  representable in 16-bit chars.
            return
                ((c >= 'A') && (c <= 'Z') ||
                (c == '_') ||
                (c >= 'a') && (c <= 'z') ||
                ((c >= 0xc0) && (c <= 0xd6)) ||
                ((c >= 0xd8) && (c <= 0xf6)) ||
                ((c >= 0xf8) && (c <= 0x2ff)) ||
                ((c >= 0x370) && (c <= 0x37d)) ||
                ((c >= 0x37f) && (c <= 0x1fff)) ||
                ((c >= 0x200c) && (c <= 0x200d)) ||
                ((c >= 0x2070) && (c <= 0x218f)) ||
                ((c >= 0x2c00) && (c <= 0x2fef)) ||
                ((c >= 0x3001) && (c <= 0xd7ff)) ||
                ((c >= 0xf900) && (c <= 0xfdcf)) ||
                ((c >= 0xfdf0) && (c <= 0xfffd)));
        }

        private static bool IsValidSubsequentCharInId(char c)
        {
            // NameChar    ::=    NameStartChar | "-" | "." | [0-9] | #xB7 | [#x0300-#x036F] | [#x203F-#x2040]
            return
                IsValidFirstCharInId(c) ||
                (c == '-') ||
                (c == '.') ||
                (c >= '0') && (c <= '9') ||
                (c == 0xb7) ||
                ((c >= 0x300) && (c <= 0x36f)) ||
                ((c >= 0x203f) && (c <= 0x2040));
        }

        private readonly XmlTextWriter mXmlWriter;
        private readonly StringBuilder mXmlCharsFilter;

        #region Checking matching start/end element tags
        /// <summary>
        /// Initializes stack of names needed to check matching start/end element tags.
        /// Called in debug mode only.
        /// </summary>
        [Conditional("DEBUG")]
        private void DebugInitStackOfNames()
        {
            mStackOfNames = new Stack();
        }

        /// <summary>
        /// Pushes to the stack of names needed to check matching start/end element tags.
        /// Called in debug mode only.
        /// </summary>
        [Conditional("DEBUG")]
        private void DebugPushElementName(string elementName)
        {
            mStackOfNames.Push(elementName);
        }

        /// <summary>
        /// Checks matching start/end element tags using internally maintained stack.
        /// Called in debug mode only.
        /// </summary>
        [Conditional("DEBUG")]
        private void DebugPopElementName(string elementName)
        {
            if (mStackOfNames.Count <= 0)
                throw new InvalidOperationException("Stack of names empty.");

            object closing = mStackOfNames.Pop();
            if (MiscUtils.HasChars(elementName))
            {
                string closingElementName = (string)closing;
                if (DebugOneOfParagraphMatchingNodes(closingElementName))
                {
                    if (!DebugOneOfParagraphMatchingNodes(elementName))
                        throw new InvalidOperationException("DebugOneOfParagraphMatchingNodes " + elementName);
                }
                else if (DebugOneOfListMatchingNodes(closingElementName))
                {
                    if (!DebugOneOfListMatchingNodes(elementName))
                        throw new InvalidOperationException("DebugOneOfListMatchingNodes " + elementName);
                }
                else
                {
                    if (closingElementName != elementName)
                        throw new InvalidOperationException("Closing tag does not match expected " + closingElementName + " " + elementName);
                }
            }
        }

        private static bool DebugOneOfParagraphMatchingNodes(string elementName)
        {
            // RK Even if this is just for debugging, I still don't like this HTML specific code in a common library class.
            return
                (elementName == "p") ||
                (elementName == "li") ||
                (elementName == "h1") ||
                (elementName == "h2") ||
                (elementName == "h3") ||
                (elementName == "h4") ||
                (elementName == "h5") ||
                (elementName == "h6");
        }

        private static bool DebugOneOfListMatchingNodes(string elementName)
        {
            return
                (elementName == "ol") ||
                (elementName == "ul");
        }

        /// <summary>
        /// Maintains a stack of started elements.
        /// </summary>
        private Stack mStackOfNames;
        #endregion Checking matching start/end element tags
    }
}
