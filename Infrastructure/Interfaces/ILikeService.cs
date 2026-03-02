using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ILikeService
{
    Task<List<Like>> GetLikesByPostIdAsync(int PostId);
    Task AddLikeAsync(int userId, int PostId);
    Task DeleteLikeAsync(int UserId, int PostId);
}
