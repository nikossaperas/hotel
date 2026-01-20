using Android.Content;
using Android.OS;
using Android.Views;
using AndroidX.AppCompat.Widget;
using AndroidX.CardView.Widget;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Framework.Helpers;
using Hotel.Droid.Activities;
using Hotel.Droid.Services;
using Hotel.Droid.CustomViews;
using Framework.Common;
using Android.Text;
using Android.Gms.Tasks;
using Xamarin.Google.MLKit.Vision.Barcode.Common;
using Xamarin.Google.MLKit.Vision.CodeScanner;
using Fragment = AndroidX.Fragment.App.Fragment;
using Task = System.Threading.Tasks.Task;

namespace Hotel.Droid.Fragments
{
    public class VerifyReservationFragment : Fragment
    {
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

        private ITextWatcher ReservationCodeEditTextWatcher;

        private CustomAlertDialog LogOutRequestDialog { get; set; }

        private string PartnerEmail { get; set; }
        private string PartnerPassword { get; set; }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_verify_reservation, container, false);
        }

        public void Init()
        {
            this.reservationCodeEditText = this.View.FindViewById<AppCompatEditText>(Resource.Id.edit_reservation_code);
            this.submitProgress = this.View.FindViewById<ProgressBar>(Resource.Id.verify_reservation_btn_submit_progress);
            this.submitButton = this.View.FindViewById<Button>(Resource.Id.verify_reservation_btn_submit);
            this.qrCodeButton = this.View.FindViewById<ImageButton>(Resource.Id.verify_reservation_btn_qr_code);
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

            var options = new GmsBarcodeScannerOptions.Builder()
                .SetBarcodeFormats(Barcode.FormatQrCode)
                .EnableAutoZoom()
                .Build();

            // Get scanner client
            var scanner = GmsBarcodeScanning.GetClient(this.Activity, options);

            // Start scan and await result
            var barcode = await ScanAsync(scanner);
            
            if (barcode != null)
            {
                string reservationCode = null;
                DroidUtils.GetQueryStringDictionaryFromURL(barcode.RawValue)?.TryGetValue("uniqueId", out reservationCode);
                if (!string.IsNullOrEmpty(reservationCode?.Trim()))
                {
                    this.submitProgress.Visibility = ViewStates.Visible;
                    //Verify the Reservation
                    await Task.Run(action: async () =>
                    {
                        Tuple<bool, string> verifyReservartionResult = await VerifyReservation(reservationCode.Trim(), HotelApplication.Instance.InstallationId);
                        await MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            HandleVerifyReservationResult(verifyReservartionResult.Item1, verifyReservartionResult.Item2);
                        });
                    });
                }
                else
                {
                    UIHelper.ShowSnackBar(this.Activity, "Please try again", Snackbar.LengthShort);
                }
            }
        }

        private Task<Barcode?> ScanAsync(IGmsBarcodeScanner scanner)
        {
            var tcs = new TaskCompletionSource<Barcode?>();

            scanner.StartScan()
                .AddOnSuccessListener(new OnBarCodeSuccessListener(barcode => 
                {
                    tcs.TrySetResult(barcode);
                }))
                .AddOnFailureListener(new OnBarCodeFailureListener(ex => 
                {
                    tcs.TrySetException(new Exception(ex.Message));
                }))
                .AddOnCanceledListener(new OnBarCodeCanceledListener(() => 
                {
                    tcs.TrySetCanceled();
                }));

            return tcs.Task;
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

        private async void SubmitButton_Click(object sender, EventArgs e)
        {
            if (this.VerifyResevationClickRegulator.GetAndSet(nameof(VerifyReservationFragment)))
                return;

            if (IsFormValid())
            {
                //Verify the Reservation
                this.submitProgress.Visibility = ViewStates.Visible;

                bool checkForPartner = false;

                if (!string.IsNullOrEmpty(this.PartnerEmail))
                {
                    checkForPartner = true;
                    this.PartnerPassword = this.reservationCodeEditText.Text;
                }
                else
                {
                    bool isValidEmail = Utils.IsValidEmail(this.reservationCodeEditText.Text.Trim());
                    //TODO:Add the check that the email domain is from the current hotel!
                    if (isValidEmail)
                    {
                        this.PartnerEmail = this.reservationCodeEditText.Text.Trim();
                        checkForPartner = true;
                    }
                }

                if (checkForPartner)
                {
                    if (string.IsNullOrEmpty(this.PartnerPassword))
                    {
                        this.submitProgress.Visibility = ViewStates.Gone;
                        this.reservationCodeEditText.Text = string.Empty;
                        this.VerifyResevationClickRegulator.Reset(nameof(VerifyReservationFragment));
                        UIHelper.ShowSnackBar(this.Activity, "Type Password", Snackbar.LengthShort);
                        return;
                    }
                    else
                    {
                        await Task.Run(async () =>
                        {
                            Tuple<bool, string> verifyPartnerResult = await VerifyPartner(this.PartnerEmail, this.PartnerPassword, HotelApplication.Instance.InstallationId);
                            await MainThread.InvokeOnMainThreadAsync(() =>
                            {
                                HandlePartnerSubmitResult(verifyPartnerResult.Item1, verifyPartnerResult.Item2);
                            });
                        });

                        this.PartnerEmail = string.Empty;
                        this.PartnerPassword = string.Empty;
                    }
                }
                else
                {
                    await Task.Run(async () =>
                    {
                        Tuple<bool, string> verifyReservartionResult = await VerifyReservation(this.reservationCodeEditText.Text.Trim(), HotelApplication.Instance.InstallationId);
                        await MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            HandleVerifyReservationResult(verifyReservartionResult.Item1, verifyReservartionResult.Item2);
                        });
                    });
                }
            }
            else
            {
                this.PartnerEmail = null;
                this.PartnerPassword = null;
                this.VerifyResevationClickRegulator.Reset(nameof(VerifyReservationFragment));
            }
        }

        public void HandleVerifyReservationResult(bool validReservationCode, string message)
        {
            if (!this.IsAdded)
                return;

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
                    (this.Activity as AbstractActivity)?.HideKeyboard();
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
                await MainThread.InvokeOnMainThreadAsync(() =>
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

                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        //Verify that the Fragment is not destroyed after getting the response
                        if (!this.IsAdded)
                            return;

                        logOutButton.Visibility = ViewStates.Visible;

                        if (roomNumber.Equals(Constants.NonCheckedInRoomNumber, StringComparison.InvariantCultureIgnoreCase))
                            explanatoryTextView.Text = String.Format(this.Activity.GetString(Resource.String.verify_reservation_already_verified), checkoutDate);
                        else
                            explanatoryTextView.Text = String.Format(this.Activity.GetString(Resource.String.verify_reservation_already_verified_with_room_number), roomNumber, checkoutDate);

                        verifyReservationCardView.Visibility = ViewStates.Gone;
                        partnerCardView.Visibility = ViewStates.Gone;
                        eCheckInButton.Visibility = ViewStates.Visible;
                        SetMobileClientORPartnerOuterUI(isPartner: false);
                    });

                    await SetECheckInButton();
                }
                else
                {
                    await MainThread.InvokeOnMainThreadAsync(() =>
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

                    await ShowQRCodeHelpSnackbar();
                    await SetECheckInButton();
                }
            }
        }

        private async Task ShowQRCodeHelpSnackbar()
        {
            string qrCodeHelpTextShown = await SecureStorage.GetAsync("QRCodeHelpTextShown");
            if (string.IsNullOrEmpty(qrCodeHelpTextShown))
            {
                await SecureStorage.SetAsync("QRCodeHelpTextShown", Boolean.TrueString);
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    UIHelper.ShowSnackBar(this.Activity, "Tap the QR code icon to scan!", Snackbar.LengthShort, null, true);
                });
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
            this.VerifyResevationClickRegulator = new ClickRegulator();

            submitButton.Click -= SubmitButton_Click;
            logOutButton.Click -= LogOutButton_Click;
            qrCodeButton.Click -= QrCodeButton_Click;
            servicesMonitorButton.Click -= ServicesButton_Click;
            paymentsMonitorButton.Click -= PaymentsButtonButton_Click;
            eCheckInMonitorButton.Click -= ECheckInMonitorButton_Click;
            eCheckInButton.Click -= ECheckInButton_Click;
            complaintsMonitorButton.Click -= ComplaintsMonitorButton_Click;
            reservationsMonitorButton.Click -= ReservationsMonitorButton_Click;

            if (this.ReservationCodeEditTextWatcher != null)
                reservationCodeEditText.RemoveTextChangedListener(this.ReservationCodeEditTextWatcher);

            submitButton.Click += SubmitButton_Click;
            logOutButton.Click += LogOutButton_Click;
            qrCodeButton.Click += QrCodeButton_Click;
            servicesMonitorButton.Click += ServicesButton_Click;
            paymentsMonitorButton.Click += PaymentsButtonButton_Click;
            eCheckInMonitorButton.Click += ECheckInMonitorButton_Click;
            complaintsMonitorButton.Click += ComplaintsMonitorButton_Click;
            reservationsMonitorButton.Click += ReservationsMonitorButton_Click;

            this.ReservationCodeEditTextWatcher = new ReservationCodeTextWatcher(this.reservationCodeEditText);
            this.reservationCodeEditText.AddTextChangedListener(this.ReservationCodeEditTextWatcher);

            eCheckInButton.Click += ECheckInButton_Click;

            this.PartnerEmail = null;
            this.PartnerPassword = null;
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
            this.VerifyResevationClickRegulator?.Dispose();
            this.VerifyResevationClickRegulator = null;

            submitButton.Click -= SubmitButton_Click;
            logOutButton.Click -= LogOutButton_Click;
            qrCodeButton.Click -= QrCodeButton_Click;
            servicesMonitorButton.Click -= ServicesButton_Click;
            paymentsMonitorButton.Click -= PaymentsButtonButton_Click;
            eCheckInMonitorButton.Click -= ECheckInMonitorButton_Click;
            eCheckInButton.Click -= ECheckInButton_Click;
            complaintsMonitorButton.Click -= ComplaintsMonitorButton_Click;
            reservationsMonitorButton.Click -= ReservationsMonitorButton_Click;
            if (this.ReservationCodeEditTextWatcher != null)
                reservationCodeEditText.RemoveTextChangedListener(this.ReservationCodeEditTextWatcher);

            this.LogOutRequestDialog?.Dismiss();

            this.PartnerEmail = string.Empty;
            this.PartnerPassword = string.Empty;
        }

        public void HandleLogOutDialogSelection(CustomAlertDialog.Selection selection)
        {
            if (selection == CustomAlertDialog.Selection.Positive)
                LogOut();
            else
                this.LogOutRequestDialog?.Dismiss();
        }

        private async Task<Tuple<bool, string>> VerifyReservation(string reservationCode, string installationId)
        {
            Authorization authorizationModel = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetVerifyReservationUrl(reservationCode, installationId)); ;
                string jsonResponse = await resultsResponse.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(jsonResponse))
                {
                    authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Authorization>(jsonResponse);
                    await SecureStorage.SetAsync("ServerAPIToken", authorizationModel.ServerAPIToken);
                    await SecureStorage.SetAsync("FirebaseUserEmail", authorizationModel.FirebaseUserEmail);
                    await SecureStorage.SetAsync("FirebaseUserPassword", authorizationModel.FirebaseUserPassword);
                    await SecureStorage.SetAsync("StripePublicToken", authorizationModel.StripePublicToken);
                    await SecureStorage.SetAsync("CheckinDate", authorizationModel.CheckinDate);
                    await SecureStorage.SetAsync("CheckoutDate", authorizationModel.CheckoutDate);
                    await SecureStorage.SetAsync("ReservationCode", reservationCode);
                    await SecureStorage.SetAsync("RoomNumber", authorizationModel.RoomNumber);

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
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                message = this.GetString(Resource.String.general_error);
            }
            finally
            {
                httpClient?.Dispose();
            }

            bool validReservationCodeResult = authorizationModel != null;

            return new Tuple<bool, string>(validReservationCodeResult, message);
        }

        private async Task<Tuple<bool, string>> VerifyPartner(string partnerCode, string partnerPassword, string installationId)
        {
            bool validPartnerCode = default;
            string message = null;
            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetVerifyPartnerUrl(partnerCode, partnerPassword, installationId)); ;

                string jsonResponse = await resultsResponse.Content.ReadAsStringAsync();
                Authorization authorizationModel = null;
                if (!string.IsNullOrEmpty(jsonResponse))
                {
                    authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Authorization>(jsonResponse);
                }

                if (authorizationModel == null)
                {
                    await SecureStorage.SetAsync("isPartner", false.ToString());
                    await SecureStorage.SetAsync("Role", string.Empty);
                    await SecureStorage.SetAsync("PartnerToken", string.Empty);
                }
                else
                {
                    await SecureStorage.SetAsync("isPartner", true.ToString());
                    await SecureStorage.SetAsync("Role", authorizationModel.Role);
                    await SecureStorage.SetAsync("ServerAPIToken", authorizationModel.ServerAPIToken);
                    await SecureStorage.SetAsync("PartnerToken", authorizationModel.PartnerToken);
                    await SecureStorage.SetAsync("FirebaseUserEmail", authorizationModel.FirebaseUserEmail);
                    await SecureStorage.SetAsync("FirebaseUserPassword", authorizationModel.FirebaseUserPassword);

                    validPartnerCode = true;

                    await ServicesProvider.FirebaseClient.Authorize();
                }
            }
            catch (Exception ex)
            {
                Dictionary<string, string> messagesDictionary = new Dictionary<string, string>
                    {
                       {"message", "Unable to verify partner:" + partnerCode}
                    };
                Crashes.TrackError(ex, messagesDictionary);

                message = this.Activity.GetString(Resource.String.general_error);
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<bool, string>(validPartnerCode, message);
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

        private class ReservationCodeTextWatcher : Java.Lang.Object, ITextWatcher
        {
            private WeakReference<AppCompatEditText> WeakEditText;
            private int first = 0;
            private int second;
            int maxInputLength = 20;

            public ReservationCodeTextWatcher(AppCompatEditText editText)
            {
                this.WeakEditText = new WeakReference<AppCompatEditText>(editText);
            }

            //https://stackoverflow.com/questions/24956077/add-character-automatically-in-edittext-after-6-letters
            public void AfterTextChanged(IEditable s)
            {
                AppCompatEditText _editText;
                if (this.WeakEditText.TryGetTarget(out _editText))
                {
                    if (!IsReservationCodeEntry(_editText.Text))
                    {
                        RemoveMaxLenghtFilter(_editText);
                        return;
                    }
                    else
                        AddMaxLengthFilter(_editText);

                    second = first;
                    first = s.Length();

                    if ((_editText.Text.Length == 6 || _editText.Text.Length == 13) && first > second)
                    {
                        _editText.Text = _editText.Text + "-";
                        _editText.SetSelection(_editText.Text.Length);
                    }
                }
            }

            public void BeforeTextChanged(Java.Lang.ICharSequence s, int start, int count, int after)
            {

            }

            public void OnTextChanged(Java.Lang.ICharSequence s, int start, int before, int count)
            {

            }

            private bool IsReservationCodeEntry(string text)
            {
                foreach (char character in text)
                {
                    if (char.IsDigit(character) || character == '-')
                        continue;
                    else
                        return false;
                }
                return true;
            }

            private void AddMaxLengthFilter(AppCompatEditText _editText)
            {
                IInputFilter existringMaxLengthFilter = _editText.GetFilters().ToList().FirstOrDefault(filter => filter is InputFilterLengthFilter && ((InputFilterLengthFilter)filter).Max == maxInputLength);
                if (existringMaxLengthFilter == null)
                {
                    List<IInputFilter> filters = _editText.GetFilters().ToList();
                    filters.Add(new InputFilterLengthFilter(maxInputLength));
                    _editText.SetFilters(filters.ToArray());
                }
            }

            private void RemoveMaxLenghtFilter(AppCompatEditText _editText)
            {
                IInputFilter existingMaxLengthFilter = _editText.GetFilters().FirstOrDefault(filter => filter is InputFilterLengthFilter && ((InputFilterLengthFilter)filter).Max == maxInputLength);
                if (existingMaxLengthFilter != null)
                {
                    List<IInputFilter> filters = _editText.GetFilters().ToList();
                    filters.Remove(existingMaxLengthFilter);
                    _editText.SetFilters(filters.ToArray());
                }
            }
        }
        
        // Helper classes for Google Task callbacks
        public class OnBarCodeSuccessListener : Java.Lang.Object, IOnSuccessListener
        {
            private readonly Action<Barcode> _onSuccess;

            public OnBarCodeSuccessListener(Action<Barcode> onSuccess)
            {
                _onSuccess = onSuccess;
            }

            public void OnSuccess(Java.Lang.Object result)
            {
                _onSuccess?.Invoke((Barcode)result);
            }
        }

        public class OnBarCodeFailureListener : Java.Lang.Object, IOnFailureListener
        {
            private readonly Action<Java.Lang.Exception> _onFailure;

            public OnBarCodeFailureListener(Action<Java.Lang.Exception> onFailure)
            {
                _onFailure = onFailure;
            }

            public void OnFailure(Java.Lang.Exception e)
            {
                //_onFailure?.Invoke(e);
            }
        }

        public class OnBarCodeCanceledListener : Java.Lang.Object, IOnCanceledListener
        {
            private readonly Action _onCanceled;

            public OnBarCodeCanceledListener(Action onCanceled)
            {
                _onCanceled = onCanceled;
            }

            public void OnCanceled()
            {
                //_onCanceled?.Invoke();
            }
        }
    }
}