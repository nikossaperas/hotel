using System;
using Api.Configuration;
using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class ContactController : MultitenantControllerBase
    {
        private IMailerService MailerService { get; set; }

        public ContactController(IMailerService mailerService)
        {
            this.MailerService = mailerService;
        }

        [HttpPost]
        public IActionResult Contact(Contact contact)
        {
            try
            {
                this.MailerService.Send(contact.subject + " by:" + contact.name + " with email:" + contact.email, contact.message, this.MailerService.GetAdministratorEmail(), this.MailerService.GetAdministratorEmail());
                return Json(new ContactResponse { response = "success" });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }

    public class Contact
    {
        public string name { get; set; }
        public string email { get; set; }
        public string subject { get; set; }
        public string message { get; set; }
    }

    public class ContactResponse
    {
        public string response { get; set; }
    }
}
