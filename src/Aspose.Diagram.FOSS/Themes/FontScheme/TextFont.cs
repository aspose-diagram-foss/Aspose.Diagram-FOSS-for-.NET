namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Contains properties of major and minor fonts which is used in the font scheme.
    /// </summary>
    internal class TextFont
    {
        private int m_IX;
        private string m_script;
        private string m_typeface;

        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }

        public string Script
        {
            get { return m_script; }
            set { m_script = value; }
        }

        public string Typeface
        {
            get { return m_typeface; }
            set { m_typeface = value; }
        }
    }
}
