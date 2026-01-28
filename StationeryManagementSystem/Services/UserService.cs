using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StationeryManagementSystem.Models;
using StationeryManagementSystem.Helpers;

namespace StationeryManagementSystem.Services;

public class UserService : IUserService
{
    private readonly StationeryDbContext _context;

    public UserService(StationeryDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Employee> CreateUserAsync(Employee user, string plainPassword, CancellationToken cancellationToken = default)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));
        if (string.IsNullOrWhiteSpace(plainPassword)) throw new ArgumentException("Password must be provided.", nameof(plainPassword));

        // Always hash the password before storing
        user.PasswordHash = PasswordHelper.GenerateHash(plainPassword);

        _context.Employees.Add(user);
        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // Do not return or expose raw hash
        user.PasswordHash = null!;
        return user;
    }

    public async Task<bool> UpdatePasswordAsync(int employeeNo, string newPlainPassword, CancellationToken cancellationToken = default)
    {
        if (employeeNo <= 0) throw new ArgumentException("Invalid employee number.", nameof(employeeNo));
        if (string.IsNullOrWhiteSpace(newPlainPassword)) return false; // Do not overwrite with empty password

        var user = await _context.Employees.FirstOrDefaultAsync(u => u.EmployeeNo == employeeNo, cancellationToken).ConfigureAwait(false);
        if (user == null) return false;

        user.PasswordHash = PasswordHelper.GenerateHash(newPlainPassword);

        _context.Employees.Update(user);
        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return true;
    }

    public async Task<bool> ResetPasswordAsync(int employeeNo, string newPlainPassword, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newPlainPassword)) return false;
        return await UpdatePasswordAsync(employeeNo, newPlainPassword, cancellationToken).ConfigureAwait(false);
    }
}
