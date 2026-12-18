using System;
using System.Reflection;

namespace Aspose.Diagram.Manipulation
{
    /// <summary>
    /// Is used for fill F property different values.
    /// </summary>
    internal class FormulasHelper
    {

        /// <summary>
        /// Sets F property in obj and all child objects into String Empty.
        /// </summary>
        /// <param name="obj"></param>
        public static void SetEmptyFormulas(object obj)
        {
            RewriteFormulas(obj, String.Empty);
        }

        /// <summary>
        /// Sets F property in obj and all child objects into String Empty.
        /// </summary>
        /// <param name="obj"></param>
        public static void SetInheritedFormulas(object obj)
        {
            RewriteFormulas(obj, FormulaConst.Inh);
        }

        /// <summary>
        /// Replaces value of F property in obj and all child objects.
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="newValue"></param>
        public static void RewriteFormulas(object obj, string newValue)
        {
            if (obj == null)
                return;
            if ((obj is Node) || (obj is Diagram))
            {
                return;
            }
            PropertyInfo[] properties = obj.GetType().GetProperties();
            foreach (PropertyInfo pinfo in properties)
            {
                if (pinfo.GetIndexParameters().Length > 0)
                    continue;//workaround to exclude work around Char type
                Type type = pinfo.PropertyType;
                PropertyInfo[] innerprops = type.GetProperties();
                object value = pinfo.GetValue(obj, null);

                if (innerprops.Length > 0)
                    RewriteFormulas(value, newValue);

                if (pinfo.Name == "F")
                {
                    pinfo.SetValue(obj, newValue, null);
                }
            }
        }
        
    }
}
