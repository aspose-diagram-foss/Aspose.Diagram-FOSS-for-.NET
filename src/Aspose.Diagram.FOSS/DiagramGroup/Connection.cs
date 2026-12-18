using System;
namespace Aspose.Diagram
{
 
	/// <summary>
	/// Contains elements for one connection point defined for the shape.
	/// </summary>
	public class Connection
    {
        #region Private fields
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_ID = ShareConst.IntDefault;
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_DirX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_DirY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private TypeConnection m_Type = new TypeConnection(TypeConnectionValue.Undefined);
		private BoolValue m_AutoGen = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private Str2Value m_Prompt = new Str2Value(ShareConst.Empty);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Connection() : this(null)
        {
        }

        internal Connection(Node parent)
        {
            m_Node = new ConnectionNode(this, parent);
        }
        #endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ConnectionConst.Connection; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_ID == ShareConst.IntDefault &&
                       m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_X.IsDefault &&
                       m_Y.IsDefault &&
                       m_DirX.IsDefault &&
                       m_DirY.IsDefault &&
                       m_Type.IsDefault &&
                       m_AutoGen.IsDefault &&
                       m_Prompt.IsDefault;
            }
        }

        /// <summary>
        /// The name of the element.
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }
        /// <summary>
        ///  The universal name of the element.
        /// </summary>
        public string NameU
        {
            get { return m_NameU; }
            set { m_NameU = value; }
        }
        /// <summary>
        ///  The unique ID of the element within its parent element.
        /// </summary>
        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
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
	    ///Specifies an x-coordinate on a shape in local coordinates.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            //internal set { m_X = value; }
	    }
        internal void SetInternalX(DoubleValue x)
        {
            m_X = x;
        }
        /// <summary>
        ///Specifies a y-coordinate on a shape in local coordinates. Local coordinates are those whose frame of reference is the shape, instead of the page.
        /// </summary>
        public DoubleValue Y
	    {
	        get { return m_Y; }
            //internal set { m_Y = value; }
        }
        internal void SetInternalY(DoubleValue y)
        {
            m_Y= y;
        }
        /// <summary>
        ///Specifies the x-component for the required alignment vector of a matching connection point. The DirX element is also used to orient the attached leg of a dynamic connector.
        /// </summary>
        public DoubleValue DirX
	    {
	        get { return m_DirX; }
            //internal set { m_DirX = value; }
        }
        internal void SetInternalDirX(DoubleValue dirX)
        {
            m_DirX = dirX;
        }
        /// <summary>
        ///Specifies the y-component for the required alignment vector of a matching connection point. The DirY element is also used to orient the attached leg of a dynamic connector.
        /// </summary>
        public DoubleValue DirY
	    {
	        get { return m_DirY; }
            //internal set { m_DirY = value; }
        }
        internal void SetInternalDirY(DoubleValue dirY)
        {
            m_DirY = dirY;
        }
        /// <summary>
        ///Specifies various types, based on the element in which it is contained.
        /// </summary>
        public TypeConnection Type
	    {
	        get { return m_Type; }
            //internal set { m_Type = value; }
        }
        internal void SetInternalType(TypeConnection type)
        {
            m_Type = type;
        }
        /// <summary>
        ///Specifies if the connection point is generated automatically. A value of 1 indicates that the connection point is generated automatically.
        /// </summary>
        public BoolValue AutoGen
	    {
	        get { return m_AutoGen; }
            //internal set { m_AutoGen = value; }
        }
        internal void SetInternalAutoGen(BoolValue autoGen)
        {
            m_AutoGen = autoGen;
        }
        /// <summary>
        ///Contains varying prompt information, based on the element in which it is contained.
        /// </summary>
        public Str2Value Prompt
	    {
	        get { return m_Prompt; }
            //internal set { m_Prompt = value; }
        }
        internal void SetInternalPrompt(Str2Value prompt)
        {
            m_Prompt = prompt;
        }
        #endregion
        

        #region Internal Class

        internal class ConnectionNode : Node
        {
            #region Private fields
            private Connection m_obj;
            #endregion

            #region Public Constructors
            internal ConnectionNode(Connection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ConnectionNode(Connection obj)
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

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            Connection copy = new Connection();
            copy.m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_X = (DoubleValue)this.m_X.Clone();
            copy.m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_Y = (DoubleValue)this.m_Y.Clone();
            copy.m_DirX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_DirX = (DoubleValue)this.m_DirX.Clone();
            copy.m_DirY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_DirY = (DoubleValue)this.m_DirY.Clone();
            copy.m_Type = new TypeConnection(TypeConnectionValue.Undefined);
            copy.m_Type = (TypeConnection)this.m_Type.Clone();
            copy.m_AutoGen = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_AutoGen = (BoolValue)this.m_AutoGen.Clone();
            copy.m_Prompt = new Str2Value(ShareConst.Empty);
            copy.m_Prompt =(Str2Value) this.m_Prompt.Clone();
    	    copy.m_Del = this.m_Del;
    	    copy.m_IX = this.m_IX;
            copy.Name = this.Name;
            copy.ID = this.ID;
            copy.m_NameU = this.NameU;

            return copy;

        }
        
        #endregion
    }
}
