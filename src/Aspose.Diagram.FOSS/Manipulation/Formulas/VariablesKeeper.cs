using System;
using System.Collections;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram.Manipulation
{
    /// <summary>
    /// Keeps records with relations of name and value various properties of shape.
    /// </summary>
    internal class VariablesKeeper
    {
        Hashtable values; 
        Shape currentShape;

        #region Constructor
        public VariablesKeeper(Shape shape)
        {
            this.values = new Hashtable();
            this.currentShape = shape;
            this.Update();
        }

        public VariablesKeeper(Shape shape,Para para)
        {
            this.values = new Hashtable();
            this.currentShape = shape;
            this.SetParaValue(para);
        }
        #endregion Constructor

        #region Public method
        /// <summary>
        /// Add or rewrite records at adding new child shape.
        /// </summary>
        /// <param name="shape"></param>
        public void AddShapeRecords(Shape shape)
        {
            this.currentShape = shape;
            this.Update();
        }

        /// <summary>
        /// Determines whether the collection contains a specific key.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool IsContains(string key)
        {
            return this.values.Contains(key);
        }

        /// <summary>
        /// Values of variables.
        /// </summary>
        public Hashtable Values
        {
            get
            {
                return this.values;
            }
        }
        #endregion Public method

        #region Private methods

        internal void AddOrRewriteRecord(string key,object value)
        {
            if (this.values.Contains(key))
            {
                this.values[key] = value;
            }
            else
            {
                this.values.Add(key, value);
            }
        }
  
        internal void Update()
        {
            if (this.currentShape.XForm != null)
            {
                this.AddOrRewriteRecord(FormulaConst.Variables.Width, this.currentShape.XForm.Width.Value);
                this.AddOrRewriteRecord(FormulaConst.Variables.Height, this.currentShape.XForm.Height.Value);
                this.AddOrRewriteRecord(FormulaConst.Variables.PinX, this.currentShape.XForm.PinX.Value);
                this.AddOrRewriteRecord(FormulaConst.Variables.PinY, this.currentShape.XForm.PinY.Value);
                this.AddOrRewriteRecord(FormulaConst.Variables.LocPinX, this.currentShape.XForm.LocPinX.Value);
                this.AddOrRewriteRecord(FormulaConst.Variables.LocPinY, this.currentShape.XForm.LocPinY.Value);
                this.AddOrRewriteRecord(FormulaConst.Variables.Angle, this.currentShape.XForm.Angle.Value);
            }
            Shape mShape = null;
            if (this.currentShape.ParentShape != null
                && this.currentShape.ParentShape.MasterShape!= null
                && this.currentShape.ParentShape.MasterShape.Shapes!=null)
            {
                this.AddOrRewriteRecord("Sheet." + this.currentShape.ParentShape.MasterShape.ID + "!" + FormulaConst.Variables.Height, this.currentShape.ParentShape.XForm.Height.Value);
                this.AddOrRewriteRecord("Sheet." + this.currentShape.ParentShape.MasterShape.ID + "!" + FormulaConst.Variables.Width, this.currentShape.ParentShape.XForm.Width.Value);

                foreach (Shape child in this.currentShape.ParentShape.MasterShape.Shapes)
                {
                    if (child != null && currentShape.ParentShape.Shapes!=null)
                    {
                        foreach (Shape sh in currentShape.ParentShape.Shapes)
                        {
                            if (sh.MasterShape != null && sh.MasterShape.ID == child.ID)
                            {
                                this.AddOrRewriteRecord("Sheet." + child.ID + "!" + FormulaConst.Variables.Height, sh.XForm.Height.Value);
                                this.AddOrRewriteRecord("Sheet." + child.ID + "!" + FormulaConst.Variables.Width, sh.XForm.Width.Value);
                            }
                        }
                    }
                }
            }
            if (this.currentShape.MasterShape != null
            && this.currentShape.Page != null)
            {
                mShape = this.currentShape.Page.Shapes.GetShapeIncludingChild((int)this.currentShape.MasterShape.ID);
            }
            if (this.currentShape.MasterShape != null && this.currentShape.Page !=null &&mShape == null)
            {
                this.AddOrRewriteRecord("Sheet." + this.currentShape.MasterShape.ID + "!" + FormulaConst.Variables.Height, this.currentShape.XForm.Height.Value);
                this.AddOrRewriteRecord("Sheet." + this.currentShape.MasterShape.ID + "!" + FormulaConst.Variables.Width, this.currentShape.XForm.Width.Value);

            }
            if (this.currentShape.ParentShape != null )
            {
                this.SetParentShapeValues();
            }

            if (this.currentShape.Page != null)
            {
                this.AddOrRewriteRecord(FormulaConst.Variables.PageWidth, this.currentShape.Page.PageSheet.PageProps.PageWidth.Value);
                this.AddOrRewriteRecord(FormulaConst.Variables.PageHeight, this.currentShape.Page.PageSheet.PageProps.PageHeight.Value);
            }
            if (this.currentShape.XForm1D!=null && !this.currentShape.XForm1D.IsDefault)
                this.SetXForm1DValues();
            if (this.currentShape.Geoms != null)
                this.SetGeomsValues();
            this.SetScratchValues();
            this.SetUsersValues();
            if(this.currentShape.MasterShape != null
                && this.currentShape.Page!=null
                && mShape==null)
                this.SetMasterShapeValues();
            this.SetControlsValues();
            this.SetPropsValues();
            this.SetParasValues();
            if (this.currentShape.Type == TypeValue.Foreign)
                this.SetImageValues();
            if (currentShape.Shapes != null)
            {
                foreach (Shape sh in this.currentShape.Shapes)
                {
                    this.SetChildShapeValues(sh);
                }
            }

        }

        #region Xform1D

        private void SetXForm1DValues()
        {
            this.AddOrRewriteRecord(FormulaConst.Variables.BeginX, this.currentShape.XForm1D.BeginX.Value);
            this.AddOrRewriteRecord(FormulaConst.Variables.BeginY, this.currentShape.XForm1D.BeginY.Value);
            this.AddOrRewriteRecord(FormulaConst.Variables.EndX, this.currentShape.XForm1D.EndX.Value);
            this.AddOrRewriteRecord(FormulaConst.Variables.EndY, this.currentShape.XForm1D.EndY.Value);
        }

        #endregion Xform1D

        #region TextXform

        internal void SetTextXFormValues()
        {
            this.AddOrRewriteRecord(FormulaConst.Variables.TxtWidth, this.currentShape.TextXForm.TxtWidth.Value);
            this.AddOrRewriteRecord(FormulaConst.Variables.TxtHeight, this.currentShape.TextXForm.TxtHeight.Value);
        }

        #endregion TextXform

        #region MasterShape
        private void SetMasterShapeValues()
        {
            this.AddOrRewriteRecord(GetMasterShapeKey(FormulaConst.Variables.Width), 
                this.currentShape.XForm.Width.Value);
            this.AddOrRewriteRecord(GetMasterShapeKey(FormulaConst.Variables.Height),
                this.currentShape.XForm.Height.Value);
            this.AddOrRewriteRecord(GetMasterShapeKey(FormulaConst.Variables.PinX),
                this.currentShape.XForm.PinX.Value);
            this.AddOrRewriteRecord(GetMasterShapeKey(FormulaConst.Variables.PinY),
                this.currentShape.XForm.PinY.Value);
            this.AddOrRewriteRecord(GetMasterShapeKey(FormulaConst.Variables.LocPinX),
                this.currentShape.XForm.LocPinX.Value);
            this.AddOrRewriteRecord(GetMasterShapeKey(FormulaConst.Variables.LocPinY),
                this.currentShape.XForm.LocPinY.Value);

            if (this.currentShape.ParentShape != null && this.currentShape.ParentShape.MasterShape != null)
            {  
                this.AddOrRewriteRecord(GetMasterParentShapeKey(FormulaConst.Variables.Width),currentShape.ParentShape.XForm.Width.Value);
                this.AddOrRewriteRecord(GetMasterParentShapeKey(FormulaConst.Variables.Height), currentShape.ParentShape.XForm.Height.Value);
            }
        }
        private string GetMasterParentShapeKey(string variableName)
        {
            return String.Format("{0}.{1}!{2}",
                FormulaConst.Variables.Sheet,
                this.currentShape.ParentShape.MasterShape.ID,
                variableName);
        }

        private string GetMasterShapeKey(string variableName)
        {
            return String.Format("{0}.{1}!{2}",
                FormulaConst.Variables.Sheet,
                this.currentShape.MasterShape.ID,
                variableName);
        }

        #endregion MasterShape

        private void SetChildShapeValues(Shape shape)
        {
            Shape root = shape.RootShape;
            if (root != null && root.MasterShape != null &&shape.XForm!=null && root.MasterShape.ID != shape.ID)
            {
                this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.Width, shape), shape.XForm.Width.Value);
                this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.Height, shape), shape.XForm.Height.Value);
                this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.PinX, shape), shape.XForm.PinX.Value);
                this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.PinY, shape), shape.XForm.PinY.Value);
                this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.LocPinX, shape), shape.XForm.LocPinX.Value);
                this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.LocPinY, shape), shape.XForm.LocPinY.Value);
            }

            string shapeFormat = this.GetBrotherShapeKey(FormulaConst.Variables.Prop,shape);
            this.SetShapePropsValues(shapeFormat, shape.Props);

            string format = this.GetBrotherShapeKey(FormulaConst.Variables.Scratch,shape);
            this.SetShapeScratchValues(format, shape.Scratchs);
        }

        #region ParentShape
        private void SetParentShapeValues()
        {
            this.AddOrRewriteRecord(GetParentShapeKey(FormulaConst.Variables.Width),
                this.currentShape.ParentShape.XForm.Width.Value);
            this.AddOrRewriteRecord(GetParentShapeKey(FormulaConst.Variables.Height),
                this.currentShape.ParentShape.XForm.Height.Value);
            this.AddOrRewriteRecord(GetParentShapeKey(FormulaConst.Variables.PinX),
                this.currentShape.ParentShape.XForm.PinX.Value);
            this.AddOrRewriteRecord(GetParentShapeKey(FormulaConst.Variables.PinY),
                this.currentShape.ParentShape.XForm.PinY.Value);
            this.AddOrRewriteRecord(GetParentShapeKey(FormulaConst.Variables.LocPinX),
                this.currentShape.ParentShape.XForm.LocPinX.Value);
            this.AddOrRewriteRecord(GetParentShapeKey(FormulaConst.Variables.LocPinY),
                this.currentShape.ParentShape.XForm.LocPinY.Value);

            foreach (Shape bro in currentShape.ParentShape.Shapes)
            {
                if (bro.ID != currentShape.ID && bro.XForm!=null 
                    && (currentShape.ParentShape!= null && 
                    (currentShape.ParentShape.MasterShape == null|| (currentShape.ParentShape.MasterShape!=null && bro.ID != currentShape.ParentShape.MasterShape.ID))))
                {
                    this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.Width,bro),
               bro.XForm.Width.Value);
                    this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.Height, bro),
                        bro.XForm.Height.Value);
                    this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.PinX, bro),
                        bro.XForm.PinX.Value);
                    this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.PinY, bro),
                        bro.XForm.PinY.Value);
                    this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.LocPinX, bro),
                        bro.XForm.LocPinX.Value);
                    this.AddOrRewriteRecord(GetBrotherShapeKey(FormulaConst.Variables.LocPinY, bro),
                        bro.XForm.LocPinY.Value);
                }
            }

            string parentFormat = this.GetParentShapeKey(FormulaConst.Variables.Prop);
            this.SetShapePropsValues(parentFormat, this.currentShape.ParentShape.Props);

            if(currentShape.MasterShape != null && currentShape.MasterShape.ParentShape!= null)
            {
                parentFormat = this.GetBrotherShapeKey(FormulaConst.Variables.Prop,currentShape.MasterShape.ParentShape);
                this.SetShapePropsValues(parentFormat, this.currentShape.MasterShape.ParentShape.Props);
            } 
            SetUsersValues();

        }
        private string GetParentShapeKey(string variableName)
        {
            return String.Format("{0}.{1}!{2}",
                FormulaConst.Variables.Sheet,
                this.currentShape.ParentShape.ID,
                variableName);
        }

        private string GetBrotherShapeKey(string variableName,Shape brother)
        {
            return String.Format("{0}.{1}!{2}",
                FormulaConst.Variables.Sheet,
                brother.ID,
                variableName);
        }


        #endregion ParentShape

        #region Scratch

        private void SetScratchValues()
        {
            this.SetShapeScratchValues(FormulaConst.Variables.Scratch, this.currentShape.Scratchs);

            string sheetformat = FormulaConst.Variables.Sheet + "." + currentShape.ID + "!" + FormulaConst.Variables.Scratch;
            this.SetShapeScratchValues(sheetformat, currentShape.Scratchs);

            if (this.currentShape.MasterShape != null)
            {
                string format = this.GetMasterShapeKey(FormulaConst.Variables.Scratch);
                this.SetShapeScratchValues(format, this.currentShape.Scratchs);
            }

            if (this.currentShape.ParentShape != null && currentShape.ParentShape.MasterShape != null)
            {
                string format = this.GetMasterParentShapeKey(FormulaConst.Variables.Scratch);
                this.SetShapeScratchValues(format, this.currentShape.ParentShape.Scratchs);
            }
        }

        private void SetShapeScratchValues(string format,ScratchCollection scratchs)
        {
            if (scratchs == null)
                return;
            for (int i = 0; i < scratchs.Count; i++)
            {
                Scratch scratch = scratchs[i];
                string keyX = String.Format("{0}.{1}{2}", format, FormulaConst.Variables.X, (i + 1).ToString());
                string keyY = String.Format("{0}.{1}{2}", format, FormulaConst.Variables.Y, (i + 1).ToString());
                string keyA = String.Format("{0}.{1}{2}", format, FormulaConst.Variables.A, (i + 1).ToString());
                string keyB = String.Format("{0}.{1}{2}", format, FormulaConst.Variables.B, (i + 1).ToString());
                string keyC = String.Format("{0}.{1}{2}", format, FormulaConst.Variables.C, (i + 1).ToString());
                string keyD = String.Format("{0}.{1}{2}", format, FormulaConst.Variables.D, (i + 1).ToString());
                
                this.AddOrRewriteRecord(keyX, scratch.X.Value);
                this.AddOrRewriteRecord(keyY, scratch.Y.Value);  
           
                double aValue, bValue, cValue, dValue;
                MiscUtils.TryParse(scratch.A.Val, out aValue);
                MiscUtils.TryParse(scratch.B.Val, out bValue);
                MiscUtils.TryParse(scratch.C.Val, out cValue);
                MiscUtils.TryParse(scratch.D.Val, out dValue);

                this.AddOrRewriteRecord(keyA, aValue);
                this.AddOrRewriteRecord(keyB, bValue);
                this.AddOrRewriteRecord(keyC, cValue);
                this.AddOrRewriteRecord(keyD, dValue);

            }
        }

        #endregion Scratch
        #region Image

        private void SetImageValues()
        {
            if (currentShape.Foreign == null)
                return;
            this.AddOrRewriteRecord(FormulaConst.Variables.ImgWidth, this.currentShape.Foreign.ImgWidth.Value);
            this.AddOrRewriteRecord(FormulaConst.Variables.ImgHeight, this.currentShape.Foreign.ImgHeight.Value);
            this.AddOrRewriteRecord(FormulaConst.Variables.ImgOffsetX, this.currentShape.Foreign.ImgOffsetX.Value);
            this.AddOrRewriteRecord(FormulaConst.Variables.ImgOffsetY, this.currentShape.Foreign.ImgOffsetY.Value);
        }
      

        #endregion Scratch
        #region Users

        private void SetUsersValues()
        {

            this.SetShapeUsersValues(FormulaConst.Variables.User, this.currentShape.Users);
            if (this.currentShape.MasterShape != null)
            {
                string format = this.GetMasterShapeKey(FormulaConst.Variables.User);
                if (this.currentShape.Users==null || this.currentShape.Users.Count == 0)
                {
                    format = FormulaConst.Variables.User;
                }
                if (this.currentShape.Users == null || this.currentShape.Users.Count == 0)
                {
                    this.SetShapeUsersValues(format, this.currentShape.MasterShape.Users);
                }
                else
                {
                    this.SetShapeUsersValues(format, this.currentShape.Users);
                }
            }

            if (this.currentShape.ParentShape != null && this.currentShape.ParentShape.MasterShape != null)
            {
                string parentFormat = this.GetMasterParentShapeKey(FormulaConst.Variables.User);
                if (this.currentShape.ParentShape.Users==null || this.currentShape.ParentShape.Users.Count == 0)
                {
                    this.SetShapeUsersValues(parentFormat, this.currentShape.ParentShape.MasterShape.Users);
                }
                else
                {
                    this.SetShapeUsersValues(parentFormat, this.currentShape.ParentShape.Users);
                }
           }

            if (this.currentShape.ParentShape != null )
            {
                AddShapeParentFormat(currentShape);
            }
        }
        private void AddShapeParentFormat(Shape shape)
        {
            if (shape.ParentShape != null)
            {
                string parentFormat = FormulaConst.Variables.Sheet + "." + shape.ParentShape.ID + "!" + FormulaConst.Variables.User;
                this.SetShapeUsersValues(parentFormat, shape.ParentShape.Users);
                AddShapeParentFormat(shape.ParentShape);
            }
        }

        private void SetShapeUsersValues(string format, UserCollection users)
        {
            if (users == null)
                return;
            foreach (User user in users)
            {
                string name = user.NameU;
                if (name.Length == 0)
                {
                    name = user.Name;
                }
                string key = format + "." + name +"."+ FormulaConst.Variables.Value;
                double value;
                if (MiscUtils.TryParse(user.Value.Val, out value))
                {
                    this.AddOrRewriteRecord(key, value);
                }
                else
                {
                    this.AddOrRewriteRecord(key, user.Value.Val);
                }

                key = format + "." + name; 
                if (MiscUtils.TryParse(user.Value.Val, out value))
                {
                    this.AddOrRewriteRecord(key, value);
                }
                else
                {
                    this.AddOrRewriteRecord(key, user.Value.Val);
                }
            }
        }

        #endregion Users

        #region Props

        private void SetPropsValues()
        {

            this.SetShapePropsValues(FormulaConst.Variables.Prop, this.currentShape.Props);
            if (this.currentShape.MasterShape != null)
            {
                string format = this.GetMasterShapeKey(FormulaConst.Variables.Prop);
                this.SetShapePropsValues(format, this.currentShape.Props);
            }

            if (this.currentShape.ParentShape != null && this.currentShape.ParentShape.MasterShape != null)
            {
                string parentFormat = this.GetMasterParentShapeKey(FormulaConst.Variables.Prop);
                this.SetShapePropsValues(parentFormat, this.currentShape.ParentShape.Props);
            }
        }

        private void SetShapePropsValues(string format, PropCollection props)
        {
            if (props == null)
                return;
            foreach (Prop prop in props)
            {
                string key = String.Format("{0}.{1}", format, prop.NameU);
                string keyValue = format + "." + prop.NameU + "." + "Value";
                string formatValue = format + "." + prop.NameU + "." + "Format";
                double value;
                if (MiscUtils.TryParse(prop.Value.Val, out value) 
                    && prop.Type.Value != TypePropValue.String
                    && prop.Type.Value != TypePropValue.VariableList
                    && prop.Type.Value != TypePropValue.FixedList)
                {
                    this.AddOrRewriteRecord(key, value);
                }
                else
                {
                    this.AddOrRewriteRecord(key, prop.Value.Val);
                    this.AddOrRewriteRecord(keyValue, prop.Value.Val);

                    this.AddOrRewriteRecord(formatValue, prop.Format.Value);
                }
            }
        }

        #endregion Props

        #region Controls

        private void SetControlsValues()
        {
            this.SetShapeControlsValues(FormulaConst.Variables.Controls, this.currentShape.Controls);
            if (this.currentShape.MasterShape != null)
            {
                string format = this.GetMasterShapeKey(FormulaConst.Variables.Controls);
                this.SetShapeControlsValues(format, this.currentShape.MasterShape.Controls);

                format = this.GetMasterShapeKey(FormulaConst.Variables.ControlsDefault);
                this.SetShapeControlsValues(format, this.currentShape.Controls);
            }
            if (this.currentShape.ParentShape != null &&this.currentShape.ParentShape.MasterShape != null)
            {
                string format = this.GetMasterParentShapeKey(FormulaConst.Variables.Controls);
                this.SetShapeControlsValues(format, this.currentShape.ParentShape.Controls);
                format = this.GetMasterParentShapeKey(FormulaConst.Variables.ControlsDefault);
                this.SetShapeControlsValues(format, this.currentShape.ParentShape.Controls);
            }

            if (this.currentShape.ParentShape != null )
            {
                AddShapeControlParentFormat(currentShape);
            }   
        }
        private void AddShapeControlParentFormat(Shape shape)
        {
            if (shape.ParentShape != null)
            {
                string parentFormat = FormulaConst.Variables.Sheet + "." + shape.ParentShape.ID + "!" + FormulaConst.Variables.Controls;
                this.SetShapeControlsValues(parentFormat, shape.ParentShape.Controls);
                AddShapeControlParentFormat(shape.ParentShape);
            }
        }

        private void SetShapeControlsValues(string format, ControlCollection controls)
        {
            if (controls == null)
                return;
            for (int i = 0; i < controls.Count; i++)
            {
                Control control = controls[i];
                string keyXDefault = String.Format("{0}{1}", format, (i + 1).ToString());
                string keyX = String.Format("{0}{1}.{2}", format, (i + 1).ToString(), FormulaConst.Variables.X);
                string keyY = String.Format("{0}{1}.{2}", format, (i + 1).ToString(), FormulaConst.Variables.Y);
                string keyXDyn = String.Format("{0}{1}.{2}", format, (i + 1).ToString(),DGConst.ControlConst.XDyn);
                string keyYDyn = String.Format("{0}{1}.{2}", format, (i + 1).ToString(), DGConst.ControlConst.YDyn);
                this.AddOrRewriteRecord(keyXDefault, control.X.Value);
                this.AddOrRewriteRecord(keyX, control.X.Value);
                this.AddOrRewriteRecord(keyXDyn, control.XDyn.Value);
                this.AddOrRewriteRecord(keyYDyn, control.YDyn.Value);

                this.AddOrRewriteRecord(format + control.Name, control.X.Value);
                this.AddOrRewriteRecord(format + control.Name +"."+ FormulaConst.Variables.X, control.X.Value);
                this.AddOrRewriteRecord(format + control.Name+"."+ FormulaConst.Variables.Y, control.Y.Value);
                
                this.AddOrRewriteRecord(format.Substring(0,format.Length-4) + control.Name, control.X.Value);
                this.AddOrRewriteRecord(keyY, control.Y.Value);

            }
        }

        #endregion Controls

        #region Geoms
        private void SetGeomsValues()
        {
            GeomCollection geoms = this.currentShape.Geoms;
            for (int k = 0; k < geoms.Count; k++)
            {
                Geom geom = geoms[k];
                for (int i = 0; i < geom.CoordinateCol.Count; i++)
                {
                    Coordinate coord = geom.CoordinateCol[i];
                    if (coord is MoveTo)
                    {
                        this.SetMoveToValues((coord as MoveTo),k + 1, i + 1);
                    }
                    else if (coord is RelMoveTo)
                    {
                        this.SetRelMoveToValues((coord as RelMoveTo), k + 1, i + 1);
                    }
                    else if (coord is LineTo)
                    {
                        this.SetLineToValues((coord as LineTo), k + 1, i + 1);
                    }
                    else if (coord is RelLineTo)
                    {
                        this.SetRelLineToValues((coord as RelLineTo), k + 1, i + 1);
                    }
                    else if (coord is EllipticalArcTo)
                    {
                        this.SetEllipticalArcToValues((coord as EllipticalArcTo), k + 1, i + 1);
                    }
                    else if (coord is ArcTo)
                    {
                        this.SetArcToValues((coord as ArcTo), k + 1, i + 1);
                    }
                    else if (coord is Ellipse)
                    {
                        this.SetEllipseValues((coord as Ellipse), k + 1, i + 1);
                    }
                }
            }
        }

        private void SetMoveToValues(MoveTo coord, int geomIndex, int rowIndex)
        {
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.X, geomIndex, rowIndex), 
                coord.X.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.Y, geomIndex, rowIndex), 
                coord.Y.Value);
        }

        private void SetRelMoveToValues(RelMoveTo coord, int geomIndex, int rowIndex)
        {
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.X, geomIndex, rowIndex),
                coord.X.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.Y, geomIndex, rowIndex),
                coord.Y.Value);
        }

        private void SetRelLineToValues(RelLineTo coord, int geomIndex, int rowIndex)
        {
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.X, geomIndex, rowIndex),
                coord.X.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.Y, geomIndex, rowIndex),
                coord.Y.Value);
        }

        private void SetLineToValues(LineTo coord, int geomIndex, int rowIndex)
        {
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.X, geomIndex, rowIndex),
                coord.X.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.Y, geomIndex, rowIndex),
                coord.Y.Value);
        }
        private void SetEllipseValues(Ellipse coord, int geomIndex, int rowIndex)
        {
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.X, geomIndex, rowIndex),
                coord.X.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.Y, geomIndex, rowIndex),
                coord.Y.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.A, geomIndex, rowIndex),
                coord.A.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.B, geomIndex, rowIndex),
                coord.B.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.C, geomIndex, rowIndex),
                coord.C.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.D, geomIndex, rowIndex),
                coord.D.Value);
        }
        private void SetEllipticalArcToValues(EllipticalArcTo coord, int geomIndex, int rowIndex)
        {
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.X, geomIndex, rowIndex),
                coord.X.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.Y, geomIndex, rowIndex),
                coord.Y.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.A, geomIndex, rowIndex),
                coord.A.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.B, geomIndex, rowIndex),
                coord.B.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.C, geomIndex, rowIndex),
                coord.C.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.D, geomIndex, rowIndex),
                coord.D.Value);
        }
        private void SetArcToValues(ArcTo coord, int geomIndex, int rowIndex)
        {
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.X, geomIndex, rowIndex),
                coord.X.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.Y, geomIndex, rowIndex),
                coord.Y.Value);
            this.AddOrRewriteRecord(GetGeometryKey(FormulaConst.Variables.A, geomIndex, rowIndex),
                coord.A.Value);
        }
        private string GetGeometryKey(string name, int geomIndex, int rowIndex)
        {
            return String.Format("{0}{1}.{2}{3}",
                FormulaConst.Variables.Geometry,
                geomIndex,
                name,
                rowIndex);
        }
        #endregion Geoms

        #region Paras
        private void SetParaValue(Para para)
        {
            string keyHa = String.Format("{0}.{1}", FormulaConst.Variables.Para, FormulaConst.Variables.HorzAlign);
            string keyIf = String.Format("{0}.{1}", FormulaConst.Variables.Para, FormulaConst.Variables.IndFirst);
            string keyIl = String.Format("{0}.{1}", FormulaConst.Variables.Para, FormulaConst.Variables.IndLeft);
            string keyFlag = String.Format("{0}.{1}", FormulaConst.Variables.Para, FormulaConst.Variables.Flags);


            this.AddOrRewriteRecord(keyHa, para.HorzAlign.Value);
            this.AddOrRewriteRecord(keyIf, para.IndFirst.Value);
            this.AddOrRewriteRecord(keyIl, para.IndFirst.Value);
            this.AddOrRewriteRecord(keyFlag, para.Flags.Value);

        }
        private void SetParasValues()
        {

            this.SetShapeParasValues(FormulaConst.Variables.Para, this.currentShape.Paras);
            if (this.currentShape.MasterShape != null)
            {
                string format = this.GetMasterShapeKey(FormulaConst.Variables.Para);
                this.SetShapeParasValues(FormulaConst.Variables.Para, this.currentShape.MasterShape.Paras);
            }
        }

        private void SetShapeParasValues(string format, ParaCollection paras)
        {
            if (paras == null)
                return;
            for (int i = 0; i < paras.Count; i++)
            {
                Para para = paras[i];
                string keyHa = String.Format("{0}.{1}", format, FormulaConst.Variables.HorzAlign);
                string keyIf = String.Format("{0}.{1}", format, FormulaConst.Variables.IndFirst);
                string keyIl = String.Format("{0}.{1}", format, FormulaConst.Variables.IndLeft);
                string keyFlag = String.Format("{0}.{1}", format, FormulaConst.Variables.Flags);


                this.AddOrRewriteRecord(keyHa, para.HorzAlign.Value);
                this.AddOrRewriteRecord(keyIf, para.IndFirst.Value);
                this.AddOrRewriteRecord(keyIl, para.IndFirst.Value);
                this.AddOrRewriteRecord(keyFlag, para.Flags.Value);
 
            }
        }

        #endregion Paras
        #endregion Private methods
    }
}
