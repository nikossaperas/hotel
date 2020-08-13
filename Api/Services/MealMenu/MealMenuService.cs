using Api.Interfaces;
using System;
using Api.Services.InMemoryCache;
using Microsoft.Extensions.Logging;

namespace Api.Services.MealMenu
{
	public class MealMenuService : IMealMenuService
	{
		MealMenuCache MealMenuCache;
		private ILogger<MealMenuService> Logger { get; set; }

		public MealMenuService(IInMemoryCache<Framework.Models.MealMenu> mealMenuCache,ILogger<MealMenuService> logger)
		{
			this.MealMenuCache = (MealMenuCache)mealMenuCache;
			this.Logger = logger;
		}

		public void Update(Framework.Models.MealMenu model)
		{
			try
			{
				//TODO: Update in database

				//then update in cache
				this.MealMenuCache.Set(model);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public Framework.Models.MealMenu GetMealMenu()
		{
			try
			{
				return this.MealMenuCache.Get();
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}		
		}

		public void Start()
		{
			//TODO:Load meal menu from database and add in cache!			
		}
	}
}
