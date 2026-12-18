namespace Aspose.Diagram
{
    /// <summary>
    /// Contains elements that define a shape and relationflag.
    /// </summary>
    public class RelationShape
    {
        private Shape m_shape;
        private RelationFlag m_flag;

        /// <summary>
        /// Gets or sets the shape
        /// </summary>
        public Shape Shape
        {
            get { return m_shape; }
            set
            {
                this.m_shape = value;
            }
        }

        /// <summary>
        /// Gets or sets flag
        /// </summary>
        public RelationFlag Flag
        {
            get { return m_flag; }
            set
            {
                this.m_flag = value;
            }
        }
    }
            
}
