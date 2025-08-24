using System.Reflection.Metadata;
using System.Xml.Linq;

namespace Domain.Entity;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<Post> Posts { get; set; }
    public ICollection<Comment> comments { get; set; }
    public ICollection<Blog> Blogs { get; set; }
}
