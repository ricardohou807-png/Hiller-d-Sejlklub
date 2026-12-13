using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class BlogRepository : IBlogRepository
    {
        public Dictionary<int, Blog> Blogs { get; set; } = new Dictionary<int, Blog>();
        public Dictionary<int, Blog> GetAllBlogs()
        {
            return Blogs;
        }
        public void AddBlog(Blog blog)
        {
            Blogs.Add(blog.BlogId, blog);
        }

        public void DeleteBlog(Blog blog)
        {
            Blogs.Remove(blog.BlogId);

        }
        public void UpdateBlog(Blog updateBlog)
        {
            if (Blogs.ContainsKey(updateBlog.BlogId))
            {
                Blogs[updateBlog.BlogId] = updateBlog;
            }
            else
            {
                throw new ArgumentException("Medlemmet findes ikke.");
            }
        }
        public Blog GetById(int id)
        {
            foreach (var blog in Blogs)
            {
                if (blog.Value.BlogId == id)
                {
                    return blog.Value;
                }

            }
            throw new ArgumentException("Denne medlem er ikke på listen");


        }

    }
}
    

