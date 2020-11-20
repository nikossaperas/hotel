using System.Collections.Generic;

namespace IlianthosHouses.Helpers
{
	public static class Constants
	{
		public static int ThrottleMillisecondsSecondsDuration = 1500;
		public static int ThrottleMillisecondsSecondsCurrentLocationDuration = 1000;
		public static List<string> PaymentKeys = new List<string> { "RequestKey", "RequestType", "FirebaseUserToken", "ClosePaymentAfterResponse" };
		public static string Mykonos = "Mykonos";
        public static string IlianthosHouses = "Ilianthos Houses";
        public static string PickUpLocation = "Pick Up";
        public static string DestinationLocation = "Destination";
        public static string GeneralErrorMessage = "An error occured";
        public static string InvalidPaymentErrorMessage = "Invalid payment input details";
        public static string UnableToGetCurrentLocation = "Unable to get current location";
        public static string PleaseVerifyYourReservationFirst = "Please verify your reservation first";
        public static string VerifiedReservation = "You have verified your reservation.You can now use our services";
        public static string VerifiedReservationRequired = "If you have made a reservation please fill in your reservation code and let the app send us your location for verification purposes.This is a required process if you want to use our services.";
        public static string TransferRequestInProgressFound = "You have a pending transfer request";
        public static string PleaseTryAgain = "Please try again";
        public static int GetLocationTimeoutMinutes = 3;        
        public static double IlianthosHousesLatitude = 37.459209;
        public static double IlianthosHousesLongitude = 25.400639;
        public static double MykonosCenterLatitude = 37.451182;
        public static double MykonosCenterLongitude = 25.387066;
        public static int ImageRetryAttempts = 3;
        public static int AlertShowDurationSeconds = 4;
        public static string PaymentFailed = "Payment Failed";
        public static string YouWillBeNotifiedForYourUpcomingMealRequest = "You will be notified for your upcoming meal Request";
        public static string YouWillBeNotifiedForYourUpcomingRequest = "You will be notified for your upcoming transfer Request";
        public static string YourDriverWillStartDrivingShortly = "Your driver will start driving shortly...";
        public static string YouHaveATransferRequestInProgress = "You have a pending transfer request-please go to transfer request menu";
        public static string NoTransferRequestInProgressFound = "No In Progress Transfer Request Found!";
        public static string DisabledLocationPermissions = "You have disabled location permissions for Ilianthos Houses Application - Please enable location permissions from deveice settings";
        public static string TransferRequest = "Transfer Request";
        public static string PassedServicesDates = "Services are provided between check in and check out dates.";
        public static string ThreeDSecureinProgress = "3D Secure in progress..";
        public static string MealRequestPaymentSuccess = "The Restaurnat's stuff will prepare your order!";
        public static string ZeroRequestedServices = "No services requested.";


        public static string Rizes1TitleHtml = "Visit Rizes";
        public static string Rizes1Html = @"Rizes is a small folk museum showing how rural life in Mykonos was.Rizes is organising many activities like the follwing:";

        public static string Rizes2TitleHtml = "Guided Tour";
        public static string Rizes2Html = @"A private guided tour through mykonian tradition, culture and folk history.You will discover secrets hidden in time of an authentic daily life.";

        public static string Rizes3TitleHtml = "Cooking Class";
        public static string Rizes3Html = @"Cook with traditional mykonian recipes and savor lunch along with other culinary treasures and local drinks at the heart of the farmstead!";

        public static string Rizes4TitleHtml = "Bread Making";
        public static string Rizes4Html = @"You will knead and bake the morning bread in an authentic stone oven by following the old fashion process. You will have a rich traditional breakfast and a journey through tradition will unfold!";


        public static string Vioma1TitleHtml = "Visit Vioma";
        public static string Vioma1Html = @"True Mykonos Experience!Organic farm where you can have lunch or dinner. Organising activities like: wine and local products tasting, guided tours to the vineyard, bicycle tours and more.";
        public static string Vioma2TitleHtml = "Explore the culture of Mykonos!";
        public static string Vioma2Html = @"A testimony of genuine Mykonos at the old monastery vineyard of Maou, Ano Mera.Based on the value of tradition, wisdom of nature and good music for growing healthy grapes of the island.Wine, honey, greengrocery, dairy products made in the organic farm Mykonos Vioma.Wine tasting, tours, authentic hospitality.";

        public static string HorseLand1TitleHtml = "Have a horse-riding experience!";
        public static string HorseLand1Html = @"Horseland provides a memorable riding experience on one of the most beautiful Islands in the Cyclades.  It offers the opportunity to discover and ride through unique and breath-taking scenery on the island of Mykonos, from Horseland in Ano Mera to Fokos Beach.";

        public static string HorseLand2TitleHtml = "Come closer to nature!";
        public static string HorseLand2Html = @"Horseland provides special packages for those looking to combine our beautiful horses with a romantic or even more memorable experience.Transportation to and from your hotel, anywhere on the island is available if required.";

        public static string HorseLand3TitleHtml = "About the owner";
        public static string HorseLand3Html = @"Horseland proprietor Fanis Rouvas is a professional-riding instructor, horse-trainer and breeder. He has worked with and cared for rescue horses and bred from these horses for over 24 years.";
        
        public static string AroundMykonos1TitleHtml = "Have a tour in Mykonos land";
        public static string AroundMykonos1Html = @"Guided tours to traditional vineyard, olive grove and wine press. Getting to know local music and savouring local treats. Marathi, Mykonos.";

        public static string AroundMykonos2TitleHtml = "Delos island archaiological site";
        public static string AroundMykonos2Html = @"Get to know Mykonos from the sea!";

        public static string AroundMykonos3TitleHtml = "Daily cruises around Mykonos";
        public static string AroundMykonos3Html = @"One hour by boat. One of the most important mythological, historical and archaeological sites of the Mediterranean.";

        public static string AroundMykonos4TitleHtml = "One day trip to Syros island";
        public static string AroundMykonos4Html = @"One hour by boat. Capital of Cyclades. Hermoupolis, the harbor and main town of Syros is a must visit. Classical architecture. Peaceful coexistence of Greek Orthodox and Catholics seen in monasteries and churches.";

        public static string AroundMykonos5TitleHtml = "One day trip to Naxos island";
        public static string AroundMykonos5Html = @"Less than an hour by boat. Rural island with important archaeological monuments. Don’t miss Bazeos Tower- medieval building with rich history.";

        public static string AroundMykonos6TitleHtml = "One day trip to Tinos island";
        public static string AroundMykonos6Html = @"Half an hour by boat. The so called “handmade” island, island of artists. Definitely visit the museum of marble crafts.";

        public static string AroundMykonos7TitleHtml = "Tickets";
        public static string AroundMykonos7Html = @"There are many travel agencies you can choose from.Ilianthos Houses proposes:";
	}
}