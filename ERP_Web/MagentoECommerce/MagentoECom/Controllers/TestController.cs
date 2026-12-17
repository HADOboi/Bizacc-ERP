using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace MagentoECom.Controllers
{
    public class TestController : ApiController
    {
        // GET: Test
        public StockRequest Get()
        {
            StockRequest stockRequest = new StockRequest();
            stockRequest.Store = "ABC";
            return stockRequest;
        }
    }
}