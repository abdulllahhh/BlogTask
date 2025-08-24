namespace Domain.Entity;

public class Blog
{
    public int BlogId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public ICollection<Post> Posts { get; set; }
    public Author Author { get; set; }
    public int AuthorId { get; set; }
}
