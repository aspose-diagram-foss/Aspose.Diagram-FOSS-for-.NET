namespace Aspose.Diagram.OpenXML
{
    class ExpLayout
    {
        private Layout m_layout;
        private XmlTextWriter m_writer;
        internal ExpLayout(Layout layout, XmlTextWriter writer)
        {
            m_layout = layout;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteShapePermeableX();
            WriteShapePermeableY();
            WriteShapePermeablePlace();
            WriteShapeFixedCode();
            WriteShapePlowCode();
            WriteShapeRouteStyle();
            WriteConFixedCode();
            WriteConLineJumpCode();
            WriteConLineJumpStyle();
            WriteConLineJumpDirX();
            WriteConLineJumpDirY();
            WriteShapePlaceFlip();
            WriteConLineRouteExt();
            WriteShapeSplit();
            WriteShapeSplittable();
            WriteRelationships();

        }


        #region WriteLayout
        internal void WriteShapePermeableX()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePermeableX, m_layout.ShapePermeableX);
        }
        internal void WriteShapePermeableY()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePermeableY, m_layout.ShapePermeableY);
        }
        internal void WriteShapePermeablePlace()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePermeablePlace, m_layout.ShapePermeablePlace);
        }
        internal void WriteShapeFixedCode()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapeFixedCode, m_layout.ShapeFixedCode.Ufe,(int)m_layout.ShapeFixedCode.Value);
        }
        internal void WriteShapePlowCode()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePlowCode, m_layout.ShapePlowCode.Ufe, (int)m_layout.ShapePlowCode.Value);
        }
        internal void WriteShapeRouteStyle()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapeRouteStyle, m_layout.ShapeRouteStyle.Ufe, (int)m_layout.ShapeRouteStyle.Value);
        }
        internal void WriteConFixedCode()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConFixedCode, m_layout.ConFixedCode.Ufe, (int)m_layout.ConFixedCode.Value);
        }
        internal void WriteConLineJumpCode()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineJumpCode, m_layout.ConLineJumpCode.Ufe, (int)m_layout.ConLineJumpCode.Value);
        }
        internal void WriteConLineJumpStyle()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineJumpStyle, m_layout.ConLineJumpStyle.Ufe, (int)m_layout.ConLineJumpStyle.Value);
        }
        internal void WriteConLineJumpDirX()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineJumpDirX, m_layout.ConLineJumpDirX.Ufe, (int)m_layout.ConLineJumpDirX.Value);
        }
        internal void WriteConLineJumpDirY()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineJumpDirY, m_layout.ConLineJumpDirY.Ufe, (int)m_layout.ConLineJumpDirY.Value);
        }
        internal void WriteShapePlaceFlip()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePlaceFlip, m_layout.ShapePlaceFlip.Ufe, (int)m_layout.ShapePlaceFlip.Value);
        }
        internal void WriteConLineRouteExt()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineRouteExt, m_layout.ConLineRouteExt.Ufe, (int)m_layout.ConLineRouteExt.Value);
        }
        internal void WriteShapeSplit()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapeSplit, m_layout.ShapeSplit);
        }
        internal void WriteShapeSplittable()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapeSplittable, m_layout.ShapeSplittable);
        }
        internal void WriteRelationships()
        {
            m_writer.SaveValue(DGConst.LayoutConst.Relationships, m_layout.Relationships);
        }
        #endregion
    }
}
