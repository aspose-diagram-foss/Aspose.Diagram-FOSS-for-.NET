namespace Aspose.Diagram.OpenXML
{
    class ExpPara
    {
        private Para m_para;
        private XmlTextWriter m_writer;
        internal ExpPara(Para para, XmlTextWriter writer)
        {
            m_para = para;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_para.IX);
         

            WriteIndFirst();
            WriteIndLeft();
            WriteIndRight();
            WriteSpLine();
            WriteIndSpBefore();
            WriteHorzAlign();
            WriteSpAfter();
            WriteBullet();
            WriteBulletStr();
            WriteBulletFont();
            WriteBulletFontSize();
            WriteLocalizeBulletFont();
            WriteTextPosAfterBullet();
            WriteFlags();

            m_writer.WriteEndElement();
        }
        internal void WriteIndFirst()
        {
            m_writer.SaveValue(DGConst.ParaConst.IndFirst, m_para.IndFirst);
        }
        internal void WriteIndLeft()
        {
            m_writer.SaveValue(DGConst.ParaConst.IndLeft, m_para.IndLeft);
        }
        internal void WriteIndRight()
        {
            m_writer.SaveValue(DGConst.ParaConst.IndRight, m_para.IndRight);
        }
        internal void WriteSpLine()
        {
            m_writer.SaveValue(DGConst.ParaConst.SpLine, m_para.SpLine);
        }
        internal void WriteIndSpBefore()
        {
            m_writer.SaveValue(DGConst.ParaConst.SpBefore, m_para.SpBefore);
        }
        internal void WriteSpAfter()
        {
            m_writer.SaveValue(DGConst.ParaConst.SpAfter, m_para.SpAfter);
        }
        internal void WriteHorzAlign()
        {
            m_writer.SaveValue(DGConst.ParaConst.HorzAlign, m_para.HorzAlign.Ufe, (int)m_para.HorzAlign.Value);
        }
        internal void WriteBullet()
        {
            m_writer.SaveValue(DGConst.ParaConst.Bullet, m_para.Bullet.Ufe,(int)m_para.Bullet.Value);
        }
        internal void WriteBulletStr()
        {
            m_writer.SaveValue(DGConst.ParaConst.BulletStr, m_para.BulletStr);
        }

        internal void WriteBulletFont()
        {
            m_writer.SaveValue(DGConst.ParaConst.BulletFont, m_para.BulletFont);
        }

        public void WriteLocalizeBulletFont()
        {

        }

        internal void WriteBulletFontSize()
        {
            m_writer.SaveValue(DGConst.ParaConst.BulletFontSize, m_para.BulletFontSize);
        }
        internal void WriteTextPosAfterBullet()
        {
            m_writer.SaveValue(DGConst.ParaConst.TextPosAfterBullet, m_para.TextPosAfterBullet);
        }
        internal void WriteFlags()
        {
            m_writer.SaveValue(DGConst.ParaConst.Flags, m_para.Flags);
        }
    }
}
