namespace Assignment3
{
	// Represents the Blog table
	// Stores blog details and links to a BlogType via foreign key
	class Blog
	{
		public int BlogId { get; set; }         // Primary Key
		public string URL { get; set; }         // e.g. "www.techblog.com"
		public bool IsPublic { get; set; }      // true = public, false = private
		public int BlogTypeId { get; set; }     // FK → BlogType
	}
}