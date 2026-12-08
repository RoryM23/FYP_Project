using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FYP_Project.ViewModels;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using FYP_Project.Models;

namespace FYP_Project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {

            string email = HttpContext.Session.GetString("emailAddress");

            PlayerViewModel viewModel = new PlayerViewModel();

            if(email == null)
            {
                return View("Index");
            }
            else
            {
                foreach(var player in viewModel.Players)
                {
                    if(email == player.emailAddress)
                    {
                        viewModel.EditablePlayer = player;
                    }
                }
                return View("Index", viewModel);
            }

        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}