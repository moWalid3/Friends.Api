namespace Friends.Api.Entities;

public class Message
{
    public int Id { get; set; }
    public required string SenderId { get; set; }
    public Member? Sender { get; set; }
    public required string RecipientId { get; set; }
    public Member? Recipient { get; set; }
    public required string Content { get; set; }
    public DateTime MessageSent { get; set; } = DateTime.UtcNow;
    public DateTime? DateRead { get; set; }
}
