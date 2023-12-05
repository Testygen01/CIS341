namespace CIS341_Lab6.ViewModels
{
    public class AccountDTO
    {
        //PK
        public int AccountId { get; set; }

        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
