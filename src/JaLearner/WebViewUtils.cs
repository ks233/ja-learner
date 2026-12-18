using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ja_learner
{
    internal static class WebViewUtils
    {
        public static void SendMessage<T>(this WebView2 webview, string type, T content)
        {
            webview.CoreWebView2.PostWebMessageAsJson(
                JsonSerializer.Serialize(new
                {
                    type = type,
                    payload = content
                })
            );
        }
    }
}
