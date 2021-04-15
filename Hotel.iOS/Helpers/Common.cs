namespace Hotel.iOS.Helpers
{
    public static class Common
    {
        public static string GetUserIdentifier(string roomNumber, string email)
        {
			var userIdentifier = !string.IsNullOrEmpty(roomNumber)
					? $"Room Number:{roomNumber} {(string.IsNullOrEmpty(email) ? "" : $" ({email})")}"
				: $"Email: {email}";

			return userIdentifier;
		}
	} 
}