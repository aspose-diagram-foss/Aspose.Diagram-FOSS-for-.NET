using System;
using System.IO;
using System.Reflection;

namespace Aspose.Diagram.Pal
{
    /// <summary>
    ///
    /// </summary>
    internal class PalSystem
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private PalSystem()
        {
        }

        /// <summary>
        /// Returns a resource stream in the calling assembly or throws if the resource cannot be found.
        /// The resource must be defined in the calling assembly.
        /// </summary>
        /// <param name="fullResourceName">Full resource name.</param>
        public static Stream FetchResourceStream(string fullResourceName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream(fullResourceName);
            if (stream == null)
                throw new InvalidOperationException(String.Format("Cannot find resource '{0}'.", fullResourceName));
            return stream;
        }
    }
}
