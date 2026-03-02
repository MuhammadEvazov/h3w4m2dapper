using System;

namespace Domain.DTOs;

public class PostLike
{
    public int PostId { get; set; }
    public string Content { get; set; } = "";
    public int LikeCount { get; set; }
}
