namespace Aspose.Diagram
{
    /// <summary>
    /// Filters the array of returned shape IDs by the directionality of the connectors.
    /// </summary>
    public enum ConnectedShapesFlags
    {
        /// <summary>
        /// Return IDs of shapes that are associated with both incoming and outgoing connections.
        /// </summary>
        ConnectedShapesAllNodes,
        /// <summary>
        /// Return IDs of shapes that are associated with incoming connections.
        /// </summary>
        ConnectedShapesIncomingNodes,
        /// <summary>
        /// Return IDs of shapes that are associated with outgoing connections.
        /// </summary>
        ConnectedShapesOutgoingNodes
    }
}
