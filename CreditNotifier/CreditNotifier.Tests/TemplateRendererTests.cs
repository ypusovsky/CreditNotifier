using CreditNotifier.Domain.Rendering;

namespace CreditNotifier.Tests
{
    public class TemplateRendererTests
    {
        [Fact]
        public void Replaces_all_placeholders()
        {
            var template = "Dear {Name}, pay {Amount} by {DueDate}. Ref {Creditnumber}.";
            var values = new Dictionary<string, string>
            {
                ["Name"] = "Anna",
                ["Amount"] = "250.00 EUR",
                ["DueDate"] = "3 December 2026",
                ["Creditnumber"] = "VC-1001"
            };
            var text = TemplateRenderer.Render(template, values);
            Assert.Equal("Dear Anna, pay 250.00 EUR by 3 December 2026. Ref VC-1001.", text);
        }
        [Fact]
        public void Throws_when_value_is_missing()
        {
            var values = new Dictionary<string, string>();
            Assert.Throws<InvalidOperationException>(() => TemplateRenderer.Render("Dear {Name}", values));
        }
        [Fact]
        public void Throws_when_brace_is_not_closed()
        {
            var values = new Dictionary<string, string> { ["Name"] = "Anna" };
            Assert.Throws<InvalidOperationException>(() => TemplateRenderer.Render("Dear {Name", values));
        }
    }
}
