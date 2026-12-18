using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements that define a single layer and its properties for a page.
	/// </summary>
	public class Layer
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private Str2Value m_Name = new Str2Value(ShareConst.Empty);
		private ColorValue m_Color = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);
		private BoolValue m_Status = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Visible = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Print = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Active = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Lock = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Snap = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Glue = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private Str2Value m_NameUniv = new Str2Value(ShareConst.Empty);
		private DoubleValue m_ColorTrans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Layer() : this(null)
        {
        }
        internal Layer(Node parent)
        {
            m_Node = new LayerNode(this, parent);
        }
        #endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.LayerConst.Layer; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_Name.IsDefault &&
                       m_Color.IsDefault &&
                       m_Status.IsDefault &&
                       m_Visible.IsDefault &&
                       m_Print.IsDefault &&
                       m_Active.IsDefault &&
                       m_Lock.IsDefault &&
                       m_Snap.IsDefault &&
                       m_Glue.IsDefault &&
                       m_NameUniv.IsDefault &&
                       m_ColorTrans.IsDefault;
            }
        }

        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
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
	    ///Name element specifies the name of a layer.
	    /// </summary>
	    public Str2Value Name
	    {
	        get { return m_Name; }
	    }

	    /// <summary>
	    ///The index of the color in the color table used toThe index of the color in the color table used to display the layer or An RGB value specifying a custom color not in the color table (for example, #ff9900 ). display the layer
	    /// </summary>
	    public ColorValue Color
	    {
	        get { return m_Color; }
	    }


	    /// <summary>
	    ///Specifies whether the layer is a valid layer for a document.
	    /// </summary>
	    public BoolValue Status
	    {
	        get { return m_Status; }
	    }

	    /// <summary>
	    ///Specifies whether shapes belonging to the layer are visible on the drawing page.
	    /// </summary>
	    public BoolValue Visible
	    {
	        get { return m_Visible; }
	    }

	    /// <summary>
	    ///Specifies whether shapes belonging to the layer are printed when the drawing is printed.
	    /// </summary>
	    public BoolValue Print
	    {
	        get { return m_Print; }
	    }

	    /// <summary>
	    ///Specifies whether a layer is active. Shapes that are not preassigned to layers are assigned to the active layer(s) when dropped on the drawing page.
	    /// </summary>
	    public BoolValue Active
	    {
	        get { return m_Active; }
	    }

	    /// <summary>
	    ///Specifies whether shapes belonging to the layer are locked against being selected or edited.
	    /// </summary>
	    public BoolValue Lock
	    {
	        get { return m_Lock; }
	    }

	    /// <summary>
	    ///Specifies whether other shapes can snap to shapes assigned to the layer. Shapes assigned to the layer can snap to other shapes, but other shapes cannot snap to them.
	    /// </summary>
	    public BoolValue Snap
	    {
	        get { return m_Snap; }
	    }

	    /// <summary>
	    ///Specifies whether shapes belonging to the layer can be glued to.
	    /// </summary>
	    public BoolValue Glue
	    {
	        get { return m_Glue; }
	    }

	    /// <summary>
	    ///Specifies the universal name of a layer.
	    /// </summary>
	    public Str2Value NameUniv
	    {
	        get { return m_NameUniv; }
	    }

	    /// <summary>
	    ///Determines the degree of transparency for a layer or shape's text color, from 0 (completely opaque) to 1 (completely transparent).
	    /// </summary>
	    public DoubleValue ColorTrans
	    {
	        get { return m_ColorTrans; }
	    }

        		/// <summary>
		/// Copies data from a source layer.
		/// </summary>
		/// <param name="layer">Source <see cref="Layer"/> object.</param>
        internal void Copy(Layer layer)
        {
            this.Active.Value = layer.Active.Value;
            this.Color.Value = layer.Color.Value;
            this.ColorTrans.Value = layer.ColorTrans.Value;
            this.Del = layer.Del;
            this.Glue.Value = layer.Glue.Value;
            this.IX = layer.IX;
            this.Lock.Value = layer.Lock.Value;
            this.Name.Value = layer.Name.Value;
                this.Print.Value = layer.Print.Value;
            this.Snap.Value = layer.Snap.Value;
            this.Status.Value = layer.Status.Value;
            this.Visible.Value = layer.Visible.Value;
        }
	    #endregion
        #region Internal Class

        internal class LayerNode : Node
        {
            #region Private fields
            private Layer m_obj;
            #endregion

            #region Public Constructors
            internal LayerNode(Layer obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LayerNode(Layer obj)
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

            #region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.IX);
            }
            #endregion
        }
        #endregion
	}
}
