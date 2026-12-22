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
    private static ProfileModel? GetProfile(GeneratorSyntaxContext context)
    {
        var classDeclaration = (ClassDeclarationSyntax)context.Node;
        if (context.SemanticModel.GetDeclaredSymbol(classDeclaration) is not INamedTypeSymbol symbol)
        {
            return null;
        }

        var profileAttribute = symbol.GetAttributes().FirstOrDefault(attribute => IsAttribute(attribute, ProfileAttributeName));
        if (profileAttribute is null)
        {
            return null;
        }

        var entityType = ReadProfileEntityType(profileAttribute, symbol);
        if (entityType is null)
        {
            return null;
        }

        var fields = profileAttribute.ConstructorArguments.Length == 0
            ? ReadPropertyFields(entityType)
            : symbol.GetAttributes()
                .Where(attribute => IsAttribute(attribute, FieldAttributeName))
                .Select(attribute => ReadClassField(attribute, entityType))
                .Where(field => field is not null)
                .Cast<FieldModel>()
                .ToImmutableArray();

        var ns = symbol.ContainingNamespace.IsGlobalNamespace
            ? null
            : symbol.ContainingNamespace.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat).Replace("global::", string.Empty);

        return new ProfileModel(
            symbol.Name,
            ns,
            GetAccessibility(symbol),
            symbol.IsStatic,
            entityType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            fields);
    }

    private static INamedTypeSymbol? ReadProfileEntityType(AttributeData profileAttribute, INamedTypeSymbol profileType)
    {
        if (profileAttribute.ConstructorArguments.Length == 0)
        {
            return profileType;
        }

        if (profileAttribute.ConstructorArguments.Length == 1 &&
            profileAttribute.ConstructorArguments[0].Value is INamedTypeSymbol entityType)
        {
            return entityType;
        }

        return null;
    }

    private static FieldModel? ReadClassField(AttributeData attribute, INamedTypeSymbol entityType)
    {
        if (attribute.ConstructorArguments.Length != 2 ||
            attribute.ConstructorArguments[0].Value is not string inputName ||
            attribute.ConstructorArguments[1].Value is not string entityPath)
        {
            return null;
        }

        var fieldType = ResolveFieldType(entityType, entityPath);
        if (fieldType is null)
        {
            return null;
        }

        var options = ReadFieldOptions(attribute);
        return new FieldModel(
            inputName,
            entityPath,
            fieldType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            options.Filters,
            options.FiltersValue,
            options.Sort,
            options.Group);
    }

    private static ImmutableArray<FieldModel> ReadPropertyFields(INamedTypeSymbol entityType)
    {
        var fields = ImmutableArray.CreateBuilder<FieldModel>();
        ReadPropertyFields(entityType, entityType, string.Empty, fields, ImmutableHashSet.Create<INamedTypeSymbol>(SymbolEqualityComparer.Default));
        return fields.ToImmutable();
    }

    private static void ReadPropertyFields(
        INamedTypeSymbol rootEntityType,
        INamedTypeSymbol currentType,
        string pathPrefix,
        ImmutableArray<FieldModel>.Builder fields,
        ImmutableHashSet<INamedTypeSymbol> visitedTypes)
    {
        if (visitedTypes.Contains(currentType))
        {
            return;
        }

        visitedTypes = visitedTypes.Add(currentType);
        foreach (var property in currentType.GetMembers().OfType<IPropertySymbol>())
        {
            if (property.IsStatic)
            {
                continue;
            }

            var propertyPath = CombinePath(pathPrefix, property.Name);
            foreach (var attribute in property.GetAttributes().Where(attribute => IsAttribute(attribute, FieldAttributeName)))
            {
                var field = ReadPropertyField(attribute, rootEntityType, property, propertyPath);
                if (field is not null)
                {
                    fields.Add(field);
                }
            }

            if (property.Type is INamedTypeSymbol nestedType && CanReadNestedFields(nestedType))
            {
                ReadPropertyFields(rootEntityType, nestedType, propertyPath, fields, visitedTypes);
            }
        }
    }

    private static FieldModel? ReadPropertyField(AttributeData attribute, INamedTypeSymbol rootEntityType, IPropertySymbol property, string propertyPath)
    {
        if (attribute.ConstructorArguments.Length > 2)
        {
            return null;
        }

        var inputName = attribute.ConstructorArguments.Length > 0
            ? attribute.ConstructorArguments[0].Value as string
            : null;
        var relativePath = attribute.ConstructorArguments.Length > 1
            ? attribute.ConstructorArguments[1].Value as string
            : null;
        var entityPath = string.IsNullOrWhiteSpace(relativePath)
            ? propertyPath
            : CombinePath(propertyPath, relativePath!);

        var fieldType = ResolveFieldType(rootEntityType, entityPath);
        if (fieldType is null)
        {
            return null;
        }

        var options = ReadFieldOptions(attribute);
        return new FieldModel(
            string.IsNullOrWhiteSpace(inputName) ? property.Name : inputName!,
            entityPath,
            fieldType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            options.Filters,
            options.FiltersValue,
            options.Sort,
            options.Group);
    }

    private static FieldOptions ReadFieldOptions(AttributeData attribute)
    {
        var filtersValue = 0;
        var filters = "SecureHive.Pagination.PaginationFilterOperations.None";
        var sort = false;
        var group = false;

        foreach (var argument in attribute.NamedArguments)
        {
            switch (argument.Key)
            {
                case "Filters":
                    filtersValue = argument.Value.Value is int intValue ? intValue : 0;
                    filters = $"(SecureHive.Pagination.PaginationFilterOperations){filtersValue}";
                    break;
                case "Sort":
                    sort = argument.Value.Value is true;
                    break;
                case "Group":
                    group = argument.Value.Value is true;
                    break;
            }
        }

        return new FieldOptions(filters, filtersValue, sort, group);
    }

    private static bool CanReadNestedFields(INamedTypeSymbol type)
    {
        return type.SpecialType == SpecialType.None &&
               type.TypeKind is TypeKind.Class or TypeKind.Struct &&
               type.ContainingNamespace.ToDisplayString() != "System";
    }

    private static string CombinePath(string prefix, string name) => string.IsNullOrEmpty(prefix) ? name : prefix + "." + name;

    private readonly struct FieldOptions
    {
        public FieldOptions(string filters, int filtersValue, bool sort, bool group)
        {
            Filters = filters;
            FiltersValue = filtersValue;
            Sort = sort;
            Group = group;
        }

        public string Filters { get; }

        public int FiltersValue { get; }

        public bool Sort { get; }

        public bool Group { get; }
    }

    private static ITypeSymbol? ResolveFieldType(ITypeSymbol entityType, string entityPath)
    {
        var current = entityType;
        foreach (var memberName in entityPath.Split('.'))
        {
            var member = current.GetMembers(memberName).FirstOrDefault(candidate =>
                candidate is IPropertySymbol or IFieldSymbol);

            current = member switch
            {
                IPropertySymbol property => property.Type,
                IFieldSymbol field => field.Type,
                _ => null!
            };

            if (current is null)
            {
                return null;
            }
        }

        return current;
    }

    private static bool IsAttribute(AttributeData attribute, string metadataName) => attribute.AttributeClass?.ToDisplayString() == metadataName;

    private static string GetAccessibility(INamedTypeSymbol symbol)
    {
        return symbol.DeclaredAccessibility switch
        {
            Accessibility.Public => "public",
            Accessibility.Internal => "internal",
            Accessibility.Private => "private",
            _ => "internal"
        };
    }
}
