using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// It is base class for all XML mappers.
	/// </summary>
    internal abstract class XMLMapper : Mapper
	{
		#region Private fields
        private XMLHelperR m_XmlHelperR;
        private XMLHelperW m_XmlHelperW;
        private Node m_node;
        
		#endregion

		#region Public Constructors 
        public XMLMapper(Node node, XMLHelper xmlHelper)
		{
            m_node = node;
            Init(xmlHelper);         
		}

		#endregion

		#region Public properties
        public XMLHelperR XmlHelperR
        {
          get { return m_XmlHelperR; }
        }

        public XMLHelperW XmlHelperW
        {
            get { return m_XmlHelperW; }
        }

		#endregion

		#region Public methods
        public override void Load()
        {
            try
            {
                ReadAttributes();
            }
            catch (Exception exc)//unknown exception
            {
                Except.DiagramException(Resource.GetString("elemerr2", Node.NodeName, Node.Path) + ShareConst.Prob + exc.Message);
            }

            ReadChildElements();
        }

        public override void Save()
        {
            if(!Node.IsDefault)
            {
                XmlHelperW.WriteElementStart(Node.NodeName);
                SaveAttributes();
                SaveChildElements();
                XmlHelperW.WriteElementEnd();
            }
        }

		#endregion

		#region Protected properties

	    public Node Node
	    {
	        get { return m_node; }
	    }

	    #endregion

		#region Protected methods

        protected virtual void ReadAttributes()
        { 
        }
       
        protected virtual void ReadChildElements()
        {
            
        }

        protected virtual void SaveAttributes()
        {
            
        }

        protected virtual void SaveChildElements()
        {
            
        }

		#endregion

        #region Private Methods
        private void Init(XMLHelper xmlHelper)
        {
            if (xmlHelper is XMLHelperR)
                m_XmlHelperR = (XMLHelperR)xmlHelper;                
            if (xmlHelper is XMLHelperW)
                m_XmlHelperW = (XMLHelperW)xmlHelper;

        }
        #endregion


    }
}
