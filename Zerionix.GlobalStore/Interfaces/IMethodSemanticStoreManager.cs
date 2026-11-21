using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;
using Zerionix.Domain.Models;

namespace Zerionix.GlobalStore.Interfaces
{
    public interface IMethodSemanticStoreManager
    {
        IReadOnlyList<MethodSemantic> MethodSemantics { get; }
        SemanticModel? GetSemanticModelFromMethod(MethodDeclarationSyntax target);
        MethodDeclarationSyntax? GetMethodDeclarationFromMethodSymbol(IMethodSymbol methodSymbol);
        List<MethodDeclarationSyntax> GetAllMethodDeclarations();
        void BuildSemantics(CSharpCompilation compilation, List<SyntaxTree> treeList);
    }
}
