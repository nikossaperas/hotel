using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Services;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class InfoTypeActivity : AbstractActivity
	{
		private GetInfosByTypeTask getInfosByTypeTask;
		private RecyclerView InfosItemsRecycler;
		private TextView txtMessage;
		private ProgressBar progressBar;

		private string infoOptionType;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_info_type);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			if (titleBarView != null)
				this.SupportActionBar.CustomView = titleBarView;
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			if (item.ItemId == Android.Resource.Id.Home)
			{
				OnBackPressed();
				return true;
			}
			else
			{
				return base.OnOptionsItemSelected(item);
			}
		}

		private void Init()
		{
			infoOptionType = this.Intent?.GetStringExtra("InfoOption");
			if (string.IsNullOrEmpty(infoOptionType))
			{
				Finish();
			}

			this.InfosItemsRecycler = FindViewById<RecyclerView>(Resource.Id.info_type_recyclerView);
			this.progressBar = FindViewById<ProgressBar>(Resource.Id.info_type__progressbar_loading);
			this.txtMessage = FindViewById<TextView>(Resource.Id.info_type__txt_message);

			if (this.InfosItemsRecycler == null || this.progressBar == null || this.txtMessage == null)
				return;

			if (this.InfosItemsRecycler.GetLayoutManager() == null)
				this.InfosItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			if (this.InfosItemsRecycler.ItemDecorationCount == 0)
			{
				int recyclerItemSpace = (int)(Resources?.GetDimension(Resource.Dimension.recycler_items_space) ?? default(int));
				var itemDecoration = new MarginItemDecoration(recyclerItemSpace);
				this.InfosItemsRecycler.AddItemDecoration(itemDecoration);
			}

			this.InfosItemsRecycler.SaveEnabled = true;

			this.InfosItemsRecycler.ClearOnScrollListeners();
			this.InfosItemsRecycler.AddOnScrollListener(new InfosItemsScrollListener());

			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, infoOptionType);

			BindSubscriptions();
			InitFlow();
		}

		public void HandleModel(List<InformationItem> infos, string message)
		{
			if (!string.IsNullOrEmpty(message))
			{
				this.txtMessage.Visibility = ViewStates.Visible;
				this.txtMessage.Text = message;
				this.progressBar.Visibility = ViewStates.Gone;
				this.InfosItemsRecycler.Visibility = ViewStates.Gone;
			}
			else
			{
				InfoItemsAdapter infoItemsAdapter = new InfoItemsAdapter(infos, new InfoItemClickListener(this.InfosItemsRecycler, this), new InfoItemShareClickListener(this.InfosItemsRecycler));
				this.InfosItemsRecycler.SetAdapter(infoItemsAdapter);

				this.progressBar.Visibility = ViewStates.Gone;
				this.InfosItemsRecycler.Visibility = ViewStates.Visible;
				this.txtMessage.Visibility = ViewStates.Gone;
			}
		}
		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("InfoOption", infoOptionType);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void InitFlow()
		{
			InfoItemsAdapter infoItemsAdapter = this.InfosItemsRecycler.GetAdapter() as InfoItemsAdapter;
			if (infoItemsAdapter == null)
			{
				this.progressBar.Visibility = ViewStates.Visible;
				this.InfosItemsRecycler.Visibility = ViewStates.Gone;
				this.txtMessage.Visibility = ViewStates.Gone;

				this.getInfosByTypeTask = new GetInfosByTypeTask(this, this.infoOptionType);
				this.getInfosByTypeTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			else
			{
				this.progressBar.Visibility = ViewStates.Gone;
				this.InfosItemsRecycler.Visibility = ViewStates.Visible;
				this.txtMessage.Visibility = ViewStates.Gone;
			}
		}

		private void BindSubscriptions()
		{

		}

		private void DisposeSubscriptions()
		{
			this.getInfosByTypeTask?.Cancel(true);
			this.getInfosByTypeTask = null;

			this.InfosItemsRecycler?.ClearOnScrollListeners();
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnDestroy()
		{
			(this.InfosItemsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			this.InfosItemsRecycler?.GetAdapter()?.Dispose();
			this.InfosItemsRecycler?.SetAdapter(null);
			base.OnDestroy();
		}

		private class GetInfosByTypeTask : AsyncTask
		{
			private WeakReference<InfoTypeActivity> InfoTypeActivity;
			private List<InformationItem> Infos;
			private string Message;
			private string InfoOptionType;

			public GetInfosByTypeTask(InfoTypeActivity activity, string infotype)
			{
				this.InfoTypeActivity = new WeakReference<InfoTypeActivity>(activity);
				this.InfoOptionType = infotype;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					string infoItemsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.InformationItems.ToString() + InfoOptionType);
					if (!string.IsNullOrEmpty(infoItemsJsonString))
					{
						this.Infos = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InformationItem>>(infoItemsJsonString);
						return null;
					}

					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetModels = async () =>
					{
						HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetInfosUrl(this.InfoOptionType));
						string InfosJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

						if (!string.IsNullOrEmpty(InfosJsonString))
							ServicesProvider.Cache.Set(Enums.CacheItem.InformationItems.ToString() + InfoOptionType, InfosJsonString, DroidUtils.GetTimespanUntilStaticContentExpiration());

						this.Infos = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InformationItem>>(InfosJsonString);
					};

					GetModels().Wait();
				}
				catch (Exception ex)
				{
					this.InfoTypeActivity.TryGetTarget(out InfoTypeActivity infoActivity);
					if (infoActivity != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.Message = infoActivity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.Message = infoActivity.GetString(Resource.String.general_error);
						}
					}
				}
				finally
				{
					httpClient?.Dispose();
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.InfoTypeActivity.TryGetTarget(out InfoTypeActivity infoActivity);
				infoActivity?.HandleModel(this.Infos, this.Message);
			}
		}

		public class InfoItemClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<RecyclerView> itemsInfoRecycler;
			private WeakReference<InfoTypeActivity> infoTypeActivity;

			public InfoItemClickListener(RecyclerView recycler, InfoTypeActivity activity)
			{
				this.itemsInfoRecycler = new WeakReference<RecyclerView>(recycler);
				this.infoTypeActivity = new WeakReference<InfoTypeActivity>(activity);
			}

			public void OnClick(View v)
			{
				itemsInfoRecycler.TryGetTarget(out RecyclerView recycler);
				infoTypeActivity.TryGetTarget(out InfoTypeActivity activity);

				if (recycler != null && activity != null && v.Tag != null)
				{
					if (int.TryParse(v.Tag.ToString(), out int itemPosition))
					{
						InfoItemsAdapter infoItemsAdapter = recycler.GetAdapter() as InfoItemsAdapter;
						InformationItem infoItem = infoItemsAdapter?.GetModel().ElementAt(itemPosition);
						if (infoItem != null)
						{
							Android.Net.Uri uri = Android.Net.Uri.Parse(infoItem.MoreUrl);
							Intent intent = new Intent(Intent.ActionView, uri);
							activity.StartActivity(intent);
						}
					}
				}
			}
		}

		private class InfosItemsScrollListener : RecyclerView.OnScrollListener
		{
			public override void OnScrollStateChanged(RecyclerView recyclerView, int newState)
			{
				base.OnScrollStateChanged(recyclerView, newState);
				switch (newState)
				{
					case RecyclerView.ScrollStateDragging:
						//ImageService.Instance.SetPauseWork(true);
						break;

					case RecyclerView.ScrollStateIdle:
						//ImageService.Instance.SetPauseWork(false);
						break;
				}
			}
		}

		public class InfoItemShareClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<RecyclerView> itemsInfoRecycler;

			public InfoItemShareClickListener(RecyclerView recycler)
			{
				this.itemsInfoRecycler = new WeakReference<RecyclerView>(recycler);
			}
			public async void OnClick(View v)
			{
				itemsInfoRecycler.TryGetTarget(out RecyclerView recycler);

				if (recycler != null && v.Tag != null)
				{
					if (int.TryParse(v.Tag.ToString(), out int itemPosition))
					{
						InfoItemsAdapter infoItemsAdapter = recycler.GetAdapter() as InfoItemsAdapter;
						InformationItem infoItem = infoItemsAdapter?.GetModel().ElementAt(itemPosition);
						if (infoItem != null)
						{
							await Share.RequestAsync(new ShareTextRequest
							{
								Uri = infoItem.MoreUrl,
								Title = infoItem.Title
							});
						}
					}
				}
			}
		}
	}
}