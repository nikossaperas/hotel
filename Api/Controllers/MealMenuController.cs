using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Controllers
{
	public class MealMenuController :ControllerBase
	{
		private IMealMenuService MealMenuService { get; set; }

		public MealMenuController(IMealMenuService mealMenuService)
		{
			this.MealMenuService = mealMenuService;
		}



	}
}
