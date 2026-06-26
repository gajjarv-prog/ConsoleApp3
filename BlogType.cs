namespace Assignment3
{
	// Represents the BlogType table
	// Stores the category of a blog and whether it is active
	class BlogType
	{
		public int BlogTypeId { get; set; }     // Primary Key
		public string Name { get; set; }        // e.g. "Personal", "Technology"
		public string Status { get; set; }      // "Active" or "Inactive"
	}
}