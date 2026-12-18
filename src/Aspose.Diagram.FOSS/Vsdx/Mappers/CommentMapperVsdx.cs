using System;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Window class (Vsdx).
    /// </summary>
    internal class CommentMapperVsdx : VsdxMapper
    {

        #region Private fields

        private Diagram m_Diagram;
        private Annotation m_an;

        #endregion

        #region Public Constructors

        public CommentMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.Node, xmlHelper)
        {
            m_Diagram = diagram;
        }

        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                switch (element.Value)
                {
                    case "AuthorEntry":
                        NewAuthor();
                        break;
                    case "CommentEntry":
                        NewComment();
                        break;
                }
            }
        }
        

        #endregion

        #region Private methods

        #region Load

        public void NewAuthor()
        {
            Reviewer reviewer = new Reviewer(m_Diagram.DocumentSheet.Node);
            reviewer.Name.Value = XmlHelperR.ReadAttribute(DGConst.Name, reviewer.Name.Value);
            reviewer.ReviewerID.Value = XmlHelperR.ReadAttributeInt(DGConst.ID, reviewer.ReviewerID.Value);
            reviewer.Initials.Value = XmlHelperR.ReadAttribute(DGConst.ReviewerConst.Initials, reviewer.Initials.Value);
            reviewer.IX = m_Diagram.DocumentSheet.Reviewers.Count;
            if (m_Diagram.DocumentSheet.Reviewers.GetReviewer(reviewer.ReviewerID.Value) == null)
            {
                m_Diagram.DocumentSheet.Reviewers.Add(reviewer);
            }
        }

        public void NewComment()
        {
            int pageid = XmlHelperR.ReadAttributeInt(VsdxConst.Comments.PageID, 0);
            Page page = m_Diagram.Pages.GetPage(pageid);
            if (page == null)
            {
                return;
            }
            Annotation an = new Annotation(page.PageSheet.Node);
            m_an = an;
            try
            {
                an.Date.Value = XmlHelperR.ReadAttributeDateTime(VsdxConst.Comments.Date, an.Date.Value);

                an.EditDate.Value = XmlHelperR.ReadAttributeDateTime(VsdxConst.Comments.EditDate, an.EditDate.Value);
            }
            catch (Exception)
            {
                //ignored
            }

            an.MarkerIndex.Value = XmlHelperR.ReadAttributeInt(VsdxConst.Comments.CommentID, an.IX);
            an.ReviewerID.Value = XmlHelperR.ReadAttributeInt(VsdxConst.Comments.AuthorID, an.ReviewerID.Value);
            an.IX = an.MarkerIndex.Value - 1;
            an.ShapeID= XmlHelperR.ReadAttributeInt(VsdxConst.Comments.ShapeID, an.ShapeID);

            if (an.ShapeID > 0) 
            {
                Shape shape = page.Shapes.GetShape(an.ShapeID);
                if (shape != null)
                {
                    an.X.Value = shape.XForm.PinX.Value + shape.XForm.LocPinX.Value;
                    an.Y.Value = shape.XForm.PinY.Value + shape.XForm.LocPinY.Value;
                }

            }
            else
            {
                an.X.Value = page.PageSheet.PrintProps.PageLeftMargin.Value;
                an.Y.Value = page.PageSheet.PrintProps.PageTopMargin.Value;
            }
            page.PageSheet.Annotations.Add(an);
            m_an.Comment.Value = XmlHelperR.ReadTextValue();

        }

        #endregion

        #endregion
    }
}
