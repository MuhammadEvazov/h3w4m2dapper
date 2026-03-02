using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class PostService : IPostService
{
    private readonly DataContext context = new();

    public async Task CreateAsync(Post post)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into posts (UserId, Content, CreationDate, LikesCount)
                    values (@UserId, @Content, @CreationDate, @LikesCount)
                    returning PostId";

            await connection.ExecuteAsync(sql, post);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при добавлении поста", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from posts
                    where postid = @id";

            await connection.ExecuteAsync(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении поста", ex);
        }
    }

    public async Task<List<Post>> GetAllAsync()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select * from posts";

            var posts = await connection.QueryAsync<Post>(sql);

            return posts.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении списка постов", ex);
        }
    }

    public async Task<Post?> GetByIdAsync(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select *
                    from posts
                    where postid = @id";

            var post = await connection.QuerySingleOrDefaultAsync<Post>(sql, new { id });

            return post;
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении поста по ID", ex);
        }
    }

    public async Task UpdateAsync(Post post)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"update posts
                    set userid = @UserId,
                        content = @Content,
                        creationdate = @CreationDate,
                        likescount = @LikesCount
                    where postid = @PostId";

            await connection.ExecuteAsync(sql, post);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при обновлении поста", ex);
        }
    }
}
