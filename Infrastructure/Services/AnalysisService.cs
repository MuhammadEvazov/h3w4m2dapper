using System;
using Dapper;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Context;

namespace Infrastructure.Services;

public class AnalysisService
{
    private readonly DataContext context = new();


    // 1
    public async Task<List<User>> GetAllUsersByRegDate()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select *
                        from users
                        order by RegistrationDate";

            var users = await connection.QueryAsync<User>(sql);

            return users.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении пользователя по дате регистрации", ex);
        }
    }

    // 2
    public async Task<PostLike> CountLikesByPost(int PostId)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select p.PostId, p.content, count(l.likeId) as LikeCount
                        from likes l
                        left join posts p
                        on p.postId = l.PostId
                        where p.PostId = @PostId
                        group by p.PostId, p.Content";

            var likesByPost = await connection.QueryFirstOrDefaultAsync<PostLike>(sql, new { PostId });

            return likesByPost!;
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении лайков по посту", ex);
        }
    }

    // 3

    public async Task<List<PostLikeCommentUser>> GetPostByUser()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select p.PostId, p.content, count(distinct l.LikeId) as LikeCount, count(distinct c.CommentId) as CommentCount
            from posts p
            join users u 
            on p.UserId = u.UserId
            left join likes l 
            on l.postId = p.postId
            left join comments c 
            on c.postId = p.postId
            where u.UserId = 7
            group by p.PostId, p.content
        ";

            var postsByUser = await connection.QueryAsync<PostLikeCommentUser>(sql);

            return postsByUser.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении поста по пользователю", ex);
        }
    }

    // 4
    public async Task<List<PostLikeCommentUser>> GetTop5PostsByLikesComments()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select p.PostId, p.content, count(distinct l.likeId) as LikeCount, count(distinct c.commentId) as CommentCount
                        from posts p
                        left join likes l
                        on l.postId = p.postId
                        left join comments c
                        on c.postId = p.postId
                        group by p.PostId, p.content
                        order by LikeCount desc, CommentCount desc
                        limit 5";

            var top5Posts = await connection.QueryAsync<PostLikeCommentUser>(sql);

            return top5Posts.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении топ 5 пост по лайкам и комментариям", ex);
        }
    }


    // 5
    public async Task<List<Post>> GetPostByMoreThan3Comments()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select *
                        from posts p
                        left join comments c
                        on c.postId = p.postId
                        group by p.PostId, p.content, c.commentId
                        having count(c.commentId) > 0";

            var posts = await connection.QueryAsync<Post>(sql);

            return posts.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении пост у которых больше 3 комментариев", ex);
        }
    }
}
