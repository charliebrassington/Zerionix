using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;
using Zerionix.Domain.Models;
using Zerionix.GlobalStore.Interfaces;

namespace Zerionix.GlobalStore.GlobalSemanticManager
{
    public class MethodSemanticStoreManager : IMethodSemanticStoreManager
    {
        private readonly List<MethodSemantic> _methodSemantics;

        public MethodSemanticStoreManager()
        {
            _methodSemantics = [];
        }

        public IReadOnlyList<MethodSemantic> MethodSemantics => _methodSemantics.AsReadOnly();

        public SemanticModel? GetSemanticModelFromMethod(MethodDeclarationSyntax target)
        {
            return _methodSemantics.First(ms => ms.MethodDeclarationList.Contains(target)).SemanticTreeModel;
        }

        public MethodDeclarationSyntax? GetMethodDeclarationFromMethodSymbol(IMethodSymbol methodSymbol)
        {
            return _methodSemantics
                    .SelectMany(m => m.MethodDeclarationList)
                    .FirstOrDefault(methodDeclaration => methodSymbol.DeclaringSyntaxReferences
                        .Any(r => r.GetSyntax() == methodDeclaration));
        }

        public List<MethodDeclarationSyntax> GetAllMethodDeclarations()
        {
            return _methodSemantics.SelectMany(ms => ms.MethodDeclarationList).ToList();
        }

        public void BuildSemantics(CSharpCompilation compilation, List<SyntaxTree> treeList)
        {
            _methodSemantics.AddRange(treeList.Select(tree => new MethodSemantic
            {
                SemanticTreeModel = compilation.GetSemanticModel(tree),
                MethodDeclarationList = tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().ToList()
            }));
        }
    }
}
