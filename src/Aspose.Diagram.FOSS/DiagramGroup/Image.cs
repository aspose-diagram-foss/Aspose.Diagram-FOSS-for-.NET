namespace Aspose.Diagram
{
	/// <summary>
    /// Contains the gamma, brightness, contrast, blur, sharpen, denoise, and transparency values for a bitmap.
	/// </summary>
    public class Image
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_Gamma = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Contrast = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Brightness = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Sharpen = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Blur = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Denoise = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Transparency = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal Image(Node parent)
        {
            m_Node = new ImageNode(this, parent);
		}
		#endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ImageConst.Image; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_Gamma.IsDefault &&
                       m_Contrast.IsDefault &&
                       m_Brightness.IsDefault &&
                       m_Sharpen.IsDefault &&
                       m_Blur.IsDefault &&
                       m_Denoise.IsDefault &&
                       m_Transparency.IsDefault;
            }
        }

        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    /// Adjusts or corrects the intensity of an image for a particular output device, such as a monitor or scanner. The default value is 1 (no correction.
	    /// </summary>
	    public DoubleValue Gamma
	    {
	        get { return m_Gamma; }
	    }

	    /// <summary>
	    /// Specifies the contrast of a bitmap image. The Contrast element contains a value between 0 and 1.
	    /// </summary>
	    public DoubleValue Contrast
	    {
	        get { return m_Contrast; }
	    }

	    /// <summary>
	    /// Adjusts the brightness of a bitmap image. The Brightness element contains a value between 0 and 1; the default value is 0.5.
	    /// </summary>
	    public DoubleValue Brightness
	    {
	        get { return m_Brightness; }
	    }

	    /// <summary>
	    /// Specifies the amount to sharpen a bitmap image. Sharpening an image focuses it by increasing the contrast of adjacent pixels.
	    /// </summary>
	    public DoubleValue Sharpen
	    {
	        get { return m_Sharpen; }
	    }

	    /// <summary>
	    /// Blurs or softens a bitmap image. The Blur element contains a value between 0 and 1; the default value is 0.
	    /// </summary>
	    public DoubleValue Blur
	    {
	        get { return m_Blur; }
	    }

	    /// <summary>
	    /// Removes noise (pixels that have randomly distributed color levels) from a bitmap image.
	    /// </summary>
	    public DoubleValue Denoise
	    {
	        get { return m_Denoise; }
	    }

	    /// <summary>
	    /// Specifies the transparency level for a layer color, from 0 (opaque) to 1 (completely transparent).
	    /// </summary>
	    public DoubleValue Transparency
	    {
	        get { return m_Transparency; }
	    }

	    #endregion

        #region Internal Class

        internal class ImageNode : Node
        {
            #region Private fields
            private Image m_obj;
            #endregion

            #region Public Constructors
            internal ImageNode(Image obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ImageNode(Image obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }
            #endregion
        }
        #endregion

    }
}
