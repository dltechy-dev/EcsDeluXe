using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace EcsDeluXe.SourceGen;

[Generator]
public sealed class EcsGameGenerator : IIncrementalGenerator
{
    private const string _gameNamespaceName = "EcsDeluXe";
    private const string _componentNamespaceName = "EcsDeluXe.Components";

    private const string _gameClassName = "EcsGame";
    private const string _componentInterfaceName = "IEcsComponent";
    private const string _registryClassName = "ComponentRegistry";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValueProvider<Compilation> compilationProvider = context.CompilationProvider;

        context.RegisterSourceOutput(compilationProvider, Execute);
    }

    private static void Execute(SourceProductionContext context, Compilation compilation)
    {
        INamedTypeSymbol gameBase = compilation.GetTypeByMetadataName($"{_gameNamespaceName}.{_gameClassName}");

        INamedTypeSymbol componentInterface = compilation.GetTypeByMetadataName($"{_componentNamespaceName}.{_componentInterfaceName}");

        if (gameBase is null || componentInterface is null)
        {
            return;
        }

        ImmutableArray<INamedTypeSymbol>.Builder gameClasses = ImmutableArray.CreateBuilder<INamedTypeSymbol>();
        ImmutableArray<INamedTypeSymbol>.Builder componentTypes = ImmutableArray.CreateBuilder<INamedTypeSymbol>();

        ScanNamespace(compilation.Assembly.GlobalNamespace, gameBase, componentInterface, gameClasses, componentTypes);
        foreach (IAssemblySymbol assembly in compilation.SourceModule.ReferencedAssemblySymbols)
        {
            ScanNamespace(assembly.GlobalNamespace, gameBase, componentInterface, gameClasses, componentTypes);
        }

        foreach (INamedTypeSymbol gameClass in gameClasses)
        {
            Generate(context, gameClass, componentTypes.ToImmutableArray());
        }
    }

    private static void ScanNamespace(INamespaceSymbol namespaceName, INamedTypeSymbol gameBase, INamedTypeSymbol componentInterface, ImmutableArray<INamedTypeSymbol>.Builder gameClasses, ImmutableArray<INamedTypeSymbol>.Builder componentTypes)
    {
        foreach (INamespaceSymbol nestedNamespace in namespaceName.GetNamespaceMembers())
        {
            ScanNamespace(nestedNamespace, gameBase, componentInterface, gameClasses, componentTypes);
        }

        foreach (INamedTypeSymbol type in namespaceName.GetTypeMembers())
        {
            ScanType(type, gameBase, componentInterface, gameClasses, componentTypes);
        }
    }

    private static void ScanType(INamedTypeSymbol type, INamedTypeSymbol gameBase, INamedTypeSymbol componentInterface, ImmutableArray<INamedTypeSymbol>.Builder gameClasses, ImmutableArray<INamedTypeSymbol>.Builder componentTypes)
    {
        if (!type.IsAbstract)
        {
            if (type.TypeKind == TypeKind.Class && InheritsFrom(type, gameBase))
            {
                gameClasses.Add(type);
            }

            if (type.TypeKind == TypeKind.Struct && Implements(type, componentInterface))
            {
                componentTypes.Add(type);
            }
        }

        foreach (INamedTypeSymbol nested in type.GetTypeMembers())
        {
            ScanType(nested, gameBase, componentInterface, gameClasses, componentTypes);
        }
    }

    private static bool InheritsFrom(INamedTypeSymbol type, INamedTypeSymbol baseType)
    {
        for (INamedTypeSymbol current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current, baseType))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Implements(INamedTypeSymbol type, INamedTypeSymbol interfaceType)
    {
        foreach (INamedTypeSymbol iface in type.AllInterfaces)
        {
            if (SymbolEqualityComparer.Default.Equals(iface, interfaceType))
            {
                return true;
            }
        }

        return false;
    }

    private static void Generate(SourceProductionContext context, INamedTypeSymbol gameClass, ImmutableArray<INamedTypeSymbol> externalComponentTypesArray)
    {
        HashSet<INamedTypeSymbol> uniqueSymbols = new(externalComponentTypesArray, SymbolEqualityComparer.Default);
        List<INamedTypeSymbol> orderedSymbols = [.. uniqueSymbols];
        orderedSymbols.Sort(CompareTypeSymbols);

        string namespaceName = gameClass.ContainingNamespace.ToDisplayString();
        string className = gameClass.Name;

        StringBuilder sb = new();

        sb.AppendLine($$"""
using {{_gameNamespaceName}};
using {{_componentNamespaceName}};
using System;

namespace {{namespaceName}};

public sealed partial class {{className}} : {{_gameClassName}}
{
""");

        GenerateRegisterComponents(sb, orderedSymbols);

        sb.AppendLine("}");

        context.AddSource($"{className}.g.cs", SourceText.From(sb.ToString(), Encoding.UTF8));
    }

    private static int CompareTypeSymbols(INamedTypeSymbol a, INamedTypeSymbol b)
    {
        string aName = a.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        string bName = b.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        return string.CompareOrdinal(aName, bName);
    }

    private static void GenerateRegisterComponents(StringBuilder sb, List<INamedTypeSymbol> orderedSymbols)
    {
        sb.AppendLine($$"""
    protected override void RegisterComponents()
    {
        {{_registryClassName}}.Register([
""");

        foreach (INamedTypeSymbol symbol in orderedSymbols)
        {
            sb.Append("            typeof(");
            sb.Append(symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));
            sb.AppendLine("),");
        }

        sb.AppendLine($$"""
        ]);

        {{_registryClassName}}.Register([
""");

        for (int symbolIndex = 0; symbolIndex < orderedSymbols.Count; symbolIndex++)
        {
            string componentType = orderedSymbols[symbolIndex].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            sb.Append("            static () => new ComponentStorage<");
            sb.Append(componentType);
            sb.AppendLine(">(),");
        }

        sb.AppendLine($$"""
        ]);
    }
""");
    }
}
