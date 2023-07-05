using System;
using Api.Configuration;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;
using Autofac;

namespace Api.Services
{
    public class MultitenantServiceBase
    {
        private IIndex<Enums.Hotel, IConstants> _constantsIndex;
        private IIndex<Enums.Hotel, IUrls> _urlsIndex;
        private IIndex<Enums.Hotel, ISettings> _settingsIndex;

        public MultitenantServiceBase(IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex)
        {
            _constantsIndex = constantsIndex;
            _urlsIndex = urlsIndex;
            _settingsIndex = settingsIndex;
        }

        public ApiConfiguration GetApiConfiguration()
        {
            return new ApiConfiguration { Settings = GetSettings(Enum.Parse<Enums.Hotel>(TenantName)) };
        }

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

        public IIdentityService GetIdentityService(Enums.Hotel hotel)
        {
            var identityService = Startup.MultitenantContainer.GetTenantScope(hotel.ToString()).ResolveNamed<IIdentityService>(hotel.ToString()); 
            return identityService;
        }
    }
}

