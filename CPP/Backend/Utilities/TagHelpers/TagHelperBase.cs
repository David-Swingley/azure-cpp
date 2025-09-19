using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CPP.Backend.Utilities.TagHelpers { 
    public interface ITagHelperBase {
        ModelExpression Source { get; set; }
    }

    public abstract class TagHelperBase : TagHelper, ITagHelperBase {
        [HtmlAttributeName("asp-for")]
        public ModelExpression Source { get; set; }

        internal string Name {
            get {
                string name = SplitAndCamel(Source.Name);
                return name;
            }
        }


        private string SplitAndCamel(string name) {
            string temp = "";

            var props = name.Split('.');
            foreach(string s in props) {
                temp += "." + CamelCase(s);
            }
            temp = temp.Remove(0, 1);

            return temp;
        }

        private string CamelCase(string s) {
            var x = s.Replace("_", "");
            if (x.Length == 0) return "";
            x = Regex.Replace(x, "([A-Z])([A-Z]+)($|[A-Z])",
                m => m.Groups[1].Value + m.Groups[2].Value.ToLower() + m.Groups[3].Value);
            return char.ToLower(x[0]) + x.Substring(1);
        }
    }
}
