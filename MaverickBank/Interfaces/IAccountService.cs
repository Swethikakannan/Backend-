using MaverickBank.Model.DTOs;

namespace MaverickBank.Interfaces
{
    public interface IAccountService
    {
        AccountResponseDto CreateAccount(AccountCreateDto dto);
        AccountResponseDto GetAccountById(int id);
        IEnumerable<AccountResponseDto> GetAccountsByCustomerId(int customerId);
        bool CloseAccount(int id);
    }
}
