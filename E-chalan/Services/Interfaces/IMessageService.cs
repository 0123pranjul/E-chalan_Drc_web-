namespace E_chalan.Services.Interfaces
{
    public interface IMessageService
    {
        void Success(string message, bool persistForNextRequest = true);
        void Error(string message, bool persistForNextRequest = true);
        void Info(string message, bool persistForNextRequest = true);
        void Warning(string message, bool persistForNextRequest = true);
    }

}
