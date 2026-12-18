namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies contents that define the target of the validation rule; passed to and returned by the ValidationRule.TargetType property.
    /// </summary>
    public enum VisRuleTargetsValue
    {
        /// <summary>
        /// The rule applies to the document itself.
        /// </summary>
        visRuleTargetShape = 0,
        /// <summary>
        /// The rule applies to pages in the document.
        /// </summary>
        visRuleTargetPage = 1,
        /// <summary>
        /// The rule applies to shapes in the document.
        /// </summary>
        visRuleTargetDocument = 2,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
