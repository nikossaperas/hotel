using Framework.Interfaces;
using System;
using System.Collections.Generic;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IFirebaseRequestEventListener
	{
		public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels);
	}
}