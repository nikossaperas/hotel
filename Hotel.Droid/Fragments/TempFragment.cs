using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

namespace Hotel.Droid.Fragments
{
	public class CarouselItemClickListener
	{
		public void OnClick(View v)
		{

		}
	}

	public class MealRequestMonitorItemClickListener
	{
		public void OnClick(View senderView, View itemView)
		{ 
		}
	}

	public class MealRequestMonitorMenuItemClickListener
	{
		public void OnClick(View senderView, View itemView)
		{ 
		}
	}

	public class NotificationItemClickListener : Java.Lang.Object, View.IOnClickListener
	{
		public void OnClick(View v)
		{
			throw new NotImplementedException();
		}
	}

	public class RequestedServiceItemClickListener
	{
		public void OnClick(View senderView, View itemView)
		{ 

		}
	}
}