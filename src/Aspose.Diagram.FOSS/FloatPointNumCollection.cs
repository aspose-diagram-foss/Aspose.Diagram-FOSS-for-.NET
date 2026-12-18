namespace Aspose.Diagram
{
    /// <summary>
    /// Contains a collection of doubling point numbers
    /// </summary>
    public class FloatPointNumCollection : Collection<double>
    {

        #region Private fields
        #endregion

        #region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
        public FloatPointNumCollection()
		{ 
		}
        #endregion

        #region Public properties

        #endregion

        #region Public methods
        /// <summary>
        /// Add the doubling point number in the collection.
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public new int Add(double number)
        {
            this.InnerList.Add(number);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the doubling point number from the collection.
        /// </summary>
        /// <param name="number"></param>
        public void Remove(double number)
		{
            this.InnerList.Remove(number);
        }

        
#endregion
	}
}
