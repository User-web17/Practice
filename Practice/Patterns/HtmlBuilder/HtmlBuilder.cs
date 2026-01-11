using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.HtmlBuilder
{
    public class HtmlBuilder
    {
        HtmlElement he = new HtmlElement();
        public HtmlBuilder SetTag(string tagName)
        {
            he.TagName = tagName;
            return this;
        }

        public HtmlBuilder SetContent(string content)
        {
            he.Content = content;
            return this;
        }

        public HtmlBuilder AddChild(string tagName, string content)
        {
            var child = new HtmlElement { TagName = tagName, Content = content };

            he.Children.Add(child);

            return this;
        }

        public HtmlElement Build()
        {
            return he;
        }
    }
}
