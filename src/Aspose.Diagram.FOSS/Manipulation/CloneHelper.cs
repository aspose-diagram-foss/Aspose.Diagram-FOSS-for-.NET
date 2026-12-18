using System;
using System.Reflection;

namespace Aspose.Diagram.Manipulation
{
    /// <summary>
    /// Is used to create deep copy of different ICloneable objects. 
    /// </summary>
    internal class CloneHelper
    {
        /// <summary>
        /// Invokes a method Clone on the properties that implement ICloneable to create deep copy of the object.
        /// </summary>
        /// <param name="copy"></param>
        public static void CreateDeepCopy(object copy)
        {
            PropertyInfo[] properties = copy.GetType().GetProperties();
            foreach (PropertyInfo pinfo in properties)
            {
                object newprop = null;
                object prop = pinfo.GetValue(copy, null);
                if (prop is ICloneable)
                {
                    newprop = (prop as ICloneable).Clone();
                }
                if (newprop != null)
                {
                    pinfo.SetValue(copy, newprop, null);
                }
            }
        }

    }
}
