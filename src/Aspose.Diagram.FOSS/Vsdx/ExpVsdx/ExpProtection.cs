namespace Aspose.Diagram.OpenXML
{
    class ExpProtection
    {
        private Protection m_Protection;
        private XmlTextWriter m_writer;
        internal ExpProtection(Protection protection, XmlTextWriter writer)
        {
            m_Protection = protection;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteLockWidth();
            WriteLockHeight();
            WriteLockMoveX();
            WriteLockMoveY();
            WriteLockAspect();
            WriteLockDelete();
            WriteLockBegin();
            WriteLockEnd();
            WriteLockRotate();
            WriteLockCrop();
            WriteLockVtxEdit();
            WriteLockTextEdit();
            WriteLockFormat();
            WriteLockGroup();
            WriteLockCalcWH();
            WriteLockSelect();
            WriteLockCustProp();

        }


        #region WriteProtection
        internal void WriteLockWidth()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockWidth, m_Protection.LockWidth);
        }

        internal void WriteLockHeight()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockHeight, m_Protection.LockHeight);
        }
        internal void WriteLockMoveX()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockMoveX, m_Protection.LockMoveX);
        }

        internal void WriteLockMoveY()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockMoveY, m_Protection.LockMoveY);
        }
        internal void WriteLockAspect()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockAspect, m_Protection.LockAspect);
        }

        internal void WriteLockDelete()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockDelete, m_Protection.LockDelete);
        }

        internal void WriteLockBegin()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockBegin, m_Protection.LockBegin);
        }

        internal void WriteLockEnd()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockEnd, m_Protection.LockEnd);
        }
        internal void WriteLockRotate()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockRotate, m_Protection.LockRotate);
        }

        internal void WriteLockCrop()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockCrop, m_Protection.LockCrop);
        }
        internal void WriteLockVtxEdit()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockVtxEdit, m_Protection.LockVtxEdit);
        }

        internal void WriteLockTextEdit()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockTextEdit, m_Protection.LockTextEdit);
        }

        internal void WriteLockFormat()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockFormat, m_Protection.LockFormat);
        }
        internal void WriteLockGroup()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockGroup, m_Protection.LockGroup);
        }
        internal void WriteLockCalcWH()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockCalcWH, m_Protection.LockCalcWH);
        }
        internal void WriteLockSelect()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockSelect, m_Protection.LockSelect);
        }
        internal void WriteLockCustProp()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockCustProp, m_Protection.LockCustProp);
        }
        #endregion
    }
}
