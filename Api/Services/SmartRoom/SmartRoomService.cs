using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Interfaces;
using Api.Services.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Newtonsoft.Json;

namespace Api.Services.SmartRoom
{
    public class SmartRoomService : ISmartRoomService
    {
        private IHttpRequestService HttpRequestService { get; set; }
        private ILogger<SmartRoomService> Logger { get; set; }

        public SmartRoomService(ILogger<SmartRoomService> logger, IHttpRequestService httpRequestService)
        {
            this.HttpRequestService = httpRequestService;
            this.Logger = logger;
        }

        public async Task<bool> TurnACOff(string roomNumber)
        {
            try
            {
                Dictionary<string, string> headers = new Dictionary<string, string>();
                               
                headers.Add("system", "android");
                headers.Add("appPlatform", "android");
                headers.Add("language", "en-us");
                headers.Add("timestamp", "1673542032");
                headers.Add("appVersion", "1.7.14");
                headers.Add("messageId", "1673542032594");
                headers.Add("datatrace", "eyJpbmZvcyI6W3siZGF0YSI6eyJjb3N0IjoyMDEsImh0dHBDb2RlIjoyMDAsIm1lc3NhZ2VJRCI6IjE2NzM1NDIwMjY1NDAiLCJ0aW1lc3RhbXAiOjE2NzM1NDIwMjYsInVybCI6Imh0dHBzOi8vYXBwLXNlcnZpY2UtZGV1LTZkYzIzOWQ1Lmlicm9hZGxpbmsuY29tL2RldmljZS9jb250cm9sL3YyL3F1ZXJ5c3RhdGUifSwidHlwZSI6Im5ldCJ9XX0=");
                headers.Add("loginsession", "ddb79564314f13b2e39dc2982220e8bb");
                headers.Add("lid", "5eda600025ae5057181daaa2124f79b7");
                headers.Add("licenseid", "5eda600025ae5057181daaa2124f79b7");
                headers.Add("userid", "0c5223c1b7f53822dd61e21ccaeefa94");
                headers.Add("User-Agent", "Dalvik/2.1.0 (Linux; U; Android 7.1.2; SM-N975F Build/N2G48H)");
                headers.Add("Host", "app-service-deu-6dc239d5.ibroadlink.com");
                headers.Add("Connection", "Keep-Alive");
                headers.Add("Accept-Encoding", "gzip");
              
                string url = "https://app-service-deu-6dc239d5.ibroadlink.com/device/control/v2/sdkcontrol?license=XtpgACWuUFcYHaqiEk95t2wiEUaVgDbdm0MtQp5owJTWQbqjHLP46QRO/uZNfe0oclcgXAAAAAAygcbadDq9A72sMSyv3i+zUDfIrMkRKPdWOeDfqdEWwCTBt6/f7KAScKhmP5XJhzUJgVPNWb8gShFuD8z4NFgAsEkbxXTfoUSQjDzWcfVjcAAAAAA=";
                string body = @"{""directive"":{""header"":{""namespace"":""DNA.TransmissionControl"",""name"":""commonControl"",""interfaceVersion"":""2"",""messageId"":""00000000000000000000ec0bae6a9728-1673542032"",""timstamp"":""1673542032""},""endpoint"":{""devicePairedInfo"":{""did"":""00000000000000000000ec0bae6a9728"",""pid"":""0000000000000000000000003a650000"",""mac"":""ec:0b:ae:6a:97:28"",""devicetypeflag"":0,""cookie"":""eyJkZXZpY2UiOnsiaWQiOjEsImtleSI6ImNlNTEzNGFmYTQxODRiNzZkNWMxZDZlNGI1MmFiOWQ3IiwiYWVza2V5IjoiY2U1MTM0YWZhNDE4NGI3NmQ1YzFkNmU0YjUyYWI5ZDciLCJkaWQiOiIwMDAwMDAwMDAwMDAwMDAwMDAwMGVjMGJhZTZhOTcyOCIsInBpZCI6IjAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDNhNjUwMDAwIiwibWFjIjoiZWM6MGI6YWU6NmE6OTc6MjgifX0=""},""endpointId"":""00000000000000000000ec0bae6a9728"",""cookie"":{}},""payload"":{""data"":""AgAAACYAygCRjRI1EhISNhI1EhISEhI2EhIUEBE2EhIUEBI1EjYSEhE2FBASNhI1EjYSNRUPEjYSNRUzEhIUEBESEhISNhISFBAUMxI2ETYVDxISEhISEhISFA8SEhUPFTMUMxUzFDMSNhSpk44UMxISFDQRNhMRFQ8SNRUPFBASNhQQFA8UNBQzEhISNhQQEjUSNhQzEjYUEBQzEjYUNBIREhISEhISEjYREhISFDQSNRI2EhIUEBETERISEhQQEhISEhI1EjYSNRUzEjUSAA0F"",""notpadding"":0}}}";
                string contentType = "application/x-java-serialized-object";

                var jsonresult = await this.HttpRequestService.PostContnetAsync(url, body, contentType, headers);

                if (string.IsNullOrEmpty(jsonresult))
                    return false;

                try
                {
                    JsonConvert.DeserializeObject<Context>(jsonresult);
                }
                catch (Exception)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return false;
            }
        }

        #region BrandLink Classes

        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Context
        {
            public List<Property> properties { get; set; }
        }

        public class Endpoint
        {
            public Scope scope { get; set; }
            public string endpointId { get; set; }
        }

        public class Event
        {
            public Header header { get; set; }
            public Payload payload { get; set; }
            public Endpoint endpoint { get; set; }
        }

        public class Header
        {
            public string @namespace { get; set; }
            public string name { get; set; }
            public string interfaceVersion { get; set; }
            public string messageId { get; set; }
        }

        public class Payload
        {
            public string data { get; set; }
        }

        public class Property
        {
            public string @namespace { get; set; }
            public string name { get; set; }
            public int value { get; set; }
            public string timeOfSample { get; set; }
        }

        public class Root
        {
            public Context context { get; set; }
            public Event @event { get; set; }
        }

        public class Scope
        {
        }

        #endregion
    }
}

