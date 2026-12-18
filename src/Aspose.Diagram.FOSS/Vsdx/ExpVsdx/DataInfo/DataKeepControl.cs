namespace Aspose.Diagram.OpenXML
{
  class DataKeepControl : DataImpObject
  {
      internal DataKeepControl(bool alternate)
          : base(alternate)
      {

      }
       internal DataKeepControl(Shape shape,bool alternate) : base(alternate)
        {
            this.Shape = shape;
        }
    
    internal bool IsFormsControl
    {
        get
        {
            return this.RelType == OpenXMLUtil.RelType_CtrlProp;
        }
    }
  
     internal string ExpImageRelId = null;
     internal string RelType = null;
     internal string ExpRId = null;
        internal string AutoPict = null;
        internal string AltText = null;


     internal byte[] GetData(Shape shape ,Diagram diagram)
     {
         if (this.IsFormsControl)
         {
             return null;
         }
         
         return null;
     }

     
      internal int ActiveId = 1;
      internal Shape Shape = null;
      internal bool IsNew
      {
          get
          {
              return this.ImpEntryName == null;
          }
      }
    
  }
}
