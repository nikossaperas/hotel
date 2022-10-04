using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Android.Runtime; 
using Firebase.Database;
using Java.Util;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Framework.Interfaces;
using Object = Java.Lang.Object;
using Hotel.Integrated.Droid.Interfaces;

namespace Hotel.Integrated.Droid.Listeners
{
	public class FirebaseRequestEventListener : Java.Lang.Object, IValueEventListener
	{
		private WeakReference<IFirebaseRequestEventListener> weakRequestedServicesFragment;
		private Type type;

		public FirebaseRequestEventListener(Type type, IFirebaseRequestEventListener requestedServicesFragment)
		{
			this.weakRequestedServicesFragment = new WeakReference<IFirebaseRequestEventListener>(requestedServicesFragment);
			this.type = type;
		}

		public void OnCancelled(DatabaseError error)
		{

		}

		public void OnDataChange(DataSnapshot snapshot)
		{
			this.weakRequestedServicesFragment.TryGetTarget(out IFirebaseRequestEventListener requestedServicesFragment);
			if (requestedServicesFragment != null)
			{
				Task.Run(() =>
				{
					List<IRequestModel> serviceRequestModels = new List<IRequestModel>();
					if (snapshot?.Value != null)
					{
						try
						{
							PropertyInfo[] objectProperties = type.GetProperties();

							foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
							{
								IRequestModel newModel = Activator.CreateInstance(type) as IRequestModel;

								if (newModel == null)
									throw new InvalidOperationException("Invalid model");

								foreach (PropertyInfo property in objectProperties)
								{
									Object propertyValue = childSnapshot.Child(property.Name)?.Value;

									object propertyValueTyped = null;
									if (propertyValue != null)
									{
										if (property.PropertyType.IsEnum)
										{
											propertyValueTyped = Enum.ToObject(property.PropertyType, int.Parse(propertyValue.ToString()));
										}
										else if (property.PropertyType.GetInterfaces().Where(i => i.IsGenericType)
											.Select(iType => iType.GetGenericTypeDefinition()).Contains(typeof(IDictionary<,>)))
										{

											Type dictionaryValueType = (property.PropertyType.GetGenericArguments())[1];

											IDictionary dictionary = (IDictionary)Activator.CreateInstance(property.PropertyType);

											HashMap hashMap = propertyValue.JavaCast<HashMap>();

											foreach (object hashMapKey in hashMap.KeySet())
											{
												object dicValueModel = null;
												if (hashMapKey != null)
												{
													Object basketItemObject = hashMap.Get(hashMapKey.ToString());
													HashMap basketItemHashMap = basketItemObject.JavaCast<HashMap>();

													dicValueModel = Activator.CreateInstance(dictionaryValueType);

													foreach (PropertyInfo dicValueModelProperty in dictionaryValueType.GetProperties())
													{
														string hashMapValueType = basketItemHashMap?.Get(dicValueModelProperty.Name)?.ToString();
														if (hashMapValueType != null)
														{
															object dicPropertyValueTyped = Convert.ChangeType(basketItemHashMap.Get(dicValueModelProperty.Name)?.ToString(), dicValueModelProperty.PropertyType);

															dicValueModelProperty.SetValue(dicValueModel, dicPropertyValueTyped, null);
														}
													}
												}

												if (dicValueModel != null)
												{
													dictionary.Add(hashMapKey.ToString(), dicValueModel);
												}
											}

											propertyValueTyped = dictionary;
										}
										else
										{
											propertyValueTyped = Convert.ChangeType(propertyValue.ToString(), property.PropertyType);
										}
									}

									MethodInfo setMethod = property.GetSetMethod();
									if (setMethod != null)
										property.SetValue(newModel, propertyValueTyped, null);

								}

								newModel.Key = childSnapshot.Key;

								serviceRequestModels.Add(newModel);
							}
						}
						catch (Exception ex)
						{
							Crashes.TrackError(ex);
						}
					}

					MainThread.BeginInvokeOnMainThread(() =>
					{
						requestedServicesFragment.HandleRequestedServices(type, serviceRequestModels);
					});

				});
			}
		}
	}
}