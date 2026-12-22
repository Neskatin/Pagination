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
    private static string Literal(string value) => SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(value)).ToFullString();

    private sealed class ProfileModel
    {
        public ProfileModel(string name, string? ns, string accessibility, bool isStatic, string entityType, ImmutableArray<FieldModel> fields)
        {
            Name = name;
            Namespace = ns;
            Accessibility = accessibility;
            IsStatic = isStatic;
            EntityType = entityType;
            Fields = fields;
        }

        public string Name { get; }

        public string? Namespace { get; }

        public string Accessibility { get; }

        public bool IsStatic { get; }

        public string EntityType { get; }

        public ImmutableArray<FieldModel> Fields { get; }

        public string NamespacePrefix => Namespace is null ? string.Empty : Namespace.Replace('.', '_') + "_";
    }

    private sealed class FieldModel
    {
        public FieldModel(string inputName, string entityPath, string fieldType, string filters, int filtersValue, bool sort, bool group)
        {
            InputName = inputName;
            EntityPath = entityPath;
            FieldType = fieldType;
            Filters = filters;
            FiltersValue = filtersValue;
            Sort = sort;
            Group = group;
        }

        public string InputName { get; }

        public string EntityPath { get; }

        public string FieldType { get; }

        public string Filters { get; }

        public int FiltersValue { get; }

        public bool Sort { get; }

        public bool Group { get; }

        public bool HasFilter(string name)
        {
            var value = name switch
            {
                "Equals" => 1 << 0,
                "NotEquals" => 1 << 1,
                "Contains" => 1 << 2,
                "StartsWith" => 1 << 3,
                "EndsWith" => 1 << 4,
                "GreaterThan" => 1 << 5,
                "GreaterThanOrEqual" => 1 << 6,
                "LessThan" => 1 << 7,
                "LessThanOrEqual" => 1 << 8,
                "In" => 1 << 9,
                _ => 0
            };

            return (FiltersValue & value) != 0;
        }
    }
}
