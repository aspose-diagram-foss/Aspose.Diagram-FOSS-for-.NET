namespace Aspose.Diagram.OpenXML
{
    class ExpFill
    {
        private Fill m_fill;
        private XmlTextWriter m_writer;
        internal ExpFill(Fill fill, XmlTextWriter writer)
        {
            m_fill = fill;
            m_writer = writer;
        }
        internal void Write()
        {

            WriteFillForegnd();
            WriteFillBkgnd();
            WriteFillPattern();
            WriteShdwForegnd();
            WriteShdwBkgnd();
            WriteShdwPattern();
            WriteFillForegndTrans();
            WriteFillBkgndTrans();
            WriteShdwForegndTrans();
            WriteShdwBkgndTrans();
            WriteShapeShdwType();
            WriteShapeShdwOffsetX();
            WriteShapeShdwOffsetY();
            WriteShapeShdwObliqueAngle();
            WriteShapeShdwScaleFactor();
            WriteShapeShdwShow();
            WriteShapeShdwBlur();
        }


        #region WriteFill
        internal void WriteFillForegnd()
        {
            m_writer.SaveValue(DGConst.FillConst.FillForegnd, m_fill.FillForegnd);
        }

        internal void WriteFillBkgnd()
        {
            m_writer.SaveValue(DGConst.FillConst.FillBkgnd, m_fill.FillBkgnd);
        }


        internal void WriteFillPattern()
        {
            m_writer.SaveValue(DGConst.FillConst.FillPattern, m_fill.FillPattern);
        }

        internal void WriteShdwForegnd()
        {
            m_writer.SaveValue(DGConst.FillConst.ShdwForegnd, m_fill.ShdwForegnd);
        }

        internal void WriteShdwBkgnd()
        {
            m_writer.SaveValue(DGConst.FillConst.ShdwBkgnd, m_fill.ShdwBkgnd);
        }

        internal void WriteShdwPattern()
        {
            m_writer.SaveValue(DGConst.FillConst.ShdwPattern, m_fill.ShdwPattern);
        }

        internal void WriteFillForegndTrans()
        {
            m_writer.SaveValue(DGConst.FillConst.FillForegndTrans, m_fill.FillForegndTrans);
        }

        internal void WriteFillBkgndTrans()
        {
            m_writer.SaveValue(DGConst.FillConst.FillBkgndTrans, m_fill.FillBkgndTrans);
        }

        internal void WriteShdwForegndTrans()
        {
            m_writer.SaveValue(DGConst.FillConst.ShdwForegndTrans, m_fill.ShdwForegndTrans);
        }

        internal void WriteShdwBkgndTrans()
        {
            m_writer.SaveValue(DGConst.FillConst.ShdwBkgndTrans, m_fill.ShdwBkgndTrans);
        }


        internal void WriteShapeShdwType()
        {
            m_writer.SaveValue(DGConst.FillConst.ShapeShdwType, m_fill.ShapeShdwType.Ufe, (int)m_fill.ShapeShdwType.Value);
        }

        internal void WriteShapeShdwOffsetX()
        {
            m_writer.SaveValue(DGConst.FillConst.ShapeShdwOffsetX, m_fill.ShapeShdwOffsetX);

        }

        internal void WriteShapeShdwOffsetY()
        {
            m_writer.SaveValue(DGConst.FillConst.ShapeShdwOffsetY, m_fill.ShapeShdwOffsetY);

        }

        internal void WriteShapeShdwObliqueAngle()
        {
            m_writer.SaveValue(DGConst.FillConst.ShapeShdwObliqueAngle, m_fill.ShapeShdwObliqueAngle);

        }

        internal void WriteShapeShdwScaleFactor()
        {
            m_writer.SaveValue(DGConst.FillConst.ShapeShdwScaleFactor, m_fill.ShapeShdwScaleFactor);

        }

        internal void WriteShapeShdwShow()
        {
            m_writer.SaveValue(DGConst.FillConst.ShapeShdwShow, m_fill.ShapeShdwShow.Ufe,(int)m_fill.ShapeShdwShow.Value);

        }

        internal void WriteShapeShdwBlur()
        {
            m_writer.SaveValue(DGConst.FillConst.ShapeShdwBlur, m_fill.ShapeShdwBlur);

        }
        #endregion
    }
}
