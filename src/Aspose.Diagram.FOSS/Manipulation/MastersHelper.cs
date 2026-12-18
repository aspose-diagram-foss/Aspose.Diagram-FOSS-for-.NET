namespace Aspose.Diagram.Manipulation
{
    /// <summary>
    /// This class adds the master and related styles in the diagram.
    /// </summary>
    internal class MastersHelper
    {
        public static int AddMaster(Diagram diagram,Master master)
        {
            int lineID = AddStyleIfNeedRecursively(diagram, master.PageSheet.LineStyle);
            master.PageSheet.LineStyle.ID = lineID == -1 ? 0 : lineID;
            int fillID = AddStyleIfNeedRecursively(diagram, master.PageSheet.FillStyle);
            master.PageSheet.FillStyle.ID = fillID == -1 ? 0 : fillID;
            int textID = AddStyleIfNeedRecursively(diagram, master.PageSheet.TextStyle);
            master.PageSheet.TextStyle.ID = textID == -1 ? 0 : textID;
            AddShapesStyle(diagram, master.Shapes);
            master.RelId = "rId" + (diagram.Masters.GetMaxRelID()+1);
            int id = diagram.Masters.Add(master);
            return id;
        }

        private static void AddShapesStyle(Diagram diagram, 
            ShapeCollection shapes)
        {
            foreach (Shape itemShape in shapes)
            {
                if (itemShape.Shapes!=null && itemShape.Shapes.Count > 0)
                    AddShapesStyle(diagram, itemShape.Shapes);
                itemShape.LineStyle.LineStyle_ = 
                    AddStyleIfNeedRecursively(diagram, itemShape.LineStyle);
                itemShape.FillStyle.FillStyle_ = 
                    AddStyleIfNeedRecursively(diagram, itemShape.FillStyle);
                itemShape.TextStyle.TextStyle_ = 
                    AddStyleIfNeedRecursively(diagram, itemShape.TextStyle);
            }
        }

        private static int AddStyleIfNeedRecursively(Diagram diagram,
            StyleSheet style)
        {
            if (style != null)
            {
                int styleID = -1;
                if (!diagram.StyleSheets.Contains(style)
                    && !diagram.StyleSheets.ContainsNameU(style.NameU)
                    && !diagram.StyleSheets.ContainsName(style.Name))
                {
                    if (diagram.StyleSheets.ContainsID(style.ID))
                    {
                        style.ID = diagram.StyleSheets.Count +1;
                    }
                    styleID = diagram.StyleSheets.Add(style);
   
                }
                else
                {
                    styleID = diagram.StyleSheets.GetEqualStyleID(style);
                }
                style.LineStyle_ = AddStyleIfNeedRecursively(diagram, style.LineStyle);
                if (style.LineStyle != null)
                    style.LineStyle.LineStyle_ = AddStyleIfNeedRecursively(diagram, style.LineStyle);
                style.FillStyle_ = AddStyleIfNeedRecursively(diagram, style.FillStyle);
                if (style.FillStyle != null)
                    style.FillStyle.FillStyle_ = AddStyleIfNeedRecursively(diagram, style.FillStyle);
                style.TextStyle_ = AddStyleIfNeedRecursively(diagram, style.TextStyle);
                if (style.TextStyle != null)
                    style.TextStyle.TextStyle_ = AddStyleIfNeedRecursively(diagram, style.TextStyle);
                return styleID;
            }
            else
            {
                return -1;
            }
        }

        internal static void AddStyleIfNeed(Diagram diagram, Master master)
       {
           if (master.Node.Parent == null)
           {
               return;
           }
            Diagram.DiagramNode diagramNode =(Diagram.DiagramNode)master.Node.Parent.Parent;
            Diagram src = (Diagram) diagramNode.Obj;
            Diagram dest = diagram;
            if ( dest!= src)
		    {
		          if (src.StyleSheets.Count > dest.StyleSheets.Count)
		          {
		            for(int i= dest.StyleSheets.Count; i<src.StyleSheets.Count;i++)
		            {
		              StyleSheet style = src.StyleSheets[i];
                      if(!dest.StyleSheets.ContainsID(style.ID)
                          &&  !dest.StyleSheets.ContainsNameU(style.NameU))
                      {
		                  dest.StyleSheets.Add(style);
                      }
		            }
		          }
		    }
      }
    }
}
