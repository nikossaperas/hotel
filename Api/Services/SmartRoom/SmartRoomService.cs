using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Interfaces;
using Microsoft.Extensions.Logging;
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
                headers.Add("timestamp", "1674300918");
                headers.Add("appVersion", "1.7.14");
                headers.Add("messageId", "1674300918651");
                headers.Add("datatrace", "eyJpbmZvcyI6W3siZGF0YSI6eyJjb3N0IjoyMzIsImh0dHBDb2RlIjoyMDAsIm1lc3NhZ2VJRCI6IjE2NzQzMDA5MDQ3MTUiLCJ0aW1lc3RhbXAiOjE2NzQzMDA5MDQsInVybCI6Imh0dHBzOi8vYXBwLXNlcnZpY2UtZGV1LTZkYzIzOWQ1Lmlicm9hZGxpbmsuY29tL2RldmljZS9jb250cm9sL3YyL3F1ZXJ5c3RhdGUifSwidHlwZSI6Im5ldCJ9XX0=");
                headers.Add("loginsession", "1e7a2070046621f33a6afe323f787cc4");
                headers.Add("lid", "5eda600025ae5057181daaa2124f79b7");
                headers.Add("licenseid", "5eda600025ae5057181daaa2124f79b7");
                headers.Add("userid", "0c56186268e92b8c6dd6cdb5c43e3cd6");
                headers.Add("User-Agent", "Dalvik/2.1.0 (Linux; U; Android 7.1.2; SM-N975F Build/N2G48H)");
                headers.Add("Host", "app-service-deu-6dc239d5.ibroadlink.com");
                headers.Add("Connection", "Keep-Alive");
                headers.Add("Accept-Encoding", "gzip");

                string url = "https://app-service-deu-6dc239d5.ibroadlink.com/device/control/v2/sdkcontrol?license=XtpgACWuUFcYHaqiEk95t2wiEUaVgDbdm0MtQp5owJTWQbqjHLP46QRO/uZNfe0oclcgXAAAAAAygcbadDq9A72sMSyv3i+zUDfIrMkRKPdWOeDfqdEWwCTBt6/f7KAScKhmP5XJhzUJgVPNWb8gShFuD8z4NFgAsEkbxXTfoUSQjDzWcfVjcAAAAAA=";
                string body = @"{""directive"":{""header"":{""namespace"":""DNA.TransmissionControl"",""name"":""commonControl"",""interfaceVersion"":""2"",""messageId"":""00000000000000000000ec0bae98fff5-1674300918"",""timstamp"":""1674300918""},""endpoint"":{""devicePairedInfo"":{""did"":""00000000000000000000ec0bae98fff5"",""pid"":""0000000000000000000000000c520000"",""mac"":""ec:0b:ae:98:ff:f5"",""devicetypeflag"":0,""cookie"":""eyJkZXZpY2UiOnsiaWQiOjEsImtleSI6ImVmYWNkZjU4Zjg4NWQ0Y2E2ZmUzZDdkN2UwYjc1OGQyIiwiYWVza2V5IjoiZWZhY2RmNThmODg1ZDRjYTZmZTNkN2Q3ZTBiNzU4ZDIiLCJkaWQiOiIwMDAwMDAwMDAwMDAwMDAwMDAwMGVjMGJhZTk4ZmZmNSIsInBpZCI6IjAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDBjNTIwMDAwIiwibWFjIjoiZWM6MGI6YWU6OTg6ZmY6ZjUifX0=""},""endpointId"":""00000000000000000000ec0bae98fff5"",""cookie"":{}},""payload"":{""data"":""AgAAACYATAJqNg0pDSgNDg0ODA8MKQwPDA8MKQwpDA8MKQwPDA8MKQwpDA8MKQwqDA4MDwwpDQ4NDg0oDQ4NDQ4NDQ4NDQ4NDQ4NDg0NDQ4NDg0NDQ4NDg0NDQ4NDg0NDQ4NDg0NDQ4NDwwODA8MDwwpDA8MDgwPDA8MDgwqDCkMDwwODA8MDwwODQ4MDwwODQ4MKQ0pDA8NDQ0pDQ0NDg0oDQ4NKA0pDQ0NDg0ODQ0NDg0ODQ0NDg0ODQ0NDwwODQ4MDwwPDA4MDwwPDA4MDwwPDA4NDgwPDA4NDgwPDA8MDgwPDA8MDgwPDA8MDgwPDA8MDgwPDQ4NDQ0ODQ4NDQ0ODQ4NDQ0ODQ4NDQ4NDQ4NDQ4NDQ4NDg0NDQ4NDg0oDSgNKQ0pDA8MKQwAAZlrNgwpDSkMDwwODA8MKQwPDA8NKA0oDQ4NKA0ODQ4NKA0oDQ4NKA0pDQ0NDg4nDQ4ODQ0pDA8MDg0ODA8NDgwODA8MDwwODQ4NDgwODA8MDwwODQ4NDgwODA8NDgwODQ4MDwwODQ4MDw0oDg0ODA0ODQ4ODA4oDSgODQ4NDQ0NDg4NDQ0ODQ4NDQ0OKA0oDg0NDg0pDA4NDg0oDQ4MKQwqDA4NDg0ODA4NDgwPDQ4MDgwPDQ4MDg0ODQ4MDg0ODQ4MDg4NDQ4NDQ4NDg0NDQ4NDg0NDQ4NDg0ODA0ODg0ODA4NDg0ODQ0NDg0NDg0NDg0ODQ0ODQ4NDgwODQ4NDgwODQ4NDgwODQ4NDgwODQ4NDg0NDQ4NDg0oDSgNKQwpDQ4NKA4ADQU="",""notpadding"":0}}}";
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

        public async Task<bool> TurnACOn(string roomNumber, string temprature, string wind)
        {
            try
            {
                Dictionary<string, string> headers = new Dictionary<string, string>();

                headers.Add("system", "android");
                headers.Add("appPlatform", "android");
                headers.Add("language", "en-us");
                headers.Add("timestamp", "1674300918");
                headers.Add("appVersion", "1.7.14");
                headers.Add("messageId", "1674300663709");
                headers.Add("datatrace", "eyJpbmZvcyI6W3siZGF0YSI6eyJjb3N0IjoyMDYsImh0dHBDb2RlIjoyMDAsIm1lc3NhZ2VJRCI6IjE2NzQzMDA2NDk1MzMiLCJ0aW1lc3RhbXAiOjE2NzQzMDA2NDksInVybCI6Imh0dHBzOi8vYXBwLXNlcnZpY2UtZGV1LTZkYzIzOWQ1Lmlicm9hZGxpbmsuY29tL2RldmljZS9jb250cm9sL3YyL3F1ZXJ5c3RhdGUifSwidHlwZSI6Im5ldCJ9XX0=");
                headers.Add("loginsession", "1e7a2070046621f33a6afe323f787cc4");
                headers.Add("lid", "5eda600025ae5057181daaa2124f79b7");
                headers.Add("licenseid", "5eda600025ae5057181daaa2124f79b7");
                headers.Add("userid", "0c56186268e92b8c6dd6cdb5c43e3cd6");
                headers.Add("User-Agent", "Dalvik/2.1.0 (Linux; U; Android 7.1.2; SM-N975F Build/N2G48H)");
                headers.Add("Host", "app-service-deu-6dc239d5.ibroadlink.com");
                headers.Add("Connection", "Keep-Alive");
                headers.Add("Accept-Encoding", "gzip");

                string url = "https://app-service-deu-6dc239d5.ibroadlink.com/device/control/v2/sdkcontrol?license=XtpgACWuUFcYHaqiEk95t2wiEUaVgDbdm0MtQp5owJTWQbqjHLP46QRO/uZNfe0oclcgXAAAAAAygcbadDq9A72sMSyv3i+zUDfIrMkRKPdWOeDfqdEWwCTBt6/f7KAScKhmP5XJhzUJgVPNWb8gShFuD8z4NFgAsEkbxXTfoUSQjDzWcfVjcAAAAAA=";
                string body = @"{""directive"":{""header"":{""namespace"":""DNA.TransmissionControl"",""name"":""commonControl"",""interfaceVersion"":""2"",""messageId"":""00000000000000000000ec0bae98fff5-1674300663"",""timstamp"":""1674300663""},""endpoint"":{""devicePairedInfo"":{""did"":""00000000000000000000ec0bae98fff5"",""pid"":""0000000000000000000000000c520000"",""mac"":""ec:0b:ae:98:ff:f5"",""devicetypeflag"":0,""cookie"":""eyJkZXZpY2UiOnsiaWQiOjEsImtleSI6ImVmYWNkZjU4Zjg4NWQ0Y2E2ZmUzZDdkN2UwYjc1OGQyIiwiYWVza2V5IjoiZWZhY2RmNThmODg1ZDRjYTZmZTNkN2Q3ZTBiNzU4ZDIiLCJkaWQiOiIwMDAwMDAwMDAwMDAwMDAwMDAwMGVjMGJhZTk4ZmZmNSIsInBpZCI6IjAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDBjNTIwMDAwIiwibWFjIjoiZWM6MGI6YWU6OTg6ZmY6ZjUifX0=""},""endpointId"":""00000000000000000000ec0bae98fff5"",""cookie"":{}},""payload"":{""data"":""AgAAACYATAJqNwwpDCkMDwwPDA4MKQ0ODQ4MKQ0oDQ4NKA0ODQ0OKA0oDQ4NKA0oDQ4NDg0oDQ0NDg0oDQ4NDg0NDQ4NDg0NDQ4NDQ4NDQ4NDQ0ODQ4NDQ0ODQ4NDgwODQ8MDgwpDA8MDwwODA8MDwwpDA8MDgwPDA4NDgwpDCoMDgwPDA8MDgwPDA4NDgwPDA4MKgwpDA8MDgwpDQ4MDwwpDA8MKQwpDA8MDwwODQ4NDQ0ODQ4NDQ0ODQ4NDQ0ODQ4NDQ0ODQ4NDQ0ODQ0NDg0ODQ0NDg0ODQ0NDg0ODQ0NDg0NDg0NDg0NDQ4NDg0NDQ4NDg0NDQ4NDg0NDQ4NDQ4ODA4NDgwPDA8MDgwPDA8MDgwPDA8MDgwPDA4NDgwpDCoMKQwPDCkMKQwAAZlqNwwpDCkMDwwODA8MKQwPDA8MKQwpDA8MKQ0ODA4NKQ0oDQ4NKA0oDQ4NDQ0pDQ0NDg4nDQ4NDg0NDQ4NDg0NDQ4NDQ0ODQ4NDQ0ODQ4NDQ0ODQ4NDQ0ODQ0NDg0oDQ4NDg0ODA4NDwwpDA8MDgwPDA4MDwwpDCoMDgwPDA8MDgwPDA8MDgwPDA4MKgwpDA8MDgwqDA4MDwwpDA8MKQwpDA8MDwwODA8MDwwODA8MDgwPDQ4MDg0ODQ4NDQ0ODQ4NDQ0ODQ4NDQ0ODQ4NDQ0ODQ0NDg0ODQ0NDg0ODQ0ODQ0ODQ0NDg0ODQ0NDg0NDQ4NDg0NDQ4NDg0NDQ4NDg0NDQ4NDg0NDg0NDgwPDA8MDgwPDA8MDgwqDCkNKA0ODCkMKQwADQU="",""notpadding"":0}}}";
                string contentType = "application/x-java-serialized-object";

                var jsonresult = await this.HttpRequestService.PostContnetAsync(url, body, contentType, headers);

                if (string.IsNullOrEmpty(jsonresult))
                    return false;

                //try
                //{
                //    JsonConvert.DeserializeObject<Context>(jsonresult);
                //}
                //catch (Exception)
                //{
                //    return false;
                //}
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

