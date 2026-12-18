using System;
using System.Collections;

namespace Aspose.Diagram
{
	/// <summary>
	/// Class to encapsulate work with resources.
	/// </summary>
	internal  class Resource
	{
		#region Private fields
        static Hashtable m_Resouces = new Hashtable();
        #endregion

		#region Public Constructors 
		static Resource()
		{
		    m_Resouces.Add("atterr", "Attribute {0} is not valid.");	
            m_Resouces.Add("elemerr", "Error in element {0}."); 	
            m_Resouces.Add("elemerr2", "Error in element {0} in {1}.");	
            m_Resouces.Add("fileexterr", "The file extension {0} is unknown. Please provide the file format exactly.");
            m_Resouces.Add("funcnotfound", "Function {0} for key {1} was not found.");	
            m_Resouces.Add("keynotfound", "Key {0} was not found.");	
            m_Resouces.Add("loadxmlerr", "Error in xml data in element {0} in {1}.");	
            m_Resouces.Add("noexpelem", "There is not expected element {0}.");	
            m_Resouces.Add("streamseekerr", "The stream does not support seeking. You have to provide the data format exactly.");	
            m_Resouces.Add("strreferr", "The stream is not array of string references.");	
            m_Resouces.Add("unexpectelemerr", "Element {0} in {1} does not correspond with DatadiagramML schema.");
            m_Resouces.Add("unexptype", "Unexpected property type {0}.");	
            m_Resouces.Add("unknowmeserr", "Unknown measure {0}.");	
            m_Resouces.Add("unknowtypeerr", "Unknown type of a shape {0}.");	
            m_Resouces.Add("unknowtypeerr2", "Unknown Window type {0}.");	
            m_Resouces.Add("unknowtypeerr3", "Unknown Container type {0}.");	
            m_Resouces.Add("versionerr", "Error while checking version.");
            m_Resouces.Add("versionerr2", "Visio files with versions below 11 are not supported. Please convert the file to Visio 2003/2007/2010 format.");
            m_Resouces.Add("name0", "No Style");
            m_Resouces.Add("name1", "Text Only");
            m_Resouces.Add("name2", "None");
            m_Resouces.Add("name3", "Normal");
            m_Resouces.Add("saveformaterr", "The save format is not supported.");
            m_Resouces.Add("saveformaterr2", "Export to the {0} format has not been implemented yet.");
            m_Resouces.Add("saveformaterr3", "ImageSaveOptions save format can be TIFF, PNG, BMP, EMF or JPEG only.");
            m_Resouces.Add("imagebrightnesserr", "The value {0} is not acceptable as image brightness as it must be between 0 and 1.");
            m_Resouces.Add("imagecontrasterr", "The value {0} is not acceptable as image contrast as it must be between 0 and 1.");
            m_Resouces.Add("imagejpegqualityerr", "The value {0} is not acceptable as jpeg quality as it must be between 0 and 100.");
            m_Resouces.Add("imagepagecounterr", "The value {0} is not acceptable as image page count as it must be greater than 0.");
            m_Resouces.Add("imagepageindexerr", "The value {0} is not acceptable as image page index as it must be greater than or equal to 0.");
            m_Resouces.Add("imagescaleerr", "The value {0} is not acceptable as image scale as it must be greater than 0.");
            m_Resouces.Add("imagecontentzoomerr", "The value {0} is not acceptable as image content zoom as it must be greater than 0.");
            m_Resouces.Add("saveoptionserr", "The diagram SaveOptions is not specified.");
            m_Resouces.Add("saveoptionsnotsupportederr", "The save file format {0} is not supported.");
            m_Resouces.Add("pageoutofrangeerr", "The page number {0} is out of range.");
            m_Resouces.Add("evalwatermark", "Created with Evaluation version of Aspose.Diagram (c).");
            m_Resouces.Add("streamvsderr", "The stream is not vsd format. You have to provide vsd format data.");
            m_Resouces.Add("pagesizeerr", "Width or Height of page size for generated image is not valid.");
            m_Resouces.Add("formulastringerr", "Cannot convert shape to its formula string");
            m_Resouces.Add("layoutoptionserr", "The diagram LayoutOptions is not specified.");
            m_Resouces.Add("notimplementederr", "The LayoutStyle {0} is not implemented yet.");
            m_Resouces.Add("wrongcombinationerr", "Wrong combination LayoutOtions.LayoutStyle = {0} and LayoutOtions.Direction = '{1}'");
            m_Resouces.Add("masternameerr", "Master with name {0} does not present in the template.");
            m_Resouces.Add("masteriderr", "Master with ID {0} does not present in the template.");
            m_Resouces.Add("shapenullerr", "Shape in parameters can not be null.");
            m_Resouces.Add("mastertypeerr", "The type {0} is not supported yet.");
            m_Resouces.Add("masternotpresenterr", "Master with name {0} does not present in the collection of Masters.");
            m_Resouces.Add("shapeiderr", "Shape with ID {0} does not present on the page.");
            m_Resouces.Add("shapenotconnecotorerr", "Shape {0} with ID {1} is not a Dynamic connector.");
            m_Resouces.Add("savehtmlorxamltostreamerr", "Export to Stream for {0} format is not supported.");
            m_Resouces.Add("savepdfformaterr", "PDFSaveOptions save format can be PDF only.");
            m_Resouces.Add("savehtmlformaterr", "HTMLSaveOptions save format can be HTML only.");
            m_Resouces.Add("savexamlformaterr", "XAMLSaveOptions save format can be XAML only.");
            m_Resouces.Add("savexpsformaterr", "XPSSaveOptions save format can be XPS only.");
            m_Resouces.Add("1dshapeerr", "The source object can't be a 1-D shape.");
            m_Resouces.Add("partofmastererr", "The source object can't be a part of a master.");
            m_Resouces.Add("saveswfformaterr", "SWFSaveOptions save format can be SWF only.");
            m_Resouces.Add("connectionisnotpresenterr", "The DataConnection with ID = {0} is not present in the collection.");
            m_Resouces.Add("dataconnectiontypeerr", "The DataConnectionType {0} is not supported.");
            m_Resouces.Add("updatedataerr", "Error occurs while updating data from DataSource. Error description: {0}.");
            m_Resouces.Add("detectdataprovidererr", "The data provider can not be detected. Please check connection string.");
            m_Resouces.Add("xmldocumenterr", "XML Document {0} not found");
            m_Resouces.Add("unknowncoordinatetypeerr", "Unknown type of a coordinate: {0}.");
		}
		#endregion

		#region Public methods

		public static string GetString(string key)
		{
		    return (string)m_Resouces[key];
		}

		public static string GetString(string key, params string[] args)
		{
			return String.Format(GetString(key), args);
		}
		#endregion

	}
}
