using System.IO;
using System.IO.Compression;
using Aspose.Diagram.Themes;
using Aspose.Diagram.Pal;

namespace Aspose.Diagram.OpenXML
{
  internal class ExpTheme
  {
      Theme _theme = null;

      internal ExpTheme(Theme theme)
      {

          _theme = theme;
      }
      internal void Write(XmlTextWriter writer)
      {
           ZipArchive zf = _theme.KeepZip;
           if (_theme.m_KeepFn == null)
           {
               return;
           }

           Stream s;
           if(zf != null)
           {
                ZipArchiveEntry en = zf.GetEntry(_theme.m_KeepFn);
                if (en == null)
                {
                    return;
                }
                s = en.Open();
           }
           else
           {
                s = PalSystem.FetchResourceStream(_theme.m_KeepFn);
           }
           
          StreamReader reader = new StreamReader(s);
          string text = reader.ReadToEnd();
            s.Close();


            writer.EncodeMSChar = true;

            writer.WriteRaw(text);
            writer.Flush();
      }

  }
}
