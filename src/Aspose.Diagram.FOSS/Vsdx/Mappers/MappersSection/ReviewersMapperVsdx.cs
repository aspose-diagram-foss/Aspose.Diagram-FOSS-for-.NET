namespace Aspose.Diagram
{

    /// <summary>
    /// Mapper for Reviewers class (Vsdx).
    /// </summary>
    internal class ReviewersMapperVsdx : VsdxMapperSection
    {

        #region Private fields
        private Reviewer m_Reviewer;
        private ReviewerCollection m_Reviewers;
        #endregion

        #region Public Constructors 
        public ReviewersMapperVsdx(Node parentNode,
            ReviewerCollection res, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
        {
            m_Reviewers = res;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))//some element exist 
            {
                if (element.Value == VsdxConst.Row)
                {
                    NewReviewer();
                }
                else if (element.Value == DGConst.ReviewerConst.ReviewerID)
                {
                    LoadReviewerID();
                }
                else if (element.Value == DGConst.ReviewerConst.Name)
                {
                    LoadName();
                }
                else if (element.Value == DGConst.ReviewerConst.Initials)
                {
                    LoadInitials();
                }
                else if (element.Value == DGConst.ReviewerConst.Color)
                {
                    LoadColor();
                }
                else if (element.Value == DGConst.ReviewerConst.CurrentIndex)
                {
                    LoadCurrentIndex();
                }
            }
        }
        
      
        #endregion

        #region Private methods

        public void NewReviewer()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);


            m_Reviewer = new Reviewer(this.Node);
            m_Reviewer.IX = ix;
            m_Reviewers.Add(m_Reviewer);

        }

        public void LoadReviewerID()
        {
            LoadValue(m_Reviewer.ReviewerID);
        }

        public void LoadName()
        {
            LoadValue(m_Reviewer.Name);
        }

        public void LoadInitials()
        {
            LoadValue(m_Reviewer.Initials);
        }

        public void LoadColor()
        {
            LoadValue(m_Reviewer.Color);
        }

        public void LoadCurrentIndex()
        {
            LoadValue(m_Reviewer.CurrentIndex);
        }


        #endregion

    }
}
