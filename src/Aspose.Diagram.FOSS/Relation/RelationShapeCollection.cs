namespace Aspose.Diagram
{
    /// <summary>
    /// RelationShape collection.
    /// </summary>
    public class RelationShapeCollection : Collection<RelationShape>
    {

        #region Public methods


        /// <summary>
        /// Remove the relationShape from the collection.
        /// </summary>
        /// <param name="relationShape"></param>
        public void Remove(RelationShape relationShape)
        {
            InnerList.Remove(relationShape);
        }


        #endregion
    }
}
