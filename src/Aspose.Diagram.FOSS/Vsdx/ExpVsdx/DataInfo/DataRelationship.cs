namespace Aspose.Diagram.OpenXML
{
  internal class DataRelationship
  {
    internal string OriginId;
    internal string Id;
    internal string Type;
    internal string Target;
    internal string TargetMode;
    internal int BlipId;

    internal byte[] Data;

    internal DataRelationship()
    {
      Id = null;
      Type = null;
      Target = null;
      TargetMode = null;
      BlipId = -1;
    }

    internal int GetBlipId(bool addRef)
    {    
        return BlipId;
    }
    internal DataRelationship(string id, string type, 
      string target, string targetMode)
    {
      Id = id;
      Type = type;
      if (targetMode != null && targetMode.Equals("External")
          && target != null && target.Length > 3 && target[1] == ':'
          && (target[2] == '/' || target[2] == '\\')
          && (target[0] >= 'a' && target[0] <= 'z' || target[0] >= 'A' && target[0] <= 'Z'))
      {
          target = "file:///" + target;
      }
      Target = target;
      TargetMode = targetMode;
    }
  }
}
