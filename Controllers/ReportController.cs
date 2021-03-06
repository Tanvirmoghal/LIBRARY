using AspNetCore.Reporting;
using LIBRARY.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace LIBRARY.Controllers
{
    public class ReportController : Controller
    {
        private readonly LIBRARYDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public DataService dataService = new DataService();

        public ReportController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }
        public IActionResult Index()
        {

            return View();
        }


        public IActionResult PrintBookList()
        {
            var dt = new DataTable();
            string mintype = "";
            int extention = 1;

            dt = dataService.GetBookInfo();
            var path = $"{_webHostEnvironment.WebRootPath}\\reports\\Booklist.rdlc";
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            // parameters.Add("parm1", "RDLC Report");
            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("GetBookList", dt);

            var res = localReport.Execute(RenderType.Pdf, extention, parameters, mintype);
            return File(res.MainStream, "application/pdf");
        }
        public IActionResult OfficerList()
        {
            var dt = new DataTable();
            string mintype = "";
            int extention = 1;

            dt = dataService.GetOfficerList();
            var path = $"{_webHostEnvironment.WebRootPath}\\reports\\OfficerList.rdlc";
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            // parameters.Add("parm1", "RDLC Report");
            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("GetOfficerList", dt);

            var res = localReport.Execute(RenderType.Pdf, extention, parameters, mintype);
            return File(res.MainStream, "application/pdf");
        }
        public IActionResult DamageList()
        {
            var dt = new DataTable();
            string mintype = "";
            int extention = 1;

            dt = dataService.DamageList();
            var path = $"{_webHostEnvironment.WebRootPath}\\reports\\DamageList.rdlc";
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            // parameters.Add("parm1", "RDLC Report");
            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("GetDamageList", dt);

            var res = localReport.Execute(RenderType.Pdf, extention, parameters, mintype);
            return File(res.MainStream, "application/pdf");
        }
        public IActionResult BookIssueList()
        {
            var dt = new DataTable();
            string mintype = "";
            int extention = 1;

            dt = dataService.BookIssueList();
            var path = $"{_webHostEnvironment.WebRootPath}\\reports\\BookIssueList.rdlc";
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            // parameters.Add("parm1", "RDLC Report");
            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("GetIssueList", dt);

            var res = localReport.Execute(RenderType.Pdf, extention, parameters, mintype);
            return File(res.MainStream, "application/pdf");
        }
        public IActionResult BookReceiveList()
        {
            var dt = new DataTable();
            string mintype = "";
            int extention = 1;

            dt = dataService.BookReceiveList();
            var path = $"{_webHostEnvironment.WebRootPath}\\reports\\BookReceiveList.rdlc";
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            // parameters.Add("parm1", "RDLC Report");
            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("GetReceiveList", dt);

            var res = localReport.Execute(RenderType.Pdf, extention, parameters, mintype);
            return File(res.MainStream, "application/pdf");
        }
        public IActionResult BookPurchaseList()
        {
            var dt = new DataTable();
            string mintype = "";
            int extention = 1;

            dt = dataService.BookPurchaseList();
            var path = $"{_webHostEnvironment.WebRootPath}\\reports\\PurchaseList.rdlc";
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            // parameters.Add("parm1", "RDLC Report");
            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("GetBookPurchaseList", dt);

            var res = localReport.Execute(RenderType.Pdf, extention, parameters, mintype);
            return File(res.MainStream, "application/pdf");
        }
    }
}
