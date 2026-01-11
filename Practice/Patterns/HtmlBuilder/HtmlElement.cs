using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.HtmlBuilder
{
    public class HtmlElement
    {
        public string TagName { get; set; } = null!;
        public string Content { get; set; } = null!;
        public List<HtmlElement> Children { get; set; } = new List<HtmlElement> { };

        public override string ToString()
        {
            return $"Tag Name: <{TagName}>\nContent: {Content}";
        }
        public string ToStringChild()
        {
            return $"Tag Name: <{TagName}>\n\tContent: {Content}";
        }
        public void GetChildren()
        {
            Console.WriteLine("Children:");
            foreach (HtmlElement helement in Children)
            {
                Console.WriteLine($"\t{helement.ToStringChild()}");
            }
        }
    }
}
