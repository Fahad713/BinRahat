using AutoMapper;
using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Mapping;

public static class MappingExtensions
{
    /// <summary>
    /// For Patch DTOs: a source value of null means "not sent", so the destination keeps its current value.
    /// </summary>
    public static IMappingExpression<TSource, TDestination> IgnoreNullSourceValues<TSource, TDestination>(
        this IMappingExpression<TSource, TDestination> expression)
    {
        expression.ForAllMembers(options => options.Condition((_, _, sourceMember) => sourceMember is not null));
        return expression;
    }

    /// <summary>
    /// For DTO → entity maps: Id, IsActive and the audit columns are never taken from user input
    /// (the database and <c>AuditSaveChangesInterceptor</c> own them).
    /// </summary>
    public static IMappingExpression<TSource, TDestination> IgnoreBaseEntityMembers<TSource, TDestination>(
        this IMappingExpression<TSource, TDestination> expression, bool ignoreId = true, bool ignoreIsActive = true)
        where TDestination : BaseEntity
    {
        if (ignoreId) expression.ForMember(d => d.Id, o => o.Ignore());
        if (ignoreIsActive) expression.ForMember(d => d.IsActive, o => o.Ignore());
        expression.ForMember(d => d.CreatedAt, o => o.Ignore());
        expression.ForMember(d => d.CreatedBy, o => o.Ignore());
        expression.ForMember(d => d.UpdatedAt, o => o.Ignore());
        expression.ForMember(d => d.UpdatedBy, o => o.Ignore());
        return expression;
    }
}
