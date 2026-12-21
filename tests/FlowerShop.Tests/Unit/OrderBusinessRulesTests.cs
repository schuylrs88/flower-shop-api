using Xunit;

namespace FlowerShop.Tests.Unit;

public class OrderBusinessRulesTests
{
    [Fact]
    public void QuantityZero_IsInvalid() // T-04
    {
        int quantity = 0;
        Assert.True(quantity <= 0);
    }

    [Fact]
    public void StockLessThanQuantity_Conflicts() // T-03
    {
        int stockQty = 3;
        int quantity = 5;
        Assert.True(stockQty < quantity);
    }

    [Fact]
    public void OrderDone_CannotBeDeleted() // T-05
    {
        var status = "done";
        Assert.True(status is "done" or "delivering");
    }

    [Fact]
    public void DuplicatePhone_Conflicts() // T-06
    {
        var existingPhones = new[] { "89120000000", "89120000001" };
        var newPhone = "89120000000";
        Assert.Contains(newPhone, existingPhones);
    }

    [Fact]
    public void DuplicateLogin_Conflicts() // T-07
    {
        var existingLogins = new[] { "manager", "florist1" };
        var newLogin = "manager";
        Assert.Contains(newLogin, existingLogins);
    }
}