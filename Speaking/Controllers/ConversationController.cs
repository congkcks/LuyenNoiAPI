using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Speaking.Data;
[ApiController]
[Route("api/[controller]")]
public class ConversationController : ControllerBase
{
    private readonly LuyeDocDbContext _db;

    public ConversationController(LuyeDocDbContext db)
    {
        _db = db;
    }

    // ===============================
    // 1) Lấy danh sách topic
    // GET /api/conversation/topics
    // ===============================
    [HttpGet("topics")]
    public async Task<IActionResult> GetTopics()
    {
        var topics = await _db.conversation_topics
                              .OrderBy(t => t.topic_id)
                              .ToListAsync();

        return Ok(topics);
    }

    // ===================================================
    // 2) Lấy toàn bộ câu trong 1 topic
    // GET /api/conversation/topic/1
    // ===================================================
    [HttpGet("topic/{topicId}")]
    public async Task<IActionResult> GetSentencesByTopic(int topicId)
    {
        var sentences = await _db.conversation_sentences
                                 .Where(s => s.topic_id == topicId)
                                 .OrderBy(s => s.order_index)
                                 .ToListAsync();

        if (!sentences.Any())
            return NotFound(new { message = "Topic not found or empty." });

        return Ok(sentences);
    }

    
}
