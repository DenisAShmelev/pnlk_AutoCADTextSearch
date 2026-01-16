using System;

namespace AutoCADTextSearch
{
    public class SearchResult
    {
        public string TextType { get; set; } = string.Empty;
        public string TextContent { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Layer { get; set; } = string.Empty;
        public string Handle { get; set; } = string.Empty;
        
        public override string ToString()
        {
            return $"{TextType}: {TextContent}";
        }
    }
}