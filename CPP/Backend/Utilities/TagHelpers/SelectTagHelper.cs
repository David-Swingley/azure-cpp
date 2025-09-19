using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace CPP.Backend.Utilities.TagHelpers {
    [HtmlTargetElement("pix-select", Attributes = "asp-for")]
    [HtmlTargetElement("pix-select", Attributes = "asp-items")]
    public class SelectTagHelper : TagHelperBase {

        [HtmlAttributeName("asp-multiple")]
        public bool AllowMultiple { get; set; } = false;

        private ICollection<string> _currentValues;

        protected IHtmlGenerator Generator { get; }

        [HtmlAttributeNotBound]
        [ViewContext]
        public ViewContext ViewContext { get; set; }

        [HtmlAttributeName("asp-items")]
        public IEnumerable<SelectListItem> Items { get; set; }

        public SelectTagHelper(IHtmlGenerator generator) {
            Generator = generator;
        }

        public override void Init(TagHelperContext context) {
            base.Init(context);

            _currentValues = Generator.GetCurrentValues(ViewContext, Source.ModelExplorer, Source.Name, AllowMultiple);
        }

        public override void Process(TagHelperContext context, TagHelperOutput output) {
            base.Process(context, output);

            output.TagName = "select";
            output.AddClass("pix-select", HtmlEncoder.Default);

            output.Attributes.Add("id", this.Name);
            output.Attributes.Add("name", this.Name);

            output.Attributes.Add("value", Source.Model);
            output.Attributes.Add("data-old-value", Source.Model);

            if (!string.IsNullOrEmpty(Source.Metadata.DisplayName)){
                output.Attributes.Add("data-display-name", Source.Metadata.DisplayName);
            }

            string reqMsg = GetRequiredMessage(Source.ModelExplorer.Metadata.ValidatorMetadata);
            if (!string.IsNullOrWhiteSpace(reqMsg)) {
                output.Attributes.Add("data-val-required-msg", reqMsg);
            }

            if (Source.Metadata.IsRequired) {
                output.Attributes.Add("required", true);
            }

            if (Source.Metadata.Placeholder != null) {
                output.Attributes.Add("placeholder", Source.Metadata.Placeholder.ToString());
            }

            var items = Items ?? Enumerable.Empty<SelectListItem>();

            var tagBuilder = Generator.GenerateSelect(
                ViewContext,
                Source.ModelExplorer,
                optionLabel: null,
                expression: Source.Name,
                selectList: items,
                currentValues: _currentValues,
                allowMultiple: AllowMultiple,
                htmlAttributes: null);

            if (tagBuilder != null) {
                output.MergeAttributes(tagBuilder);
                output.Attributes.RemoveAll("data-val");
                output.Attributes.RemoveAll("data-val-required");
                if (tagBuilder.HasInnerHtml) {
                    output.PostContent.AppendHtml(tagBuilder.InnerHtml);
                }
            }
        }

        private static string GetRequiredMessage(IReadOnlyList<object> validatorMetadata) {
            for (var i = 0; i < validatorMetadata.Count; i++) {
                if (validatorMetadata[i] is RequiredAttribute requiredAttribute && (!string.IsNullOrWhiteSpace(requiredAttribute.ErrorMessage))) {
                    return requiredAttribute.ErrorMessage;
                }
            }
            return "";
        }

    }
}
