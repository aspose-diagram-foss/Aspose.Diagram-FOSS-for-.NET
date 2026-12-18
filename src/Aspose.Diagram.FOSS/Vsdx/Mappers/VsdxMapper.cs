using System;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram
{
    internal class VsdxMapper
    {
     	#region Private fields

        protected Node m_node;
        protected VsdxXmlHelperR m_vsdxXmlHelperR;
        protected VsdxXmlHelperW m_vsdxXmlHelperW;

		#endregion

		#region Public Constructors

        public VsdxMapper(Node node, VsdxXmlHelper vsdxXmlHelper)
		{
            m_node = node;
            Init(vsdxXmlHelper);
        }

		#endregion
        
        public Node Node
        {
            get { return m_node; }
        }

        public VsdxXmlHelperR XmlHelperR
        {
            get { return m_vsdxXmlHelperR; }
        }

        public virtual void Load()
        {
            try
            {
                ReadAttributes();
            }
            catch (Exception exc)//unknown exception
            {
                Except.DiagramException(Resource.GetString("elemerr2", Node.NodeName, Node.Path) + ShareConst.Prob + exc.Message);
            }

            ReadChildElements();
        }

        protected virtual void ReadAttributes()
        {
        }
        protected virtual void ReadChildElements()
        {
            
        }

        #region Private Methods
        private void Init(VsdxXmlHelper vsdxXmlHelper)
        {
            if (vsdxXmlHelper is VsdxXmlHelperR)
                m_vsdxXmlHelperR = (VsdxXmlHelperR)vsdxXmlHelper;
            if (vsdxXmlHelper is VsdxXmlHelperW)
                m_vsdxXmlHelperW = (VsdxXmlHelperW)vsdxXmlHelper;

        }
        #endregion


        #region Load
        protected void LoadValue(DoubleValue f)
        {
            LoadValue(f.Ufe);
            f.Value = XmlHelperR.ReadAttributeDouble(VsdxConst.V, f.Value);
            string str = XmlHelperR.ReadAttribute(VsdxConst.V, null);
            if (str == VsdxConst.Themed)
                f.IsThemed = true;
            if(double.IsNaN(f.Value))
            {
                //1pt
                f.Value = 1 / ConvertUtilCore.PointsPerInch;
            }
        }

        protected void LoadValue(BoolValue b)
        {
            LoadValue(b.Ufe);
            b.Value = XmlHelperR.ReadAttributeBool(VsdxConst.V, b.Value);
            string str = XmlHelperR.ReadAttribute(VsdxConst.V, null);
            if (str == VsdxConst.Themed)
                b.IsThemed = true;
        }

        protected void LoadValue(ColorValue b)
        {
            LoadValue(b.Ufe);

            b.Value =  XmlHelperR.ReadAttributeColor(VsdxConst.V, b.Value);
        }

        protected void LoadValue(IntValue f)
        {
            LoadValue(f.Ufe);
            f.Value = XmlHelperR.ReadAttributeInt(VsdxConst.V, f.Value);
            string str = XmlHelperR.ReadAttribute(VsdxConst.V, null);
            if (str == VsdxConst.Themed)
                f.IsThemed = true;
        }

        protected void LoadValue(StrValue f)
        {
            LoadValue(f.Ufe);
            f.Value = XmlHelperR.ReadAttribute(VsdxConst.V, f.Value);
        }

        protected void LoadValue(Str2Value f)
        {
            LoadValue(f.Ufev);
            f.Value = XmlHelperR.ReadAttribute(VsdxConst.V, f.Value);
        }

        protected void LoadValue(DateValue f)
        {
            LoadValue(f.Ufe);
            f.Value = XmlHelperR.ReadAttributeDateTime(VsdxConst.V, f.Value);
        }


        protected void LoadValue(UnitFormulaErr ufe)
        {
            if (XmlHelperR.AreThereAttrs)
            {
                string unit = XmlHelperR.ReadAttribute(VsdxConst.U, ShareConst.Empty);
                if (unit != ShareConst.Empty)
                    ufe.Unit = MiscUtils.MeasureFromString(unit);

                ufe.F = XmlHelperR.ReadAttribute(DGConst.F, ufe.F);

                ufe.Err = XmlHelperR.ReadAttribute(VsdxConst.E, ufe.Err);
            }
        }

        protected void LoadValue(UnitFormulaErrV ufev)
        {
            LoadValue((UnitFormulaErr)ufev);
            ufev.V = XmlHelperR.ReadAttribute(DGConst.V, ufev.V);
        }

        #endregion

    }
}
