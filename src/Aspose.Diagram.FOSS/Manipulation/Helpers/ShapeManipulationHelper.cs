using System.Collections;
using Aspose.Diagram.Internal.Rendering;
using Aspose.Diagram.Pal;
using System;
using System.Text.RegularExpressions;

namespace Aspose.Diagram.Manipulation
{
    internal class ShapeManipulationHelper
    {
        private Shape mShape;


        #region Constructors
        private ShapeManipulationHelper() { }

        public ShapeManipulationHelper(Shape shape)
        {
            mShape = shape;
        }
        #endregion Constructors

        #region Public methods
        
        public static void AddRangeShape(double width, double height, Shape shape)
        {

            Geom geom = new Geom();
            MoveTo moveTo = new MoveTo(geom.Node);
            moveTo.X.Value = 0;
            moveTo.Y.Value = 0;

            LineTo ltTop = new LineTo(geom.Node);
            ltTop.X.Value = width;
            ltTop.Y.Value = 0;

            LineTo ltRight = new LineTo(geom.Node);
            ltRight.X.Value = width;
            ltRight.Y.Value = height;

            LineTo ltBotom = new LineTo(geom.Node);
            ltBotom.X.Value = 0;
            ltBotom.Y.Value = height;

            LineTo ltLeft = new LineTo(geom.Node);
            ltLeft.X.Value = 0;
            ltLeft.Y.Value = 0;
            geom.CoordinateCol.Add(moveTo);
            geom.CoordinateCol.Add(ltTop);
            geom.CoordinateCol.Add(ltRight);
            geom.CoordinateCol.Add(ltBotom);
            geom.CoordinateCol.Add(ltLeft);

            shape.Geoms.Add(geom);
        }
        
        public void RecalculateConnections(Shape shape, VariablesKeeper variables)
        {
            FormulasParser parser = new FormulasParser(variables);
            if ((shape.Connections == null || shape.Connections.Count == 0) 
                && shape.MasterShape != null && shape.MasterShape.Connections!=null && shape.MasterShape.Connections.Count > 0)
            {
                foreach (Connection co in shape.MasterShape.Connections)
                {
                    Connection newCo = new Connection(shape.Node);
                    if (!co.X.Ufe.IsDefault)
                    {
                        newCo.X.Value = parser.Parse(co.X.Ufe, co.X.Value);
                        if (newCo.X.Value != co.X.Value)
                        {
                            FormulasHelper.SetInheritedFormulas(newCo.X);
                        }
                    }
                    if (!co.Y.Ufe.IsDefault)
                    {
                        newCo.Y.Value = parser.Parse(co.Y.Ufe, co.Y.Value);
                        if (newCo.Y.Value != co.Y.Value)
                        {
                            FormulasHelper.SetInheritedFormulas(newCo.Y);
                        }
                    }
                    shape.Connections.Add(newCo);
                }
            }
            Connection masterC = null;
            if (shape.Connections != null)
            {
                foreach (Connection c in shape.Connections)
                {
                    if (shape.MasterShape != null && shape.MasterShape.Connections != null)
                    {
                        masterC = shape.MasterShape.Connections.GetConnection(c.IX);
                    }
                    if (!c.X.Ufe.IsDefault)
                    {
                        c.X.Value = parser.Parse(c.X.Ufe, c.X.Value);
                    }
                    else if (c.Y.Ufe.F == FormulaConst.Inh && shape.MasterShape != null)
                    {
                        if (masterC != null)
                        {
                            c.X.Value = parser.Parse(masterC.X.Ufe, c.X.Value);
                        }
                    }

                    if (!c.Y.Ufe.IsDefault)
                    {
                        c.Y.Value = parser.Parse(c.Y.Ufe, c.Y.Value);
                    }
                    else if (c.Y.Ufe.F == FormulaConst.Inh && shape.MasterShape != null)
                    {
                        if (masterC != null)
                        {
                            c.Y.Value = parser.Parse(masterC.Y.Ufe, c.Y.Value);
                        }
                    }

                }
            }
        }
        public void RecalculateUsers(Shape shape, VariablesKeeper variables)
        {
            FormulasParser parser = new FormulasParser(variables);
            if (shape.MasterShape != null && (shape.Users==null || shape.Users.Count == 0))
            {
                if (shape.MasterShape.Users != null)
                {
                    foreach (User user in shape.MasterShape.Users)
                    {
                        if (!user.Value.Ufev.IsDefault && MiscUtils.IsNumber(user.Value.Val) && user.Value.Ufev.Unit != MeasureConst.COLOR)
                        {
                            user.Value.Val = MiscUtils.DoubleToString(parser.Parse(user.Value.Ufev, MiscUtils.ParseDouble(user.Value.Val)));
                            FormulasHelper.SetInheritedFormulas(user.Value);
                        }
                    }
                }
            }
            else
            {
                if (shape.Users != null)
                {
                    foreach (User user in shape.Users)
                    {
                        if (!user.Value.Ufev.IsDefault)
                        {
                            if (MiscUtils.IsNumber(user.Value.Val))
                            {
                                if (user.Value.Ufev.F == "Inh" && shape.MasterShape != null)
                                {
                                    User mUser = shape.MasterShape.Users.GetUserByName(user.Name);
                                    if (mUser != null)
                                        user.Value.Val = MiscUtils.DoubleToString(parser.Parse(mUser.Value.Ufev, MiscUtils.ParseDouble(user.Value.Val)));
                                }
                                else
                                {
                                    user.Value.Val = MiscUtils.DoubleToString(parser.Parse(user.Value.Ufev, MiscUtils.ParseDouble(user.Value.Val)));
                                }
                            }
                            else
                            {
                                if (user.Value.Ufev.F == "Inh")
                                {
                                    //already updated before
                                    continue;
                                }
                                string str = parser.ParseString(shape, user.Value.Ufev);
                                if (str.Length > 0)
                                {
                                    user.Value.Val = str;
                                }
                                else
                                {
                                    user.Value.Val = MiscUtils.DoubleToString(parser.Parse(user.Value.Ufev, 0));
                                }
                            }
                        }
                        else
                        {
                            if (user.Value.Ufev.F == "Inh" && shape.MasterShape != null)
                            {
                                User mUser = shape.MasterShape.Users.GetUserByName(user.Name);
                                if (mUser != null)
                                    user.Value.Val = MiscUtils.DoubleToString(parser.Parse(mUser.Value.Ufev, MiscUtils.ParseDouble(user.Value.Val)));
                            }
                        }
                    }
                }  
            }
            variables.Update();
        }

        
        public void RecalculateControls(Shape shape, VariablesKeeper variables)
        {
            FormulasParser parser = new FormulasParser(variables);

            if ((shape.Controls ==null || shape.Controls.Count == 0)
                && shape.MasterShape != null && shape.MasterShape.Controls!=null && shape.MasterShape.Controls.Count > 0)
            {
                foreach (Control co in shape.MasterShape.Controls)
                {
                    Control newCo = new Control(shape.Node);
                    if (!co.X.Ufe.IsDefault)
                    {
                        newCo.X.Value = parser.Parse(co.X.Ufe, co.X.Value);
                        if (newCo.X.Value != co.X.Value)
                        {
                            FormulasHelper.SetInheritedFormulas(newCo.X);
                        }
                    }
                    if (!co.Y.Ufe.IsDefault)
                    {
                        newCo.Y.Value = parser.Parse(co.Y.Ufe, co.Y.Value);
                        if (newCo.Y.Value != co.Y.Value)
                        {
                            FormulasHelper.SetInheritedFormulas(newCo.Y);
                        }
                    }
                    if (!co.XDyn.Ufe.IsDefault)
                    {
                        newCo.XDyn.Value = parser.Parse(co.XDyn.Ufe, co.XDyn.Value);
                        if (newCo.XDyn.Value != co.XDyn.Value)
                        {
                            FormulasHelper.SetInheritedFormulas(newCo.XDyn);
                        }
                    }
                    if (!co.YDyn.Ufe.IsDefault)
                    {
                        newCo.YDyn.Value = parser.Parse(co.YDyn.Ufe, co.YDyn.Value);
                        if (newCo.YDyn.Value != co.YDyn.Value)
                        {
                            FormulasHelper.SetInheritedFormulas(newCo.YDyn);
                        }
                    }
                    if (!co.XCon.Ufe.IsDefault)
                    {
                        newCo.XCon.Value = (ConValue) parser.Parse(co.XCon.Ufe,(int) co.XCon.Value);
                        if (newCo.XCon.Value != co.XCon.Value)
                        {
                            FormulasHelper.SetInheritedFormulas(newCo.XCon);
                        }
                    }

                    if (!co.YCon.Ufe.IsDefault)
                    {
                        newCo.YCon.Value = (ConValue) parser.Parse(co.YCon.Ufe,(int) co.YCon.Value);
                        if (newCo.YCon.Value != co.YCon.Value)
                        {
                            FormulasHelper.SetInheritedFormulas(newCo.YCon);
                        }
                    }

                    shape.Controls.Add(newCo);
                }
            }
            if (shape.Controls != null)
            {
                foreach (Control ctrl in shape.Controls)
                {
                    if (!ctrl.X.Ufe.IsDefault)
                    {
                        ctrl.X.Value = parser.Parse(ctrl.X.Ufe, ctrl.X.Value);
                    }
                    if (!ctrl.Y.Ufe.IsDefault)
                    {
                        ctrl.Y.Value = parser.Parse(ctrl.Y.Ufe, ctrl.Y.Value);
                    }
                    if (!ctrl.XDyn.Ufe.IsDefault)
                    {
                        ctrl.XDyn.Value = parser.Parse(ctrl.XDyn.Ufe, ctrl.XDyn.Value);
                    }
                    if (!ctrl.YDyn.Ufe.IsDefault)
                    {
                        ctrl.YDyn.Value = parser.Parse(ctrl.YDyn.Ufe, ctrl.YDyn.Value);
                    }
                }
            }
            variables.Update();
            
        }

        
        public void RecalculateGeomCoordinates(Shape shape, VariablesKeeper variables)
        {
            if (mShape.MasterShape != null)           
            {
                if (GeomsHelper.HasMasterFormula(shape) && !(shape.Type == TypeValue.Group && shape.Master!=null && shape.Master.Shapes.Count >1))
                {
                    if(shape.Geoms != null)
                        shape.Geoms.Clear();
                    GeomsHelper.CreateShapeGeomsF(shape, variables,true);
                }
                else
                {
                    if(shape.OneD && shape.IsConnector())
                    {
                        foreach (Geom itemGeom in shape.Geoms)
                        {
                            GeomsHelper.RecalculateGeomConnector(shape, itemGeom);
                        }
                    }
                }
            }
            else
            {
                if (shape.Geoms != null)
                {
                    foreach (Geom itemGeom in shape.Geoms)
                    {
                        variables.AddShapeRecords(shape);
                        GeomsHelper.RecalculateGeomCoordinatesValues(shape, itemGeom, variables);
                    }
                }
            }
            variables.AddShapeRecords(mShape);
            if (shape.Shapes != null)
            {
                foreach (Shape childShape in shape.Shapes)
                {
                    variables.AddShapeRecords(childShape);

                    variables.AddShapeRecords(childShape);
                    this.RecalculateGeomCoordinates(childShape, variables);
                }
            }
        }

        public ShapeCollection GetParentCollection()
        {
            ShapeCollection.ShapeCollectionNode shapeCollectionNode =
               (ShapeCollection.ShapeCollectionNode)mShape.Node.Parent;
            return (ShapeCollection)shapeCollectionNode.Obj;
        }

        public long[] ConnectedShapes(ConnectedShapesFlags flag,
            string categoryFilter)
        {
          if (mShape.OneD)
          {
            Except.DiagramException(Resource.GetString("1dshapeerr"));
          }
          Page parentPage = this.GetParentPage();
          if (parentPage != null)
          {
            return this.GetConnectedIds(parentPage, flag, categoryFilter);
          }
          else
          {
            return null;
          }
        }

        public long[] GluedShapes(GluedShapesFlags flag,
            string categoryFilter, Shape otherShape)
        {
            Page parentPage = this.GetParentPage();
          if (parentPage != null)
          {
            return this.GetGluedIds(parentPage, flag, categoryFilter, otherShape);
          }
          else
          {
            return null;
          }
        }

        public long[] DependsOnShapes(Shape shape)
        {
            Page parentPage = this.GetParentPage();
            if (parentPage != null)
            {
                return this.GetDependsOnIds(parentPage,shape);
            }
            else
            {
                return null;
            }
        }

        public RelationShapeCollection GetRelationMap(Shape shape)
        {
            string formula = shape.Layout.Relationships.Ufe.F;
            RelationShapeCollection rss = new RelationShapeCollection();
            RelationShape rs = new RelationShape();
            RelationFlag flag = RelationFlag.Undefined;
            int index = formula.IndexOf("DEPENDSON");
            Page parentPage = shape.Page;
            if (parentPage == null)
            {
                return null;
            }

            if (index != -1)
            {

                string[] list = formula.Split(new string[] { "DEPENDSON" }, new StringSplitOptions());
                foreach (string str in list)
                {
                    if (str.IndexOf('.') != -1)
                    {
                        string[] numList = str.Split(',');
                        foreach (string num in numList)
                        {
                            string number = num.Trim('(');
                            if (MiscUtils.IsNumber(number))
                            {
                                flag = (RelationFlag)PalFormatter.ParseInt(number);
                            }
                            else
                            {
                                int numIndex = number.IndexOf("Sheet.");
                                int markIndex = number.IndexOf("!");
                                if (numIndex != -1 && markIndex != -1)
                                {
                                    string s = number.Substring(numIndex + 6, markIndex - 6);
                                    if (MiscUtils.IsNumber(s))
                                    {
                                        int id = PalFormatter.ParseInt(s);
                                        rs.Shape = parentPage.Shapes.GetShape(id);
                                        rs.Flag = flag;
                                        rss.Add(rs);
                                        rs = new RelationShape();
                                    }

                                }
                                else if (markIndex != -1)
                                {
                                    string name = number.Substring(0, markIndex).Trim('\'');
                                    Shape sh = parentPage.Shapes.GetShapeIncludingChild(name);
                                    if(sh != null)
                                    {
                                        rs.Shape = sh;
                                        rs.Flag = flag;
                                        rss.Add(rs);
                                        rs = new RelationShape();
                                    }
                                }
                            }

                        }
                    }
                    else if (str.IndexOf('!') != -1)
                    {
                        string[] numList = str.Split(',');
                        foreach (string num in numList)
                        {
                            string number = num.Trim('(');
                            if (MiscUtils.IsNumber(number))
                            {
                                flag = (RelationFlag)PalFormatter.ParseInt(number);
                            }
                            else
                            {
                                int markIndex = number.IndexOf("!");
                                if (markIndex != -1)
                                {
                                    string s = number.Substring(0, markIndex);
                                    rs.Shape = parentPage.Shapes.GetShape(s);
                                    rs.Flag = flag;
                                    rss.Add(rs);
                                    rs = new RelationShape();
                                }
                            }
                        }
                    }
                    else
                    {
                        continue;
                    }
                }

                return rss;
            }
            else
            {
                return null;
            }
        }

        public RelationFlag GetRelationFlag(Shape sh,Shape shape)
        {
            string formula = sh.Layout.Relationships.Ufe.F;
            RelationFlag flag = RelationFlag.Undefined;
            if (shape == null)
            {
                return flag;
            }
            int index = formula.IndexOf("DEPENDSON");

            if (index != -1)
            {

                string[] list = formula.Split(new string[]{ "DEPENDSON" },new StringSplitOptions());
                foreach (string str in list)
                {
                    if (str.IndexOf('.') != -1)
                    {
                        string[] numList = str.Split(',');
                        foreach (string num in numList)
                        {
                            string number = num.Trim('(');
                            if (MiscUtils.IsNumber(number))
                            {
                                flag = (RelationFlag)PalFormatter.ParseInt(number);
                            }
                            else
                            {
                                int numIndex = number.IndexOf("Sheet.");
                                int markIndex = number.IndexOf("!");
                                if (numIndex != -1 && markIndex != -1)
                                {
                                    string s = number.Substring(numIndex+6, markIndex-6);
                                    if (MiscUtils.IsNumber(s))
                                    {
                                        int id = PalFormatter.ParseInt(s);
                                        if (shape.ID == id)
                                        {
                                            return flag;
                                        }
                                    }

                                }
                            }

                        }
                    }
                    else
                    {
                        continue;
                    }
                }

                return RelationFlag.Undefined;
            }
            else
            {
                return RelationFlag.Undefined;
            }
        }


        public void SetFontNames(Diagram diagram,Char ch)
        {
            if (diagram.Fonts.GetFont(ch.Font.Value) != null)
            {
                ch.FontName.Value = diagram.Fonts.GetFont(ch.Font.Value).Name;
            }
            if (diagram.Fonts.GetFont(ch.AsianFont.Value) != null)
            {
                ch.AsianFontName.Value = diagram.Fonts.GetFont(ch.AsianFont.Value).Name;
            }
            if (diagram.Fonts.GetFont(ch.ComplexScriptFont.Value) != null)
            {
                ch.ComplexScriptFontName.Value = diagram.Fonts.GetFont(ch.ComplexScriptFont.Value).Name;
            }
        }
        public static void CombineMasterAndParentShapeName(Shape shape)
        {
            string shapeId = MiscUtils.LongToString(shape.ID);
            if (shape.Master == null)
            {
                if (shape.Name.Length == 0)
                {
                    shape.Name = "Sheet." + shapeId;
                }

                if (shape.NameU.Length == 0)
                {
                    shape.NameU = "Sheet." + shapeId;
                }
                return;
            }

            if (shape.Name.Length > 0 
                || shape.NameU.Length >0)
            {
                return;
            }

            string masterName = shape.Master.Name;
            string masterNameU = shape.Master.NameU;
            string parentName = (shape.ParentShape != null && shape.ParentShape.Master != null) ? shape.ParentShape.Name : "";
            string parentNameU = (shape.ParentShape != null && shape.ParentShape.Master != null) ? shape.ParentShape.NameU : "";
            int indexName = masterName.IndexOf(".");
            int indexNameU = masterNameU.IndexOf(".");

            int indexParentName = parentName.IndexOf(".");
            int indexParentNameU = parentNameU.IndexOf(".");

            if (indexName != -1)
            {
                masterName = masterName.Substring(0, indexName);
            }
            if (indexNameU != -1)
            {
                masterNameU = masterNameU.Substring(0, indexNameU);
            }

            if (parentName.Length > 0)
            {
                if (shape.ParentShape != null && (parentName == "Sheet." + shape.ParentShape.ID) && shape.MasterShape != null)
                {
                    shape.Name = shape.MasterShape.Name;
                }
                else
                {
                    shape.Name = "Sheet." + shapeId;
                }
            }
            else
            {
                if (masterName.Length > 0)
                {

                    shape.Name = masterName + "." + shapeId;
                   
                }
                else
                {
                    shape.Name = "Sheet." + shapeId;
                }
            }

            if (parentNameU.Length > 0)
            {
                if (shape.ParentShape != null && (parentNameU == "Sheet." + shape.ParentShape.ID) && shape.MasterShape != null)
                {
                    shape.NameU = shape.MasterShape.NameU;
                }
                else
                {
                    shape.NameU = "Sheet." + shapeId;
                }
            }
            else
            {
                if (masterNameU.Length > 0)
                {
                    if (indexNameU == -1)
                    {
                        shape.NameU = shape.Master.NameU;
                    }
                    else
                    {
                        shape.NameU = masterNameU + "." + shapeId;
                    }
                }
                else
                {
                    shape.NameU = "Sheet." + shapeId;
                }
            }
        }

        #endregion Public methods

        #region Private methods

        #region Redraw connectors

        #endregion Redraw connectors

        #region ConnecterRule
        
       

        #endregion ConnecterRule

        #region Connected shapes

        private long[] GetConnectedIds(Page page, ConnectedShapesFlags flag,
            string categoryFilter)
        {
            switch (flag)
            {
                case ConnectedShapesFlags.ConnectedShapesIncomingNodes:
                    return this.GetConnectedIncomingIds(page, flag,categoryFilter);
                case ConnectedShapesFlags.ConnectedShapesOutgoingNodes:
                    return this.GetConnectedOutgoingIds(page,flag, categoryFilter);
                default:
                    return this.GetConnectedAllIds(page, categoryFilter);
            }
        }

        private long[] GetConnectedIncomingIds(Page page, ConnectedShapesFlags flag,string categoryFilter)
        {
            ArrayList ids = new ArrayList();
            for (int i = 0; i < page.Connects.Count; i ++)
            {
               Shape s = page.Shapes.GetShape(page.Connects[i].FromSheet);
               if (flag == ConnectedShapesFlags.ConnectedShapesIncomingNodes
                && ((page.Connects[i].FromCell != "BeginX" && (s != null&& s.Line!= null && (s.Line.BeginArrow.Value <= 0|| s.Line.EndArrow.Value >0)))
                || (page.Connects[i].FromCell != "EndX" && (s != null && s.Line != null && s.Line.BeginArrow.Value > 0 && s.Line.EndArrow.Value <= 0))))

                {
                    for (int j = 0; j < page.Connects.Count; j++)
                    {
                        if (i != j)
                        {
                            this.AddIdIfNeed(page, categoryFilter, ids, i, j);
                        
                        }
                    }
                }
            }
            return ArrayUtil.ArrayListToLongArray(ids);
        }

        private long[] GetConnectedOutgoingIds(Page page,ConnectedShapesFlags flag, string categoryFilter)
        {
            ArrayList ids = new ArrayList();
            for (int i = 0; i < page.Connects.Count; i++)
            {
                Shape s = page.Shapes.GetShape(page.Connects[i].FromSheet);
                if (flag == ConnectedShapesFlags.ConnectedShapesOutgoingNodes
                && ((page.Connects[i].FromCell != "EndX" && (s != null && s.Line!=null &&(s.Line.BeginArrow.Value <= 0||s.Line.EndArrow.Value >0)))
                 || (page.Connects[i].FromCell != "BeginX" && (s != null && s.Line != null && s.Line.BeginArrow.Value > 0 && s.Line.EndArrow.Value <=0))))

                {

                    for (int j = 0; j < page.Connects.Count; j++)
                    {
                        if (i != j)
                        {
                            this.AddIdIfNeed(page, categoryFilter, ids, i, j);

                        }
                    }
                }
            }
            return ArrayUtil.ArrayListToLongArray(ids);
        }

        private void AddIdIfNeed(Page page, string categoryFilter, 
            ArrayList ids, int currentConnect,int targetConnect)
        {
            if ((page.Connects[currentConnect].ToSheet == mShape.ID)
                && (page.Connects.IsExist(targetConnect))
                && (page.Connects[currentConnect].FromSheet == page.Connects[targetConnect].FromSheet)
                )
            {
                if (categoryFilter == null || categoryFilter.Length == 0)
                {
                    ids.Add((long)page.Connects[targetConnect].ToSheet);
                }
                else
                {
                    Shape connectedShape = page.Shapes.FindShape(page.Connects[targetConnect].ToSheet);
                    this.AddShapeIdIfCategoryIsMatched(connectedShape, categoryFilter, ids);
                }
            }
        }

        private long[] GetConnectedAllIds(Page page, string categoryFilter)
        {
            ArrayList ids = new ArrayList();
            for (int i = 0; i < page.Connects.Count; i++)
            {
                this.AddIdIfNeed(page, categoryFilter, ids, i, i - 1);
                this.AddIdIfNeed(page, categoryFilter, ids, i, i + 1);
            }

            return ArrayUtil.ArrayListToLongArray(ids);
        }

        private void AddShapeIdIfCategoryIsMatched(Shape connectedShape,
            string categoryFilter, ArrayList ids)
        {
            if ((connectedShape != null) &&
                IsMatchTheSpecifiedCategory(categoryFilter, connectedShape))
            {
                ids.Add(connectedShape.ID);
            }
        }

        private bool IsMatchTheSpecifiedCategory(string categoryFilter,
            Shape shape)
        {
            User user = shape.Users.GetUserByName("msvShapeCategories");
          if (user == null)
          {
            return false;
          }
          string[] categories = user.Value.Val.Split(';');
            foreach (string item in categories)
            {
                if (categoryFilter == item)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion Connected shapes

        #region Glued shapes

        private long[] GetGluedIds(Page page, GluedShapesFlags flag,
            string categoryFilter, Shape otherShape)
        {
            ArrayList iDs = null;
            switch (flag)
            {
                case GluedShapesFlags.GluedShapesAll1D:
                case GluedShapesFlags.GluedShapesIncoming1D:
                case GluedShapesFlags.GluedShapesOutgoing1D:
                    iDs = this.GetGlued1DIds(page, flag, categoryFilter);
                    break;
                case GluedShapesFlags.GluedShapesAll2D:
                case GluedShapesFlags.GluedShapesIncoming2D:
                case GluedShapesFlags.GluedShapesOutgoing2D:
                    iDs = this.GetGlued2DIds(page, flag, categoryFilter);
                    break;
            }
            if ((otherShape == null) || (iDs.Count == 0))
            {
                return ArrayUtil.ArrayListToLongArray(iDs);
            }
            else
            {
                long[] arrIDs = ArrayUtil.ArrayListToLongArray(iDs);
                long[] arrGluedIDsToOtherShape = otherShape.OneD ?
                    otherShape.GluedShapes(GluedShapesFlags.GluedShapesAll2D, null, null)
                    : otherShape.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);
                return this.Intersect(arrIDs, arrGluedIDsToOtherShape);
            }
        }

        private long[] Intersect(long[] arr1, long[] arr2)
        {
            ArrayList result = new ArrayList();
            foreach (long itemArr1 in arr1)
            {
                foreach (long itemArr2 in arr2)
                {
                    if (itemArr1 == itemArr2)
                        result.Add(itemArr1);
                }
            }
            return ArrayUtil.ArrayListToLongArray(result);
        }

        private ArrayList GetGlued1DIds(Page page, GluedShapesFlags flag, string categoryFilter)
        {
            ArrayList iDs = new ArrayList();
            if (mShape.OneD)
                return iDs;
            for (int i = 0; i < page.Connects.Count; i ++)
            {
                if (page.Connects[i].ToSheet == mShape.ID)
                {
                    if(flag == GluedShapesFlags.GluedShapesIncoming1D
                        && page.Connects[i].FromCell != "EndX")
                        continue;
                    if (flag == GluedShapesFlags.GluedShapesOutgoing1D
                        && page.Connects[i].FromCell != "BeginX")
                        continue;


                    if (categoryFilter == null || categoryFilter.Length == 0)
                    {
                        iDs.Add((long)page.Connects[i].FromSheet);
                    }
                    else
                    {
                        Shape connectedShape = page.Shapes.FindShape(page.Connects[i].FromSheet);
                        this.AddShapeIdIfCategoryIsMatched(connectedShape, categoryFilter, iDs);
                    }
                }
            }
            return iDs;
        }

        private ArrayList GetGlued2DIds(Page page, GluedShapesFlags flag, string categoryFilter)
        {
            ArrayList iDs = new ArrayList();
            if (!mShape.OneD)
                return iDs;
            for (int i = 0; i < page.Connects.Count; i++)
            {
                if (flag == GluedShapesFlags.GluedShapesIncoming2D
                    && page.Connects[i].FromCell != "BeginX")
                    continue;
                if (flag == GluedShapesFlags.GluedShapesOutgoing2D
                    && page.Connects[i].FromCell != "EndX")
                    continue;
                if (page.Connects[i].FromSheet == mShape.ID)
                {
                    if (categoryFilter == null || categoryFilter.Length == 0)
                    {
                        iDs.Add((long)page.Connects[i].ToSheet);
                    }
                    else
                    {
                        Shape connectedShape = page.Shapes.FindShape(page.Connects[i].ToSheet);
                        this.AddShapeIdIfCategoryIsMatched(connectedShape, categoryFilter, iDs);
                    }
                }
            }
            return iDs;
        }
        #endregion Glued shapes

        #region Find last shape

        internal static Shape GetLastShape(Shape shape)
        {
            if (shape.Type == TypeValue.Group)
            {
                if (shape.Shapes.Count > 0)
                {
                    Shape child = shape.Shapes[shape.Shapes.Count - 1];
                    if (child.Type == TypeValue.Group)
                    {
                        return GetLastShape(child);
                    }
                    else
                    {
                        return child;
                    }
                }
                
            }
            return shape;
        }
        #endregion Find last shape

        #region DependsOn shapes

        private long[] GetDependsOnIds(Page page,Shape shape)
        {
            ArrayList iDs = new ArrayList();

            foreach (Shape sh in page.Shapes)
            {
                if (sh.Layout == null)
                {
                    continue;
                }
                int index = sh.Layout.Relationships.Ufe.F.IndexOf("DEPENDSON");
                if (index != -1)
                {
                    var regex = new Regex(
                           @"(?i)\b(?:(?:Sheet\.(\d+))|([A-Za-z_][A-Za-z0-9_]*))!SheetRef\b",
                           RegexOptions.Compiled
                       );

                    foreach (Match m in regex.Matches(sh.Layout.Relationships.Ufe.F))
                    {
                        if (m.Groups[1].Success)
                        {
                            double shapeid = PalFormatter.ParseDouble(m.Groups[1].Value);
                            if (shape.ID == shapeid)
                            {
                                iDs.Add(sh.ID);
                            }
                        }
                        else if (m.Groups[2].Success)
                        {
                            string shapeName = m.Groups[2].Value;

                            if (shape.NameU == shapeName || shape.Name == shapeName)
                            {
                                iDs.Add(sh.ID);
                            }
                        }
                    }
                        

                }
            }
            return ArrayUtil.ArrayListToLongArray(iDs);
           
        }
       
        public static string ReplaceSheetIDWithName(Shape shape, string formula)
        {
            if(shape.Page ==null)
            {
                return formula;
            }
            var pattern = @"Sheet\.(\d+)";
            var matches = Regex.Matches(formula, pattern, RegexOptions.Compiled);

            foreach (Match match in matches)
            {
                if (match.Success)
                {
                    string sheetID = match.Groups[1].Value;
                    int id = PalFormatter.ParseInt(sheetID);

                    try
                    {
                        Shape targetShape = shape.Page.Shapes.GetShapeIncludingChild(id);

                        if (targetShape != null)
                        {
                            string shapeName = targetShape.Name;
                            formula = formula.Replace("Sheet." + sheetID + "!", shapeName + "!");

                        }
                    }
                    catch
                    {
                    }
                }
            }

            return formula;
        }


        #endregion DependsOn shapes

        #region Parent objects

        private Page GetParentPage()
        {
            Page page = null;
            Node parentNode = this.GetParentNode();
            if (parentNode is Master.MasterNode)
                Except.DiagramException(Resource.GetString("partofmastererr"));
            else if (parentNode is Page.PageNode)
                page = (Page)((Page.PageNode)parentNode).Obj;
            return page;
        }

        private Node GetParentNode()
        {
            Node node = mShape.Node.Parent;
            while (node != null)
            {
                if ((node is Master.MasterNode) || (node is Page.PageNode))
                    return node;
                node = node.Parent;
            }
            return node;
        }

        #endregion Parent objects



        #endregion Private methods
    }
}
