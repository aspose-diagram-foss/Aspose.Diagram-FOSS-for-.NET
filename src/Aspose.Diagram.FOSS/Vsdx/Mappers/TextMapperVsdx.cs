using System;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Text class (XML).
    /// </summary>
    internal class TextMapperVsdx : VsdxMapper
    {

        #region Private fields
        private Text m_Text;
        private Shape m_Shape;
        #endregion

        #region Public Constructors
        public TextMapperVsdx(Shape shape, VsdxXmlHelper xmlHelper)
            : base(shape.Text.Node, xmlHelper)
        {
            m_Text = shape.Text;
            m_Shape = shape;
        }
        #endregion

        #region Protected methods

        

        /// <summary>
        /// We read here the folowing dada:
        /// <Text><cp IX="0"/><pp IX="0"/><tp IX="0"/>This character run is formatted as 10 point bold text, while<cp IX="1"/> this character run is formatted as 12 point italic text.</Text>
        /// </summary>
        protected override void ReadChildElements()
        {
            NullableString textOrElement = new NullableString();
            textOrElement.Value = "";
            NullableBool isText = new NullableBool();
            isText.Value = false;
            XmlHelperR.IsReadWhitespace = true;
            while (XmlHelperR.ReadTextOrElement(isText, textOrElement, m_Text.Node.NodeName))
            {
                try
                {
                    if (isText.Value)
                        m_Text.Value.Add(new Txt(textOrElement.Value));
                    else//element
                    {
                        switch (textOrElement.Value)
                        {
                            case DGConst.TextConst.cp:
                                LoadCp();
                                break;
                            case DGConst.TextConst.pp:
                                LoadPp();
                                break;
                            case DGConst.TextConst.tp:
                                LoadTp();
                                break;
                            case DGConst.TextConst.fld:
                                LoadFld();
                                break;
                        }
                    }

                }
                catch (Exception exc)
                {
                    Except.DiagramException(Resource.GetString("elemerr2", textOrElement.Value, m_Text.Node.Path) + exc.Message);
                    XmlHelperR.IsReadWhitespace = false;
                }
            }
            XmlHelperR.IsReadWhitespace = false;
        }


        #endregion

        #region Private methods

        public void LoadCp()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);
            if( ix != ShareConst.IntDefault)
                m_Text.Value.Add(new Cp(ix));
        }

        public void LoadPp()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);
            if (ix != ShareConst.IntDefault)
                m_Text.Value.Add(new Pp(ix));
        }

        public void LoadTp()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);
            if (ix != ShareConst.IntDefault)
                m_Text.Value.Add(new Tp(ix));
        }

        public void LoadFld()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);
            if (ix != ShareConst.IntDefault)
                m_Text.Value.Add(new Fld(ix, m_Shape));

/*<Text>
<cp IX="0"/>
<fld IX="0">Office</fld>
<fld IX="1"/>
<fld IX="2">100 sq. ft.</fld>
<fld IX="3"/>
</Text>*/
            //we should differ Txt from fld. Office is not Txt.
            NullableString textOrElement = new NullableString();
            textOrElement.Value = "";
            NullableBool isText = new NullableBool();
            XmlHelperR.ReadTextOrElement(isText, textOrElement, DGConst.TextConst.fld);
        }

        #endregion
    }
}
