namespace Aspose.Diagram
{

    /// <summary>
    /// This attribute is only meaningful if the foreign data is a raster-based foreign object, such as a DIB, JPG, PNG, TIFF, or GIF file. The value indicates the type of compression applied to the file.
    /// </summary>
    public enum CompressionType
    {
        /// <summary>
        /// No compression (the default).
        /// </summary>
        No = 0,
        /// <summary>
        /// JPEG compression.
        /// </summary>
        JPEG = 1,
        /// <summary>
        /// GIF compression.
        /// </summary>
        GIF = 2,
        /// <summary>
        /// TIFF compression.
        /// </summary>
        TIFF = 3,
        /// <summary>
        /// PNG compression.
        /// </summary>
        PNG = 4,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }

}
