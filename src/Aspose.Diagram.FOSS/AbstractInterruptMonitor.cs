namespace Aspose.Diagram
{
    /// <summary>
    /// Monitor for interruption requests in all time-consuming operations.
    /// </summary>
    public abstract class AbstractInterruptMonitor
    {
        /// <summary>
        /// Indicates whether interruption is requested for current operation.
        /// If true then current operation will be interrupted.
        /// </summary>
        public abstract bool IsInterruptionRequested { get; }
        internal void CheckInterrupt()
        {
            if (IsInterruptionRequested)
            {
                throw new DiagramException("Interrupted by user");
            }
        }
    }
}
