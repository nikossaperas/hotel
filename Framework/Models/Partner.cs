namespace Framework.Models
{
	public class Partner
	{
		public string UserId { get; set; }
		public string Email { get; set; }
		public int Role {get;set;}
		public string InstallationId { get; set; }
	}

	public class InstallationIdEntry
	{
		public int Id { get; set; }
		public string UserId { get; set; }
		public string InstallationId { get; set; }
	}
}
