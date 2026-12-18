namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for LineMapperXML class (Vsdx).
	/// </summary>
    internal class LineMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Line m_Line;
		#endregion

		#region Public Constructors 
        public LineMapperVsdx(Line line, VsdxXmlHelper xmlHelper)
            : base(line.Node, xmlHelper)
		{
            m_Line = line;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.LineConst.LineWeight:
                    LoadLineWeight();
                    break;
                case DGConst.LineConst.LineColor:
                    LoadLineColor();
                    break;
                case DGConst.LineConst.LinePattern:
                    LoadLinePattern();
                    break;
                case DGConst.LineConst.Rounding:
                    LoadRounding();
                    break;
                case DGConst.LineConst.EndArrowSize:
                    LoadEndArrowSize();
                    break;
                case DGConst.LineConst.BeginArrow:
                    LoadBeginArrow();
                    break;
                case DGConst.LineConst.EndArrow:
                    LoadEndArrow();
                    break;
                case DGConst.LineConst.LineCap:
                    LoadLineCap();
                    break;
                case DGConst.LineConst.BeginArrowSize:
                    LoadBeginArrowSize();
                    break;
                case DGConst.LineConst.LineColorTrans:
                    LoadLineColorTrans();
                    break;
                case DGConst.LineConst.CompoundType:
                    LoadCompoundType();
                    break;
            }
        }
        

		#endregion

		#region Private methods

        #region Load
        public void LoadLineWeight()
        {
            LoadValue(m_Line.LineWeight);
        }
        public void LoadLineColor()
        {
            LoadValue(m_Line.LineColor);
        }
        public void LoadLinePattern()
        {
            LoadValue(m_Line.LinePattern.Ufe);
            m_Line.LinePattern.Value = (LinePatternValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
        }
        public void LoadRounding()
        {
            LoadValue(m_Line.Rounding);
        }
        public void LoadEndArrowSize()
        {
            LoadValue(m_Line.EndArrowSize.Ufe);

            if( XmlHelperR.ReadAttribute(VsdxConst.V, "") == "Themed")
            {
                m_Line.EndArrowSize.IsThemed = true;
            }

            m_Line.EndArrowSize.Value = (ArrowSizeValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
        }
        public void LoadBeginArrow()
        {
            LoadValue(m_Line.BeginArrow);
        }
        public void LoadEndArrow()
        {
            LoadValue(m_Line.EndArrow);
        }
        public void LoadLineCap()
        {
            LoadValue(m_Line.LineCap);
        }
        public void LoadBeginArrowSize()
        {
            LoadValue(m_Line.BeginArrowSize.Ufe);

            m_Line.BeginArrowSize.Value = (ArrowSizeValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
        }
        public void LoadLineColorTrans()
        {
            LoadValue(m_Line.LineColorTrans);
        }

        public void LoadCompoundType()
        {
            LoadValue(m_Line.CompoundType.Ufe);
            m_Line.CompoundType.Value = (CompoundTypeValue)XmlHelperR.ReadAttributeInt(
    VsdxConst.V, ShareConst.IntDefault);
        }
        #endregion

        

        #endregion




    }
}
