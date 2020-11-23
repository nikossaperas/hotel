using System;
namespace IlianthosHouses.Models
{
    public class AuthorizationModel
    {
        public string ServerAPIToken { get; set; }

        public string FirebaseUserEmail { get; set; }

        public string FirebaseUserPassword { get; set; }

        public string StripePublicToken { get; set; }

        public string Role { get; set; }

        public string CheckinDate { get; set; }

        public string CheckoutDate { get; set; }

        public string Email { get; set; }

        public string RoomNumber { get; set; }
    }
}
