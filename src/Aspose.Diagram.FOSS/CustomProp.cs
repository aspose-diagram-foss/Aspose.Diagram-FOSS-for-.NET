namespace Aspose.Diagram
{

	/// <summary>
	/// CustomProp structure.
	/// </summary>
	public class CustomProp
    {
        #region Private field
        private string m_Name;
	    private PropType m_PropType;
	    private CustomValue m_CustomValue = new CustomValue();
        #endregion

        #region Public properties
        /// <summary>
        /// The name of the custom property.
        /// </summary>
	    public string Name
	    {
	        get { return m_Name; }
	        set { m_Name = value; }
	    }
        /// <summary>
        /// The data type of the custom property.
        /// </summary>
	    public PropType PropType
	    {
	        get { return m_PropType; }
	        set { m_PropType = value; }
	    }
        /// <summary>
        /// Value of property.
        /// </summary>
	    public CustomValue CustomValue
	    {
	        get { return m_CustomValue; }
	        set { m_CustomValue = value; }
        }
        #endregion
    }
}
