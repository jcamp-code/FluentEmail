using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentEmail.Core;
using FluentEmail.Core.Interfaces;
using FluentEmail.Core.Models;

namespace FluentEmail.MailPace;

public class MailPaceSender : ISender, IDisposable
{
    private readonly HttpClient _httpClient;

    public MailPaceSender(string serverToken)
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("MailPace-Server-Token", serverToken);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public SendResponse Send(IFluentEmail email, CancellationToken? token = null) =>
        SendAsync(email, token).GetAwaiter().GetResult();

    public async Task<SendResponse> SendAsync(IFluentEmail email, CancellationToken? token = null)
    {
        var sendRequest = BuildSendRequestFor(email);
        
        var content = new StringContent(Serialize(sendRequest), Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("https://app.mailpace.com/api/v1/send", content)
            .ConfigureAwait(false);

        var mailPaceResponse = await TryOrNull(async () => Deserialize(
            await response.Content.ReadAsStringAsync())) ?? new MailPaceResponse();
        
        if (response.IsSuccessStatusCode)
        {
            return new SendResponse { MessageId = mailPaceResponse.Id };
        }
        else
        {
            var result = new SendResponse();
            
            if (!string.IsNullOrEmpty(mailPaceResponse.Error))
            {
                result.ErrorMessages.Add(mailPaceResponse.Error);
            }

            if (mailPaceResponse.Errors != null && mailPaceResponse.Errors.Count != 0)
            {
                result.ErrorMessages.AddRange(mailPaceResponse.Errors
                    .Select(it => $"{it.Key}: {string.Join("; ", it.Value)}"));
            }

            if (!result.ErrorMessages.Any())
            {
                result.ErrorMessages.Add(response.ReasonPhrase ?? "An unknown error has occurred.");
            }

            return result;
        }
    }

    internal static string Serialize(MailPaceSendRequest sendRequest) =>
        JsonSerializer.Serialize(sendRequest, MailPaceJsonContext.Compatible.MailPaceSendRequest);

    internal static MailPaceResponse Deserialize(string json) =>
        JsonSerializer.Deserialize(json, MailPaceJsonContext.Compatible.MailPaceResponse);

    internal static MailPaceSendRequest BuildSendRequestFor(IFluentEmail email)
    {
        var sendRequest = new MailPaceSendRequest
        {
            From = $"{email.Data.FromAddress.Name} <{email.Data.FromAddress.EmailAddress}>",
            To = string.Join(",", email.Data.ToAddresses.Select(FormatAddress)),
            Cc = JoinAddresses(email.Data.CcAddresses),
            Bcc = JoinAddresses(email.Data.BccAddresses),
            ReplyTo = JoinAddresses(email.Data.ReplyToAddresses),
            Subject = email.Data.Subject
        };

        if (email.Data.IsHtml)
        {
            sendRequest.HtmlBody = email.Data.Body;
            if (!string.IsNullOrEmpty(email.Data.PlaintextAlternativeBody))
            {
                sendRequest.TextBody = email.Data.PlaintextAlternativeBody;
            }
        }
        else
        {
            sendRequest.TextBody = email.Data.Body;
        }

        sendRequest.Tags.AddRange(email.Data.Tags);
        sendRequest.Attachments.AddRange(email.Data.Attachments.Select(ToMailPaceAttachment));

        return sendRequest;
    }

    private static string FormatAddress(Address address) =>
        !string.IsNullOrEmpty(address.Name) ? $"{address.Name} <{address.EmailAddress}>" : address.EmailAddress;

    private static string JoinAddresses(IList<Address> addresses) =>
        addresses.Any() ? string.Join(",", addresses.Select(FormatAddress)) : null;

    private static MailPaceAttachment ToMailPaceAttachment(Attachment attachment) => new()
    {
        Name = attachment.Filename,
        Content = attachment.Data.ConvertToBase64(),
        ContentType = attachment.ContentType ?? Path.GetExtension(attachment.Filename), // jpeg, jpg, png, gif, txt, pdf, docx, xlsx, pptx, csv, att, ics, ical, html, zip
        Cid = attachment.IsInline ? attachment.ContentId : null
    };

    private async Task<T> TryOrNull<T>(Func<Task<T>> method)
    {
        try
        {
            return await method();
        }
        catch
        {
            return default;
        }
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}