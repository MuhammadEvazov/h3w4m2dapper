using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class CommentService : ICommentService
{
    private readonly DataContext context = new();


    public async Task AddCommentAsync(Comment comment)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into comments (userid, postid, content, creationdate)
                    values (@UserId, @PostId, @Content, @CreationDate)
                    returning commentid;";

            comment.CommentId = await connection.QuerySingleAsync<int>(sql, comment);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при добавлении комментария", ex);
        }
    }
    public async Task<List<Comment>> GetCommentsByPostIdAsync(int postId)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select *
                    from comments
                    where postid = @postId
                    order by creationdate desc;";

            var comments = await connection.QueryAsync<Comment>(sql, new { postId });

            return comments.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении комментариев", ex);
        }
    }

    public async Task DeleteCommentAsync(int commentId)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from comments
                    where commentid = @commentId;";

            await connection.ExecuteAsync(sql, new { commentId });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении комментария", ex);
        }
    }
}
