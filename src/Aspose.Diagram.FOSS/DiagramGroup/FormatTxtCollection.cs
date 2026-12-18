namespace Aspose.Diagram
{
    /// <summary>
    /// FormatTxt collection which contains the text of a shape. 
    /// </summary>
    public class FormatTxtCollection : Collection<FormatTxt>
    {
        #region Public Constructors
        internal FormatTxtCollection()
        {

        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the FormatTxt object in the collection.
        /// </summary>
        /// <userm name="user"></userm>
        /// <returns></returns>
        public new int Add(FormatTxt item)
        {
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the FormatTxt object from the collection.
        /// </summary>
        /// <userm name="user"></userm>
        public void Remove(FormatTxt item)
        {
            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Contains the  text of a shape with formating.
        /// </summary>
        internal string PureText
        {
            get
            {
                string value = "";
                foreach (FormatTxt formatTxt in InnerList)
                {
                    if (formatTxt is Fld)
                    {
                        string str = formatTxt.Value;
                        int index = str.IndexOf(">");
                        if(index != -1)
                        {
                            string c = str.Substring(index+1);
                            int closeIndex = c.IndexOf("<");
                            if(closeIndex != -1)
                            {
                                string text = c.Substring(0,closeIndex);
                                value += text;
                            }
                        }

                    }
                    if (formatTxt is Txt)
                    {
                        value += formatTxt.Value;
                    }
                }
                return value;
            }
        }

        /// <summary>
        /// Contains the text of a shape with formating.
        /// </summary>
        public string Text
        {
            get
            {
                string value = "";
                foreach (FormatTxt formatTxt in InnerList)
                    value += formatTxt.Value;
                return value;
            }
        }

        /// <summary>
        /// Set the text of a shape without formating.
        /// </summary>
        /// <param name="text"></param>
        public void SetWholeText(string text)
        {
            InnerList.Clear();
            FormatTxt txt = new Txt(text);
            InnerList.Add(txt);
   
        }

        #endregion
    }
}
