using System;
using System.IO;
using System.Collections;

namespace Aspose.Diagram.Ss
{
    /// <summary>
    /// When I read all structured storage into memory, I read it into MemoryStream and MemoryStorage objects.
    /// This represents a directory that can contain other files (streams and storages).
    /// The key is the name of the element.
    /// </summary>
    internal class MemoryStorage : SortedList
    {
        /// <summary>
        /// Creates a storage with an empty guid.
        /// </summary>
        public MemoryStorage() : this(Guid.Empty)
        {
        }

        /// <summary>
        /// Creates a storage with a specified guid.
        /// </summary>
        public MemoryStorage(Guid clsid) : base(new MemoryStorageNameComparer())
        {
            mClsid = clsid;
        }

        public void Add(string name, MemoryStream stream)
        {
            base.Add(name, stream);			
        }

        public void Add(string name, MemoryStorage storage)
        {
            base.Add(name, storage);
        }

        public void RemoveMemoryStream(string name)
        {
            if (!base.ContainsKey(name))
                throw new InvalidOperationException(string.Format("Cannot find stream '{0}' in the storage.", name));
            base.Remove(name);
        }


        /// <summary>
        /// Gets a stream by the specified name or null. Sets the stream position to 0.
        /// </summary>
        public MemoryStream GetStream(string name)
        {
            MemoryStream result = this[name] as MemoryStream;
            if (result != null)
                result.Position = 0;
            return result;
        }

        /// <summary>
        /// Gets a stream by the specifed name or throws. Sets the stream position to 0.
        /// </summary>
        public MemoryStream FetchStream(string name)
        {
            MemoryStream result = GetStream(name);
            if (result == null)
                throw new InvalidOperationException(string.Format("Cannot find stream '{0}' in the storage.", name));
            return result;
        }

        public MemoryStorage GetStorage(string name)
        {
            return (MemoryStorage)this[name];
        }

        public MemoryStorage FetchStorage(string name)
        {
            MemoryStorage result = GetStorage(name);
            if (result == null)
                throw new InvalidOperationException(string.Format("Cannot find storage '{0}'.", name));
            return result;
        }
        
        /// <summary>
        /// A storage can optionally have a clsid.
        /// </summary>
        public Guid Clsid
        {
            get { return mClsid; }
            set { mClsid = value; }
        }

        private Guid mClsid = Guid.Empty;    // Must be initialized for Java to work.
    }
}