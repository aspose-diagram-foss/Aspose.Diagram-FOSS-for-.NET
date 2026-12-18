namespace Aspose.Diagram.Saving
{
    /// <summary>
    /// This is an abstract base class for classes that allow the user to specify additional options when saving a diagram
    /// into a particular format.
    /// </summary>
    /// <remarks>
    /// An instance of the SaveOptions class or any derived class is passed to the stream Save or string Save overloads
    /// for the user to define custom options when saving a document.
    /// </remarks>
    public abstract class SaveOptions
    {
        #region Private fields

        private SaveFileFormat saveFormat;


        #endregion

        #region Protected constructor

        /// <summary>
        /// Hides the class constructor.
        /// </summary>
        protected SaveOptions() { }

        #endregion

        #region Public properties

        /// <summary>
        /// Specifies the format in which the document will be saved if this save options object is used.
        /// </summary>
        public virtual SaveFileFormat SaveFormat
        {
            get { return this.saveFormat; }
            set { this.saveFormat = value; }
        }


        #endregion

        #region Public static methods
        /// <summary>
        /// Creates a save options object of a class suitable for the specified save format.
        /// </summary>
        /// <param name="saveFormat">The <see cref="Aspose.Diagram.SaveFileFormat">save format</see> for which to create a save options object.</param>
        /// <returns>An object of a class that derives from <see cref="Aspose.Diagram.Saving.SaveOptions"/>.</returns>
        public static SaveOptions CreateSaveOptions(SaveFileFormat saveFormat)
        {
            switch (saveFormat)
            {
                case SaveFileFormat.Vsdx:
                case SaveFileFormat.Vstx:
                case SaveFileFormat.Vssx:
                case SaveFileFormat.Vsdm:
                case SaveFileFormat.Vstm:
                case SaveFileFormat.Vssm:
                    return new DiagramSaveOptions(saveFormat);
                default:
                    Except.DiagramException(Resource.GetString("saveformaterr2", saveFormat.ToString()));
                    return null;
            }
        }

#endregion

    }
}
