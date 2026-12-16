namespace Sep2026.WalletShop.Domain.Consts
{
    public static class UserQueries
    {
        public const string GetMaxId = "SELECT ISNULL(MAX([UserId]), 0) FROM [dbo].[Users]";

        public const string Insert = @"
            INSERT INTO [dbo].[Users]
                ([UserCode],[FullName],[Mobile],[Email],[PasswordHash],[IsAdmin])
            VALUES
                (@UserCode,@FullName,@Mobile,@Email,@PasswordHash,0)";

        public const string FindByEmail = @"
            SELECT [UserId],[UserCode],[FullName],[Mobile],[Email],[PasswordHash],[IsAdmin]
            FROM   [dbo].[Users]
            WHERE  [Email] = @Email";

        public const string EmailExists = @"
            SELECT COUNT(1) FROM [dbo].[Users] WHERE [Email] = @Email";
    }
}
