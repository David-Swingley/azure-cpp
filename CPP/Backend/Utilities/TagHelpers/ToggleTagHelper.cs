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
    [HtmlTargetElement("pix-toggle", Attributes = "asp-for")]
    public class ToggleTagHelper : TagHelperBase {

        [HtmlAttributeName("asp-disabled")]
        public bool IsDisabled { get; set; } = false;

        public override void Process(TagHelperContext context, TagHelperOutput output) {
            base.Process(context, output);

            output.TagName = "div";
            output.AddClass("pix-toggle", HtmlEncoder.Default);
            output.TagMode = TagMode.StartTagAndEndTag;

            string displayName = "";
            if (!string.IsNullOrEmpty(Source.Metadata.DisplayName)) {
                displayName = " data-display-name='" + Source.Metadata.DisplayName + "' ";
            }

            string c = "";
            if (Source.Model != null && ((bool)Source.Model)) {
                c = " checked ";
            }

            StringBuilder sb = new StringBuilder();


            string disabled = "";
            if (IsDisabled) {
                disabled = "disabled='true'";
            }


            sb.Append($"<input type='checkbox' id='{this.Name}' name='{this.Name}' {disabled} value='{this.Source.Model}' data-old-value='{this.Source.Model}' {displayName} {c}>");
            sb.Append($"<label class='container' for='{this.Name}'>");
                sb.Append("<span class='labels'></span>");
                sb.Append("<span class='switch'></span>");
            sb.Append("</label>");


            output.Content.SetHtmlContent(new HtmlString(sb.ToString()));
        }
    }
}
