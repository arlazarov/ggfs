using AutoMapper;
using DataLibrary;
using MediatR;
using Shared.Models;
using Application.Common;

public abstract class BaseCommandHandlerTests<THandler, TCommand, TEntity>
    where THandler : class
    where TCommand : class, IRequest<IActionResult>
    where TEntity : class
{
    protected readonly IMapper Mapper;
    protected readonly AppDbContext DbContext;
    protected THandler Handler;

    protected BaseCommandHandlerTests(
        Func<AppDbContext, IMapper, THandler> createHandler,
        Action<AppDbContext>? configureDb = null)
    {
        DbContext =
            DbContextHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());

        configureDb?.Invoke(DbContext);
        Mapper = CreateMapper();
        Handler = createHandler(DbContext, Mapper);
    }

    private static IMapper CreateMapper(
        Action<IMapperConfigurationExpression>? additionalConfig = null)
    {
        var configuration = new MapperConfiguration(
            cfg =>
            {
                cfg.AddMaps(typeof(MappingProfile).Assembly);
                additionalConfig?.Invoke(cfg);
            });

        configuration.AssertConfigurationIsValid();
        return new Mapper(configuration);
    }

    protected TCommand PrepareCommand<TDto>(TDto dto)
        where TDto : IDto
    {
        return Activator.CreateInstance(typeof(TCommand), dto) as TCommand ??
               throw new InvalidOperationException(
                   $"Failed to create an instance of {typeof(TCommand).Name}.");
    }

    protected void VerifySavedEntity<TKey>(TKey entityId,
                                           Action<TEntity> assertions)
    {
        var savedEntity = DbContext.Set<TEntity>().Find(entityId);
        savedEntity.Should().NotBeNull(
            $"Entity of type {typeof(TEntity).Name} with ID {entityId} was not found.");
        assertions(savedEntity!);
    }

    protected TEntity AddToDb(TEntity entity)
    {
        DbContext.Set<TEntity>().Add(entity);
        DbContext.SaveChanges();
        return entity;
    }
}
