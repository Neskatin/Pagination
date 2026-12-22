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
    private static void RenderValidation(StringBuilder builder, ProfileModel profile)
    {
        builder.AppendLine("    /// <summary>");
        builder.AppendLine("    /// Validates that an offset pagination request uses only fields and operations allowed by this profile.");
        builder.AppendLine("    /// </summary>");
        builder.AppendLine("    /// <param name=\"request\">The pagination request to validate.</param>");
        builder.AppendLine("    /// <exception cref=\"SecureHive.Pagination.PaginationConfigurationException\">Thrown when the request uses an unconfigured field or disallowed operation.</exception>");
        builder.AppendLine("    public static void Validate(SecureHive.Pagination.PaginationRequest request)");
        builder.AppendLine("    {");
        builder.AppendLine("        foreach (var filter in request.Filters)");
        builder.AppendLine("        {");
        builder.AppendLine("            switch (filter.Field)");
        builder.AppendLine("            {");
        foreach (var field in profile.Fields.Where(field => field.FiltersValue != 0))
        {
            builder.Append("                case ").Append(Literal(field.InputName)).AppendLine(":");
            builder.Append("                    if (");
            RenderAllowedOperatorCondition(builder, field);
            builder.AppendLine(")");
            builder.AppendLine("                    {");
            builder.AppendLine("                        break;");
            builder.AppendLine("                    }");
            builder.AppendLine("                    throw new SecureHive.Pagination.PaginationConfigurationException($\"Filter operator '{filter.Operator}' is not allowed for field '{filter.Field}'.\");");
        }
        builder.AppendLine("                default:");
        builder.AppendLine("                    throw new SecureHive.Pagination.PaginationConfigurationException($\"Filtering by field '{filter.Field}' is not configured.\");");
        builder.AppendLine("            }");
        builder.AppendLine("        }");
        builder.AppendLine();
        RenderFieldPermissionValidation(builder, profile, "sort", "Sorts", "Sorting", "sort.Field", field => field.Sort);
        builder.AppendLine();
        RenderFieldPermissionValidation(builder, profile, "group", "Groups", "Grouping", "group.Field", field => field.Group);
        builder.AppendLine("    }");
        builder.AppendLine();
        RenderKeysetValidation(builder, profile);
    }

    private static void RenderKeysetValidation(StringBuilder builder, ProfileModel profile)
    {
        builder.AppendLine("    /// <summary>");
        builder.AppendLine("    /// Validates that a keyset pagination request uses only fields and operations allowed by this profile.");
        builder.AppendLine("    /// </summary>");
        builder.AppendLine("    /// <param name=\"request\">The keyset pagination request to validate.</param>");
        builder.AppendLine("    /// <exception cref=\"SecureHive.Pagination.PaginationConfigurationException\">Thrown when the request uses an unconfigured field, a disallowed operation, or an invalid cursor.</exception>");
        builder.AppendLine("    public static void Validate(SecureHive.Pagination.KeysetPaginationRequest request)");
        builder.AppendLine("    {");
        builder.AppendLine("        foreach (var filter in request.Filters)");
        builder.AppendLine("        {");
        builder.AppendLine("            switch (filter.Field)");
        builder.AppendLine("            {");
        foreach (var field in profile.Fields.Where(field => field.FiltersValue != 0))
        {
            builder.Append("                case ").Append(Literal(field.InputName)).AppendLine(":");
            builder.Append("                    if (");
            RenderAllowedOperatorCondition(builder, field);
            builder.AppendLine(")");
            builder.AppendLine("                    {");
            builder.AppendLine("                        break;");
            builder.AppendLine("                    }");
            builder.AppendLine("                    throw new SecureHive.Pagination.PaginationConfigurationException($\"Filter operator '{filter.Operator}' is not allowed for field '{filter.Field}'.\");");
        }
        builder.AppendLine("                default:");
        builder.AppendLine("                    throw new SecureHive.Pagination.PaginationConfigurationException($\"Filtering by field '{filter.Field}' is not configured.\");");
        builder.AppendLine("            }");
        builder.AppendLine("        }");
        builder.AppendLine();
        RenderFieldPermissionValidation(builder, profile, "sort", "Sorts", "Sorting", "sort.Field", field => field.Sort);
        builder.AppendLine();
        RenderFieldPermissionValidation(builder, profile, "group", "Groups", "Grouping", "group.Field", field => field.Group);
        builder.AppendLine();
        builder.AppendLine("        if (request.Sorts.Count == 0)");
        builder.AppendLine("        {");
        builder.AppendLine("            throw new SecureHive.Pagination.PaginationConfigurationException(\"Keyset pagination requires at least one sort field.\");");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        if (request.After is not null && request.Before is not null)");
        builder.AppendLine("        {");
        builder.AppendLine("            throw new SecureHive.Pagination.PaginationConfigurationException(\"Keyset pagination cannot use both 'after' and 'before' cursors in the same request.\");");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        var cursor = request.After ?? request.Before;");
        builder.AppendLine("        if (cursor is not null)");
        builder.AppendLine("        {");
        builder.AppendLine("            foreach (var sort in request.Sorts)");
        builder.AppendLine("            {");
        builder.AppendLine("                if (!cursor.Values.Any(value => value.Field == sort.Field))");
        builder.AppendLine("                {");
        builder.AppendLine("                    throw new SecureHive.Pagination.PaginationConfigurationException($\"Keyset cursor does not contain a value for field '{sort.Field}'.\");");
        builder.AppendLine("                }");
        builder.AppendLine("            }");
        builder.AppendLine("        }");
        builder.AppendLine("    }");
    }

    private static void RenderAllowedOperatorCondition(StringBuilder builder, FieldModel field)
    {
        var operators = new[] { "Equals", "NotEquals", "Contains", "StartsWith", "EndsWith", "GreaterThan", "GreaterThanOrEqual", "LessThan", "LessThanOrEqual", "In" }
            .Where(field.HasFilter)
            .ToArray();

        for (var index = 0; index < operators.Length; index++)
        {
            if (index > 0)
            {
                builder.Append(" || ");
            }

            builder.Append("filter.Operator == SecureHive.Pagination.PaginationFilterOperator.").Append(operators[index]);
        }
    }

    private static void RenderFieldPermissionValidation(StringBuilder builder, ProfileModel profile, string itemName, string collectionName, string operationName, string fieldExpression, Func<FieldModel, bool> predicate)
    {
        builder.Append("        foreach (var ").Append(itemName).Append(" in request.").Append(collectionName).AppendLine(")");
        builder.AppendLine("        {");
        var fields = profile.Fields.Where(predicate).ToArray();
        builder.Append("            if (");
        if (fields.Length == 0)
        {
            builder.Append("false");
        }

        for (var index = 0; index < fields.Length; index++)
        {
            if (index > 0)
            {
                builder.Append(" || ");
            }

            builder.Append(fieldExpression).Append(" == ").Append(Literal(fields[index].InputName));
        }

        builder.AppendLine(")");
        builder.AppendLine("            {");
        builder.AppendLine("                continue;");
        builder.AppendLine("            }");
        builder.Append("            throw new SecureHive.Pagination.PaginationConfigurationException($\"")
            .Append(operationName)
            .Append(" by field '{")
            .Append(fieldExpression)
            .AppendLine("}' is not allowed.\");");
        builder.AppendLine("        }");
    }
}
