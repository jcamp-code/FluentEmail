# Changelog

## [5.0.0](https://github.com/jcamp-code/FluentEmail/compare/v4.1.0...v5.0.0) (2026-12-02)


### ⚠ BREAKING CHANGES

* **liquid:** FluentEmail.Liquid now uses Fluid 3. TemplateOptions can no longer be changed once built, so LiquidRendererOptions.TemplateOptions defaults to TemplateOptions.Default and custom options must be built with TemplateOptions.Default.ToBuilder()...Build(). TemplateContext.Options is read-only, and custom tags registered through ConfigureParser write to IFluidOutput instead of TextWriter.
* native AOT support across FluentEmail packages ([#59](https://github.com/jcamp-code/FluentEmail/issues/59))
* **mailkit:** only apply authentication defaults when credentials are configured ([#57](https://github.com/jcamp-code/FluentEmail/issues/57))
* **mailkit:** move to MailKit 5 ([#55](https://github.com/jcamp-code/FluentEmail/issues/55))
* strong-name the FluentEmail assemblies ([#53](https://github.com/jcamp-code/FluentEmail/issues/53))
* target netstandard2.0 and net10.0, move Graph sender to Microsoft Graph v6 ([#46](https://github.com/jcamp-code/FluentEmail/issues/46))

### ✨ Features

* **bootstrap:** UnDotNet.BootstrapEmail 1.2.0 and netstandard2.0 support ([#65](https://github.com/jcamp-code/FluentEmail/issues/65)) ([7066597](https://github.com/jcamp-code/FluentEmail/commit/7066597e0bedd53db2e5a5c2f16df2b2656e94a7))
* **liquid:** Move to Fluid 3.0.1 ([#61](https://github.com/jcamp-code/FluentEmail/issues/61)) ([e3062b4](https://github.com/jcamp-code/FluentEmail/commit/e3062b4505d009fff54591fa2717a660b469fc6c))
* **mailkit:** Move to MailKit 5 ([#55](https://github.com/jcamp-code/FluentEmail/issues/55)) ([50147ae](https://github.com/jcamp-code/FluentEmail/commit/50147aed14c541edb56569fd5de7117b951b417b))
* **mjml:** Add FluentEmail.Mjml, compiling MJML templates through jcamp.MjmlNet ([#66](https://github.com/jcamp-code/FluentEmail/issues/66)) ([1a6c313](https://github.com/jcamp-code/FluentEmail/commit/1a6c3134bb00f779937d21b7e2a0d4719163dd10))
* Native AOT support across FluentEmail packages ([#59](https://github.com/jcamp-code/FluentEmail/issues/59)) ([1ddd1a1](https://github.com/jcamp-code/FluentEmail/commit/1ddd1a120bc5266e5f6ac259ffb18a6adf71f1fe))
* **razorcomponents:** Render emails from Razor components with HtmlRenderer ([#56](https://github.com/jcamp-code/FluentEmail/issues/56)) ([3103a47](https://github.com/jcamp-code/FluentEmail/commit/3103a478957a18315940c5ec8925a99a30007978))
* **razor:** Use jcamp.RazorLight 4.0.0 ([#54](https://github.com/jcamp-code/FluentEmail/issues/54)) ([bcfa8af](https://github.com/jcamp-code/FluentEmail/commit/bcfa8af18e25259ecbf8e334ee0dd0897e2ec486))
* Strong-name the FluentEmail assemblies ([#53](https://github.com/jcamp-code/FluentEmail/issues/53)) ([abefb0b](https://github.com/jcamp-code/FluentEmail/commit/abefb0b2f8c74c52bbf4e47907c0db211f38ffd8))
* Target netstandard2.0 and net10.0, move Graph sender to Microsoft Graph v6 ([#46](https://github.com/jcamp-code/FluentEmail/issues/46)) ([6ada906](https://github.com/jcamp-code/FluentEmail/commit/6ada906a143f02bd126f349e6f6fc765c904703b))


### 🐛 Bug Fixes

* **mailkit:** Only apply authentication defaults when credentials are configured ([#57](https://github.com/jcamp-code/FluentEmail/issues/57)) ([b38ca23](https://github.com/jcamp-code/FluentEmail/commit/b38ca231e054f1fbcb58d124fca00639a33642f7))
* **mailtrap:** Send cc and bcc recipients correctly ([#62](https://github.com/jcamp-code/FluentEmail/issues/62)) ([891ec6c](https://github.com/jcamp-code/FluentEmail/commit/891ec6cc8cfdf0473ddb01566a23d529b8ac7732))
* **razor:** Find template files under the Razor renderer's root ([#58](https://github.com/jcamp-code/FluentEmail/issues/58)) ([d8f5707](https://github.com/jcamp-code/FluentEmail/commit/d8f57079d01007fc656e0420964a71743912f212))

## [4.1.0](https://github.com/jcamp-code/FluentEmail/compare/v4.0.0...v4.1.0) (2026-12-01)


### ✨ Features

* **mailkit:** Reload SmtpClientOptions from configuration via IOptionsMonitor ([#51](https://github.com/jcamp-code/FluentEmail/issues/51)) ([1bfffe6](https://github.com/jcamp-code/FluentEmail/commit/1bfffe6463a4220f2f5673eaca200061d4fcf5ec))


### 🐛 Bug Fixes

* **deps:** Update MailKit and pin AngleSharp to patched versions ([#48](https://github.com/jcamp-code/FluentEmail/issues/48)) ([7a0e8a5](https://github.com/jcamp-code/FluentEmail/commit/7a0e8a54b3f42a3f06a218e5e088dd375a316675))
* **mailkit:** Apply CheckCertificateRevocation on the async send path ([fd589c9](https://github.com/jcamp-code/FluentEmail/commit/fd589c9827c2c4c71f301a07a850f64c8fd494d1))
* Map ReplyTo and inline attachment ContentId in Graph and Azure senders ([#50](https://github.com/jcamp-code/FluentEmail/issues/50)) ([36fda41](https://github.com/jcamp-code/FluentEmail/commit/36fda412025c3eeda0f5f43d2b5e76129936261c))
* **smtp:** Embed inline attachments as linked resources ([#47](https://github.com/jcamp-code/FluentEmail/issues/47)) ([2826d5e](https://github.com/jcamp-code/FluentEmail/commit/2826d5e8f3f2ced64def683edac0eb9494a5c939))

## [4.0.0](https://github.com/jcamp-code/FluentEmail/compare/v3.8.0...v4.0.0) (2025-10-26)


### ⚠ BREAKING CHANGES

* changed to .net 8.0, 9.0, 10.0

### ✨ Features

* Added .net9.0 compatibility ([dbb57b4](https://github.com/jcamp-code/FluentEmail/commit/dbb57b4d90365b1f79cb8b1489ab40b7f6240426))
* Adds CheckCertificateRevocation to mailkit smtp options ([fed435e](https://github.com/jcamp-code/FluentEmail/commit/fed435e0abbafcea6f0597b4a17ef834b20e3645)), closes [#27](https://github.com/jcamp-code/FluentEmail/issues/27)
* Changed to .net 8.0, 9.0, 10.0 ([e1034c4](https://github.com/jcamp-code/FluentEmail/commit/e1034c46cf215e15fa9fcc51948055da04e67e01))


### 🏡 Miscellaneous Chores

* Initial release-please setup ([#34](https://github.com/jcamp-code/FluentEmail/issues/34)) ([3657e64](https://github.com/jcamp-code/FluentEmail/commit/3657e6418637a1fc5988560d9dac2df03d8fc353))
* Update Bootstrap tests ([4a352fe](https://github.com/jcamp-code/FluentEmail/commit/4a352fea3fb36ce6e51c65d97b23f7aabb41ca1b))
* Update icons ([3292af1](https://github.com/jcamp-code/FluentEmail/commit/3292af18edd3e0ee93d6cd54c862b72efe05e2b3))
* Update RazorLight ([985766c](https://github.com/jcamp-code/FluentEmail/commit/985766cd491868e58f22b84be570a3c22c40f54e)), closes [#24](https://github.com/jcamp-code/FluentEmail/issues/24)
* Update unit tests to xunit and Awesome Assertions ([#32](https://github.com/jcamp-code/FluentEmail/issues/32)) ([fe6f017](https://github.com/jcamp-code/FluentEmail/commit/fe6f017a82aa6bbd2911b61fa26e8dc527057466))

## v3.8.0

[compare changes](https://github.com/jcamp-code/FluentEmail/compare/v3.7.0...v3.8.0)

### 🚀 Enhancements

- Update Mailkit to 4.7 and upgrade vulnerable components
- Mailtrap support send with template method

### 🩹 Fixes
- Update Mailkit to 4.7 and upgrade vulnerable components
- Bind MailgunSender to ISender in singleton scope
- Plaintext parameter to always include plaintext ([4a38382](https://github.com/jcamp-code/FluentEmail/commit/4a38382))
- Remove prerelease from azure sender ([90cac43](https://github.com/jcamp-code/FluentEmail/commit/90cac43))
- Email.AttachFromFilename does not dispose stream ([87441ae](https://github.com/jcamp-code/FluentEmail/commit/87441ae))

### 🏡 Chore
- Updated FluentEmail.MailerSend package reference in Readme
- Tidy code ([8a24d6d](https://github.com/jcamp-code/FluentEmail/commit/8a24d6d))

### ❤️ Contributors

- [neo.zhu](https://github.com/neozhu) 
- [Aaron Sherber](https://github.com/asherber)
- [Mark Menchavez](https://github.com/MarkMenchavez)
- [marcoatribeiro](https://github.com/marcoatribeiro)
- [brnn8r](https://github.com/brnn8r)
- 

## v3.7.0

### 🚀 Enhancements

  - Allow configuring Liquid parser ([#18](https://github.com/jcamp-code/FluentEmail/pull/18))

### ❤️  Contributors

- [Ville Häkli](https://github.com/VilleHakli) 

## v3.6.1

### 🩹 Fixes

  - Use latest UnDotNet.BootstrapEmail ([f0fd690](https://github.com/jcamp-code/FluentEmail/commit/f0fd690))

## v3.6.0

### 🚀 Enhancements

  - Update to latest Azure Email Client ([aa3a419](https://github.com/jcamp-code/FluentEmail/commit/aa3a419)) - thanks [@TheObliterator](https://github.com/TheObliterator)
  - Add UnDotNet.BootstrapEmail processing ([05cfca2](https://github.com/jcamp-code/FluentEmail/commit/05cfca2))

### 🏡 Chore

  - Added README to all packages ([8801ddd](https://github.com/jcamp-code/FluentEmail/commit/8801ddd))

## v3.5.1

- Use GetCallingAssembly() rather than GetExecutingAssemby() in LiquidRenderer builder extensions

## v3.5.0

- Added simplified configuration to setup and use embedded templates with and without the LiquidRenderer.

## v3.4.0

- Added MailPace sender - thanks [@maartenba](https://github.com/maartenba)

## v3.3.1

- Added MailKit builder to use injected config to allow it to come from .NET config system
- Updated to MailKit 4.3.0

## v3.3

- Added support for mailgun templates - [Original Source/Credit](https://github.com/gps-lasrol/FluentEmail/tree/support-mailgun-templates)
- Fix Azure Email CC and BCC sending to the wrong email addresses - thanks [@megasware128](https://github.com/Megasware128)

## v3.2

- Added FluentEmail.Postmark - [Original Source/Credit](https://github.com/georg-jung/FluentEmail.Postmark)

## v3.1

- Initial release of jcamp.\* variants of FluentEmail
