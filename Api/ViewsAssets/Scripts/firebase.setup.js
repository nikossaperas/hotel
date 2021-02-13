try 
{
	// Your web app's Firebase configuration
	var firebaseConfig = {
		apiKey: "AIzaSyBiyqvXOoydnTtIb_HZ5F6eGTNNN99lDr0",
		authDomain: "real-time-hotel.firebaseapp.com",
		databaseURL: "https://real-time-hotel.firebaseio.com",
		projectId: "real-time-hotel",
		storageBucket: "real-time-hotel.appspot.com",
		messagingSenderId: "879956704031",
		appId: "1:879956704031:web:4cd37fba78b3b2cb074e2a"
	};
	// Initialize Firebase
	firebase.initializeApp(firebaseConfig);

	firebase.auth.Auth.Persistence.LOCAL;
}
catch (exception)
{
	conosole.error(exception);
}