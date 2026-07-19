namespace PublicServiceManager.Models
{
    public class TemplateField
    {
        public string Name { get; set; } = "";

        public string Value { get; set; } = "";

        public string Type { get; set; } = "TextBox";

        public bool IsRequired { get; set; } = false;
    }
}