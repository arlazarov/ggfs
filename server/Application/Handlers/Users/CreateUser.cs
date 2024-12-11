using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Dtos.Users;
using Shared.Models;

namespace Application.Users;

public record CreateUserCommand(UserDto Dto) : IRequest<RequestResponse<int>>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, RequestResponse<int>>
{
    private readonly IAppDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;

    public CreateUserCommandHandler(
        IAppDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher; _mapper = mapper;
    }

    public async Task<RequestResponse<int>> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var user = _mapper.Map<User>(request.Dto);
        if (user is null) throw new InvalidOperationException("Mapping result cannot be null.");

        user.HashedPassword = _passwordHasher.HashPassword(user, request.Dto.Password);

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(ct);

        return new RequestResponse<int>(true, Response: user.Id);
    }
}
