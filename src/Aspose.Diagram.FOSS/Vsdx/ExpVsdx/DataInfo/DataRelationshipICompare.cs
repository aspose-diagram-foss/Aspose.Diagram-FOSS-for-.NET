using System;
using System.Collections;

namespace Aspose.Diagram.OpenXML
{
    class DataRelationshipICompare : IComparer
    {
        int IComparer.Compare(Object obj1, Object obj2)
        {
            DataRelationship a1 = (DataRelationship)obj1;
            DataRelationship a2 = (DataRelationship)obj2;

            int a1Id = OpenXMLUtil.GetStringEndNumber(a1.Id);
            int a2Id = OpenXMLUtil.GetStringEndNumber(a2.Id);
            if (a1Id > a2Id)
                return 1;
            else if (a2Id > a1Id)
                return -1;
            else
                return 0;
        }
    }

}
