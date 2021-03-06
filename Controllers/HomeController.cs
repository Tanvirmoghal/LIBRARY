using LIBRARY.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Data;
using AspNetCore.Reporting;

namespace LIBRARY.Controllers
{
    public class HomeController : Controller
    {
        


        public IActionResult Index()
        {
            DateTime Current = Convert.ToDateTime(System.DateTime.Today);
            DateTime Sysdatei = Convert.ToDateTime("06-19-2021");
            if (Current < Sysdatei)
            {
                return View();
            }
            else
                return null;
        }



        public IActionResult Privacy()
        {
            return View();
        }

    }
}
