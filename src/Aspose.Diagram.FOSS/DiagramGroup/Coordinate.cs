using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{

	/// <summary>
    /// Abstract class for the x- and y-coordinates.
	/// </summary>
	public abstract class Coordinate : ICloneable
	{

		#region Public properties

	    /// <summary>
	    ///  The zero-based index of the element within its parent element.
	    /// </summary>
	    public abstract int IX { get; set; }
	    /// <summary>
	    /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
	    /// </summary>
	    public abstract BOOL Del { get; set; }

	    #endregion

        #region Internal properties

        internal abstract Node Node { get; }

        #endregion

        #region Internal methods


        #endregion
        

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion
    }
}
