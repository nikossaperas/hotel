using System;
using Api.Configuration;
using Newtonsoft.Json;
using Autofac;
using Autofac.Features.Indexed;
using Framework.Interfaces;
using Framework.Common;
using Api.Interfaces;
using System.Collections.Generic;

namespace Api.Services
{
	public class ServiceBase
	{
        private IIndex<Enums.Hotel, IConstants> _constantsIndex;
        private IIndex<Enums.Hotel, IUrls> _urlsIndex;
        private IIndex<Enums.Hotel, ISettings> _settingsIndex;

        public ServiceBase(IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex)
        {
            _constantsIndex = constantsIndex;
            _urlsIndex = urlsIndex;
            _settingsIndex = settingsIndex;
        }

        public ApiConfiguration ApiConfiguration { get { return new ApiConfiguration { Settings = GetSettings(Enum.Parse<Enums.Hotel>(TenantName)) }; } }
        public string TenantName { get; set; }

        public ISettings GetSettings(Enums.Hotel hotel)
        {
            return _settingsIndex[hotel];
        }

        public IConstants GetConstants(Enums.Hotel hotel)
        {
            return _constantsIndex[hotel];
        }

        public IUrls GetUrls(Enums.Hotel hotel)
        {
            IUrls urls = _urlsIndex[hotel];
            urls.Constants = _constantsIndex[hotel];
            return urls;
        }
    }
}

