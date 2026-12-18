namespace Aspose.Diagram.OpenXML
{
    class ExpMisc
    {
        private Misc m_misc;
        private XmlTextWriter m_writer;
        internal ExpMisc(Misc misc, XmlTextWriter writer)
        {
            m_misc = misc;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteNoObjHandles();
            WriteNonPrinting();
            WriteNoCtlHandles();
            WriteNoAlignBox();
            WriteUpdateAlignBox();
            WriteHideText();
            WriteDynFeedback();
            WriteGlueType();
            WriteWalkPreference();
            WriteBegTrigger();
            WriteEndTrigger();
            WriteObjType();
            WriteComment();
            WriteIsDropSource();
            WriteIsReplaceLockShapeData();
            WriteNoLiveDynamics();
            WriteLocalizeMerge();
            WriteCalendar();
            WriteLangID();
            WriteShapeKeywords();
            WriteDropOnPageScale();
 
        }


        #region WriteMisc
        internal void WriteNoObjHandles()
        {
            m_writer.SaveValue(DGConst.MiscConst.NoObjHandles, m_misc.NoObjHandles);
        }

        internal void WriteNonPrinting()
        {
            m_writer.SaveValue(DGConst.MiscConst.NonPrinting, m_misc.NonPrinting);
        }
        internal void WriteNoCtlHandles()
        {
            m_writer.SaveValue(DGConst.MiscConst.NoCtlHandles, m_misc.NoCtlHandles);
        }

        internal void WriteNoAlignBox()
        {
            m_writer.SaveValue(DGConst.MiscConst.NoAlignBox, m_misc.NoAlignBox);
        }
        internal void WriteUpdateAlignBox()
        {
            m_writer.SaveValue(DGConst.MiscConst.UpdateAlignBox, m_misc.UpdateAlignBox);
        }

        internal void WriteHideText()
        {
            m_writer.SaveValue(DGConst.MiscConst.HideText, m_misc.HideText);
        }
        internal void WriteDynFeedback()
        {
            m_writer.SaveValue(DGConst.MiscConst.DynFeedback, m_misc.DynFeedback.Ufe,(int)m_misc.DynFeedback.Value);
        }
        internal void WriteGlueType()
        {
            m_writer.SaveValue(DGConst.MiscConst.GlueType, m_misc.GlueType.Ufe, (int)m_misc.GlueType.Value);
        }
        internal void WriteWalkPreference()
        {
            m_writer.SaveValue(DGConst.MiscConst.WalkPreference, m_misc.WalkPreference.Ufe, (int)m_misc.WalkPreference.Value);
        }

        internal void WriteBegTrigger()
        {
            m_writer.SaveValue(DGConst.MiscConst.BegTrigger, m_misc.BegTrigger);
        }
        internal void WriteEndTrigger()
        {
            m_writer.SaveValue(DGConst.MiscConst.EndTrigger, m_misc.EndTrigger);
        }
        internal void WriteObjType()
        {
            m_writer.SaveValue(DGConst.MiscConst.ObjType, m_misc.ObjType.Ufe, (int)m_misc.ObjType.Value);
        }
        internal void WriteComment()
        {
            m_writer.SaveValue(DGConst.MiscConst.Comment, m_misc.Comment);
        }
        internal void WriteIsReplaceLockShapeData()
        {
            m_writer.SaveValue(DGConst.MiscConst.IsReplaceLockShapeData, m_misc.IsReplaceLockShapeData);
        }
        internal void WriteIsDropSource()
        {
            m_writer.SaveValue(DGConst.MiscConst.IsDropSource, m_misc.IsDropSource);
        }
        internal void WriteNoLiveDynamics()
        {
            m_writer.SaveValue(DGConst.MiscConst.NoLiveDynamics, m_misc.NoLiveDynamics);
        }
        internal void WriteLocalizeMerge()
        {
            m_writer.SaveValue(DGConst.MiscConst.LocalizeMerge, m_misc.LocalizeMerge);
        }
        internal void WriteCalendar()
        {
            m_writer.SaveValue(DGConst.MiscConst.Calendar, m_misc.Calendar.Ufe, (int)m_misc.Calendar.Value);
        }
        internal void WriteLangID()
        {
            m_writer.SaveValue(DGConst.MiscConst.LangID, m_misc.LangID);
        }
        internal void WriteShapeKeywords()
        {
            m_writer.SaveValue(DGConst.MiscConst.ShapeKeywords, m_misc.ShapeKeywords);
        }
        internal void WriteDropOnPageScale()
        {
            m_writer.SaveValue(DGConst.MiscConst.DropOnPageScale, m_misc.DropOnPageScale);
        }
        #endregion
    }
}
