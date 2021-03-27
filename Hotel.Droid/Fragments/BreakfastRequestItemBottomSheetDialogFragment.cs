using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Google.Android.Material.BottomSheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hotel.Droid.Fragments
{
	public class BreakfastRequestItemBottomSheetDialogFragment : BottomSheetDialogFragment
	{
		public BreakfastRequestItemBottomSheetDialogFragment()
		{

		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.dialog_fragment_breakfast_request_item,container,false);
			
			return view;
		}
	}
}