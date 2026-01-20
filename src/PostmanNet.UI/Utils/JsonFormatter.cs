namespace PostmanNet.UI.Utils;

/// <summary>
/// Utility for applying JSON syntax highlighting to RichTextBox
/// </summary>
public static class JsonFormatter
{
    private static readonly Color KeyColor = Color.FromArgb(0, 0, 255);        // Blue
    private static readonly Color StringColor = Color.FromArgb(163, 21, 21);   // Red
    private static readonly Color NumberColor = Color.FromArgb(9, 134, 88);    // Green
    private static readonly Color BooleanColor = Color.FromArgb(0, 0, 255);    // Blue
    private static readonly Color NullColor = Color.FromArgb(128, 128, 128);   // Gray
    
    public static void ApplySyntaxHighlighting(RichTextBox richTextBox, string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return;
        
        richTextBox.SuspendLayout();
        
        try
        {
            // Reset formatting
            richTextBox.SelectAll();
            richTextBox.SelectionColor = Color.Black;
            richTextBox.DeselectAll();
            
            int index = 0;
            bool inString = false;
            bool isKey = false;
            int stringStart = 0;
            
            while (index < json.Length)
            {
                char c = json[index];
                
                if (c == '"' && (index == 0 || json[index - 1] != '\\'))
                {
                    if (!inString)
                    {
                        // Start of string
                        inString = true;
                        stringStart = index;
                        
                        // Check if this is a key (followed by :)
                        int colonIndex = FindNextNonWhitespace(json, index + 1);
                        isKey = colonIndex != -1 && json[colonIndex] == ':';
                    }
                    else
                    {
                        // End of string
                        inString = false;
                        int length = index - stringStart + 1;
                        
                        richTextBox.Select(stringStart, length);
                        richTextBox.SelectionColor = isKey ? KeyColor : StringColor;
                    }
                }
                else if (!inString)
                {
                    // Check for numbers
                    if (char.IsDigit(c) || c == '-')
                    {
                        int numStart = index;
                        while (index < json.Length && (char.IsDigit(json[index]) || json[index] == '.' || json[index] == '-' || json[index] == 'e' || json[index] == 'E'))
                        {
                            index++;
                        }
                        
                        richTextBox.Select(numStart, index - numStart);
                        richTextBox.SelectionColor = NumberColor;
                        index--;
                    }
                    // Check for boolean
                    else if (index + 4 <= json.Length && json.Substring(index, 4) == "true")
                    {
                        richTextBox.Select(index, 4);
                        richTextBox.SelectionColor = BooleanColor;
                        index += 3;
                    }
                    else if (index + 5 <= json.Length && json.Substring(index, 5) == "false")
                    {
                        richTextBox.Select(index, 5);
                        richTextBox.SelectionColor = BooleanColor;
                        index += 4;
                    }
                    // Check for null
                    else if (index + 4 <= json.Length && json.Substring(index, 4) == "null")
                    {
                        richTextBox.Select(index, 4);
                        richTextBox.SelectionColor = NullColor;
                        index += 3;
                    }
                }
                
                index++;
            }
            
            richTextBox.DeselectAll();
        }
        finally
        {
            richTextBox.ResumeLayout();
        }
    }
    
    private static int FindNextNonWhitespace(string text, int startIndex)
    {
        for (int i = startIndex; i < text.Length; i++)
        {
            if (!char.IsWhiteSpace(text[i]))
                return i;
        }
        return -1;
    }
}
