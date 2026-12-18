using System;

namespace Aspose.Diagram
{
	/// <summary>
	/// Collection of Shapes.
	/// </summary>
    public class ShapeCollection : Collection<Shape>
	{

		#region Public Constructors
        internal const int CHANGE_FLAG_STYLE = 0x01;
        internal const int CHANGE_FLAG_SHAPE = 0x02;
        private int m_ChangedFlags = 0x00;

	    private Node m_Node;

        internal bool IsChanged()
        {
            return m_ChangedFlags != 0;
        }
        internal void ClearChanged()
        {
            m_ChangedFlags = 0;
        }

        internal ShapeCollection(Node parent)
        {
            m_Node = new ShapeCollectionNode(this, parent);
        }

		#endregion

		#region Public properties

        internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return ShapeConst.Shapes; }
        }

        #endregion

        #region Public methods
        /// <summary>
        /// Add the shape in the collection.
        /// </summary>
        /// <param name="item"></param>
        /// <returns>ID</returns>
        public new int Add(Shape item)
		{
            item.Node.Parent = Node;

            SetParentObjects(item);
            Shape shape = GetShape(item.ID);

            if (item.ID <= 0)
            {
                item.ID = this.GetMaxId()+1;                
            }
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or
        /// resetting unmanaged resources.
        /// </summary>
        internal void Dispose()
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                Shape shape = (Shape)this[i];
                this.RemoveAt(i);
            }
            GC.SuppressFinalize(this);
        }

		/// <summary>
		/// Remove the shape from the collection.
		/// </summary>
		/// <param name="item">Shape</param>
		public void Remove(Shape item)
		{
            InnerList.Remove(item);
		}

        /// <summary>
        /// Remove the shapes including DEPENDSON shapes from the collection.
        /// </summary>
        /// <param name="item">Shape</param>
        public void RemoveDependsOn(Shape item)
        {
            long[] ids = item.DependsOnShapes();
            foreach(long id in ids)
            {
                Shape shape = this.GetShape(id);
                InnerList.Remove(shape);
            }
            InnerList.Remove(item);
        }

        /// <summary>
        /// Gets the element at the specified name.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Shape GetShape(string name)
        {
            Shape ret = null;
            foreach (Shape shape in InnerList)
            {
                if (shape.Name == name || shape.NameU == name)
                {
                    ret = shape;
                    break;
                }
            }
            return ret;
        }

        /// <summary>
        /// Gets the element including it's child shape at the specified name.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Shape GetShapeIncludingChild(string name)
        {
            Shape ret = null;
            foreach (Shape shape in InnerList)
            {
                if (shape.Name == name || shape.NameU == name)
                {
                    return shape;
                }
                else
                {
                    if (shape.Shapes.Count > 0)
                    {
                        ret = shape.Shapes.GetShapeIncludingChild(name);
                        if (ret != null)
                        {
                            return ret;
                        }
                    }
                }
            }
            return ret;
        }


        /// <summary>
        /// Gets the element including it's child shape at the specified id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Shape GetShapeIncludingChild(int id)
        {
            Shape ret = null;
            foreach (Shape shape in InnerList)
            {
                if (shape.ID == id)
                {
                    return shape;
                }
                else
                {
                    if (shape.Shapes != null && shape.Shapes.Count > 0)
                    {
                        ret = shape.Shapes.GetShapeIncludingChild(id);
                        if (ret != null)
                        {
                            return ret;
                        }
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Shape GetShape(long ID)
        {
            Shape ret = null;
            foreach (Shape shape in InnerList)
            {
                if (shape.ID == ID)
                {
                    ret = shape;
                    break;
                }
            }
            return ret;
        }

        
        /// <summary>
        /// Gets the element at the specified ID taking into account all child.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        internal Shape FindShape(long ID)
        {
            Shape ret = null;
            foreach (Shape shape in InnerList)
            {
                if (shape.ID == ID)
                {
                    ret = shape;
                    break;
                }

                if (shape.Shapes != null)
                {
                    ret = shape.Shapes.FindShape(ID);
                    if (ret != null)
                        break;
                }
            }
            return ret;
        }

        /// <summary>
        /// Gets the max ID.
        /// </summary>
        /// <returns></returns>
        internal long GetMaxId()
        {
            if (this.InnerList.Count == 0)
                return 0;
            long max = ((Shape)this.InnerList[0]).ID;
            foreach (Shape shape in this.InnerList)
            {
                long shapeMax = FindMaxIDForShape(shape);
                if (shapeMax > max)
                {
                    max = shapeMax;
                }
            }
            return max;
        }

        private long FindMaxIDForShape(Shape shape)
        {
            long max = shape.ID; 

            if (shape.Shapes != null && shape.Shapes.Count > 0)
            {
                foreach (Shape child in shape.Shapes)
                {
                    long childMax = FindMaxIDForShape(child);
                    if (childMax > max && child.Del != BOOL.True)
                    {
                        max = childMax;
                    }
                }
            }

            return max;
        }

        /// <summary>
        /// Gets the element at the specified MasterShape ID.
        /// </summary>
        /// <param name="masterShapeID">ID of MasterShape</param>
        /// <returns></returns>
        internal Shape GetMasterShapeByID(long masterShapeID)
        {
            Shape ret = null;
            foreach (Shape shape in InnerList)
            {
                if (shape.Type == TypeValue.Group)
                {
                    ret = shape.Shapes.GetMasterShapeByID(masterShapeID);
                }
                else
                {
                    if (shape.MasterShape != null && shape.MasterShape.ID == masterShapeID)
                    {
                        ret = shape;
                        break;
                    }
                }
            }
            return ret;
        }

        internal bool hasText()
        {
            bool result = false;
            foreach (Shape shape in InnerList)
            {
                if (shape.HasText)
                {
                    result = true;
                    break;
                }
                else
                {
                    if (shape.Shapes.Count > 0)
                    {
                        return shape.Shapes.hasText();
                    }
                }
            }
            return result;

        }
        

        #endregion

        #region Private Methods
        private void SetParentObjects(Shape item)
        {
            int count = 0;
            Node node = item.Node.Parent;    
            while (node != null)
            {
                if (count > 20)
                    break;
                if (node is Shape.ShapeNode && item.ParentShape == null)
                    item.ParentShape = (node as Shape.ShapeNode).Obj;
                if (node is Diagram.DiagramNode)
                    item.Diagram = (node as Diagram.DiagramNode).Obj;
                if (node is Page.PageNode)
                    item.Page = (node as Page.PageNode).Obj;
                node = node.Parent;
                count++;
            }
        }
        #endregion

        #region Internal Class

        internal class ShapeCollectionNode : Node
        {
            #region Private fields
            private ShapeCollection m_obj;
            #endregion

            #region Public Constructors
            internal ShapeCollectionNode(ShapeCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ShapeCollectionNode(ShapeCollection obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }

            internal ShapeCollection Obj
            {
                get { return m_obj; }
            }

            #endregion
        }

        #endregion
    }
}
