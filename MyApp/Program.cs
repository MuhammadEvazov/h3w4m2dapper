using Domain.Entities;
using Infrastructure.Services;

var analysis = new AnalysisService();

// // 1
// var users = await analysis.GetAllUsersByRegDate();

// foreach (var u in users)
// {
//     Console.WriteLine($"{u.UserId}\t{u.FullName}\t{u.Username}\t{u.Email}");
// }

// // 2
// var likesByPost = await analysis.CountLikesByPost(1);

// Console.WriteLine(likesByPost.LikeCount);

// // 3
// var posts = await analysis.GetPostByUser();

// foreach (var p in posts)
// {
//     Console.WriteLine($"{p.PostId}\t{p.Content}\t{p.LikeCount}\t{p.CommentCount}");
// }

// // 4
// var posts = await analysis.GetTop5PostsByLikesComments();

// foreach (var p in posts)
// {
//     Console.WriteLine($"{p.PostId}\t{p.Content}\t{p.LikeCount}\t{p.CommentCount}");
// }

// // // 5
// var posts = await analysis.GetPostByMoreThan3Comments();

// foreach (var p in posts)
// {
//     Console.WriteLine($"{p.PostId}\t{p.Content}\t{p.CreationDate}");
// }