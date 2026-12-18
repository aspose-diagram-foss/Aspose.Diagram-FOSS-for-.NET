namespace Aspose.Diagram
{
    /// <summary>
    /// Represents the gradient stop collection.
    /// </summary>

    public class GradientStopCollection : Collection<GradientStop>
    {
        GradientFill m_Fill;
        private Node m_parent;
        internal GradientFill GradientFill
        {
            get
            {
                return this.m_Fill;
            }
        }
        internal GradientStopCollection(Node parent)
        {
            this.m_parent = parent;
            Init();
        }
        private void Init()
        {
         
        }
        /// <summary>
        /// Add a gradient stop.
        /// </summary>
        /// <param name="position">The position of the stop,in unit of percentage.</param>
        /// <param name="color">The color of the stop.</param>

        public void Add(DoubleValue position, ColorValue color)
        {
            GradientStop stop = new GradientStop();
            stop.Position = position;
            stop.Color = color;

            Add(stop);
        }

       
        /// <summary>
        /// Gets the gradient stop by the index.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns>The gradient stop.</returns>
        public new GradientStop this[int index]
        {
            get
            {
                return (GradientStop)this.InnerList[index];
            }
            set
            {
                this.InnerList[index] = value;
            }
        }

        internal void Insert(int index, GradientStop stop)
        {
            this.InnerList.Insert(index, stop);
        }
        internal int GetInternalCount()
        {
            int count = 0;
            for (int i = 0; i < this.Count; i++)
            {
                GradientStop stop = this[i];
                if (stop.Position.IsDefault || stop.Color.IsThemed || stop.Color.IsDefault)
                {
                    continue;
                }
                count++;

            }
            return count;
        }
       
    }
}
