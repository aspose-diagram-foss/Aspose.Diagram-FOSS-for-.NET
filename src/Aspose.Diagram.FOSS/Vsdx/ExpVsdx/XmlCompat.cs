// Compatibility layer over System.Xml. The former hand-written XML serializer
// (Aspose.Foundation\Xml) was replaced by System.Xml.XmlTextWriter. This class
// keeps only the domain-specific helpers (typed attributes with default value
// skipping, SaveValue overloads and the OOXML "_xHHHH_" character escaping)
// that System.Xml does not provide. All XML serialization is done by System.Xml.

using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using Aspose.Diagram.Pal;

namespace Aspose.Diagram.OpenXML
{
    class XmlTextWriter : System.Xml.XmlTextWriter
    {
        public XmlTextWriter(Stream stream, Encoding encoding, bool isDoubleQuote)
            : base(stream, encoding)
        {
            QuoteChar = isDoubleQuote ? '"' : '\'';
            Init();
        }

        public XmlTextWriter(Stream stream, Encoding encoding)
            : base(stream, encoding)
        {
            Init();
        }

        public XmlTextWriter(string filename, Encoding encoding)
            : base(filename, encoding)
        {
            Init();
        }

        public void WriteAttribute(string attr, Guid value)
        {
            if (value == Guid.Empty)
                return;
            WriteAttributeString(attr, MiscUtils.GuidToString(value));
        }

        public void WriteBoolAttribute(string attr, BOOL value)
        {
            if (value == ShareConst.BoolDefault)
                return;
            WriteAttributeString(attr, value == BOOL.False ? "0" : "1");
        }

        public void WriteAttribute(string attr, int value)
        {
            if (value == ShareConst.IntDefault)
                return;
            WriteAttributeString(attr, XMLMapperHelper.CvtToString(value));
        }
        public void WriteAttribute(string attr, long value)
        {
            if (value == ShareConst.LongDefault)
                return;
            WriteAttributeString(attr, XMLMapperHelper.CvtToString(value));
        }
        public void WriteAttribute(string attr, double value)
        {
            if (value == ShareConst.DoubleDefault)
                return;
            WriteAttributeString(attr, XMLMapperHelper.CvtToString(value));
        }
        public void WriteAttributeDate(string attr, DateTime date)
        {
            if (date == ShareConst.DateDefault)
                return;
            WriteAttributeString(attr, MiscUtils.DateToIsoString(date));
        }
        public new void WriteAttributeString(string localName, string value)
        {
            if (value == null || value.Length == 0)
                return;
            string p = null;
            string ln = localName;
            int idx = localName.IndexOf(':');
            if (idx != -1)
            {
                p = localName.Substring(0, idx);
                ln = localName.Substring(idx + 1);
            }
            base.WriteStartAttribute(p, ln, null);
            base.WriteRaw(EncodeAttrValue(value));
            base.WriteEndAttribute();
        }
        public new void WriteAttributeString(string localName, string ns, string value)
        {
            if (value == null || value.Length == 0)
                return;
            base.WriteStartAttribute(null, localName, ns);
            base.WriteRaw(EncodeAttrValue(value));
            base.WriteEndAttribute();
        }
        public new void WriteAttributeString(string prefix, string localName, string ns, string value)
        {
            if (value == null || value.Length == 0)
                return;
            base.WriteStartAttribute(prefix, localName, ns);
            base.WriteRaw(EncodeAttrValue(value));
            base.WriteEndAttribute();
        }
        public void WriteAttributeString(string prefix, string localName, string ns, string value, bool convert)
        {
            if (value == null || value.Length == 0)
                return;
            base.WriteStartAttribute(prefix, localName, ns);
            base.WriteRaw(convert ? EncodeAttrValue(value) : EncodeInvalidXmlChars(value));
            base.WriteEndAttribute();
        }
        public void WriteElementValue(string element, byte[] value)
        {
            if (value == null)
                return;
            string base64 = MiscUtils.ByteArrayToBase64(value);
            WriteElementString(element, base64);
        }

        public void WriteElementValue(string localName, double value)
        {
            if (value == ShareConst.DoubleDefault)
                return;
            WriteElementString(localName, MiscUtils.DoubleToString(value));
        }
        public void WriteElementValue(string localName, int value)
        {
            if (value == ShareConst.IntDefault)
                return;
            WriteElementString(localName, XMLMapperHelper.CvtToString(value));
        }

        public void WriteElementBool(string localName, BOOL value)
        {
            if (value == ShareConst.BoolDefault)
                return;
            WriteElementString(localName, value == BOOL.False ? "0" : "1");
        }

        public void WriteElementString(string localName, string value)
        {
            WriteElementString(null, localName, null, value, true);
        }
        
        public void WriteElementString(string prefix, string localName, string ns, string value, bool convert)
        {
            WriteStartElement(prefix, localName, ns);
            if (value != null && value.Length > 0)
            {
                if (convert)
                    WriteText(value, false);
                else
                    WriteRaw(value);
            }
            WriteEndElement();
        }
        
        public override void WriteStartElement(string prefix, string localName, string ns)
        {
            PushElementName(prefix == null ? localName : prefix + ":" + localName);
            base.WriteStartElement(prefix, localName, ns);
        }
        
        public override void WriteEndElement()
        {
            PopElementName();
            base.WriteEndElement();
        }
        public override void WriteFullEndElement()
        {
            PopElementName();
            base.WriteFullEndElement();
        }
        

        public override void WriteStartDocument(bool standalone)
        {
            // Replicate the exact declarations written by the former serializer.
            if (standalone)
                base.WriteRaw("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            else
                base.WriteRaw("<?xml version='1.0' encoding='utf-8' ?>");
        }

        public override void WriteEndDocument()
        {
            // The declaration is written raw by WriteStartDocument, therefore System.Xml does not
            // track a started document. The former serializer allowed WriteEndDocument to be called
            // in that case; there is nothing to finalize then.
            try
            {
                base.WriteEndDocument();
            }
            catch (ArgumentException)
            {
            }
        }

        public void WriteString(string text)
        {
            WriteText(text, false);
        }

        public override void WriteRaw(string data)
        {
            base.WriteRaw(EncodeInvalidXmlChars(data));
        }

        public void WriteProcessingInstruction(string name, string text)
        {
            base.WriteProcessingInstruction(name, text);
        }

        internal void SaveValue(string element, UnitFormulaErr ufe, int value)
        {
            if (value == ShareConst.IntDefault && ufe.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            if (value == ShareConst.IntDefault && ufe.F == VsdxConst.Themeval)
            {
                WriteAttributeString(VsdxConst.V, VsdxConst.Themed);
            }
            else
            {
                WriteAttribute(VsdxConst.V, value);
            }
            SaveValue(ufe);
            WriteEndElement();

        }
        internal void SaveValue(string element, UnitFormulaErr ufe, string value)
        {
            if (value == ShareConst.Empty && ufe.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            WriteAttributeString(VsdxConst.V, value);
            SaveValue(ufe);
            WriteEndElement();

        }
        internal void SaveValue(string element, BoolValue b)
        {
            if (b.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            SaveValue(b.Ufe);
            if (b.IsThemed)
            {
                WriteAttributeString(VsdxConst.V, VsdxConst.Themed);
            }
            else
            {
                WriteBoolAttribute(VsdxConst.V, b.Value);
            }
            WriteEndElement();
        }
        internal void SaveValue(string element, ColorValue b)
        {
            if (b.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            SaveValue(b.Ufe);
            if (b.IsThemed)
            {
                WriteAttributeString(VsdxConst.V, VsdxConst.Themed);
            }
            else
            {
                WriteAttributeString(VsdxConst.V, b.Value);
            }
            WriteEndElement();
        }
        
        internal void SaveValue(string element, Value v)
        {
            if (v.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            SaveValue(v.Ufev);
            if (!MiscUtils.EmptyOrNull(v.Ufev.V) && MiscUtils.EmptyOrNull(v.Val))
            {
                WriteAttributeString(VsdxConst.V, v.Ufev.V);
            }
            WriteAttributeString(VsdxConst.V, v.Val);
            WriteEndElement();
        }
        internal void SaveValue(string element, DoubleValue b)
        {
            if (b.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);

            if (b.IsThemed || (b.Ufe != null && VsdxConst.Themeval == (b.Ufe.F) && (b.Value == ShareConst.DoubleDefault)))
            {
                WriteAttributeString(VsdxConst.V, VsdxConst.Themed);
            }
            else
            {
                WriteAttribute(VsdxConst.V, b.Value);
            }
            SaveValue(b.Ufe);
            WriteEndElement();
        }
        internal void SaveValue(string element, IntValue b)
        {
            if (b.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            SaveValue(b.Ufe);
            if (b.IsThemed
                || (VsdxConst.Themeval == (b.Ufe.F) && (b.Value == ShareConst.IntDefault)))
            {
                WriteAttributeString(VsdxConst.V, VsdxConst.Themed);
            }
            else
            {
                WriteAttribute(VsdxConst.V, b.Value);
            }
            WriteEndElement();
        }
        internal void SaveValue(string element, String b)
        {
            if (b.Length == 0)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            WriteAttributeString(VsdxConst.V, b);
            WriteEndElement();
        }
        internal void SaveValue(string element, StrValue b)
        {
            if (b.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            SaveValue(b.Ufe);
            WriteAttributeString(VsdxConst.V, b.Value);
            WriteEndElement();
        }
        internal void SaveValue(string element, DateValue b)
        {
            if (b.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            SaveValue(b.Ufe);

            WriteAttributeString(VsdxConst.V, MiscUtils.DateToIsoString(b.Value));

            WriteEndElement();
        }

        internal void SaveValue(string element, ArrowSize b)
        {
            if (b.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            SaveValue(b.Ufe);
            if (b.IsThemed)
            {
                WriteAttributeString(VsdxConst.V, VsdxConst.Themed);
            }
            else
            {
                WriteAttribute(VsdxConst.V, (int)b.Value);
            }
            WriteEndElement();
        }

        internal void SaveValue(string element, LinePattern b)
        {
            if (b.IsDefault)
                return;
            this.WriteStartElement(VsdxConst.Cell);
            WriteAttributeString(VsdxConst.N, element);
            SaveValue(b.Ufe);
            if (b.IsThemed)
            {
                WriteAttributeString(VsdxConst.V, VsdxConst.Themed);
            }
            else
            {
                WriteAttribute(VsdxConst.V, (int)b.Value);
            }
            WriteEndElement();
        }
        internal void SaveValue(UnitFormulaErr ufe)
        {
            if (ufe == null)
            {
                return;
            }
            String unit = MiscUtils.StringFromMeasure(ufe.Unit);
            if (!MiscUtils.EmptyOrNull(unit))
            {
                WriteAttributeString(VsdxConst.U, MiscUtils.StringFromMeasure(ufe.Unit));
            }
            if (!MiscUtils.EmptyOrNull(ufe.F))
            {
                WriteAttributeString(DGConst.F, ufe.F);
            }
            if (!MiscUtils.EmptyOrNull(ufe.Err))
            {
                WriteAttributeString(VsdxConst.E, ufe.Err);
            }

        }

        /// <summary>
        /// Indicates whether text is encoded using the OOXML "_xHHHH_" convention
        /// for characters that require escaping.
        /// </summary>
        public bool EncodeMSChar
        {
            get { return _EncodeMSChar; }
            set { _EncodeMSChar = value; }
        }

        #region MS char encoding (ported from the former serializer)

        private bool _EncodeMSChar = false;

        private static byte[] CharProperties = new byte[65536];

        private const int MaxLevel = 0x180;//43876
        private string[] _elements = new string[MaxLevel];
        private int _level;

        private void Init()
        {
            if (CharProperties[0x61] == 0)//char 'a' should not encoded
            {
                lock (CharProperties)
                {
                    if (CharProperties[0x61] == 0)
                    {
                        byte[] c = PalResourceUtil.GetXmlCharType();
                        Array.Copy(c, 0, CharProperties, 0, c.Length);
                    }
                }
            }
        }

        private void PushElementName(string name)
        {
            _elements[_level++] = name;
        }

        private string PopElementName()
        {
            if (_level > 0)
                return _elements[--_level];
            return null;
        }

        /// <summary>
        /// Replaces characters that are invalid in XML 1.0 with their "_xHHHH_" representation.
        /// </summary>
        private static string EncodeInvalidXmlChars(string text)
        {
            if (text == null || text.Length == 0)
                return text;

            StringBuilder sb = null;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (char.IsHighSurrogate(ch) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    // Valid surrogate pair, keep it as is.
                    if (sb != null)
                    {
                        sb.Append(ch);
                        sb.Append(text[i + 1]);
                    }
                    i++;
                    continue;
                }
                if (IsValidXmlChar(ch))
                {
                    if (sb != null)
                        sb.Append(ch);
                    continue;
                }
                if (sb == null)
                {
                    sb = new StringBuilder(text.Length + 16);
                    sb.Append(text, 0, i);
                }
                sb.Append("_x");
                sb.Append(PalFormatter.IntToStrX4(ch));
                sb.Append('_');
            }
            return sb == null ? text : sb.ToString();
        }

        private static bool IsValidXmlChar(char c)
        {
            return
                ((c == 0x0009) ||
                (c == 0x000a) ||
                (c == 0x000d) ||
                ((c >= 0x0020) && (c <= 0xd7ff)) ||
                ((c >= 0xe000) && (c <= 0xfffd)));
        }

        private string EncodeAttrValue(string val)
        {
            return EncodeTextToString(val, true, false);
        }

        /// <summary>
        /// Encodes the given text the same way the former serializer did for attribute values.
        /// </summary>
        private string EncodeTextToString(string val, bool isAttr, bool convertedAmp)
        {
            if (val == null || val.Length == 0)
                return val;

            StringBuilder sb = new StringBuilder(val.Length + 8);
            WriteTextCore(val, isAttr, convertedAmp, sb);
            return sb.ToString();
        }

        private void WriteText(string val, bool isAttr)
        {
            WriteText(val, isAttr, false);
        }

        private void WriteText(string val, bool isAttr, bool convertedAmp)
        {
            if (val == null || val.Length == 0)
                return;

            StringBuilder sb = new StringBuilder(val.Length + 8);
            WriteTextCore(val, isAttr, convertedAmp, sb);
            base.WriteRaw(sb.ToString());
        }

        private void WriteTextCore(string val, bool isAttr, bool convertedAmp, StringBuilder sb)
        {
            char[] chs = val.ToCharArray();
            int index = 0;
            char ch = '\0';
            for (int i = 0; i < chs.Length; i++)
            {
                if ((CharProperties[ch = chs[i]] & 0x80) != 0)
                {
                    // Pass-through char. Characters invalid in XML cannot pass through System.Xml.
                    if (char.IsHighSurrogate(ch) && i + 1 < chs.Length && char.IsLowSurrogate(chs[i + 1]))
                    {
                        // Valid surrogate pair, keep it in the pass-through chunk.
                        i++;
                        continue;
                    }
                    if (!IsValidXmlChar(ch))
                    {
                        FlushChunk(sb, chs, index, i);
                        sb.Append("_x");
                        sb.Append(PalFormatter.IntToStrX4(ch));
                        sb.Append('_');
                        index = i + 1;
                    }
                    continue;
                }
                switch (ch)
                {
                    case '_':
                        if (_EncodeMSChar)
                        {
                            if (i + 6 < chs.Length && chs[i + 1] == 'x' && chs[i + 6] == '_')
                            {
                                bool hexStrFlag = true;
                                for (int j = i + 2; j < i + 6; j++)
                                {
                                    char tc = chs[j];
                                    if (!IsHexChar(tc))
                                    {
                                        hexStrFlag = false;
                                        break;
                                    }
                                }
                                if (hexStrFlag)
                                {
                                    FlushChunk(sb, chs, index, i);
                                    sb.Append("_x005F_");
                                    index = i + 1;
                                }
                            }
                        }
                        break;
                    case '\n':
                        if (isAttr)
                        {
                            FlushChunk(sb, chs, index, i);
                            if (_EncodeMSChar)
                            {
                                sb.Append("\n");
                            }
                            else
                                sb.Append("&#x000a;");
                            index = i + 1;
                        }
                        else
                        {
                            continue;
                        }
                        break;
                    case '\r':
                        if (isAttr)
                        {
                            FlushChunk(sb, chs, index, i);
                            if (_EncodeMSChar)
                            {
                                sb.Append("\r");
                            }
                            else
                                sb.Append("&#x000d;");
                            index = i + 1;
                        }
                        else
                        {
                            continue;
                        }
                        break;

                    case '"':
                        if (isAttr)
                        {
                            FlushChunk(sb, chs, index, i);
                            sb.Append("\"");
                            index = i + 1;
                        }
                        break;

                    case '&':
                        if (convertedAmp)
                        {
                            break;
                        }
                        FlushChunk(sb, chs, index, i);
                        sb.Append("&amp;");
                        index = i + 1;
                        break;
                    case '\'':
                        if (isAttr)
                        {
                            FlushChunk(sb, chs, index, i);
                            sb.Append("&apos;");
                            index = i + 1;
                        }
                        break;
                    case '<':
                        FlushChunk(sb, chs, index, i);
                        sb.Append("&lt;");
                        index = i + 1;
                        break;
                    case '>':
                        FlushChunk(sb, chs, index, i);
                        sb.Append("&gt;");
                        index = i + 1;
                        break;
                    case ':':
                        if (i == chs.Length - 1)
                        {
                            FlushChunk(sb, chs, index, i);
                            sb.Append("_x");
                            sb.Append(PalFormatter.IntToStrX4(ch));
                            sb.Append('_');
                            index = i + 1;
                        }
                        break;
                    default:
                        if ((i + 1 < chs.Length) && (ch >= 0xd800) && (ch <= 0xdbff))
                        {
                            // Surrogate pair.
                            if (_EncodeMSChar)
                            {
                                FlushChunk(sb, chs, index, i);
                                sb.Append("_x");
                                sb.Append(PalFormatter.IntToStrX4(ch));
                                sb.Append('_');
                                i++;
                                sb.Append("_x");
                                sb.Append(PalFormatter.IntToStrX4(chs[i]));
                                sb.Append('_');
                                index = i + 1;
                            }
                            else
                            {
                                // Otherwise keep the pair as is in the pass-through chunk.
                                i++;
                            }
                        }
                        else if (_EncodeMSChar)
                        {
                            FlushChunk(sb, chs, index, i);
                            sb.Append("_x");
                            sb.Append(PalFormatter.IntToStrX4(ch));
                            sb.Append('_');
                            index = i + 1;
                        }
                        else
                        {
                            FlushChunk(sb, chs, index, i);
                            sb.Append("&#x");
                            sb.Append(PalFormatter.IntToStrX4(ch));
                            sb.Append(';');
                            index = i + 1;
                        }
                        break;

                }
            }
            FlushChunk(sb, chs, index, chs.Length);
        }

        private static void FlushChunk(StringBuilder sb, char[] chs, int from, int to)
        {
            if (to > from)
                sb.Append(chs, from, to - from);
        }

        private static bool IsHexChar(char ch)
        {
            if (ch >= '0' && ch <= '9')
                return true;
            ch = (char)(ch | 0x20);
            return ch >= 'a' && ch <= 'f';
        }

        #endregion
    }

    /// <summary>
    /// Utility functions that simplify creating XML readers and writers over zip entries.
    /// </summary>
    static class PalXmlStreamUtil
    {
        /// <summary>
        /// Creates and returns an XML reader for the zip entry with the specified name.
        /// Returns null if the entry is not found.
        /// </summary>
        public static System.Xml.XmlTextReader CreateXmlReader(ZipArchive zFile, string entryName, bool encodeMSChar)
        {
            ZipArchiveEntry en = zFile.GetEntry(entryName);
            if (en == null)
            {
                // Match the former DotNetZip behavior of case-insensitive lookup.
                foreach (ZipArchiveEntry item in zFile.Entries)
                {
                    if (String.Equals(item.FullName, entryName, StringComparison.OrdinalIgnoreCase))
                    {
                        en = item;
                        break;
                    }
                }
            }
            if (en == null)
            {
                return null;
            }
            return new System.Xml.XmlTextReader(en.Open());
        }

        /// <summary>
        /// Creates an XML writer for a new entry in the zip archive.
        /// The caller must close the returned writer, it finalizes the zip entry.
        /// </summary>
        public static XmlTextWriter CreateXmlWriter(string entryName, ZipArchive s, bool encodeMSChar)
        {
            ZipArchiveEntry entry = s.CreateEntry(entryName, CompressionLevel.Fastest);
            entry.LastWriteTime = DateTime.Now;
            XmlTextWriter wtr = new XmlTextWriter(entry.Open(), new UTF8Encoding(false), false);
            wtr.EncodeMSChar = encodeMSChar;
            return wtr;
        }
    }
}
