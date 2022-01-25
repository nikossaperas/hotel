using Framework.Interfaces;
using System;
using System.Collections.Generic;

namespace Hotel.Droid.Interfaces
{
	public interface IFirebaseRequestEventListener
	{
		public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels);
	}
}