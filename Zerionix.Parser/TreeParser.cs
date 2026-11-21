using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Zerionix.Domain.Models;
using Zerionix.GlobalStore.GlobalSemanticManager;
using Zerionix.GlobalStore.Interfaces;
using Zerionix.Parser.Interfaces;


namespace Zerionix.Parser
{
    public class TreeParser : ITreeParser
    {
        private readonly IMethodParserManager _methodParserManager;
        private readonly IMethodSemanticStoreManager _methodSemanticStoreManager;

        public TreeParser(IMethodParserManager methodParserManager, IMethodSemanticStoreManager methodSemanticStoreManager)
        {
            _methodParserManager = methodParserManager;
            _methodSemanticStoreManager = methodSemanticStoreManager;
        }

        public List<MethodGlobalStore> ParseTrees(List<SyntaxTree> treeList)
        {
            var references = new[]
            {
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(Enumerable).Assembly.Location)
            };

            var compilation = CSharpCompilation.Create("Analysis", treeList, references);
            var methodList = treeList.SelectMany(t => t.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>()).ToList();

            _methodSemanticStoreManager.BuildSemantics(compilation, treeList);

            var methodGlobalStoreList = _methodParserManager.HandleMethodParsing();

            return methodGlobalStoreList;
        }
    }
}
