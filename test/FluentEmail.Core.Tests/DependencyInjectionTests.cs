using FluentEmail.Core;
using Microsoft.Extensions.DependencyInjection;

namespace FluentEmail.Core.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public async Task EmailCarriesTheProviderThatResolvedIt()
    {
        var services = new ServiceCollection();
        services.AddFluentEmail("johno@test.com");
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var email = scope.ServiceProvider.GetRequiredService<IFluentEmail>();

        email.Should().BeOfType<Email>().Which.Services.Should().BeSameAs(scope.ServiceProvider);
    }

    [Fact]
    public void EmailCreatedWithoutDependencyInjectionHasNoProvider()
    {
        ((Email)Email.From("johno@test.com")).Services.Should().BeNull();
    }
}
