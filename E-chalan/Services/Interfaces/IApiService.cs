namespace E_chalan.Services.Interfaces
{
    public interface IApiService
    {
        Task<List<T>> GetAllAsync<T>(string endpoint);
        Task<T> GetByIdAsync<T>(string endpoint, int id);
        Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data);
        Task<T> PutAsync<T>(string endpoint, int id, T data);
        Task<bool> DeleteAsync(string endpoint, int id);
        Task<bool> UpdateAsync<T>(string endpoint, int id, T data);
        Task<bool> LogoutAsync(string endpoint);
        Task<ReturnData<T>> GetReturnDataAsync<T>(string endpoint);
    }
}
