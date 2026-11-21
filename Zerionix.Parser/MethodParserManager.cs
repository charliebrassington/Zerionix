using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Zerionix.Domain.Models;
using Zerionix.GlobalStore.Interfaces;
using Zerionix.Parser.ConverterParsers;
using Zerionix.Parser.Interfaces;
using Zerionix.Parser.Interfaces.EntrypointParser;

namespace Zerionix.Parser
{
    public class MethodParserManager : IMethodParserManager
    {
        private readonly IMethodParser _methodParser;
        private readonly IMethodGlobalStoreManager _methodGlobalStoreManager;
        private readonly IEntrypointDiscoveryParser _entrypointDiscoveryParser;
        private readonly IMethodSemanticStoreManager _methodSemanticStoreManager;

        public MethodParserManager(
            IMethodParser methodParser, 
            IMethodGlobalStoreManager methodGlobalStoreManager,
            IEntrypointDiscoveryParser entrypointDiscoveryParser,
            IMethodSemanticStoreManager methodSemanticStoreManager)
        {
            _methodParser = methodParser;
            _methodGlobalStoreManager = methodGlobalStoreManager;
            _entrypointDiscoveryParser = entrypointDiscoveryParser;
            _methodSemanticStoreManager = methodSemanticStoreManager;
        }

        public List<MethodGlobalStore> HandleMethodParsing()
        {
            var methodGlobalStoreList = new List<MethodGlobalStore>();

            var entrypointMethods = _entrypointDiscoveryParser.GetEntryPoints();

            foreach (var method in entrypointMethods)
            {
                HandleMethodCallParsing(method, methodGlobalStoreList);
            }

            return methodGlobalStoreList;
        }

        private void HandleMethodCallParsing(MethodDeclarationSyntax target, List<MethodGlobalStore> methodGlobalStoreList, MethodGlobalStore? targetMethodGlobalStore = null)
        {
            var methodGlobalStore = targetMethodGlobalStore ?? new MethodGlobalStore();

            var semanticModel = _methodSemanticStoreManager.GetSemanticModelFromMethod(target);

            if (semanticModel == null)
                return;

            _methodParser.ParseMethod(target, semanticModel, methodGlobalStore);

            if (methodGlobalStore.MethodState == MethodParsingState.WaitingForMethodCall)
            {
                HandleNestedMethodCallParsing(methodGlobalStore, methodGlobalStoreList);

                _methodParser.ParseMethod(target, semanticModel, methodGlobalStore);
            }

            if (methodGlobalStore.MethodState == MethodParsingState.Completed)
            {
                methodGlobalStoreList.Add(methodGlobalStore);
            }
        }

        private void HandleNestedMethodCallParsing(MethodGlobalStore methodGlobalStore, List<MethodGlobalStore> methodGlobalStoreList)
        {
            if (methodGlobalStore.CurrentMethodCall == null)
            {
                return;
            }

            var methodCallSymbol = _methodSemanticStoreManager.GetMethodDeclarationFromMethodSymbol(methodGlobalStore.CurrentMethodCall.MethodSymbol);

            if (methodCallSymbol == null)
            {
                return;
            }

            var methodGlobalStoreNested = new MethodGlobalStore();

            MethodArgumentConverter.AddArgumentsToMethodStore(methodGlobalStoreNested, methodGlobalStore.CurrentMethodCall.ArgumentList);

            HandleMethodCallParsing(methodCallSymbol, methodGlobalStoreList, methodGlobalStoreNested);

            MethodReturnConverter.AddReturnValuesToMethodStore(methodGlobalStore, methodGlobalStoreNested.ReturnValues);

            if (methodGlobalStore.CurrentMethodCall.Return.ObjectName != null)
            {
                var symbolicValues = _methodGlobalStoreManager.FetchObjectSymbolicValues(methodGlobalStoreNested.SymbolicValueList, methodGlobalStore.CurrentMethodCall.Return.ObjectName);
                methodGlobalStore.SymbolicValueList.AddRange(symbolicValues);
            }

            methodGlobalStore.MethodState = MethodParsingState.Continue;
        }
    }
}
