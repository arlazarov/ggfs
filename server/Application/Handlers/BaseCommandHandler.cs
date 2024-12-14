namespace Application;

public abstract class BaseCommandHandler<TCommand>
    : IRequestHandler<TCommand, IActionResult>
    where TCommand : IRequest<IActionResult>
{
    protected readonly IAppDbContext DbContext;
    protected readonly IMapper Mapper;

    protected BaseCommandHandler(IAppDbContext dbContext, IMapper mapper)
    {
        DbContext = dbContext;
        Mapper = mapper;
    }

    public abstract Task<IActionResult> Handle(
        TCommand request, CancellationToken cancellationToken);
    protected TDestination Map<TDestination>(object source)
    {
        return Mapper.Map<TDestination>(source)!;
    }

    protected async Task SaveEntityAsync<TEntity>(
        TEntity entity, CancellationToken cancellationToken)
        where TEntity : class
    {
        DbContext.Set<TEntity>().Add(entity);
        await DbContext.SaveChangesAsync(cancellationToken);
    }
    protected IActionResult Ok(object value) => new OkObjectResult(value);
    protected IActionResult BadRequest(string message) =>
        new BadRequestObjectResult(message);
    protected IActionResult NotFound(string message) =>
        new NotFoundObjectResult(message);
}
