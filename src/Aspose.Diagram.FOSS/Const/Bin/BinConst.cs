namespace Aspose.Diagram
{
    internal class BinConst
    {
        internal const int IsStr = 0xE8;//sign that it's string
        internal const int IsComplexData = 0xE9;//sign that it's complex object(PNT,GUID)
        internal const int IsCurrency = 0x6E;
        internal const int IsInChunk = -3;//sign that string is in chunk
        internal const int IsInh = -2;//sign that value is inherited. We should check it. It's not clear
        internal const int IsNoFormula = -4;//sign that F='NoFormula'

        internal const string Inh = "Inh";
        internal const string NoFormula = "No Formula";
        internal const string Null = "null";
    }
}
