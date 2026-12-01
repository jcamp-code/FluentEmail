using System;

namespace FluentEmail.RazorComponents.Tests
{
    public class WelcomeModel
    {
        public string Name { get; set; }
    }

    public class ScopedGreeting
    {
        public Guid Id { get; } = Guid.NewGuid();
    }
}
