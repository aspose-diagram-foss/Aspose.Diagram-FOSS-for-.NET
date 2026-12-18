using Aspose.Diagram.Internal.Rendering;
using Aspose.Diagram.OpenXML;
using System.IO;
using System.Reflection;

namespace Aspose.Diagram
{
	/// <summary>
	/// It is facade behind which we define right mapper to work with.
	/// </summary>
	internal class FacadeMapper
	{
		#region Private fields
	    private Diagram m_diagram;
        private LoadOptions m_options;
		#endregion

		#region Public Constructors 

        public FacadeMapper(Diagram diagram,LoadOptions options)
        {
            m_diagram = diagram;
            m_options = options;
        }

		#endregion

		#region Public properties
        public void Load(string file)
        {
            m_diagram.ClearChanged();
            string ext = Path.GetExtension(file).ToLower();
            switch (ext)
            {
                
                case ".vsdx":
                case ".vstx":
                case ".vssx":
                case ".vsdm":
                case ".vstm":
                case ".vssm":
                    Load(file, LoadFileFormat.Vsdx);
                    break;
                default:
                    Except.DiagramException(Resource.GetString("fileexterr", ext));
                    break;
            }
            m_diagram.ClearChanged();
        }

        
        public void Load(Stream stream)
        {
            if (!stream.CanSeek)
                Except.DiagramException(Resource.GetString("streamseekerr"));
            stream.Seek(0, SeekOrigin.Begin);

            Load(stream, LoadFileFormat.Vsdx);

            
        }
        public void Load(string file, LoadFileFormat format)
        {
            Mapper mapper = null;
            switch (format)
            {
                case LoadFileFormat.Vsdx:
                case LoadFileFormat.Vstx:
                case LoadFileFormat.Vssx:
                case LoadFileFormat.Vsdm:
                case LoadFileFormat.Vstm:
                case LoadFileFormat.Vssm:
                    VsdxOpcHelper help = new VsdxOpcHelper(file);
                    mapper = new DiagramMapperVsdx(m_diagram,help,m_options);
                    using (Stream stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        this.LoadOpenXMLKeepData(stream, m_diagram);
                    }
                    mapper.Load();
                    break;
            }
        }
        public void Load(Stream stream, LoadFileFormat format)
        {
            Mapper mapper = null;
            NonClosingStreamWrapper nonClosingStream = new NonClosingStreamWrapper(stream);
            switch (format)
            {
                
                case LoadFileFormat.Vsdx:
                case LoadFileFormat.Vstx:
                case LoadFileFormat.Vssx:
                case LoadFileFormat.Vsdm:
                case LoadFileFormat.Vstm:
                case LoadFileFormat.Vssm:
                    MemoryStream ms = new MemoryStream();
                    MiscUtils.CopyStreamFromSrc(stream, ms);
                    ms.Position = 0;
                    //stream = ms;
                    this.LoadOpenXMLKeepData(ms, m_diagram);
                    mapper = new DiagramMapperVsdx(m_diagram, new VsdxOpcHelper(nonClosingStream),m_options);
                    mapper.Load();
                    break;
            }
        }

        public void Save(string file,SaveFileFormat format)
        {
            switch (format)
            { 
                case SaveFileFormat.Vsdx:
                case SaveFileFormat.Vstx:
                case SaveFileFormat.Vssx:
                case SaveFileFormat.Vsdm:
                case SaveFileFormat.Vstm:
                case SaveFileFormat.Vssm:
                    Mapper mapper = new DiagramMapperVsdx(m_diagram, File.Create(file), format);
                    mapper.Save();
                    break;
            }
        }

        public void Save(Stream stream, SaveFileFormat format)
        {
            NonClosingStreamWrapper nonClosingStream = new NonClosingStreamWrapper(stream);

             switch (format)
            {
    
                case SaveFileFormat.Vsdx:
                case SaveFileFormat.Vstx:
                case SaveFileFormat.Vssx:
                case SaveFileFormat.Vsdm:
                case SaveFileFormat.Vstm:
                case SaveFileFormat.Vssm:
                    Mapper mapper = new DiagramMapperVsdx(m_diagram, stream,format);
                    mapper.Save();
                    break;

                
            }
        }

        internal void LoadOpenXMLKeepData(Stream stream,Diagram diagram)
        {
            diagram.OpenXMLKeepData = new DataKeepWhole(diagram);
            diagram.OpenXMLKeepData.OriginFile = new DataKeepOriginFile();
            diagram.OpenXMLKeepData.OriginFile.LoadData(stream);
        }
        

#endregion

	}
}
