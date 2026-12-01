using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FluentEmail.Core;

namespace FluentEmail.Mailgun.HttpHelpers
{
    public class HttpClientHelpers
    {
        public static HttpContent GetPostBody(IEnumerable<KeyValuePair<string, string>> parameters)
        {
            var formatted = parameters.Select(x => x.Key + "=" + x.Value);
            return new StringContent(string.Join("&", formatted), Encoding.UTF8, "application/x-www-form-urlencoded");
        }

        public static HttpContent GetJsonBody<T>(T value, JsonTypeInfo<T> jsonTypeInfo)
        {
            return new StringContent(JsonSerializer.Serialize(value, jsonTypeInfo), Encoding.UTF8, "application/json");
        }

        public static HttpContent GetMultipartFormDataContentBody(IEnumerable<KeyValuePair<string, string>> parameters, IEnumerable<HttpFile> files)
        {
            var mpContent = new MultipartFormDataContent();

            parameters.ForEach(p =>
            {
                mpContent.Add(new StringContent(p.Value), p.Key);
            });

            files.ForEach(file =>
            {
                using (var memoryStream = new MemoryStream())
                {
                    file.Data.CopyTo(memoryStream);
                    mpContent.Add(new ByteArrayContent(memoryStream.ToArray()), file.ParameterName, file.Filename);
                }
            });

            return mpContent;
        }
    }

    public static class HttpClientExtensions
    {
        public static async Task<ApiResponse<T>> Get<T>(this HttpClient client, string url, JsonTypeInfo<T> responseTypeInfo)
        {
            var response = await client.GetAsync(url);
            var qr = await QuickResponse<T>.FromMessage(response, responseTypeInfo);
            return qr.ToApiResponse();
        }

        public static async Task<ApiResponse> GetFile(this HttpClient client, string url)
        {
            var response = await client.GetAsync(url);
            var qr = await QuickFile.FromMessage(response);
            return qr.ToApiResponse();
        }

        public static async Task<ApiResponse<T>> Post<T>(this HttpClient client, string url, IEnumerable<KeyValuePair<string, string>> parameters, JsonTypeInfo<T> responseTypeInfo)
        {
            var response = await client.PostAsync(url, HttpClientHelpers.GetPostBody(parameters));
            var qr = await QuickResponse<T>.FromMessage(response, responseTypeInfo);
            return qr.ToApiResponse();
        }

        public static async Task<ApiResponse<T>> Post<T, TData>(this HttpClient client, string url, TData data, JsonTypeInfo<TData> dataTypeInfo, JsonTypeInfo<T> responseTypeInfo)
        {
            var response = await client.PostAsync(url, HttpClientHelpers.GetJsonBody(data, dataTypeInfo));
            var qr = await QuickResponse<T>.FromMessage(response, responseTypeInfo);
            return qr.ToApiResponse();
        }

        public static async Task<ApiResponse<T>> PostMultipart<T>(this HttpClient client, string url, IEnumerable<KeyValuePair<string, string>> parameters, IEnumerable<HttpFile> files, JsonTypeInfo<T> responseTypeInfo)
        {
            var response = await client.PostAsync(url, HttpClientHelpers.GetMultipartFormDataContentBody(parameters, files)).ConfigureAwait(false);
            var qr = await QuickResponse<T>.FromMessage(response, responseTypeInfo);
            return qr.ToApiResponse();
        }

        public static async Task<ApiResponse> Delete(this HttpClient client, string url)
        {
            var response = await client.DeleteAsync(url);
            var qr = await QuickResponse.FromMessage(response);
            return qr.ToApiResponse();
        }
    }

    public class QuickResponse
    {
        public HttpResponseMessage Message { get; set; }

        public string ResponseBody { get; set; }

        public IList<ApiError> Errors { get; set; }

        public QuickResponse()
        {
            Errors = new List<ApiError>();
        }

        public ApiResponse ToApiResponse()
        {
            return new ApiResponse
            {
                Errors = Errors
            };
        }

        public static async Task<QuickResponse> FromMessage(HttpResponseMessage message)
        {
            var response = new QuickResponse();
            response.Message = message;
            response.ResponseBody = await message.Content.ReadAsStringAsync();

            if (!message.IsSuccessStatusCode)
            {
                response.HandleFailedCall();
            }

            return response;
        }

        protected void HandleFailedCall()
        {
            try
            {
                Errors = JsonSerializer.Deserialize(ResponseBody, MailgunJsonContext.Compatible.ListApiError) ?? new List<ApiError>();

                if (!Errors.Any())
                {
                    Errors.Add(new ApiError
                    {
                        ErrorMessage = !string.IsNullOrEmpty(ResponseBody) ? ResponseBody : Message.StatusCode.ToString()
                    });
                }
            }
            catch (Exception)
            {
                Errors.Add(new ApiError
                {
                    ErrorMessage = !string.IsNullOrEmpty(ResponseBody) ? ResponseBody : Message.StatusCode.ToString()
                });
            }
        }
    }

    public class QuickResponse<T> : QuickResponse
    {
        public T Data { get; set; }

        public new ApiResponse<T> ToApiResponse()
        {
            return new ApiResponse<T>
            {
                Errors = Errors,
                Data = Data
            };
        }

        public static async Task<QuickResponse<T>> FromMessage(HttpResponseMessage message, JsonTypeInfo<T> jsonTypeInfo)
        {
            var response = new QuickResponse<T>();
            response.Message = message;
            response.ResponseBody = await message.Content.ReadAsStringAsync();

            if (message.IsSuccessStatusCode)
            {
                try
                {
                    response.Data = JsonSerializer.Deserialize(response.ResponseBody, jsonTypeInfo);
                }
                catch (Exception)
                {
                    response.HandleFailedCall();
                }
            }
            else
            {
                response.HandleFailedCall();
            }

            return response;
        }
    }

    public class QuickFile : QuickResponse<Stream>
    {
        public new static async Task<QuickFile> FromMessage(HttpResponseMessage message)
        {
            var response = new QuickFile();
            response.Message = message;
            response.ResponseBody = await message.Content.ReadAsStringAsync();

            if (message.IsSuccessStatusCode)
            {
                response.Data = await message.Content.ReadAsStreamAsync();
            }
            else
            {
                response.HandleFailedCall();
            }

            return response;
        }
    }
}
