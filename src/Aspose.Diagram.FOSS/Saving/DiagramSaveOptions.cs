namespace Aspose.Diagram.Saving
{
    /// <summary>
    /// Can be used to specify additional options when saving a diagram into Visio (Vsdx) format.
    /// </summary>
    /// <remarks>
    /// At the moment provides only the SaveFormat property, but in the future will have other options added.
    /// </remarks>
    public class DiagramSaveOptions : SaveOptions
    {
        #region Public constructors

        /// <summary>
        /// Initializes a new instance of this class that can be used to save a diagram in the Vsdx format.
        /// </summary>
        public DiagramSaveOptions(): base()
        {
            this.SaveFormat = SaveFileFormat.Vsdx;
        }

        /// <summary>
        /// Initializes a new instance of this class that can be used to save a diagram in the Vsdx format.
        /// </summary>
        /// <param name="saveFormat"></param>
        public DiagramSaveOptions(SaveFileFormat saveFormat)
        {
            this.SaveFormat = saveFormat;
        }

        #endregion

        #region Public properties

        /// <summary>
        /// Specifies the format in which the rendered diagram will be saved if this save options object is used.
        /// Can be <see cref="Aspose.Diagram.SaveFileFormat">Vsdx</see> 
        /// </summary>
        public override SaveFileFormat SaveFormat
        {
            get
            {
                return base.SaveFormat;
            }
            set
            {
                switch (value)
                {
                    case SaveFileFormat.Vsdx:
                    case SaveFileFormat.Vstx:
                    case SaveFileFormat.Vssx:
                    case SaveFileFormat.Vsdm:
                    case SaveFileFormat.Vstm:
                    case SaveFileFormat.Vssm:
                        base.SaveFormat = value;
                        break;
                    default:
                        Except.DiagramException(Resource.GetString("saveformaterr"));
                        break;
                }
            }
        }
     
#endregion
    }
}
