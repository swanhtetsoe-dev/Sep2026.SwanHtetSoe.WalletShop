namespace Sep2026.WalletShop.Domain.Consts
{
    public static class SaleQueries
    {
        public const string Insert = @"
            INSERT INTO [dbo].[Sales]
                ([WalletId],[ProductCode],[WalletName],[SoldQty],[TotalAmount],[SaleDate],[UserId])
            VALUES
                (@WalletId,@ProductCode,@WalletName,@SoldQty,@TotalAmount,@SaleDate,@UserId)";

        public const string SelectAll = @"
            SELECT [SaleId],[WalletId],[ProductCode],[WalletName],
                   [SoldQty],[TotalAmount],[SaleDate],[UserId]
            FROM   [dbo].[Sales]
            ORDER  BY [SaleId]";

        public const string SelectByUser = @"
            SELECT [SaleId],[WalletId],[ProductCode],[WalletName],
                   [SoldQty],[TotalAmount],[SaleDate],[UserId]
            FROM   [dbo].[Sales]
            WHERE  [UserId] = @UserId
            ORDER  BY [SaleId]";
    }
}
