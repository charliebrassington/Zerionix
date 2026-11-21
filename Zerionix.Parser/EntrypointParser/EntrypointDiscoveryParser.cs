using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;
using Zerionix.Domain.Models;
using Zerionix.GlobalStore.Interfaces;
using Zerionix.Parser.Interfaces.EntrypointParser;

namespace Zerionix.Parser.EntrypointParser
{
    public class EntrypointDiscoveryParser : IEntrypointDiscoveryParser
    {
        private readonly IMethodSemanticStoreManager _methodSemanticStoreManager;

        public EntrypointDiscoveryParser(IMethodSemanticStoreManager methodSemanticStoreManager)
        {
            _methodSemanticStoreManager = methodSemanticStoreManager;
        }

        public List<MethodDeclarationSyntax> GetEntryPoints()
        {
            var allMethods = _methodSemanticStoreManager.GetAllMethodDeclarations();

            var calledMethods = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);

            foreach (var methodSemantic in _methodSemanticStoreManager.MethodSemantics)
            {
                var semanticModel = methodSemantic.SemanticTreeModel;

                if (semanticModel is null)
                    continue;

                ParseMethodSemantic(methodSemantic, semanticModel, calledMethods);
            }

            return allMethods.Where(method => IsMethodEntrypoint(method, calledMethods)).ToList();
        }

        private void ParseMethodSemantic(MethodSemantic methodSemantic, SemanticModel semanticModel, HashSet<IMethodSymbol> calledMethods)
        {
            foreach (var method in methodSemantic.MethodDeclarationList)
            {
                foreach (var invocation in method.DescendantNodes().OfType<InvocationExpressionSyntax>())
                {
                    var symbol = semanticModel.GetSymbolInfo(invocation).Symbol as IMethodSymbol;

                    if (symbol is not null)
                    {
                        calledMethods.Add(symbol.OriginalDefinition);
                    }
                }
            }
        }

        private bool IsMethodEntrypoint(MethodDeclarationSyntax method, HashSet<IMethodSymbol> calledMethods)
        {
            var semanticModel = _methodSemanticStoreManager.GetSemanticModelFromMethod(method);

            if (semanticModel is null)
                return false;

            var symbol = semanticModel.GetDeclaredSymbol(method);

            return symbol is not null && !calledMethods.Contains(symbol.OriginalDefinition, SymbolEqualityComparer.Default);
        }
    }
}
