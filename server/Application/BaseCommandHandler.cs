namespace Application;

public abstract class BaseCommandHandler<TCommand>(IAppDbContext dbContext,
                                                   IMapper mapper)
    : IRequestHandler<TCommand, IActionResult>
    where TCommand : IRequest<IActionResult>
{
    protected readonly IAppDbContext DbContext = dbContext;
    protected readonly IMapper Mapper = mapper;

    public abstract Task<IActionResult> Handle(
        TCommand request, CancellationToken cancellationToken);

    protected TDestination Map<TDestination>(object source)
    {
        if (source is IActionResult)
        {
            throw new InvalidOperationException("Cannot map IActionResult.");
        }
        return Mapper.Map<TDestination>(source)!;
    }

    protected IActionResult Ok(object value) => new OkObjectResult(value);
    protected IActionResult Ok() => new OkResult();
    protected IActionResult BadRequest(string message) =>
        new BadRequestObjectResult(message);
    protected IActionResult NotFound(string message) =>
        new NotFoundObjectResult(message);
}
