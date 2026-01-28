using System.Threading;
using System.Threading.Tasks;
using StationeryManagementSystem.Models;

namespace StationeryManagementSystem.Services;

public interface IUserService
{
    Task<Employee> CreateUserAsync(Employee user, string plainPassword, CancellationToken cancellationToken = default);

    Task<bool> UpdatePasswordAsync(int employeeNo, string newPlainPassword, CancellationToken cancellationToken = default);

    Task<bool> ResetPasswordAsync(int employeeNo, string newPlainPassword, CancellationToken cancellationToken = default);
}