namespace Assignment3
{
	// Represents the PostType table
	// Stores the format of a post and whether it is active
	class PostType
	{
		public int PostTypeId { get; set; }     // Primary Key
		public string Name { get; set; }        // e.g. "Article", "Video"
		public string Status { get; set; }      // "Active" or "Inactive"
	}
}