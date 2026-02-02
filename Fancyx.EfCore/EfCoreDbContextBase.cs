using Fancyx.Assemblies;
using Fancyx.Core;
using Fancyx.Core.Authorization;
using Fancyx.Core.Interfaces;
using Fancyx.EfCore.BaseEntity;
using Fancyx.SnowflakeId;
using Fancyx.Utils.Expressions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Fancyx.EfCore
{
    public class EfCoreDbContextBase : DbContext
    {
        private static readonly Type _softDeleteType = typeof(IHasDeletionFlagProperty);
        private static readonly Type _onModelType = typeof(IDbContextOnModelCreating);
        private static readonly Type _tenantType = typeof(ITenant);

        protected IServiceProvider ServiceProvider { get; }

        public EfCoreDbContextBase(DbContextOptions options, IServiceProvider serviceProvider) : base(options)
        {
            ServiceProvider = serviceProvider;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //加载IDbContextOnModelCreating实现类
            var modelCreatingTypes = AssemblyLoader.All.SelectMany(x => x.ExportedTypes.Where(t => !t.IsInterface && t.IsAssignableTo(_onModelType)));
            foreach (var modelCreatingType in modelCreatingTypes)
            {
                var modelCreatingInstance = Activator.CreateInstance(modelCreatingType);
                var modelCreatingMethod = _onModelType.GetMethod(nameof(IDbContextOnModelCreating.OnModelCreating));
                modelCreatingMethod!.Invoke(modelCreatingInstance, [modelBuilder]);
            }

            base.OnModelCreating(modelBuilder);
            ApplyDataQueryFilter(modelBuilder);
        }

        protected virtual void ApplyDataQueryFilter(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                LambdaExpression? lambda = GetSoftDeleteQueryFitler(entityType.ClrType);
                if (MultiTenancyVars.IsEnabled && _tenantType.IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var property = Expression.Property(parameter, nameof(ITenant.TenantId));
                    var tenantProviderExpression = Expression.Call(Expression.Constant(this), typeof(EfCoreDbContextBase).GetMethod(nameof(GetCurrentTenantId))!);
                    var condition = Expression.Equal(property, tenantProviderExpression);
                    lambda ??= Expression.Lambda(condition, parameter);
                    if (lambda != null)
                    {
                        var filter2 = Expression.Lambda(condition, parameter);
                        var parameter1 = lambda.Parameters[0];
                        lambda = Expression.Lambda(Expression.AndAlso(new SwapVisitor(parameter1, filter2.Parameters[0]).Visit(lambda.Body)!, filter2.Body), filter2.Parameters);
                    }
                }

                if (lambda != null)
                {
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
        }

        public string? GetCurrentTenantId()
        {
            return TenantManager.Current;
        }

        public override int SaveChanges()
        {
            ApplyAuditValues();
            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditValues();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditValues();
            return base.SaveChangesAsync(cancellationToken);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ApplyAuditValues();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        /// <summary>
        /// 应用审计值填充
        /// </summary>
        private void ApplyAuditValues()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                var entity = entry.Entity;
                switch (entry.State)
                {
                    case EntityState.Added:
                        if (entity is IHasCreationProperty creationEntity)
                        {
                            if (creationEntity.CreationTime == default)
                            {
                                creationEntity.CreationTime = DateTime.Now;
                            }

                            creationEntity.CreatorId ??= UserManager.Current;
                        }
                        if (entity is ITenant entityWithTenant)
                        {
                            entityWithTenant.TenantId ??= TenantManager.Current;
                        }
                        if (entity is Entity<long> longBaseEntity)
                        {
                            if (longBaseEntity.Id <= 0)
                            {
                                longBaseEntity.Id = IdGenerater.Instance.NextId();
                            }
                        }
                        if (entity is Entity<Guid> guidBaseEntity)
                        {
                            if (guidBaseEntity.Id == default || guidBaseEntity.Id == Guid.Empty)
                            {
                                guidBaseEntity.Id = Guid.NewGuid();
                            }
                        }
                        break;

                    case EntityState.Modified:
                        if (entity is IHasModificationProperty auditedEntity)
                        {
                            auditedEntity.LastModificationTime = DateTime.Now;
                            auditedEntity.LastModifierId = UserManager.Current;
                        }
                        break;

                    case EntityState.Deleted:
                        if (entity is IHasDeletionProperty fullAuditedEntity)
                        {
                            fullAuditedEntity.IsDeleted = true;
                            fullAuditedEntity.DeletionTime = DateTime.Now;
                            fullAuditedEntity.DeleterId = UserManager.Current;
                        }
                        break;
                }
            }
        }

        protected static LambdaExpression? GetSoftDeleteQueryFitler(Type entityType)
        {
            if (!_softDeleteType.IsAssignableFrom(entityType)) return null;

            var parameter = Expression.Parameter(entityType, "e");
            var property = Expression.Property(parameter, nameof(IHasDeletionFlagProperty.IsDeleted));
            var condition = Expression.Equal(property, Expression.Constant(false));
            return Expression.Lambda(condition, parameter);
        }
    }
}