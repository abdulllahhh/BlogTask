namespace Domain.Entity;

public class Comment
{
    public int Id { get; set; }
    public string Description { get; set; }
    public Post Post { get; set; }
    public Author Author { get; set; }
    public int PostId { get; set; }
    public int AuthorId { get; set; }
}
