namespace Aspose.Diagram
{
	/// <summary>
	/// It is base help class to read double, bool and etc. values.
	/// </summary>
    internal abstract class XMLMapperHelper : XMLMapper
	{

		#region Public Constructors 
        public XMLMapperHelper(Node node, XMLHelper xmlHelper) : base(node, xmlHelper)
        {
        }
		#endregion

		#region Protected methods


        #endregion

        #region Private Methods
       
        #endregion

        internal static string CvtToString(double d)
        {
            return d.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        internal static string CvtToString(int i)
        {
            return i.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        
        internal static string CvtToString(long f)
        {
            return f.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
        
    }
}
