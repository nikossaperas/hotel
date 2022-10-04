using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Helpers;
using Framework.Models;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class ComplaintsMonitorActivity : AbstractActivity
    {
        private RecyclerView ComplaintsRecycler;
        private ProgressBar ComplaintsProgressBar;
        private TextView TextMessage;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_complaints_monitor);

            if (this.SupportActionBar == null)
                return;

            this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            this.SupportActionBar.SetDisplayShowHomeEnabled(true);

            this.SupportActionBar.SetDisplayShowCustomEnabled(true);
            this.SupportActionBar.SetDisplayShowTitleEnabled(false);

            View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
            TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

            if (titleBarView == null || titleBarTextView == null)
                return;

            titleBarTextView.Text = "Complaints";
            this.SupportActionBar.CustomView = titleBarView;
        }

        public void Init()
        {
            this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_complaints_monitor_constraint_layout);
            this.ComplaintsRecycler = FindViewById<RecyclerView>(Resource.Id.activity_complaints_monitor_complaints_recyclerView);
            this.ComplaintsProgressBar = FindViewById<ProgressBar>(Resource.Id.activity_complaints_monitor_complaints_progress);
            this.TextMessage = FindViewById<TextView>(Resource.Id.activity_complaints_monitor_txt_message);

            if (this.ParentView == null || this.ComplaintsRecycler == null || this.ComplaintsProgressBar == null || this.TextMessage == null)
                return;

            if (this.ComplaintsRecycler.GetLayoutManager() == null)
                this.ComplaintsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

            if (this.ComplaintsRecycler.ItemDecorationCount == 0)
            {
                MarginItemDecoration itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
                this.ComplaintsRecycler.AddItemDecoration(itemDecoration);
            }

            this.ComplaintsRecycler.SaveEnabled = true;
            this.ComplaintsRecycler.NestedScrollingEnabled = false;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            this.ComplaintsProgressBar.Visibility = ViewStates.Visible;
            this.ComplaintsRecycler.Visibility = ViewStates.Gone;

            Task.Run(async () => {
                Tuple<List<Complaint>, string> result = await GetComplaints();
                MainThread.BeginInvokeOnMainThread(() => { HandleModel(result.Item1, result.Item2); });
            });
        }

        public void HandleModel(List<Complaint> complaints, string message)
        {
            this.ComplaintsProgressBar.Visibility = ViewStates.Gone;
            if (!string.IsNullOrEmpty(message))
            {
                this.TextMessage.Visibility = ViewStates.Visible;
                this.TextMessage.Text = message;
                this.ComplaintsRecycler.Visibility = ViewStates.Gone;
            }
            else
            {
                if (this.ComplaintsRecycler.GetAdapter() is ComplaintsMonitorAdapter notificationsAdapter)
                {
                    notificationsAdapter.SetModel(complaints);
                    notificationsAdapter.SetItemClickListener(new ComplaintItemClickListener(this));
                    notificationsAdapter.NotifyDataSetChanged();
                }
                else
                {
                    ComplaintsMonitorAdapter newAdapter = new ComplaintsMonitorAdapter(complaints);
                    newAdapter.SetItemClickListener(new ComplaintItemClickListener(this));
                    this.ComplaintsRecycler.SetAdapter(newAdapter);
                    this.ComplaintsRecycler.GetAdapter().NotifyDataSetChanged();
                }

                this.ComplaintsRecycler.Visibility = ViewStates.Visible;
                this.TextMessage.Visibility = ViewStates.Gone;
            }
        }

        public void ComlaintItemClick(string complaintId)
        {
            Complaint complaintModel = (this.ComplaintsRecycler.GetAdapter() as ComplaintsMonitorAdapter)?.GetModel()?.FirstOrDefault(c => c.Id == int.Parse(complaintId));

            if (complaintModel == null)
                return;

            Intent complaintRespondMonitorActivity = new Intent(this, typeof(ComplaintRespondMonitorActivity));

            complaintRespondMonitorActivity.PutExtra("complaintModel", JsonConvert.SerializeObject(complaintModel));
            this.StartActivity(complaintRespondMonitorActivity);
        }

        private void BindSubscriptions()
        {

        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        public void DisposeSubscriptions()
        {
            this.ComplaintsRecycler?.SetLayoutManager(null);

            //Destroy the adapter so that is forcely recreated
            (this.ComplaintsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
            this.ComplaintsRecycler?.GetAdapter()?.Dispose();
            this.ComplaintsRecycler?.SetAdapter(null);
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private async Task<Tuple<List<Complaint>, string>> GetComplaints()
        {
            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetAllComplaintsUrl());
                string copmlaintsJsonString = resultsResponse.Content.ReadAsStringAsync().Result;

                return new Tuple<List<Complaint>, string>(JsonConvert.DeserializeObject<List<Complaint>>(copmlaintsJsonString, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" }), null);
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    return new Tuple<List<Complaint>, string>(null, this.GetString(Resource.String.no_internet_error));
                }
                //Any other error
                else
                {
                    return new Tuple<List<Complaint>, string>(null, this.GetString(Resource.String.general_error));
                }
            }
            finally
            {
                httpClient?.Dispose();
            }
        } 

        private class ComplaintItemClickListener : Java.Lang.Object, View.IOnClickListener
        {
            private WeakReference<ComplaintsMonitorActivity> WeakActivity;

            public ComplaintItemClickListener(ComplaintsMonitorActivity activity)
            {
                this.WeakActivity = new WeakReference<ComplaintsMonitorActivity>(activity);
            }

            public void OnClick(View v)
            {
                ComplaintsMonitorActivity activity;
                if (this.WeakActivity.TryGetTarget(out activity))
                {
                    string complaintId = v.Tag.ToString();
                    activity.ComlaintItemClick(complaintId);
                }
            }
        }
    }
}