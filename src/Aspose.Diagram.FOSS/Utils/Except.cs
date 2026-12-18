namespace Aspose.Diagram
{
	/// <summary>
	/// Class to encapsulate work with exceptions.
	/// </summary>
	internal class Except
	{

		#region Public Constructors 
		public Except()
		{
		}
		#endregion

		#region Public properties
		#endregion

		#region Public methods
		public static void DiagramException(string exc)
		{
            throw new DiagramException(exc);
		}

		#endregion

	}

}
