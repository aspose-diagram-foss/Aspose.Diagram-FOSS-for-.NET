namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies information about the validation rule that the parent validation issue pertains to.
    /// </summary>
    public class RuleInfo
    {
        #region Private Fields
        private long RuleSetID;
        private long RuleID;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="ruleSetID"></param>
        /// <param name="ruleID"></param>
        public RuleInfo(long ruleSetID, long ruleID)
        {
            RuleSetID = ruleSetID;
            RuleID = ruleID;
        }
        #endregion

        #region Public Properties

        internal bool IsDefault
        {
            get { return RuleSetID == ShareConst.LongDefault && RuleID == ShareConst.LongDefault; }
        }

        /// <summary>
        /// Specifies the unique identifier of the validation rule set that the parent issue pertains to.
        /// </summary>
        public long RuleSetId
        {
            get { return RuleSetID; }
            set { RuleSetID = value; }
        }

        /// <summary>
        /// Specifies the unique identifier of the validation rule that the parent issue pertains to.
        /// </summary>
        public long RuleId
        {
            get { return RuleID; }
            set { RuleID = value; }
        }

        #endregion

    }
}
