using System;
using System.Collections.Generic;
using Framework.Interfaces;

namespace Hotel.iOS.Interfaces
{
	public interface IFirebaseRequestEventListener
	{
		public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels);
	}
}

