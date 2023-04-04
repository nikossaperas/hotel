using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Hardware.Lights;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Activities;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Services;
using Hotel.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;

namespace Hotel.Droid.Adapters
{
    public class InfoItemsAdapter : RecyclerView.Adapter, IHotelAdapter
    {
        private List<InformationItem> infos;
        private InfoTypeActivity.InfoItemClickListener infoItemClickListener;
        private InfoTypeActivity.InfoItemShareClickListener infoItemShareClickListener;

        public override int ItemCount => this.infos == null ? 0 : this.infos.Count;

        public InfoItemsAdapter(List<InformationItem> infos)
        {
            this.infos = infos;
        }

        public InfoItemsAdapter()
        {
        }

        public InfoItemsAdapter(List<InformationItem> infos, InfoTypeActivity.InfoItemClickListener infoItemClickListener, InfoTypeActivity.InfoItemShareClickListener infoItemShareClickListener)
        {
            this.infos = infos;
            this.infoItemClickListener = infoItemClickListener;
            this.infoItemShareClickListener = infoItemShareClickListener;
        }

        public InfoItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }

        public List<InformationItem> GetModel()
        {
            return this.infos;
        }

        public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
        {
            InformationItem infoItem = this.infos[position];

            if (holder is InfoItemViewHolder infoItemHolder)
            {
                infoItemHolder.SetView(infoItem);
                infoItemHolder.SetListeners(this.infoItemClickListener, this.infoItemShareClickListener);
                infoItemHolder.BindSubscriptions();

                infoItemHolder.Title.Text = infoItem.Title;
                infoItemHolder.DescriptionText.Text = infoItem.Text;
                infoItemHolder.More.Tag = position.ToString();
                infoItemHolder.Share.Tag = position.ToString();

                infoItemHolder.Image.SetImageDrawable(null);
                SetLoadingImage(infoItemHolder, infoItem);
                SetImage(infoItemHolder, infoItem);
            }
        }

        private void SetLoadingImage(InfoItemViewHolder infoItemHolder, InformationItem infoItem)
        {
            try
            {
                //If the image is in cache do not add the Loading Image
                if (ServicesProvider.ImageKeysHolder.IsImageInCache(infoItem.ImageName, Enums.ImageType.Info.ToString()))
                    return;

                if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"ImageLoading_{default(int)}_{UIHelper.GetStandardImageHalfHeightInPixels()}", Enums.ImageType.Common.ToString()))
                {
                    UIHelper.PreloadRequiredImage("ImageLoading", default(int), UIHelper.GetStandardImageHalfHeightInPixels());
                    return;
                }

                ImageService.Instance.LoadUrl(Urls.GetGifImageUrl("ImageLoading", default(int), UIHelper.GetStandardImageHalfHeightInPixels()))
                .CacheKey($"ImageLoading_{default(int)}_{UIHelper.GetStandardImageHalfHeightInPixels()}")
                .DownSample(default(int), UIHelper.GetStandardImageHalfHeightInPixels())
                .Retry(Constants.ImageRetryAttempts)
                .FadeAnimation(false)
                .Into(infoItemHolder.ImageLoading);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void SetImage(InfoItemViewHolder infoItemHolder, InformationItem infoItem)
        {
            Task.Run(async () =>
            {
                try
                {
                    await ImageService.Instance
                        .LoadUrl(Urls.GetInfoItemImageUrl(infoItem.ImageName))
                        .DownSample(0, DroidUtils.GetPixelsFromDP(infoItemHolder.Image.Context, 280))
                        .Success(() =>
                        {
                            Task.Run(() => {
                                ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Info.ToString(), infoItem.ImageName);
                            });
                        })
                        .Retry(Constants.ImageRetryAttempts)
                        .CacheKey(infoItem.ImageName)
                        .FadeAnimation(true)
                        .IntoAsync(infoItemHolder.Image);

                    MainThread.BeginInvokeOnMainThread(() => {
                        infoItemHolder.ImageLoading.SetImageDrawable(null);
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
        {
            View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
            return new InfoItemViewHolder(itemView);
        }

        public override int GetItemViewType(int position)
        {
            return Resource.Layout.holder_infoitem;
        }

        public override void OnViewRecycled(Java.Lang.Object holder)
        {
            (holder as InfoItemViewHolder)?.DisposeSubscriptions();
            base.OnViewRecycled(holder);
        }

        public void Destroy()
        {
            this.infos = null;
            this.infoItemClickListener = null;
            this.infoItemShareClickListener = null;
        }
    }
}