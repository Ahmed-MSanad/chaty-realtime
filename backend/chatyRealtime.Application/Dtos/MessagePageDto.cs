namespace chatyRealtime.Application.Dtos;

public class MessagePageDto
{
    public List<MessageDto> Messages { get; set; } = [];
    public bool HasMore { get; set; }
    public DateTime? NextCursorCreatedAt { get; set; }
    public int? NextCursorId { get; set; }
}
