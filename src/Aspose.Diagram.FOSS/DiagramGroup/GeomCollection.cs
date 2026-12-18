namespace Aspose.Diagram
{
	/// <summary>
	/// Geom collection. 
	/// </summary>
    public class GeomCollection : Collection<Geom>
	{
		#region Private fields
        private Node m_parent;
		#endregion

		#region Public Constructors 
        internal GeomCollection(Node parent)
        {
            m_parent = parent;
        }
		#endregion

		#region Public methods
		/// <summary>
		/// Add the Geom object in the collection.
		/// </summary>
        /// <geomm name="geom"></geomm>
		/// <returns></returns>
        public new int Add(Geom item)
		{
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Geom object from the collection.
		/// </summary>
        /// <geomm name="geom"></geomm>
        public void Remove(Geom item)
		{
            InnerList.Remove(item);
		}


        /// <summary>
        /// Gets the element at the zero-based index of the element.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Geom GetGeom(int IX)
        {
            Geom ret = null;
            if (IsExist(IX))
                ret = this[IX];
            return ret;
        }

        internal Geom GetGeomByIX(int IX)
        {
            foreach (Geom item in InnerList)
            {
                if (item.IX == IX)
                    return item;
            }
            return null;
        }
        /// <summary>
        /// get the valid Geom object's count in the collection.
        /// </summary>
        /// <geomm name="geom"></geomm>
        /// <returns></returns>
        internal int GetValidCounts()
        {
            int count = 0;
            for (int i = 0; i < this.InnerList.Count; i++)
            {
                Geom geom = this[i];
                if (!geom.NoShow.Ufe.IsDefault)
                {
                    if (geom.NoShow.Ufe.F == "NOT(REF())" && geom.NoShow.Ufe.Err == "#REF!")
                    {
                        geom.NoShow.Value = BOOL.True;
                    }
                }
                if ((geom.Del == BOOL.True)
                    || (geom.NoShow.Value == BOOL.True))
                    count++;
            }
            return InnerList.Count-count;
        }
		#endregion

	}
}
