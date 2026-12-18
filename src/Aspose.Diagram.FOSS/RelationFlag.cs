namespace Aspose.Diagram
{
    /// <summary>
    ///Stores the relationships between shapes.
    /// </summary>
    public enum RelationFlag
    {
        /// <summary>
        /// Shapes that are members of this container.
        /// </summary>
        MembersOfContainerShapes=1,
        /// <summary>
        /// Shapes that are members of this list.
        /// </summary>
        MembersOfListShapes=2,
        /// <summary>
        /// Callouts that are associated with this shape.
        /// </summary>
        AssociatedWithCallouts=3,
        /// <summary>
        /// Containers that this shape is a member of.
        /// </summary>
        MemberOfContainers=4,
        /// <summary>
        /// List that this list item is a member of
        /// </summary>
        MemberOfList=5,
        /// <summary>
        /// Shape associated with this callout
        /// </summary>
        ShapeAssociatedWithCallout=6,
        /// <summary>
        /// Container on the left boundary edge of which this shape sits
        /// </summary>
        LeftBoundaryEdge=7,
        /// <summary>
        /// Container on the right boundary edge of which this shape sits
        /// </summary>
        RightBoundaryEdge=8,
        /// <summary>
        /// Container on the top boundary edge of which this shape sits
        /// </summary>
        TopBoundaryEdge=9,
        /// <summary>
        /// Container on the bottom boundary edge of which this shape sits
        /// </summary>
        BottomBoundaryEdge=10,
        /// <summary>
        /// List that this list overlaps
        /// </summary>
        ListOverlaps=11,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }

}
