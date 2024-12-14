using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos.Users;

namespace Application.Users;

public record CreateUserCommand(UserDto Dto) : IRequest<IActionResult>;

public class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, IActionResult>
{
    private readonly IAppDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;

    public CreateUserCommandHandler(IAppDbContext dbContext,
                                    IPasswordHasher<User> passwordHasher,
                                    IMapper mapper)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    public async Task<IActionResult> Handle(CreateUserCommand request,
                                            CancellationToken ct)
    {
        var user = _mapper.Map<User>(request.Dto)!;
        user.HashedPassword =
            _passwordHasher.HashPassword(user, request.Dto.Password);

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(ct);

        return new OkObjectResult(user.Id);
    }
}
