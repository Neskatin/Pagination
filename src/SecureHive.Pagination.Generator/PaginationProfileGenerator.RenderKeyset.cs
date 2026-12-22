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
    private static void RenderKeysetCursorMethods(StringBuilder builder, ProfileModel profile)
    {
        builder.Append("    private static IQueryable<").Append(profile.EntityType).Append("> ApplyAfterCursor(IQueryable<").Append(profile.EntityType).AppendLine("> query, SecureHive.Pagination.KeysetPaginationRequest request)");
        builder.AppendLine("    {");
        foreach (var field in profile.Fields.Where(field => field.Sort))
        {
            builder.Append("        var ").Append(CursorValueName(field)).Append(" = request.Sorts.Any(sort => sort.Field == ").Append(Literal(field.InputName)).Append(") ? ReadCursorValue<").Append(field.FieldType).Append(">(request.After!, ").Append(Literal(field.InputName)).AppendLine(") : default!;");
        }
        builder.AppendLine("        return query.Where(entity =>");
        RenderCompositeKeysetExpression(builder, profile, direction: KeysetDirection.After, indent: "            ");
        builder.AppendLine(");");
        builder.AppendLine("    }");
        builder.AppendLine();

        builder.Append("    private static IQueryable<").Append(profile.EntityType).Append("> ApplyBeforeCursor(IQueryable<").Append(profile.EntityType).AppendLine("> query, SecureHive.Pagination.KeysetPaginationRequest request)");
        builder.AppendLine("    {");
        foreach (var field in profile.Fields.Where(field => field.Sort))
        {
            builder.Append("        var ").Append(CursorValueName(field)).Append(" = request.Sorts.Any(sort => sort.Field == ").Append(Literal(field.InputName)).Append(") ? ReadCursorValue<").Append(field.FieldType).Append(">(request.Before!, ").Append(Literal(field.InputName)).AppendLine(") : default!;");
        }
        builder.AppendLine("        return query.Where(entity =>");
        RenderCompositeKeysetExpression(builder, profile, direction: KeysetDirection.Before, indent: "            ");
        builder.AppendLine(");");
        builder.AppendLine("    }");
        builder.AppendLine();

        builder.Append("    private static SecureHive.Pagination.KeysetCursor CreateCursor(").Append(profile.EntityType).AppendLine(" entity, IReadOnlyList<SecureHive.Pagination.SortDescriptor> sorts)");
        builder.AppendLine("    {");
        builder.AppendLine("        var values = new List<SecureHive.Pagination.KeysetCursorValue>();");
        builder.AppendLine("        foreach (var sort in sorts)");
        builder.AppendLine("        {");
        builder.AppendLine("            switch (sort.Field)");
        builder.AppendLine("            {");
        foreach (var field in profile.Fields.Where(field => field.Sort))
        {
            builder.Append("                case ").Append(Literal(field.InputName)).AppendLine(":");
            builder.Append("                    values.Add(new SecureHive.Pagination.KeysetCursorValue { Field = sort.Field, Value = entity.")
                .Append(field.EntityPath)
                .AppendLine(" });");
            builder.AppendLine("                    break;");
        }
        builder.AppendLine("                default:");
        builder.AppendLine("                    throw new SecureHive.Pagination.PaginationConfigurationException($\"Keyset pagination by field '{sort.Field}' is not allowed.\");");
        builder.AppendLine("            }");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        return new SecureHive.Pagination.KeysetCursor { Values = values };");
        builder.AppendLine("    }");
        builder.AppendLine();

        builder.AppendLine("    private static TFieldValue ReadCursorValue<TFieldValue>(SecureHive.Pagination.KeysetCursor cursor, string field)");
        builder.AppendLine("    {");
        builder.AppendLine("        foreach (var value in cursor.Values)");
        builder.AppendLine("        {");
        builder.AppendLine("            if (value.Field == field)");
        builder.AppendLine("            {");
        builder.AppendLine("                return SecureHive.Pagination.PaginationValueConverter.Convert<TFieldValue>(value.Value);");
        builder.AppendLine("            }");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        throw new SecureHive.Pagination.PaginationConfigurationException($\"Keyset cursor does not contain a value for field '{field}'.\");");
        builder.AppendLine("    }");
        builder.AppendLine();
    }

    private static void RenderCompositeKeysetExpression(StringBuilder builder, ProfileModel profile, KeysetDirection direction, string indent)
    {
        var sortableFields = profile.Fields.Where(field => field.Sort).ToArray();
        for (var depth = 0; depth < sortableFields.Length; depth++)
        {
            if (depth > 0)
            {
                builder.AppendLine(" ||");
            }

            builder.Append(indent);
            builder.Append('(');
            for (var prefix = 0; prefix < depth; prefix++)
            {
                RenderEqualityGroup(builder, sortableFields, prefix);
                builder.Append(" && ");
            }

            RenderCompareGroup(builder, sortableFields, depth, direction);
            builder.Append(')');
        }
        builder.AppendLine();
    }

    private static void RenderEqualityGroup(StringBuilder builder, FieldModel[] sortableFields, int sortIndex)
    {
        builder.Append("(request.Sorts.Count > ").Append(sortIndex).Append(" && (");
        for (var index = 0; index < sortableFields.Length; index++)
        {
            var field = sortableFields[index];
            if (index > 0)
            {
                builder.Append(" || ");
            }

            builder.Append("(request.Sorts[").Append(sortIndex).Append("].Field == ").Append(Literal(field.InputName)).Append(" && ");
            RenderEqualityCompare(builder, field);
            builder.Append(')');
        }

        builder.Append("))");
    }

    private static void RenderCompareGroup(StringBuilder builder, FieldModel[] sortableFields, int sortIndex, KeysetDirection direction)
    {
        builder.Append("(request.Sorts.Count > ").Append(sortIndex).Append(" && (");
        for (var index = 0; index < sortableFields.Length; index++)
        {
            var field = sortableFields[index];
            if (index > 0)
            {
                builder.Append(" || ");
            }

            builder.Append("(request.Sorts[").Append(sortIndex).Append("].Field == ").Append(Literal(field.InputName)).Append(" && ");
            RenderKeysetCompare(builder, field, sortIndex, direction);
            builder.Append(')');
        }

        builder.Append("))");
    }

    private static void RenderEqualityCompare(StringBuilder builder, FieldModel field)
    {
        if (field.FieldType == "string")
        {
            builder.Append("string.Compare(entity.").Append(field.EntityPath).Append(", ").Append(CursorValueName(field)).Append(") == 0");
            return;
        }

        builder.Append("entity.").Append(field.EntityPath).Append(" == ").Append(CursorValueName(field));
    }

    private static void RenderKeysetCompare(StringBuilder builder, FieldModel field, int sortIndex, KeysetDirection direction)
    {
        var descendingOperator = direction == KeysetDirection.After ? "<" : ">";
        var ascendingOperator = direction == KeysetDirection.After ? ">" : "<";

        if (field.FieldType == "string")
        {
            builder.Append("(request.Sorts[").Append(sortIndex).Append("].Descending ? string.Compare(entity.")
                .Append(field.EntityPath)
                .Append(", ")
                .Append(CursorValueName(field))
                .Append(") ")
                .Append(descendingOperator)
                .Append(" 0 : string.Compare(entity.")
                .Append(field.EntityPath)
                .Append(", ")
                .Append(CursorValueName(field))
                .Append(") ")
                .Append(ascendingOperator)
                .Append(" 0)");
            return;
        }

        builder.Append("(request.Sorts[").Append(sortIndex).Append("].Descending ? entity.")
            .Append(field.EntityPath)
            .Append(' ')
            .Append(descendingOperator)
            .Append(' ')
            .Append(CursorValueName(field))
            .Append(" : entity.")
            .Append(field.EntityPath)
            .Append(' ')
            .Append(ascendingOperator)
            .Append(' ')
            .Append(CursorValueName(field))
            .Append(')');
    }

    private static string CursorValueName(FieldModel field) => "cursor_" + field.InputName.Replace(".", "_").Replace("-", "_");

    private enum KeysetDirection
    {
        After,
        Before
    }
}
