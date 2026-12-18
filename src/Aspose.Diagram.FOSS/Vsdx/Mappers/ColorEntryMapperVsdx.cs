namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for ColorEntry class (Vsdx).
	/// </summary>
    internal class ColorEntryMapperVsdx : VsdxMapper
	{

		#region Private fields
        private ColorEntry m_ColorEntry;
		#endregion

		#region Public Constructors 

        public ColorEntryMapperVsdx(ColorEntry colorEntry, VsdxXmlHelperR vsdxXmlHelper)
            : base(colorEntry.Node, vsdxXmlHelper)
		{
            m_ColorEntry = colorEntry;
		}
		#endregion

		#region Protected methods

        protected override void ReadAttributes()
        {
            m_ColorEntry.IX = XmlHelperR.ReadAttributeInt(DiagramConst.IX, m_ColorEntry.IX);
            m_ColorEntry.Color = MiscUtils.ColorFromString(XmlHelperR.ReadAttribute(DiagramConst.RGB, ShareConst.ColorRGB));
        }


		#endregion
	}
}
