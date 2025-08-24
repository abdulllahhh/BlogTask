namespace Domain.Entity;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Author Author { get; set; }
    public int AuthorId { get; set; }
    public Blog Blog { get; set; }
    public int BlogId { get; set; }
    public ICollection<Comment> Comments { get; set; }
}
