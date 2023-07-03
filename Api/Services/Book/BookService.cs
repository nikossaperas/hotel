using Api.Helpers;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using System.Threading.Tasks;

namespace Api.Services.Book
{
	public class BookService : MultitenantServiceBase, IBookService
    {
		private IMailerService MailerService { get; set; }
        private IConstants Constants { get; set; }
        public BookService(IMailerService mailerService,IConstants constants, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
			this.MailerService = mailerService;
			this.Constants = constants; 
		}
		
		public async Task RequestAvailiability(AvailiabilityRequest model)
		{
			string message = string.Format("Mr/Miss with email address {0} is interesed for availiability - arrival: {1},departure:{2},adults:{3},kids:{4}!",
			model.Email, model.Arrival, model.Departure, model.Adults, model.Kids);

			await this.MailerService.Send($"{Constants.HotelName} - Availiability Request",message,Constants.ApplicationMailerFrom, Constants.ApplicationMailerFrom);
		}

		public async Task RequestReservation(ReservationRequest model)
		{
			string message = string.Format("Mr/Miss with email address {0} is interesed for reservation - arrival: {1},departure:{2},adults:{3},kids:{4}!User With Full Name: {5},Zip:{6},isHelios:{7},isAnthos:{8},isFaethon:{9},City:{10},Address2:{11},Address1:{12}",
				model.Email, model.Arrival, model.Departure, model.Adults, model.Kids, model.FullName, model.Zip, model.Hellios, model.Anthos, model.Faethon, model.City, model.Address2, model.Address1);

			await this.MailerService.Send($"{Constants.HotelName} - Reservation Request", message, Constants.ApplicationMailerFrom, Constants.ApplicationMailerFrom);
		}
	}
}
