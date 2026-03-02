using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class LikeService : ILikeService
{
    private readonly DataContext context = new();

    public async Task AddLikeAsync(int userId, int postId)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into likes (userid, postid, likedate)
                    values (@userId, @postId, now())
                    on conflict (userid, postid) do nothing;";

            await connection.ExecuteAsync(sql, new { userId, postId });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при установке лайка", ex);
        }
    }

    public async Task<List<Like>> GetLikesByPostIdAsync(int postId)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select *
                    from likes
                    where postid = @postId";

            var likes = await connection.QueryAsync<Like>(sql, new { postId });

            return likes.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении лайков", ex);
        }
    }

    public async Task DeleteLikeAsync(int userId, int postId)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from likes
                    where userid = @userId and postid = @postId";

            await connection.ExecuteAsync(sql, new { userId, postId });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении лайка", ex);
        }
    }

}
