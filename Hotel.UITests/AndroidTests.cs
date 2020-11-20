using System;
using System.Linq;
using NUnit.Framework;
using Xamarin.UITest;
using Xamarin.UITest.Queries;
using System.Collections.Generic;
using Xamarin.UITest.Android;

namespace Hotel.UITests
{
    [TestFixture(Platform.Android)]
    
    public class AndroidTests
    {
        IApp app;
        Platform platform;

        public AndroidTests(Platform platform)
        {
            this.platform = platform;
        }

		[SetUp]
		public void BeforeEachTest()
		{
			app = AppInitializer.StartApp(platform);
			//REPL
			//https://docs.microsoft.com/en-us/appcenter/test-cloud/uitest/working-with-repl?tabs=vswin
			//Connect the phone to usb
			//Download the SDK-from SDK manager-that the device is running on
			//Build in Release/Archive and create the .apk
			//Use the apk path to the location below and uncomment the StartRepl Test method.
			//Open TestExplorer tab on Visual Studio and run the StartRepl
			//app = ConfigureApp.Android.ApkFile(@"C:\Users\nsaperas\Desktop\IlianthosHouses_apk\ilianthoshouses.android.apk").StartApp();
		}


		//[Test]
		//public void StartRepl()
		//{
		//app.Repl();
		//}

		//[Test]
		//public void LaunchScreenLoaded()
		//{
		//    AppResult[] results = app.WaitForElement(c => c.Marked("splash_progressbar_loading"));
		//    app.Screenshot("Launch Screen is displayed");
		//    Assert.IsTrue(results.Any());
		//}

		[Test]
		public void MainActivityLoaded()
		{
			AppResult[] results = app.WaitForElement(c => c.Marked("drawer_layout"), timeout: TimeSpan.FromSeconds(15));
			app.Screenshot("Main Activity is displayed");
			Assert.IsTrue(results.Any());
		}

		//[Test]
		//public void MenuOpens()
		//{
		//	AppResult[] results = OpenMenu(takeScreenShot: true);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		Assert.Pass();
		//	}
		//}

		//private AppResult[] OpenMenu(bool takeScreenShot)
		//{
		//	AppResult[] results = app.WaitForElement(c => c.Marked("drawer_layout"), timeout: TimeSpan.FromSeconds(15));
		//	List<AppResult> menuItems = new List<AppResult>();
		//	if (!results.Any())
		//	{
		//		return results;
		//	}
		//	else
		//	{
		//		app.TapCoordinates(84, 159);
		//		menuItems = app.WaitForElement(c => c.Marked("Helios Villa"), timeout: TimeSpan.FromMinutes(2)).ToList();

		//		if (takeScreenShot)
		//			app.Screenshot("Menu Opens");
		//	}

		//	return results;
		//}

		//[Test]
		//public void HeliosVilla()
		//{
		//	List<AppResult> houseScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Helios Villa"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Helios Villa"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		houseScreenElements = app.WaitForElement(c => c.Marked("scrollview_fragment_house"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		app.Screenshot("Helios Villa");
		//	}

		//	Assert.IsTrue(houseScreenElements.Any());
		//}

		//[Test]
		//public void AnthosHouse()
		//{
		//	List<AppResult> houseScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Anthos House"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Anthos House"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		houseScreenElements = app.WaitForElement(c => c.Marked("scrollview_fragment_house"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		app.Screenshot("Anthos House");
		//	}

		//	Assert.IsTrue(houseScreenElements.Any());
		//}

		//[Test]
		//public void FaethonHouse()
		//{
		//	List<AppResult> houseScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Faethon House"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Faethon House"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		houseScreenElements = app.WaitForElement(c => c.Marked("scrollview_fragment_house"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		app.Screenshot("Faethon House");
		//	}

		//	Assert.IsTrue(houseScreenElements.Any());
		//}

		//[Test]
		//public void ThingsToDo()
		//{
		//	List<AppResult> ThingsToDoScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Things to do"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Things to do"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		ThingsToDoScreenElements = app.WaitForElement(c => c.Marked("main_fragment_viewpager_next_fab"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		app.Screenshot("ThingsToDo");
		//	}

		//	Assert.IsTrue(ThingsToDoScreenElements.Any());
		//}

		//[Test]
		//public void ThingsToDoScroll()
		//{
		//	List<AppResult> EventsScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Things to do"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Things to do"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		EventsScreenElements = app.WaitForElement(c => c.Marked("main_fragment_viewpager_next_fab"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		//Test horizontal parallax
		//		(app as AndroidApp)?.ScrollToHorizontalStart();

		//		//Wait for the scroll to happen
		//		EventsScreenElements = app.WaitForElement(c => c.Marked("main_fragment_viewpager_next_fab"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		app.Screenshot("Things to do Scroll");
		//	}

		//	Assert.IsTrue(EventsScreenElements.Any());
		//}

		//[Test]
		//public void Events()
		//{
		//	List<AppResult> EventsScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Events"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Events"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		EventsScreenElements = app.WaitForElement(c => c.Marked("notifications_recyclerView"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		app.Screenshot("Events");
		//	}

		//	Assert.IsTrue(EventsScreenElements.Any());
		//}

		//[Test]
		//public void EventClick()
		//{
		//	List<AppResult> EventScreenElements = new List<AppResult>();
		//	List<AppResult> EventsScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Events"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Events"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		EventsScreenElements = app.WaitForElement(c => c.Marked("notifications_recyclerView"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		if (!EventsScreenElements.Any())
		//		{
		//			Assert.Fail();
		//		}
		//		else
		//		{
		//			var events = app.Query(c => c.Marked("notification_imageView_thumb"));
		//			if (!events.Any())
		//			{
		//				Assert.Fail();
		//			}
		//			else
		//			{
		//				//Maybe double tap?
		//				app.Tap(c => c.Marked("notification_imageView_thumb").Index(0));

		//				EventScreenElements = app.WaitForElement(c => c.Marked("notification_imageView"), timeout: TimeSpan.FromMinutes(1)).ToList();
		//			}

		//			Assert.IsTrue(EventScreenElements.Any());
		//		}
		//	}
		//}

		//[Test]
		//public void Map()
		//{
		//	List<AppResult> MapScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Map"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Map"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		MapScreenElements = app.WaitForElement(c => c.Marked("things_to_do_map_container"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		app.Screenshot("Map");
		//	}

		//	Assert.IsTrue(MapScreenElements.Any());
		//}

		//[Test]
		//public void Information()
		//{
		//	List<AppResult> InformationScreenElements = new List<AppResult>();
		//	AppResult[] results = OpenMenu(takeScreenShot: false);
		//	if (!results.Any())
		//	{
		//		Assert.Fail();
		//	}
		//	else
		//	{
		//		app.WaitForElement(c => c.Marked("Information"), timeout: TimeSpan.FromMinutes(2)).ToList();
		//		app.DoubleTap(c => c.Marked("Information"));

		//		//Close the menu!
		//		(app as AndroidApp)?.ScrollToHorizontalEnd();
		//		InformationScreenElements = app.WaitForElement(c => c.Marked("Restaurants"), timeout: TimeSpan.FromMinutes(1)).ToList();

		//		app.Screenshot("Information");
		//	}

		//	Assert.IsTrue(InformationScreenElements.Any());
		//}

    }
}
