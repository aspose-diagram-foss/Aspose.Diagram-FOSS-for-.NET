namespace Aspose.Diagram
{
    /// <summary>
    /// Depending on the target of the parent validation issue, specifies either the page, or both the page and the shape, that the parent validation issue is associated with. If the target of the parent validation issue is a document, IssueTarget specifies neither a page nor a shape.
    /// </summary>
    public class IssueTarget
    {

        #region Private Fields
        /// <summary>
        /// Specifies the unique identifier of the page that is associated with the parent validation issue. If the target is the document, the PageID value can be 0xFFFFFFFF.
        /// </summary>
        private long PageID;
        /// <summary>
        /// Specifies the unique identifier of the shape that is associated with the parent validation issue. If the target is the document or a page, the ShapeID value can be 0xFFFFFFFF.
        /// </summary>
        private long ShapeID;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="pageID"></param>
        /// <param name="shapeID"></param>
        public IssueTarget(long pageID, long shapeID)
        {
            PageID = pageID;
            ShapeID = shapeID;
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return PageID == ShareConst.LongDefault && ShapeID == ShareConst.LongDefault; }
        }

        /// <summary>
        /// Specifies the unique identifier of the page that is associated with the parent validation issue. If the target is the document, the PageID value can be 0xFFFFFFFF.
        /// </summary>
        public long PageId
        {
            get { return PageID; }
            set { PageID = value; }
        }

        /// <summary>
        /// Specifies the unique identifier of the shape that is associated with the parent validation issue. If the target is the document or a page, the ShapeID value can be 0xFFFFFFFF.
        /// </summary>
        public long ShapeId
        {
            get { return ShapeID; }
            set { ShapeID = value; }
        }

        #endregion

    }
}
