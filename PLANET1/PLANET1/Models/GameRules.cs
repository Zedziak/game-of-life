using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PLANET1.Models
{
    public class GameRules
    {
        public HashSet<int> Born { get; } = new HashSet<int>();
        public HashSet<int> Survive { get; } = new HashSet<int>();

        private string _ruleString;
        public string RuleString
        {
            get => _ruleString;
            set
            {
                if (_ruleString != value)
                {
                    _ruleString = value;
                    ParseRuleString(_ruleString);
                }
            }
        }

        public GameRules(string initialRules)
        {
            RuleString = initialRules;
        }

        private void ParseRuleString(string rules)
        {
            Born.Clear();
            Survive.Clear();

            try
            {
                string[] parts = rules.Split('/');
                string bornPart = parts[0].ToUpper().Replace("B", "");
                string survivePart = parts[1].ToUpper().Replace("S", "");

                foreach (char c in bornPart)
                {
                    Born.Add(int.Parse(c.ToString()));
                }
                foreach (char c in survivePart)
                {
                    Survive.Add(int.Parse(c.ToString()));
                }
            }
            catch (Exception)
            {
                Born.Clear();
                Survive.Clear();
                Born.Add(3);
                Survive.Add(2);
                Survive.Add(3);
            }
        }
    }
}
