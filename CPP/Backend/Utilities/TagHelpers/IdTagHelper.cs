using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Text.Encodings.Web;

namespace CPP.Backend.Utilities.TagHelpers {
    [HtmlTargetElement("pix-id", Attributes = "asp-for")]
    public class IdTagHelper : TagHelperBase {
        public override void Process(TagHelperContext context, TagHelperOutput output) {
            base.Process(context, output);

            output.TagName = "input";
            output.AddClass("pix-id", HtmlEncoder.Default);
            output.Attributes.Add("type", "hidden");
            output.Attributes.Add("id", this.Name);
            output.Attributes.Add("name", this.Name);

            if (Source.Model == null) {
                output.Attributes.Add("value", 0);
                output.Attributes.Add("data-old-value", 0);
            }
            else {
                output.Attributes.Add("value", Source.Model);
                output.Attributes.Add("data-old-value", Source.Model);
            }

            output.TagMode = TagMode.SelfClosing;
        }
    }
}
