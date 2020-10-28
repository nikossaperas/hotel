using System.Collections.Generic;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Newtonsoft.Json;

namespace Hotel.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class RoomAmenitiesActivity : AbstractActivity
    {
        private House House;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_amentities);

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

        private List<FlatAmenity> ConvertToFlatAmentities(Ammentities ammentities)
        {
            var flatAmetnties = new List<FlatAmenity>();

            foreach (var group in ammentities.Groups)
            {
                flatAmetnties.Add(new FlatAmenity { Title = group.Title, Type = FlatAmenityType.GroupHeader });
                foreach (var section in group.Sections)
                {
                    flatAmetnties.Add(new FlatAmenity { Title = section.Title, Text = section.Text, Type = FlatAmenityType.GroupItem });
                }
            }
            return flatAmetnties;
        }

        private void Init()
        {
            if (this.Intent.GetStringExtra("houseModel") != null)
            {
                this.House = JsonConvert.DeserializeObject<House>(this.Intent.GetStringExtra("houseModel"));
            }
            else
            {
                Finish();
            }

            if (this.SupportActionBar != null)                           
                this.SupportActionBar.CustomView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).TextFormatted = UIHelper.GetSpannableWithFontForString(this, DroidUtils.GetHouseName(this.House.Name));                    
            
            var amentitiesRecycler = FindViewById<RecyclerView>(Resource.Id.amentities_recyclerView);
            amentitiesRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));
            if (amentitiesRecycler.GetAdapter() == null)
            {
                amentitiesRecycler.SetAdapter(new AmentitiesAdapter(ConvertToFlatAmentities(this.House.Ammentities)));
            }
        }
        private void DisposeSubscriptions()
        {

        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            var existingExtras = this.Intent.Extras ?? new Bundle();
            existingExtras.PutString("houseModel", JsonConvert.SerializeObject(this.House));
            this.Intent.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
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
    }
}