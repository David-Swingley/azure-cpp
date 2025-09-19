using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Encodings.Web;

using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace CPP.Backend.Utilities.TagHelpers
{
    [HtmlTargetElement("pix-input", Attributes = "asp-for")]
    public class InputTagHelper : TagHelperBase
    {
        private static readonly CultureInfo DefaultCulture = CultureInfo.CreateSpecificCulture("en-US");

        [HtmlAttributeName("type")]
        public string InputTypeName { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            base.Process(context, output);

            output.TagName = "input";
            output.TagMode = TagMode.SelfClosing;

            output.AddClass("pix-input", HtmlEncoder.Default);

            if (InputTypeName != null)
            {
                output.CopyHtmlAttribute("type", context);
            }
            else
            {
                output.Attributes.Add("type", "text");
            }
            output.Attributes.Add("id", this.Name);
            output.Attributes.Add("name", this.Name);

            switch (Source.Model)
            {
                case DateTime dateTime:
                    output.Attributes.Add("value", dateTime.ToString("G", DefaultCulture));
                    output.Attributes.Add("data-old-value", dateTime.ToString("G", DefaultCulture));

                    break;
                default:
                    output.Attributes.Add("value", Source.Model);
                    output.Attributes.Add("data-old-value", Source.Model);

                    break;
            }

            if (!string.IsNullOrEmpty(Source.Metadata.DisplayName))
            {
                output.Attributes.Add("data-display-name", Source.Metadata.DisplayName);
            }

            string reqMsg = GetRequiredMessage(Source.ModelExplorer.Metadata.ValidatorMetadata);
            if (!string.IsNullOrWhiteSpace(reqMsg))
            {
                output.Attributes.Add("data-val-required-msg", reqMsg);
            }

            if (Source.Metadata.IsRequired)
            {
                output.Attributes.Add("required", true);
            }

            if (Source.Metadata.Placeholder != null)
            {
                output.Attributes.Add("placeholder", Source.Metadata.Placeholder);
            }

            var maxLength = GetMaxLength(Source.ModelExplorer.Metadata.ValidatorMetadata);
            if (maxLength > 0)
            {
                output.Attributes.Add("maxlength", maxLength);
            }

            var minLength = GetMinLength(Source.ModelExplorer.Metadata.ValidatorMetadata);
            if (minLength >= 0)
            {
                output.Attributes.Add("minlength", minLength);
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
