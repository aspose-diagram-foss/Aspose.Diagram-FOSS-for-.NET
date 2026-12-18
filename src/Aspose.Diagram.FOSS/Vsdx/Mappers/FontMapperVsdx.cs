namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Font class (Vsdx).
	/// </summary>
    internal class FontMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Font m_Font;
		#endregion

		#region Public Constructors 
        public FontMapperVsdx(Font font, VsdxXmlHelper xmlHelper)
            : base(font.Node, xmlHelper)
		{
            m_Font = font;
		}
		#endregion

		#region Protected methods

        protected override void ReadAttributes()
        {
            m_Font.ID = XmlHelperR.ReadAttributeInt(DiagramConst.ID, m_Font.ID);
            m_Font.Name = XmlHelperR.ReadAttribute(DiagramConst.NameU, m_Font.Name);
            m_Font.UnicodeRanges = XmlHelperR.ReadAttribute(DiagramConst.UnicodeRanges, m_Font.UnicodeRanges);
            m_Font.CharSets = XmlHelperR.ReadAttribute(DiagramConst.CharSets, m_Font.CharSets);
            m_Font.Panos = XmlHelperR.ReadAttribute(DiagramConst.PanoseVsdx, m_Font.Panos);
            m_Font.Flags = XmlHelperR.ReadAttributeInt(DiagramConst.Flags, m_Font.Flags);
        }

        

		#endregion
	}
}
