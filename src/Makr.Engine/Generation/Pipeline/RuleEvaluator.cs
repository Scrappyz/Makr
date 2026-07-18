using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Makr.Engine.Diagnostic.Interfaces;
using Makr.Engine.Generation.Models;
using Makr.Engine.Manifest.Models;

namespace Makr.Engine.Generation.Pipeline
{
    public sealed class RuleEvaluator
    {
        private List<TemplateRule> _rules = new List<TemplateRule>();

        private IDiagnosticWriter? _diagnostics;

        public RuleEvaluator(List<TemplateRule> rules)
        {
            _rules = rules;
        }

        public RuleEvaluator(List<TemplateRule> rules, IDiagnosticWriter? diagnostics)
        {
            _rules = rules;
            _diagnostics = diagnostics;
        }

        private bool EvaluateSingleCondition(TemplateCondition condition, Dictionary<string, object?> parameters)
        {
            if (condition.Operator == )
        }

        public void SetRules(List<TemplateRule> rules)
        {
            if (_rules == rules) 
                return;

            _result = false;
            _hasEvaluated = false;
            _rules = rules;
        }

    }
}
