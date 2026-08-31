using Makr.Engine.Diagnostic.Interfaces;
using Makr.Engine.Generation.Helpers;
using Makr.Engine.Manifest.Models;

namespace Makr.Engine.Generation.Pipeline
{
    public sealed class RuleResolver
    {
        private List<TemplateRule> _rules = new List<TemplateRule>();

        private IDiagnosticWriter? _diagnostics;

        private ConditionEvaluator _conditionEvaluator = new ConditionEvaluator();

        public RuleResolver(List<TemplateRule> rules)
        {
            _rules = rules;
        }

        public RuleResolver(List<TemplateRule> rules, ConditionEvaluator conditionEvaluator)
        {
            _rules = rules;
            _conditionEvaluator = conditionEvaluator;
        }

        public RuleResolver(List<TemplateRule> rules, ConditionEvaluator conditionEvaluator, IDiagnosticWriter? diagnostics)
        {
            _rules = rules;
            _conditionEvaluator = conditionEvaluator;
            _diagnostics = diagnostics;
        }

        public RuleResolver(List<TemplateRule> rules, IDiagnosticWriter? diagnostics)
        {
            _rules = rules;
            _diagnostics = diagnostics;
        }

        public List<TemplateModifier> Resolve(Dictionary<string, object?> parameters)
        {
            List<TemplateModifier> modifiers = new List<TemplateModifier>();
            foreach (var rule in _rules)
            {
                bool conditionResult = _conditionEvaluator.Evaluate(rule.If, parameters);

                if (!conditionResult)
                    continue;

                foreach (var modifier in rule.Then)
                {
                    modifiers.Add(modifier);
                }
            }

            return modifiers;
        }

        public void SetRules(List<TemplateRule> rules)
        {
            if (_rules == rules) 
                return;

            _rules = rules;
        }

    }
}
