using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using Bigbot.Infrastructure.Constants;
using Bigbot.Infrastructure.CustomModals;

namespace Bigbot.Infrastructure.CustomModal
{
    public class ResponseModel<T>
    {
        public ResponseModel(int statusCode, string message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetDefaultMessageForStatusCode(statusCode);
        }
        public ResponseModel(string message)
        {
            StatusCode = 400;
            Message = message ?? GetDefaultMessageForStatusCode(StatusCode);
        }
        public ResponseModel(T data)
        {
            StatusCode = 200;
            Data = data;
            Message = StatusMessageConst.SUCCESSFUL;
        }
        public ResponseModel(Core.DBModels.User user)
        {
            StatusCode = 200;
            Message = StatusMessageConst.SUCCESSFUL;
        }

        public T Data { get; set; } = default!;

        public int StatusCode { get; set; }

        public string Message { get; set; } = default!;

        public bool IsSuccess() => StatusCode == 200;

        private string GetDefaultMessageForStatusCode(int statusCode)
        {
            switch (statusCode)
            {
                case 404:
                    return StatusMessageConst.ERR0R_404;
                case 400:
                    return Message;
                case 500:
                    return StatusMessageConst.ERR0R_500;
                case 200:
                    return StatusMessageConst.SUCCESSFUL;
                default:
                    return StatusMessageConst.REQUEST_FAILED;
            }
        }

        //public object Select(Func<object, GetLocationDetailsDTO> value)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
