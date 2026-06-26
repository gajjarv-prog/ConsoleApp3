namespace Assignment3
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// ── Seed Data ───────────────────────────────────────────
			// Simulates rows that would exist in a real database

			// BlogType seed data - one entry is Inactive and will be excluded
			var blogTypes = new List<BlogType>
			{
				new BlogType { BlogTypeId = 1, Name = "Personal",   Status = "Active"   },
				new BlogType { BlogTypeId = 2, Name = "Technology", Status = "Active"   },
				new BlogType { BlogTypeId = 3, Name = "Lifestyle",  Status = "Inactive" }
			};

			// Blog seed data - Blog 3 links to Inactive BlogType so will be excluded
			var blogs = new List<Blog>
			{
				new Blog { BlogId = 1, URL = "www.techblog.com",     IsPublic = true,  BlogTypeId = 2 },
				new Blog { BlogId = 2, URL = "www.personalblog.com", IsPublic = false, BlogTypeId = 1 },
				new Blog { BlogId = 3, URL = "www.lifestyle.com",    IsPublic = true,  BlogTypeId = 3 }
			};

			// PostType seed data - Podcast is Inactive and will be excluded
			var postTypes = new List<PostType>
			{
				new PostType { PostTypeId = 1, Name = "Article", Status = "Active"   },
				new PostType { PostTypeId = 2, Name = "Video",   Status = "Active"   },
				new PostType { PostTypeId = 3, Name = "Podcast", Status = "Inactive" }
			};

			// Post seed data - Post 5 (Diana) links to Inactive PostType so will be excluded
			var posts = new List<Post>
			{
				new Post { PostId = 1, BlogId = 1, UserName = "Vaishnavi",   UserEmail = "v@email.com",   PostTypeId = 1 },
				new Post { PostId = 2, BlogId = 1, UserName = "Hardi",   UserEmail = "h@email.com",   PostTypeId = 1 },
				new Post { PostId = 3, BlogId = 1, UserName = "Vashim",     UserEmail = "va@email.com",     PostTypeId = 2 },
				new Post { PostId = 4, BlogId = 2, UserName = "Varun", UserEmail = "v@email.com", PostTypeId = 1 },
				new Post { PostId = 5, BlogId = 3, UserName = "Diana",   UserEmail = "diana@email.com",   PostTypeId = 3 }, // excluded - Inactive PostType
                new Post { PostId = 6, BlogId = 2, UserName = "Umesh",     UserEmail = "u@email.com",     PostTypeId = 2 }
			};

			// ── LINQ Query ──────────────────────────────────────────
			// Joins all 4 tables, filters inactive types,
			// groups to count posts per user per blog, sorts A to Z

			var results =
				from b in blogs
				join bt in blogTypes on b.BlogTypeId equals bt.BlogTypeId  // Blog → BlogType (get Name not FK)
				join p in posts on b.BlogId equals p.BlogId       // Blog → Post
				join pt in postTypes on p.PostTypeId equals pt.PostTypeId  // Post → PostType (get Name not FK)

				where bt.Status == "Active"     // Exclude inactive Blog Types
				where pt.Status == "Active"     // Exclude inactive Post Types

				// Group so we can COUNT total posts per user per blog
				group p by new
				{
					b.URL,
					b.IsPublic,
					BlogTypeName = bt.Name,
					p.UserName,
					p.UserEmail,
					PostTypeName = pt.Name
				}
				into g

				orderby g.Key.UserName ascending    // Sort A to Z by User Name

				select new
				{
					g.Key.URL,
					g.Key.IsPublic,
					g.Key.BlogTypeName,
					g.Key.UserName,
					g.Key.UserEmail,
					TotalPosts = g.Count(),         // Total posts this user made on this blog
					g.Key.PostTypeName
				};

			// Display Results 

			// Print column headers
			Console.WriteLine($"{"Blog URL",-25} {"IsPublic",-10} {"Blog Type",-15} {"User Name",-10} {"Email",-25} {"Total Posts",-12} {"Post Type",-10}");
			Console.WriteLine(new string('-', 110));

			// Print each result row
			foreach (var r in results)
			{
				Console.WriteLine(
					$"{r.URL,-25} " +
					$"{r.IsPublic,-10} " +
					$"{r.BlogTypeName,-15} " +
					$"{r.UserName,-10} " +
					$"{r.UserEmail,-25} " +
					$"{r.TotalPosts,-12} " +
					$"{r.PostTypeName,-10}"
				);
			}

			Console.WriteLine("\nPress any key to exit...");
			Console.ReadKey();
		}
	}
}