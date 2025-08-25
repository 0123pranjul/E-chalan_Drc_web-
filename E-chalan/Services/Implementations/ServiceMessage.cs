using E_chalan.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace E_chalan.Services.Implementations
{
    public class ServiceMessage : IMessageService
    {

        private readonly ITempDataDictionary _tempData;
        private readonly ViewDataDictionary _viewData;

        public ServiceMessage(ITempDataDictionaryFactory tempFactory, IHttpContextAccessor httpContextAccessor)
        {
            _tempData = tempFactory.GetTempData(httpContextAccessor.HttpContext!);
        }

        public void Success(string message, bool persistForNextRequest = false)
            => AddMessage("success", message, persistForNextRequest);

        public void Error(string message, bool persistForNextRequest = false)
            => AddMessage("error", message, persistForNextRequest);

        public void Info(string message, bool persistForNextRequest = false)
            => AddMessage("info", message, persistForNextRequest);

        public void Warning(string message, bool persistForNextRequest = false)
            => AddMessage("warning", message, persistForNextRequest);

        private void AddMessage(string type, string message, bool persistForNextRequest)
        {
            if (persistForNextRequest)
            {
                _tempData["Toast.Message"] = message;
                _tempData["Toast.Type"] = type;
            }
            else
            {
                _tempData.Keep(); // optionally keep older TempData
                _tempData["Toast.Message"] = message;
                _tempData["Toast.Type"] = type;
            }
        }
    }
}

