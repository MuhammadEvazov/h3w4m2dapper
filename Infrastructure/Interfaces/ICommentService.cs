using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICommentService
{
    Task<List<Comment>> GetCommentsByPostIdAsync(int PostId);
    Task AddCommentAsync(Comment comment);
    Task DeleteCommentAsync(int CommentId);

}
