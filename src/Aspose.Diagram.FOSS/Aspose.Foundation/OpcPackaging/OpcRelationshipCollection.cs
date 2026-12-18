using System.Collections;

namespace Aspose.Diagram.Internal.Rendering
{
    internal class OpcRelationshipCollection : IEnumerable
    {
        public OpcRelationshipCollection(string partName)
        {
            mPartName = partName;
            mIdToRelTable = new SortedStringList(true);
            mTargetToRelTable = new SortedStringList(false);
        }

        /// <summary>
        /// Adds a relationship. Returns the relationship id.
        /// If a relationship to the specified target already exists, returns the existing relationship id.
        /// </summary>
        public string Add(string relType, string absoluteTarget, bool isExternal)
        {
            if (isExternal)
            {
                // RK It looks like MS Word writes full URL with protocol for file paths.
                if (UriUtil.IsFilePath(absoluteTarget))
                {
                    absoluteTarget = "file:///" + absoluteTarget;
                    absoluteTarget = UriUtil.EscapeHref(absoluteTarget);
                }
            }
            else
            {
                absoluteTarget = OpcPackage.MakeRelative(mPartName, absoluteTarget);
            }

            OpcRelationship rel = (OpcRelationship)mTargetToRelTable[absoluteTarget];
            if (rel != null)
            {
                // RK We are returning the existing relationship id and it is a good thing for OOXML files.
                // For example, the main document can refer to the same image multiple times,
                // it is just one relationship.
                return rel.Id;
            }
            else
            {
                string relId = string.Format("rId{0}", mRelIdCounter);
                mRelIdCounter++;

                Add(relId, relType, absoluteTarget, isExternal);
                return relId;
            }
        }

        /// <summary>
        /// This is used to add relationships when loading a package. 
        /// For resiliency purposes, if a duplicate id is encountered, it overrides the existing value.
        /// </summary>
        public void Add(string relId, string relType, string absoluteTarget, bool isExternal)
        {
            OpcRelationship rel = new OpcRelationship(relId, relType, absoluteTarget, isExternal);
            mIdToRelTable[relId] = rel;
            mTargetToRelTable[absoluteTarget] = rel;
        }

        /// <summary>
        /// Gets relationship by its id. Returns null if not found.
        /// </summary>
        public OpcRelationship GetById(string id)
        {
            return (OpcRelationship)mIdToRelTable[id]; 
        }

        /// <summary>
        /// Gets a first relationship that matches the specified relationship type.
        /// </summary>
        public OpcRelationship GetFirstByType(string type)
        {
            foreach (OpcRelationship rel in mIdToRelTable.GetValueList())
            {
                if (rel.Type == type)
                    return rel;
            }
            return null;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return mIdToRelTable.GetValueList().GetEnumerator();
        }

        public int Count
        {
            get { return mIdToRelTable.Count; }
        }

        /// <summary>
        /// Gets the name of the part to which these relationships belong to.
        /// </summary>
        public string PartName
        {
            get { return mPartName; }
        }

        private readonly string mPartName;
        private readonly SortedStringList mIdToRelTable;
        private readonly SortedStringList mTargetToRelTable;
        private int mRelIdCounter = 1;
    }
}
