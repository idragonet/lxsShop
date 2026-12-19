using Ganss.Xss;

namespace lxsShop.Web.Extension
{
    /// <summary>
    /// 富文本 HTML XSS 清洗工具
    /// </summary>
    public static class HtmlSanitizerHelper
    {
        private static readonly HtmlSanitizer Sanitizer = CreateSanitizer();

        private static HtmlSanitizer CreateSanitizer()
        {
            var sanitizer = new HtmlSanitizer();
            sanitizer.AllowedAttributes.Add("class");
            sanitizer.AllowedAttributes.Add("style");
            sanitizer.AllowedAttributes.Add("target");
            sanitizer.AllowedAttributes.Add("title");
            sanitizer.AllowedAttributes.Add("alt");
            sanitizer.AllowedAttributes.Add("width");
            sanitizer.AllowedAttributes.Add("height");
            return sanitizer;
        }

        public static string Sanitize(string html)
        {
            if (string.IsNullOrEmpty(html))
            {
                return string.Empty;
            }

            return Sanitizer.Sanitize(html);
        }
    }
}
