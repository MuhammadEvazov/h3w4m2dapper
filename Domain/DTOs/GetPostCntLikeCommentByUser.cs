using System;

namespace Domain.DTOs;

public class PostLikeCommentUser
{
    public int PostId { get; set; }
    public string Content { get; set; } = "";
    public int LikeCount { get; set; }
    public int CommentCount { get; set; }
}
