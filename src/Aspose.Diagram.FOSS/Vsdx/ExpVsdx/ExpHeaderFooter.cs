using Aspose.Diagram.Internal.Rendering;
namespace Aspose.Diagram.OpenXML
{
    class ExpHeaderFooter
    {
        private HeaderFooter m_HeaderFooter;
        private XmlTextWriter m_writer;
        internal ExpHeaderFooter(HeaderFooter hf, XmlTextWriter writer)
        {
            m_HeaderFooter = hf;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(DiagramConst.HeaderFooter);
            m_writer.WriteAttributeString(HeaderFooterConst.HeaderFooterColor, MiscUtils.ColorToString(m_HeaderFooter.HeaderFooterColor));
            WriteHeaderFooterFont();
            WriteHeaderMargin();
            WriteFooterMargin();
            WriteHeaderLeft();
            WriteHeaderCenter();
            WriteHeaderRight();
            WriteFooterLeft();
            WriteFooterCenter();
            WriteFooterRight();
            m_writer.WriteEndElement();
        }
        public void WriteHeaderFooterFont()
        {
            m_writer.WriteStartElement(HeaderFooterConst.HeaderFooterFont);

            HeaderFooterFont hff = m_HeaderFooter.HeaderFooterFont;
            m_writer.WriteAttribute(HeaderFooterConst.Height, hff.Height);
            m_writer.WriteAttribute(HeaderFooterConst.Width, hff.Width);
            m_writer.WriteAttribute(HeaderFooterConst.Escapement, hff.Escapement);
            m_writer.WriteAttribute(HeaderFooterConst.Orientation, hff.Orientation);
            m_writer.WriteAttribute(HeaderFooterConst.Weight, hff.Weight);
            m_writer.WriteBoolAttribute(HeaderFooterConst.Italic, hff.Italic);
            m_writer.WriteBoolAttribute(HeaderFooterConst.Underline, hff.Underline);
            m_writer.WriteBoolAttribute(HeaderFooterConst.StrikeOut, hff.StrikeOut);
            m_writer.WriteAttribute(HeaderFooterConst.CharSet, hff.CharSet);
            m_writer.WriteAttribute(HeaderFooterConst.OutPrecision, hff.OutPrecision);
            m_writer.WriteAttribute(HeaderFooterConst.ClipPrecision, hff.ClipPrecision);
            m_writer.WriteAttribute(HeaderFooterConst.Quality, hff.Quality);
            m_writer.WriteAttribute(HeaderFooterConst.PitchAndFamily, hff.PitchAndFamily);
            m_writer.WriteAttributeString(HeaderFooterConst.FaceName, hff.FaceName);

            m_writer.WriteEndElement();
        }
        internal void WriteHeaderMargin()
        {
            m_writer.WriteStartElement(HeaderFooterConst.HeaderMargin);
            m_writer.WriteAttributeString(HeaderFooterConst.Unit, MiscUtils.StringFromMeasure(m_HeaderFooter.HeaderMargin.Unit));

            m_writer.WriteString(MiscUtils.DoubleToString(m_HeaderFooter.HeaderMargin.Value));
            m_writer.WriteEndElement();
        }
        internal void WriteFooterMargin()
        {
            m_writer.WriteStartElement(HeaderFooterConst.FooterMargin);
            m_writer.WriteAttributeString(HeaderFooterConst.Unit, MiscUtils.StringFromMeasure(m_HeaderFooter.FooterMargin.Unit));

            m_writer.WriteString(MiscUtils.DoubleToString(m_HeaderFooter.FooterMargin.Value));
            m_writer.WriteEndElement();
        }
        internal void WriteHeaderLeft()
        {
            m_writer.WriteElementString(HeaderFooterConst.HeaderLeft, m_HeaderFooter.HeaderLeft);
        }
        internal void WriteHeaderCenter()
        {
            m_writer.WriteElementString(HeaderFooterConst.HeaderCenter, m_HeaderFooter.HeaderCenter);
        }
        internal void WriteHeaderRight()
        {
            m_writer.WriteElementString(HeaderFooterConst.HeaderRight, m_HeaderFooter.HeaderRight);
        }
        internal void WriteFooterLeft()
        {
            m_writer.WriteElementString(HeaderFooterConst.FooterLeft, m_HeaderFooter.FooterLeft);
        }
        internal void WriteFooterCenter()
        {
            m_writer.WriteElementString(HeaderFooterConst.FooterCenter, m_HeaderFooter.FooterCenter);
        }
        internal void WriteFooterRight()
        {
            m_writer.WriteElementString(HeaderFooterConst.FooterRight, m_HeaderFooter.FooterRight);
        }
    }
}
