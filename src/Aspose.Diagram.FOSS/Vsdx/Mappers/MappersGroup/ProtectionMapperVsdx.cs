namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Protection class (Vscd).
	/// </summary>
    internal class ProtectionMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Protection m_Protection;
		#endregion

		#region Public Constructors 
        public ProtectionMapperVsdx(Protection protection, VsdxXmlHelper xmlHelper)
            : base(protection.Node, xmlHelper)
		{
            m_Protection = protection;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.ProtectionConst.LockWidth:
                    LoadLockWidth();
                    break;
                case DGConst.ProtectionConst.LockHeight:
                    LoadLockHeight();
                    break;
                case DGConst.ProtectionConst.LockMoveX:
                    LoadLockMoveX();
                    break;
                case DGConst.ProtectionConst.LockMoveY:
                    LoadLockMoveY();
                    break;
                case DGConst.ProtectionConst.LockAspect:
                    LoadLockAspect();
                    break;
                case DGConst.ProtectionConst.LockDelete:
                    LoadLockDelete();
                    break;
                case DGConst.ProtectionConst.LockBegin:
                    LoadLockBegin();
                    break;
                case DGConst.ProtectionConst.LockEnd:
                    LoadLockEnd();
                    break;
                case DGConst.ProtectionConst.LockRotate:
                    LoadLockRotate();
                    break;
                case DGConst.ProtectionConst.LockCrop:
                    LoadLockCrop();
                    break;
                case DGConst.ProtectionConst.LockVtxEdit:
                    LoadLockVtxEdit();
                    break;
                case DGConst.ProtectionConst.LockTextEdit:
                    LoadLockTextEdit();
                    break;
                case DGConst.ProtectionConst.LockFormat:
                    LoadLockFormat();
                    break;
                case DGConst.ProtectionConst.LockGroup:
                    LoadLockGroup();
                    break;
                case DGConst.ProtectionConst.LockCalcWH:
                    LoadLockCalcWH();
                    break;
                case DGConst.ProtectionConst.LockSelect:
                    LoadLockSelect();
                    break;
                case DGConst.ProtectionConst.LockCustProp:
                    LoadLockCustProp();
                    break;
                case DGConst.ProtectionConst.LockFromGroupFormat:
                    LoadLockFromGroupFormat();
                    break;
                case DGConst.ProtectionConst.LockThemeColors:
                    LoadLockThemeColors();
                    break;
                case DGConst.ProtectionConst.LockThemeEffects:
                    LoadLockThemeEffects();
                    break;
            }
        }
        


		#endregion

		#region Private methods

        #region Load
        public void LoadLockWidth()
        {
            LoadValue(m_Protection.LockWidth);
        }

        public void LoadLockHeight()
        {
            LoadValue(m_Protection.LockHeight);
        }

        public void LoadLockMoveX()
        {
            LoadValue(m_Protection.LockMoveX);
        }

        public void LoadLockMoveY()
        {
            LoadValue(m_Protection.LockMoveY);
        }

        public void LoadLockAspect()
        {
            LoadValue(m_Protection.LockAspect);
        }

        public void LoadLockDelete()
        {
            LoadValue(m_Protection.LockDelete);
        }

        public void LoadLockBegin()
        {
            LoadValue(m_Protection.LockBegin);
        }

        public void LoadLockEnd()
        {
            LoadValue(m_Protection.LockEnd);
        }

        public void LoadLockRotate()
        {
            LoadValue(m_Protection.LockRotate);
        }

        public void LoadLockCrop()
        {
            LoadValue(m_Protection.LockCrop);
        }

        public void LoadLockVtxEdit()
        {
            LoadValue(m_Protection.LockVtxEdit);
        }

        public void LoadLockTextEdit()
        {
            LoadValue(m_Protection.LockTextEdit);
        }

        public void LoadLockFormat()
        {
            LoadValue(m_Protection.LockFormat);
        }

        public void LoadLockGroup()
        {
            LoadValue(m_Protection.LockGroup);
        }

        public void LoadLockCalcWH()
        {
            LoadValue(m_Protection.LockCalcWH);
        }

        public void LoadLockSelect()
        {
            LoadValue(m_Protection.LockSelect);
        }

        public void LoadLockCustProp()
        {
            LoadValue(m_Protection.LockCustProp);
        }
        public void LoadLockFromGroupFormat()
        {
            LoadValue(m_Protection.LockFromGroupFormat);
        }

        public void LoadLockThemeColors()
        {
            LoadValue(m_Protection.LockThemeColors);
        }

        public void LoadLockThemeEffects()
        {
            LoadValue(m_Protection.LockThemeEffects);
        }

        #endregion

        #endregion

    }
}
