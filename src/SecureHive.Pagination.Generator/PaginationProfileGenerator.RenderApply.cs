using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace SecureHive.Pagination.Generator;

/// <summary>
/// Generates strongly typed pagination helpers for types marked with <c>PaginationProfileAttribute</c>.
/// </summary>
public sealed partial class PaginationProfileGenerator
{
    private static void RenderFields(StringBuilder builder, ProfileModel profile)
    {
        builder.AppendLine("    private static readonly IReadOnlyCollection<SecureHive.Pagination.PaginationFieldDefinition> Fields = new SecureHive.Pagination.PaginationFieldDefinition[]");
        builder.AppendLine("    {");

        foreach (var field in profile.Fields)
        {
            builder
                .Append("        new(")
                .Append(Literal(field.InputName))
                .Append(", ")
                .Append(Literal(field.EntityPath))
                .Append(", ")
                .Append(field.Filters)
                .Append(", ")
                .Append(field.Sort ? "true" : "false")
                .Append(", ")
                .Append(field.Group ? "true" : "false")
                .AppendLine("),");
        }

        builder.AppendLine("    };");
        builder.AppendLine();
        builder.AppendLine("    /// <summary>");
        builder.AppendLine("    /// Gets the pagination fields configured for this profile.");
        builder.AppendLine("    /// </summary>");
        builder.AppendLine("    /// <returns>The configured pagination fields.</returns>");
        builder.AppendLine("    public static IReadOnlyCollection<SecureHive.Pagination.PaginationFieldDefinition> GetFields() => Fields;");
        builder.AppendLine();
        builder.AppendLine("    private static readonly IReadOnlyDictionary<string, SecureHive.Pagination.PaginationFieldDefinition> FieldMap = Fields.ToDictionary(field => field.InputName);");
        builder.AppendLine();
    }

    private static void RenderApplyMethods(StringBuilder builder, ProfileModel profile)
    {
        builder.AppendLine("    /// <summary>");
        builder.AppendLine("    /// Applies validation, filtering, sorting, and offset paging to a query.");
        builder.AppendLine("    /// </summary>");
        builder.AppendLine("    /// <param name=\"source\">The query to apply the request to.</param>");
        builder.AppendLine("    /// <param name=\"request\">The pagination request to apply.</param>");
        builder.AppendLine("    /// <returns>The query with filtering, sorting, and paging applied.</returns>");
        builder.Append("    public static IQueryable<").Append(profile.EntityType).Append("> ApplyTo(IQueryable<").Append(profile.EntityType).AppendLine("> source, SecureHive.Pagination.PaginationRequest request)");
        builder.AppendLine("    {");
        builder.AppendLine("        var query = ApplyToWithoutPaging(source, request);");
        builder.AppendLine("        var page = SecureHive.Pagination.PaginationPage.NormalizePage(request.Page);");
        builder.AppendLine("        var pageSize = SecureHive.Pagination.PaginationPage.NormalizePageSize(request.PageSize);");
        builder.AppendLine("        return ApplyPaging(query, page, pageSize);");
        builder.AppendLine("    }");
        builder.AppendLine();

        builder.AppendLine("    /// <summary>");
        builder.AppendLine("    /// Applies validation, filtering, and sorting to a query without applying offset paging.");
        builder.AppendLine("    /// </summary>");
        builder.AppendLine("    /// <param name=\"source\">The query to apply the request to.</param>");
        builder.AppendLine("    /// <param name=\"request\">The pagination request to apply.</param>");
        builder.AppendLine("    /// <returns>The query with filtering and sorting applied.</returns>");
        builder.Append("    public static IQueryable<").Append(profile.EntityType).Append("> ApplyToWithoutPaging(IQueryable<").Append(profile.EntityType).AppendLine("> source, SecureHive.Pagination.PaginationRequest request)");
        builder.AppendLine("    {");
        builder.AppendLine("        Validate(request);");
        builder.AppendLine("        var query = source;");
        builder.AppendLine("        foreach (var filter in request.Filters)");
        builder.AppendLine("        {");
        builder.AppendLine("            query = ApplyFilter(query, filter);");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        return ApplySorting(query, request.Sorts);");
        builder.AppendLine("    }");
        builder.AppendLine();

        builder.AppendLine("    /// <summary>");
        builder.AppendLine("    /// Executes an offset pagination request and returns a paged result.");
        builder.AppendLine("    /// </summary>");
        builder.AppendLine("    /// <param name=\"source\">The query to apply the request to.</param>");
        builder.AppendLine("    /// <param name=\"request\">The pagination request to execute.</param>");
        builder.AppendLine("    /// <returns>The paged result.</returns>");
        builder.Append("    public static SecureHive.Pagination.PagedResult<").Append(profile.EntityType).Append("> ToPagedResult(IQueryable<").Append(profile.EntityType).AppendLine("> source, SecureHive.Pagination.PaginationRequest request)");
        builder.AppendLine("    {");
        builder.AppendLine("        var page = SecureHive.Pagination.PaginationPage.NormalizePage(request.Page);");
        builder.AppendLine("        var pageSize = SecureHive.Pagination.PaginationPage.NormalizePageSize(request.PageSize);");
        builder.AppendLine("        var filtered = ApplyToWithoutPaging(source, request);");
        builder.AppendLine("        var totalCount = filtered.Count();");
        builder.AppendLine("        var items = ApplyPaging(filtered, page, pageSize).ToList();");
        builder.Append("        return new SecureHive.Pagination.PagedResult<").Append(profile.EntityType).AppendLine(">(items, page, pageSize, totalCount);");
        builder.AppendLine("    }");
        builder.AppendLine();

        builder.AppendLine("    /// <summary>");
        builder.AppendLine("    /// Executes a keyset pagination request and returns a cursor-based paged result.");
        builder.AppendLine("    /// </summary>");
        builder.AppendLine("    /// <param name=\"source\">The query to apply the request to.</param>");
        builder.AppendLine("    /// <param name=\"request\">The keyset pagination request to execute.</param>");
        builder.AppendLine("    /// <returns>The keyset paged result.</returns>");
        builder.Append("    public static SecureHive.Pagination.KeysetPagedResult<").Append(profile.EntityType).Append("> ToKeysetPagedResult(IQueryable<").Append(profile.EntityType).AppendLine("> source, SecureHive.Pagination.KeysetPaginationRequest request)");
        builder.AppendLine("    {");
        builder.AppendLine("        Validate(request);");
        builder.AppendLine("        var pageSize = SecureHive.Pagination.PaginationPage.NormalizePageSize(request.PageSize);");
        builder.AppendLine("        var query = source;");
        builder.AppendLine("        foreach (var filter in request.Filters)");
        builder.AppendLine("        {");
        builder.AppendLine("            query = ApplyFilter(query, filter);");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        if (request.After is not null)");
        builder.AppendLine("        {");
        builder.AppendLine("            query = ApplyAfterCursor(query, request);");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        if (request.Before is not null)");
        builder.AppendLine("        {");
        builder.AppendLine("            query = ApplyBeforeCursor(query, request);");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        // Backward requests read in reverse order so that the items closest to the cursor are taken.");
        builder.AppendLine("        var isBackward = request.Before is not null;");
        builder.AppendLine("        IReadOnlyList<SecureHive.Pagination.SortDescriptor> sorts = isBackward");
        builder.AppendLine("            ? request.Sorts.Select(sort => sort with { Descending = !sort.Descending }).ToArray()");
        builder.AppendLine("            : request.Sorts;");
        builder.AppendLine("        query = ApplySorting(query, sorts);");
        builder.AppendLine("        var items = query.Take(pageSize + 1).ToList();");
        builder.AppendLine("        var hasExtraItem = items.Count > pageSize;");
        builder.AppendLine("        if (hasExtraItem)");
        builder.AppendLine("        {");
        builder.AppendLine("            items.RemoveAt(items.Count - 1);");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        if (isBackward)");
        builder.AppendLine("        {");
        builder.AppendLine("            items.Reverse();");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        return new SecureHive.Pagination.KeysetPagedResult<").Append(profile.EntityType).AppendLine(">(");
        builder.AppendLine("            items,");
        builder.AppendLine("            pageSize,");
        builder.AppendLine("            items.Count == 0 ? null : CreateCursor(items[^1], request.Sorts),");
        builder.AppendLine("            items.Count == 0 ? null : CreateCursor(items[0], request.Sorts),");
        builder.AppendLine("            isBackward || hasExtraItem,");
        builder.AppendLine("            isBackward ? hasExtraItem : request.After is not null);");
        builder.AppendLine("    }");
        builder.AppendLine();

        RenderApplyPaging(builder, profile);
        RenderApplyFilter(builder, profile);
        RenderApplySorting(builder, profile);
        RenderKeysetCursorMethods(builder, profile);
    }

    private static void RenderApplyPaging(StringBuilder builder, ProfileModel profile)
    {
        builder.Append("    private static IQueryable<").Append(profile.EntityType).Append("> ApplyPaging(IQueryable<").Append(profile.EntityType).AppendLine("> query, int page, int pageSize)");
        builder.AppendLine("    {");
        builder.AppendLine("        // Skip only accepts int offsets, so pages beyond that range are treated as empty.");
        builder.AppendLine("        var offset = (page - 1L) * pageSize;");
        builder.AppendLine("        return offset > int.MaxValue");
        builder.AppendLine("            ? query.Where(entity => false)");
        builder.AppendLine("            : query.Skip((int)offset).Take(pageSize);");
        builder.AppendLine("    }");
        builder.AppendLine();
    }
}
