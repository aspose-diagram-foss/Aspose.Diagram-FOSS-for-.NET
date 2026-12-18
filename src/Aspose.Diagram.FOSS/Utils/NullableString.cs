namespace Aspose.Diagram
{
    internal class NullableString
    {
        #region Private fileds

        string value;
        bool isDefined;

        #endregion

        #region Public properties

        public string Value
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
