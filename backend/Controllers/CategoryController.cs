using FixIt.Api.DTOs.Auth;
using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixIt.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AppPolicies.EmployeePolicy)]
public class CategoryController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUserRepository _userRepository;

    public CategoryController(ICategoryRepository categoryRepository, IUserRepository userRepository)
    {
        _categoryRepository = categoryRepository;
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await _categoryRepository.GetAllActiveAsync(cancellationToken);
        return Ok(ApiResponse<IList<CategoryResponseDto>>.Ok(categories));
    }

    [HttpGet("agents")]
    [Authorize(Policy = AppPolicies.AgentPolicy)]
    public async Task<IActionResult> GetAgents(CancellationToken cancellationToken)
    {
        var agents = await _userRepository.GetUsersInRoleAsync(AppRoles.Agent, cancellationToken);
        var supervisors = await _userRepository.GetUsersInRoleAsync(AppRoles.Supervisor, cancellationToken);

        var combined = agents.Concat(supervisors)
            .GroupBy(u => u.Id)
            .Select(g => g.First())
            .OrderBy(u => u.FullName)
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                Department = u.Department
            })
            .ToList();

        return Ok(ApiResponse<IList<UserResponseDto>>.Ok(combined));
    }
}
