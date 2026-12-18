using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Aspose.Diagram
{
    internal class ISFParser
    {
        private const double DeviceUnitsToPdfPoints = 72.0 / 2540.0; // HIMETRIC to PDF points
        private readonly BinaryReader _reader;
        private Hashtable _guidTable = new Hashtable();


        public ISFParser(Stream stream)
        {
            _reader = new BinaryReader(stream);
        }

        public InkObject Parse()
        {
            var inkObject = new InkObject();

            // 1. Read version number (must be 0 for ISF 1.0)
            int version = ReadMultiByteEncodedInt();
            if (version != 0)
            {
                throw new DiagramException("Unsupported ISF version. Only version 1.0 (0) is supported.");
            }

            // 2. Read size of stream (from next field to end)
            long streamSize = ReadMultiByteEncodedLong();

            // 3. Read global ink properties
            inkObject.GlobalProperties = ReadGlobalInkProperties();

            // 4. Read local properties (strokes and other local data)
            inkObject.Strokes = ReadLocalProperties();

            foreach(Stroke stroke in inkObject.Strokes)
            {
                if(inkObject.GlobalProperties.DrawingAttributesTable.Count > 0 &&
                    stroke.DrawingAttributesIndex < inkObject.GlobalProperties.DrawingAttributesTable.Count)
                {
                    stroke.Attributes = (DrawingAttributes)inkObject.GlobalProperties.DrawingAttributesTable[stroke.DrawingAttributesIndex];
                }
                else
                {
                    stroke.Attributes = new DrawingAttributes();
                }
            }

            return inkObject;
        }

        private GlobalProperties ReadGlobalInkProperties()
        {
            var properties = new GlobalProperties();

            // Read until we encounter the first stroke or end of global properties
            while (true)
            {
                int tag = ReadMultiByteEncodedInt();

                // Check if this is a local property tag (like stroke)
                if (IsLocalPropertyTag(tag))
                {
                    // Put the tag back so the local properties reader can handle it
                    PutTagBack(tag);
                    break;
                }

                switch (tag)
                {
                    case TAG_GUID_TABLE:
                        _guidTable = ReadGuidTable();
                        break;

                    case TAG_INK_SPACE_RECT:
                        properties.InkSpaceRectangle = ReadInkSpaceRectangle();
                        break;

                    case TAG_DRAW_ATTRS_BLOCK:
                        var block = ReadDrawingAttributesBlock();
                        properties.DrawingAttributesTable.Add(block);
                        break;

                    case TAG_DRAW_ATTRS_TABLE:
                        properties.DrawingAttributesTable = ReadDrawingAttributesTable();
                        break;

                    case TAG_STROKE_DESC_TABLE:
                        properties.StrokeDescriptorTable = ReadStrokeDescriptorTable();
                        break;

                    case TAG_TRANSFORM_TABLE:
                        properties.TransformTable = ReadTransformTable();
                        break;

                    case TAG_METRIC_TABLE:
                        properties.MetricTable = ReadMetricTable();
                        break;


                    case TAG_HIMETRIC_SIZE:
                        properties.HimetricSize = ReadHimetricSize();
                        break;

                    case TAG_STROKE_IDS:
                        properties.StrokeIds = ReadStrokeIds();
                        break;

                    default:
                        // Custom global property
                        if (tag >= CUSTOM_GUID_BASE_INDEX)
                        {
                            int guidIndex = tag - CUSTOM_GUID_BASE_INDEX;
                            Guid propertyGuid;
                            if (!_guidTable.ContainsKey(guidIndex))
                            {
                                int size = ReadMultiByteEncodedInt();
                                _reader.BaseStream.Seek(size, SeekOrigin.Current);

                            }
                            else
                            {
                                propertyGuid = (Guid)_guidTable[guidIndex];
                                int size = ReadMultiByteEncodedInt();
                                byte[] data = _reader.ReadBytes(size);
                                properties.CustomProperties.Add(new CustomProperty(propertyGuid, data));
                            }
                        }
                        else
                        {
                            int size = ReadMultiByteEncodedInt();
                            _reader.BaseStream.Seek(size, SeekOrigin.Current);

                        }
                        break;
                }
            }

            return properties;
        }

        private List<Stroke> ReadLocalProperties()
        {
            var strokes = new List<Stroke>();
            int currentDrawingAttrIndex = 0;
            int currentStrokeDescIndex = 0;
            int currentTransformIndex = 0;
            int currentMetricIndex = 0;

            while (_reader.BaseStream.Position < _reader.BaseStream.Length)
            {
                int tag = ReadMultiByteEncodedInt();

                switch (tag)
                {
                    case TAG_DIDX:
                        currentDrawingAttrIndex = ReadMultiByteEncodedInt();
                        break;

                    case TAG_SIDX:
                        currentStrokeDescIndex = ReadMultiByteEncodedInt();
                        break;

                    case TAG_TIDX:
                        currentTransformIndex = ReadMultiByteEncodedInt();
                        break;

                    case TAG_MIDX:
                        currentMetricIndex = ReadMultiByteEncodedInt();
                        break;

                    case TAG_STROKE:
                        var stroke = ReadStroke(currentStrokeDescIndex);
                        stroke.DrawingAttributesIndex = currentDrawingAttrIndex;
                        stroke.TransformIndex = currentTransformIndex;
                        stroke.MetricIndex = currentMetricIndex;
                        strokes.Add(stroke);
                        break;

                    default:
                        // Unknown local property
                        throw new NotImplementedException("Local property tag not implemented");
                }
            }

            return strokes;
        }

        private Stroke ReadStroke(int strokeDescriptorIndex)
        {
            var stroke = new Stroke();
            int strokeSize = ReadMultiByteEncodedInt();
            long strokeEndPos = _reader.BaseStream.Position + strokeSize;

            stroke.PointCount = ReadMultiByteEncodedInt();

            // Read point data (X, Y, and other properties based on descriptor)
            // This is simplified - actual implementation would use the stroke descriptor
            stroke.XCoordinates = ReadCompressedCoordinates(stroke.PointCount);
            stroke.YCoordinates = ReadCompressedCoordinates(stroke.PointCount);

            for (int i = 0; i < stroke.PointCount; i++)
            {
                stroke.Points.Add(new PointInk(
                    stroke.XCoordinates[i] * DeviceUnitsToPdfPoints,
                    stroke.YCoordinates[i] * DeviceUnitsToPdfPoints));
            }

            // Read stroke properties if any
            while (_reader.BaseStream.Position < strokeEndPos)
            {
                int propertyTag = ReadMultiByteEncodedInt();
                int propertySize = ReadMultiByteEncodedInt();
                byte[] propertyData = _reader.ReadBytes(propertySize);

                stroke.Properties.Add(new StrokeProperty(propertyTag, propertyData));
            }

            _reader.BaseStream.Seek(strokeEndPos, SeekOrigin.Begin);

            return stroke;
        }

        private Hashtable ReadGuidTable()
        {
            var table = new Hashtable();
            int tableSize = ReadMultiByteEncodedInt();
            int guidCount = tableSize / 16; // Each GUID is 16 bytes

            for (int i = 0; i < guidCount; i++)
            {
                byte[] guidBytes = _reader.ReadBytes(16);
                Guid guid = new Guid(guidBytes);
                table.Add(i + CUSTOM_GUID_BASE_INDEX, guid);
            }

            return table;
        }

        private RectangleInk ReadInkSpaceRectangle()
        {
            // Read 4 signed integers (left, top, right, bottom)
            int left = ReadMultiByteEncodedSignedInt();
            int top = ReadMultiByteEncodedSignedInt();
            int right = ReadMultiByteEncodedSignedInt();
            int bottom = ReadMultiByteEncodedSignedInt();

            return new RectangleInk(left, top, right, bottom);
        }

        private DrawingAttributes ReadDrawingAttributesBlock()
        {
            int blockSize = ReadMultiByteEncodedInt();
            long blockEndPos = _reader.BaseStream.Position + blockSize;

            var attributes = new List<DrawingAttribute>();

            while (_reader.BaseStream.Position < blockEndPos)
            {
                int propertyTag = _reader.ReadByte();

                switch (propertyTag)
                {
                    case TAG_COLORREF:
                        byte[] colorBytes = _reader.ReadBytes(4);
                        attributes.Add(new DrawingAttribute(propertyTag, BitConverter.ToInt32(colorBytes, 0)));
                        break;
                    case TAG_PEN_WIDTH:
                        attributes.Add(new DrawingAttribute(propertyTag, ReadFloat()));
                        break;
                    case TAG_PEN_HEIGHT: // TAG_PEN_HEIGHT (float)
                        attributes.Add(new DrawingAttribute(propertyTag, ReadFloat()));
                        break;
                    case TAG_PEN_TIP: // TAG_PEN_TIP (byte)
                        attributes.Add(new DrawingAttribute(propertyTag, (PenTip)_reader.ReadByte()));
                        break;
                    case TAG_DRAWING_FLAGS: // TAG_DRAWING_FLAGS (int)
                        attributes.Add(new DrawingAttribute(propertyTag, ReadMultiByteEncodedInt()));
                        break;
                    case 0x48:
                        colorBytes = _reader.ReadBytes(4);
                        attributes.Add(new DrawingAttribute(propertyTag, BitConverter.ToInt32(colorBytes, 0)));
                        break;
                    case 0x90:
                        attributes.Add(new DrawingAttribute(propertyTag, (PenTip)_reader.ReadByte()));
                        break;
                    case 0x45:
                        attributes.Add(new DrawingAttribute(propertyTag, ReadMultiByteEncodedInt()));
                        break;
                    case 0x46:
                        attributes.Add(new DrawingAttribute(propertyTag, ReadMultiByteEncodedInt()));
                        break;
                    default:
                        int size = ReadMultiByteEncodedInt();
                        byte[] data = _reader.ReadBytes(size);
                        attributes.Add(new DrawingAttribute(propertyTag, data));
                        break;
                }
            }
            _reader.BaseStream.Seek(blockEndPos, SeekOrigin.Begin);

            return DrawingAttributes.FromTagList(attributes);
        }

        private List<DrawingAttributes> ReadDrawingAttributesTable()
        {
            var table = new List<DrawingAttributes>();
            int tableSize = ReadMultiByteEncodedInt();
            long tableEndPos = _reader.BaseStream.Position + tableSize;

            while (_reader.BaseStream.Position < tableEndPos)
            {
                table.Add(ReadDrawingAttributesBlock());
            }

            _reader.BaseStream.Seek(tableEndPos, SeekOrigin.Begin);

            return table;
        }

        private List<StrokeDescriptorBlock> ReadStrokeDescriptorTable()
        {
            var table = new List<StrokeDescriptorBlock>();
            int tableSize = ReadMultiByteEncodedInt();
            long tableEndPos = _reader.BaseStream.Position + tableSize;

            while (_reader.BaseStream.Position < tableEndPos)
            {
                int blockSize = ReadMultiByteEncodedInt();
                var block = new StrokeDescriptorBlock();

                // Read descriptor components
                if (blockSize > 0)
                {
                    long blockEndPos = _reader.BaseStream.Position + blockSize;

                    // Check for NO_X/NO_Y tags
                    int nextTag = PeekNextTag();
                    if (nextTag == TAG_NO_X)
                    {
                        ReadMultiByteEncodedInt(); // Consume the tag
                        block.HasXData = false;
                    }

                    nextTag = PeekNextTag();
                    if (nextTag == TAG_NO_Y)
                    {
                        ReadMultiByteEncodedInt(); // Consume the tag
                        block.HasYData = false;
                    }

                    // Read packet properties
                    while (_reader.BaseStream.Position < blockEndPos)
                    {
                        int tag = PeekNextTag();

                        if (tag == TAG_BUTTONS)
                        {
                            ReadMultiByteEncodedInt(); // Consume the tag
                            block.ButtonCount = ReadMultiByteEncodedInt();

                            // Read button GUIDs
                            for (int i = 0; i < block.ButtonCount; i++)
                            {
                                int buttonTag = ReadMultiByteEncodedInt();
                                block.ButtonTags.Add(buttonTag);
                            }
                        }
                        else if (tag == TAG_STROKE_PROPERTY_LIST)
                        {
                            ReadMultiByteEncodedInt(); // Consume the tag

                            // Read stroke property tags
                            while (_reader.BaseStream.Position < blockEndPos)
                            {
                                int propertyTag = ReadMultiByteEncodedInt();
                                block.StrokePropertyTags.Add(propertyTag);
                            }
                        }
                        else
                        {
                            // Packet property
                            int propertyTag = ReadMultiByteEncodedInt();
                            block.PacketProperties.Add(propertyTag);
                        }
                    }
                }

                table.Add(block);
            }
            _reader.BaseStream.Seek(tableEndPos, SeekOrigin.Begin);
            return table;
        }

        private List<TransformBlock> ReadTransformTable()
        {
            var table = new List<TransformBlock>();
            int tableSize = ReadMultiByteEncodedInt();
            long tableEndPos = _reader.BaseStream.Position + tableSize;

            while (_reader.BaseStream.Position < tableEndPos)
            {
                int tag = ReadMultiByteEncodedInt();
                var block = new TransformBlock();
                block.Tag = tag;
                switch (tag)
                {
                    case TAG_TRANSFORM:
                        block.M11 = ReadFloat();
                        block.M12 = ReadFloat();
                        block.M21 = ReadFloat();
                        block.M22 = ReadFloat();
                        block.DX = ReadFloat();
                        block.DY = ReadFloat();
                        break;

                    case TAG_TRANSFORM_ISOTROPIC_SCALE:
                        float value = ReadFloat();
                        block.M11 = value;
                        block.M22 = value;
                        break;

                    case TAG_TRANSFORM_ANISOTROPIC_SCALE:
                        block.M11 = ReadFloat();
                        block.M22 = ReadFloat();
                        break;

                    case TAG_TRANSFORM_ROTATE:
                        block.Angle = ReadMultiByteEncodedInt() / 100f; // Stored in 1/100 degree units
                        break;

                    case TAG_TRANSFORM_TRANSLATE:
                        block.DX = ReadFloat();
                        block.DY = ReadFloat();
                        break;

                    case TAG_TRANSFORM_SCALE_AND_TRANSLATE:
                        block.M11 = ReadFloat();
                        block.M22 = ReadFloat();
                        block.DX = ReadFloat();
                        block.DY = ReadFloat();
                        break;

                    default:
                        throw new DiagramException("Unknown transform tag");
                }

                table.Add(block);
            }
            _reader.BaseStream.Seek(tableEndPos, SeekOrigin.Begin);
            return table;
        }

        private List<MetricBlock> ReadMetricTable()
        {
            var table = new List<MetricBlock>();
            int tableSize = ReadMultiByteEncodedInt();
            long tableEndPos = _reader.BaseStream.Position + tableSize;

            while (_reader.BaseStream.Position < tableEndPos)
            {
                int blockSize = ReadMultiByteEncodedInt();
                var block = new MetricBlock();
                long blockEndPos = _reader.BaseStream.Position + blockSize;

                while (_reader.BaseStream.Position < blockEndPos)
                {
                    int propertyTag = ReadMultiByteEncodedInt();
                    int entrySize = ReadMultiByteEncodedInt();
                    var entry = new MetricBlockEntry();
                    entry.PropertyTag = propertyTag ;

                    // Read metric values (simplified)
                    entry.LogicalMin = ReadMultiByteEncodedSignedInt();
                    entry.LogicalMax = ReadMultiByteEncodedSignedInt();
                    entry.Units = _reader.ReadByte();
                    entry.Resolution = ReadFloat();

                    block.Entries.Add(entry);
                }

                table.Add(block);
            }
            _reader.BaseStream.Seek(tableEndPos, SeekOrigin.Begin);
            return table;
        }


        private SizeInk ReadHimetricSize()
        {
            // HIMETRIC_SIZE contains width and height in HIMETRIC units (0.01mm)
            int size = ReadMultiByteEncodedInt();
            int width = ReadMultiByteEncodedInt();
            int height = ReadMultiByteEncodedInt();
            return new SizeInk(width, height);
        }

        private List<int> ReadStrokeIds()
        {
            int count = ReadMultiByteEncodedInt();
            var ids = new List<int>(count);

            for (int i = 0; i < count; i++)
            {
                ids.Add(ReadMultiByteEncodedInt());
            }

            return ids;
        }

        private List<int> ReadCompressedCoordinates(int count)
        {
            var coordinates = new List<int>(count);
            byte compressionType = _reader.ReadByte();


            if ((compressionType & 0xc0) == 0x00) // PACKET_BIT_PACK
            {
                int cBits = compressionType & 0x1f;
                bool isDeltaDelta = (compressionType & 0x20) != 0;
                int totalBits = cBits * count;
                int totalBytes = (totalBits + 7) / 8;
                byte[] packed = _reader.ReadBytes(totalBytes);
                BitReader bitReader = new BitReader(packed);

                if (isDeltaDelta)
                {
                    int x0 = ReadMultiByteEncodedInt();
                    int dx = ReadSignedBits(bitReader, cBits);
                    coordinates.Add(x0);
                    coordinates.Add(x0 + dx);

                    for (int i = 2; i < count; i++)
                    {
                        int ddx = ReadSignedBits(bitReader, cBits);
                        int xi = 2 * coordinates[i - 1] - coordinates[i - 2] + ddx;
                        coordinates.Add(xi);
                    }
                }
                else
                {
                    for (int i = 0; i < count; i++)
                    {
                        coordinates.Add(ReadSignedBits(bitReader, cBits));
                    }
                }
            }
            else
            {
                throw new DiagramException("Unsupported compression type");
            }

            return coordinates;
        }

        private int ReadSignedBits(BitReader bitReader, int bitCount)
        {
            int raw = bitReader.ReadBits(bitCount);

            if ((raw & (1 << (bitCount - 1))) != 0)
            {
                raw |= (-1 << bitCount);
            }
            return raw;
        }

        private int ReadMultiByteEncodedInt()
        {
            int result = 0;
            byte b;
            int shift = 0;

            do
            {
                b = _reader.ReadByte();
                result |= (b & 0x7F) << shift;
                shift += 7;
            } while ((b & 0x80) != 0);

            return result;
        }

        private int ReadMultiByteEncodedSignedInt()
        {
            int unsignedValue = ReadMultiByteEncodedInt();
            bool isNegative = (unsignedValue & 1) != 0;
            int absoluteValue = unsignedValue >> 1;
            return isNegative ? -absoluteValue : absoluteValue;
        }

        private long ReadMultiByteEncodedLong()
        {
            long result = 0;
            byte b;
            int shift = 0;

            do
            {
                b = _reader.ReadByte();
                result |= (long)(b & 0x7F) << shift;
                shift += 7;
            } while ((b & 0x80) != 0);

            return result;
        }

        private float ReadFloat()
        {
            byte[] bytes = _reader.ReadBytes(4);
            return BitConverter.ToSingle(bytes, 0);
        }

        private int PeekNextTag()
        {
            long currentPos = _reader.BaseStream.Position;
            int tag = ReadMultiByteEncodedInt();
            _reader.BaseStream.Position = currentPos;
            return tag;
        }

        private void PutTagBack(int tag)
        {
            // This is simplified - in reality we'd need to put back the exact bytes
            // For this example, we'll just remember the tag and handle it in the caller

            long target = _reader.BaseStream.Position - 1;
            _reader.BaseStream.Seek(target, SeekOrigin.Begin);
        }

        private bool IsLocalPropertyTag(int tag)
        {
            return tag == TAG_STROKE || tag == TAG_DIDX || tag == TAG_SIDX ||
                   tag == TAG_TIDX || tag == TAG_MIDX;
        }

        // Constants from the specification
        private const int TAG_INK_SPACE_RECT = 0;
        private const int TAG_GUID_TABLE = 1;
        private const int TAG_DRAW_ATTRS_TABLE = 2;
        private const int TAG_DRAW_ATTRS_BLOCK = 3;
        private const int TAG_STROKE_DESC_TABLE = 4;
        private const int TAG_STROKE_DESC_BLOCK = 5;
        private const int TAG_BUTTONS = 6;
        private const int TAG_NO_X = 7;
        private const int TAG_NO_Y = 8;
        private const int TAG_DIDX = 9;
        private const int TAG_STROKE = 10;
        private const int TAG_STROKE_PROPERTY_LIST = 11;
        private const int TAG_POINT_PROPERTY = 12;
        private const int TAG_SIDX = 13;
        private const int TAG_TRANSFORM_TABLE = 15;
        private const int TAG_TRANSFORM = 16;
        private const int TAG_TRANSFORM_ISOTROPIC_SCALE = 17;
        private const int TAG_TRANSFORM_ANISOTROPIC_SCALE = 18;
        private const int TAG_TRANSFORM_ROTATE = 19;
        private const int TAG_TRANSFORM_TRANSLATE = 20;
        private const int TAG_TRANSFORM_SCALE_AND_TRANSLATE = 21;
        private const int TAG_TIDX = 23;
        private const int TAG_METRIC_TABLE = 24;
        private const int TAG_METRIC_BLOCK = 25;
        private const int TAG_MIDX = 26;
        private const int TAG_PEN_WIDTH = 19;
        private const int TAG_COLORREF = 18;
        public const int TAG_PEN_HEIGHT = 20;
        public const int TAG_PEN_TIP = 21;
        public const int TAG_DRAWING_FLAGS = 22;
        private const int TAG_PERSISTENT_FORMAT = 28;
        private const int TAG_HIMETRIC_SIZE = 29;
        private const int TAG_STROKE_IDS = 30;

        private const int CUSTOM_GUID_BASE_INDEX = 100;

        private const int MAX_BAB_INDEX = 47;
        private const int DEFAULT_BAB_INDEX = 0;
    }

    internal class BitReader
    {
        private readonly byte[] _data;
        private int _bitPosition;

        public BitReader(byte[] data)
        {
            _data = data;
            _bitPosition = 0;
        }

        public int ReadBits(int count)
        {
            int value = 0;
            for (int i = 0; i < count; i++)
            {
                int byteIndex = _bitPosition / 8;
                int bitIndex = _bitPosition % 8;
                int bit = (_data[byteIndex] >> (7 - bitIndex)) & 1;
                value = (value << 1) | bit;
                _bitPosition++;
            }
            return value;
        }
    }


    // Data model classes
    internal class InkObject
    {

        private GlobalProperties mGlobalProperties;
        public GlobalProperties GlobalProperties
        {
            get { return mGlobalProperties; }
            set { mGlobalProperties = value; }
        }

        private List<Stroke> mStrokes = new List<Stroke>();
        public List<Stroke> Strokes
        {
            get { return mStrokes; }
            set { mStrokes = value; }
        }

        public PointInk GetCenterPoint()
        {
            PointInk result = new PointInk(0, 0);


            double centerX = 0;
            double centerY = 0;
            if (mStrokes.Count >= 1)
            {
                double minX = ((PointInk)(((Stroke)mStrokes[0]).Points[0])).X;
                double maxX = ((PointInk)(((Stroke)mStrokes[0]).Points[0])).X;
                double minY = ((PointInk)(((Stroke)mStrokes[0]).Points[0])).Y;
                double maxY = ((PointInk)(((Stroke)mStrokes[0]).Points[0])).Y;
                foreach (Stroke stroke in mStrokes)
                {
                    
                    for (int i = 1; i < stroke.Points.Count; i++)
                    {
                        PointInk p = (PointInk)stroke.Points[i];
                        if (p.X < minX) minX = p.X;
                        if (p.X > maxX) maxX = p.X;
                        if (p.Y < minY) minY = p.Y;
                        if (p.Y > maxY) maxY = p.Y;
                    }


                }

                centerX = (minX + maxX) / 2;
                centerY = (minY + maxY) / 2;
                result = new PointInk(centerX, centerY);
            }
            return result;
        }

    }

    internal class GlobalProperties
    {
        private RectangleInk mInkSpaceRectangle ;
        public RectangleInk InkSpaceRectangle
        {
            get { return mInkSpaceRectangle; }
            set { mInkSpaceRectangle = value; }
        }
        private Hashtable mGuidTable = new Hashtable();
        public Hashtable GuidTable
        {
            get { return mGuidTable; }
            set { mGuidTable = value; }
        }


        private List<DrawingAttributes> mDrawingAttributesTable = new List<DrawingAttributes>();
        public List<DrawingAttributes> DrawingAttributesTable
        {
            get { return mDrawingAttributesTable; }
            set { mDrawingAttributesTable = value; }
        }

        private List<StrokeDescriptorBlock> mStrokeDescriptorTable = new List<StrokeDescriptorBlock>();
        public List<StrokeDescriptorBlock> StrokeDescriptorTable
        {
            get { return mStrokeDescriptorTable; }
            set { mStrokeDescriptorTable = value; }
        }


        private List<TransformBlock> mTransformTable = new List<TransformBlock>();
        public List<TransformBlock> TransformTable
        {
            get { return mTransformTable; }
            set { mTransformTable = value; }
        }

        private List<MetricBlock> mMetricTable = new List<MetricBlock>();
        public List<MetricBlock> MetricTable
        {
            get { return mMetricTable; }
            set { mMetricTable = value; }
        }

        private List<CustomProperty> mCustomProperties = new List<CustomProperty>();
        public List<CustomProperty> CustomProperties
        {
            get { return mCustomProperties; }
            set { mCustomProperties = value; }
        }

        private SizeInk mHimetricSize;
        public SizeInk HimetricSize
        {
            get { return mHimetricSize; }
            set { mHimetricSize = value; }
        }

        private List<int> mStrokeIds;
        public List<int> StrokeIds
        {
            get { return mStrokeIds; }
            set { mStrokeIds = value; }
        }

    }

    internal class Stroke
    {
        private int mDrawingAttributesIndex;
        public int DrawingAttributesIndex
        {
            get { return mDrawingAttributesIndex; }
            set { mDrawingAttributesIndex = value; }
        }

        private int mStrokeDescriptorIndex;
        public int StrokeDescriptorIndex
        {
            get { return mStrokeDescriptorIndex; }
            set { mStrokeDescriptorIndex = value; }
        }

        private int mTransformIndex;
        public int TransformIndex
        {
            get { return mTransformIndex; }
            set { mTransformIndex = value; }
        }

        private int mMetricIndex;
        public int MetricIndex
        {
            get { return mMetricIndex; }
            set { mMetricIndex = value; }
        }

        private int mPointCount;
        public int PointCount
        {
            get { return mPointCount; }
            set { mPointCount = value; }
        }
 

        private List<PointInk> mPoints = new List<PointInk>();
        public List<PointInk> Points
        {
            get { return mPoints; }
            set { mPoints = value; }
        }

        private DrawingAttributes mAttributes = new DrawingAttributes();
        public DrawingAttributes Attributes
        {
            get { return mAttributes; }
            set { mAttributes = value; }
        }

        private List<int> mXCoordinates;
        public List<int> XCoordinates
        {
            get { return mXCoordinates; }
            set { mXCoordinates = value; }
        }

        private List<int> mYCoordinates;
        public List<int> YCoordinates
        {
            get { return mYCoordinates; }
            set { mYCoordinates = value; }
        }

        private List<StrokeProperty> mProperties = new List<StrokeProperty>();
        public List<StrokeProperty> Properties
        {
            get { return mProperties; }
            set { mProperties = value; }
        }
    }

    internal class PointInk
    {
        private double mX;
        public double X
        {
            get { return mX; }
            set { mX = value; }
        }
        private double mY;
        public double Y
        {
            get { return mY; }
            set { mY = value; }
        }

        public PointInk(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    internal class DrawingAttribute
    {

        private int mTag;
        public int Tag
        {
            get { return mTag; }
            set { mTag = value; }
        }


        private object mValue;
        public object Value
        {
            get { return mValue; }
            set { mValue = value; }
        }


        public DrawingAttribute(int tag, object value)
        {
            Tag = tag;
            Value = value;
        }
    }

    internal class DrawingAttributes : ICloneable
    {
        public const double DefaultWidth = 1.0;
        public const int DefaultColor = -16777216;
        public const PenTip DefaultTip = PenTip.Ball;
        public const bool DefaultFitToCurve = false;
        public const bool DefaultIgnorePressure = false;

        private double mWidth = DefaultWidth;
        public double Width
        {
            get { return mWidth; }
            set { mWidth = value; }
        }
        private int mColor = DefaultColor;
        public int Color
        {
            get { return mColor; }
            set { mColor = value; }
        }
        private PenTip mTip = DefaultTip;
        public PenTip Tip
        {
            get { return mTip; }
            set { mTip = value; }
        }
        private bool mFitToCurve = DefaultFitToCurve;
        public bool FitToCurve
        {
            get { return mFitToCurve; }
            set { mFitToCurve = value; }
        }

        private bool mIgnorePressure = DefaultIgnorePressure;
        public bool IgnorePressure
        {
            get { return mIgnorePressure; }
            set { mIgnorePressure = value; }
        }

        private double mHeight = DefaultWidth;
        public double Height
        {
            get { return mHeight; }
            set { mHeight = value; }
        }

        public object Clone()
        {
            DrawingAttributes attrs = new DrawingAttributes();
            attrs.Width = this.Width;
            attrs.Color = this.Color;
            attrs.Tip = this.Tip;
            attrs.FitToCurve = this.FitToCurve;
            attrs.IgnorePressure = this.IgnorePressure;
            attrs.Height = this.Height;
            return attrs;


        }

        public static DrawingAttributes FromTagList(List<DrawingAttribute> attributes)
        {
            var da = new DrawingAttributes();

            foreach (var attr in attributes)
            {
                switch (attr.Tag)
                {
                    case 18: // TAG_COLORREF
                        da.Color = (int)attr.Value;
                        break;
                    case 19: // TAG_PEN_WIDTH
                        da.Width = Convert.ToSingle(attr.Value);
                        da.Height = da.Width;
                        break;
                    case 20: // TAG_PEN_HEIGHT
                        da.Height = Convert.ToSingle(attr.Value);
                        break;
                    case 21: // TAG_PEN_TIP
                        da.Tip = (PenTip)attr.Value;
                        break;
                    case 22: // TAG_DRAWING_FLAGS
                        ParseDrawingFlags((int)attr.Value, da);
                        break;
                    case 0x48:
                        da.Color = (int)attr.Value;
                        break;
                    case 0x90:
                        da.Tip = (PenTip)attr.Value;
                        break;
                    case 0x45:
                        da.Width = (int)attr.Value * 96.0 / 2540.0;
                        da.Height = da.Width;
                        break;
                    case 0x46:
                        da.Height = (int)attr.Value * 96.0 / 2540.0;
                        break;
                }
            }

            return da;
        }

        private static void ParseDrawingFlags(int flags, DrawingAttributes da)
        {
            da.FitToCurve = (flags & 0x01) != 0;
            da.IgnorePressure = (flags & 0x02) != 0;
        }

        public static int FromArgb(byte a, byte r, byte g, byte b)
        {
            return (a << 24) | (r << 16) | (g << 8) | b;
        }

        public void GetArgb(out byte a, out byte r, out byte g, out byte b)
        {
            a = (byte)((Color >> 24) & 0xFF);
            r = (byte)((Color >> 16) & 0xFF);
            g = (byte)((Color >> 8) & 0xFF);
            b = (byte)(Color & 0xFF);
        }
    }

    internal enum PenTip
    {
        Ball = 0,
        Rectangle = 1,
        Ellipse = 2
    }

    internal class StrokeDescriptorBlock
    {


        private bool mHasXData = true;
        public bool HasXData
        {
            get { return mHasXData; }
            set { mHasXData = value; }
        }
        private bool mHasYData = true;
        public bool HasYData
        {
            get { return mHasYData; }
            set { mHasYData = value; }
        }
        private List<int> mPacketProperties = new List<int>();
        public List<int> PacketProperties
        {
            get { return mPacketProperties; }
            set { mPacketProperties = value; }
        }
    
        private int mButtonCount;
        public int ButtonCount
        {
            get { return mButtonCount; }
            set { mButtonCount = value; }
        }
        private List<int> mButtonTags = new List<int>();
        public List<int> ButtonTags
        {
            get { return mButtonTags; }
            set { mButtonTags = value; }
        }

        private List<int> mStrokePropertyTags = new List<int>();
        public List<int> StrokePropertyTags
        {
            get { return mStrokePropertyTags; }
            set { mStrokePropertyTags = value; }
        }
    }

    internal class TransformBlock
    {
        private int mTag;
        public int Tag
        {
            get { return mTag; }
            set { mTag = value; }
        }
        private float mM11;
        public float M11
        {
            get { return mM11; }
            set { mM11 = value; }
        }
        private float mM12;
        public float M12
        {
            get { return mM12; }
            set { mM12 = value; }
        }
        private float mM21;
        public float M21
        {
            get { return mM21; }
            set { mM21 = value; }
        }

        private float mM22;
        public float M22
        {
            get { return mM22; }
            set { mM22 = value; }
        }

        private float mDX;
        public float DX
        {
            get { return mDX; }
            set { mDX = value; }
        }
        private float mDY;
        public float DY
        {
            get { return mDY; }
            set { mDY = value; }
        }

        private float mAngle;
        public float Angle
        {
            get { return mAngle; }
            set { mAngle = value; }
        }

    }

    internal class MetricBlock
    {

        private List<MetricBlockEntry> mEntries = new List<MetricBlockEntry>();
        public List<MetricBlockEntry> Entries
        {
            get { return mEntries; }
            set { mEntries = value; }
        }
    }

    internal class MetricBlockEntry
    {

        private int mPropertyTag;
        public int PropertyTag
        {
            get { return mPropertyTag; }
            set { mPropertyTag = value; }
        }

        private int mLogicalMin;
        public int LogicalMin
        {
            get { return mLogicalMin; }
            set { mLogicalMin = value; }
        }

        private int mLogicalMax;
        public int LogicalMax
        {
            get { return mLogicalMax; }
            set { mLogicalMax = value; }
        }
        private byte mUnits;
        public byte Units
        {
            get { return mUnits; }
            set { mUnits = value; }
        }
        private float mResolution;
        public float Resolution
        {
            get { return mResolution; }
            set { mResolution = value; }
        }

    }

    internal class CustomProperty
    {
        private Guid mPropertyGuid;
        public Guid PropertyGuid
        {
            get { return mPropertyGuid; }
            set { mPropertyGuid = value; }
        }

        private byte[] mData;
        public byte[] Data
        {
            get { return mData; }
            set { mData = value; }
        }

        public CustomProperty(Guid propertyGuid, byte[] data)
        {
            PropertyGuid = propertyGuid;
            Data = data;
        }
    }

    internal class StrokeProperty
    {

        private int mTag;
        public int Tag
        {
            get { return mTag; }
            set { mTag = value; }
        }

        private byte[] mData;
        public byte[] Data
        {
            get { return mData; }
            set { mData = value; }
        }

        public StrokeProperty(int tag, byte[] data)
        {
            Tag = tag;
            Data = data;
        }
    }

    internal class RectangleInk
    {
        private int mLeft;
        public int Left
        {
            get { return mLeft; }
            set { mLeft = value; }
        }
        private int mTop;
        public int Top
        {
            get { return mTop; }
            set { mTop = value; }
        }

        private int mRight;
        public int Right
        {
            get { return mRight; }
            set { mRight = value; }
        }

        private int mBottom;
        public int Bottom
        {
            get { return mBottom; }
            set { mBottom = value; }
        }

        public double Width ;
        public double Height;

        public RectangleInk(int left, int top, int right, int bottom)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
            Width = Right - Left;
            Height = Bottom - Top;

        }
    }
    internal class SizeInk
    {

        private int mWidth;
        public int Width
        {
            get { return mWidth; }
            set { mWidth = value; }
        }
        private int mHeight;
        public int Height
        {
            get { return mHeight; }
            set { mHeight = value; }
        }

        public SizeInk(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }
}
