using System;
using System.Drawing;

namespace Aspose.Diagram
{
    /// <summary>
    /// It is class for shared const. 
    /// </summary>
    internal class ShareConst
    {
        #region Public properties
        //They are not valid. They are not checked in binary vsd format
        internal const string Slesh = @"\";
        internal const string Prob = " ";
        internal const string Empty = "";
        internal const string Color = "0";
        internal const string ColorRGB = "#000000";
        internal const string Name = "Name";
        internal const string Index = "[{0}]";

        internal const long LongDefault = long.MinValue;
        internal const long UlongDefault = long.MaxValue;
        internal const int IntDefault = int.MinValue;
        internal const uint UintDefaul = uint.MinValue;
        internal const double DoubleDefault = double.MinValue;
        internal const short ShortDefault = short.MinValue;
        internal const ushort UshortDefault = ushort.MaxValue;
        internal readonly static DateTime DateDefault = DateTime.MinValue;
        internal static readonly Color ColorDefault = System.Drawing.Color.Empty;
        internal const BOOL BoolDefault = BOOL.Undefined;
        #endregion

        
        #region Real Default
        //It is real default
        internal const int IntDefault_ = -1;
        internal const double DoubleDefault_ = -1;
        #endregion
    }
}
