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
            if (!UIHelper.IsActivityVisible(this))
                return;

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

                Task.Run(async () =>
                {
                    Tuple<List<InformationItem>, string> result = await GetInfosByType(this.infoOptionType);
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        HandleModel(result.Item1, result.Item2);
                    });
                });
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

        private async Task<Tuple<List<InformationItem>, string>> GetInfosByType(string infotype)
        {
            List<InformationItem> infos = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                string infoItemsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.InformationItems.ToString() + infotype);
                if (!string.IsNullOrEmpty(infoItemsJsonString))
                {
                    infos = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InformationItem>>(infoItemsJsonString);
                }
                else
                {
                    httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                    HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetInfosUrl(infotype));
                    string InfosJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

                    if (!string.IsNullOrEmpty(InfosJsonString))
                    {
                        infos = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InformationItem>>(InfosJsonString);
                        ServicesProvider.Cache.Set(Enums.CacheItem.InformationItems.ToString() + infotype, InfosJsonString, DroidUtils.GetTimespanUntilStaticContentExpiration());
                    }
                }
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = this.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<List<InformationItem>, string>(infos, message);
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
                            if (infoItem.MoreUrl.StartsWith("+30"))
                            {
                                Intent intent = new Intent(Intent.ActionDial, Android.Net.Uri.Parse("tel:" + infoItem.MoreUrl));
                                activity.StartActivity(intent);
                            }
                            else
                            {
                                Android.Net.Uri uri = Android.Net.Uri.Parse(infoItem.MoreUrl);
                                Intent intent = new Intent(Intent.ActionView, uri);
                                activity.StartActivity(intent);
                            }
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