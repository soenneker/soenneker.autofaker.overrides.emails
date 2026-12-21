using Soenneker.Tests.Unit;
using Soenneker.Dtos.Email;
using Soenneker.Enums.Email.Format;
using Soenneker.Utils.AutoBogus.Config;
using System.Threading.Tasks;

namespace Soenneker.AutoFaker.Overrides.Emails.Tests;

public sealed class EmailDtoTests : UnitTest
{
    [Test]
    public async Task Generates_email_with_a_supported_format()
    {
        var faker = new Utils.AutoBogus.AutoFaker(new AutoFakerConfig { Overrides = [new EmailDtoOverride()] });
        EmailDto email = faker.Generate<EmailDto>();

        await Assert.That(email.Format == EmailFormat.Html || email.Format == EmailFormat.Plaintext).IsTrue();
        await Assert.That(email.To).IsNotNull();
    }
}
