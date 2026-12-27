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
    private static void RenderApplyFilter(StringBuilder builder, ProfileModel profile)
    {
        builder.Append("    private static IQueryable<").Append(profile.EntityType).Append("> ApplyFilter(IQueryable<").Append(profile.EntityType).AppendLine("> query, SecureHive.Pagination.FilterDescriptor filter)");
        builder.AppendLine("    {");
        builder.AppendLine("        switch (filter.Field)");
        builder.AppendLine("        {");

        foreach (var field in profile.Fields.Where(field => field.FiltersValue != 0))
        {
            builder.Append("            case ").Append(Literal(field.InputName)).AppendLine(":");
            builder.AppendLine("                switch (filter.Operator)");
            builder.AppendLine("                {");
            RenderFilterCase(builder, field, "Equals", "==");
            RenderFilterCase(builder, field, "NotEquals", "!=");
            RenderFilterCase(builder, field, "GreaterThan", ">");
            RenderFilterCase(builder, field, "GreaterThanOrEqual", ">=");
            RenderFilterCase(builder, field, "LessThan", "<");
            RenderFilterCase(builder, field, "LessThanOrEqual", "<=");
            RenderStringFilterCase(builder, field, "Contains", "Contains");
            RenderStringFilterCase(builder, field, "StartsWith", "StartsWith");
            RenderStringFilterCase(builder, field, "EndsWith", "EndsWith");
            RenderInFilterCase(builder, field);
            builder.AppendLine("                    default:");
            builder.AppendLine("                        throw new SecureHive.Pagination.PaginationConfigurationException($\"Filter operator '{filter.Operator}' is not allowed for field '{filter.Field}'.\");");
            builder.AppendLine("                }");
        }

        builder.AppendLine("            default:");
        builder.AppendLine("                throw new SecureHive.Pagination.PaginationConfigurationException($\"Filtering by field '{filter.Field}' is not configured.\");");
        builder.AppendLine("        }");
        builder.AppendLine("    }");
        builder.AppendLine();
    }

    private static void RenderFilterCase(StringBuilder builder, FieldModel field, string operatorName, string csharpOperator)
    {
        if (!field.HasFilter(operatorName))
        {
            return;
        }

        builder.Append("                    case SecureHive.Pagination.PaginationFilterOperator.")
            .Append(operatorName)
            .AppendLine(":");
        builder.AppendLine("                    {");
        builder.Append("                        var value = SecureHive.Pagination.PaginationValueConverter.Convert<")
            .Append(field.FieldType)
            .AppendLine(">(filter.Value);");
        builder.Append("                        return query.Where(entity => entity.")
            .Append(field.EntityPath)
            .Append(' ')
            .Append(csharpOperator)
            .AppendLine(" value);");
        builder.AppendLine("                    }");
    }

    private static void RenderStringFilterCase(StringBuilder builder, FieldModel field, string operatorName, string methodName)
    {
        if (!field.HasFilter(operatorName))
        {
            return;
        }

        builder.Append("                    case SecureHive.Pagination.PaginationFilterOperator.")
            .Append(operatorName)
            .AppendLine(":");
        builder.AppendLine("                    {");
        builder.AppendLine("                        var value = SecureHive.Pagination.PaginationValueConverter.Convert<string>(filter.Value);");
        builder.Append("                        return query.Where(entity => entity.")
            .Append(field.EntityPath)
            .Append('.')
            .Append(methodName)
            .AppendLine("(value));");
        builder.AppendLine("                    }");
    }

    private static void RenderInFilterCase(StringBuilder builder, FieldModel field)
    {
        if (!field.HasFilter("In"))
        {
            return;
        }

        builder.AppendLine("                    case SecureHive.Pagination.PaginationFilterOperator.In:");
        builder.AppendLine("                    {");
        builder.Append("                        var values = SecureHive.Pagination.PaginationValueConverter.ConvertArray<")
            .Append(field.FieldType)
            .AppendLine(">(filter.Value);");
        // Called explicitly because C# 14 binds values.Contains(...) to the span overload, which expression interpreters cannot run.
        builder.Append("                        return query.Where(entity => System.Linq.Enumerable.Contains(values, entity.")
            .Append(field.EntityPath)
            .AppendLine("));");
        builder.AppendLine("                    }");
    }

    private static void RenderApplySorting(StringBuilder builder, ProfileModel profile)
    {
        builder.Append("    private static IQueryable<").Append(profile.EntityType).Append("> ApplySorting(IQueryable<").Append(profile.EntityType).AppendLine("> query, IReadOnlyList<SecureHive.Pagination.SortDescriptor> sorts)");
        builder.AppendLine("    {");
        builder.Append("        IOrderedQueryable<").Append(profile.EntityType).AppendLine(">? ordered = null;");
        builder.AppendLine("        for (var index = 0; index < sorts.Count; index++)");
        builder.AppendLine("        {");
        builder.AppendLine("            var sort = sorts[index];");
        builder.AppendLine("            var first = index == 0;");
        builder.AppendLine("            switch (sort.Field)");
        builder.AppendLine("            {");

        foreach (var field in profile.Fields.Where(field => field.Sort))
        {
            builder.Append("                case ").Append(Literal(field.InputName)).AppendLine(":");
            builder.Append("                    ordered = sort.Descending ? (first ? query.OrderByDescending(entity => entity.")
                .Append(field.EntityPath)
                .Append(") : ordered!.ThenByDescending(entity => entity.")
                .Append(field.EntityPath)
                .Append(")) : (first ? query.OrderBy(entity => entity.")
                .Append(field.EntityPath)
                .Append(") : ordered!.ThenBy(entity => entity.")
                .Append(field.EntityPath)
                .AppendLine("));");
            builder.AppendLine("                    break;");
        }

        builder.AppendLine("                default:");
        builder.AppendLine("                    throw new SecureHive.Pagination.PaginationConfigurationException($\"Sorting by field '{sort.Field}' is not allowed.\");");
        builder.AppendLine("            }");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        return ordered ?? query;");
        builder.AppendLine("    }");
        builder.AppendLine();
    }
}
