try 
{
	// Your web app's Firebase configuration
	var firebaseConfig = {
		apiKey: "AIzaSyD5Ge-d7vI3VgHrkuohw6HiwfrFe-Fsp_k",
		authDomain: "anatolia-hotel-354712.firebaseapp.com",
		databaseURL: "https://anatolia-hotel-354712-default-rtdb.firebaseio.com",
		projectId: "anatolia-hotel-354712",
		storageBucket: "anatolia-hotel-354712.appspot.com",
		messagingSenderId: "1078190878833",
		appId: "1:1078190878833:web:83b0f081ace5c9c9d32bd0",
		measurementId: "G-Z47E5B7E45"
	};
	// Initialize Firebase
	firebase.initializeApp(firebaseConfig);

	firebase.auth.Auth.Persistence.LOCAL;
}
catch (exception)
{
	conosole.error(exception);
}