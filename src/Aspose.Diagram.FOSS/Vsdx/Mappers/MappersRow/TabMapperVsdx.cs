using System;
namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for Tab class (XML).
	/// </summary>
    internal class TabMapperVsdx : VsdxMapperSection
	{

		#region Private fields
        private TabCollection m_tabs;
		private Tab m_Tab;
        private int m_posCount =0;
		#endregion

		#region Public Constructors 
        public TabMapperVsdx(TabCollection tabs, VsdxXmlHelper xmlHelper)
            : base(tabs.Node, xmlHelper)
		{
            m_tabs = tabs;
		}
		#endregion

		#region Protected methods

		

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Row))
            {
                try
                {
                    if(element.Value.StartsWith(DGConst.TabsConst.Position))
                    {
                        LoadPositions();
                    }
                    else if (element.Value.StartsWith(DGConst.TabsConst.Alignment))
                    {
                        LoadAlignments();
                    }
                    else if (element.Value.StartsWith(DGConst.TabsConst.Leader))
                    {
                        LoadLeader();
                    }
                }
                catch (Exception exc)//unknown exception
                {
                    Except.DiagramException(Resource.GetString("elemerr2", element.Value, Node.Path) + ShareConst.Prob + exc.Message);
                }
            }
        }

        protected override void ReadAttributes()
        {
           
        }

        

		#endregion

		#region Private methods

        #region Load
        private void LoadPositions()
		{
            m_Tab = new Tab(m_tabs.Node);
            m_tabs.Add(m_Tab);//IX?
            m_Tab.IX = m_posCount;
            DoubleValue m_Position = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            LoadValue(m_Position);
            m_Tab.Position = m_Position;
            m_posCount++;
		}

		private void LoadAlignments()
		{
            Alignment m_Alignment = new Alignment(AlignmentValue.Undefined);
            LoadValue(m_Alignment.Ufe);
            m_Alignment.Value = (AlignmentValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
            m_Tab.Alignment = m_Alignment;
		}

        private void LoadLeader()
        {
            LoadValue(m_Tab.Leader);
        }
        #endregion

        
        #endregion

    }
}
