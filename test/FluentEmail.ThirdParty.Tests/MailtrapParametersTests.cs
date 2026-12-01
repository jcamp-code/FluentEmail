using System.Collections.Generic;
using FluentEmail.Core;
using FluentEmail.Mailtrap;

namespace FluentEmail.ThirdParty.Tests;

public class MailtrapParametersTests
{
    private static IEnumerable<string> Emails(Dictionary<string, object> parameters, string key) =>
        ((List<Dictionary<string, string>>)parameters[key]).Select(x => x["email"]);

    private static Dictionary<string, object> Build(IFluentEmail email) =>
        MailtrapSender.BuildMailtrapParameters(email, "template-id", new { Name = "Test" });

    [Fact]
    public void ToOnly_SetsToWithoutCcOrBcc()
    {
        var email = Email.From("from@test.com").To("to@test.com");

        var parameters = Build(email);

        Emails(parameters, "to").Should().Equal("to@test.com");
        parameters.Should().NotContainKey("cc");
        parameters.Should().NotContainKey("bcc");
    }

    [Fact]
    public void ToAndCc_SetsCcRecipients()
    {
        var email = Email.From("from@test.com").To("to@test.com").CC("cc@test.com");

        var parameters = Build(email);

        Emails(parameters, "to").Should().Equal("to@test.com");
        Emails(parameters, "cc").Should().Equal("cc@test.com");
        parameters.Should().NotContainKey("bcc");
    }

    [Fact]
    public void ToAndBccWithoutCc_SetsBccRecipients()
    {
        var email = Email.From("from@test.com").To("to@test.com").BCC("bcc@test.com");

        var parameters = Build(email);

        Emails(parameters, "to").Should().Equal("to@test.com");
        parameters.Should().NotContainKey("cc");
        Emails(parameters, "bcc").Should().Equal("bcc@test.com");
    }

    [Fact]
    public void ToCcAndBcc_SetsAllRecipients()
    {
        var email = Email.From("from@test.com").To("to@test.com").CC("cc@test.com").BCC("bcc@test.com");

        var parameters = Build(email);

        Emails(parameters, "to").Should().Equal("to@test.com");
        Emails(parameters, "cc").Should().Equal("cc@test.com");
        Emails(parameters, "bcc").Should().Equal("bcc@test.com");
    }
}
