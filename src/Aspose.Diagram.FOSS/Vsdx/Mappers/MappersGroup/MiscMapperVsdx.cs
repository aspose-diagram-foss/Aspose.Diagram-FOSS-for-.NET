namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Misc class (Vsdx).
	/// </summary>
    internal class MiscMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Misc m_Misc;
		#endregion

		#region Public Constructors 
        public MiscMapperVsdx(Misc misc, VsdxXmlHelper xmlHelper)
            : base(misc.Node, xmlHelper)
		{
            m_Misc = misc;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.MiscConst.NoObjHandles:
                    LoadNoObjHandles();
                    break;
                case DGConst.MiscConst.NonPrinting:
                    LoadNonPrinting();
                    break;
                case DGConst.MiscConst.NoCtlHandles:
                    LoadNoCtlHandles();
                    break;
                case DGConst.MiscConst.NoAlignBox:
                    LoadNoAlignBox();
                    break;
                case DGConst.MiscConst.UpdateAlignBox:
                    LoadUpdateAlignBox();
                    break;
                case DGConst.MiscConst.HideText:
                    LoadHideText();
                    break;
                case DGConst.MiscConst.DynFeedback:
                    LoadDynFeedback();
                    break;
                case DGConst.MiscConst.GlueType:
                    LoadGlueType();
                    break;
                case DGConst.MiscConst.WalkPreference:
                    LoadWalkPreference();
                    break;
                case DGConst.MiscConst.BegTrigger:
                    LoadBegTrigger();
                    break;
                case DGConst.MiscConst.EndTrigger:
                    LoadEndTrigger();
                    break;
                case DGConst.MiscConst.ObjType:
                    LoadObjType();
                    break;
                case DGConst.MiscConst.Comment:
                    LoadComment();
                    break;
                case DGConst.MiscConst.IsDropSource:
                    LoadIsDropSource();
                    break;
                case DGConst.MiscConst.NoLiveDynamics:
                    LoadNoLiveDynamics();
                    break;
                case DGConst.MiscConst.LocalizeMerge:
                    LoadLocalizeMerge();
                    break;
                case DGConst.MiscConst.Calendar:
                    LoadCalendar();
                    break;
                case DGConst.MiscConst.LangID:
                    LoadLangID();
                    break;
                case DGConst.MiscConst.ShapeKeywords:
                    LoadShapeKeywords();
                    break;
                case DGConst.MiscConst.DropOnPageScale:
                    LoadDropOnPageScale();
                    break;
                case DGConst.MiscConst.IsReplaceLockShapeData:
                    LoadIsReplaceLockShapeData();
                    break;
            }
        }
        

		#endregion

		#region Private methods

        #region Load

        public void LoadNoObjHandles()
        {
            LoadValue(m_Misc.NoObjHandles);
        }

        public void LoadNonPrinting()
        {
            LoadValue(m_Misc.NonPrinting);
        }

        public void LoadNoCtlHandles()
        {
            LoadValue(m_Misc.NoCtlHandles);
        }

        public void LoadNoAlignBox()
        {
            LoadValue(m_Misc.NoAlignBox);
        }

        public void LoadUpdateAlignBox()
        {
            LoadValue(m_Misc.UpdateAlignBox);
        }

        public void LoadHideText()
        {
            LoadValue(m_Misc.HideText);
        }

        public void LoadDynFeedback()
        {
            LoadValue(m_Misc.DynFeedback.Ufe);
            m_Misc.DynFeedback.Value =
                (DynFeedbackValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadGlueType()
        {
            LoadValue(m_Misc.GlueType.Ufe);
            m_Misc.GlueType.Value =
                (GlueTypeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadWalkPreference()
        {
            LoadValue(m_Misc.WalkPreference.Ufe);
            m_Misc.WalkPreference.Value =
                (WalkPreferenceValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadBegTrigger()
        {
            LoadValue(m_Misc.BegTrigger);
        }

        public void LoadEndTrigger()
        {
            LoadValue(m_Misc.EndTrigger);
        }

        public void LoadIsReplaceLockShapeData()
        {
            LoadValue(m_Misc.IsReplaceLockShapeData);
        }

        public void LoadObjType()
        {
            LoadValue(m_Misc.ObjType.Ufe);
            m_Misc.ObjType.Value =
                (ObjTypeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadComment()
        {
            LoadValue(m_Misc.Comment);
        }

        public void LoadIsDropSource()
        {
            LoadValue(m_Misc.IsDropSource);
        }

        public void LoadNoLiveDynamics()
        {
            LoadValue(m_Misc.NoLiveDynamics);
        }

        public void LoadLocalizeMerge()
        {
            LoadValue(m_Misc.LocalizeMerge);
        }

        public void LoadCalendar()
        {
            LoadValue(m_Misc.Calendar.Ufe);
            m_Misc.Calendar.Value =
                (CalendarValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadLangID()
        {
            LoadValue(m_Misc.LangID.Ufe);
            string cultureName = XmlHelperR.ReadAttribute(
                VsdxConst.V, string.Empty);
            m_Misc.LangID.Value = VsdxUtils.CultureNameToLangID(cultureName);
        }

        public void LoadShapeKeywords()
        {
            LoadValue(m_Misc.ShapeKeywords);
        }

        public void LoadDropOnPageScale()
        {
            LoadValue(m_Misc.DropOnPageScale);
        }

        #endregion


        #endregion




    }
}
