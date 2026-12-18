namespace Aspose.Diagram.Internal.Rendering
{
	/// <summary>
	/// Represents an OPC relationship.
	/// </summary>
	internal class OpcRelationship
	{
		public OpcRelationship(string id, string type, string target, bool isExternal)
		{
			// Check that arguments are not empty.
			MiscUtils.CheckHasChars(id, "id");
			MiscUtils.CheckHasChars(type, "type");
			MiscUtils.CheckHasChars(target, "target");

			mId = id;
			mTarget = target;
			mType = type;
			mIsExternal = isExternal;
		}

		public string Id
		{
			get { return mId; }
		}

		public string Type
		{
			get { return mType; }
		}

        /// <summary>
        /// This value is as read from the package (escaped URI).
        /// 
        /// When the target is internal, can be absolute or relative.
        /// If absolute, then it basically equals the target part name.
        /// If relative, it needs to be converted to absolute to form a complete target part name.
        /// 
        /// When the target is external, this is probably always absolute. 
        /// </summary>
		public string Target
		{
			get { return mTarget; }
		}

		public bool IsExternal
		{
			get { return mIsExternal; }
		}

		private readonly string mId;
        private readonly string mType;
        private readonly string mTarget;
        private readonly bool mIsExternal;
	}
}
