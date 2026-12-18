using System.Collections;

namespace Aspose.Diagram.Internal.Rendering
{
	internal class OpcPackagePartCollection : IEnumerable
	{
        public OpcPackagePartCollection()
        {
            // Have to use sorted string list to ensure the same order of items in .NET and Java so the golds are the same.
            mItems = new SortedStringList(false);
        }

        public int Count
        {
            get { return mItems.Count; }
        }

        public void Add(OpcPackagePart part) 
        {
            mItems.Add(part.Name, part);
        }

        public bool Contains(string name)
        {
            return mItems.Contains(name);
        }

        public OpcPackagePart this[string name]
        {
            get { return (OpcPackagePart)mItems[name]; }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return mItems.GetValueList().GetEnumerator();
        }

        private readonly SortedStringList mItems;
    }
}
