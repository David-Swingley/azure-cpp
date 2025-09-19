using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace CPP.Backend.Utilities.TagHelpers {
    [HtmlTargetElement("pix-text-area", Attributes = "asp-for")]
    public class TextAreaTagHelper : TagHelperBase {
        [HtmlAttributeName("asp-disabled")]
        public bool IsDisabled { get; set; } = false;

        public override void Process(TagHelperContext context, TagHelperOutput output) {
            base.Process(context, output);

            output.TagName = "div";
            output.AddClass("pix-text-area", HtmlEncoder.Default);
            output.TagMode = TagMode.StartTagAndEndTag;



            //if (!string.IsNullOrEmpty(Source.Metadata.DisplayName)){
            //    output.Attributes.Add("data-display-name", Source.Metadata.DisplayName);
            //}

            //string reqMsg = GetRequiredMessage(Source.ModelExplorer.Metadata.ValidatorMetadata);
            //if (!string.IsNullOrWhiteSpace(reqMsg)) {
            //    output.Attributes.Add("data-val-required-msg", reqMsg);
            //}


            //if (Source.Metadata.IsRequired) {
            //    output.Attributes.Add("required", true);
            //}

            //if (Source.Metadata.Placeholder != null) {
            //    output.Attributes.Add("placeholder", Source.Metadata.Placeholder.ToString());
            //}
            string disabled = "";
            if (IsDisabled) {
                disabled = "disabled='true'";
            }

            var maxLength = GetMaxLength(Source.ModelExplorer.Metadata.ValidatorMetadata);
            //if (maxLength > 0) {
            //    output.Attributes.Add("maxlength", maxLength);
            //}

            int optimalRows = maxLength / 200;

            StringBuilder sb = new StringBuilder();

            sb.Append($"<textarea id='{this.Name}' name='{this.Name}' {disabled} cols='1' rows='{optimalRows}' maxlength='{maxLength}' data-old-value='{this.Source.Model}' >");
            if (this.Source.Model != null) {
                sb.Append(this.Source.Model.ToString());
            }
            sb.Append("</textarea>");

            output.Content.SetHtmlContent(new HtmlString(sb.ToString()));
        }

        private static string GetRequiredMessage(IReadOnlyList<object> validatorMetadata) {
            for (var i = 0; i < validatorMetadata.Count; i++) {
                if (validatorMetadata[i] is RequiredAttribute requiredAttribute && (!string.IsNullOrWhiteSpace(requiredAttribute.ErrorMessage))) {
                    return requiredAttribute.ErrorMessage;
                }
            }
            return "";
        }

        private static int GetMaxLength(IReadOnlyList<object> validatorMetadata) {
            for (var i = 0; i < validatorMetadata.Count; i++) {
                if (validatorMetadata[i] is StringLengthAttribute stringLengthAttribute && stringLengthAttribute.MaximumLength > 0) {
                    return stringLengthAttribute.MaximumLength;
                }

                if (validatorMetadata[i] is MaxLengthAttribute maxLengthAttribute && maxLengthAttribute.Length > 0) {
                    return maxLengthAttribute.Length;
                }
            }
            return 0;
        }

        private static int GetMinLength(IReadOnlyList<object> validatorMetadata) {
            for (var i = 0; i < validatorMetadata.Count; i++) {
                if (validatorMetadata[i] is StringLengthAttribute stringLengthAttribute && stringLengthAttribute.MinimumLength > 0) {
                    return stringLengthAttribute.MaximumLength;
                }

                if (validatorMetadata[i] is MinLengthAttribute minLengthAttribute && minLengthAttribute.Length > 0) {
                    return minLengthAttribute.Length;
                }
            }
            return 0;
        }
    }
}
