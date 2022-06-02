using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using System.Reactive.Linq;
using Xamarin.Essentials;
using AndroidX.AppCompat.Widget;
using AndroidX.CardView.Widget;
using AndroidX.Fragment.App;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using ZXing.Mobile;
using Framework.Helpers;
using Hotel.Droid.Activities;
using Hotel.Droid.Services;
using ZXing;
using Hotel.Droid.CustomViews;

namespace Hotel.Droid.Fragments
{
    public class VerifyReservationFragment : Fragment
    {
        private VerifyReservationTask verifyReservationTask;
        private VerifyPartnerTask verifyPartnerTask;
        private AppCompatEditText reservationCodeEditText;
        private ProgressBar submitProgress;
        private ClickRegulator VerifyResevationClickRegulator;
        private Button submitButton;
        private ImageButton qrCodeButton;
        private TextView explanatoryTextView;
        private CardView verifyReservationCardView;
        private CardView partnerCardView;
        private FloatingActionButton logOutButton;
        private ScrollView verifyReservationScrollView;
        private Button eCheckInButton;
        private Button reservationsMonitorButton;
        private Button servicesMonitorButton;
        private Button paymentsMonitorButton;
        private Button eCheckInMonitorButton;
        private Button complaintsMonitorButton;

        private CustomAlertDialog LogOutRequestDialog { get; set; }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_verify_reservation, container, false);
        }

        public void Init()
        {
            this.reservationCodeEditText = this.View.FindViewById<AppCompatEditText>(Resource.Id.edit_airbnb_reservation_code);
            this.submitProgress = this.View.FindViewById<ProgressBar>(Resource.Id.airbnb_submit_progress);
            this.submitButton = this.View.FindViewById<Button>(Resource.Id.btn_airbnb_submit);
            this.qrCodeButton = this.View.FindViewById<ImageButton>(Resource.Id.btn_airbnb_qr_code);
            this.explanatoryTextView = this.View.FindViewById<TextView>(Resource.Id.verify_reservation_textview);
            this.verifyReservationCardView = this.View.FindViewById<CardView>(Resource.Id.verify_reservation_cardview);
            this.partnerCardView = this.View.FindViewById<CardView>(Resource.Id.partner_cardview);
            this.logOutButton = this.View.FindViewById<FloatingActionButton>(Resource.Id.fragment_verify_reservation_log_out_fab);
            this.verifyReservationScrollView = this.View.FindViewById<ScrollView>(Resource.Id.scrollview_fragment_verify_reservation);
            this.servicesMonitorButton = this.View.FindViewById<Button>(Resource.Id.btn_partner_services);
            this.eCheckInButton = this.View.FindViewById<Button>(Resource.Id.btn_echeckin_submit);
            this.paymentsMonitorButton = this.View.FindViewById<Button>(Resource.Id.btn_partner_payments);
            this.eCheckInMonitorButton = this.View.FindViewById<Button>(Resource.Id.btn_partner_echeckin);
            this.complaintsMonitorButton = this.View.FindViewById<Button>(Resource.Id.btn_partner_complaints);
            this.reservationsMonitorButton = this.View.FindViewById<Button>(Resource.Id.btn_partner_reservations);

            if (this.reservationCodeEditText == null || this.submitProgress == null || this.submitButton == null ||
                this.qrCodeButton == null || this.explanatoryTextView == null || this.verifyReservationCardView == null ||
                this.logOutButton == null || this.verifyReservationScrollView == null || this.servicesMonitorButton == null ||
                this.eCheckInButton == null || this.paymentsMonitorButton == null || this.eCheckInMonitorButton == null ||
                this.complaintsMonitorButton == null || this.reservationsMonitorButton == null)
                return;

            this.VerifyResevationClickRegulator = new ClickRegulator();

            logOutButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
            new int[]
            {
                           UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor(),
                           UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor()
            });

            BindSubscriptions();
            InitFlow();
        }

        private void ComplaintsMonitorButton_Click(object sender, EventArgs e)
        {
            Intent complaintsMonitorActivity = new Intent(this.Context, typeof(ComplaintsMonitorActivity));
            this.StartActivity(complaintsMonitorActivity);
        }

        private void ReservationsMonitorButton_Click(object sender, EventArgs e)
        {
            Intent reservationsMonitorActivity = new Intent(this.Context, typeof(ReservationsMonitorActivity));
            this.StartActivity(reservationsMonitorActivity);
        }

        private async void ECheckInButton_Click(object sender, EventArgs e)
        {
            bool isECheckInCompleted = await ServicesProvider.ECheckInService.IsECheckinServiceCompleted();
            if (isECheckInCompleted)
                return;

            await ServicesProvider.ECheckInService.ResetECheckInUplaod();

            Intent echeckInTermsActivityIntent = new Intent(Android.App.Application.Context, typeof(ECheckInTermsActivity));
            this.Activity.StartActivity(echeckInTermsActivityIntent);
        }

        private void ServicesButton_Click(object sender, EventArgs e)
        {
            Intent administrationActivityIntent = new Intent(this.Context, typeof(AdministrationActivity));
            this.StartActivity(administrationActivityIntent);
        }

        private void PaymentsButtonButton_Click(object sender, EventArgs e)
        {
            Intent paymentsMonitorActivity = new Intent(this.Context, typeof(PaymentsMonitorActivity));
            this.StartActivity(paymentsMonitorActivity);
        }

        private void ECheckInMonitorButton_Click(object sender, EventArgs e)
        {
            Intent eCheckInMonitorActivity = new Intent(this.Context, typeof(ECheckInMonitorActivity));
            this.StartActivity(eCheckInMonitorActivity);
        }

        private async void QrCodeButton_Click(object sender, EventArgs e)
        {
            PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (status != PermissionStatus.Granted)
                return;

            MobileBarcodeScanner scanner = new MobileBarcodeScanner();
            //Tell our scanner to use the default overlay
            scanner.UseCustomOverlay = false;

            //We can customize the top and bottom text of the default overlay
            scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
            scanner.BottomText = "Wait for the barcode to automatically scan!";

            Result result = await scanner.Scan();

            if (result != null)
            {
                string reservationCode = null;
                DroidUtils.GetQueryStringDictionaryFromURL(result.Text)?.TryGetValue("uniqueId", out reservationCode);
                if (!string.IsNullOrEmpty(reservationCode?.Trim()))
                {
                    this.submitProgress.Visibility = ViewStates.Visible;
                    //Verify the Reservation
                    this.verifyReservationTask = new VerifyReservationTask(this, reservationCode.Trim(), HotelApplication.Instance.InstallationId);
                    this.verifyReservationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
                }
                else
                {
                    UIHelper.ShowSnackBar(this.Activity, "Please try again", Snackbar.LengthShort);
                }
            }
        }

        private async void LogOutButton_Click(object sender, EventArgs e)
        {
            string message;

            string isPartner = await SecureStorage.GetAsync("isPartner");
            if (string.IsNullOrEmpty(isPartner) || bool.Parse(isPartner) == false)
                message = "By loging out all your account information will be deleted.";
            else
                message = "Dear Partner, are you sure you want to log out?";

            CustomAlertDialog logOutRequestDialog;
            if (this.LogOutRequestDialog != null)
            {
                this.LogOutRequestDialog.SetMessage(message);
                logOutRequestDialog = this.LogOutRequestDialog;
            }
            else
                logOutRequestDialog = new CustomAlertDialog(this.Activity, message, cancelAnimation: false);

            this.LogOutRequestDialog = logOutRequestDialog;
            this.LogOutRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new LogOutRequestAlertDialogListener(this, CustomAlertDialog.Selection.Positive));
            this.LogOutRequestDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.Cancel), new LogOutRequestAlertDialogListener(this, CustomAlertDialog.Selection.Negative));
            this.LogOutRequestDialog.SetCancelable(false);
            this.LogOutRequestDialog.SetAnimationAndPlay("warning.json");
            this.LogOutRequestDialog.Show();
            this.LogOutRequestDialog.SetTextAlignCenter();
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (this.VerifyResevationClickRegulator.GetAndSet(nameof(VerifyReservationFragment)))
                return;

            if (IsFormValid())
            {
                //Verify the Reservation
                this.submitProgress.Visibility = ViewStates.Visible;

                bool checkForPartner = Utils.IsValidEmail(this.reservationCodeEditText.Text.Trim());

                if (checkForPartner)
                {
                    this.verifyPartnerTask = new VerifyPartnerTask(this, this.reservationCodeEditText.Text.Trim(), HotelApplication.Instance.InstallationId);
                    this.verifyPartnerTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
                }
                else
                {
                    this.verifyReservationTask = new VerifyReservationTask(this, this.reservationCodeEditText.Text.Trim(), HotelApplication.Instance.InstallationId);
                    this.verifyReservationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
                }
            }
            else
            {
                this.VerifyResevationClickRegulator.Reset(nameof(VerifyReservationFragment));
            }
        }

        public void HandleVerifyReservationResult(bool validReservationCode, string message)
        {
            this.VerifyResevationClickRegulator.Reset(nameof(VerifyReservationFragment));

            submitProgress.Visibility = ViewStates.Gone;

            if (!string.IsNullOrEmpty(message))
            {
                UIHelper.ShowSnackBar(this.Activity, message, Snackbar.LengthLong, this.verifyReservationScrollView);
            }
            else
            {
                if (!validReservationCode)
                {
                    UIHelper.ShowSnackBar(this.Activity, "Invalid Reservation Code", Snackbar.LengthLong, this.verifyReservationScrollView);
                }
                else
                {
                    //Hide the keyboard!
                    (this.Activity as AbstractActivity)?.HideKeyboard();

                    reservationCodeEditText.Text = string.Empty;
                    UIHelper.ShowAlert(this.Activity, this.Activity.GetString(Resource.String.general_thank_you_message));
                }

                InitFlow();
            }
        }

        private void InitFlow()
        {
            Task.Run(async () =>
            {
                await SetMobileClientORPartnerUI();
            });
        }

        private async Task SetMobileClientORPartnerUI()
        {
            string isPartner = await SecureStorage.GetAsync("isPartner");

            if (!string.IsNullOrEmpty(isPartner) && bool.Parse(isPartner))
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    //Verify that the Fragment is not destroyed after getting the response  
                    if (!this.IsAdded) return;

                    logOutButton.Visibility = ViewStates.Visible;
                    verifyReservationCardView.Visibility = ViewStates.Gone;
                    partnerCardView.Visibility = ViewStates.Visible;
                    explanatoryTextView.Text = this.Activity.GetString(Resource.String.verify_partners_explenatorytext);
                    eCheckInButton.Visibility = ViewStates.Gone;
                    SetMobileClientORPartnerOuterUI(isPartner: true);
                });
            }
            else
            {
                bool validReservation = await ServicesProvider.Account.ValidReservation();
                bool isCurrentDateBeforeCheckOutDate = await ServicesProvider.Account.IsCurrentDateBeforeCheckOutDate();
                if (validReservation && isCurrentDateBeforeCheckOutDate)
                {
                    string roomNumber = await SecureStorage.GetAsync("RoomNumber");
                    string checkoutDate = await SecureStorage.GetAsync("CheckoutDate");

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        //Verify that the Fragment is not destroyed after getting the response  
                        if (!this.IsAdded)
                            return;

                        logOutButton.Visibility = ViewStates.Visible;
                        explanatoryTextView.Text = String.Format(this.Activity.GetString(Resource.String.verify_reservation_already_verified), roomNumber, checkoutDate);
                        verifyReservationCardView.Visibility = ViewStates.Gone;
                        partnerCardView.Visibility = ViewStates.Gone;
                        eCheckInButton.Visibility = ViewStates.Visible;
                        SetMobileClientORPartnerOuterUI(isPartner: false);
                    });

                    await SetECheckInButton();
                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        //Verify that the Fragment is not destroyed after getting the response  
                        if (!this.IsAdded)
                            return;

                        logOutButton.Visibility = ViewStates.Gone;
                        explanatoryTextView.Text = this.Activity.GetString(Resource.String.verify_reservation_explenatorytext);
                        verifyReservationCardView.Visibility = ViewStates.Visible;
                        partnerCardView.Visibility = ViewStates.Gone;
                        eCheckInButton.Visibility = ViewStates.Gone;
                        SetMobileClientORPartnerOuterUI(isPartner: false);
                    });

                    await SetECheckInButton();
                }
            }
        }

        private void SetMobileClientORPartnerOuterUI(bool isPartner)
        {
            if (this.Activity is MainActivity mainActivity)
            {
                mainActivity.SetMobileClientORPartnerUI(isPartner);

                AccountFragment accountFragment = mainActivity.SupportFragmentManager?.FindFragmentByTag(nameof(AccountFragment)) as AccountFragment;

                accountFragment?.SetMobileClientORPartnerUI(isPartner);
            }
        }

        private async Task SetECheckInButton()
        {
            bool isECheckInCompleted = await ServicesProvider.ECheckInService.IsECheckinServiceCompleted();

            if (!isECheckInCompleted)
            {
                await SetEcheckInButtonUI(false);

                isECheckInCompleted = await ServicesProvider.ECheckInService.CheckECheckInSubmition();

                if (isECheckInCompleted)
                    await SetEcheckInButtonUI(true);
            }
            else
            {
                await SetEcheckInButtonUI(true);
            }
        }

        private async Task SetEcheckInButtonUI(bool isECheckInCompleted)
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                if (!this.IsAdded)
                    return;

                if (!isECheckInCompleted)
                {
                    this.eCheckInButton.Text = "E-CHECKIN";
                    this.eCheckInButton.SetBackgroundResource(Resource.Drawable.button_ripple);
                }
                else
                {
                    this.eCheckInButton.Text = "E-CHECKEDIN";
                    this.eCheckInButton.SetBackgroundResource(Resource.Drawable.button_green);
                }
            });
        }

        public void HandlePartnerSubmitResult(bool validPartnerCode, string message)
        {
            this.VerifyResevationClickRegulator.Reset(nameof(VerifyReservationFragment));

            submitProgress.Visibility = ViewStates.Gone;

            if (!string.IsNullOrEmpty(message))
            {
                UIHelper.ShowSnackBar(this.Activity, message, Snackbar.LengthLong, this.verifyReservationScrollView);
            }
            else if (!validPartnerCode)
            {
                UIHelper.ShowSnackBar(this.Activity, "Invalid Partner Code", Snackbar.LengthLong, this.verifyReservationScrollView);
            }
            else
            {
                reservationCodeEditText.Text = string.Empty;
                UIHelper.ShowAlert(this.Activity, this.Activity.GetString(Resource.String.general_thank_you_message));

                //Hide the keyboard!
                (this.Activity as AbstractActivity)?.HideKeyboard();
            }

            InitFlow();
        }

        public override void OnStop()
        {
            DisposeSubscriptions();
            if (submitProgress != null)
                submitProgress.Visibility = ViewStates.Gone;

            base.OnStop();
        }

        public override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private bool IsFormValid()
        {
            return !string.IsNullOrEmpty(reservationCodeEditText.Text);
        }

        private void BindSubscriptions()
        {
            submitButton.Click -= SubmitButton_Click;
            logOutButton.Click -= LogOutButton_Click;
            qrCodeButton.Click -= QrCodeButton_Click;
            servicesMonitorButton.Click -= ServicesButton_Click;
            paymentsMonitorButton.Click -= PaymentsButtonButton_Click;
            eCheckInMonitorButton.Click -= ECheckInMonitorButton_Click;
            eCheckInButton.Click -= ECheckInButton_Click;
            complaintsMonitorButton.Click -= ComplaintsMonitorButton_Click;
            reservationsMonitorButton.Click -= ReservationsMonitorButton_Click;

            submitButton.Click += SubmitButton_Click;
            logOutButton.Click += LogOutButton_Click;
            qrCodeButton.Click += QrCodeButton_Click;
            servicesMonitorButton.Click += ServicesButton_Click;
            paymentsMonitorButton.Click += PaymentsButtonButton_Click;
            eCheckInMonitorButton.Click += ECheckInMonitorButton_Click;
            complaintsMonitorButton.Click += ComplaintsMonitorButton_Click;
            reservationsMonitorButton.Click += ReservationsMonitorButton_Click;

            eCheckInButton.Click += ECheckInButton_Click;
        }

        private void LogOut()
        {
            Task.Run(async () =>
            {
                string logoutReservationCode = await SecureStorage.GetAsync("ReservationCode");
                string logOutServerAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                await ServicesProvider.Account.Logout();
                await ServicesProvider.ECheckInService.ResetECheckIn();

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    if (!this.IsAdded)
                        return;

                    this.LogOutRequestDialog?.Dismiss();
                });

                await SetMobileClientORPartnerUI();

                if (!string.IsNullOrEmpty(logoutReservationCode) && !string.IsNullOrEmpty(logOutServerAPIToken))
                    await DeleteECheckInData(logoutReservationCode, logOutServerAPIToken);
            });
        }

        private async Task DeleteECheckInData(string reservationCode, string serverAPIToken)
        {
            try
            {
                using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
                {
                    httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                    string url = Urls.GetDeleteECheckInData(reservationCode);
                    await httpClient.GetAsync(url);
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void DisposeSubscriptions()
        {
            submitButton.Click -= SubmitButton_Click;
            logOutButton.Click -= LogOutButton_Click;
            qrCodeButton.Click -= QrCodeButton_Click;
            servicesMonitorButton.Click -= ServicesButton_Click;
            paymentsMonitorButton.Click -= PaymentsButtonButton_Click;
            eCheckInMonitorButton.Click -= ECheckInMonitorButton_Click;
            eCheckInButton.Click -= ECheckInButton_Click;
            complaintsMonitorButton.Click -= ComplaintsMonitorButton_Click;
            reservationsMonitorButton.Click -= ReservationsMonitorButton_Click;

            verifyReservationTask?.Cancel(true);
            verifyReservationTask = null;

            verifyPartnerTask?.Cancel(true);
            verifyPartnerTask = null;

            this.LogOutRequestDialog?.Dismiss();
        }

        public void HandleLogOutDialogSelection(CustomAlertDialog.Selection selection)
        {
            if (selection == CustomAlertDialog.Selection.Positive)
                LogOut();
            else
                this.LogOutRequestDialog?.Dismiss();
        }

        private class VerifyReservationTask : AsyncTask
        {
            private WeakReference<VerifyReservationFragment> weakVerifyReservationFragment;
            private Authorization authorizationModel;
            private bool validReservationCodeResult = false;
            private string reservationCode = null;
            private string installationId = null;
            private string message = null;

            public VerifyReservationTask(VerifyReservationFragment verifyReservationActivity, string code, string installid)
            {
                this.weakVerifyReservationFragment = new WeakReference<VerifyReservationFragment>(verifyReservationActivity);
                this.reservationCode = code;
                this.installationId = installid;
            }

            protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
            {
                HotelHttpClient httpClient = null;
                try
                {
                    Func<Task> ValidReservationCode = async () =>
                    {
                        this.weakVerifyReservationFragment.TryGetTarget(out var verifyReservationFragment);
                        if (verifyReservationFragment == null)
                            return;

                        httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                        HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetVerifyReservationUrl(this.reservationCode, this.installationId)); ;
                        string jsonResponse = await resultsResponse.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(jsonResponse))
                        {
                            this.authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Authorization>(jsonResponse);
                            await SecureStorage.SetAsync("ServerAPIToken", this.authorizationModel.ServerAPIToken);
                            await SecureStorage.SetAsync("FirebaseUserEmail", this.authorizationModel.FirebaseUserEmail);
                            await SecureStorage.SetAsync("FirebaseUserPassword", this.authorizationModel.FirebaseUserPassword);
                            await SecureStorage.SetAsync("StripePublicToken", this.authorizationModel.StripePublicToken);
                            await SecureStorage.SetAsync("CheckinDate", this.authorizationModel.CheckinDate);
                            await SecureStorage.SetAsync("CheckoutDate", this.authorizationModel.CheckoutDate);
                            await SecureStorage.SetAsync("ReservationCode", this.reservationCode);
                            await SecureStorage.SetAsync("RoomNumber", this.authorizationModel.RoomNumber);

                            await ServicesProvider.FirebaseClient.Authorize();

                            //Starting the Service
                            ServicesProvider.AndroidServicesClient.StartServices();

                            await SecureStorage.SetAsync("Role", string.Empty);
                            await SecureStorage.SetAsync("isPartner", false.ToString());
                        }
                        else
                        {
                            await SecureStorage.SetAsync("ServerAPIToken", string.Empty);
                            await SecureStorage.SetAsync("FirebaseUserEmail", string.Empty);
                            await SecureStorage.SetAsync("FirebaseUserPassword", string.Empty);
                            await SecureStorage.SetAsync("StripePublicToken", string.Empty);
                            await SecureStorage.SetAsync("CheckinDate", string.Empty);
                            await SecureStorage.SetAsync("CheckoutDate", string.Empty);
                            await SecureStorage.SetAsync("ReservationCode", string.Empty);
                            await SecureStorage.SetAsync("Email", string.Empty);
                            await SecureStorage.SetAsync("RoomNumber", string.Empty);

                            ServicesProvider.FirebaseClient.UnAuthorize();

                            ServicesProvider.AndroidServicesClient.StopServices();
                        }
                    };

                    ValidReservationCode().Wait();
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                    this.authorizationModel = null;
                    this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
                    this.message = verifyReservationFragment?.Activity?.GetString(Resource.String.general_error);
                }
                finally
                {
                    httpClient?.Dispose();
                }

                this.validReservationCodeResult = this.authorizationModel != null;

                return null;
            }
            protected override void OnPostExecute(Java.Lang.Object result)
            {
                this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
                verifyReservationFragment?.HandleVerifyReservationResult(this.validReservationCodeResult, this.message);
            }
        }

        private class VerifyPartnerTask : AsyncTask
        {
            private WeakReference<VerifyReservationFragment> weakVerifyReservationFragment;
            private string partnerCode;
            private Authorization authorizationModel;
            private string installationId;
            private string message = null;
            private bool validPartnerCode;

            public VerifyPartnerTask(VerifyReservationFragment partnersFragment, string code, string installId)
            {
                this.weakVerifyReservationFragment = new WeakReference<VerifyReservationFragment>(partnersFragment);
                this.partnerCode = code;
                this.installationId = installId;
            }

            protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
            {
                HotelHttpClient httpClient = null;
                try
                {
                    Func<Task> verifyPartner = async () =>
                    {
                        this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
                        if (verifyReservationFragment == null)
                            return;

                        httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                        HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetVerifyPartnerUrl(this.partnerCode, this.installationId)); ;

                        string jsonResponse = await resultsResponse.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(jsonResponse))
                        {
                            this.authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Authorization>(jsonResponse);
                        }

                        if (this.authorizationModel == null)
                        {
                            await SecureStorage.SetAsync("isPartner", false.ToString());
                            await SecureStorage.SetAsync("Role", string.Empty);
                            await SecureStorage.SetAsync("PartnerToken", string.Empty);
                        }
                        else
                        {
                            await SecureStorage.SetAsync("isPartner", true.ToString());
                            await SecureStorage.SetAsync("Role", this.authorizationModel.Role);
                            await SecureStorage.SetAsync("ServerAPIToken", this.authorizationModel.ServerAPIToken);
                            await SecureStorage.SetAsync("PartnerToken", this.authorizationModel.PartnerToken);
                            await SecureStorage.SetAsync("FirebaseUserEmail", this.authorizationModel.FirebaseUserEmail);
                            await SecureStorage.SetAsync("FirebaseUserPassword", this.authorizationModel.FirebaseUserPassword);

                            this.validPartnerCode = true;

                            await ServicesProvider.FirebaseClient.Authorize();
                        }
                    };

                    verifyPartner().Wait();
                }
                catch (Exception ex)
                {
                    Dictionary<string, string> messagesDictionary = new Dictionary<string, string>
                    {
                       {"message", "Unable to verify partner:" + this.partnerCode}
                    };
                    Crashes.TrackError(ex, messagesDictionary);
                    this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
                    this.message = verifyReservationFragment?.Activity?.GetString(Resource.String.general_error);
                }
                finally
                {
                    httpClient?.Dispose();
                }

                return null;
            }

            protected override void OnPostExecute(Java.Lang.Object result)
            {
                this.weakVerifyReservationFragment.TryGetTarget(out VerifyReservationFragment verifyReservationFragment);
                verifyReservationFragment?.HandlePartnerSubmitResult(this.validPartnerCode, this.message);
            }
        }

        private class LogOutRequestAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
        {
            private WeakReference<VerifyReservationFragment> weakFragment;
            private CustomAlertDialog.Selection selection;

            public LogOutRequestAlertDialogListener(VerifyReservationFragment fragment, CustomAlertDialog.Selection selection)
            {
                this.weakFragment = new WeakReference<VerifyReservationFragment>(fragment);
                this.selection = selection;
            }

            public void OnClick(IDialogInterface dialog, int which)
            {
                this.weakFragment.TryGetTarget(out VerifyReservationFragment fragment);
                fragment?.HandleLogOutDialogSelection(this.selection);
            }
        }
    }
}