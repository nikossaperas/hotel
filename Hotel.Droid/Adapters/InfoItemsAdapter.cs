using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Activities;
using Hotel.Droid.Helpers;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class InfoItemsAdapter : RecyclerView.Adapter
	{
		private List<InformationItem> Infos;
		private InfoTypeActivity.InfoItemClickListener InfoItemClickListener;
		private InfoTypeActivity.InfoItemShareClickListener InfoItemShareClickListener;

		public override int ItemCount => this.Infos.Count;

		public InfoItemsAdapter(List<InformationItem> infos)
		{
			this.Infos = infos;
		}

		public InfoItemsAdapter()
		{
		}

		public InfoItemsAdapter(List<InformationItem> infos, InfoTypeActivity.InfoItemClickListener infoItemClickListener, InfoTypeActivity.InfoItemShareClickListener infoItemShareClickListener)
		{
			this.Infos = infos;
			this.InfoItemClickListener = infoItemClickListener;
			this.InfoItemShareClickListener = infoItemShareClickListener;
		}

		public InfoItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public List<InformationItem> GetModel()
		{
			return this.Infos;
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			InformationItem infoItem = this.Infos[position];

			if (holder is InfoItemViewHolder infoItemHolder)
			{
				infoItemHolder.BindSubscriptions();

				infoItemHolder.Image.SetImageDrawable(null);

				_ = Task.Run(async () =>
				{
					try
					{
						await ImageService.Instance
							.LoadUrl(Urls.GetInfoItemImageUrl(infoItem.ImageName))
							.Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Info.ToString(), infoItem.ImageName); })
							.Retry(3)
							.CacheKey(infoItem.ImageName)
							.FadeAnimation(true)
							.IntoAsync(infoItemHolder.Image);
					}
					catch (Exception)
					{

					}
				});

				infoItemHolder.Title.Text = infoItem.Title;
				infoItemHolder.DescriptionText.Text = infoItem.Text;
				infoItemHolder.More.Tag = position.ToString();
				infoItemHolder.Share.Tag = position.ToString();
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context).Inflate(viewType, parent, false);
			return new InfoItemViewHolder(itemView, this.InfoItemClickListener, this.InfoItemShareClickListener);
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

		protected override void Dispose(bool disposing)
		{
			this.Infos = null;
			this.InfoItemClickListener = null;
			this.InfoItemShareClickListener = null;
			base.Dispose(disposing);
		}
	}
}