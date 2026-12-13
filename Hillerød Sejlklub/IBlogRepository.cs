using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public interface IBlogRepository
    {
        public Dictionary<int, Blog> GetAllBlogs();
        public void AddBlog(Blog blog);
        public void DeleteBlog(Blog blog);
        public void UpdateBlog(Blog updateblog);
        public Blog GetById(int id);
    }
}
