using System;
using System.IO;

namespace Aspose.Diagram.Internal.Rendering
{
    internal class OpcPackagePart
    {
        public OpcPackagePart(string partName, string contentType)
        {
            MiscUtils.CheckHasChars(partName, "partName");

            mName = partName;
            mContentType = contentType;
            mStream = new MemoryStream();

            mRels = new OpcRelationshipCollection(partName);
        }

        public void WriteDebug(string fileName)
        {
            Stream dstStream = File.Create(fileName);
            try
            {
                mStream.Position = 0;
                MiscUtils.CopyStream(mStream, dstStream);
                mStream.Position = 0;
            }
            finally
            {
                mStream.Close();
            }
        }

        /// <summary>
        /// Retrieves the target for the specified relationship id.
        /// If the target is external, removes the file:/// prefix.
        /// If the taget is internal, returns the absolute part name.
        /// </summary>
        public string GetRelationshipTarget(string relId)
        {
            if (!MiscUtils.HasChars(relId))
                return "";

            OpcRelationship rel = mRels.GetById(relId);
            if (rel == null)
                return "";

            if (rel.IsExternal)
            {
                string target = rel.Target;
                // RK File paths are stored with the protocol prefix in DOCX, but without it
                // in the model and other formats, therefore it is best to remove it. 
                if (target.StartsWith("file:///"))
                {
                    target = target.Replace("file:///", "");
                    target = UriUtil.UnescapeHref(target);
                }
                return target;
            }
            else
            {
                // An internal relationship. 
                if (UriUtil.IsSubAddressOnly(rel.Target))
                {
                    // I think this is used when target is a bookmark. In this case just return the name as is.
                    return rel.Target;
                }
                else
                {
                    // The target is another part, return its absolute name.
                    return GetRelatedPartName(rel);
                }
            }
        }

        /// <summary>
        /// Gets the absolute name of the related (child) part from the specified relationship.
        /// The relationship must be from the relationship collection of this part.
        /// The relationship must be internal.
        /// </summary>
        public string GetRelatedPartName(OpcRelationship rel)
        {
            if (rel.IsExternal)
                throw new InvalidOperationException("An internal target is expected here.");

            return OpcPackageBase.MakeAbsolute(mName, rel.Target);
        }

        /// <summary>
        /// The name of the part (with name path).
        /// 
        /// This seems to corresponds to "part name" as per the OPC specification, 
        /// that is "/segment1/segment2" (starts with "/").
        /// </summary>
        public string Name
        {
            get { return mName; }
        }

        /// <summary>
        /// The extension of the part name (without the dot).
        /// </summary>
        public string Extension
        {
            get { return Path.GetExtension(mName).TrimStart('.'); }
        }

        /// <summary>
        /// The MIME type of the content stream.
        /// </summary>
        public string ContentType
        {
            get { return mContentType; }
            set { mContentType = value; }
        }

        /// <summary>
        /// The content data stream of the part.
        /// 
        /// If the package is loaded into memory (normal method), then this is a MemoryStream.
        /// But if the package is loaded using the memory-optimized method, then this is a FileStream of a temporary file.
        /// </summary>
        public Stream Stream
        {
            get { return mStream; }
            set { mStream = value; }
        }

        /// <summary>
        /// This is part of the memory-optimized method. Allows to get the part as a memory stream.
        /// </summary>
        public MemoryStream GetAsMemoryStream()
        {
            return MiscUtils.CopyStreamIfNotMemory(mStream);
        }

        /// <summary>
        /// Relationships for this package part.
        /// </summary>
        public OpcRelationshipCollection Rels
        {
            get { return mRels; }
        }

        private readonly string mName;
        private string mContentType;
        private Stream mStream;
        private readonly OpcRelationshipCollection mRels;
    }

}
