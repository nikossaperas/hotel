using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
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
        private MarginItemDecoration itemDecoration;

        private string infoOptionType;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_info_type);

            if (this.SupportActionBar != null)
            {
                this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
                this.SupportActionBar.SetDisplayShowHomeEnabled(true);

                this.SupportActionBar.SetDisplayShowCustomEnabled(true);
                this.SupportActionBar.SetDisplayShowTitleEnabled(false);

                var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
                this.SupportActionBar.CustomView = titleBarView;
            }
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
            infoOptionType = this.Intent.GetStringExtra("InfoOption");
            if (string.IsNullOrEmpty(infoOptionType))
            {
                Finish();
            }

            this.InfosItemsRecycler = FindViewById<RecyclerView>(Resource.Id.info_type_recyclerView);
            this.InfosItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            if (this.itemDecoration != null)
                this.InfosItemsRecycler.RemoveItemDecoration(this.itemDecoration);

            this.itemDecoration = new MarginItemDecoration((int) Resources.GetDimension(Resource.Dimension.recycler_items_space));
            this.InfosItemsRecycler.AddItemDecoration(itemDecoration);

            this.InfosItemsRecycler.AddItemDecoration(this.itemDecoration);


            this.InfosItemsRecycler.ClearOnScrollListeners();
            this.InfosItemsRecycler.AddOnScrollListener(new InfosItemsScrollListener());

            this.progressBar = FindViewById<ProgressBar>(Resource.Id.info_type__progressbar_loading);
            this.txtMessage = FindViewById<TextView>(Resource.Id.info_type__txt_message);

            if (this.SupportActionBar != null)
                this.SupportActionBar.CustomView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).TextFormatted = UIHelper.GetSpannableWithFontForString(this, infoOptionType);
            
            var infoItemsAdapter = this.InfosItemsRecycler.GetAdapter() as InfoItemsAdapter;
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
                var infoItemsAdapter = new InfoItemsAdapter(infos, new InfoItemClickListener(this.InfosItemsRecycler, this), new InfoItemShareClickListener(this.InfosItemsRecycler));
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
            var existingExtras = this.Intent.Extras ?? new Bundle();
            existingExtras.PutString("InfoOption", infoOptionType);
            this.Intent.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private void DisposeSubscriptions()
        {
            this.getInfosByTypeTask?.Cancel(true);
            this.InfosItemsRecycler?.SetLayoutManager(null);
            this.InfosItemsRecycler?.SetAdapter(null);
            this.InfosItemsRecycler?.ClearOnScrollListeners();
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        private class GetInfosByTypeTask : AsyncTask
        {
            private WeakReference<InfoTypeActivity> infoTypeActivity;
            private List<InformationItem> infos;
            private string Message;
            private string infoOptionType;

            public GetInfosByTypeTask(InfoTypeActivity activity, string infotype)
            {
                this.infoTypeActivity = new WeakReference<InfoTypeActivity>(activity);
                this.infoOptionType = infotype;
            }

            protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
            {
                var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync($"http://ilianthoshouses.com/InfoItems/{this.infoOptionType}?type=json");

                Func<Task> getModels = async () =>
                {
                    var resultsresponse = await getModelsTask;
                    this.infos = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InformationItem>>(resultsresponse.Content.ReadAsStringAsync().Result);
                };

                try
                {
                    getModels().Wait();
                }
                catch (Exception ex)
                {
                    this.infoTypeActivity.TryGetTarget(out var infoActivity);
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
                return null;
            }

            protected override void OnPostExecute(Java.Lang.Object result)
            {
                this.infoTypeActivity.TryGetTarget(out var infoActivity);
                infoActivity?.HandleModel(this.infos, this.Message);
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
                itemsInfoRecycler.TryGetTarget(out var recycler);
                infoTypeActivity.TryGetTarget(out var activity);

                if (recycler != null && activity != null)
                {
                    if (int.TryParse(v.Tag.ToString(), out int itemPosition))
                    {
                        var infoItemsAdapter = recycler.GetAdapter() as InfoItemsAdapter;
                        var infoItem = infoItemsAdapter?.GetModel().ElementAt(itemPosition);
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
                itemsInfoRecycler.TryGetTarget(out var recycler);
                
                if (recycler != null)
                {
                    if (int.TryParse(v.Tag.ToString(), out int itemPosition))
                    {
                        var infoItemsAdapter = recycler.GetAdapter() as InfoItemsAdapter;
                        var infoItem = infoItemsAdapter?.GetModel().ElementAt(itemPosition);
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