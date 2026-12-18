using Aspose.Diagram.Pal;

namespace Aspose.Diagram.Themes
{
	/// <summary>
	/// Contains the list of themes.
	/// </summary>
	internal class ThemeCollection : Collection<Theme>
	{
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal ThemeCollection(Node parent)
        {
            m_Node = new ThemeCollectionNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DiagramConst.Themes; }
        }
		#endregion

		#region Public methods
		/// <summary>
        /// Add the Theme object in the collection.
		/// </summary>
        /// <param name="theme"></param>
		/// <returns></returns>
        public new int Add(Theme theme)
		{
            theme.Node.Parent = Node;
            this.InnerList.Add(theme);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Theme object from the collection.
		/// </summary>
        /// <param name="theme"></param>
        public void Remove(Theme theme)
		{
            InnerList.Remove(theme);
		}

       


        public Theme GetThemeBySchemeId(int schemeId)
        {
            foreach (Theme itemTheme in InnerList)
            {
                if (itemTheme.SchemeID == schemeId)
                    return itemTheme;
            }
            return null;    
        }
        public Theme GetThemeByColorSchemeId(int schemeId)
        {
            foreach (Theme itemTheme in InnerList)
            {
                if (itemTheme.ColorScheme.SchemeID == schemeId)
                    return itemTheme;
            }
            return null;
        }
        public Theme GetThemeByColorSchemeGuid(string schemeGuid)
        {
            foreach (Theme itemTheme in InnerList)
            {
                if (itemTheme.ColorScheme.SchemeGUID.ToString().ToUpper() == schemeGuid.ToUpper())
                    return itemTheme;
            }
            return null;
        }
        public Theme GetThemeByFontSchemeId(int schemeId)
        {
            foreach (Theme itemTheme in InnerList)
            {
                if (itemTheme.FontScheme.SchemeID == schemeId)
                    return itemTheme;
            }
            return null;
        }
        public Theme GetThemeByEffectSchemeId(int schemeId)
        {
            foreach (Theme itemTheme in InnerList)
            {
                if (itemTheme.EffectScheme.SchemeID == schemeId)
                    return itemTheme;
            }
            return null;
        }
        public Theme GetThemeByConnectorSchemeId(int schemeId)
        {
            foreach (Theme itemTheme in InnerList)
            {
                if (itemTheme.ConnectorScheme.SchemeID == schemeId)
                    return itemTheme;
            }
            return null;
        }
        public Theme GetThemeByThemeProps(ThemeProps props)
        {
            foreach (Theme itemTheme in InnerList)
            {
                if ((itemTheme.SchemeID == props.ThemeIndex.Value)
                    && (itemTheme.ColorScheme.SchemeID == props.ColorSchemeIndex.Value)
                    && (itemTheme.ConnectorScheme.SchemeID == props.ConnectorSchemeIndex.Value)
                    && (itemTheme.EffectScheme.SchemeID == props.EffectSchemeIndex.Value)
                    && (itemTheme.FontScheme.SchemeID == props.FontSchemeIndex.Value))
                    return itemTheme;
            }
            return null;
        }
        internal void ConfirmThemeImported(int themeIndex) 
        {
            Theme t1 = this.GetThemeByColorSchemeId(themeIndex);
            Theme t2 = this.GetThemeByConnectorSchemeId(themeIndex);
            Theme t3 = this.GetThemeByEffectSchemeId(themeIndex);
            Theme t4 = this.GetThemeByFontSchemeId(themeIndex);
            Theme t5 = this.GetThemeBySchemeId(themeIndex);
            if (t1 == null || t2 == null || t3 == null || t4 == null || t5 == null) 
            {
                string filepath = Theme.GetThemeTemplateName(themeIndex);
                Theme theme = new Theme(this.Node);
                theme.m_KeepFn = filepath;
                ThemeMapperVsdx themeReader = new ThemeMapperVsdx(theme, new VsdxXmlHelperR(PalSystem.FetchResourceStream(filepath), false));
                themeReader.Load();
                this.Add(theme);
            }
        }
        #endregion

        #region Internal Class

        internal class ThemeCollectionNode : Node
        {
            #region Private fields
            private ThemeCollection m_obj;
            #endregion

            #region Public Constructors
            internal ThemeCollectionNode(ThemeCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ThemeCollectionNode(ThemeCollection obj)
                : this(obj, null)
            {
            }

            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }
            #endregion
        }
        #endregion
        

    }
}
