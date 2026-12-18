namespace Aspose.Diagram
{
    internal class NullableBool
    {
        #region Private fileds

        bool value;
        bool isDefined;

        #endregion

        #region Public properties

        public bool Value
        {
            get { return this.value; }
            set
            {
                this.isDefined = true;
                this.value = value;
            }
        }

        #endregion

        #region Internal properties

        internal bool IsDefined
        {
            get { return this.isDefined; }
        }

        #endregion
    }
}
