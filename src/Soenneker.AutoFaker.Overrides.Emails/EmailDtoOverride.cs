using Soenneker.Dtos.Email;
using Soenneker.Enums.Email.Format;
using Soenneker.Utils.AutoBogus.Context;
using Soenneker.Utils.AutoBogus.Override;

namespace Soenneker.AutoFaker.Overrides.Emails;

/// <summary>
/// An AutoFaker (AutoBogus) override for the DTO EmailDto
/// </summary>
public sealed class EmailDtoOverride : AutoFakerOverride<EmailDto>
{
    /// <summary>
    /// Executes the generate operation.
    /// </summary>
    /// <param name="context">The context.</param>
    public override void Generate(AutoFakerOverrideContext context)
    {
        var target = (context.Instance as EmailDto)!;
        var faker = context.Faker;
        target.To = [faker.Internet.Email()];
        target.Cc = faker.Random.Bool() ? [faker.Internet.Email()] : null;
        target.Bcc = faker.Random.Bool() ? [faker.Internet.Email()] : null;
        target.ReplyTo = faker.Internet.Email();
        target.Name = faker.Name.FullName();
        target.Address = faker.Internet.Email();
        target.Subject = faker.Lorem.Sentence();
        target.Body = faker.Lorem.Paragraphs(2);
        var formats = EmailFormat.Values;
        target.Format = formats[faker.Random.Int(0, formats.Length - 1)];
    }
}