namespace Aspose.Diagram
{
	/// <summary>
	/// It is the base class for all mappers.
	/// </summary>
    internal abstract class Mapper
	{

		#region Public Constructors 

        public Mapper()
		{
		}
		#endregion


		#region Public methods

		/// <summary>
		/// Load data from XML or binary file.
		/// </summary>
		/// <returns></returns>
		public abstract void Load();

		//it is not implemented 
		public virtual void Save()
		{
		    //it should be abstract
		}

		#endregion

	}
}
