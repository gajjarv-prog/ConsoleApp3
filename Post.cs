namespace Assignment3
{
	// Represents the Post table
	// Stores individual posts made by users on specific blogs
	class Post
	{
		public int PostId { get; set; }         // Primary Key
		public int BlogId { get; set; }         // FK → Blog
		public string UserName { get; set; }    // Name of the user who made the post
		public string UserEmail { get; set; }   // Email of the user who made the post
		public int PostTypeId { get; set; }     // FK → PostType
	}
}