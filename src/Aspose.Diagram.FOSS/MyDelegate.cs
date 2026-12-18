using System.Reflection;

namespace Aspose.Diagram
{
    internal class MyDelegate
    {
        internal MyDelegate(object target, string methodName)
        {
            this.m_target = target;
            this.m_method = this.m_target.GetType().GetMethod(methodName);
        }
        #region Private fields
        MethodInfo m_method;
        object m_target;
        #endregion

        #region Public properties
        internal MethodInfo Method
        {
            get { return m_method; }
        }

        internal object Target
        {
            get { 
                
                return m_target; }
        }
        #endregion
    }
}
