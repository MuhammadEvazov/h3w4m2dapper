using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class UserService : IUserService
{
    private readonly DataContext context = new();

    public async Task CreateAsync(User user)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into users (Username, Email, FullName, RegistrationDate)
                    values (@Username, @Email, @FullName, @RegistrationDate)
                    returning UserId";

            await connection.ExecuteAsync(sql, user);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при добавлении пользователя", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from users
                    where userid = @id";

            await connection.ExecuteAsync(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении пользователя", ex);
        }
    }

    public async Task<List<User>> GetAllAsync()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select * from users";

            var users = await connection.QueryAsync<User>(sql);

            return users.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении списка пользователей", ex);
        }
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select *
                    from users
                    where userid = @id";

            var user = await connection.QuerySingleOrDefaultAsync<User>(sql, new { id });

            return user;
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении пользователя по ID", ex);
        }
    }

    public async Task UpdateAsync(User user)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"update users
                    set username = @Username,
                        email = @Email,
                        fullname = @FullName,
                        registrationdate = @RegistrationDate
                    where userid = @UserId";

            await connection.ExecuteAsync(sql, user);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при обновлении пользователя", ex);
        }
    }
}
